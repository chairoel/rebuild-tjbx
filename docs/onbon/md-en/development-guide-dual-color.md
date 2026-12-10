# Content from https://doc.onbonbx.com/zh/dual/dual/

Development Guide - ONBON Docs

# Development Guide - Single/Dual Color Series

The ONBON single/dual color series includes all 5th and 6th generation controllers.

The 5th generation controllers mainly include:

BX-5A/BX-5M/BX-5E and XW series controllers

The 6th generation controllers mainly include:

BX-6A/BX-6M/BX-6E/BX-6Q series controllers

Note: The 6th generation controllers are upgraded versions of the 5th generation. New projects are recommended to use 6th generation controllers. However, since the 5th generation controllers are widely used in the market, we will continue to supply them long-term.

## 1. Must Read Before Development

### 1.1 About Dynamic Areas

If your application requires frequent refresh of display content, please read this section carefully!

Based on the storage medium, we divide the content displayed on the controller into two categories: Normal Programs (data stored in flash) and Dynamic Areas (data stored in RAM). Normal programs can include various areas: time areas, sensor areas, text/graphic areas, etc.

Normal programs are stored in the controller's flash memory. Their content is retained after power loss, but since flash memory has a limited write life of only 100,000 cycles, it cannot be used for high-frequency updates, such as: parking space information, real-time external sensor status updates, real-time bus route status updates, etc.

Dynamic areas are completely independent of normal programs. Their content can be updated individually by area. They can be played together with normal programs or played separately. The key feature is that content is stored in RAM with no write cycle limit, but content is lost on power off. They are typically used for scenarios requiring frequent information updates.

Not all controllers support dynamic areas. The controller models that currently support dynamic areas are:

BX-5E/BX-6E/BX-6Q series

### 1.2 Network Communication Modes

For network communication, our SDK provides two communication modes:

a. Client mode

In this mode, the SDK acts as the client and the controller acts as the server. The controller's IP address and port are fixed, and the SDK actively initiates the connection to the controller. This mode is typically used when the SDK and controller are on the same local network.

b. Server mode

In this mode, the SDK acts as the server and the controller acts as the client. The SDK server's IP address is fixed, and the controller actively connects to the server and maintains a persistent connection. The controller has an automatic reconnection mechanism after disconnection. This mode is typically used for WAN or GPRS/3G/4G wireless communication scenarios.

## 2. Available Development Packages

For 5th/6th generation single/dual color controllers, we can provide the following development packages and demos:

| # | Language | Operating System |
| --- | --- | --- |
| 1 | JAVA | Windows/Linux/Android/iMac |
| 2 | C++ | Windows/Linux |
| 3 | C# | Windows |
| 4 | VB | Windows |
| 5 | Delphi | Windows |

> Note: For different Linux distributions, the SDK may need to be recompiled. In this case, you can contact us for support. You may need to provide the corresponding compilation toolchain.

## 3. FAQ

### 3.1 How to Query and Upgrade Firmware
