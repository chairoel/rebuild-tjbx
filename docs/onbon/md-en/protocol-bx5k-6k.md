# Content from https://doc.onbonbx.com/zh/k/potocol/

Protocol Documentation - ONBON Docs

# BX-5K/6K Communication Protocol (User Version)

## Version History

| Version | Date | Author | Description |
| --- | --- | --- | --- |
| 1.0 | 2020-06-19 | chenjd | First Markdown version |
| 1.1 | 2020-06-23 | chenjd | Added relay configuration commands and external relay state setting |
| 1.2 | 2020-06-24 | chenjd | Relay config command changed to one bit per relay |
| 1.3 | 2020-09-11 | chenjd | 1. Changed character info query command to A2 11 to avoid conflict. 2. Removed font file length and CRC from query |
| 1.4 | 2021-02-28 | caiss | 1. Updated program/dynamic area counts. 2. Fixed errors from Markdown conversion. 3. Added examples. 4. Added minor language escape support. 5. Added 5th/6th gen differences |

## 1. Quick Development Guide

If you want to quickly develop basic control software, read the protocol in this order:

1. Read the "BX-5K 5MK Controller Secondary Development and User Manual" to learn how to use the controller with the included software. This step is essential.
2. Read the protocol description to familiarize yourself with protocol rules.
3. Read the Standard Communication Format chapter to understand the structure. The protocol uses layered architecture — read all layers together for a complete picture.
4. If only developing real-time info refresh, read the "Send Real-time Display Info" and "Area Data Format" chapters. You can skip other commands and points 5 and 7.
5. Read the Program File Definition chapter for program classification and file format, with a multi-area example.
6. Read the Text/Graphic Area Content Editing chapter to learn how to create your own content.
7. Read the Start Write File and Write File commands, paying attention to single-packet vs. multi-packet sending.
8. After completing the above, you can create and publish your own programs.

## 2. Overview

### 2.1 Features

- Type: Single/dual/tri-color screens
- Scan mode: 1/4, 1/8, 1/16 scan (configurable via command)
- Standard fonts: 16/24/32 dot matrix, and non-8-pixel multiples
- Data type: Font library mode
- Play mode: Sequential/fixed-duration (selectable)
- Communication: RS232/TTL, RS485/TTL, GPRS; baud rate 9600/57600 (configurable, auto-detect)
- External flash: 512KB/1MB/2MB/4MB selectable
- Programs: 32 max; 6th gen supports 10 font areas per program, 5th gen supports 8
- Dynamic areas: 6th gen has 5 dynamic areas (5th gen has 8), plus 1 special dynamic area
- Dynamic area refresh rate: ≥1 second

### 2.2 Communication Methods

1. **RS232/485**: Baud rate 9600/57600, No parity, 8 data bits, 1 stop bit
2. **GPRS/RF**: Baud rate 9600/57600, No parity, 8 data bits, 1 stop bit
3. **Ethernet**: TCP/IP 10/100M

### 2.3 Terminology

| Name | Description |
| --- | --- |
| MSB | Most Significant Byte |
| LSB | Least Significant Byte |
| CRC16 | 16-bit CRC checksum (see appendix for algorithm) |
| CHK | CRC checksum value |

### 2.4 Protocol Notes

- Hexadecimal values written as 0x??, e.g. 0x7E
- Multi-byte parameters: LSB first, MSB last. Strings (file names, controller names) sent in order.
- Data lengths in bytes unless noted otherwise
- Time parameters use BCD encoding
- Color attribute: 1 byte — Bit0=Red, Bit1=Green, Bit2=Blue (0=off, 1=on)
- Offsets and block addresses start from 0
- Area coordinates: origin at upper-left, X increases right, Y increases down
- "Read" and "Write" refer to actions from PC to controller
- Reserved bytes default to 0x00

## 3. Standard Communication Format

Protocol structure:

| Frame Header | Packet Header | Data Field | Packet Checksum | Frame Trailer |
| --- | --- | --- | --- | --- |
| 0xA5 (8 bytes) | (14 bytes) | (N bytes) | (2 bytes) | 0x5A (1 byte) |

