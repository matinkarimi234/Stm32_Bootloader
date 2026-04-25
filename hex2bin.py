import sys
import struct

def hex_to_bin(hex_path, bin_path):
    with open(hex_path, 'r') as hf:
        lines = hf.readlines()

    # Find the lowest and highest addresses to allocate a flat array
    min_addr = 0xFFFFFFFF
    max_addr = 0

    records = []
    for line in lines:
        line = line.strip()
        if not line.startswith(':'):
            continue
        # Parse Intel HEX line
        byte_count = int(line[1:3], 16)
        address    = int(line[3:7], 16)
        record_type= int(line[7:9], 16)
        if record_type != 0x00:  # only data records
            continue
        data = bytes.fromhex(line[9:9+byte_count*2])
        records.append((address, data))
        min_addr = min(min_addr, address)
        max_addr = max(max_addr, address + byte_count - 1)

    if min_addr == 0xFFFFFFFF:
        print("No data found in HEX file.")
        return

    # Create a binary image from the start address to the end
    size = max_addr - min_addr + 1
    image = bytearray(size)

    for addr, data in records:
        offset = addr - min_addr
        image[offset:offset+len(data)] = data

    with open(bin_path, 'wb') as bf:
        bf.write(image)

    print(f"Converted: {hex_path} -> {bin_path}")
    print(f"Address range: 0x{min_addr:08X} - 0x{max_addr:08X}, size {size} bytes")

if __name__ == "__main__":
    if len(sys.argv) < 3:
        print("Usage: python hex2bin.py input.hex output.bin")
    else:
        hex_to_bin(sys.argv[1], sys.argv[2])