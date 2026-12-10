# Menjalankan proyek

Langkah di bawah dijalankan dari folder proyek ini, di PowerShell atau Command Prompt. Perintah `run` adalah `run.cmd`.

Ada dua program:

| Program | Peran | Hasil compile |
|---|---|---|
| Pengirim | Menggantikan aplikasi bus. Bawaan menyambung ke `127.0.0.1:5000`. Pilihan **Port serial** menulis ke port `COM` pada 2400 baud | `build\sender\TJBX.TestSender.exe` |
| Pengontrol | `TJBX.Rebuild.exe`. Membaca teks itu, lalu menulis frame layar pada 57600 baud | `build\controller\TJBX.Rebuild.exe` |

Pengirim dan pengontrol tersambung langsung lewat `127.0.0.1:5000`. Kabel USB `COM3` dipakai pengontrol untuk layar.

Di OBU, `VSP0`/`VSP1` hanya menghubungkan aplikasi bus dan TJBX di mini PC yang sama. `vspd.dll` pembuat pasangan itu untuk Windows CE ARM, jadi tidak dimuat di Windows 11. Nama `VSP1` juga ditolak `SerialPort` desktop, dan pengganti com0com tertahan Error kode 52. `TCP:5000` mengisi peran pasangan itu tanpa driver kernel. Kabel ke layar tetap serial. Alasan lengkap ada di [README.md](README.md), bagian Mengapa `TCP:5000` menggantikan port virtual.

## Yang perlu terpasang

- Windows
- .NET SDK 8, untuk jendela pengirim
- .NET Framework 3.5, untuk `csc.exe` yang membuat `TJBX.Rebuild.exe`

Cek port yang terlihat:

```text
run ports
```

Perintah itu menjalankan `Get-PnpDevice -Class Ports` dan menampilkan `Status` serta `FriendlyName`. `run port` sama.

`Status` harus `OK`. Pada pemeriksaan laptop ini, port yang ada adalah **USB Serial Port (COM3)**. `VSP1` dan `COM5` tidak ada.

## 1. Teks sampai ke layar

`TJBX.local.txt` sudah mengarah ke sambungan langsung dan ke `COM3`, dengan DeviceType `VQI=` (BX-5U1, 597) dan resolusi 64×16 untuk panel uji. `TJBX.txt` resmi, dengan `VSP1` dan `COM5`, tidak diubah. `run tjbx` memakai berkas lokal bila ada.

> **Dikonfirmasi 10 Des 2026**: teks "Test Transjakarta" berhasil dikirim ke panel BX-5U1 (address 3) di COM3 lewat `TJBX.Rebuild.exe`. Screen 3 (`$100`) menerima dan menampilkan teks. Lihat [DIAGNOSTIK.md](DIAGNOSTIK.md) untuk riwayat lengkap.

1. Tutup jendela pengirim jika masih terbuka.
2. Compile dan jalankan pengontrol:

```text
run tjbx
build\controller\TJBX.Rebuild.exe
```

Konsol harus menampilkan `TJBX 20170429.` lalu `Menunggu teks di 127.0.0.1:5000.` Program tetap menunggu.

3. Di jendela lain, jalankan `run`. Sambungan biarkan **Langsung ke TJBX**. Tekan **Sambungkan**, lalu **Kirim**.

Konsol pengontrol menulis `Pengirim tersambung.` (hijau) dan, untuk tiap kanal yang cocok, `Screen N: write program success.` (hijau) atau `write program failed.` (merah). Log berwarna: hijau = sukses, merah = gagal, kuning = teks masuk, cyan = langkah, abu-abu = data hex.

Di konfigurasi lokal, screen 3 & 4 (BTID `$100`) menerima kanal samping. Panel uji BX-5U1 di address 3 terpasang di screen 3. Screen lain yang tidak punya panel fisik akan timeout — itu normal.

4. Ketik `q` lalu Enter di konsol pengontrol untuk keluar.

## 2. Pengirim lewat kabel serial

Pilih **Port serial** bila teks harus keluar ke port `COM`, bukan ke pengontrol di laptop yang sama. Baud untuk jalur teks adalah `2400`.

## 3. Uji pengirim ke kabel USB

Langkah ini memastikan laptop bisa menulis format teks bus ke kabel USB serial. Layar LED belum ikut.

1. Tutup jendela pengirim jika masih terbuka.
2. Jalankan:

```text
run
```

Perintah itu meng-compile bila perlu, lalu membuka jendela **Pengirim Serial TJBX**.

3. Pilih port USB, misalnya `COM3`. Baud biarkan `2400`.
4. Tekan **Buka port**. Status berubah menjadi port terbuka, 2400 baud, 8N1. Log menulis `Buka COMx @ 2400`.
5. Biarkan tiga kanal `$000`, `$100`, dan `$200` tercentang, atau matikan yang tidak ingin dikirim. Tiap kanal punya checkbox **Statis** (default mati). Jika statis dinyalakan, pesan punya dua segmen (diam + jalan). Jika mati, seluruh teks menjadi teks bergerak.
6. Tekan **Kirim**.

Teks yang terkirim berbentuk seperti ini (tanpa statis):

```text
$000~Menuju Blok M%$100~Cibubur - Blok M%$200~Cibubur - Blok M%
```

Atau dengan statis dinyalakan:

```text
$000~Menuju Blok M%$100~1K|~Cibubur - Blok M%$200~1K|~Cibubur - Blok M%
```

Log menampilkan jumlah byte dan teks yang sama. Itu tandanya pengirim berjalan.

Kalau **Buka port** gagal karena port sedang dipakai, tutup program lain yang memegang port itu, termasuk `TJBX.Rebuild.exe`.

`run build` hanya meng-compile pengirim ke `build\sender` tanpa membuka jendela. Tutup jendelanya dulu. Exe yang masih terbuka mengunci file hasil compile.

## Konfigurasi

`run tjbx` menyalin `TJBX.local.txt` menjadi `build\controller\TJBX.txt`. Isi lokalnya:

```xml
<BTPort>TCP:5000</BTPort>
<RTPort>COM3</RTPort>
```

`BTPort` `TCP:5000` membuat pengontrol menunggu teks di `127.0.0.1:5000`. `RTPort` `COM3` adalah kabel USB ke layar. `TJBX.txt` di root tetap konfigurasi paket resmi (`VSP1` dan `COM5`). Selama `TJBX.local.txt` ada, `run tjbx` memakai berkas lokal itu.

Driver com0com yang terpasang tetap berstatus Error kode 52. Sambungan `TCP:5000` tidak memakai driver itu, karena peran port virtual di sini hanya mengantar teks di dalam laptop yang sama.
