# Ringkasan TJBX

Catatan dari pemeriksaan proyek decompile ini, image OBU, dan paket installer resmi. Tanggal pemeriksaan: 9 Desember 2026.

## Apa aplikasi ini

TJBX adalah program konsol Windows (.NET Framework 2.0/3.5, build `TJBX 20170429`) yang menjembatani teks berjalan ke layar LED ONBON BX.

1. Membaca pesan teks dari `BTPort` pada 2400 baud. Akhir pesan adalah `%`.
2. Empat karakter pertama adalah `BTID` layar tujuan, misalnya `$000`.
3. Warna teks: `~` kuning, `{` merah, `}` hijau.
4. Layar yang `BTID`-nya cocok menerima program gambar. TJBX mengirim frame biner ke `RTPort` pada 57600 baud.
5. Ketik `q` lalu Enter untuk keluar.

`TJBX.exe` hanya bergantung pada `TJBX.txt` di folder yang sama. `vspd.dll` tidak dipanggil oleh exe. DLL itu driver port virtual `VSP0`/`VSP1` untuk mini PC Windows CE di bus.

## Tiga salinan yang dibandingkan

| Salinan | Lokasi | Peran |
|---|---|---|
| Proyek ini | `decompiled-tjbx` | Sumber hasil decompile. Hasil compile ulang bernama `TJBX.Rebuild.exe` |
| Image OBU | `C:\Users\Andre Hutagalung\Documents\Liliput-OBU\liliput-tj-bx` | Image perangkat, berisi TJBX dan aplikasi bus (`AUTORUN.EXE`) |
| Paket resmi | `C:\Users\Andre Hutagalung\Documents\TJBX_Transjakarta_20170429` | TJBX saja, tanpa aplikasi bus. Bertanggal 14 Juli 2017 |

`TJBX.exe` di image OBU dan di paket resmi berukuran 49.664 byte dan hash SHA-256-nya sama:

`D3C00176235BA911D6FB3DA609ED6EBB93A018C10C2C5EA7467CAC6F5C31967D`

`vspd.dll` di kedua tempat juga sama. Yang berbeda hanya `TJBX.txt`. Konfigurasi di OBU terakhir diubah 14 November 2017.

Hasil compile ulang di proyek ini ditulis ke `build\controller\TJBX.Rebuild.exe`, terpisah dari folder sumber `TJBX` dan dari `TJBX.exe` asli. Ukuran dan hash-nya berbeda dari exe 2017 karena ini compile baru dari sumber decompile. Jalur serial 2400 dan penulisan layar mengikuti sumber itu. Cabang `TCP:` ditambahkan di proyek ini supaya teks bisa masuk tanpa port virtual.

`TJBX.txt` di root proyek ini disalin dari paket resmi. `TJBX.local.txt` memakai tabel layar yang sama, dengan `BTPort` `TCP:5000` dan `RTPort` `COM3`. `run tjbx` menyalin berkas lokal itu ke `build\controller\TJBX.txt`.

## Isi paket resmi

`README.txt` meminta USB dipasang ke OBU, aplikasi Transjakarta lama di-uninstall, lalu TJBX di-install. Setelah itu baris `RTPORT` di `BUSTRACKINI.txt` diubah menjadi `VSP0`, lalu OBU di-restart.

`TJBXInstaller.exe` menyalin tiga berkas ke `\Flash Disk`: `TJBX.exe`, `TJBX.txt`, dan `vspd.dll`. Installer juga mendaftarkan `VSP0` dan `VSP1`. Uninstaller hanya menghapus aplikasi Transjakarta yang lama.

## Perbedaan `TJBX.txt`

Port, tipe perangkat, jenis warna, ukuran panel, dan kecepatan geser sama. `BTPort` adalah `VSP1`. `RTPort` adalah `COM5`. `DeviceType` adalah `UgU=`. `ColorType` adalah `2` (merah-hijau).

| Layar | Paket resmi | Konfigurasi yang tertinggal di OBU |
|---|---|---|
| 1 | 128×32, font 28, kecepatan 2, `$000` | 128×32, font 28, kecepatan 2, `$100` |
| 2 | 96×16, font 14, kecepatan 4, `$200` | 96×16, font 12, kecepatan 4, `$000` |
| 3 | 96×16, font 14, kecepatan 4, `$200` | 96×16, font 12, kecepatan 4, `$100` |
| 4 | 96×16, font 14, kecepatan 4, `$200` | 96×16, font 12, kecepatan 4, `$100` |

