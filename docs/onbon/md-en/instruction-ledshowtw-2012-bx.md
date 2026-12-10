# Instruction for working with “LEDshowTW 2012”

For controlling monochrome scrolling signs built from standard 16×32 cm modules, using 5th-series BX controller boards.

www.ledimpressgroup.com  
www.onbonbx.ru

This is an English rewrite of the wording in `documents-archivy-instrukchiya_BX.pdf`. Screenshots, wiring diagrams, and button icons are left out. Names of buttons and menu items are kept as they appear in the software.

## Board types and models, and their maximum resolution

### BX-5A0

1 color, 16 KB  
1024×16, 512×32, 320×48, 256×64

COM port. Up to 4 standard modules in height, up to 10 meters in length.

### BX-5A2

1 color, 64 KB  
3200×16, 2048×32, 1344×48, 1024×64

COM port. Also up to 4 standard modules in height, but the line length is increased to 30 meters.

### BX-5A3

1 color, 128 KB  
3200×32, 2048×64, 1536×96, 1024×128

COM port. Requires an additional HUB. A board with a powerful processor, for large displays of up to 8 standard modules in height, with the line length increased to 30 meters.

### BX-5UT

1 color, 8 KB  
512×16, 256×32

The least expensive solution for small lines of up to 2 modules. USB port. The most compact board.

### BX-5U0

1 color, 64 KB  
1024×16, 512×32, 320×48, 256×64

USB port. Up to 4 standard modules in height, line length up to 10 meters.

### BX-5U3

1 color, 128 KB  
3200×32, 2048×64, 1536×96, 1024×128

USB port. Requires an additional HUB. A board with a powerful processor, for large displays of up to 8 standard modules in height, with the line length increased to 30 meters.

### BX-5M2

1 color, 128 KB  
3200×16, 3200×32, 2688×48, 2048×64

### BX-5E3

1 color, 1024 KB. Control over an Ethernet network.  
4096×128, 2048×256

### BX-5A2 & WiFi

1 color, 64 KB  
3200×16, 2048×32, 1344×48, 1024×64

WiFi. Up to 4 standard modules in height, with the line length increased to 30 meters.

To add modules in height, an additional hub is required:

1. Hub 128. For lines from 65 pixels in height up to 128.
2. Hub 256. For lines from 65 pixels in height up to 256.

Wiring diagrams for the network cable and for the RS232 and RS485 connectors are on www.ledimpressgroup.com.

## After installation

After installing the program, launch the shortcut from the desktop.

### Program interface

1. Menu window
2. Program window
3. Editing window
4. Preview window

### Menu — File

- Create a new programming file
- Open a programming file
- Save a programming file

Alternative buttons are shown in the software.

### Menu — Edit

- Create a new program
- Create a picture/text zone
- Create a text zone
- Create an animation zone
- Create a clock-face zone
- Create a date/time zone
- Create a timer zone
- Delete the selected zone

Alternative buttons are shown in the software.

### Menu — Common commands

- Brightness adjustment
- Synchronize time with the computer
- Automatic synchronization time
- Turn the display on
- Turn the display off
- Display power-off timer
- Lock the display
- Unlock the display

Brightness is adjusted in two ways:

- Manual setting, where the brightness scale is set by hand from 0 to 16.
- Timer setting, where a time is set for each brightness level.

After changing the brightness parameters, press **Setup** so that the changes take effect.

### Menu — Settings

- Display configuration settings
- Reset settings

To open the configuration settings, press the corresponding button in the menu. When the password prompt appears, enter `168` and press **OK**.

Choose the required parameters from the drop-down lists. In most cases, change:

- the controller (board): series and model
- the connection mode (serial port, network transfer, or GPRS)
- the port number, if the connection is through a port
- the width and height of the display

After changing all parameters, press **Write parameters** if the display is connected to the computer. If it is not connected, press **Close**.

