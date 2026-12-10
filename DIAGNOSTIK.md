# Diagnostik serial TJBX — 9–10 Desember 2026

Laporan investigasi kegagalan komunikasi antara `TJBX.Rebuild.exe` dan panel LED ONBON BX-5U1 lewat adapter USB-RS485.

## Kesimpulan (update 10 Des)

## ✅ SOLVED — 10 Des 2026

**Root cause**: Frame OFS yang salah di semua tool probe diagnostik. **Bukan hardware, bukan adapter RS-485, bukan RTS direction control.**

4 bug frame format ditemukan dan diperbaiki:

| Bug | Nilai Salah (Probe) | Nilai Benar (TJBX) |
|-----|---------------------|---------------------|
| CRC16 initial | `0xFFFF` (Modbus) | `0` (CRC-16/ARC) |
| Body Ping | 2 byte `{A2,00}` | 5 byte `{01,A2,00,00,00}` |
| SrcAddr | `{00,80}` | `{00,00}` |
| DeviceType | `{52,05}` | `{55,02}` (=597=BX-5U1) |

Juga ditemukan konfigurasi `TJBX.txt` production tidak sesuai panel test (COM5→COM3, DeviceType, dimensi).

**Hasil akhir**: `TJBX.Rebuild.exe` berhasil mengirim teks "Test Transjakarta" ke panel LED BX-5U1 via COM3 RS-485 menggunakan `.NET SerialPort` standar.

## Setup

| Komponen | Detail |
|---|---|
| Panel | ONBON BX-5U1 (dual color, merah-hijau) |
| Adapter 1 | USB-to-RS485, chip FTDI FT232R + SP485EE (VID\_0403, PID\_6001), `COM3` |
| Adapter 2 | USB-to-RS485, chip CH340 + SP485EE, `COM4` (ditambah 10 Des) |
| Koneksi | DB9 panel pin 7 (RS485 A/+), pin 8 (RS485 B/−), pin 5 (GND, ditambah 10 Des) |
| IC RS-485 panel | SP485EE — konfirmasi board punya RS-485 (varian BX-5U1 U+S) |
| Software | `TJBX.Rebuild.exe` (compile dari sumber decompile, .NET Framework 3.5) |
| Laptop | Windows 11 Pro 64-bit |

## Pengukuran tegangan

| Pengukuran | Nilai | Keterangan |
|---|---|---|
| Panel RS485, antara A dan B | 3,8V | Sinyal idle RS485 valid. Panel mengemudi bus |
| Adapter RS485, antara A dan B (idle) | <1V | Driver adapter tidak aktif saat idle (normal untuk half-duplex) |

## 1. Logging diagnostik di BxScreen

Ditambahkan logging hex di `BxScreen.Send()`, `_client_DataReceived`, `Connect()`, dan `WriteProgram()`.

### Hasil (DTR=False, RTS=False)
```
  Open COM3 @ 57600 baud...
  COM3 terbuka. DTR=False, RTS=False
Screen 1: SFT. (StartFileTransf)
  TX 42 byte: A5-A5-A5-A5-A5-A5-A5-A5-01-00-00-00-05-00-52-05-00-00-0A-00-00-90-96-42-00-00-00-00-00-00-05-00-9F-FE-79-01-A1-08-00-00-5A-5A
  RX kosong (timeout=True). Panel tidak menjawab.
  Unescape gagal: Arithmetic operation resulted in an overflow.
Screen 1: GAGAL di SFT. Panel tidak menjawab StartFileTransf.
```

### Hasil (DTR=True, RTS=True)
```
  Open COM3 @ 57600 baud...
  COM3 terbuka. DTR=True, RTS=True
Screen 1: SFT. (StartFileTransf)
  TX 42 byte: A5-A5-A5-A5-A5-A5-A5-A5-01-00-00-00-05-00-52-05-00-00-0A-00-00-90-96-15-00-00-00-00-00-00-05-00-9F-FE-2E-01-A1-08-00-00-5A-5A
  RX kosong (timeout=True). Panel tidak menjawab.
```

Langkah pertama protokol (StartFileTransf) gagal karena 0 byte respons.

## 2. Probe serial — Probe.exe

Kirim Ping ke 5 alamat (broadcast `FE-FF`, alamat 1-4) pada 3 baud rate.