Font 14 dan font 12 hanya mengubah besar huruf di layar 2, 3, dan 4. `BTID` memilih pesan mana yang masuk ke layar itu.

Aplikasi bus di image OBU mengirim `$000` untuk teks di dalam bus dan `$100` untuk teks samping. Image itu tidak mengirim `$200`.

- Dengan konfigurasi paket resmi, `$000` tampil di layar 1. `$100` tidak masuk ke layar mana pun. Layar 2–4 hanya berubah jika ada pesan `$200`.
- Dengan konfigurasi OBU, `$000` tampil di layar 2. `$100` tampil di layar 1, 3, dan 4.

Kalau `TJBX.txt` tidak ada, exe membuat default internal: empat layar 64×16, font 12, kecepatan 2, `BTID` `$000`, `ColorType` 1, dan `DeviceType` `VQI=`.

## Menjalankan di laptop ini

Laptop ini Windows 11 Pro 64-bit. .NET Framework 2.0, 3.5, dan 4.8 terpasang, jadi exe asli maupun hasil compile bisa mulai. Langkah uji ada di [MENJALANKAN.md](MENJALANKAN.md).

Di OBU, port virtual dipakai karena dua program berjalan di satu perangkat. Aplikasi bus menulis teks ke salah satu ujung (`VSP0` di `BUSTRACKINI.txt`), dan TJBX membaca ujung lainnya (`BTPort` `VSP1`) pada 2400 baud. `vspd.dll` yang membuat pasangan itu berarsitektur Windows CE ARM dan tidak dimuat di Windows 11.

`TJBX.txt` paket resmi tetap meminta `BTPort` `VSP1`. `SerialPort` di Windows desktop menolak nama yang tidak diawali `COM`, dengan pesan:

`The given port name does not start with COM/com or does not resolve to a valid serial port.`

com0com 3.0.0.0 sempat didaftarkan sebagai `COM10`/`COM11` agar namanya diterima `SerialPort`. Perangkat `ROOT\COM0COM\0000` berstatus Error kode 52 (`CM_PROB_UNSIGNED_DRIVER`), jadi pasangan itu tidak pernah menjadi port yang bisa dibuka. Membuat driver itu dimuat membutuhkan test signing, yang mengubah pengamanan boot. Pembaruan Windows pada 9 Desember 2026 (KB5135566, KB5135565, KB5121794, KB5137299) tidak mengubah status driver itu.

Karena itu uji di laptop memakai `TCP:5000`. Sambungan `127.0.0.1` membawa teks antar dua program di komputer yang sama, yaitu peran pasangan `VSP0`/`VSP1`. Layar tetap lewat kabel serial sungguhan.

Uji di proyek ini memakai `TJBX.local.txt`: pengirim dan pengontrol tersambung di `127.0.0.1:5000`, dan layar memakai USB Serial Port `COM3` (FTDI). Pada uji yang sama, pengontrol menampilkan `Menunggu teks di 127.0.0.1:5000.`, menerima `$000~Uji langsung`, lalu menulis `Screen 1: SFT.` dan `Screen 1: write program failed.` `COM3` terbuka, dan perangkat di ujung kabel belum menyelesaikan jawaban program layar.

Aplikasi bus di image (`AUTORUN.EXE`, GPS `COM2`, modem `COM8`, pembaca kartu `COM1`, `FLEXCAN.EXE`) untuk perangkat OBU. Di laptop, bagian pengirim teksnya diganti jendela `TestSender`.

Compile ulang memakai compiler .NET 3.5 lewat `run tjbx`. Perintah itu juga menyalin konfigurasi ke sebelah exe. Path di kode memakai `Assembly.CodeBase`. Kalau `TJBX.txt` sudah ada di sebelah exe, pemuatan lewat URI itu berhasil. Kalau berkasnya belum ada, pembuatan default gagal dengan `URI formats are not supported.`

Susunan yang berjalan di laptop ini mengikuti format pesan dan tabel layar paket resmi. Jalur masuk teksnya `TCP:5000`, port layarnya `COM3`, dan exe-nya hasil compile ulang. Itu berbeda dari `TJBX.exe` di bus, yang membaca `VSP1` pada 2400 baud dan menulis layar ke `COM5`.
