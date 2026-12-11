# Pegangan Implementasi TJBX — Panduan Port ke Platform Lain

Dokumen ini merangkum **semua yang perlu diketahui** untuk mengimplementasi ulang sistem pengontrol layar LED ONBON BX di platform lain (misalnya Android). Seluruh informasi disarikan dari source code hasil decompile `TJBX 20170429` yang sudah berhasil diuji dan menampilkan teks pada panel LED BX-5U1.

Path di bawah relatif terhadap root proyek ini (`decompiled-tjbx`). Tiap bagian menunjuk ke file dan method yang menjadi acuan perilakunya. Namespace semua kelas pengontrol adalah `TJBX`.

---

## Daftar Isi

- [Peta Sumber Kode](#peta-sumber-kode)
1. [Gambaran Umum Sistem](#1-gambaran-umum-sistem)
2. [Arsitektur & Alur Data](#2-arsitektur--alur-data)
3. [Format Pesan Teks (Input)](#3-format-pesan-teks-input)
4. [Konfigurasi Layar (TJBX.txt)](#4-konfigurasi-layar-tjbxtxt)
5. [Komunikasi Serial ke Panel LED](#5-komunikasi-serial-ke-panel-led)
6. [Protokol Biner ONBON BX](#6-protokol-biner-onbon-bx)
7. [Struktur Frame Lengkap](#7-struktur-frame-lengkap)
8. [Perintah-Perintah Protokol](#8-perintah-perintah-protokol)
9. [Alur Tulis Program ke Panel (WriteProgram)](#9-alur-tulis-program-ke-panel-writeprogram)
10. [Pembentukan File Program (P000)](#10-pembentukan-file-program-p000)
11. [Konversi Teks ke Bitmap](#11-konversi-teks-ke-bitmap)
12. [Encoding Bitmap ke Data Panel](#12-encoding-bitmap-ke-data-panel)
13. [Checksum & CRC](#13-checksum--crc)
14. [Escape & Unescape Byte](#14-escape--unescape-byte)
15. [Parsing Respons Panel](#15-parsing-respons-panel)
16. [Bug yang Pernah Ditemukan (Pelajaran)](#16-bug-yang-pernah-ditemukan-pelajaran)
17. [Pengaturan Hardware](#17-pengaturan-hardware)
18. [Mapping BTID ke Layar Fisik](#18-mapping-btid-ke-layar-fisik)
19. [Contoh Data Hex Lengkap](#19-contoh-data-hex-lengkap)
20. [Checklist Implementasi di Android](#20-checklist-implementasi-di-android)

---

## Peta Sumber Kode

Acuan perilaku yang sudah terbukti di panel ada di folder `TJBX/`. Demo SDK di `docs/sdk/` tidak dipanggil program yang berjalan. Tool di `tools/` adalah probe diagnostik; frame di sana sempat salah dan jangan dijadikan acuan protokol.

| Peran | Path | Method / tipe |
|---|---|---|
| Titik masuk, baca teks, pilih layar | `TJBX/Program.cs` | `Main`, `Read`, `ReadTcp`, `HandleFrame`, `BTMessage` |
| Baca XML konfigurasi, alamat panel | `TJBX/Configuration.cs` | `BTPort`, `RTPort`, `GetScreens`, `GetScreen` |
| Konfigurasi produksi bus | `TJBX.txt` | `BTPort` `VSP1`, `RTPort` `COM5`, `DeviceType` `UgU=` |
| Konfigurasi uji laptop | `TJBX.local.txt` | `BTPort` `TCP:5000`, `RTPort` `COM3`, `DeviceType` `VQI=` |
| Jendela pengirim teks uji | `TestSender/MainForm.cs` | `BuildFrame`, `SendPreview`, `OpenDirectLink` |
| Satu panel: buka port, kirim, tulis program | `TJBX/Screen/BxScreen.cs` | `Connect`, `Send`, `WriteProgram`, `Ping` |
| File program `P000` | `TJBX/Screen/BxProgramFile.cs` | `GenerateBxProgramFile` |
| Gambar teks jadi area panel | `TJBX/Screen/BxTextCaptionArea.cs` | konstruktor |
| Ukur lebar teks | `TJBX/Screen/FontMetrics.cs` | `stringWidth`, `Height` |
| Encode bitmap dan escape byte | `TJBX/Screen/BxUtility.cs` | `EncodeColorR`, `EncodeColorRG`, `EncodeColor565`, `ReplaceBytes` |
| Amplop pesan, escape, unescape | `TJBX/Protocol/BxMessage.cs` | `Header`, `Serialize`, `Escape`, `Unescape` |
| Header 22 byte | `TJBX/Protocol/BxMessageHeader.cs` | konstruktor, `Serialize` |
| Susun byte little-endian | `TJBX/Protocol/FrameBuilder.cs` | `AppendInt`, `AppendString`, `AppendBytes` |
| CRC-16, CRC-32, XOR | `TJBX/Protocol/Checksum.cs` | `CRC16`, `CRC32`, `XOR` |
| Bentuk request | `TJBX/Protocol/Request.cs` | `RtnReq`, `CmdGroup`, `Cmd`, `DataLen` |
| Bentuk response dan kode error | `TJBX/Protocol/Response.cs` | `ErrorTypes`, `IsNack` |
| Dasar perintah grup `0xA2` | `TJBX/Protocol/AbstractLedReq.cs`, `TJBX/Protocol/AbstractLedResp.cs` | konstruktor set `CmdGroup = 162` |
| Dasar perintah grup `0xA1` | `TJBX/Protocol/AbstractOfsReq.cs`, `TJBX/Protocol/AbstractOfsResp.cs` | konstruktor set `CmdGroup = 161` |
| Potong array, isi array | `TJBX/Extensions.cs` | `SubArray`, `Fill` |
| Log konsol | `TJBX/Log.cs` | `Info`, `Ok`, `Fail`, `Warn`, `Data` |

Perintah file (grup OFS, `0xA1`) ada di `TJBX/Commands/Ofs/`. Perintah layar (grup LED, `0xA2`) ada di `TJBX/Commands/Led/`. Parser jawaban ada di file `Return*.cs` di folder yang sama. Daftar file per perintah ada di [bagian 8](#8-perintah-perintah-protokol).

---

## 1. Gambaran Umum Sistem

**Sumber:** `TJBX/Program.cs` (`Main`, `HandleFrame`), `TJBX/Screen/BxScreen.cs` (`WriteProgram`), `TJBX/Screen/BxProgramFile.cs`.

TJBX adalah program pengontrol layar LED ONBON seri BX-5 pada OBU (On-Board Unit) bus Transjakarta. Fungsinya:

1. **Menerima pesan teks** dari aplikasi bus (berisi rute, halte, dll.)
2. **Menggambar teks** menjadi bitmap sesuai ukuran panel
3. **Mengemas bitmap** menjadi file program BX (`P000`)
4. **Mengirim file program** ke panel LED via protokol biner ONBON pada serial RS-485/RS-232

Panel LED menampilkan teks berjalan (scrolling) atau teks diam (static) sesuai instruksi.

---

## 2. Arsitektur & Alur Data

**Sumber:** jalur teks masuk di `TJBX/Program.cs` (`Main` baris 67–88, `Read` baris 170, `ReadTcp` baris 112). Jalur ke panel di `TJBX/Screen/BxScreen.cs` (konstruktor baris 141–151, baud 57600, `DtrEnable` dan `RtsEnable` true).

```
┌──────────────┐    Teks ASCII     ┌──────────────┐    Frame biner     ┌──────────────┐
│  Aplikasi    │  ─────────────►   │    TJBX      │  ─────────────►   │  Panel LED   │
│  Bus / OBU   │  Serial 2400 baud │  Controller  │  Serial 57600     │  ONBON BX-5  │
│  (Pengirim)  │  atau TCP:5000    │              │  baud RS-485      │              │
└──────────────┘                   └──────────────┘                   └──────────────┘
```

### Jalur teks masuk (BTPort)
- **Di bus**: Serial `VSP1` pada **2400 baud**, 8N1 (melalui virtual serial port `vspd.dll`)
- **Di laptop uji**: TCP `127.0.0.1:5000` (pengganti VSP)
- **Pesan diakhiri karakter `%`** (0x25)

### Jalur frame ke panel (RTPort)
- Serial pada **57600 baud**, 8N1
- **Di bus**: `COM5`
- **Di laptop uji**: `COM3` (USB-to-RS485 adapter, chip FTDI FT232R)
- Pengaturan: `DtrEnable = true`, `RtsEnable = true`

---

## 3. Format Pesan Teks (Input)

**Sumber parser:** `TJBX/Program.cs`, method `HandleFrame` (mulai baris 184). Empat karakter pertama jadi `BTID`. Satu segmen warna membuat satu area mode `4` (baris 241–247). Dua segmen membuat area diam mode `1` plus area jalan mode `4` (baris 249–261). Lebar area diam dibulatkan ke kelipatan 8 di baris 255.

**Sumber pembentuk pesan uji:** `TestSender/MainForm.cs`, `BuildFrame` (baris 486) dan `ColorCode` (baris 503). Kuning `~`, merah `{`, hijau `}`.

Setiap pesan teks yang diterima TJBX berbentuk:

```
$BTID[segment1][segment2]...%
```

### Struktur

| Bagian | Contoh | Keterangan |
|--------|--------|------------|
| BTID | `$000`, `$100`, `$200` | 4 karakter pertama. Menentukan panel tujuan |
| Separator warna | `~` | Kuning (Yellow) |
| Separator warna | `{` | Merah (Red) |
| Separator warna | `}` | Hijau (Green) |
| Teks | `Cibubur - Blok M` | Teks yang ditampilkan |
| Terminator | `%` | Akhir pesan |

### Contoh pesan

**Satu segmen** (seluruh teks bergerak/scrolling):
```
$100~Cibubur - Blok M%
```

**Dua segmen** (statis + bergerak):
```
$100~1K|~Cibubur - Blok M%
```
- Segmen pertama (`1K|`) ditampilkan **diam** (display mode 1) di sisi kiri
- Segmen kedua (`Cibubur - Blok M`) ditampilkan **bergerak/scrolling** (display mode 4)

**Pesan gabungan** (beberapa panel sekaligus):
```
$000~Menuju Blok M%$100~1K|~Cibubur - Blok M%$200~1K|~Cibubur - Blok M%
```

### Parsing pesan

1. Baca karakter sampai `%`
2. 4 karakter pertama = BTID (misalnya `$100`)
3. Sisa teks dipecah berdasarkan karakter warna (`~`, `{`, `}`)
4. Tiap pecahan menghasilkan `BTMessage` = { Color, Text }
5. Jika 1 segmen → seluruh area scrolling (mode 4)
6. Jika 2 segmen → area kiri statis (mode 1) + area kanan scrolling (mode 4)

### Mapping warna ke Color

| Karakter | Warna | RGB |
|----------|-------|-----|
| `~` | Kuning (Yellow) | R=255, G=255, B=0 |
| `{` | Merah (Red) | R=255, G=0, B=0 |
| `}` | Hijau (Green) | R=0, G=128, B=0 |

---

## 4. Konfigurasi Layar (TJBX.txt)

**Sumber:** `TJBX/Configuration.cs`. Path file di konstruktor statis (baris 33): folder exe + `\TJBX.txt`. `GetScreen` (baris 63–78) mengisi `BxScreen` dan menjadikan `id` layar sebagai `ControllerAddress` 2 byte little-endian. `DeviceType` di-decode dengan `Convert.FromBase64String`.

Berkas contoh: `TJBX.txt` (produksi) dan `TJBX.local.txt` (uji laptop). `run tjbx` menyalin berkas lokal ke `build/controller/TJBX.txt`.

Konfigurasi disimpan dalam file XML bernama `TJBX.txt` di folder yang sama dengan exe.

### Struktur XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<Configuration>
  <BTPort>VSP1</BTPort>        <!-- Port masuk teks. "TCP:5000" untuk TCP -->
  <RTPort>COM5</RTPort>        <!-- Port keluar ke panel LED -->
  <Screens>
    <Screen id="1">
      <DeviceType>UgU=</DeviceType>  <!-- Base64 dari 2 byte device type -->
      <ColorType>2</ColorType>       <!-- 1=single, 2=dual RG, 3=full color -->
      <Width>128</Width>             <!-- Lebar panel (pixel) -->
      <Height>32</Height>            <!-- Tinggi panel (pixel) -->
      <FontSize>28</FontSize>        <!-- Ukuran font Tahoma -->
      <Speed>2</Speed>               <!-- Kecepatan scrolling -->
      <BTID>$200</BTID>              <!-- BTID yang cocok untuk layar ini -->
    </Screen>
    <!-- Screen 2, 3, 4 serupa -->
  </Screens>
</Configuration>
```

### Parameter penting

| Parameter | Tipe | Keterangan |
|-----------|------|------------|
| `BTPort` | String | Port input teks. Jika diawali `TCP:` maka listen di TCP. Lainnya = serial 2400 baud |
| `RTPort` | String | Port serial ke panel LED, 57600 baud |
| `DeviceType` | Base64 string | 2 byte tipe perangkat. Contoh: `UgU=` → `{0x52, 0x05}`, `VQI=` → `{0x55, 0x02}` (BX-5U1 = 597) |
| `ColorType` | Integer | 1 = single color (R), 2 = dual color (RG), 3 = full color (RGB565) |
| `Width` | Integer | Lebar panel dalam pixel |
| `Height` | Integer | Tinggi panel dalam pixel |
| `FontSize` | Float | Ukuran font Tahoma dalam point |
| `Speed` | Integer | Kecepatan efek scrolling |
| `BTID` | String | Identifier panel. Hanya pesan dengan BTID yang cocok yang dikirim ke panel ini |

### DeviceType — decode Base64

```
"UgU=" → Base64Decode → byte[] {0x52, 0x05} → little-endian uint16 = 0x0552 = 1362
"VQI=" → Base64Decode → byte[] {0x55, 0x02} → little-endian uint16 = 0x0255 = 597 (BX-5U1)
```

### Konfigurasi paket resmi (bus Transjakarta)

| Screen | BTID | Resolusi | Font | Speed | ColorType | Posisi |
|--------|------|----------|------|-------|-----------|--------|
| 1 | `$200` | 128×32 | 28 | 2 | 2 (dual) | Depan bus |
| 2 | `$000` | 96×16 | 12 | 4 | 2 (dual) | Dalam bus |
| 3 | `$100` | 96×16 | 12 | 4 | 2 (dual) | Samping kiri |
| 4 | `$100` | 96×16 | 12 | 4 | 2 (dual) | Samping kanan |

**Catatan**: Screen 3 dan 4 mempunyai BTID yang sama (`$100`). Satu pesan `$100` dikirim ke kedua panel.

### Default jika file tidak ada

Jika `TJBX.txt` tidak ditemukan, program membuat default:
- 4 screen, semua 64×16, font 12, speed 2, BTID `$000`
- ColorType 1 (single color), DeviceType `VQI=` (BX-5U1)

---

## 5. Komunikasi Serial ke Panel LED

**Sumber:** `TJBX/Screen/BxScreen.cs`.

| Perilaku | Method | Baris |
|---|---|---|
| Baud 57600, DTR true, RTS true, event terima | konstruktor | 141–151 |
| Terima chunk, tidur 20 ms, bangunkan penunggu | `_client_DataReceived` | 153–176 |
| Buka port | `Connect` | 178–192 |
| Tutup port | `Disconnect` | 194–204 |
| Tulis frame, tunggu paling lama 2000 ms | `Send` | 211–243 |

`Send` membuat `BxMessage`, memanggil `BxMessage.Escape`, menulis ke port, lalu `Unescape` jawaban. Timeout memakai `AutoResetEvent.WaitOne(2000)`.

### Parameter serial port

| Parameter | Nilai |
|-----------|-------|
| Baud rate | **57600** |
| Data bits | 8 |
| Parity | None |
| Stop bits | 1 |
| DtrEnable | **true** |
| RtsEnable | **true** |
| Read timeout | **2000 ms** (via `AutoResetEvent.WaitOne`) |

### Pola komunikasi

Komunikasi bersifat **request-response**, half-duplex:

1. Host mengirim frame request (escaped)
2. Host menunggu respons (via event `DataReceived`, timeout 2 detik)
3. Panel membalas frame response (escaped)
4. Host melanjutkan ke perintah berikutnya

### Catatan penting untuk Android

- `.NET SerialPort` bekerja tanpa manipulasi RTS manual khusus
- **Tidak perlu** `RTS_CONTROL_TOGGLE` atau P/Invoke
- Yang penting: `DtrEnable = true` dan `RtsEnable = true`
- Setelah `Write()`, tunggu respons via event atau polling, bukan `Thread.Sleep`
- Timeout 2 detik cukup untuk semua perintah

---

## 6. Protokol Biner ONBON BX

**Sumber:** `TJBX/Protocol/BxMessage.cs` (`Escape` baris 56–67, `Header` baris 11–22, `Serialize` baris 48–54) dan `TJBX/Protocol/BxMessageHeader.cs` (`Serialize` baris 212–229, nilai awal di konstruktor baris 197–210).

### Struktur frame di kabel (setelah escape)

```
┌──────────┬──────────────────────────────────┬──────────┐
│ Preamble │         Payload (escaped)        │ Trailer  │
│ 8× 0xA5  │  Header + Body (after escaping)  │ 0x5A5A   │
└──────────┴──────────────────────────────────┴──────────┘
```

| Bagian | Bytes | Nilai |
|--------|-------|-------|
| Preamble | 8 | `A5 A5 A5 A5 A5 A5 A5 A5` |
| Payload | Variabel | Header + Body (di-escape) |
| Trailer | 2 | `5A 5A` |

### Header (sebelum escape, 22 byte payload header)

Header di-serialize oleh `BxMessageHeader`:

| Offset | Size | Field | Default / Contoh |
|--------|------|-------|-----------------|
| 0 | 2 | DstAddr (little-endian) | `01 00` = address 1, `03 00` = address 3, `FE FF` = broadcast |
| 2 | 2 | SrcAddr (little-endian) | `00 00` |
| 4 | 1 | ProtocolVer | `05` (Protocol version 5) |
| 5 | 1 | ProtocolType | `00` |
| 6 | 2 | DeviceType (little-endian) | `55 02` = BX-5U1 (597) |
| 8 | 1 | PhyType | `00` = RS232 |
| 9 | 1 | FrmRsved1 | `00` |
| 10 | 2 | MsgSeq (little-endian) | `0A 00` (default 10) |
| 12 | 1 | FrmRsved2 | `00` |
| 13 | 1 | FrameLenMax | `90` (144 = default 400 & 0xFF → truncated) |
| 14 | 1 | EncryptionType | `96` (0x96 = 150 = NO encryption) |
| 15 | 1 | RandomNumber | Random 1–128 |
| 16 | 6 | Secret | `00 00 00 00 00 00` |

**Total header bagian BxMessageHeader = 22 byte.**

### Full message header (sebelum escape)

Setelah header, `BxMessage` menambahkan:

| Offset | Size | Field | Keterangan |
|--------|------|-------|------------|
| 22 | 2 | BodyLength (LE) | Panjang body |
| 24 | 2 | CRC16 of Body | CRC-16/ARC (initial=0) dari body |
| 26 | 1 | XOR checksum | XOR dari byte 0–25 (seluruh header sampai CRC16) |

**Total = 27 byte header sebelum body.**

### Body

Body berisi perintah yang spesifik. Struktur dasar setiap request:

| Offset | Size | Field |
|--------|------|-------|
| 0 | 1 | RtnReq (selalu `01`) |
| 1 | 1 | CmdGroup (`A1` = OFS, `A2` = LED) |
| 2 | 1 | Cmd (kode perintah) |
| 3 | 2 | DataLen (LE) — panjang data setelah field ini |
| 5+ | DataLen | Data perintah |

---

## 7. Struktur Frame Lengkap

**Sumber:** body perintah tanpa data di `TJBX/Commands/Ofs/StartFileTransf.cs`, `Serialize` baris 20–28. Header dirakit `BxMessage.Header`: 22 byte dari `BxMessageHeader.Serialize`, lalu `BodyLength` 2 byte, `Checksum.CRC16` atas body, lalu `Checksum.XOR` atas byte header itu. Integer ditulis little-endian oleh `TJBX/Protocol/FrameBuilder.cs`, `AppendInt` baris 43–52.

### Contoh: StartFileTransf (body = 5 byte, tanpa data)

**Body** (5 byte):
```
01        RtnReq = 1
A1        CmdGroup = 0xA1 (OFS)
08        Cmd = 8 (StartFileTransf)
00 00     DataLen = 0
```

**Header bagian BxMessageHeader** (22 byte), misalnya addr=3, BX-5U1:
```
03 00     DstAddr = 3
00 00     SrcAddr = 0
05        ProtocolVer = 5
00        ProtocolType = 0
55 02     DeviceType = 0x0255 (BX-5U1)
00        PhyType = RS232
00        FrmRsved1
0A 00     MsgSeq = 10
00        FrmRsved2
90        FrameLenMax (mod 256)
96        EncryptionType = NO (150)
XX        RandomNumber (1-128)
00 00 00 00 00 00  Secret
```

**BxMessage header tambahan** (5 byte):
```
05 00     BodyLength = 5
XX XX     CRC16(body)
XX        XOR(all 27 bytes before this)
```

**Frame sebelum escape**: 27 byte header + 5 byte body = 32 byte
**Frame setelah escape**: preamble (8) + escaped payload + trailer (2) ≈ 42 byte

---

## 8. Perintah-Perintah Protokol

**Sumber pola request:** `TJBX/Protocol/Request.cs` (`RtnReq` default `1`) dan `Serialize()` di tiap file perintah. `CmdGroup` `161` (`0xA1`) diset di `TJBX/Protocol/AbstractOfsReq.cs`. `CmdGroup` `162` (`0xA2`) diset di `TJBX/Protocol/AbstractLedReq.cs`. Nomor `Cmd` adalah argumen `base(...)` di konstruktor tiap perintah.

### Grup OFS (CmdGroup = 0xA1) — File Operations

| Cmd | Nama | DataLen | File | Deskripsi |
|-----|------|---------|------|-----------|
| 0x08 | StartFileTransf | 0 | `TJBX/Commands/Ofs/StartFileTransf.cs` | Mulai sesi transfer file |
| 0x09 | EndFileTransf | 0 | `TJBX/Commands/Ofs/EndFileTransf.cs` | Akhiri sesi transfer file |
| 0x06 | StartReadDir | 2 | `TJBX/Commands/Ofs/StartReadDir.cs` | Mulai baca direktori. Data: `FileType(1)` + `DirSize(1)` |
| 0x07 | ReadDirBlock | 2 | `TJBX/Commands/Ofs/ReadDirBlock.cs` | Baca blok direktori. Data: `DirOffset(2 LE)` |
| 0x12 | GetMemVolume | 0 | `TJBX/Commands/Ofs/GetMemVolume.cs` | Tanya kapasitas memori |
| 0x02 | StartWriteFile | 14 | `TJBX/Commands/Ofs/StartWriteFile.cs` | Mulai tulis file. Data: `FileName(4)` + `FileType(1)` + `FileLen(4 LE)` + `Overwrite(1)` + `CRC(4)` |
| 0x03 | WriteFileBlock | 9+N | `TJBX/Commands/Ofs/WriteFileBlock.cs` | Tulis blok data. Data: `FileName(4)` + `LastBlockFlag(1)` + `FileOffset(4 LE)` + `Data(N)` |
| 0x01 | FileDelete | 2+4N | `TJBX/Commands/Ofs/FileDelete.cs` | Hapus file. Data: `FileNum(2 LE)` + N × `FileName(4)` |

Tipe berkas (`PROGRAM` = 0) ada di `TJBX/Commands/Ofs/FileInfo.cs`, enum `FileTypes`.

### Grup LED (CmdGroup = 0xA2) — Display Control

| Cmd | Nama | DataLen | File | Deskripsi |
|-----|------|---------|------|-----------|
| 0x00 | Ping | 0 | `TJBX/Commands/Led/Ping.cs` | Ping controller, mendapat status lengkap |
| 0x0E | ProgramLock | 10 | `TJBX/Commands/Led/ProgramLock.cs` | Kunci/lepas kunci program. Data: `Nonvolatile(1)` + `Locked(1)` + `ProgramName(4)` + `LockDuration(4 LE)` |
| 0x05 | SwitchOnOffScreen | 1 | `TJBX/Commands/Led/SwitchOnOffScreen.cs` | Nyala/matikan layar. Data: `ScreenStatus(1)` (0=off, 1=on) |

### Response Codes

Response deserialisasi mulai dari **offset 36** (skip 36 byte header response).

Cmd response = Cmd request + 128 (bit 7 set). Contoh:
- Request StartReadDir cmd=0x06 → Response cmd=0x86 (134)
- Request ReadDirBlock cmd=0x07 → Response cmd=0x87 (135)
- Request GetMemVolume cmd=0x12 → Response cmd=0x92 (146)
- Request Ping cmd=0x00 → Response cmd=0x00

---

## 9. Alur Tulis Program ke Panel (WriteProgram)

**Sumber:** `TJBX/Screen/BxScreen.cs`, method `WriteProgram` baris 320–429. Pemanggilnya `TJBX/Program.cs` `HandleFrame` baris 263–273: `Connect`, `WriteProgram`, lalu `Disconnect`.

| Langkah di dokumen | Baris di `WriteProgram` | Kelas perintah |
|---|---|---|
| StartFileTransf | 327–335 | `TJBX/Commands/Ofs/StartFileTransf.cs` |
| StartReadDir | 337–347 | `TJBX/Commands/Ofs/StartReadDir.cs` |
| ReadDirBlock (loop) | 352–371 | `TJBX/Commands/Ofs/ReadDirBlock.cs`, jawaban `ReturnDirBlock.cs` |
| GetMemVolume | 372–388 | `TJBX/Commands/Ofs/GetMemVolume.cs`, jawaban `ReturnMemVolume.cs` |
| Cek memori | 385–389 | perbandingan `num` dengan `AvailableMemVolume + num2` |
| StartWriteFile | 392–400 | `TJBX/Commands/Ofs/StartWriteFile.cs` |
| WriteFileBlock, blok 1024 byte | 401–423 | `TJBX/Commands/Ofs/WriteFileBlock.cs`, `ByteUtils.Copy` |
| EndFileTransf | 425–427 | `TJBX/Commands/Ofs/EndFileTransf.cs` |

Ini adalah **alur utama** yang perlu diimplementasi. Setiap kali ada teks baru untuk sebuah panel:

```
1. StartFileTransf          → Panel menjawab OK
2. StartReadDir(type=0, size=5) → Panel menjawab jumlah file
3. ReadDirBlock(offset=0)   → Panel menjawab daftar file (loop sampai lastBlock=1)
4. GetMemVolume             → Panel menjawab total & available memory
5. [Cek memori cukup]
6. StartWriteFile(name="P000", type=PROGRAM, len=N, overwrite=1, crc=...)
                            → Panel menjawab OK
7. WriteFileBlock × M kali  → Setiap blok max 1024 byte, panel menjawab OK
   (fileName="P000", lastBlockFlag, fileOffset, data)
8. EndFileTransf            → Panel menjawab OK, panel menampilkan program
```

### Detail setiap langkah

**Step 1: StartFileTransf**
- Body: `{01, A1, 08, 00, 00}` (5 byte)
- Jika response null atau kosong → gagal, throw exception

**Step 2: StartReadDir**
- FileType = 0 (program files), DirSize = 5
- Body: `{01, A1, 06, 02, 00, 00, 05}` (7 byte)

**Step 3: ReadDirBlock** (loop)
- DirOffset dimulai dari 0
- Response berisi: LastBlockFlag(1) + DirOffset(2) + 2 byte reserved + N × FileEntry
- FileEntry = FileName(4) + FileType(1) + FileLen(4 LE) + CRC(4) = 13 byte per file
- Loop sampai `LastBlockFlag == 1`

**Step 4: GetMemVolume**
- Body: `{01, A1, 12, 00, 00}` (5 byte)
- Response (offset 36): TotalMem(4 LE) + AvailableMem(4 LE)

**Step 5: Cek memori**
- Jika `fileSize >= availableMem + existingFilesSize` → gagal, memori tidak cukup

**Step 6: StartWriteFile**
- FileName = "P000" (4 byte ASCII)
- FileType = 0 (PROGRAM)
- FileLen = ukuran total file program
- Overwrite = 1
- CRC = 4 byte terakhir dari file program (yang merupakan CRC32)

**Step 7: WriteFileBlock** (loop)
- Blok max = 1024 byte
- Jumlah blok = ceil(fileLen / 1024)
- LastBlockFlag = 1 di blok terakhir
- FileOffset = nomor blok × 1024

**Step 8: EndFileTransf**
- Body: `{01, A1, 09, 00, 00}` (5 byte)

---

## 10. Pembentukan File Program (P000)

**Sumber:** `TJBX/Screen/BxProgramFile.cs`, `GenerateBxProgramFile` baris 68–96. CRC32 ditempel di baris 93 lewat `Checksum.CRC32`. Empat byte terakhir file itu yang dikirim sebagai field `CRC` di `StartWriteFile` (`BxProgramFile` properti `CRC`, baris 53–58).

File program `P000` adalah data biner yang dikirim ke panel. Dibuat oleh `BxProgramFile.GenerateBxProgramFile()`.

### Struktur file program

```
┌─────────────────────────────┐
│ Program Header (23+ byte)   │
│   - Metadata program        │
│   - Jumlah area             │
├─────────────────────────────┤
│ Area 1                      │
│   ├─ AreaDataLen (4 byte)   │
│   └─ AreaData (N byte)      │
├─────────────────────────────┤
│ Area 2 (opsional)           │
│   ├─ AreaDataLen (4 byte)   │
│   └─ AreaData (N byte)      │
├─────────────────────────────┤
│ CRC32 (4 byte)              │
└─────────────────────────────┘
```

### Program Header (byte per byte)

| Offset | Size | Nilai | Keterangan |
|--------|------|-------|------------|
| 0 | 1 | `0x00` | Reserved |
| 1 | 4 | `"P000"` | Program name (ASCII, padded to 4) |
| 5 | 1 | `0x00` | Reserved |
| 6 | 1 | `0x00` | Reserved |
| 7 | 1 | `0x01` | Program count = 1 |
| 8 | 2 | `0x00 0x00` | Reserved |
| 10 | 1 | `0xFF` | Play times (255 = infinite) |
| 11 | 2 | `0xFF 0xFF` | Reserved / schedule |
| 13 | 1 | `0x04` | Unknown |
| 14 | 1 | `0x03` | Unknown |
| 15 | 2 | `0x99 0x20` | Unknown / timing |
| 17 | 1 | `0x12` | Unknown |
| 18 | 1 | `0x31` | Unknown |
| 19 | 1 | `0x00` | Reserved |
| 20 | 1 | `0x00` | Reserved |
| 21 | 1 | `0x00` | Reserved |
| 22 | 1 | N | **Area count** (jumlah area teks) |

Setelah header, untuk setiap area:
| Size | Field |
|------|-------|
| 4 (LE) | Panjang data area |
| N | Data area (dari `BxTextCaptionArea`) |

Terakhir:
| Size | Field |
|------|-------|
| 4 | CRC32 dari seluruh data sebelumnya (dari byte 0 sampai sebelum CRC ini) |

---

## 11. Konversi Teks ke Bitmap

**Sumber:** `TJBX/Screen/BxTextCaptionArea.cs`, konstruktor baris 19–82. Font Tahoma di baris 21. Jumlah halaman di baris 25. Gambar teks di baris 29–33. Potong per halaman di baris 34–43. Header area di baris 44–51. Data tiap halaman di baris 52–80.

Lebar teks diukur di `TJBX/Screen/FontMetrics.cs`, `stringWidth` baris 25–28 dan `Height` baris 22. Pemilihan satu atau dua area ada di `TJBX/Program.cs` `HandleFrame` baris 241–261.

Teks dikonversi menjadi bitmap menggunakan `BxTextCaptionArea`. Ini adalah bagian yang perlu disesuaikan di Android (menggunakan Canvas/Paint Android alih-alih `System.Drawing`).

### Proses

1. **Buat font**: Tahoma, ukuran sesuai config, Regular
2. **Hitung lebar teks** dalam pixel (`FontMetrics.stringWidth`)
3. **Hitung jumlah halaman**: `numPages = ceil(textWidth / panelWidth)`
4. **Buat bitmap besar**: ukuran `(panelWidth × numPages) × panelHeight`
5. **Gambar teks** di bitmap dengan background hitam
6. **Potong** per halaman (masing-masing `panelWidth × panelHeight`)
7. **Encode** setiap halaman ke format data panel

### Posisi vertikal teks

```
yOffset = inputY + (height - fontHeight) / 2
```

Teks diposisikan **tengah vertikal** dalam area.

### Area data structure (`BxTextCaptionArea.Data`)

**Area header** (11 byte):

| Offset | Size | Field | Keterangan |
|--------|------|-------|------------|
| 0 | 1 | `0x00` | Reserved |
| 1 | 2 | X (LE) | Posisi X area dalam pixel |
| 3 | 2 | Y (LE) | Posisi Y area dalam pixel |
| 5 | 2 | Width (LE) | Lebar area dalam pixel |
| 7 | 2 | Height (LE) | Tinggi area dalam pixel |
| 9 | 1 | `0x00` | Reserved |
| 10 | 2 | PageCount (LE) | Jumlah halaman |

**Per halaman** (Page entry):

| Size | Field |
|------|-------|
| 4 (LE) | Page data length (panjang data satu halaman berikut) |

**Page data** (per halaman):

| Offset | Size | Field | Keterangan |
|--------|------|-------|------------|
| 0 | 1 | `0x00` | Reserved |
| 1 | 1 | DisplayMode | `1` = static, `4` = scrolling (left) |
| 2 | 1 | `0x00` | Exit effect |
| 3 | 1 | Speed | Kecepatan (dari config) |
| 4 | 2 | `0x00 0x00` | Stay time |
| 6 | 1 | `0x01` | Repeat count |
| 7 | 2 | BitmapLength (LE) | Panjang data bitmap |
| 9 | 4 | `0x00 0x00 0x00 0x00` | Reserved |
| 13 | N | Bitmap data | Data bitmap ter-encode |

### Display modes yang dipakai

| Mode | Nama | Penggunaan |
|------|------|------------|
| 1 | Static | Teks diam (segmen pertama jika 2 segmen) |
| 4 | Scroll Left | Teks bergerak ke kiri (default scrolling) |

### Layout saat ada 2 segmen

Jika pesan punya 2 segmen warna (statis + scrolling):

```
┌──────────────┬──────────────────────────────────┐
│  Area Statis │        Area Scrolling             │
│  Mode 1      │        Mode 4                     │
│  Width = W1  │        Width = panelWidth - W1    │
└──────────────┴──────────────────────────────────┘
```

- `W1` = lebar teks statis, **dibulatkan ke atas ke kelipatan 8**
  ```
  W1 = 8 × ceil(textWidth / 8)
  ```

---

## 12. Encoding Bitmap ke Data Panel

**Sumber:** `TJBX/Screen/BxUtility.cs`. Pemilihan mode ada di `TJBX/Screen/BxTextCaptionArea.cs` baris 61–73.

| ColorType | Method | Baris |
|---|---|---|
| 1, single color | `EncodeColorR` | 88–119 |
| 2, dual color merah-hijau | `EncodeColorRG` | 121–159 |
| 3, full color | `EncodeColor565` | 161–180 |

Ada 3 mode encoding tergantung `ColorType`:

### ColorType 1: Single Color (EncodeColorR)

Encoding per baris, kiri ke kanan, 8 pixel per byte.

```
Untuk setiap baris (y = 0 sampai height-1):
  Untuk setiap grup 8 pixel (x = 0, 8, 16, ...):
    byte b = 0
    Untuk setiap bit (k = 0 sampai 7):
      pixel = getPixel(x + k, y)
      R = (pixel >> 16) & 0xFF
      G = (pixel >> 8) & 0xFF
      flag = (R >= 127) OR (G >= 127)   // pixel "menyala"
      if NOT flag:
        b += (1 << (7 - k))             // bit=1 berarti pixel MATI
    output byte b
```

**Penting**: Bit `1` = pixel **mati**, bit `0` = pixel **menyala**. (Inverted logic!)

**Alignment**: Bitmap di-align ke kelipatan 8 pixel berdasarkan posisi X target:
```
padding = targetX % 8
effectiveWidth = ceil((bitmapWidth + padding) / 8) × 8
```

### ColorType 2: Dual Color RG (EncodeColorRG)

Dua byte per grup 8 pixel: satu untuk Red, satu untuk Green.

```
Untuk setiap baris:
  Untuk setiap grup 8 pixel:
    byte bR = 0 (red channel)
    byte bG = 0 (green channel)
    Untuk setiap bit (k = 0 sampai 7):
      pixel = getPixel(x + k, y)
      R = (pixel >> 16) & 0xFF
      G = (pixel >> 8) & 0xFF
      if R < 127: bR += (1 << (7 - k))   // inverted!
      if G < 127: bG += (1 << (7 - k))   // inverted!
    output bR
    output bG
```

Jadi untuk dual color: 2 byte per 8 pixel (1 byte red + 1 byte green). **Kuning = Red ON + Green ON.**

### ColorType 3: Full Color RGB565 (EncodeColor565)

2 byte per pixel, format RGB565:

```
Untuk setiap pixel (y, x):
  R5 = (R & 0xF8) << 8
  G6 = (G & 0xFC) << 3
  B5 = (B & 0xF8) >> 3
  pixel16 = R5 | G6 | B5
  output[offset]     = pixel16 & 0xFF       // low byte
  output[offset + 1] = (pixel16 >> 8) & 0xFF // high byte
```

---

## 13. Checksum & CRC

**Sumber:** `TJBX/Protocol/Checksum.cs`.

| Fungsi | Method | Baris |
|---|---|---|
| CRC-16/ARC, nilai awal 0 | `CRC16`, `crc_16` | 68–81 |
| Tabel CRC-16 | `TABLES` | 8–36 |
| CRC-32, nilai awal 0 | `CRC32`, `crc_32` | 83–98 |
| Tabel CRC-32 | `TABLES_CRC32` | 38–66 |
| XOR satu byte | `XOR` | 100–108 |

CRC-16 dipanggil dari `TJBX/Protocol/BxMessage.cs` baris 18 (atas body). CRC-32 dipanggil dari `TJBX/Screen/BxProgramFile.cs` baris 93 (atas seluruh file program sebelum 4 byte CRC itu).

### CRC-16/ARC

**KRITIS**: Initial value = **0** (bukan 0xFFFF seperti CRC-16/MODBUS!)

```
Tabel lookup: 256 entry (lihat Checksum.TABLES di source code)

function CRC16(data: byte[]) → byte[2]:
  crc = 0                  // ← INITIAL VALUE = 0 !!!
  for each byte b in data:
    crc = (crc >> 8) XOR TABLES[(crc XOR (0xFF & b)) AND 0xFF]
  return int16_to_bytes_LE(crc)
```

**Ini adalah salah satu bug terbesar yang ditemukan.** Probe tools yang salah memakai initial `0xFFFF` menyebabkan panel menolak semua frame.

Tabel CRC-16:
```
{0, 49345, 49537, 320, 49921, 960, 640, 49729, 50689, 1728,
 1920, 51009, 1280, 50625, 50305, 1088, 52225, 3264, 3456, 52545,
 3840, 53185, 52865, 3648, 2560, 51905, 52097, 2880, 51457, 2496,
 2176, 51265, 55297, 6336, 6528, 55617, 6912, 56257, 55937, 6720,
 7680, 57025, 57217, 8000, 56577, 7616, 7296, 56385, 5120, 54465,
 54657, 5440, 55041, 6080, 5760, 54849, 53761, 4800, 4992, 54081,
 4352, 53697, 53377, 4160, 61441, 12480, 12672, 61761, 13056, 62401,
 62081, 12864, 13824, 63169, 63361, 14144, 62721, 13760, 13440, 62529,
 15360, 64705, 64897, 15680, 65281, 16320, 16000, 65089, 64001, 15040,
 15232, 64321, 14592, 63937, 63617, 14400, 10240, 59585, 59777, 10560,
 60161, 11200, 10880, 59969, 60929, 11968, 12160, 61249, 11520, 60865,
 60545, 11328, 58369, 9408, 9600, 58689, 9984, 59329, 59009, 9792,
 8704, 58049, 58241, 9024, 57601, 8640, 8320, 57409, 40961, 24768,
 24960, 41281, 25344, 41921, 41601, 25152, 26112, 42689, 42881, 26432,
 42241, 26048, 25728, 42049, 27648, 44225, 44417, 27968, 44801, 28608,
 28288, 44609, 43521, 27328, 27520, 43841, 26880, 43457, 43137, 26688,
 30720, 47297, 47489, 31040, 47873, 31680, 31360, 47681, 48641, 32448,
 32640, 48961, 32000, 48577, 48257, 31808, 46081, 29888, 30080, 46401,
 30464, 47041, 46721, 30272, 29184, 45761, 45953, 29504, 45313, 29120,
 28800, 45121, 20480, 37057, 37249, 20800, 37633, 21440, 21120, 37441,
 38401, 22208, 22400, 38721, 21760, 38337, 38017, 21568, 39937, 23744,
 23936, 40257, 24320, 40897, 40577, 24128, 23040, 39617, 39809, 23360,
 39169, 22976, 22656, 38977, 34817, 18624, 18816, 35137, 19200, 35777,
 35457, 19008, 19968, 36545, 36737, 20288, 36097, 19904, 19584, 35905,
 17408, 33985, 34177, 17728, 34561, 18368, 18048, 34369, 33281, 17088,
 17280, 33601, 16640, 33217, 32897, 16448}
```

### CRC-32

Dipakai untuk file program (CRC32 ditempel di akhir file `P000`). Initial value = **0**.

```
function CRC32(data: byte[]) → byte[4]:
  crc = 0
  for each byte b in data:
    crc = (crc >>> 8) XOR TABLES_CRC32[(crc XOR b) AND 0xFF]
  return int32_to_bytes_LE(crc)
```

Tabel CRC-32 menggunakan tabel standar (lihat source `Checksum.cs`).

### XOR Checksum

XOR seluruh byte dari header (sebelum body):

```
function XOR(bytes: byte[]) → byte:
  result = 0
  for each byte b in bytes:
    result = result XOR b
  return result
```

---

## 14. Escape & Unescape Byte

**Sumber:** `TJBX/Protocol/BxMessage.cs`. `Escape` baris 56–67. `Unescape` baris 69–86. Penggantian byte ada di `TJBX/Screen/BxUtility.cs`, `ReplaceBytes` baris 39–59 dan `FindBytes` baris 16–37. `Send` memanggil keduanya di `TJBX/Screen/BxScreen.cs` baris 214 dan 234.

Karena preamble (0xA5) dan trailer (0x5A) punya arti khusus, byte-byte itu di dalam payload harus di-escape.

### Escape (sebelum kirim)

Urutan escape **sangat penting** — harus dalam order ini:

```
1. 0x5B → 0x5B 0x01    (escape byte 0x5B dulu!)
2. 0x5A → 0x5B 0x02    (trailer byte)
3. 0xA6 → 0xA6 0x01    (escape byte 0xA6 dulu!)
4. 0xA5 → 0xA6 0x02    (preamble byte)
```

Lalu tambahkan preamble dan trailer:
```
Frame = [A5 A5 A5 A5 A5 A5 A5 A5] + [escaped payload] + [5A 5A]
```

### Unescape (saat menerima)

Urutan unescape **kebalikan** dari escape:

```
1. 0xA6 0x02 → 0xA5
2. 0xA6 0x01 → 0xA6
3. 0x5B 0x02 → 0x5A
4. 0x5B 0x01 → 0x5B
```

Lalu buang preamble (hitung berapa 0xA5 di awal) dan trailer (2 byte terakhir, `5A 5A`):
```
result = unescaped[preambleCount ... length - preambleCount - 8]
         (skip preamble, hapus 8 byte dari akhir: 2 BodyLen + 2 CRC16 + 1 XOR + 2 trailer + 1 reserved)
```

Catatan: Panel response kadang mengirim **9× 0xA5** (satu ekstra dibanding TJBX yang kirim 8×).

Unescape di TJBX: `bytes.SubArray(preambleCount, bytes.Length - 10)` — artinya skip preamble lalu ambil sampai `length - preambleCount - 10`.

---

## 15. Parsing Respons Panel

**Sumber pola:** setiap `Deserialize` memotong 36 byte pertama dengan `bytes.SubArray(36, bytes.Length - 36)`. Implementasi `SubArray` ada di `TJBX/Extensions.cs` baris 13–21.

| Jawaban | File | Method |
|---|---|---|
| Ping | `TJBX/Commands/Led/ReturnPingStatus.cs` | `Deserialize` baris 289–328 |
| Kapasitas memori | `TJBX/Commands/Ofs/ReturnMemVolume.cs` | `Deserialize` baris 50–57 |
| Satu blok direktori | `TJBX/Commands/Ofs/ReturnDirBlock.cs` | `Deserialize` baris 79–100 |
| Jumlah entri direktori | `TJBX/Commands/Ofs/ReturnDirSize.cs` | `Deserialize` baris 36–41 |
| Kode error | `TJBX/Protocol/Response.cs` | enum `ErrorTypes` baris 5–38 |

`WriteProgram` hanya men-deserialize `ReturnDirBlock` dan `ReturnMemVolume`. Jawaban perintah lain cukup dicek tidak kosong.

Response dari panel punya format serupa. Untuk mengambil data:

1. **Unescape** frame yang diterima
2. **Skip 36 byte** pertama (header response)
3. Sisa byte = **data respons**

```
responseData = unescaped[36 ... end]
```

### ReturnPingStatus (dari Ping)

Data mulai offset 36 (31 byte):

| Offset | Size | Field |
|--------|------|-------|
| 0 | 2 | ControllerType |
| 2 | 8 | FirmwareVersion (ASCII) |
| 10 | 1 | ScreenParaStatus |
| 11 | 2 | Address |
| 13 | 1 | Baudrate |
| 14 | 2 | ScreenWidth (LE) |
| 16 | 2 | ScreenHeight (LE) |
| 18 | 1 | Color |
| 19 | 1 | Brightness |
| 20 | 1 | OnOffStatus |
| 21 | 2 | ScanConfNumber (LE) |
| 23 | 1 | RowsPerChannel |
| 24 | 1 | GrayFlag |
| 25 | 2 | UnitWidth (LE) |
| 27 | 1 | CascadeMode |
| 28 | 1 | HostFlag |
| 29 | 1 | PackageMode |
| 30 | 1 | Backup |

### ReturnMemVolume (dari GetMemVolume)

Data mulai offset 36 (8 byte):

| Offset | Size | Field |
|--------|------|-------|
| 0 | 4 (LE) | TotalMemVolume |
| 4 | 4 (LE) | AvailableMemVolume |

### ReturnDirBlock (dari ReadDirBlock)

Data mulai offset 36:

| Offset | Size | Field |
|--------|------|-------|
| 0 | 1 | LastBlockFlag (0=more, 1=last) |
| 1 | 2 (LE) | DirOffset |
| 3 | 2 | Reserved |
| 5+ | 13 per file | FileEntry: FileName(4) + FileType(1) + FileLen(4 LE) + CRC(4) |

---

## 16. Bug yang Pernah Ditemukan (Pelajaran)

**Sumber catatan:** `DIAGNOSTIK.md` bagian 16 dan `RIWAYAT.md` bagian "10 Desember — empat bug frame". Nilai yang benar ada di kode pengontrol, bukan di `tools/Probe.cs` dan probe lain. CRC yang benar: `TJBX/Protocol/Checksum.cs` `CRC16` (nilai awal `0` di baris 70). Body ping yang benar: `TJBX/Commands/Led/Ping.cs` `Serialize`. `SrcAddr` `{0,0}`: `TJBX/Protocol/BxMessageHeader.cs` baris 200–201. `DeviceType` panel uji: `TJBX.local.txt` nilai `VQI=`.

Empat bug yang menyebabkan **panel tidak menjawab sama sekali** (0 byte response):

| # | Bug | Nilai Salah | Nilai Benar | Dampak |
|---|-----|-------------|-------------|--------|
| 1 | **CRC-16 initial value** | `0xFFFF` (MODBUS) | `0` (ARC) | Panel menolak frame |
| 2 | **Body Ping terlalu pendek** | 2 byte `{A2,00}` | 5 byte `{01,A2,00,00,00}` | Frame corrupt |
| 3 | **SrcAddr salah** | `{00,80}` | `{00,00}` | Panel menolak |
| 4 | **DeviceType salah** | `{52,05}` (dari config produksi) | `{55,02}` (panel BX-5U1 uji) | Panel menolak |

### Pelajaran penting

1. **CRC-16 initial value HARUS 0, bukan 0xFFFF.** Ini CRC-16/ARC, bukan CRC-16/MODBUS meskipun tabel lookup-nya sama
2. **Setiap request body HARUS punya 5 byte minimal**: `RtnReq(1) + CmdGroup(1) + Cmd(1) + DataLen(2)`
3. **SrcAddr harus `{00,00}`** (bukan nilai lain)
4. **DeviceType harus sesuai dengan panel yang diajak bicara** — ini dari konfigurasi, bukan hardcoded

---

## 17. Pengaturan Hardware

**Sumber catatan:** `DIAGNOSTIK.md` (adapter, pin DB9, IC SP485EE, baud, address 3) dan `MENJALANKAN.md`. Parameter port di kode: `TJBX/Screen/BxScreen.cs` konstruktor. `DeviceType` dan ukuran panel uji: `TJBX.local.txt`.

### Panel LED ONBON BX-5U1

| Parameter | Nilai |
|-----------|-------|
| Seri | BX-5 |
| Tipe | BX-5U1 (varian U+S, punya USB + RS-485) |
| Internal ID | 597 (0x0255) |
| DeviceType di config | `VQI=` (base64 dari `{0x55, 0x02}`) |
| IC RS-485 | SP485EE (MaxLinear) |
| Koneksi DB9 | Pin 7 = RS-485 A/+, Pin 8 = RS-485 B/−, Pin 5 = GND |
| Baud rate | 57600 |
| Panel ID/Address | Dikonfigurasi via LedshowTW (uji: address 3) |

### Panel produksi (bus Transjakarta)

| Parameter | Nilai |
|-----------|-------|
| DeviceType | `UgU=` (base64 dari `{0x52, 0x05}`) |
| ColorType | 2 (dual color merah-hijau) |
| Koneksi | RS-485 via COM5 |

### Koneksi kabel RS-485

```
USB-to-RS485 Adapter          Panel BX-5U1 (DB9)
       A/+ ──────────────── Pin 7 (A/+)
       B/- ──────────────── Pin 8 (B/-)
       GND ──────────────── Pin 5 (GND)
```

**GND wajib tersambung** di lingkungan bench test. Di bus, ground terbagi via chassis.

### Adapter USB-RS485

- Chip FTDI FT232R + SP485EE berfungsi
- Chip CH340 + SP485EE juga berfungsi
- Tidak perlu konfigurasi EEPROM khusus
- Tidak perlu `RTS_CONTROL_TOGGLE`
- `.NET SerialPort` standar dengan `DtrEnable=true, RtsEnable=true` sudah cukup

---

## 18. Mapping BTID ke Layar Fisik

**Sumber:** `TJBX.txt` untuk paket resmi, `TJBX.local.txt` untuk panel uji 64×16. Pencocokan ada di `TJBX/Program.cs` `HandleFrame` baris 236–239: `screen.Value.BTID == text2`. `BTID` diisi dari XML di `TJBX/Configuration.cs` `GetScreen` baris 73. Label kanal di jendela pengirim: `TestSender/MainForm.cs` `BuildChannels` baris 114–116.

### Konfigurasi paket resmi (yang dipakai di bus)

```
Pesan dari aplikasi bus:
  $000 → Screen 2 (dalam bus, 96×16)
  $100 → Screen 3 & 4 (samping, 96×16 × 2 panel)
  $200 → Screen 1 (depan, 128×32)
```

### Di Android

Mapping ini bisa diubah sesuai kebutuhan. Yang penting:
- Setiap `BTID` di-match ke satu atau lebih screen
- Screen yang BTID-nya cocok menerima pesan itu
- Beberapa screen bisa punya BTID yang sama (seperti screen 3 & 4)

---

## 19. Contoh Data Hex Lengkap

**Sumber catatan uji:** `DIAGNOSTIK.md` bagian 17 (tabel TX/RX tujuh langkah) dan `RIWAYAT.md` tabel langkah yang sama. Logger hex yang menulis baris `TX`/`RX` ada di `TJBX/Screen/BxScreen.cs` `Send` baris 215 dan 230, serta `_client_DataReceived` baris 165.

### Contoh WriteProgram berhasil (Screen 3, address=3, BX-5U1)

```
Step 1 - StartFileTransf:
  TX: 42 byte → Panel menjawab 46 byte ✓
  
Step 2 - StartReadDir:
  TX: 44 byte → Panel menjawab 48 byte ✓

Step 3 - ReadDirBlock:
  TX: 44 byte → Panel menjawab 64 byte ✓ (found file "P000", 478 bytes)

Step 4 - GetMemVolume:
  TX: 42 byte → Panel menjawab 54 byte ✓ (available ~1.4MB)

Step 5 - StartWriteFile:
  TX: 56 byte → Panel menjawab 46 byte ✓

Step 6 - WriteFileBlock:
  TX: 529 byte → Panel menjawab 46 byte ✓ (1 block, 478 bytes)

Step 7 - EndFileTransf:
  TX: 42 byte → Panel menjawab 46 byte ✓
```

### Contoh frame mentah StartFileTransf (address 3, BX-5U1)

Sebelum escape (32 byte):
```
Header (27 byte):
  03 00           DstAddr = 3
  00 00           SrcAddr = 0
  05              ProtocolVer = 5
  00              ProtocolType = 0
  55 02           DeviceType = BX-5U1
  00              PhyType = RS232
  00              FrmRsved1
  0A 00           MsgSeq = 10
  00              FrmRsved2
  90              FrameLenMax
  96              EncryptionType = NO
  XX              RandomNumber
  00 00 00 00 00 00  Secret
  05 00           BodyLength = 5
  XX XX           CRC16(body)
  XX              XOR checksum

Body (5 byte):
  01              RtnReq = 1
  A1              CmdGroup = OFS
  08              Cmd = StartFileTransf
  00 00           DataLen = 0
```

Setelah escape (~42 byte):
```
A5 A5 A5 A5 A5 A5 A5 A5  (preamble)
[escaped header+body]
5A 5A                      (trailer)
```

---

## 20. Checklist Implementasi di Android

**Sumber yang di-port, berurutan:** mulai dari `TJBX/Protocol/`, lalu `TJBX/Commands/`, lalu `TJBX/Screen/`, terakhir `TJBX/Program.cs`. Jangan port `docs/sdk/` dan jangan salin frame dari `tools/`.

### Yang perlu disiapkan

- [ ] **Library serial port** — `usb-serial-for-android` atau serupa untuk USB-to-RS485
- [ ] **Bitmap rendering** — Android `Canvas` + `Paint` menggantikan `System.Drawing`
- [ ] **Font** — Tahoma mungkin tidak tersedia di Android. Pilih font monospace/sans-serif yang mirip, atau bundle font Tahoma
- [ ] **XML parser** — Untuk baca konfigurasi `TJBX.txt`

### Komponen yang harus diimplementasi

| Komponen | Path acuan | Android |
|----------|------------|---------|
| Serial port 57600 | `TJBX/Screen/BxScreen.cs` | `usb-serial-for-android` / `UsbSerialPort` |
| Bitmap drawing | `TJBX/Screen/BxTextCaptionArea.cs` | `android.graphics.Bitmap`, `Canvas`, `Paint` |
| Font metrics | `TJBX/Screen/FontMetrics.cs` | `Paint.measureText()`, `Paint.FontMetrics` |
| XML config | `TJBX/Configuration.cs`, `TJBX.txt` | `XmlPullParser` / `DocumentBuilder` |
| TCP listener | `TJBX/Program.cs` `ReadTcp` | `java.net.ServerSocket` |
| CRC-16/32 dan XOR | `TJBX/Protocol/Checksum.cs` | Salin tabel dan nilai awal `0` |
| Base64 `DeviceType` | `TJBX/Configuration.cs` `GetScreen` | `Base64.decode()` |
| Escape byte | `TJBX/Protocol/BxMessage.cs`, `TJBX/Screen/BxUtility.cs` | Port `Escape` / `Unescape` apa adanya |

### Langkah implementasi

1. **Port `TJBX/Protocol/Checksum.cs`** — CRC-16 (nilai awal 0), CRC-32, XOR. Uji dengan data yang diketahui.
2. **Port `TJBX/Protocol/FrameBuilder.cs`** — buffer, integer little-endian, string di-pad.
3. **Port `TJBX/Protocol/BxMessageHeader.cs`** — header 22 byte.
4. **Port `TJBX/Protocol/BxMessage.cs`** — pesan utuh, `Escape`, `Unescape`. Penggantian byte ikut `TJBX/Screen/BxUtility.cs`.
5. **Port perintah di `TJBX/Commands/Ofs/`** — `StartFileTransf`, `StartReadDir`, `ReadDirBlock`, `GetMemVolume`, `StartWriteFile`, `WriteFileBlock`, `EndFileTransf`, plus parser `ReturnDirBlock` dan `ReturnMemVolume`.
6. **Port `TJBX/Screen/BxTextCaptionArea.cs` dan `BxUtility.cs`** — gambar teks, encode bitmap.
7. **Port `TJBX/Screen/BxProgramFile.cs`** — berkas `P000`.
8. **Port `TJBX/Screen/BxScreen.cs` `WriteProgram`** — tujuh langkah kirim.
9. **Port `TJBX/Program.cs` `HandleFrame`** — parse teks, cocokkan `BTID`, buat area, kirim.
10. **Uji** — `Ping` dulu (`TJBX/Commands/Led/Ping.cs`), lalu `WriteProgram`.

### Prioritas testing

1. **Ping** dulu — ini yang paling sederhana. Jika panel menjawab (77 byte response), berarti:
   - Serial port benar
   - Frame format benar
   - CRC benar
   - DeviceType cocok
   - Address cocok
2. **StartFileTransf** — jika dijawab, berarti sesi OFS bisa dimulai
3. **Full WriteProgram** — jika teks tampil, semuanya benar

### Peringatan

- **Jangan pakai CRC-16/MODBUS** (initial 0xFFFF). Harus CRC-16/ARC (initial 0)
- **Semua integer little-endian** dalam frame
- **Body request minimal 5 byte** (`RtnReq + CmdGroup + Cmd + DataLen[2]`)
- **SrcAddr = `{0x00, 0x00}`**, jangan nilai lain
- **DeviceType harus cocok** dengan panel fisik
- **Escape order penting** — escape `0x5B` sebelum `0x5A`, escape `0xA6` sebelum `0xA5`
- **Bit encoding bitmap terbalik** — bit 1 = pixel mati, bit 0 = pixel menyala
- **Bitmap alignment** — align ke kelipatan 8 pixel berdasarkan posisi X
- **Timeout 2 detik** per perintah cukup
- **Blok tulis max 1024 byte** per WriteFileBlock

---

## Lampiran A: Tabel CRC-32

**Sumber:** `TJBX/Protocol/Checksum.cs`, field `TABLES_CRC32` baris 38–66. Nilai di bawah sama dengan array itu.

```
{0, 1996959894, -301047508, -1727442502, 124634137, 1886057615, -379345611,
 -1637575261, 249268274, 2044508324, -522852066, -1747789432, 162941995,
 2125561021, -407360249, -1866523247, 498536548, 1789927666, -205950648,
 -2067906082, 450548861, 1843258603, -187386543, -2083289657, 325883990,
 1684777152, -43845254, -1973040660, 335633487, 1661365465, -99664541,
 -1928851979, 997073096, 1281953886, -715111964, -1570279054, 1006888145,
 1258607687, -770865667, -1526024853, 901097722, 1119000684, -608450090,
 -1396901568, 853044451, 1172266101, -589951537, -1412350631, 651767980,
 1373503546, -925412992, -1076862698, 565507253, 1454621731, -809855591,
 -1195530993, 671266974, 1594198024, -972236366, -1324619484, 795835527,
 1483230225, -1050600021, -1234817731, 1994146192, 31158534, -1731059524,
 -271249366, 1907459465, 112637215, -1614814043, -390540237, 2013776290,
 251722036, -1777751922, -519137256, 2137656763, 141376813, -1855689577,
 -429695999, 1802195444, 476864866, -2056965928, -228458418, 1812370925,
 453092731, -2113342271, -183516073, 1706088902, 314042704, -1950435094,
 -54949764, 1658658271, 366619977, -1932296973, -69972891, 1303535960,
 984961486, -1547960204, -725929758, 1256170817, 1037604311, -1529756563,
 -740887301, 1131014506, 879679996, -1385723834, -631195440, 1141124467,
 855842277, -1442165665, -586318647, 1342533948, 654459306, -1106571248,
 -921952122, 1466479909, 544179635, -1184443383, -832445281, 1591671054,
 702138776, -1328506846, -942167884, 1504918807, 783551873, -1212326853,
 -1061524307, -306674912, -1698712650, 62317068, 1957810842, -355121351,
 -1647151185, 81470997, 1943803523, -480048366, -1805370492, 225274430,
 2053790376, -468791541, -1828061283, 167816743, 2097651377, -267414716,
 -2029476910, 503444072, 1762050814, -144550051, -2140837941, 426522225,
 1852507879, -19653770, -1982649376, 282753626, 1742555852, -105259153,
 -1900089351, 397917763, 1622183637, -690576408, -1580100738, 953729732,
 1340076626, -776247311, -1497606297, 1068828381, 1219638859, -670225446,
 -1358292148, 906185462, 1090812512, -547295293, -1469587627, 829329135,
 1181335161, -882789492, -1134132454, 628085408, 1382605366, -871598187,
 -1156888829, 570562233, 1426400815, -977650754, -1296233688, 733239954,
 1555261956, -1026031705, -1244606671, 752459403, 1541320221, -1687895376,
 -328994266, 1969922972, 40735498, -1677130071, -351390145, 1913087877,
 83908371, -1782625662, -491226604, 2075208622, 213261112, -1831694693,
 -438977011, 2094854071, 198958881, -2032938284, -237706686, 1759359992,
 534414190, -2118248755, -155638181, 1873836001, 414664567, -2012718362,
 -15766928, 1711684554, 285281116, -1889165569, -127750551, 1634467795,
 376229701, -1609899400, -686959890, 1308918612, 956543938, -1486412191,
 -799009033, 1231636301, 1047427035, -1362007478, -640263460, 1088359270,
 936918000, -1447252397, -558129467, 1202900863, 817233897, -1111625188,
 -893730166, 1404277552, 615818150, -1160759803, -841546093, 1423857449,
 601450431, -1285129682, -1000256840, 1567103746, 711928724, -1274298825,
 -1022587231, 1510334235, 755167117}
```

---

## Lampiran B: Diagram Alur Lengkap

**Sumber:** parse dan pilih layar di `TJBX/Program.cs` `HandleFrame`. Gambar area di `TJBX/Screen/BxTextCaptionArea.cs`. Kemas berkas di `TJBX/Screen/BxProgramFile.cs`. Kirim di `TJBX/Screen/BxScreen.cs` `WriteProgram`.

```
Aplikasi Bus mengirim:  "$100~1K|~Cibubur - Blok M%"
                              │
                              ▼
                   ┌─── Parse Pesan ───┐
                   │ BTID = "$100"     │
                   │ Seg[0] = {Y, "1K|"}│
                   │ Seg[1] = {Y, "Cibubur - Blok M"}│
                   └───────────────────┘
                              │
                   ┌─── Cocokkan BTID ─┐
                   │ Screen 3: $100 ✓  │
                   │ Screen 4: $100 ✓  │
                   └───────────────────┘
                              │
              ┌───── 2 segmen ──────┐
              │                     │
              ▼                     ▼
     ┌─── Area Statis ───┐  ┌─── Area Scroll ───┐
     │ x=0, w=W1         │  │ x=W1, w=Total-W1  │
     │ mode=1 (diam)     │  │ mode=4 (scroll)    │
     │ Render "1K|"      │  │ Render "Cibubur.." │
     │ → bitmap → encode │  │ → bitmap → encode  │
     └────────────────────┘  └────────────────────┘
              │                     │
              └────────┬────────────┘
                       ▼
            ┌─── BxProgramFile ───┐
            │ Header + Areas +    │
            │ CRC32               │
            │ → "P000" file bytes │
            └─────────────────────┘
                       │
                       ▼
            ┌─── WriteProgram ────┐
            │ 1. StartFileTransf  │
            │ 2. StartReadDir     │
            │ 3. ReadDirBlock     │
            │ 4. GetMemVolume     │
            │ 5. StartWriteFile   │
            │ 6. WriteFileBlock   │
            │ 7. EndFileTransf    │
            └─────────────────────┘
                       │
                       ▼
              Panel menampilkan teks
```

---

## Lampiran C: Response Error Codes

**Sumber:** `TJBX/Protocol/Response.cs`, enum `ErrorTypes` baris 5–38. `WriteProgram` tidak membaca kode ini; ia hanya mengecek jawaban kosong lalu melempar exception.

| Kode | Nama | Deskripsi |
|------|------|-----------|
| 0 | NO | Tidak ada error |
| 1 | OUT_OF_GROUP | Group tidak dikenali |
| 2 | NOCMD | Command tidak dikenali |
| 3 | BUSY | Controller sibuk |
| 4 | MEMORY_VOLUME | Memori penuh |
| 5 | CHECKSUM | Checksum salah |
| 6 | FILE_NOT_EXIST | File tidak ditemukan |
| 7 | FLASH | Error flash memory |
| 8 | FILE_DOWNLOAD | Error download file |
| 9 | FILE_NAME | Nama file salah |
| 10 | FILE_TYPE | Tipe file salah |
| 11 | FILE_CRC16 | CRC file salah |
| 12 | FONT_NOT_EXIST | Font tidak ada |
| 13 | FIRMWARE_TYPE | Tipe firmware salah |
| 14 | DATE_TIME_FORMAT | Format tanggal salah |
| 15 | FILE_EXIST | File sudah ada |
| 16 | FILE_BLOCK_SUM | Jumlah blok salah |
| 17 | CONTROLLER_TYPE | Tipe controller salah |
| 18 | SCREEN_PARAM | Parameter layar salah |
| 19 | CONTROLLER_ID | ID controller salah |
| -1 | TIMEOUT | Timeout |
| -2 | CONN_BROKEN | Koneksi putus |

---

## Lampiran D: File Types

**Sumber:** `TJBX/Commands/Ofs/FileInfo.cs`, enum `FileTypes` baris 5–16. `StartWriteFile` mengirim nilai `PROGRAM` (`0`).

| Kode | Nama | Deskripsi |
|------|------|-----------|
| 0 | PROGRAM | File program tampilan |
| 1 | CONTROL_CONFIG | Konfigurasi controller |
| 2 | SCAN_CONFIG | Konfigurasi scan |
| 3 | PLAYING_LIST | Daftar putar |
| 4 | FIRMWARE | Firmware |
| 5 | FONT_LIBRARY | Library font |
| 6 | LOG_FILE | File log |
| 7 | INFO_LIBRARY | Library info |
| 8 | CUSTOMIZE | Kustom |

---

*Dokumen ini disarikan dari source code TJBX 20170429 (decompiled) yang telah berhasil diuji mengirim teks ke panel LED ONBON BX-5U1 pada 10 Desember 2026.*