1. **Frame header**: 8 bytes of 0xA5. **Frame trailer**: 1 byte of 0x5A. Using 8 header bytes prevents data loss from a single 0xA5 drop. When receiving, treat any 0xA5 as the start of the header, then wait for the first non-0xA5 byte as the first valid data.
2. **Packet header**: Contains packet properties (see section 4).
3. **Data field**: User protocol layer data (see section 5).
4. **Packet checksum**: CRC16 of packet header + data field.

### 3.1 Protocol Layers

The protocol uses a layered model: Protocol Layer and Physical Transport Layer. The data field belongs to the Protocol Layer. The Physical Transport Layer has two sub-layers: PHY0 and PHY1.

**PHY1 layer:**

| Packet Header | Data Field | Packet Checksum |
| --- | --- | --- |
| 14 bytes | N bytes | 2 bytes |

PHY1 adds the packet header and calculates the checksum.

**PHY0 layer:**

| Frame Header | PHY1 Data | Frame Trailer |
| --- | --- | --- |
| 8 bytes | N bytes | 1 byte |

PHY0 adds the frame header/trailer and performs character escaping on PHY1 data.

### 3.2 Data Flow

**Sending**: Protocol layer → PHY1 (add header + checksum) → PHY0 (escape + add frame header/trailer) → Physical transmission.

**Receiving**: Physical reception → PHY0 (remove frame header/trailer + un-escape) → PHY1 (verify checksum, extract data) → Protocol layer.

### 3.3 Character Escaping

**Escaping (encoding):**
- 0xA5 → 0xA6, 0x02
- 0xA6 → 0xA6, 0x01
- 0x5A → 0x5B, 0x02
- 0x5B → 0x5B, 0x01

**Un-escaping (decoding):**
- 0xA6, 0x02 → 0xA5
- 0xA6, 0x01 → 0xA6
- 0x5B, 0x02 → 0x5A
- 0x5B, 0x01 → 0x5B

**Important**: Checksums and data lengths are calculated on pre-escape data.

## 4. Packet Header Format (14 bytes)

| Parameter | Length | Default | Description |
| --- | --- | --- | --- |
| DstAddr (Screen Address) | 2 | 0x0001 | Destination address. Broadcast: 0xFFFF=no reply, 0xFFFE=reply required. Reserved: 0x8000-0xDFFF (for TCP/IP, default 0x8000) |
| SrcAddr (Source Address) | 2 | 0x8000 | Source address. PC clients: 0x8000-0xDFFF. Reserved: 0xE000-0xFFFE |
| Reserved | 3 | 0x00 | Reserved bytes |
| BarCode Option | 1 | 0x00 | Bit0=1: send 16-byte BarCode (6K/6K-YY/6K&4G only, for IP setting). Otherwise 0 |
| BarCode | 16 | | 16-byte barcode (only sent when BarCode Option Bit0=1). 6K/6K-YY/6K&4G only |
| CheckMode | 1 | 0x00 | 0=CRC16, 1=Sum checksum (LSB 2 bytes, little-endian), 2=No checksum (6K/6K-YY only) |
| DisplayMode | 1 | 0x00 | 0x00=Normal (dynamic + programs, no overlap), 0x01=Dynamic priority (show dynamic if exists, else programs; can overlap) |
| DeviceType | 1 | 0x51 | Device type: 0xFE=wildcard, 0x51=BX-5K1, 0x58=BX-5K2, 0x53=BX-5MK2, 0x54=BX-5MK1, 0x61=BX-6K1, 0x62=BX-6K2, 0x63=BX-6K3, 0x64=BX-6K1-YY, 0x65=BX-6K2-YY, 0x66=BX-6K3-YY, 0x67=BX-6K1&4G, 0x68=BX-6K2&4G, 0x69=BX-6K4 |
| ProtocolVersion | 1 | 0x02 | Protocol version number |
| DataLen | 2 | 0x00 | Data field length (excludes frame header, trailer, checksum, and packet header) |

**Example**: `a5 a5 a5 a5 a5 a5 a5 a5 fe ff 00 80 00 00 00 00 00 00 fe 02 2c 00 ...`

| Field | Data | Description |
| --- | --- | --- |
| DstAddr | FE FF | Wildcard (LSB first) |
| SrcAddr | 00 80 | Source address |
| Reserved | 00 00 00 | Reserved |
| BarCode Option | 00 | No barcode |
| CheckMode | 00 | CRC16 |
| DisplayMode | 00 | Normal mode |
| DeviceType | FE | Wildcard |
| ProtocolVersion | 02 | Version 2 |
| DataLen | 2C 00 | Data length (LSB first) |

