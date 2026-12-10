# Dokumentasi ONBON untuk BX-5U1

Dikumpulkan: 9 Desember 2026.

## ⚠️ Temuan penting: BX-5U1 adalah controller USB-only

Dari dokumentasi resmi ONBON, **BX-5U1 standar tidak punya port serial (RS232/RS485)**.

> *"The single-USB interface LED display controller, **no serial**, operation more easy"*  
> *"Communication mode: **USB download**"*

Sumber: [MyLEDCard](https://www.myledcard.com/onbon-bx5u1-usb-led-sign-panel-controller-card-p-297.html), [MLX LED Shop](https://shop.mlxled.com/BX-5U1)

### Varian yang ada serial

| Model | Koneksi | Keterangan |
|---|---|---|
| BX-5U1 | USB saja | Standar, tidak ada serial |
| BX-5U1(U+S) | USB + Serial (RS232/RS485) | Varian dengan serial ditambahkan |
| BX-5E1(S+U) | RS232 + USB | Seri E, punya serial standar |
| BX-5K1(RS232) | RS232 | Seri K, controller font/text |
| BX-5K1(RS485) | RS485 | Seri K, RS485 khusus |

Board di Transjakarta berlabel "BX-5U1" tapi punya DB9 dan label "RS485" di PCB. Kemungkinan ini varian **BX-5U1(U+S)** atau board custom.

### Spesifikasi BX-5U1

| Parameter | Nilai |
|---|---|
| Tegangan kerja | 5V (3.5V–6.5V) |
| Suhu kerja | -40°C sampai 80°C |
| Daya maks | ≤2W |
| Memori | 2 MByte |
| Tipe layar | Single/dual color |
| Area kontrol (dual color) | 1024×16, 512×32, 336×48, 256×64 |
| Jumlah program | 32, masing-masing 4 area |
| Software | LedshowTW 2012 / LedshowTW 2017 |
| Interface HUB | 2× T08 + 4× T12 |
| Sensor | Suhu, kelembaban |
| Secondary development | DLL dan demo tersedia |

## Protokol komunikasi

### TJBX memakai protokol BX-5 OFS (bukan BX-5K/6K)

Kode TJBX (decompile) memakai protokol yang **berbeda** dari dokumentasi BX-5K/6K yang tersedia online. Perbandingan:

| Aspek | TJBX (BX-5 OFS) | BX-5K/6K (font card) |
|---|---|---|
| ID protokol | `Bx05Message` | BX-5K/6K |
| Header | 22 byte | 14 byte |
| Frame trailer | 2× `0x5A` | 1× `0x5A` |
| ProtocolVer | 5 | 2 |
| DeviceType | 2 byte (dari config, `0x52 0x05`) | 1 byte (misal `0x51` = BX-5K1) |
| Checksum header | XOR seluruh header | Tidak ada |
| Body CRC di header | Ada (CRC16 body disertakan di header) | Tidak di header |
| CmdGroup OFS | `0xA1` | `0xA1` (sama) |
| CmdGroup LED | `0xA2` | `0xA2` (sama) |

### Struktur frame TJBX (BX-5 OFS)

```
Frame = [0xA5 × 8] + escape(Header + Body) + [0x5A × 2]

Header (27 byte sebelum body):
  DstAddr      2 byte    alamat tujuan (default 0xFEFF broadcast)
  SrcAddr      2 byte    alamat sumber (default 0x0000)
  ProtocolVer  1 byte    = 5
  ProtocolType 1 byte    = 0
  DeviceType   2 byte    dari config (UgU= = 0x52 0x05)
  PhyType      1 byte    0=RS232, 1=TCP, 2=GPRS
  FrmRsved1    1 byte    = 0
  MsgSeq       2 byte    = 10
  FrmRsved2    1 byte    = 0
  FrameLenMax  1 byte    = 0x90 (144)
  EncryptType  1 byte    = 0x96 (150 = NO)
  RandomNumber 1 byte    random
  Secret       6 byte    = 0
  BodyLen      2 byte    panjang body
  BodyCRC      2 byte    CRC16 body
  HeaderXOR    1 byte    XOR seluruh di atas
```

### Escape rule (sama untuk kedua protokol)

| Byte asli | Di-escape jadi |
|---|---|
| `0xA5` | `0xA6 0x02` |
| `0xA6` | `0xA6 0x01` |
| `0x5A` | `0x5B 0x02` |
| `0x5B` | `0x5B 0x01` |

### Command groups

| CmdGroup | Fungsi |
|---|---|
| `0xA1` | OFS — file system (StartFileTransf, ReadDir, WriteFile, dsb.) |
| `0xA2` | LED — kontrol layar (Ping, SwitchOnOff, ProgramLock, dsb.) |

### Perintah OFS (CmdGroup `0xA1`)

| Cmd | Nama | Fungsi |
|---|---|---|
| `0x08` | StartFileTransf | Mulai transfer file |
| `0x09` | EndFileTransf | Selesai transfer |
| `0x02` | StartWriteFile | Mulai tulis file (nama, ukuran, CRC) |
| `0x03` | WriteFileBlock | Tulis blok data (per 1024 byte) |
| `0x04` | StartReadDir | Mulai baca direktori |
| `0x05` | ReadDirBlock | Baca blok direktori |
| `0x06` | GetMemVolume | Tanya memori tersedia |
| `0x07` | FileDelete | Hapus file |

### Perintah LED (CmdGroup `0xA2`)

| Cmd | Nama | Fungsi |
|---|---|---|
| `0x00` | Ping | Cek koneksi dan baca status panel |
| `0x05` | SwitchOnOff | Nyala/matikan layar |
| `0x04` | ProgramLock | Kunci/buka kunci program |

## Link dokumentasi resmi

### Halaman download ONBON

| Dokumen | Jenis | URL |
|---|---|---|
| **BX-5 series SDK** (212 MB, V20241105) | 📦 ZIP download | https://www.onbonbx.com/download/SDK/BX5 |
| **BX-5K/6K font card SDK** (66 MB) | 📦 ZIP download | https://www.onbonbx.com/download/SDK/BX5 |
| **BX-5 user manuals** (spesifikasi, manual) | 📄 PDF download | https://en.onbonbx.com/download/usermanual/BX5seriesusermanual |
| **BX-5 product manuals** (Cina) | 📄 PDF download | https://www.onbonbx.com/download/productmanuals/BX5 |

### Dokumentasi protokol online

| Dokumen | Jenis | URL | Keterangan |
|---|---|---|---|
| **Protokol BX-5K/6K** (lengkap) | 🌐 Web page | https://doc.onbonbx.com/zh/k/potocol/ | Header 14 byte, 1× 0x5A. **Berbeda dari TJBX** |
| **C/C++ SDK guide** | 🌐 Web page | https://doc.onbonbx.com/zh/k/c/ | Fungsi CreateComClient untuk RS485 |
| **C# SDK guide** | 🌐 Web page | https://doc.onbonbx.com/zh/k/csharp/ | Sama seperti C++ tapi untuk C# |
| **Development guide (K series)** | 🌐 Web page | https://doc.onbonbx.com/zh/k/k/ | Panduan pengembangan BX-5K/6K |
| **Development guide (dual-color)** | 🌐 Web page | https://doc.onbonbx.com/zh/dual/dual/ | Untuk BX-5A/5M/5E/5U, 6A/6M/6E/6Q |

### Spesifikasi produk

| Dokumen | Jenis | URL |
|---|---|---|
| BX-5U1 product page | 🌐 Web page | https://www.myledcard.com/onbon-bx5u1-usb-led-sign-panel-controller-card-p-297.html |
| BX-5U1(U+S) (Rusia) | 🌐 Web page | http://onbon.ru/product/kontrollery-dlya-monoxromnyx-i-dvuxcvetnyx-ekranov/bx-5u1-us |
| BX-5K1(RS485) product page | 🌐 Web page | https://www.onbonbx.com/product/476.html |

### RS485 wiring

| Dokumen | Jenis | URL |
|---|---|---|
| BX-5th RS485 welding method | 📄 PDF download | https://en.onbonbx.com/download/usermanual/BX5seriesusermanual |

## File dokumentasi lokal (folder `docs/onbon/`)

Semua dokumen online (🌐 web page) ONBON sudah diunduh ke folder ini:

| Subfolder | File | Jenis | Sumber | Ukuran |
|---|---|---|---|---|
| `html/` | `protokol-bx5k-6k.html` | 🌐 HTML asli | [Protokol BX-5K/6K](https://doc.onbonbx.com/zh/k/potocol/) | 167 KB |
| `html/` | `panduan-pengembangan-dual-color.html` | 🌐 HTML asli | [Dev guide dual-color](https://doc.onbonbx.com/zh/dual/dual/) | 16 KB |
| `html/` | `panduan-pengembangan-k-series.html` | 🌐 HTML asli | [Dev guide K series](https://doc.onbonbx.com/zh/k/k/) | 18 KB |
| `html/` | `sdk-cpp-dual-color.html` | 🌐 HTML asli | [C/C++ SDK dual-color](https://doc.onbonbx.com/zh/dual/c/) | 17 KB |
| `html/` | `sdk-cpp-k-series.html` | 🌐 HTML asli | [C/C++ SDK K series](https://doc.onbonbx.com/zh/k/c/) | 67 KB |
| `html/` | `sdk-csharp-dual-color.html` | 🌐 HTML asli | [C# SDK dual-color](https://doc.onbonbx.com/zh/dual/csharp/) | 11 KB |
| `html/` | `sdk-csharp-k-series.html` | 🌐 HTML asli | [C# SDK K series](https://doc.onbonbx.com/zh/k/csharp/) | 18 KB |
| `md/` | *(sama, versi .md)* | 📝 Markdown konversi | *(sama)* | — |

**Catatan jenis dokumen:**
- 🌐 **Web page** → sumber asli adalah halaman web, diunduh sebagai HTML
- 📄 **PDF download** → file PDF/dokumen yang perlu didownload manual dari situs ONBON
- 📦 **ZIP download** → arsip SDK besar yang perlu didownload manual
- 📝 **Markdown konversi** → konversi otomatis dari web page, untuk dibaca di editor

Protokol BX-5K/6K (`protokol-bx5k-6k.html`) berisi:
- Struktur frame lengkap (header 14 byte)
- Semua perintah OFS dan LED
- Escape/unescape rules
- CRC16 algorithm
- Contoh komunikasi
- Prosedur auto-detect baud rate

**Catatan:** Ini protokol BX-5K/6K (header 14 byte), bukan protokol OFS yang dipakai TJBX (header 22 byte). Dokumentasi protokol OFS ada di dalam BX-5 SDK (212 MB).

## Catatan untuk investigasi

### Protokol yang dipakai TJBX vs dokumentasi

Kode TJBX memakai header **22 byte** (protokol BX-5 OFS versi 5), sedangkan dokumentasi online yang tersedia adalah untuk BX-5K/6K yang memakai header **14 byte** (protokol versi 2). Ini adalah dua protokol berbeda.

BX-5 series SDK (212 MB, V20241105) sudah diunduh. Contoh C#-nya ada di `docs/sdk/`. Program yang berjalan (`TJBX.Rebuild.exe`, `TestSender`, tool di `tools/`) tidak memanggil `bx_sdk_dual.dll`. Frame ke panel memakai source TJBX 2017. Catatan lengkap ada di [RIWAYAT.md](../../RIWAYAT.md).

Tautan unduhan aslinya:
1. **BX-5 series SDK** (212 MB) dari https://www.onbonbx.com/download/SDK/BX5
2. Di dalam SDK ada dokumen protokol dan contoh kode

### Komunikasi serial

Dari dokumentasi BX-5K/6K:
- Baud rate: 9600 atau 57600, 8N1
- Auto-detect: kirim Ping di 9600, kalau 2 detik tidak jawab, coba 57600
- Broadcast address: `0xFFFF` (tidak ada jawaban) atau `0xFFFE` (panel menjawab)
- Alamat default panel: `0x0001`

## Download yang direkomendasikan

### 1. LedshowTW 2017 (software resmi untuk panel BX-5)

Software resmi ONBON untuk mengelola panel LED. Bisa dipakai untuk:
- Verifikasi panel berfungsi (lewat USB)
- Set alamat, baud rate, konfigurasi layar
- Upload program/teks ke panel

| Versi | Ukuran | Link |
|---|---|---|
| V23.08.16.00 | 254 MB | https://www.onbonbx.com/download/software/LedshowTW |
| V23.08.16.00 (English) | 246 MB | https://en.onbonbx.com/download/Download/Ledshowtw |

### 2. BX-5 Series SDK (development kit)

Berisi DLL, demo code (C#, C++, Java, VB, Delphi), dan **dokumentasi protokol OFS** yang sesuai dengan kode TJBX.

| File | Ukuran | Link |
|---|---|---|
| 二次开发包 BX-5系列控制器 V20241105 | 212 MB | https://www.onbonbx.com/download/SDK/BX5 |
| 二次开发包 BX-5K/6K字库控制器 V20220330 | 66 MB | https://www.onbonbx.com/download/SDK/BX5 |

### 3. Dokumentasi online (bisa dibaca langsung)

| Dokumen | Link |
|---|---|
| **Panduan pengembangan dual-color (BX-5U/5E/5M/5A)** | https://doc.onbonbx.com/zh/dual/dual/ |
| **C/C++ SDK guide (dual-color)** | https://doc.onbonbx.com/zh/dual/c/ |
| **Protokol BX-5K/6K** (referensi, header beda) | https://doc.onbonbx.com/zh/k/potocol/ |
| **ONBON Dev Center** (index semua dokumentasi) | https://doc.onbonbx.com/ |

### 4. Dukungan teknis ONBON

Email: dev@onbonbx.com  
Telepon: 0512-36912678/79/80 (teknis, jam 8:30-22:30 CST)

## Yang perlu dilakukan selanjutnya

1. **Download dan pasang LedshowTW 2017** — sambung panel lewat USB, verifikasi panel berfungsi dan lihat konfigurasi (alamat, baud rate)
2. **Download BX-5 Series SDK** — baca dokumentasi protokol OFS di dalamnya
3. **Verifikasi model board** — di LedshowTW akan terlihat model asli board
4. **Sambung kabel GND** — untuk komunikasi RS485 di meja kerja
5. **Hubungi ONBON** (dev@onbonbx.com) kalau perlu klarifikasi protokol
