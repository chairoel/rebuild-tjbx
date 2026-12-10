# Content from https://doc.onbonbx.com/zh/k/c/

C/C++ SDK - ONBON Docs

# C/C++ SDK User Guide - Font Card Series

## 1. Platform Support

This project is written in pure C++. Therefore, it can run on Windows and Linux platforms. This document mainly covers the development instructions for the dynamic link library (C++). For protocol development, please use the protocol documentation we provide. If you want to quickly develop a simple control software, we recommend reading this document in the following order:

- Obtain the SDK
- Read error codes and descriptions
- Read API calling sequence
- Read function descriptions

## 2. Obtain the SDK

You can download this SDK from the following link:

Download SDK

## 3. Error Codes and Descriptions

Each interface function in the dynamic library returns the execution result. Users can check the function execution status based on the return value.

### 3.1 Error Status

| Error Name | Code | Description |
| --- | --- | --- |
| ERR_NO | 0 | No error |
| ERR_OUTOFGROUP | 1 | Command Group Error |
| ERR_NOCMD | 2 | Command Not Found |
| ERR_BUSY | 3 | The Controller is busy now |
| ERR_MEMORYVOLUME | 4 | Out of the Memory Volume |
| ERR_CCHECKSUM | 5 | CRC16 Checksum Error |
| ERR_FILENOTEXIST | 6 | File Not Exist |
| ERR_FLASH | 7 | Flash Access Error |
| ERR_FILE_DOWNLOAD | 8 | File Download Error |
| ERR_FILE_NAME | 9 | File Name Error |
| ERR_FILE_TYPE | 10 | File Type Error |
| ERR_FILE_CRC16 | 11 | File CRC16 Error |
| ERR_FONT_NOT_EXIST | 12 | Font Library Not Exist |
| ERR_FIRMWARE_TYPE | 13 | Firmware Type Error (Check the controller type) |
| ERR_DATE_TIME_FORMAT | 14 | Date Time format error |
| ERR_FILE_EXIST | 15 | File Exist for File overwrite |
| ERR_FILE_BLOCK_NUM | 16 | File block number error |
| ERR_COMMUNICATE | 100 | Communication failed |
| ERR_PROTOCOL | 101 | Protocol data incorrect |
| ERR_TIMEOUT | 102 | Communication timeout |
| ERR_NETCLOSE | 103 | Communication disconnected |
| ERR_INVALID_HAND | 104 | Invalid handle |
| ERR_PARAMETER | 105 | Parameter error |
| ERR_SHOULDREPEAT | 106 | Need to repeat last error packet |
| ERR_FILE | 107 | Invalid file |

## 4. Display Initialization Instructions

Before connecting the controller to the system using the dynamic library, you must first use our LedshowZK2017 software to configure the controller's address, communication baud rate, network IP (if Ethernet port available), port address (if Ethernet port available), scan mode, etc. After configuration, you can connect to the system using this dynamic library.

## 5. API Calling Sequence

### 5.1 General Order

Before executing other operations, first execute InitSDK to initialize the dynamic library, then select the communication mode and set parameters. Connect to the controller using one of:
- **Broadcast mode**: CreateBroadCast
- **Network fixed IP mode**: CreateClient
- **Network modbus mode**: CreateTcpModbus
- **RS485 bus mode**: CreateComClient
- **Serial modbus mode**: CreateComModbus

Set the network timeout using SetTimeout.

After that, you can execute graphic programs, dynamic area programs, power control, firmware queries, controller status checks, brightness adjustment, reset, ping, time sync, etc.

## 6. Function Descriptions

### 6.1 InitSdk

```csharp
public static extern void InitSdk(byte minorVer, byte majorVer);
```

| Parameter | Description |
| --- | --- |
| minorVer | Fixed value: 2, cannot be changed |
| majorVer | Fixed value: 2, cannot be changed |

### 6.2 ReleaseSdk

```csharp
public static extern void ReleaseSdk();
```

Release the dynamic library.

### 6.3 CreateBroadCast

```csharp
public static extern uint CreateBroadCast(byte[] broad_ip, uint broad_port, bx_5k_card_type card_type, int mode);
```

| Parameter | Description |
| --- | --- |
| broad_ip | Broadcast IP |
| broad_port | Port number |
| card_type | Controller card type (enum) |
| mode | Display mode: 0=Normal, 1=Dynamic (dynamic area takes priority over programs) |