## 5. Data Field Definition

### 5.1 Request and Response

Messages are either Request (PC → Controller) or Response (Controller → PC). All communication must be initiated by the PC. Broadcast communication gets no reply. Point-to-point can be configured to reply or not. If configured to reply but no response within timeout, the PC generates a Timeout Error.

#### 5.1.1 Request Format

| Parameter | Length | Default | Description |
| --- | --- | --- | --- |
| CmdGroup | 1 | | Command group number |
| Cmd | 1 | | Command number |
| Response | 1 | | 0x01=Controller must reply, 0x02=No reply needed |
| Reserved | 2 | 0 | Reserved |
| Data | N | | Data to send |

#### 5.1.2 Response Format

| Parameter | Length | Default | Description |
| --- | --- | --- | --- |
| CmdGroup | 1 | | Command group number |
| Cmd | 1 | | Command number |
| CmdError | 1 | | Command processing status |
| Reserved | 2 | 0 | Reserved |
| Data | N | | Response data |

#### 5.1.3 Single-Packet vs. Multi-Packet Sending

Controller receive buffer = 1024 bytes. If data field > 1024 bytes, use multi-packet. If ≤ 1024 bytes, use single-packet. Multi-packet can skip reply but this is not recommended. Before writing files, always send Start Write File command first.

## 6. Error Status Codes (CmdError)

| Code | Name | Description |
| --- | --- | --- |
| 0 | ERR_NO | No Error |
| 1 | ERR_OUTOFGROUP | Command Group Error |
| 2 | ERR_NOCMD | Command Not Found |
| 3 | ERR_BUSY | Controller is busy |
| 4 | ERR_MEMORYVOLUME | Out of Memory Volume |
| 5 | ERR_CHECKSUM | CRC16 Checksum Error |
| 6 | ERR_FILENOTEXIST | File Not Exist |
| 7 | ERR_FLASH | Flash Access Error |
| 8 | ERR_FILE_DOWNLOAD | File Download Error |
| 9 | ERR_FILE_NAME | Filename Error |
| 10 | ERR_FILE_TYPE | File Type Error |
| 11 | ERR_FILE_CRC16 | File CRC16 Error |
| 12 | ERR_FONT_NOT_EXIST | Font Library Not Exist |
| 13 | ERR_FIRMWARE_TYPE | Firmware Type Error |
| 14 | ERR_DATE_TIME_FORMAT | Date Time Format Error |
| 15 | ERR_FILE_EXIST | File Already Exists |
| 16 | ERR_FILE_BLOCK_NUM | File Block Number Error |

## 7. ACK and NACK

### 7.1 ACK

| Parameter | Length | Default | Description |
| --- | --- | --- | --- |
| CmdGroup | 1 | 0xA0 | Command group |
| Cmd | 1 | 0x00 | Command number |
| CmdError | 1 | | Processing status |
| Reserved | 2 | 0 | Reserved |

Example: `A5 A5 A5 A5 A5 A5 A5 A5 A5 00 80 FE FF 00 00 00 00 00 00 FE 02 05 00 A0 00 00 00 00 14 AC 5A`

### 7.2 NACK

| Parameter | Length | Default | Description |
| --- | --- | --- | --- |
| CmdGroup | 1 | 0xA0 | Command group |
| Cmd | 1 | 0x01 | Command number |
| CmdError | 1 | | Processing status (see error codes) |
| Reserved | 2 | 0 | Reserved |

Example: `A5 A5 A5 A5 A5 A5 A5 A5 A5 00 80 FE FF 00 00 00 00 00 00 FE 02 05 00 A0 01 05 00 00 05 51 5A`
(CmdError=0x05 = CRC16 Checksum Error)

## 8. Command Definitions

### 8.1 Send Program Files

**Note**: Program files are stored in Flash (non-volatile). Flash has limited write cycles — not suitable for frequent updates.

#### 8.1.1 Start Write File (CmdGroup=0xA1, Cmd=0x05)

