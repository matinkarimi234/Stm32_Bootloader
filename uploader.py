import serial
from xmodem import XMODEM

# --- Configure your serial port ---
ser = serial.Serial(
    port='COM13',       # change to your port (Linux e.g., /dev/ttyUSB0)
    baudrate=115200,
    parity=serial.PARITY_NONE,
    stopbits=serial.STOPBITS_ONE,
    bytesize=serial.EIGHTBITS,
    timeout=1
)

# --- Define getc / putc functions for XMODEM ---
def getc(size, timeout=1):
    return ser.read(size) or None

def putc(data, timeout=1):
    ser.write(data)
    return None

# --- Initialize protocol ---
modem = XMODEM(getc, putc)

# --- Send file ---
file_path = 'Test_Firmware.bin'   # put your file here

with open(file_path, 'rb') as stream:
    print("Waiting for receiver (start loadx or equivalent on target)...")
    success = modem.send(stream)
    print("Transfer success:", success)
