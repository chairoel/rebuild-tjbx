# Content from https://doc.onbonbx.com/zh/k/k/

Development Guide - ONBON Docs

# Development Guide - Font Card Series

## 1. Is the Controller Model You Chose Correct?

### 1.1 What is a Font Card

A font card is an LED controller with built-in font library files. This type of controller is suitable for smaller screens that display only text, but require high communication efficiency.

The BX-5K/6K series font card controllers have multiple built-in Chinese and English font libraries and support dynamic information refresh. They can be widely used for secondary development in industrial applications, equipment integration, vehicle-mounted displays, smart bus stop signs, and cluster display systems.

The BX-6K-YY series voice font cards support Chinese and English voice playback functionality, provide font library real-time communication protocol, are compatible with the 6K protocol, and are designed based on the font library model for applications requiring frequent information updates. The open communication protocol simplifies development difficulty, allowing users to add Chinese and English voice playback functionality on top of all BX-6K font card controller features. It is targeted at various LED display voice playback application areas, flexibly meeting users' secondary development needs.

### 1.2 Difference Between Font Cards and Graphic Cards

Compared to font cards, graphic cards can support both image and text display. For font cards, since font library files need to be pre-downloaded and the controller's storage capacity is limited, the controller can support fewer text types simultaneously. However, for font cards, only the character encoding (GB2312/ASCII, etc.) needs to be sent when issuing commands, so the communication data volume is very small and efficiency is high.

For graphic cards, all text needs to be converted to images, then converted to dot matrix for transmission. Therefore, there are no restrictions on the fonts to be displayed. However, the communication data volume is relatively large, and communication efficiency is relatively low.

### 1.3 Font Card Parameter Table

| # | Model | Ethernet | Serial | Voice | Dynamic Areas | Normal Areas |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | BX-5K1 | × | √ | × | 5 | 10 |
| 2 | BX-5K2 | × | √ | × | 5 | 10 |
| 3 | BX-5MK1 | Supported | Not supported | Not supported | 5 | 10 |
| 4 | BX-5MK2 | Supported | Not supported | Not supported | 5 | 10 |
| 5 | BX-5K1Q-YY | Supported | Supported | Supported | 5 | 10 |
| 6 | BX-6K1 | Supported | Supported | Not supported | 5 | 10 |
| 7 | BX-6K2 | Supported | Supported | Not supported | 5 | 10 |
| 8 | BX-6K3 | Supported | Supported | Not supported | 5 | 10 |
| 9 | BX-6K1-YY | Supported | Supported | Supported | 5 | 10 |
| 10 | BX-6K2-YY | Supported | Supported | Supported | 5 | 10 |
| 11 | BX-6K3-YY | Supported | Supported | Supported | 5 | 10 |

## 2. Development Materials

### 2.1 How to Choose Development Method?

For BX-5K/6K controllers, we can provide communication protocols and corresponding SDK development packages.

Typically, we recommend you use the SDK directly for development. For situations where the SDK cannot be used, you can use the communication protocol for development.

For example: when the development platform is a microcontroller, PLC, etc.

### 2.2 Communication Protocol

The BX-5K/6K communication protocol can be downloaded from the following address:

BX-5K/6K protocol

### 2.3 SDK and Demo

| # | Language | Operating System |
| --- | --- | --- |
| 1 | JAVA | Windows/Linux/Android/iMac |
| 2 | C/C++ | Windows 32bit/64bit |
| 3 | C# | Windows 32bit/64bit |

## 3. Development Auxiliary Tools

The all-in-one software we provide can be used to debug and configure font series controllers. Download player.exe.

### 3.1 How to Add a Controller

After installing the software, select the "Content" tab and click "Offline Add Screen", as shown: Enter the relevant information based on your chosen controller, select K series, and click Add to complete screen addition after entering the information.

### 3.2 How to Set Controller IP

Select the "Device" tab and click "Communication", as shown: Set the relevant IP information based on your network environment.

### 3.3 How to Verify Data is Normal

Select the "Tools" tab and click "Command Parser", as shown:

### 3.4 How to Verify CRC

Select the "Tools" tab and click "CRC Check", as shown:

### 3.5 How to Create Font Libraries

Select the "Tools" tab and click "Font Creation", as shown:
