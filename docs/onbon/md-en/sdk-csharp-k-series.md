# Content from https://doc.onbonbx.com/zh/k/csharp/

C# SDK - ONBON Docs

# C# SDK User Guide - Font Card Series

## 1. Platform Support

This project uses C++ written interfaces with C# wrappers. Therefore, it can run on Windows platform. This document mainly covers the development instructions for the dynamic link library (C#). For protocol development, please use the protocol documentation we provide. If you want to quickly develop a simple control software, we recommend reading this document in the following order before developing:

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

## 3. Display Initialization Instructions

Before connecting the controller to the system using the dynamic library, you must first use our LedshowZK2017 software to configure the controller's address, communication baud rate, network IP (if Ethernet port available), port address (if Ethernet port available), scan mode, etc. After configuration, you can connect to the system using this dynamic library and set other display parameters, information, and commands according to the previously configured parameters.

## 4. API Calling Sequence

### 4.1 General Order

Before executing other operations, first execute InitSDK to initialize the dynamic library, then select the communication mode and set parameters for the chosen mode. Connect to the controller (broadcast mode: CreateBroadCast, network fixed IP mode: CreateClient, network modbus mode: CreateTcpModbus, RS485 bus mode: CreateComClient, serial modbus mode: CreateComModbus), and set the network timeout using SetTimeout.

After that, you can execute:
- **Graphic programs**: Send program (OFS_SendFileData), Delete program (OFS_DeleteFile), Lock/Unlock program (SCREEN_LockProgram)
- **Dynamic area programs**: Send program (SCREEN_SendDynamicArea), Delete program (SCREEN_DelDynamicArea)
- **Power control**: Force On/Off (SCREEN_ForceOnOff), Timed On/Off (SCREEN_TimeTurnOnOff), Cancel Timed On/Off (SCREEN_CancelTimeOnOff)
- **Firmware query**: Check firmware (CON_CheckCurrentFirmware), Activate firmware (CON_FirmwareActivate)
- **Controller status**: CON_ControllerStatus
- **Other**: Brightness adjustment (SCREEN_SetBrightness), Reset (CON_Reset), Ping (CON_PING), Time sync (CON_SystemClockCorrect)

## 5. Dynamic Library Interface Documentation

You can read the K series C# dynamic library interface documentation at the following link:

K C# Interface Documentation
