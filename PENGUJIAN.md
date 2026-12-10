# Progress pengujian TJBX

Berkas ini berhenti pada 10 Desember 2026 pukul 17:40, saat panel masih diam. Penyebabnya kemudian ketemu (empat bug format frame), dan teks berhasil tampil. Urutan lengkap, termasuk langkah yang gagal dan SDK yang tidak dipakai, ada di [RIWAYAT.md](RIWAYAT.md).

Daftar centang uji di laptop ini. Langkah aslinya ada di [MENJALANKAN.md](MENJALANKAN.md). Catatan perbandingan dengan image OBU dan paket resmi ada di [RINGKASAN.md](RINGKASAN.md). Laporan diagnostik serial ada di [DIAGNOSTIK.md](DIAGNOSTIK.md).

Pembaruan terakhir: 10 Desember 2026, 17:40.

## Ringkas

Teks sampai ke pengontrol lewat `127.0.0.1:5000`. Panel BX-5U1 tidak menjawab perintah dari `COM3`. GND sudah tersambung (10 Des). Dua adapter dicoba (FTDI FT232R `COM3`, CH340 `COM4`), keduanya 0 byte masuk. Loopback adapter gagal (normal untuk half-duplex RS-485 auto-direction). Replay frame asli dari capture sistem bus juga diam. Masalah kemungkinan ada di adapter (receiver tidak aktif) atau panel memerlukan verifikasi lewat USB/LedshowTW.

## Yang dipakai

| Bagian | Nilai |
|---|---|
| Pengontrol | `build\controller\TJBX.Rebuild.exe` |
| Pengirim | jendela **Pengirim Serial TJBX** |
| Konfigurasi | `TJBX.local.txt` disalin ke `build\controller\TJBX.txt` |
| Teks masuk | `TCP:5000` (`127.0.0.1:5000`) |
| Adapter serial 1 | USB-to-RS485, chip FTDI FT232R + SP485EE (`VID_0403`, `PID_6001`), `COM3` |
| Adapter serial 2 | USB-to-RS485, chip CH340 + SP485EE, `COM4` (ditambah 10 Des) |
| Panel | ONBON BX-5U1 (varian U+S, punya RS485), IC transceiver SP485EE, koneksi lewat DB9 pin 7 (A/+), pin 8 (B/−), pin 5 (GND) |
| Layar 1 | `$000`, 128×32 |
| Layar 2–4 | `$200`, 96×16 |
| `$100` | tidak ada layar yang memakai `BTID` ini |

## 1. Siapkan laptop

- [x] Windows, dengan .NET SDK untuk jendela pengirim dan .NET Framework 3.5 untuk `csc.exe`
- [x] `Get-PnpDevice -Class Ports` menampilkan **USB Serial Port (COM3)** dengan status `OK`
- [x] `VSP1` dan `COM5` tidak ada di laptop ini
- [x] `run tjbx` selesai. Peringatan compiler tidak menghentikan build
- [x] `build\controller\TJBX.txt` memakai `BTPort` `TCP:5000` dan `RTPort` `COM3`

## 2. Teks sampai ke pengontrol

- [x] Pengontrol menampilkan `TJBX 20170429.` lalu `Menunggu teks di 127.0.0.1:5000.`
- [x] Jendela pengirim terbuka lewat `run`
- [x] Sambungan dibiarkan **Langsung ke TJBX**
- [x] **Sambungkan** mengubah status menjadi `Tersambung ke 127.0.0.1:5000`
- [x] **Kirim** menulis log `Kirim 71 byte` dengan teks `$000`, `$100`, dan `$200`
- [x] Konsol pengontrol menulis `Pengirim tersambung.` dan menampilkan teks yang diterima
- [ ] Konsol menulis `Screen 1: write program success.` untuk `$000`
- [ ] Konsol menulis `Screen 2: write program success.` untuk `$200`
- [ ] Konsol menulis `Screen 3: write program success.` untuk `$200`
- [ ] Konsol menulis `Screen 4: write program success.` untuk `$200`
- [ ] Keluar dari pengontrol dengan `q` lalu Enter

Output diagnostik dengan logging (9 Desember 2026, 14:50):

```text
TJBX 20170429.
Menunggu teks di 127.0.0.1:5000.
Pengirim tersambung.
$000~Uji DTR
  Open COM3 @ 57600 baud...
  COM3 terbuka. DTR=True, RTS=True
Screen 1: SFT. (StartFileTransf)
  TX 42 byte: A5-A5-A5-A5-A5-A5-A5-A5-01-00-00-00-05-00-52-05-00-00-0A-00-00-90-96-15-00-00-00-00-00-00-05-00-9F-FE-2E-01-A1-08-00-00-5A-5A
  RX kosong (timeout=True). Panel tidak menjawab.
  Unescape gagal: Arithmetic operation resulted in an overflow.
Screen 1: GAGAL di SFT. Panel tidak menjawab StartFileTransf.
Screen 1: write program failed.
  Close COM3.
```

Kegagalan terjadi di langkah pertama (SFT/StartFileTransf). 42 byte terkirim, 0 byte diterima setelah timeout 2 detik.

## 3. Diagnostik serial

Lihat [DIAGNOSTIK.md](DIAGNOSTIK.md) untuk laporan lengkap.

