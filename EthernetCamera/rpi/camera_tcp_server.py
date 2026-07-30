#!/usr/bin/env python3
from __future__ import annotations

import argparse
import io
import socket
import socketserver
import struct
import threading
import time
import traceback
from time import monotonic

DEFAULT_PORT = 5001
DEFAULT_COMMAND = "FRAME"
MAX_COMMAND_BYTES = 128


class Picamera2FrameSource:
    def __init__(self, width: int, height: int, quality: int, min_frame_ms: int) -> None:
        from PIL import Image
        from picamera2 import Picamera2

        camera_info = Picamera2.global_camera_info()
        if not camera_info:
            raise RuntimeError("No Raspberry Pi camera detected. Check the camera cable and run rpicam-hello.")

        self._lock = threading.Lock()
        self._image = Image
        self._quality = quality
        self._min_frame_seconds = min_frame_ms / 1000.0
        self._last_capture_at = 0.0
        self._camera = Picamera2()

        try:
            config = self._camera.create_video_configuration(
                main={"size": (width, height), "format": "RGB888"},
                buffer_count=6,
            )
        except TypeError:
            config = self._camera.create_video_configuration(
                main={"size": (width, height), "format": "RGB888"},
            )

        self._camera.configure(config)
        self._camera.start()

        time.sleep(1.0)

    def capture(self) -> bytes:
        with self._lock:
            elapsed = monotonic() - self._last_capture_at
            if elapsed < self._min_frame_seconds:
                time.sleep(self._min_frame_seconds - elapsed)

            image = self._capture_image()
            self._last_capture_at = monotonic()

            stream = io.BytesIO()
            if image.mode != "RGB":
                image = image.convert("RGB")

            image.save(stream, format="JPEG", quality=self._quality, optimize=False)
            frame = stream.getvalue()

        if not frame:
            raise RuntimeError("Camera returned empty frame")

        return frame

    def _capture_image(self):
        try:
            return self._camera.capture_image("main")
        except Exception:
            array = self._camera.capture_array("main")
            shape = getattr(array, "shape", None)
            dtype = getattr(array, "dtype", None)

            if shape is None:
                raise RuntimeError("Picamera2 returned a frame without a shape.")

            print(f"capture_array fallback shape={shape}, dtype={dtype}")
            return self._image.fromarray(array)

    def close(self) -> None:
        with self._lock:
            self._camera.stop()


class CameraTCPServer(socketserver.ThreadingMixIn, socketserver.TCPServer):
    allow_reuse_address = True
    daemon_threads = True

    def __init__(self, address, handler, frame_source, command: str) -> None:
        super().__init__(address, handler)
        self.frame_source = frame_source
        self.command = command


class CameraRequestHandler(socketserver.BaseRequestHandler):
    def handle(self) -> None:
        self.request.settimeout(10.0)
        self.request.setsockopt(socket.IPPROTO_TCP, socket.TCP_NODELAY, 1)

        peer = f"{self.client_address[0]}:{self.client_address[1]}"
        frames_sent = 0
        print(f"{peer} connected")

        while True:
            try:
                command = self._read_command()

                if not command:
                    break

                if command != self.server.command:
                    print(f"{peer} invalid command: {command!r}")
                    break

                frame = self.server.frame_source.capture()

                self.request.sendall(struct.pack(">I", len(frame)))
                self.request.sendall(frame)

                frames_sent += 1

                if frames_sent == 1 or frames_sent % 30 == 0:
                    print(f"{peer} sent {frames_sent} frame(s), last {len(frame):,} bytes")

            except socket.timeout:
                print(f"{peer} timeout")
                break
            except ConnectionError:
                print(f"{peer} disconnected")
                break
            except Exception as exc:
                print(f"{peer} error: {exc}")
                traceback.print_exc()
                break

        print(f"{peer} closed after {frames_sent} frame(s)")

    def _read_command(self) -> str:
        data = bytearray()

        while len(data) < MAX_COMMAND_BYTES:
            chunk = self.request.recv(1)

            if not chunk:
                return ""

            if chunk == b"\n":
                break

            data.extend(chunk)

        return data.decode("ascii", errors="replace").strip()


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser()
    parser.add_argument("--bind", default="0.0.0.0")
    parser.add_argument("--port", type=int, default=DEFAULT_PORT)
    parser.add_argument("--command", default=DEFAULT_COMMAND)
    parser.add_argument("--width", type=int, default=640)
    parser.add_argument("--height", type=int, default=480)
    parser.add_argument("--quality", type=int, default=80)
    parser.add_argument("--min-frame-ms", type=int, default=50)
    return parser.parse_args()


def main() -> int:
    args = parse_args()
    frame_source = Picamera2FrameSource(
        args.width,
        args.height,
        args.quality,
        args.min_frame_ms,
    )

    try:
        with CameraTCPServer(
            (args.bind, args.port),
            CameraRequestHandler,
            frame_source,
            args.command.strip(),
        ) as server:
            print("Fast TCP camera server")
            print(f"Listening on {args.bind}:{args.port}")
            print(f"Command: {args.command.strip()!r}")
            print(f"Resolution: {args.width}x{args.height}")
            print(f"JPEG quality: {args.quality}")
            print(f"Minimum frame interval: {args.min_frame_ms} ms")
            print("Protocol: FRAME newline -> 4-byte length -> JPEG bytes")
            server.serve_forever()
    except KeyboardInterrupt:
        print("Stopping...")
    finally:
        frame_source.close()

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