Connect to controller card via broadcast mode.

### 6.4 CreateClient

```csharp
public static extern uint CreateClient(byte[] led_ip, uint led_port, bx_5k_card_type card_type, int tmout_sec, int mode, CallBackClientClose pCloseFunc);
```

| Parameter | Description |
| --- | --- |
| led_ip | Controller IP |
| led_port | Port number |
| card_type | Controller card type (enum) |
| tmout_sec | Connection timeout in seconds |
| mode | Display mode: 0=Normal, 1=Dynamic |
| pCloseFunc | Callback function, set to null |

Connect to controller via network fixed IP mode.

### 6.5 CreateTcpModbus

```csharp
public static extern uint CreateTcpModbus(byte[] led_ip, bx_5k_card_type card_type, CallBackClientClose pCloseFunc);
```

| Parameter | Description |
| --- | --- |
| led_ip | Controller IP |
| card_type | Controller card type (enum) |
| pCloseFunc | Callback function, set to null |

Connect via network Modbus mode. **[Not supported for use]**

### 6.6 CreateComClient (RS485/Serial)

```csharp
public static extern uint CreateComClient(byte com, uint baudrate, bx_5k_card_type card_type, int mode, ushort ScreenID);
```

| Parameter | Description |
| --- | --- |
| com | COM port number |
| baudrate | Baud rate |
| card_type | Controller card type (enum) |
| mode | Display mode: 0=Normal, 1=Dynamic |
| ScreenID | Screen ID |

Connect to controller via serial port. Set COM port number, baud rate, controller type, and screen ID.

### 6.7 CreateComModbus

```csharp
public static extern uint CreateComModbus(byte com, uint baudrate, serial_parity Parity, serial_databits DataBits, serial_stopbits StopBits, bx_5k_card_type card_type, ushort ScreenID);
```

| Parameter | Description |
| --- | --- |
| com | COM port number |
| baudrate | Baud rate |
| Parity | Serial parity mode (enum serial_parity) |
| DataBits | Serial data bits (enum serial_databits) |
| StopBits | Serial stop bits (enum serial_stopbits) |
| card_type | Controller card type (enum) |
| ScreenID | Screen ID |

Connect via serial Modbus mode.

### 6.8 Destroy

```csharp
public static extern void Destroy(uint dwHand);
```

| Parameter | Description |
| --- | --- |
| dwHand | Return value from connection function |

Destroy the communication connection.

### 6.9 SetTimeOut

```csharp
public static extern void SetTimeOut(uint dwHand, uint nSec);
```

| Parameter | Description |
| --- | --- |
| dwHand | Return value from connection function |
| nSec | Timeout in seconds |

### 6.10 CON_PING

```csharp
public static extern int CON_PING(uint dwHand);
```

| Parameter | Description |
| --- | --- |
| dwHand | Return value from connection function |

If ping succeeds, communication with the controller is working.

### 6.11 CON_ReSet

```csharp
public static extern int CON_ReSet(uint dwHand);
```

Reset. After receiving the system reset command, the controller erases all data files except Firmware, then resets the CPU.

### 6.12 CON_ControllerStatus

```csharp
public static extern int CON_ControllerStatus(uint dwHand, byte[] pStatus, ref ushort len);
```

| Parameter | Description |
| --- | --- |
| dwHand | Return value from connection function |
| pStatus | Status data (see code for controller query status) |
| len | Set default to 0 |

Query the controller's current graphic programs (count and names), dynamic programs (list and count), power status, brightness value, and controller time.

### 6.13 CON_SystemClockCorrect

```csharp
public static extern int CON_SystemClockCorrect(uint dwHand);
```

Synchronize the controller's system clock.

### 6.14 CON_SetScreenID

```csharp
public static extern int CON_SetScreenID(uint dwHand, ushort newScreenID);
```

Set the controller's screen ID.

### 6.15 CON_ReadScreenID

```csharp
public static extern int CON_ReadScreenID(uint dwHand, ref ushort pScreenID);
```

Read the controller's screen ID.

### 6.16 SCREEN_ForceOnOff

```csharp
public static extern int SCREEN_ForceOnOff(uint dwHand, byte OnOffFlag);
```

| Parameter | Description |
| --- | --- |
| dwHand | Return value from connection function |
| OnOffFlag | 1=On, 2=Off |