### Konfigurasi
- Baud: 57600, 9600, 115200
- Alamat: broadcast (`FE-FF`), `01-00`, `02-00`, `03-00`, `04-00`
- RTS: kedua polaritas (HIGH kirim / LOW kirim)

### Hasil
```
=== Baud 57600 ===
Ping ke FE-FF (42b)... diam (3s timeout).
Ping ke 01-00 (42b)... diam (3s timeout).
Ping ke 02-00 (42b)... diam (3s timeout).
Ping ke 03-00 (42b)... diam (3s timeout).
Ping ke 04-00 (42b)... diam (3s timeout).
Mendengarkan 2 detik... tidak ada data.

=== Baud 9600 ===
(semua diam)

=== Baud 115200 ===
(semua diam)
```

15 kombinasi (3 baud × 5 alamat), semua diam. Pasif mendengarkan juga diam.

## 3. Tes LED adapter — LedTest.exe

Kirim 5 paket dengan jeda 3 detik. Pengguna mengamati LED TX.

### Hasil
```
>>> Kirim #1 dalam 3 detik... TERKIRIM 42 byte. RX: kosong.
>>> Kirim #2 dalam 3 detik... TERKIRIM 42 byte. RX: kosong.
>>> Kirim #3 dalam 3 detik... TERKIRIM 42 byte. RX: kosong.
>>> Kirim #4 dalam 3 detik... TERKIRIM 42 byte. RX: kosong.
>>> Kirim #5 dalam 3 detik... TERKIRIM 42 byte. RX: kosong.
```

**LED TX berkedip** setiap kali kirim. Adapter mengirim data ke bus. Data keluar, tidak ada yang masuk.

## 4. Probe mendalam — DeepProbe.exe

8 konfigurasi port berbeda, polling ketat 5 detik per konfigurasi.

| # | Konfigurasi | Hasil |
|---|---|---|
| 1 | DTR=off, RTS=off, 57600 | Diam. CTS=False, DSR=False, CD=False |
| 2 | DTR=on, RTS=on, 57600 | Diam. CTS=False, DSR=False, CD=False |
| 3 | RTS toggle, 57600 | Diam. CTS=False, DSR=False, CD=False |
| 4 | Handshake=RTS, 57600 | Diam. CTS=False, DSR=False, CD=False |
| 5 | DTR=on, RTS=on, 9600 | Diam. CTS=False, DSR=False, CD=False |
| 6 | DTR=on, RTS=on, 115200 | Diam. CTS=False, DSR=False, CD=False |
| 7 | DTR=on, RTS=off, 57600 | Diam. CTS=False, DSR=False, CD=False |
| 8 | Pasif 10 detik tanpa kirim | Diam. CTS=False, DSR=False, CD=False |

Port tersedia di sistem: hanya `COM3`.

## 5. Probe timing — TimingProbe.exe

Variasi delay antara kirim dan ganti arah RS485.

### Grup A: RTS=HIGH saat kirim
| Post-TX delay | Hasil |
|---|---|
| 0ms | Diam |
| 1ms | Diam |
| 5ms | Diam |
| 10ms | Diam |
| 20ms | Diam |
| 50ms | Diam |
| 100ms | Diam |

### Grup B: RTS=LOW saat kirim (inverted)
| Post-TX delay | Hasil |
|---|---|
| 0-100ms (semua) | Diam |

### Grup C: RTS tetap (auto-direction)
| RTS | Hasil |
|---|---|
| HIGH tetap | Diam |
| LOW tetap | Diam |

### Grup D: Pasif mendengarkan
| RTS | Hasil |
|---|---|
| LOW | Diam |
| HIGH | Diam |

Dijalankan dua kali: sekali dengan polaritas normal, sekali dengan A/B terbalik. Semua diam.

## 6. Polaritas kabel

Kabel A/B dibalik (tukar + dan −) dan semua probe diulang. Hasilnya **sama**: 0 byte di semua konfigurasi.

## Ringkasan variabel yang dicoba

| Variabel | Nilai yang dicoba | Jumlah |
|---|---|---|
| Baud rate | 9600, 57600, 115200 | 3 |
| Alamat tujuan | Broadcast (FE-FF), 01-00, 02-00, 03-00, 04-00 | 5 |
| Polaritas kabel | Normal, terbalik | 2 |
| RTS saat kirim | HIGH, LOW, tetap HIGH, tetap LOW, Handshake.RTS | 5 |
| DTR | On, off | 2 |
| Post-TX delay | 0, 1, 5, 10, 20, 50, 100 ms | 7 |
| Pasif mendengarkan | Tanpa kirim, 2-10 detik | Ya |

