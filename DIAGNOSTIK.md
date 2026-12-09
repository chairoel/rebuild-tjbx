# Diagnostik serial TJBX — 9 Desember 2026

Laporan investigasi kegagalan komunikasi antara `TJBX.Rebuild.exe` dan panel LED ONBON BX-5U1 lewat `COM3`.

## Kesimpulan

Panel tidak menjawab perintah dari adapter USB-RS485. **0 byte** masuk di `COM3` pada semua konfigurasi yang dicoba. Dugaan utama: **tidak ada jalur ground bersama** antara adapter dan panel di setup meja kerja.

Langkah yang perlu dilakukan: sambungkan kabel GND antara adapter USB-RS485 dan panel (pin 5 DB9). Di bus Transjakarta, jalur ini tersedia lewat chassis kendaraan. Di meja kerja, jalur itu tidak ada secara alami.

## Setup

| Komponen | Detail |
|---|---|
| Panel | ONBON BX-5U1 (dual color, merah-hijau) |
| Adapter | USB-to-RS485, chip FTDI FT232R (VID\_0403, PID\_6001), muncul sebagai `COM3` |
| Koneksi | DB9 panel pin 7 (RS485 A/+), pin 8 (RS485 B/−), 2 kabel tanpa GND |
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