To read the current parameters back from a display that is already running, press **Read-back parameters**, then **Close**.

## Editing program settings

- Alignment
- Program preview
- Playback order
- Playback time
- Start and end date of playback
- Start and end time of playback
- Days of the week for playback
- Choice of border (frame) type and parameters for the whole screen

## Creating a scrolling-text program

First create a new programming file by pressing the corresponding button.

Name the program, for example “Line”.

Then right-click the program name. A new submenu appears. Click **Add Picture/Text Zone**.

You can also press the button in the top menu to create a text zone (scrolling line), as described earlier.

When a picture/text zone is created, a new zone appears. You can:

1. Align the picture/text zone to the left, right, top, or bottom of the screen.
2. Set the zone position by width and height.
3. Set the picture/text zone size (width and height).
4. Open a prepared text or picture in `*.txt`, `*.rtf`, `*.bmp`, or `*.jpg` format.
5. Create text in the built-in editor.
6. Create a table.
7. Choose the text display method (effect) and its speed.
8. Create and edit a dynamic frame for the current zone.
9. Preview the result.
10. Delete the selected text or picture.

Width, height, and position can also be edited with the mouse in the preview window by moving, enlarging, or shrinking the selected frame.

Press **Create text** (5). Type the required text, choose the font, its height, and the spacing between letters and lines. Then close the window and edit the zone width, height, and position (2–3).

Next, choose the effect and speed (7). For an ordinary scrolling line that runs from right to left, choose the effect **Continuos move left**.

Press **Preview** (9). If everything was done correctly, the preview shows the text running from right to left.

### Several zones on one screen

To combine several zones on one screen, keep the zones from overlapping. Add a couple more zones: another text zone and the current time. Press **Picture/Text** and **Time** in the top menu.

Two new zones appear in the preview window, on top of the text created earlier.

Then reduce the width of the original text: select it and drag the left edge point to the right so there is room for the new zones.

Open the **Picture/Text2** tab to edit the second text. Open the **Time-1** tab to change how the time is displayed.

## Time / date / day of the week

You can:

1. Align the time zone to the left, right, top, or bottom of the screen.
2. Set the zone position by width and height.
3. Set the zone size (width and height).
4. Set the font and the font height.
5. Create static text.
6. Apply a time correction.
7. Show or hide the date (date format is in the drop-down list).
8. Show or hide the day of the week (day format is in the drop-down list).
9. Show or hide the time (clock format is in the drop-down list).
10. Create and edit a dynamic frame for the current zone.
11. Preview the result.

Width, height, and position can be edited with the mouse in the preview window by moving, enlarging, or shrinking the selected frame.

After setting the time display parameters, press the preview button (11).

To synchronize the computer’s time with the display, press the corresponding button in the top menu.

To send the program directly to the display, press the corresponding button in the top menu.

### Another example

Make a program that shows, in order: a scrolling line, then the current time, then a name or a logo.

This program can also show the time and date as an analog clock face. To insert a clock-face zone, press the corresponding button in the top menu.

## Alternating programs

Create a new program file by pressing **New** in the top menu.

To show three pieces of information in turn on the display, create 3 programs. Rename the subprograms so they are easy to tell apart, as described on page 6.

Creating a new program file automatically creates one new program. Press **General program (Create program)** two more times.

On the **Line** tab, create a **Picture/Text** zone. Type the text, set the zone size and position, and set the font, effect, and text speed, as described on page 6 of this instruction.

On the **Time** tab, create a **Time** zone. Set the font, the time format, and the zone size and position, as described on the previous page.

Because the time display would otherwise run forever, limit how long this information stays on screen. Suppose the time should be shown for 5 seconds. Open the **Time** tab. At the bottom, in the program parameters, change the playback time from 255 seconds to 5 seconds.

Then, on the **Logo** tab, create a **Picture/Text** zone. Load a prepared logo in `*.bmp` or `*.jpg` format, or type the company name. Set the parameters and the zone size and position.