**Tidak ada satu pun byte yang masuk.**

## Analisis

### Yang bekerja
1. `COM3` terbuka di semua baud rate dan konfigurasi
2. Adapter mengirim data (LED TX berkedip)
3. Frame Ping yang dikirim sesuai format ONBON BX protocol v5
4. Panel menyala dan mengemudi bus RS485 (tegangan 3,8V terukur)

### Yang tidak bekerja
1. Tidak ada byte yang masuk dari panel ke adapter — di semua konfigurasi
2. Tidak ada data masuk bahkan saat hanya mendengarkan tanpa kirim

### Kemungkinan penyebab (urut dari paling mungkin)

1. **Tidak ada jalur ground bersama** — Hanya 2 kabel (A, B) tanpa GND. Di bus Transjakarta, ground terbagi lewat chassis. Di meja kerja, ground adapter (USB laptop) dan ground panel (power supply panel) mungkin tidak terhubung. Tanpa referensi ground, transceiver RS485 adapter tidak bisa membaca sinyal diferensial.

2. **Adapter RS485 receiver tidak aktif** — Adapter mungkin menggunakan CBUS/TXDEN untuk auto-direction. Jika EEPROM FT232 tidak dikonfigurasi dengan benar, receiver bisa permanen mati. Bisa dicek dengan FTDI FT\_PROG.

3. **Panel tersambung di konektor yang salah** — Konektor belum dikonfirmasi berlabel RS485. BX-5U1 punya beberapa port.

### Yang sudah disingkirkan
- Baud rate salah (dicoba 3 baud rate)
- Alamat controller salah (dicoba broadcast)
- Polaritas RS485 terbalik (dicoba kedua arah)
- Timing direction switch salah (dicoba 7 variasi delay)
- DTR/RTS konfigurasi salah (dicoba semua kombinasi)
- Port tidak terbuka / driver bermasalah (port terbuka, TX LED aktif)

## Langkah selanjutnya

1. **Sambung kabel GND** — Tambahkan kabel ketiga dari GND adapter ke pin 5 DB9 panel (GND). Ini menyediakan referensi ground yang di bus tersedia lewat chassis.

2. **Verifikasi konektor panel** — Pastikan kabel masuk ke pin RS485 yang benar di DB9 BX-5U1 (pin 7 = A, pin 8 = B, pin 5 = GND).

3. **Coba FTDI FT\_PROG** — Periksa konfigurasi EEPROM adapter. Pastikan TXDEN atau direction control terkonfigurasi.

4. **Coba software ONBON** — Download LedshowTW dan coba komunikasi lewat USB untuk memastikan panel berfungsi.

5. **Coba adapter USB-to-RS232 (DB9)** — Sebagai alternatif, pakai adapter RS232 langsung ke DB9 panel (jika pin 2/3/5 DB9 adalah RS232).

## Tool diagnostik

