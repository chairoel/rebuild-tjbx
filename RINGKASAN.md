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

Hasil compile ulang di proyek ini ditulis ke `build\controller\TJBX.Rebuild.exe`, terpisah dari folder sumber `TJBX` dan dari `TJBX.exe` asli. Exe itu bukan byte yang sama dengan exe asli. Perilaku programnya mengikuti sumber decompile, yang sesuai dengan exe asli.

`TJBX.txt` di root proyek ini dan di `bin\` disalin dari paket resmi, bukan dari image OBU.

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

Laptop ini Windows 11 Pro 64-bit. .NET Framework 2.0, 3.5, dan 4.8 terpasang, jadi exe asli maupun hasil compile bisa mulai.

Keduanya lalu berhenti. `TJBX.txt` meminta port `VSP1`, dan `SerialPort` di Windows desktop menolak nama yang tidak diawali `COM`. Pesan yang muncul:

`The given port name does not start with COM/com or does not resolve to a valid serial port.`

Port yang terlihat di laptop ini hanya USB Serial Port `COM3` (FTDI), dan statusnya belum siap. `COM5`, `VSP0`, dan `VSP1` tidak ada. `vspd.dll` berarsitektur Windows CE ARM, jadi pasangan port virtual itu hanya terbentuk di OBU.

Aplikasi bus di image (`AUTORUN.EXE`, GPS `COM2`, modem `COM8`, pembaca kartu `COM1`, `FLEXCAN.EXE`) juga untuk perangkat itu, bukan untuk laptop ini.

Agar TJBX sendiri bisa dipakai di laptop, `BTPort` harus diubah ke port `COM` yang benar-benar ada, dan `RTPort` diarahkan ke adapter layar LED setelah perangkatnya terdeteksi. Exe dijalankan dari folder yang berisi `TJBX.txt`.

Compile ulang sumber di proyek ini memakai compiler .NET 3.5:

```powershell
New-Item -ItemType Directory -Force -Path .\build\controller | Out-Null
& "$env:WINDIR\Microsoft.NET\Framework\v3.5\csc.exe" /nologo /target:exe /out:build\controller\TJBX.Rebuild.exe /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Xml.dll TJBX\*.cs Properties\AssemblyInfo.cs
```

`TJBX.txt` harus berada di sebelah `build\controller\TJBX.Rebuild.exe`. Path di kode memakai `Assembly.CodeBase`. Kalau berkas konfigurasi sudah ada, pemuatan lewat URI itu berhasil. Kalau berkasnya belum ada, pembuatan default gagal dengan `URI formats are not supported.`