Rangkuman: semua tool probe (`Probe.exe`, `DeepProbe.exe`, `TimingProbe.exe`) menunjukkan 0 byte masuk di `COM3` pada semua konfigurasi yang dicoba. LED TX adapter berkedip saat kirim. Panel diam total.

- [x] Panel ONBON BX-5U1 menyala
- [x] LED TX adapter berkedip saat kirim (data keluar ke kabel)
- [x] Koneksi di DB9 pin 7 dan pin 8 (RS485 A/B pada BX-5U1)
- [x] ~~Hanya 2 kabel (A dan B). Tidak ada kabel GND~~ GND ditambahkan 10 Des
- [x] Tegangan diferensial panel (antara A dan B): 3,8V — sinyal RS485 valid
- [x] Tegangan diferensial adapter (antara A dan B) saat idle: <1V
- [x] Ground bersama antara adapter dan panel tersambung (10 Des)

## 4. Kabel dan panel (update 10 Des)

- [x] Panel ONBON BX-5U1 menyala
- [x] IC transceiver RS-485 pada panel: SP485EE — konfirmasi board punya RS-485 (varian BX-5U1 U+S)
- [x] Pin A, B, GND pada SP485EE panel tersambung benar ke DB9
- [x] Ground tersambung (kabel ke pin 5 DB9)
- [x] Uji ulang setelah ground tersambung — masih diam
- [ ] `write program success.` untuk setidaknya satu layar

## 5. Tes adapter (10 Des)

- [x] Adapter kedua dicoba: CH340 `COM4` — Probe diam, sama seperti FTDI `COM3`
- [x] Loopback test (A↔B dipendekkan tanpa panel): diam di kedua adapter, semua konfigurasi DTR/RTS
- [x] Loopback diam **normal** untuk adapter RS-485 half-duplex auto-direction (receiver dimatikan saat kirim, sehingga data echo tidak tertangkap)

## 6. Sample capture dari sistem bus (10 Des)

Dibaca dari file `sample-new-armada-hex-baudrate-57600.txt` yang ditangkap dari pengirim sebelumnya.

- [x] Data 4223 byte, 23+ frame, berisi request dan response
- [x] Konfirmasi panel menjawab lewat RS-485 pada sistem asli
- [x] Protokol sesuai: DeviceType `52 05`, ProtocolVer 5, preamble 8×A5, trailer 5A 5A
- [x] Screen 1, 2, 4 ada dalam capture, semua menjawab StartFileTransf
- [x] Bitmap data layar terlihat dalam frame WriteFileBlock

## 7. Replay frame asli ke panel (10 Des)

Kirim frame StartFileTransf **byte-per-byte identik** dari capture ke 4 alamat screen.

```text
=== Replay Capture: StartFileTransf ===
Screen 1 (01 00): TX 42 byte... RX: diam (3 detik timeout).
Screen 2 (02 00): TX 42 byte... RX: diam (3 detik timeout).
Screen 3 (03 00): TX 42 byte... RX: diam (3 detik timeout).
Screen 4 (04 00): TX 42 byte... RX: diam (3 detik timeout).
```

Semua diam. Frame yang persis sama berhasil di capture sistem bus, tapi panel di meja kerja tidak menjawab.

## 8. Pengirim lewat port serial

Belum diuji. Tutup `TJBX.Rebuild.exe` dulu.

- [ ] Pilih **Port serial**, port `COM3`, baud `2400`
- [ ] **Buka port** mengubah status menjadi port terbuka, 2400 baud, 8N1
- [ ] **Kirim** menulis jumlah byte dan teks di log

## Status terkini

### Yang sudah disingkirkan
- Ground tidak tersambung — sudah tersambung, masih diam
- Adapter tertentu rusak — dua adapter berbeda (FTDI, CH340), sama-sama diam
- Protokol salah — frame dari capture sistem yang bekerja juga diam
- Baud rate salah — dicoba 9600, 57600, 115200
- Alamat salah — dicoba broadcast dan alamat 1–4
- Polaritas kabel — dicoba kedua arah
- Timing arah — dicoba 7 variasi delay
- DTR/RTS — dicoba semua kombinasi

### Kemungkinan tersisa
1. **Kedua adapter tidak bisa receive** — receiver SP485EE di adapter mungkin tidak terkonfigurasi (EEPROM FT232R tanpa TXDEN, atau hardware wiring DE/RE̅ salah)
2. **Panel memerlukan konfigurasi** — panel mungkin perlu diatur alamat/baud via LedshowTW sebelum bisa menjawab RS-485
3. **Panel rusak pada bagian RS-485** — USB mungkin masih bekerja tapi RS-485 transceiver bermasalah

### Langkah selanjutnya
1. **FT\_PROG** — cek konfigurasi EEPROM adapter FTDI, pastikan TXDEN ada di CBUS
2. **LedshowTW** — pasang software resmi, sambung panel lewat USB, verifikasi panel berfungsi dan lihat konfigurasi
3. **BX-5 SDK** — sudah diunduh ke `docs/sdk/`, tidak dipanggil program yang berjalan. Lihat [RIWAYAT.md](RIWAYAT.md)

## Cara memperbarui

Ubah `- [ ]` menjadi `- [x]` pada baris yang sudah selesai. Tambahkan tanggal dan kalimat hasil di bawah bagian yang berubah.