| Parameter | Length | Default | Description |
| --- | --- | --- | --- |
| CmdGroup | 1 | 0xA1 | Command group |
| Cmd | 1 | 0x05 | Command number |
| Response | 1 | 0x01 | 0x01=Reply, 0x02=No reply |
| Reserved | 2 | 0 | Reserved |
| OverWrite | 1 | | 0x00=Don't overwrite (return ERR_FILE_EXIST), 0x01=Overwrite |
| FileName | 4 | | File name (see program file format) |
| FileLength | 4 | | File length |

Controller checks remaining capacity. If insufficient, returns ERR_MEMORYVOLUME. Returns ACK or NACK.

#### 8.1.2 Write File (CmdGroup=0xA1, Cmd=0x06)

Send the Start Write File command first. If file size ≤ buffer (6K: 1024 bytes, 5K: 512 bytes), use single packet. Otherwise, split into blocks.

| Parameter | Length | Default | Description |
| --- | --- | --- | --- |
| CmdGroup | 1 | 0xA1 | Command group |
| Cmd | 1 | 0x06 | Command number |
| Response | 1 | 0x01 | 0x01=Reply, 0x02=No reply |
| Reserved | 2 | 0 | Reserved |
| FileName | 4 | | File name |
| LastBlockFlag | 1 | 0x00 | 0x00=Not last block, 0x01=Last block |
| BlockNum | 2 | | Block number (0 for single packet) |
| BlockLen | 2 | | Block length (= file length for single packet) |
| BlockAddr | 4 | | Block start address in file (0 for single packet) |
| Data | N | | File data |

After receiving the last block, controller performs CRC16 on the entire file. Returns ERR_FILE_CRC16 on failure (file auto-deleted). Returns ERR_FILE_BLOCK_NUM if BlockAddr is non-sequential.

#### 8.1.3 Write Multiple Files (CmdGroup=0xA1, Cmd=0x07)

| Parameter | Length | Default | Description |
| --- | --- | --- | --- |
| CmdGroup | 1 | 0xA1 | Command group |
| Cmd | 1 | 0x07 | Command |
| Response | 1 | 0x01 | Reply flag |
| Reserved | 2 | 0 | Reserved |

Screen turns off while waiting for files. Send End Write Multiple Files when done.

#### 8.1.4 End Write Multiple Files (CmdGroup=0xA1, Cmd=0x08)

| Parameter | Length | Default | Description |
| --- | --- | --- | --- |
| CmdGroup | 1 | 0xA1 | Command group |
| Cmd | 1 | 0x08 | Command |
| Response | 1 | 0x01 | Reply flag |
| Reserved | 2 | 0 | Reserved |

### 8.4 Query Controller Status (CmdGroup=0xA1, Cmd=0x02)

Returns: power on/off status, brightness, system time, program count, current program name, special dynamic area flag, page count, dynamic area count and IDs, barcode, custom network ID.

### 8.5 Format (CmdGroup=0xA1, Cmd=0x00)

Deletes ALL files including programs and font libraries. **Use with caution.**

Example: `A5 A5 A5 A5 A5 A5 A5 A5 01 00 00 80 00 00 00 00 00 00 FE 02 05 00 A1 00 01 00 00 2C F8 5A`

### 8.6 Delete File (CmdGroup=0xA1, Cmd=0x01)

| Parameter | Length | Default | Description |
| --- | --- | --- | --- |
| CmdGroup | 1 | 0xA1 | Command group |
| Cmd | 1 | 0x01 | Command |
| Response | 1 | 0x01 | Reply flag |
| Reserved | 2 | 0 | Reserved |
| FileNumber | 2 | | Number of files to delete (0 = delete all programs, skip file names) |
| FileName1..N | 4 each | | File names to delete |

### 8.7 PING Command (CmdGroup=0xA2, Cmd=0x00)

| Parameter | Length | Default | Description |
| --- | --- | --- | --- |
| CmdGroup | 1 | 0xA2 | Command group |
| Cmd | 1 | 0x00 | Command |
| Response | 1 | 0x01 | Reply flag |
| Reserved | 2 | | Reserved |

Returns ACK or NACK.

Example: `A5 A5 A5 A5 A5 A5 A5 A5 01 00 00 80 00 00 00 00 00 00 FE 02 05 00 A2 00 01 00 00 68 F8 5A`

### 8.8 Baud Rate Auto-Detection

The controller only supports 9600 and 57600 bps. Auto-detection process:
1. Send Ping at 9600 bps
2. If correct reply within 2 seconds → baud rate is 9600
3. If no reply within 2 seconds → try 57600 and repeat
4. If correct reply → baud rate is 57600
5. If still no reply → repeat steps 1-4
6. If all fail → communication failure, check wiring

