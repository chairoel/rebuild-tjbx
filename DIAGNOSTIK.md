# Diagnostik serial TJBX — 9–10 Desember 2026

Laporan investigasi kegagalan komunikasi antara `TJBX.Rebuild.exe` dan panel LED ONBON BX-5U1 lewat adapter USB-RS485.

## Kesimpulan (update 10 Des)

Panel tidak menjawab perintah dari adapter USB-RS485. **0 byte** masuk di semua konfigurasi yang dicoba, termasuk setelah penambahan kabel GND (10 Des) dan penggantian adapter (CH340 `COM4`). Replay frame asli dari capture sistem bus yang bekerja juga diam.

Dugaan utama berpindah dari ground ke **adapter**: kedua adapter USB-RS485 kemungkinan tidak mengaktifkan receiver (SP485EE RE̅ tidak di-drive LOW). Langkah selanjutnya: cek EEPROM FT232R dengan FT\_PROG, dan verifikasi panel lewat USB menggunakan LedshowTW.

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

Sumber: `Probe.cs`, `LedTest.cs`, `DeepProbe.cs`, `TimingProbe.cs` di root proyek. Compile dengan:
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