To synchronize the computer’s time with the display, press the corresponding button in the top menu.

To send the program directly to the display, press the corresponding button in the top menu.

## Animation zone

- Open a prepared animation file in `*.avi`, `*.gif`, or `*.swf` format
- Create animated text
- Playback speed
- Insert a dynamic frame

In the animation zone you can:

1. Insert a prepared file in `*.avi`, `*.gif`, or `*.swf` format and change its playback speed.
2. Insert animated text by pressing **Animation** in the editing window. In the new window, type a word or a sentence of up to 25 characters in the **text** field. Choose the font and its parameters. Then, in **showstyle**, choose the text animation effect.

## Temperature and humidity zone

Use this only when a sensor is connected to the controller board.

To add a temperature or humidity zone, the buttons must be shown first. Open the display configuration settings.

Press the corresponding button in the menu. When the password prompt appears, enter `888` and press **OK**.

Set the display parameters as described on page 4. At the bottom of the window, tick **Show advanced configuration function**. Save and close the window.

An extra **Advanced Configuration** button then appears in the top menu. In it, choose **Sensors Configuration**.

In the window that appears, select **Temperature zone** and **Humidity zone**, then press **OK**.

New buttons are added to the zone menu at the top:

- Add temperature zone
- Add humidity zone

### Temperature zone settings

- Zone position by width and height
- Zone width and height
- Dynamic frame
- Font settings

1. Sensor type (temperature only, or temperature/humidity)
2. Temperature unit (Celsius or Fahrenheit)
3. Number format (integer or decimal)
4. Temperature correction

### Humidity zone settings

- Zone position by width and height
- Zone width and height
- Dynamic frame
- Font settings

1. Sensor type. Set this to **II-Temp and hum sensor** (temperature/humidity).
2. Number format (integer or decimal)
3. Humidity correction

## Sending finished programs to the display

Different BX board series use different ways to send data to the display.

### BX series A and E

BX-5A0, BX-5A2, BX-5A3, BX-5E3

Data is sent through the computer’s COM port while the program is open. After the programs for the display are prepared, press the corresponding button in the top menu.

### BX series U

BX-5UT, BX-5U0, BX-5U3

Data is sent with a USB flash memory card (an ordinary flash drive formatted as FAT32). After the programs for the display are prepared, insert the flash drive into the USB port and press the corresponding button in the top menu.

A window opens. Press **SAVE**.

After the data is written to the flash drive, a message appears in the information field at the bottom of the window. Then close the window.

Remove the flash drive and insert it into the display. Wait 2–3 seconds, then remove the flash drive. The information is already on the display.

To synchronize the computer’s time and date with the display, tick **Correction time** and enter the time difference. Measure the time from pressing Save until the flash drive is inserted into the display. The manual labels this note **BX-5A2 & WiFi**.

### BX series M and E

BX-5M2, BX-5E3

Data is sent over Ethernet (a network) while the program is open.

In the display configuration settings (page 4), on the **Network setup** tab, enter the network connection parameters. Ask the system administrator for these.

After the programs for the display are prepared, press the corresponding button in the top menu.

### BX series A with WiFi

BX-5A2 & WiFi

Data is sent over WiFi while the program is open.

In the display configuration settings (page 4), on the **WiFi settings** tab, enter the WiFi connection parameters. Ask the system administrator for these.

Within 50 m of the display, a wireless network with a BX device will be found. Connect to that wireless network before sending data.

After the programs for the display are prepared, press the corresponding button in the top menu.

## IR remote for BX controller boards

For models BX-5A0, BX-5A2, and BX-5A2 & WiFi.

- Turn the display on / off
- Increase brightness
- Decrease brightness
- Return to programs
- Next program
- Previous program
- Select a program by number (order)
- Display test
- Play / pause
- Programs in order (in sequence)