Force the screen on or off.

### 6.17 SCREEN_TimeTurnOnOff

```csharp
public static extern int SCREEN_TimeTurnOnOff(uint dwHand, byte[] pTimer, int nGroup);
```

| Parameter | Description |
| --- | --- |
| dwHand | Return value from connection function |
| pTimer | Timer: on-time (BCD, hour+minute) + off-time (BCD, hour+minute) |
| nGroup | Group number |

### 6.18 SCREEN_SetBrightness

```csharp
public static extern int SCREEN_SetBrightness(uint dwHand, byte BrightnessType, byte CurrentBrightness, byte[] BrightnessValue);
```

| Parameter | Description |
| --- | --- |
| dwHand | Return value from connection function |
| BrightnessType | 0x01=Force brightness, 0x02=Timed brightness |
| CurrentBrightness | Current brightness (0-15, 15=max). Valid when forcing. |
| BrightnessValue | 48-byte brightness table for timed mode (one per 30-min slot) |

### 6.19 SCREEN_LockProgram

```csharp
public static extern int SCREEN_LockProgram(uint dwHand, byte LockFlag, byte StoreMode, byte[] ProgramFileName);
```

| Parameter | Description |
| --- | --- |
| dwHand | Return value from connection function |
| LockFlag | 1=Lock, 0=Unlock |
| StoreMode | Default 0 |
| ProgramFileName | Current graphic program name |

Lock or unlock the current graphic program.

### 6.20 SCREEN_DelDynamicArea

```csharp
public static extern int DelDynamicArea(uint dwHand, byte DeleteAreaId);
```

Delete the specified dynamic area.

### 6.21 SCREEN_SendDynamicArea

```csharp
public static extern int SCREEN_SendDynamicArea(uint dwHand, bx_5k_area_header header, ushort TextLen, byte[] AreaText);
```

| Parameter | Description |
| --- | --- |
| dwHand | Return value from connection function |
| header | Struct bx_5k_area_header - dynamic area data parameters |
| TextLen | Dynamic area data length |
| AreaText | Dynamic area data |

Send a dynamic area program. Content is not retained after power off.

### 6.22 OFS_Formatting

```csharp
public static extern int OFS_Formatting(uint dwHand);
```

Format the controller data. **Use with caution.**

### 6.23 OFS_DeleteFile

```csharp
public static extern int OFS_DeleteFile(uint dwHand, ushort FileNumber, byte[] pFileNameList);
```

| Parameter | Description |
| --- | --- |
| dwHand | Return value from connection function |
| FileNumber | 1=delete specific program, 0=delete all programs |
| pFileNameList | Program name to delete, or null if deleting all |

### 6.24 OFS_SendFileData

```csharp
public static extern int OFS_SendFileData(uint dwHand, byte overwrite, byte[] pFileName, ushort DisplayType, byte PlayTimes, byte[] ProgramLife, byte ProgramWeek, byte ProgramTime, byte[] Period, byte AreaNum, byte[] AreaDataList, int AreaDataListLen);
```

| Parameter | Description |
| --- | --- |
| dwHand | Return value from connection function |
| overwrite | Default 1 |
| pFileName | File name: PXXX (XXX = file number in ASCII) |
| DisplayType | Program play mode: 0=Sequential |
| PlayTimes | Repeat count, default 1 |
| ProgramLife | Validity period: 8 bytes, all 0xFF = always valid |
| ProgramWeek | Day-of-week attribute: 1 = all days |
| ProgramTime | Timed play parameter: non-0 = not timed |
| Period | Play period: null = all day |
| AreaNum | Number of areas |
| AreaDataList | Area data (see area data format) |
| AreaDataListLen | Area data length |

Send a graphic program. Content is retained after power off.

### 6.25 OFS_SendFontData

```csharp
public static extern int OFS_SendFontData(uint dwHand, byte overwrite, byte[] pFileName, byte FontWidth, byte FontHeight, byte[] LibData, int LibData_len, byte FontEncode, CloseFunc pCloseFunc);
```

Send font library data to the controller.

### 6.26 OFS_SendScreenData

```csharp
public static extern int OFS_SendScreenData(uint dwHand, byte overwrite, byte[] pFileName, ushort Address, byte Baudrate, ushort ScreenWidth, ushort ScreenHeight, byte color, byte MirrorMode, byte OE, byte DA, byte RowOrder, byte FrePar, byte OEAngle, byte CommTimeout);
```

