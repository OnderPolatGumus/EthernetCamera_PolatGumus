#!/usr/bin/env python3
"""Probe the Ethernet Camera TCP frame protocol."""

from __future__ import annotations

import argparse
import socket
import struct
from pathlib import Path


def read_exactly(sock: socket.socket, length: int) -> bytes:
    data = bytearray()

    while len(data) < length:
        chunk = sock.recv(length - len(data))
        if not chunk:
            raise ConnectionError("Connection closed before all expected bytes were received.")

        data.extend(chunk)

    return bytes(data)


def main() -> int:
    parser = argparse.ArgumentParser(description="Request one frame from the TCP camera server")
    parser.add_argument("--host", default="127.0.0.1", help="Camera server host/IP")
    parser.add_argument("--port", type=int, default=5001, help="Camera server TCP port")
    parser.add_argument("--command", default="FRAME", help="Frame request command")
    parser.add_argument("--timeout", type=float, default=5.0, help="Socket timeout seconds")
    parser.add_argument("--output", default="tcp_frame_probe.jpg", help="Output image file")
    parser.add_argument("--count", type=int, default=1, help="Number of frames to request on one TCP connection")
    args = parser.parse_args()

    with socket.create_connection((args.host, args.port), timeout=args.timeout) as sock:
        sock.settimeout(args.timeout)

        frame = b""
        for index in range(args.count):
            sock.sendall((args.command.strip() + "\n").encode("ascii"))

            length = struct.unpack(">I", read_exactly(sock, 4))[0]
            if length <= 0:
                raise ValueError(f"Invalid frame length: {length}")

            frame = read_exactly(sock, length)
            print(f"Frame {index + 1}: received {length:,} bytes")

    output_path = Path(args.output)
    output_path.write_bytes(frame)
    print(f"Saved frame to {output_path.resolve()}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