### 8.9 System Reset (CmdGroup=0xA2, Cmd=0x01)

Erases all data files except Firmware, then resets the CPU.

### 8.10 System Time Correction (CmdGroup=0xA2, Cmd=0x03)

| Parameter | Length | Description |
| --- | --- | --- |
| SystemTime | 8 bytes | BCD format: Year(2) + Month(1) + Day(1) + Hour(1) + Minute(1) + Second(1) + DayOfWeek(1). Year: e.g. 2011 = 0x20,0x11 (LSB first). DayOfWeek: 1-7 (7=Sunday) |

### 8.11 Set Screen ID (CmdGroup=0xA2, Cmd=0x06)

Must use broadcast mode. Screen ID range: 0x0000-0x7FFF.

### 8.12 Read Screen ID (CmdGroup=0xA2, Cmd=0x07)

Must use broadcast mode. Returns Screen ID (2 bytes).

### 8.13 Force On/Off (CmdGroup=0xA3, Cmd=0x00)

| Parameter | Length | Description |
| --- | --- | --- |
| OnOffFlag | 1 | 0x01=On, 0x02=Off |

Force On/Off takes priority over timed On/Off.

### 8.14 Timed On/Off (CmdGroup=0xA3, Cmd=0x01)

Supports up to 3 timer groups. Off time must be later than On time. No cross-day support.

### 8.15 Cancel Timed On/Off (CmdGroup=0xA3, Cmd=0x08)

### 8.16 Clear Screen (CmdGroup=0xA3, Cmd=0x10)

### 8.17 Set Brightness (CmdGroup=0xA3, Cmd=0x02)

BrightnessType: 0x01=Force (use CurrentBrightness, 0-15 levels), 0x02=Timed (use 48-byte table, one per 30-min slot).

### 8.18 Lock/Unlock Program (CmdGroup=0xA3, Cmd=0x04)

Locked program plays continuously until unlocked. StoreMode: 0x00=lost on power-off, 0x01=retained.

### 8.2 Send Real-time Display Data (CmdGroup=0xA3, Cmd=0x06)

Supports 5 dynamic areas (5K: 8 areas), each ≤ 1024 bytes (5K: 512 bytes). Can update individually or all at once. Real-time data is NOT retained after power-off, but can be updated unlimited times.

## 9. Program File Format

| Parameter | Length | Default | Description |
| --- | --- | --- | --- |
| FileType | 1 | 0x00 | File type |
| FileName | 4 | PXXX | File name. Boot LOGO = "LOGO" |
| FileLen | 4 | | File length |
| Priority | 1 | 0x00 | Play priority |
| DisplayType | 2 | | Play mode: 0=Sequential, other=Fixed duration (seconds) |
| PlayTimes | 1 | | Repeat count |
| ProgramLife | 8 | | Validity period: BCD StartYear(2)+Month(1)+Day(1)+EndYear(2)+Month(1)+Day(1). 0xFFFF=always valid |
| ProgramWeek | 1 | | Day-of-week bits: Bit0=1 → every day. Bits 1-7 = Mon-Sun |
| ProgramTime | 1 | | Timed flag: 0=not timed |
| PlayPeriodGrpNum | 1 | | Play period groups (max 1) |
| PlayPeriodSetting0 | 6 | | StartHour(1)+StartMin(1)+StartSec(1)+EndHour(1)+EndMin(1)+EndSec(1) |
| AreaNum | 1 | | Number of areas |
| AreaDataLen0 | 4 | | Area 0 data length |
| AreaData0 | N | | Area 0 data (see area data format) |
| CHK | 2 | | CRC16 of entire file (FileType through AreaDataN). Cannot be omitted. |

### 9.1 Area Data Format