Send screen configuration data.

### 6.27 OFS_EndSendMultiFiles

```csharp
public static extern int OFS_EndSendMultiFiles(uint dwHand);
```

End multi-file sending.

## Appendix

### Controller Types

```csharp
public enum bx_5k_card_type : byte
{
    BX_Any   = 0xFE,  // Wildcard
    BX_5K1   = 0x51,
    BX_5K2   = 0x58,
    BX_5MK2  = 0x53,
    BX_5K1Q_YY = 0x5C,
    BX_6K1   = 0x61,
    BX_6K2   = 0x62,
    BX_6K3   = 0x63,
}
```

### Serial Data Bits

```csharp
public enum serial_databits : byte
{
    COM_4BITS = 4,
    COM_5BITS = 5,
    COM_6BITS = 6,
    COM_7BITS = 7,
    COM_8BITS = 8,
}
```

### Serial Parity

```csharp
public enum serial_parity : byte
{
    COM_NOPARITY    = 0, // No parity
    COM_ODDPARITY   = 1, // Odd parity
    COM_EVENPARITY  = 2, // Even parity
    COM_MARKPARITY  = 3, // Mark parity
    COM_SPACEPARITY = 4, // Space parity
}
```

### Serial Stop Bits

```csharp
public enum serial_stopbits : byte
{
    COM_ONESTOPBIT   = 0, // 1 stop bit
    COM_ONE5STOPBITS = 1, // 1.5 stop bits
    COM_TWOSTOPBITS  = 2, // 2 stop bits
}
```

### Area Header Struct

```csharp
public struct bx_5k_area_header
{
    public byte AreaType;
    public short AreaX;
    public short AreaY;
    public short AreaWidth;
    public short AreaHeight;
    public byte DynamicAreaLoc;
    public byte Lines_sizes;
    public byte RunMode;
    public short Timeout;
    public byte Reserved1;
    public byte Reserved2;
    public byte Reserved3;
    public byte SingleLine;
    public byte NewLine;
    public byte DisplayMode;
    public byte ExitMode;
    public byte Speed;
    public byte StayTime;
    public int DataLen;
}
```

### Area Data Format

| Parameter | Length | Default | Description |
| --- | --- | --- | --- |
| AreaType | 1 | 0x00 | Area type |
| AreaX | 2 | | Area X coordinate, in bytes (8 pixels) |
| AreaY | 2 | | Area Y coordinate, in bytes (8 pixels) |
| AreaWidth | 2 | | Area width, in bytes (8 pixels) |
| AreaHeight | 2 | | Area height, in bytes (8 pixels) |
| DynamicAreaLoc | 1 | 0xFF | Dynamic area number (only for dynamic areas, numbered from 0) |
| Lines_sizes | 1 | | Line spacing |
| RunMode | 1 | | Dynamic area run mode: 0=Loop, 1=Stop on last page, 2=Loop with timeout delete |
| Timeout | 2 | | Dynamic area timeout in seconds |
| Reserved | 3 | 0x00 | Reserved |
| SingleLine | 1 | 0x02 | Single line: 0x01=Yes, 0x02=Multi-line |
| NewLine | 1 | | Auto line break: 0x01=Manual, 0x02=Auto |
| DisplayMode | 1 | | Display effect: 0x01=Static, 0x02=Fast appear, 0x03=Move left, 0x04=Move right, 0x05=Move up, 0x06=Move down |
| ExitMode | 1 | 0x00 | Exit mode |
| Speed | 1 | | Display speed: 0x00=Fastest, 0x18=Slowest |
| StayTime | 1 | | Stay time, unit = 0.5s |
| DataLen | 4 | | Data length (including line break and color escape parameters) |

### Contact Information

Shanghai ONBON Technology Co., Ltd. (Headquarters)
Address: 7th Floor, Building 88, No. 1199 Qinzhou North Road, Xuhui District, Shanghai
Phone: 021-64554198, 021-64554199

ONBON (Jiangsu) Opto-Electronic Industrial Co., Ltd. (Kunshan Base)
Address: No. 1299 Fuchunjiang Road, Development Zone, Kunshan, Jiangsu
Phone: 0512-36912677, 0512-36912688, 0512-36912699

**Development Support Email: dev@onbonbx.com**