Tool yang dibuat selama investigasi, di-compile ke `build\controller\`:

| File | Fungsi |
|---|---|
| `Probe.exe` | Ping RS485 ke beberapa alamat dan baud rate |
| `LedTest.exe` | Kirim 5 paket dengan jeda 3 detik untuk pengamatan LED |
| `DeepProbe.exe` | 8 konfigurasi port berbeda + pasif 10 detik |
| `TimingProbe.exe` | Variasi timing direction switch RS485 |

Sumber: `tools/Probe.cs`, `tools/LedTest.cs`, `tools/DeepProbe.cs`, `tools/TimingProbe.cs`. Compile dengan:
```
%WINDIR%\Microsoft.NET\Framework\v3.5\csc.exe /nologo /out:build\controller\NamaFile.exe NamaFile.cs
```

## Update 10 Desember 2026

### 7. GND tersambung — masih diam

Kabel GND ditambahkan antara adapter dan panel (pin 5 DB9). Probe diulang dengan adapter FTDI (`COM3`). Hasil: **masih 0 byte di semua konfigurasi**. Dugaan ground bersama disingkirkan.

### 8. IC panel: SP485EE

PCB panel diperiksa. IC transceiver RS-485 pada board adalah **SP485EE** (MaxLinear). Ini mengkonfirmasi board adalah varian **BX-5U1(U+S)** yang memang punya RS-485, bukan BX-5U1 standar (USB-only). Koneksi pin A (6), B (7), dan GND (5) pada SP485EE sudah benar ke DB9.

### 9. Adapter kedua: CH340 (`COM4`)

Adapter USB-RS485 diganti dengan model berbeda (chip CH340 + SP485EE, `COM4`). Probe diulang. Hasil: **sama, 0 byte masuk**. Dua adapter berbeda memberikan hasil identik.

### 10. Loopback test

Tes loopback: kabel dari panel dilepas, A dan B adapter dipendekkan langsung. Dikirim 5 byte di 4 konfigurasi DTR/RTS, dengan dan tanpa toggle RTS setelah kirim.

Hasil: **semua diam** di kedua adapter.

Namun kemudian diketahui bahwa loopback **seharusnya gagal** pada adapter RS-485 half-duplex auto-direction: saat data dikirim, receiver sengaja dimatikan (DE=HIGH, RE̅=HIGH) untuk mencegah echo. Setelah kirim selesai, receiver baru aktif, tapi data echo sudah lewat. Jadi loopback diam **bukan bukti** receiver rusak.

### 11. Sample capture dari sistem bus

File `sample-new-armada-hex-baudrate-57600.txt` dari tangkapan pengirim sebelumnya dianalisis. Berisi 4223 byte, 23+ frame di bus RS-485 pada 57600 baud.

Capture membuktikan:
- Panel **menjawab** StartFileTransf, GetMemVolume, ReadDir, dan WriteFile
- Screen 1, 2, dan 4 aktif dalam capture
- Protokol sesuai TJBX: DeviceType `52 05`, ProtocolVer 5, CmdGroup `A1`/`A2`
- Response preamble 9×A5 (panel mengirim 1 A5 ekstra dibanding TJBX)
- Body response contoh: `00 A0 00 02 00 00 00 00 00`

### 12. Replay frame asli

Frame StartFileTransf **byte-per-byte identik** dari capture dikirim ke panel di meja kerja lewat `COM3`. Dicoba 4 alamat screen (01 00, 02 00, 03 00, 04 00).

```
Screen 1 (01 00): TX 42 byte... RX: diam (3 detik timeout).
Screen 2 (02 00): TX 42 byte... RX: diam (3 detik timeout).
Screen 3 (03 00): TX 42 byte... RX: diam (3 detik timeout).
Screen 4 (04 00): TX 42 byte... RX: diam (3 detik timeout).
```

Semua diam. Frame yang persis berhasil di bus asli, tapi tidak dijawab panel di meja kerja.

### Analisis update

**Yang sudah disingkirkan** (selain yang di atas):
- Ground tidak tersambung — sudah tersambung 10 Des
- Adapter tertentu rusak — dua adapter berbeda, hasil sama
- Frame/protokol salah — frame asli dari capture yang bekerja juga diam
- Koneksi pin RS-485 salah — dikonfirmasi lewat IC SP485EE di panel

**Kemungkinan tersisa**:
1. Kedua adapter tidak bisa receive — EEPROM/hardware wiring DE/RE̅ salah, perlu FT\_PROG
2. Panel perlu konfigurasi via USB sebelum RS-485 aktif
3. Panel rusak di bagian RS-485

### 13. Verifikasi panel via USB — LedshowTW 2017 (10 Des, 18:27)

LedshowTW 2017 V23.08.16.00 diinstall dan panel disambung lewat USB. **Parameters Read-back berhasil!**

| Parameter | Nilai |
|---|---|
| Screen Name | LED00003 |
| **ID** | **3** |
| Controller Series | BX-5 Series |
| Controller Type | **BX-5U1** |
| Sub Type | Common |
| Communication Mode | Serial communication |
| Screen width | **64** |
| Screen height | **16** |
| Screen Color | Single color |
| Color channel | I (R+G) |
| Data Polarity | Negative |
| OE Polarity | High |
| Serial ports | COM3 |
| Baudrate | **57600** |

**Kesimpulan dari verifikasi USB:**
1. ✅ **Panel hidup dan berfungsi** — terbukti via USB read-back
2. ✅ **Panel ID = 3** (alamat `03-00`) — bukan 1 seperti default
3. ✅ **Baud rate 57600** — sesuai dengan yang dicoba di probe
4. ✅ **Screen 64×16** — konfigurasi layar kecil
5. ❌ **RS-485 problem dikonfirmasi di sisi adapter** — panel bisa merespon, tapi kedua adapter USB-RS485 tidak bisa menerima data

### Analisis update (10 Des, 18:27)

Panel dikonfirmasi berfungsi. Masalah RS-485 ada di **adapter**, bukan panel:
- Panel menjawab lewat USB → hardware panel OK
- Panel dikonfigurasi untuk serial COM3 @ 57600 → sesuai dengan probe
- Panel ID = 3 → alamat `03-00` sudah dicoba di probe dan broadcast, tetap diam
- Kesimpulan: kedua adapter USB-RS485 (FTDI dan CH340) tidak bisa receive

### 14. Kirim teks berhasil dari LedshowTW (10 Des, 18:33)

Teks **"Test Transjakarta"** dikirim dari LedshowTW ke panel via **COM3 serial** dan **berhasil**. Status: "Send LED00003 of the program data successfully!" — panel menampilkan teks berjalan.

**Ini membuktikan COM3 (FTDI adapter) BISA berkomunikasi dua arah dengan panel.** Masalah ada di kode kita, bukan hardware.

### 15. Analisis LedshowTW vs TJBX (10 Des, 18:39)

#### Konfigurasi serial yang ditemukan dari file config LedshowTW

Dari `SysSetup.ini` [Com]:
```
Data bits:    8 (nComDataBits=3)
Stop bits:    1 (nComStopBits=0)
Parity:       None (nComParity=0)
Input buffer: 40960 bytes
Output buffer: 40960 bytes
Packet size:  1024 bytes
Send unit:    128 bytes
Read timeout: 5000 ms
```

Dari `screenlist.json`:
```
Com_address:       3 (panel ID)
Com_baudrate:      57600
Com_port:          3 (COM3)
Screen_ProtocolVer: 5
Screen_Width:      64
Screen_Height:     16
Screen_control:    597 (BX-5U1 internal ID)
Screen_Memory:     2048 KB
```

#### Win32 API yang dipakai LedshowTW

LedshowTW (Delphi, 32-bit) menggunakan **TComPort** (CPortLib) dan Win32 COM API langsung:
- `CreateFile` → buka COM3
- `SetCommState` → set DCB (baud, parity, **flow control termasuk DTR/RTS**)
- `SetupComm` → set buffer sizes (40960 input, 40960 output)
- `SetCommTimeouts` → set timeouts
- `PurgeComm` → clear buffers
- `ClearCommError` → clear error state
- `SetCommMask` / `WaitCommEvent` → event-driven receive
- `GetOverlappedResult` → async I/O

**TIDAK menggunakan FTDI D2XX** — konfirmasi pakai COM port standar.

#### Root cause yang sangat mungkin: `RTS_CONTROL_TOGGLE`

Win32 `DCB.fRtsControl` bisa di-set ke `RTS_CONTROL_TOGGLE` (3), yang memberikan **kontrol arah RS-485 otomatis di level driver**:
1. Driver set RTS HIGH saat ada data di transmit buffer
2. Driver set RTS LOW **setelah byte terakhir selesai dikirim fisik** (bukan saat di-queue)
3. Timing sangat presisi karena dihandle oleh driver/UART, bukan aplikasi

**.NET `System.IO.Ports.SerialPort` TIDAK mendukung `RTS_CONTROL_TOGGLE`**. Hanya mendukung:
- `Handshake.None`
- `Handshake.RequestToSend` (CTS/RTS flow control)
- `RtsEnable` = true/false (manual HIGH/LOW)

Probe tools kita memakai manual RTS toggle:
1. Set RTS HIGH → kirim data → tunggu → set RTS LOW
2. Masalah: `SerialPort.Write()` return saat data di-**queue**, bukan saat **terkirim fisik**
3. Jika RTS turun sebelum byte terakhir terkirim → data corrupt → panel tidak jawab

**Solusi: gunakan P/Invoke ke `SetCommState` dengan `fRtsControl = RTS_CONTROL_TOGGLE`**

## 16. CorrectProbe — Komunikasi BERHASIL! (10 Des 19:05)

Setelah mempelajari kode decompiled TJBX secara detail, ditemukan 4 bug di frame format:

1. **CRC16**: Probe sebelumnya pakai initial `0xFFFF` (CRC-16/MODBUS). TJBX pakai initial `0` (CRC-16/ARC). Tabel lookup sama tapi hasil berbeda → panel menolak frame.
2. **Body Ping**: Hanya kirim `{CmdGroup, Cmd}` (2 byte). Seharusnya `{RtnReq, CmdGroup, Cmd, DataLen(2 byte)}` = 5 byte.
3. **SrcAddr**: Pakai `{0x00, 0x80}` (dari LedshowTW). TJBX default `{0x00, 0x00}`.
4. **DeviceType**: Pakai `{0x52, 0x05}`. Seharusnya `{0x55, 0x02}` (dari base64 "VQI=" di TJBX.txt = 597 decimal = BX-5U1).

Hasil `CorrectProbe.exe`:

```
Semua 5 konfigurasi RTS → addr=3: RESPONS 77 byte ✓
                        → broadcast:  diam (normal, BX-5U1 mungkin tidak support)
                        → addr=1:    diam (panel hanya di addr 3)
