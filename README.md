# TJBX

Sumber hasil decompile **TJBX 20170429**, pengontrol layar LED ONBON BX di OBU Transjakarta, plus jendela pengirim untuk pengujian di laptop.

Aplikasi 2017 membaca teks berjalan dari `BTPort` pada 2400 baud, lalu mengirim frame biner ke layar lewat `RTPort` pada 57600 baud. Uji di laptop ini memakai `TJBX.local.txt`: teks masuk lewat `127.0.0.1:5000`, dan layar memakai `COM3`. Langkah menjalankannya ada di [MENJALANKAN.md](MENJALANKAN.md). Catatan perbandingan dengan image OBU dan paket installer ada di [RINGKASAN.md](RINGKASAN.md).

## Isi proyek

| Path | Isi |
|---|---|
| `TJBX/` | Sumber program konsol |
| `TJBX.txt` | Konfigurasi layar dari paket resmi 14 Juli 2017 (`VSP1`, `COM5`) |
| `TJBX.local.txt` | Konfigurasi uji laptop (`TCP:5000`, `COM3`) |
| `TestSender/` | Jendela pengirim teks, pengganti bagian serial aplikasi bus |
| `run.cmd` | Perintah pendek untuk menjalankan dan meng-compile |
| `MENJALANKAN.md` | Langkah menjalankan pengirim dan pengontrol |
| `RIWAYAT.md` | Seluruh langkah 9–10 Desember, yang berhasil dan yang gagal |
| `DIAGNOSTIK.md` | Riwayat diagnostik RS-485 dan root cause |
| `RINGKASAN.md` | Hasil pemeriksaan exe asli, konfigurasi, dan port |
| `tools/` | Tool diagnostik RS-485 (CorrectProbe, ToggleProbe, dll.) |
| `docs/onbon/` | Dokumentasi resmi ONBON (protokol, SDK, manual) |
| `docs/sdk/` | Demo C# BX-5 SDK ONBON. Diunduh sebagai referensi, tidak dipanggil program yang berjalan |

## Kebutuhan

- Windows
- .NET SDK 8, untuk `TestSender`
- .NET Framework 3.5, untuk meng-compile `TJBX.Rebuild.exe` lewat `csc.exe`

## Perintah

Jalankan dari folder proyek ini.

| Perintah | Hasil |
|---|---|
| `run` | Membuka jendela pengirim |
| `run build` | Meng-compile jendela pengirim |
| `run tjbx` | Meng-compile `build\controller\TJBX.Rebuild.exe`, lalu menyalin `TJBX.local.txt` ke `build\controller\TJBX.txt`. Kalau berkas lokal tidak ada, yang disalin adalah `TJBX.txt` |

Tutup jendela pengirim sebelum `run build`. File exe yang masih terbuka mengunci hasil compile.

`TJBX.Rebuild.exe` keluar dengan mengetik `q` lalu Enter. Nama ini dipakai supaya tidak tertukar dengan `TJBX.exe` asli tahun 2017.

## Pesan serial

Jendela pengirim menulis format yang sama dengan aplikasi bus. Setiap pesan diakhiri `%`.

```text
$000~Menuju Blok M%$100~1K|~Cibubur - Blok M%$200~1K|~Cibubur - Blok M%
```

| Bagian | Arti |
|---|---|
| `$000`, `$100`, `$200` | `BTID` layar tujuan |
| `~` | Kuning |
| `{` | Merah |
| `}` | Hijau |

Pada teks dua bagian, potongan pertama tampil diam dan potongan kedua berjalan. Bagian statis tidak wajib — jika hanya satu segmen warna, seluruh teks menjadi teks bergerak.

### Mapping BTID ke layar

| BTID | Screen | Resolusi | Posisi |
|------|--------|----------|--------|
| `$200` | 1 | 128×32 | Depan bus |
| `$000` | 2 | 96×16 | Dalam bus |
| `$100` | 3 & 4 | 96×16 | Samping (2 panel) |

## Sambungan di laptop ini

| Pengaturan | Nilai di `TJBX.local.txt` | Peran |
|---|---|---|
| `BTPort` | `TCP:5000` | Pengontrol menunggu teks di `127.0.0.1:5000` |
| `RTPort` | `COM3` | Kabel USB ke layar BX-5U1, 57600 baud |
| `DeviceType` | `VQI=` (0x0255) | BX-5U1, ID 597 |
| Resolusi | 64×16 | Panel uji single-color |
| Screen 3 | `$100`, address 3 | Panel BX-5U1 yang terpasang |

`run tjbx` menyalin berkas itu menjadi `build\controller\TJBX.txt`. `TJBX.txt` di root tetap konfigurasi paket resmi: `BTPort` `VSP1` dan `RTPort` `COM5`.

Pengirim bawaan memakai sambungan **Langsung ke TJBX**. Tekan **Sambungkan**, lalu **Kirim**. Pilihan **Port serial** menulis teks ke port `COM` pada 2400 baud. Dua program tidak bisa membuka port `COM` yang sama bersamaan.

Di OBU, `vspd.dll` membuat pasangan `VSP0`/`VSP1` supaya aplikasi bus dan TJBX di komputer yang sama saling mengirim teks, seolah ada kabel serial di antara keduanya. DLL itu untuk Windows CE ARM, jadi tidak dimuat di Windows 11. Nama `VSP1` juga ditolak `SerialPort` desktop karena tidak diawali `COM`.

com0com sempat dipasang untuk membuat pasangan bernama `COM10`/`COM11`. Windows menolak driver-nya: perangkat `ROOT\COM0COM\0000` berstatus Error kode 52 karena driver tidak bertanda tangan. Mengaktifkan test signing mengubah pengamanan boot, dan langkah itu tidak diambil.

`127.0.0.1:5000` mengisi peran pasangan virtual itu: membawa teks dari pengirim ke pengontrol di laptop yang sama. Kabel fisik ke layar tetap `COM3`.

Hasil compile pengirim ada di `build\sender`. Pengontrol ada di `build\controller`. Keduanya terpisah dari folder sumber `TJBX`.

## Keselarasan dengan aplikasi 2017

Yang mengikuti aplikasi 2017:

- Format pesan `$BTID`, warna, dan penutup `%`
- Tabel layar paket resmi: layar 1 `$200` 128×32, layar 2 `$000` 96×16, layar 3–4 `$100` 96×16
- Frame biner ke panel pada 57600 baud
- Port serial 2400 bila `BTPort` tidak diawali `TCP:`

Yang dipakai khusus untuk uji di laptop ini:

- `TJBX.local.txt` dengan `TCP:5000`, `COM3`, dan DeviceType `VQI=` (BX-5U1)
- Jendela pengirim di `TestSender` dengan statis opsional di semua kanal
- Log berwarna di konsol pengontrol (hijau/merah/kuning/cyan/abu-abu)
- Nama hasil compile `TJBX.Rebuild.exe`, terpisah dari `TJBX.exe` tahun 2017
