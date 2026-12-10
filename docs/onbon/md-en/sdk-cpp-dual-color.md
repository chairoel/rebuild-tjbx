# Content from https://doc.onbonbx.com/zh/dual/c/

C/C++ SDK - ONBON Docs

# C/C++ SDK User Guide - Single/Dual Color Series

## 1. Platform Support

This project is written in pure C++. Therefore, it can run on Windows and Linux platforms. This document mainly covers the development instructions for the dynamic link library (C++). For protocol development, please use the protocol documentation we provide. If you want to quickly develop a simple control software, we recommend reading this document in the following order before developing:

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

Before connecting the controller to the system using the dynamic library, you must first use our LedshowTW software to configure the controller's address, communication baud rate, network IP (if Ethernet port available), port address (if Ethernet port available), scan mode, etc. After configuration, you can connect to the system using this dynamic library and set other display parameters, information, and commands.

## 5. API Calling Sequence

### 5.1 General Order

API calling flow:

```
1. bxDual_InitSdk                          — Initialize SDK
2. Choose: Update Program OR Update Dynamic Area?

   For Programs:
   bxDual_program_setScreenParams_G56      — Set screen parameters
   bxDual_program_addProgram               — Add program
   bxDual_program_AddArea                  — Add area
   bxDual_program_picturesAreaAddTxt       — Add text content
   bxDual_program_pictureAreaAddPic        — Add image content
   bxDual_program_timeAreaAddContent       — Add time content
   bxDual_program_timeAreaAddAnalogClock   — Add clock face content
   bxDual_program_IntegrateProgramFile     — Integrate program file
   bxDual_cmd_ofsStartFileTransf           — Start OFS file transfer
   bxDual_cmd_ofsEndFileTransf             — End OFS file transfer
   bxDual_program_deleteProgram            — Delete program

   For Dynamic Areas:
   bxDual_dynamicArea_AddAreaWithTxt_5G    — Add dynamic area with text

3. bxDual_releaseSdk                       — Release SDK
```