Manual RTS toggle       → addr=3: RESPONS 77 byte ✓
```

**Respons panel (parsed):**
- Firmware: "16110305" (November 2016)
- Address: 3
- Resolusi: 64×16
- DeviceType: 0x0255 (BX-5U1)
- Memory: data lengkap tersedia

**Kesimpulan: masalah BUKAN hardware/adapter/RTS. Masalah ada di frame format yang salah di semua tool probe sebelumnya. Kode decompiled TJBX BENAR — panel bisa dikontrol.**

## 17. TJBX.Rebuild.exe — Full Write Program BERHASIL! (10 Des 19:10)

Setelah memperbaiki konfigurasi `TJBX.txt`:
- `RTPort` → `COM3` (sebelumnya COM5)
- `BTPort` → `TCP:5000` (agar bisa dikirim teks via TCP)
- `DeviceType` → `VQI=` (0x55, 0x02 = BX-5U1, sebelumnya `UgU=` = 0x52, 0x05)
- `Width` → 64, `Height` → 16, `ColorType` → 1

**Flow yang berhasil untuk Screen 3 (address=3):**

| Step | Command | TX | RX | Status |
|------|---------|----|----|--------|
| 1 | SFT (StartFileTransf) | 42b | 46b | ✅ OK |
| 2 | RDB (StartReadDir) | 44b | 48b | ✅ OK, found existing file |
| 3 | ReadDirBlock #1 | 44b | 64b | ✅ OK, 1 file "P000" (478 bytes) |
| 4 | GMV (GetMemVolume) | 42b | 54b | ✅ OK, available 1.4MB |
| 5 | SWF (StartWriteFile) | 56b | 46b | ✅ OK, writing P000 |
| 6 | WFB (WriteFileBlock) | 529b | 46b | ✅ OK, 1 block of 478 bytes |
| 7 | EFT (EndFileTransf) | 42b | 46b | ✅ OK |

**Teks "Test Transjakarta" berhasil ditampilkan di panel LED!**

Screen 1, 2, 4 gagal (timeout) karena panel fisik hanya ada di address 3 — ini normal.

Catatan: `.NET SerialPort` bekerja tanpa masalah. Tidak perlu P/Invoke atau RTS_CONTROL_TOGGLE. Frame format yang benar sudah cukup.

## Tool diagnostik (update)

| File | Fungsi |
|---|---|
| `Probe.exe` | Ping RS485 ke beberapa alamat dan baud rate |
| `LedTest.exe` | Kirim 5 paket dengan jeda 3 detik untuk pengamatan LED |
| `DeepProbe.exe` | 8 konfigurasi port berbeda + pasif 10 detik |
| `TimingProbe.exe` | Variasi timing direction switch RS485 |
| `LoopbackTest.exe` | Tes loopback adapter: pendekkan A↔B, kirim dan baca |
| `ParseCapture.exe` | Parse file hex capture menjadi frame-frame protokol |
| `ReplayCapture.exe` | Kirim frame StartFileTransf asli dari capture ke panel |
| `ToggleProbe.exe` | Test RTS_CONTROL_TOGGLE (masih pakai frame salah) |
| `CorrectProbe.exe` | ✅ Frame format benar, panel merespons ping |
| **`TJBX.Rebuild.exe`** | **✅ Full write program berhasil!** |
