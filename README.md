# TJBX

Sumber hasil decompile **TJBX 20170429**, pengontrol layar LED ONBON BX di OBU Transjakarta, plus jendela pengirim untuk pengujian di laptop.

Aplikasi 2017 membaca teks berjalan dari `BTPort` pada 2400 baud, lalu mengirim frame biner ke layar lewat `RTPort` pada 57600 baud. Uji di laptop ini memakai `TJBX.local.txt`: teks masuk lewat `127.0.0.1:5000`, dan layar memakai `COM3`. Langkah menjalankannya ada di [MENJALANKAN.md](MENJALANKAN.md). Catatan perbandingan dengan image OBU dan paket installer ada di [RINGKASAN.md](RINGKASAN.md).

## Isi proyek

| Path | Isi |
|---|---|
| `TJBX/` | Sumber program konsol. Pembagian folder dan alur teks ke panel ada di [Sumber TJBX](#sumber-tjbx) |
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

## Sumber TJBX

Tiga puluh enam kelas hasil decompile tadinya rata di `TJBX/`. Pada 10 Desember malam berkas itu dikelompokkan menurut peran yang sudah ada di kode. Namespace tetap `TJBX`, jadi pemanggilan antar kelas tidak berubah dan frame yang dikirim ke panel sama.

`csc.exe` tidak masuk ke subfolder. `run tjbx` karena itu meng-compile lima lokasi: `TJBX\*.cs`, `TJBX\Screen\*.cs`, `TJBX\Protocol\*.cs`, `TJBX\Commands\Led\*.cs`, dan `TJBX\Commands\Ofs\*.cs`, plus `Properties\AssemblyInfo.cs`.

| Folder | Peran |
|---|---|
| `TJBX/` | `Program`, `Configuration`, `Log`, `Extensions`. `Program` membaca teks dari `BTPort`, mencocokkan `BTID`, lalu meminta layar menulis program |
| `TJBX/Screen/` | Mengubah teks rute menjadi berkas gambar untuk satu panel |
| `TJBX/Protocol/` | Bingkai byte, checksum, amplop pesan, serta kelas dasar permintaan dan jawaban |
| `TJBX/Commands/Led/` | Perintah grup `162` (`0xA2`): ping, kunci program, nyala dan mati layar |
| `TJBX/Commands/Ofs/` | Perintah grup `161` (`0xA1`): direktori, tulis berkas, hapus, dan kapasitas memori panel |

### Screen

`Screen` di sini adalah satu panel LED, sama dengan satu elemen `<Screen>` di `TJBX.txt`. Bukan jendela di laptop.

| Berkas | Peran |
|---|---|
| `BxScreen.cs` | Satu panel: lebar, tinggi, jenis warna, kecepatan, ukuran font, `BTID`, dan port serial 57600 baud. `WriteProgram` mengirim berkas program ke panel itu |
| `BxTextCaptionArea.cs` | Menggambar teks dengan font Tahoma ke bitmap selebar panel, memotongnya per halaman, lalu mengemas tiap halaman bersama mode tampil dan kecepatan |
| `FontMetrics.cs` | Mengukur lebar teks supaya jumlah halaman geser bisa dihitung |
| `BxUtility.cs` | Mengubah bitmap menjadi bit panel. `ColorType` 1 memakai `EncodeColorR`, 2 memakai `EncodeColorRG`, 3 memakai `EncodeColor565` |
| `BxProgramFile.cs` | Mengemas area-area itu menjadi berkas program `P000` dan menempelkan CRC32 di akhir |

Satu segmen warna membuat satu area selebar panel dengan mode tampil `4` (teks berjalan). Dua segmen membuat dua area berdampingan: kiri mode `1` (diam), sisa lebar mode `4`. Lebar area diam dibulatkan ke kelipatan 8.

### Protocol dan perintah

`Protocol/` menyimpan `FrameBuilder`, `ByteUtils`, `Checksum`, `BxMessage`, `BxMessageHeader`, serta `Request`, `Response`, `AbstractLedReq`, `AbstractLedResp`, `AbstractOfsReq`, dan `AbstractOfsResp`.

`Commands/Led/` berisi `Ping`, `ReturnPingStatus`, `ProgramLock`, dan `SwitchOnOffScreen`. `Commands/Ofs/` berisi `FileInfo` plus `StartFileTransf`, `EndFileTransf`, `StartReadDir`, `ReadDirBlock`, `ReturnDirBlock`, `ReturnDirSize`, `StartWriteFile`, `WriteFileBlock`, `FileDelete`, `GetMemVolume`, dan `ReturnMemVolume`.

### Alur teks sampai ke panel

1. `Program` menerima pesan, misalnya `$100~Cibubur - Blok M%`, lalu memilih setiap `BxScreen` yang `BTID`-nya sama.
2. `BxTextCaptionArea` menggambar teks itu. `BxProgramFile.GenerateBxProgramFile` mengemasnya menjadi `P000`.
3. `BxScreen.WriteProgram` membuka port, lalu memanggil perintah OFS: `StartFileTransf`, baca direktori, `GetMemVolume`, tulis berkas per blok 1024 byte, dan `EndFileTransf`.
4. Konsol menulis `Screen N: write program success.` bila panel menjawab, atau `write program failed.` bila salah satu langkah tidak dijawab.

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
| `run ports` | Menampilkan port serial yang terlihat dan statusnya. `run port` sama |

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

### Mengapa `TCP:5000` menggantikan port virtual

Di OBU, aplikasi bus dan TJBX berjalan di mini PC yang sama. Tidak ada kabel serial di antara keduanya. `vspd.dll` membuat pasangan `VSP0`/`VSP1`. Aplikasi bus menulis teks ke `VSP0`, dan TJBX membaca `BTPort` `VSP1` pada 2400 baud. Pasangan itu berlaku seperti kabel di antara dua program.

Di laptop Windows 11 pasangan itu tidak bisa dipakai.

| Yang dicoba | Mengapa tidak jalan |
|---|---|
| `vspd.dll` | Driver port virtual untuk Windows CE ARM. `TJBX.exe` tidak memanggilnya, dan DLL itu tidak dimuat di Windows 11 |
| Nama `VSP1` | `SerialPort` desktop menolak nama yang tidak diawali `COM` |
| com0com sebagai `COM10`/`COM11` | Perangkat `ROOT\COM0COM\0000` berstatus Error kode 52 karena driver tidak bertanda tangan. Test signing tidak diaktifkan, karena itu mengubah pengamanan boot |

Yang diganti hanya jalur teks antar dua program di komputer yang sama, yaitu peran `VSP0`/`VSP1`. `BTPort` `TCP:5000` membuat pengontrol menunggu di `127.0.0.1:5000`. TestSender menyambung ke alamat itu dan mengirim format pesan yang sama. Kabel ke layar tidak ikut berubah: di bus `RTPort` tetap `COM5` pada 57600 baud, di laptop kabel itu `COM3` pada baud yang sama. `TJBX.txt` produksi tetap `VSP1` dan `COM5`.

### Nilai uji

| Pengaturan | Nilai di `TJBX.local.txt` | Peran |
|---|---|---|
| `BTPort` | `TCP:5000` | Pengganti `VSP1`. Pengontrol menunggu teks di `127.0.0.1:5000` |
| `RTPort` | `COM3` | Kabel USB ke layar BX-5U1, 57600 baud. Pengganti `COM5` di bus |
| `DeviceType` | `VQI=` (0x0255) | BX-5U1, ID 597 |
| Resolusi | 64×16 | Panel uji single-color |
| Screen 3 | `$100`, address 3 | Panel BX-5U1 yang terpasang |

`run tjbx` menyalin berkas itu menjadi `build\controller\TJBX.txt`. `TJBX.txt` di root tetap konfigurasi paket resmi: `BTPort` `VSP1` dan `RTPort` `COM5`.

Pengirim bawaan memakai sambungan **Langsung ke TJBX**. Tekan **Sambungkan**, lalu **Kirim**. Pilihan **Port serial** menulis teks ke port `COM` pada 2400 baud. Dua program tidak bisa membuka port `COM` yang sama bersamaan.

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
