# Progress pengujian TJBX

Daftar centang uji di laptop ini. Langkah aslinya ada di [MENJALANKAN.md](MENJALANKAN.md). Catatan perbandingan dengan image OBU dan paket resmi ada di [RINGKASAN.md](RINGKASAN.md). Laporan diagnostik serial ada di [DIAGNOSTIK.md](DIAGNOSTIK.md).

Pembaruan terakhir: 9 Desember 2026, 15:40.

## Ringkas

Teks sampai ke pengontrol lewat `127.0.0.1:5000`. Panel BX-5U1 tidak menjawab perintah dari `COM3`. Diagnostik serial menunjukkan 0 byte masuk di semua konfigurasi. Dugaan utama: tidak ada jalur ground bersama antara adapter USB-RS485 dan panel di meja kerja.

## Yang dipakai

| Bagian | Nilai |
|---|---|
| Pengontrol | `build\controller\TJBX.Rebuild.exe` |
| Pengirim | jendela **Pengirim Serial TJBX** |
| Konfigurasi | `TJBX.local.txt` disalin ke `build\controller\TJBX.txt` |
| Teks masuk | `TCP:5000` (`127.0.0.1:5000`) |
| Adapter serial | USB-to-RS485, chip FTDI FT232 (`VID_0403`, `PID_6001`), `COM3` |
| Panel | ONBON BX-5U1, koneksi lewat DB9 pin 7 (A/+) dan pin 8 (B/−) |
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
- [x] Hanya 2 kabel (A dan B). Tidak ada kabel GND
- [x] Tegangan diferensial panel (antara A dan B): 3,8V — sinyal RS485 valid
- [x] Tegangan diferensial adapter (antara A dan B) saat idle: <1V
- [ ] Ground bersama antara adapter dan panel belum dipastikan

## 4. Kabel dan panel

- [x] Panel ONBON BX-5U1 menyala
- [ ] Ground tersambung (di bus asli lewat chassis, di meja kerja belum ada jalur ground)
- [ ] Uji ulang setelah ground tersambung
- [ ] `write program success.` untuk setidaknya satu layar

## 5. Pengirim lewat port serial

Belum diuji. Tutup `TJBX.Rebuild.exe` dulu.

- [ ] Pilih **Port serial**, port `COM3`, baud `2400`
- [ ] **Buka port** mengubah status menjadi port terbuka, 2400 baud, 8N1
- [ ] **Kirim** menulis jumlah byte dan teks di log

## Cara memperbarui

Ubah `- [ ]` menjadi `- [x]` pada baris yang sudah selesai. Tambahkan tanggal dan kalimat hasil di bawah bagian yang berubah.
