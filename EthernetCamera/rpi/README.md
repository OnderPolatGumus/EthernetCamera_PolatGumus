# Raspberry Pi TCP Camera Server

This is Part 2 of the Ethernet camera project. It runs on Raspberry Pi OS and serves camera frames over a plain TCP socket.

## Protocol

```text
PC -> RPi: FRAME\n
RPi -> PC: 4-byte big-endian image length
RPi -> PC: image bytes
```

The Windows Forms client already expects this protocol.
During continuous streaming, the TCP connection stays open and the same command/response sequence repeats.

## Install On Raspberry Pi OS

Enable the camera from Raspberry Pi configuration if needed, then install Picamera2:

```bash
sudo apt update
sudo apt install -y python3-picamera2
```

Copy `camera_tcp_server.py` to the Raspberry Pi and run:

```bash
python3 camera_tcp_server.py --port 5001
```

For faster low-latency tests, start with a smaller frame:

```bash
python3 camera_tcp_server.py --port 5001 --width 640 --height 480 --quality 80 --min-frame-ms 50
```

## Find The Raspberry Pi IP

On the Raspberry Pi terminal:

```bash
hostname -I
```

Usually the Ethernet IP is also visible with:

```bash
ip -4 addr show eth0
```

The port is the value passed to `--port`; this project uses `5001` by default.

To confirm the server is listening:

```bash
ss -ltnp | grep 5001
```

## Probe From The PC

After the Raspberry Pi server is running, test one frame from the PC:

```powershell
python .\tools\tcp_frame_probe.py --host <raspberry-pi-ip> --port 5001 --output test-frame.jpg
```
