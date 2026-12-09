# TJBX

Sumber hasil decompile **TJBX 20170429**, pengontrol layar LED ONBON BX di OBU Transjakarta, plus jendela pengirim serial untuk pengujian.

TJBX membaca teks berjalan dari `BTPort` pada 2400 baud, lalu mengirim frame biner ke layar lewat `RTPort` pada 57600 baud. Langkah menjalankannya ada di [MENJALANKAN.md](MENJALANKAN.md). Catatan perbandingan dengan image OBU dan paket installer ada di [RINGKASAN.md](RINGKASAN.md).

## Isi proyek

| Path | Isi |
|---|---|
| `TJBX/` | Sumber program konsol |
| `TJBX.txt` | Konfigurasi layar dari paket resmi 14 Juli 2017 |
| `TestSender/` | Pengganti bagian serial aplikasi bus |
| `run.cmd` | Perintah pendek untuk menjalankan dan meng-compile |
| `MENJALANKAN.md` | Langkah menjalankan pengirim serial dan pengontrol |
| `RINGKASAN.md` | Hasil pemeriksaan exe asli, konfigurasi, dan port |

## Kebutuhan

- Windows
- .NET SDK 8, untuk `TestSender`
- .NET Framework 3.5, untuk meng-compile `TJBX.Rebuild.exe` lewat `csc.exe`

## Perintah

Jalankan dari folder proyek ini.

| Perintah | Hasil |
|---|---|
| `run` | Membuka pengirim serial |
| `run build` | Meng-compile pengirim serial |
| `run tjbx` | Meng-compile `build\controller\TJBX.Rebuild.exe` dan menyalin `TJBX.txt` ke sebelahnya |

Tutup jendela pengirim serial sebelum `run build`. File exe yang masih terbuka mengunci hasil compile.

`TJBX.Rebuild.exe` keluar dengan mengetik `q` lalu Enter. Nama ini dipakai supaya tidak tertukar dengan `TJBX.exe` asli tahun 2017.

## Pesan serial

Pengirim serial menulis format yang sama dengan aplikasi bus. Setiap pesan diakhiri `%`.

```text
$000~Menuju Blok M%$100~1K|~Cibubur - Blok M%$200~1K|~Cibubur - Blok M%
```

| Bagian | Arti |
|---|---|
| `$000`, `$100`, `$200` | `BTID` layar tujuan |
| `~` | Kuning |
| `{` | Merah |
| `}` | Hijau |

Pada teks dua bagian, potongan pertama tampil diam dan potongan kedua berjalan. `TJBX.txt` di proyek ini menaruh layar 1 pada `$000` dan layar 2–4 pada `$200`. Aplikasi bus di image OBU mengirim `$000` dan `$100`.

## Port

`TJBX.txt` memakai `BTPort` `VSP1` dan `RTPort` `COM5`. Nama `VSP1` dibuat oleh `vspd.dll` di Windows CE, dan Windows desktop menolak nama port yang tidak diawali `COM`.

Agar pengujian di laptop terhubung:

1. Ubah `BTPort` ke port `COM` yang menerima teks dari pengirim serial.
2. Ubah `RTPort` ke port adapter layar LED.
3. Jalankan `run tjbx`, lalu `build\controller\TJBX.Rebuild.exe`.

Pengirim serial hasil `run build` berada di `build\sender`. Kedua hasil compile itu terpisah dari folder sumber `TJBX`.

Pengirim serial dan `TJBX.Rebuild.exe` tidak bisa membuka port yang sama pada saat bersamaan.