| Parameter | Length | Default | Description |
| --- | --- | --- | --- |
| AreaType | 1 | 0x00 | Area type |
| AreaX | 2 | | X coordinate. High byte MSB=1: pixels, MSB=0: bytes (8 pixels) |
| AreaY | 2 | | Y coordinate (pixels) |
| AreaWidth | 2 | | Width. High byte MSB=1: pixels, MSB=0: bytes |
| AreaHeight | 2 | | Height (pixels) |
| DynamicAreaLoc | 1 | 0xFF | Dynamic area number (only for dynamic areas, numbered from 0) |
| Lines_sizes | 1 | | Line spacing |
| RunMode | 1 | | 0=Loop, 1=Stop on last, 2=Loop with timeout delete |
| Timeout | 2 | | Timeout in seconds |
| SoundMode | 1 | | 0=No sound, 1=Play Data content, 2=Play SoundData |
| TextAlignment | 1 | 0x00 | Bit0-1: 00=Left, 01=Right, 10=Center (horizontal). Bit2-3: 00=Top, 01=Bottom, 10=Center (vertical) |
| SingleLine | 1 | 0x02 | 0x01=Single line, 0x02=Multi-line |
| NewLine | 1 | | 0x01=Manual line break, 0x02=Auto (uniform fonts only) |
| DisplayMode | 1 | | 0x01=Static, 0x02=Fast appear, 0x03=Left, 0x04=Right, 0x05=Up, 0x06=Down |
| ExitMode | 1 | 0x00 | Exit mode |
| Speed | 1 | | 0x00=Fastest, 0x18=Slowest |
| StayTime | 1 | | Stay time (unit: 0.5s) |
| DataLen | 4 | | Data length (includes escape characters) |
| Data | N | | Display data (see content editing section) |

## 10. Controller Configuration File

File type 0x01, name CXXX. Contains: controller name, address, baud rate (0x00=keep, 0x01=9600, 0x02=57600, 0x03=2400, 0x04=4800, 0x05=19200, 0x06=115200), screen width/height, color, mirror, OE/DA polarity, row order, frequency, scan mode, etc.

## 11. Content Editing (Escape Characters)

| # | Escape | Description |
| --- | --- | --- |
| 1 | `\FXXXX` | Font file name. Must be set before text. O000=16pt Chinese, O001=24pt, O002=32pt, E000=16pt English, E001=24pt, E002=32pt. Foreign: FK000=French, FK100=Hebrew, FK200=Arabic, FK300=Cyrillic, FK400=Japanese, FK500=Spanish, FK600=Korean, FK700=Thai, FK800=Lao, FK900=Tibetan, FKA00=Myanmar |
| 2 | `\TXXX` | Image library name. Each image preceded by this. Image name follows, terminated by `|` (max 8 chars) |
| 3 | `\CX` | Text color. 0x31=Red, 0x32=Green, 0x33=Yellow, 0x34=Blue, 0x35=Cyan, 0x36=Magenta, 0x37=White |
| 4 | `\DX` | Insert date/time. S=Second, M=Minute, H=Hour, D=Day, L=Month, Y=Year, W=DayOfWeek |
| 5 | `\WXXXX` | Temperature display. 1st X: C=Celsius, F=Fahrenheit. 2nd X: 0=DS18B20, 1=SHT11. 3rd X: 0=Integer, 1=One decimal |
| 6 | `\n` | Line break |

**Example**: `\FO000\C1 上海仰邦\FE000onbon\n\FO001\C2 欢迎你`

This sets Chinese 16pt font, red color, displays "上海仰邦", switches to English 16pt, then "onbon", new line, 24pt Chinese, green, "欢迎你".

## Appendix: CRC16 Algorithm

Polynomial: X^16 + X^15 + X^2 + 1

```c
#define CRC(crc, byte) (((crc) >> 8) ^ tabel[((crc) ^ (unsigned int)(byte)) & 0xFF])

static const uint16 tabel[256] = {
    0x0000, 0xC0C1, 0xC181, 0x0140, 0xC301, 0x03C0, 0x0280, 0xC241,
    0xC601, 0x06C0, 0x0780, 0xC741, 0x0500, 0xC5C1, 0xC481, 0x0440,
    0xCC01, 0x0CC0, 0x0D80, 0xCD41, 0x0F00, 0xCFC1, 0xCE81, 0x0E40,
    0x0A00, 0xCAC1, 0xCB81, 0x0B40, 0xC901, 0x09C0, 0x0880, 0xC841,
    // ... (full 256-entry table same as original)
};

unsigned short CalcCRC(uint8 *data, uint32 size) {
    uint32 i;
    unsigned short crc = 0;
    for (i = 0; i < size; i++) {
        crc = CRC(crc, data[i]);
    }
    return crc;
}
```
