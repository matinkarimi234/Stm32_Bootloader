#!/usr/bin/env python3
"""
Xmodem Sender for STM32 USB Bootloader (CRC-16, 128‑byte blocks)

Usage:
    python xmodem_sender.py COM3 firmware.bin
"""

import sys
import time
import serial
import argparse

# Xmodem control characters
SOH = 0x01
STX = 0x02
EOT = 0x04
ACK = 0x06
NAK = 0x15
CAN = 0x18
CRC_C = 0x43  # 'C' – receiver ready for CRC mode

BLOCK_SIZE = 128
MAX_RETRIES = 10
TIMEOUT_RX = 3.0   # seconds to wait for a byte
TIMEOUT_C = 30.0   # seconds to wait for first 'C'


def crc16_ccitt(data: bytes) -> int:
    """
    Calculate CRC-16/CCITT (Xmodem) with initial value 0x0000.
    Matches the bootloader's xmodem_calc_crc().
    """
    crc = 0
    for byte in data:
        crc ^= (byte << 8)
        for _ in range(8):
            if crc & 0x8000:
                crc = (crc << 1) ^ 0x1021
            else:
                crc <<= 1
            crc &= 0xFFFF   # keep it 16 bits
    return crc


def read_with_timeout(ser, n, timeout):
    """Read exactly n bytes or raise TimeoutError if timeout expires."""
    ser.timeout = timeout
    data = ser.read(n)
    if len(data) != n:
        raise TimeoutError(f"Expected {n} bytes, got {len(data)}")
    return data


def wait_for_c(ser, timeout=TIMEOUT_C):
    """Wait for the bootloader to send 'C' (CRC mode ready)."""
    print("Waiting for bootloader to send 'C'...")
    ser.timeout = timeout
    while True:
        byte = ser.read(1)
        if byte == b'C':
            print("Received 'C', starting transfer.")
            return
        # bootloader may also send text before 'C' – if we get anything else, keep waiting
        # if timeout happens, an empty byte is returned
        if not byte:
            raise TimeoutError("Timeout waiting for 'C' from bootloader.")


def send_packet(ser, pkt_num, data):
    """
    Send one Xmodem packet:
        SOH, pkt_num, 255-pkt_num, data (128 bytes), CRC high, CRC low
    Returns the bootloader's response: ACK, NAK, CAN, or raises TimeoutError.
    """
    pkt_num_byte = pkt_num & 0xFF
    complement = (255 - pkt_num_byte) & 0xFF
    crc = crc16_ccitt(data)
    crc_high = (crc >> 8) & 0xFF
    crc_low = crc & 0xFF

    packet = bytes([SOH, pkt_num_byte, complement]) + data + bytes([crc_high, crc_low])
    ser.write(packet)
    ser.flush()

    # Wait for ACK/NAK/CAN
    ser.timeout = TIMEOUT_RX
    resp = ser.read(1)
    if resp == bytes([ACK]):
        return ACK
    elif resp == bytes([NAK]):
        return NAK
    elif resp == bytes([CAN]):
        return CAN
    else:
        # Could be a timeout (no byte read) -> treat as NAK
        return None


def xmodem_send(ser, file_data):
    """Send file_data using Xmodem-CRC protocol."""
    # Pad data to multiple of BLOCK_SIZE with 0xFF (erased flash value)
    remainder = len(file_data) % BLOCK_SIZE
    if remainder != 0:
        padding = BLOCK_SIZE - remainder
        file_data += bytes([0xFF] * padding)

    num_packets = len(file_data) // BLOCK_SIZE
    pkt_num = 1
    retries = 0

    print(f"Sending {len(file_data)} bytes in {num_packets} packets...")

    for offset in range(0, len(file_data), BLOCK_SIZE):
        chunk = file_data[offset:offset + BLOCK_SIZE]

        while retries < MAX_RETRIES:
            resp = send_packet(ser, pkt_num, chunk)
            if resp == ACK:
                print(f"Packet {pkt_num}/{num_packets} ACK")
                pkt_num += 1
                retries = 0
                break
            elif resp == NAK or resp is None:
                print(f"Packet {pkt_num} NAK or timeout, retry {retries+1}")
                retries += 1
            elif resp == CAN:
                print("Bootloader cancelled transfer.")
                return False
        else:
            print(f"Max retries reached for packet {pkt_num}, aborting.")
            return False

    # All packets sent, send EOT
    print("All packets sent, sending EOT...")
    retries = 0
    while retries < MAX_RETRIES:
        ser.write(bytes([EOT]))
        ser.flush()
        ser.timeout = TIMEOUT_RX
        resp = ser.read(1)
        if resp == bytes([ACK]):
            print("EOT acknowledged.")
            return True
        elif resp == bytes([NAK]) or resp is None:
            retries += 1
        elif resp == bytes([CAN]):
            print("Bootloader cancelled transfer.")
            return False
    print("Max retries for EOT.")
    return False


def main():
    parser = argparse.ArgumentParser(description="Xmodem sender for STM32 bootloader")
    parser.add_argument("port", help="Serial port (e.g., COM3 or /dev/ttyUSB0)")
    parser.add_argument("binfile", help="Firmware .bin file to upload")
    parser.add_argument("--baud", type=int, default=115200, help="Baud rate (default 115200)")
    args = parser.parse_args()

    # Read binary file
    try:
        with open(args.binfile, "rb") as f:
            data = f.read()
    except FileNotFoundError:
        print(f"File not found: {args.binfile}")
        sys.exit(1)

    # Open serial port
    try:
        ser = serial.Serial(args.port, args.baud, timeout=1)
        ser.reset_input_buffer()
        ser.reset_output_buffer()
        time.sleep(1)   # allow bootloader USB to stabilize
    except serial.SerialException as e:
        print(f"Cannot open serial port: {e}")
        sys.exit(1)

    try:
        wait_for_c(ser)
        success = xmodem_send(ser, data)
        if success:
            print("Firmware update completed successfully.")
            # Read any remaining output from bootloader (e.g., "Firmware updated!")
            time.sleep(0.5)
            while ser.in_waiting:
                line = ser.readline()
                if line:
                    print("Bootloader:", line.decode(errors='ignore').strip())
        else:
            print("Firmware update failed.")
    except TimeoutError as e:
        print(f"Error: {e}")
    except KeyboardInterrupt:
        print("\nAborted by user.")
    finally:
        ser.close()


if __name__ == "__main__":
    main()