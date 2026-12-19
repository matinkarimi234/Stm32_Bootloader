# STM32 USB CDC Bootloader

A custom firmware-update bootloader for the STM32F103C8Tx microcontroller. The project allows an application to request a firmware update over USB Virtual COM Port (VCP), without requiring an external programmer for each subsequent update.

The repository includes the embedded bootloader, a test application firmware, Windows-based communication and firmware-upload tools, and Python utilities.

## Features

- USB CDC communication using the STM32 USB Device Library.
- XMODEM firmware transfer with CRC-16 and 128-byte or 1024-byte packets.
- Flash-based update request flag and software reset into the bootloader.
- Application flash erase, programming and read-back verification.
- Automatic jump to the application after a successful transfer.
- USB D+ disconnect pulse to facilitate host re-enumeration.
- C# Windows Forms uploader supporting BIN and Intel HEX files.

## Repository structure

```text
Stm32_Bootloader/
├── Firmware/                 # STM32 bootloader firmware
├── Test_Firmware/            # Example application and update command
├── Windows_Test_App/
│   ├── VCP_Test/             # Windows firmware uploader
│   └── Simple_VCP_Control/   # Reusable VCP communication component
├── Docs/                     # Technical report
├── hex2bin.py                # Basic Intel HEX to BIN converter
├── uploader.py               # Python XMODEM sender
└── README.md
```

## Flash memory layout

The current firmware assumes 64 KiB of flash with 1 KiB pages.

| Region | Address range | Size |
| --- | --- | ---: |
| Bootloader reservation | `0x08000000–0x08007FFF` | 32 KiB |
| Application writable area | `0x08008000–0x0800F7FF` | 30 KiB |
| Additional excluded page | `0x0800F800–0x0800FBFF` | 1 KiB |
| Update flag page | `0x0800FC00–0x0800FFFF` | 1 KiB |

The application end address is exclusive. The update flag magic value is `0xDEADBEEF`. These values are defined in [`flash.h`](Firmware/Core/Inc/flash.h). The bootloader reservation is 32 KiB according to the addresses, despite the outdated 8 KiB source comment.

## Boot and update sequence

```mermaid
flowchart TD
    A[Reset] --> B[Initialize HAL, clocks, GPIO and USB CDC]
    B --> C{Update flag set?}
    C -- No --> D[Jump to application]
    C -- Yes --> E[Clear update flag]
    E --> F[Start XMODEM receiver]
    F --> G[Receive packets, erase and program application flash]
    G --> H[Successful end of transmission]
    H --> D
    D --> I[Application running]
    I --> J[Receive update command 0x04]
    J --> K[Set update flag and reset]
    K --> A
```

## Getting started

### Requirements

- STM32F103C8Tx target with USB device connection.
- STM32CubeMX and Keil MDK-ARM for the supplied bootloader project.
- ST-LINK or another compatible programmer for initial installation and recovery.
- Visual Studio with .NET desktop development support for the Windows uploader.
- Python 3 (optional, for command-line utilities).

### Initial programming

1. Open `Firmware/MDK-ARM/Firmware.uvprojx` in Keil and build the bootloader.
2. Program the bootloader at `0x08000000` using an external programmer.
3. Configure the application linker to start at `0x08008000`, with a maximum writable region of 30 KiB.
4. Configure the application vector table at `0x08008000` (offset `0x8000` from flash base).
5. Build and initially program the test application at its application address, without erasing the bootloader.

The CubeMX configurations are provided in `Firmware/Firmware.ioc` and `Test_Firmware/Test_Firmware.ioc`. The test firmware's IDE project may need to be regenerated.

### Updating from Windows

1. Open `Windows_Test_App/VCP_Test/VCP_Test.sln` in Visual Studio and build the application.
2. Connect the target over USB and select its COM port.
3. Request firmware-update mode. The test application handles command `0x04` by setting the flash flag and resetting the MCU.
4. Select the application BIN or HEX file and initiate the upload using the Windows uploader. Allow USB to re-enumerate after reset.
5. After successful XMODEM transmission, the bootloader jumps to the updated application.

### Python uploader (optional)

Install dependencies:

```bash
python -m pip install pyserial xmodem
```

Edit `uploader.py` to set the correct COM port and application binary path. The supplied defaults are `COM13`, 115200 baud and `Test_Firmware.bin`. Enter update mode separately, then run:

```bash
python uploader.py
```

The basic HEX conversion utility can be invoked as follows:

```bash
python hex2bin.py input.hex output.bin
```

**Note:** The Python converter only processes Intel HEX data records and does not handle extended address records. Prefer a toolchain-generated binary for general firmware images.

## Main firmware modules

| Module | Responsibility |
| --- | --- |
| `main.c` | Initialization and boot-mode selection |
| `flash.c` / `flash.h` | Update flag, flash operations, reset and application jump |
| `xmodem.c` / `xmodem.h` | XMODEM reception, packet validation and transfer handling |
| `usbd_cdc_if.c` | USB CDC communication interface |
| `PC_Communication.c` (test firmware) | Application-side commands and update request |
| `XModemUploader.cs` | Windows-side firmware transfer |

## Current limitations

- The current application jump does not explicitly validate the application vector table before execution.
- The update flag is cleared before reception; interrupted updates may require recovery with an external programmer.
- XMODEM CRC detects transfer corruption but does not authenticate firmware. No signed-image verification or rollback mechanism is implemented in the inspected bootloader.
- The application must fit within the configured flash region, including XMODEM packet padding.
- Hardware behavior and build success should be verified on the target before deployment.

## Documentation and credits

See the [technical report](Docs/STM32F103_Bootloader_Technical_Report.docx) for additional project documentation.

The XMODEM module is adapted from work by [Ferenc Nemeth](https://github.com/ferenc-nemeth), as credited in the source headers. STM32 HAL, CMSIS and USB middleware retain their respective upstream notices and license terms.
