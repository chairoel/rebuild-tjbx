# Menjalankan proyek

Langkah di bawah dijalankan dari folder proyek ini, di PowerShell atau Command Prompt. Perintah `run` adalah `run.cmd`.

Ada dua program:

| Program | Peran | Hasil compile |
|---|---|---|
| Pengirim serial | Menggantikan aplikasi bus. Menulis teks ke port pada 2400 baud | `build\sender\TJBX.TestSender.exe` |
| Pengontrol | `TJBX.Rebuild.exe`. Membaca teks itu, lalu menulis frame layar pada 57600 baud | `build\controller\TJBX.Rebuild.exe` |

Pengirim serial bisa dicoba dengan satu USB serial. Uji sampai ke layar LED butuh dua port `COM` yang berbeda, karena kedua program tidak bisa membuka port yang sama.

## Yang perlu terpasang

- Windows
- .NET SDK 8, untuk pengirim serial
- .NET Framework 3.5, untuk `csc.exe` yang membuat `TJBX.Rebuild.exe`

Cek port yang terlihat:

```powershell
Get-PnpDevice -Class Ports | Select-Object Status, FriendlyName
```

`Status` harus `OK`. Pada pemeriksaan laptop ini, port yang ada adalah **USB Serial Port (COM3)**. `VSP1` dan `COM5` tidak ada.

## 1. Pengirim serial saja

Langkah ini memastikan laptop bisa menulis format teks bus ke kabel USB serial. Layar LED belum ikut.

1. Tutup jendela pengirim serial jika masih terbuka.
2. Jalankan:

```text
run
```

Perintah itu meng-compile bila perlu, lalu membuka jendela **Pengirim Serial TJBX**.

3. Pilih port USB, misalnya `COM3`. Baud biarkan `2400`.
4. Tekan **Buka port**. Status berubah menjadi port terbuka, 2400 baud, 8N1. Log menulis `Buka COMx @ 2400`.
5. Biarkan tiga kanal `$000`, `$100`, dan `$200` tercentang, atau matikan yang tidak ingin dikirim.
6. Tekan **Kirim**.

Teks yang terkirim berbentuk seperti ini:

```text
$000~Menuju Blok M%$100~1K|~Cibubur - Blok M%$200~1K|~Cibubur - Blok M%
```

Log menampilkan jumlah byte dan teks yang sama. Itu tandanya pengirim serial berjalan.

Kalau **Buka port** gagal karena port sedang dipakai, tutup program lain yang memegang port itu, termasuk `TJBX.Rebuild.exe`.

`run build` hanya meng-compile pengirim serial ke `build\sender` tanpa membuka jendela. Tutup jendelanya dulu. Exe yang masih terbuka mengunci file hasil compile.

## 2. Compile pengontrol

```text
run tjbx
```

Perintah ini membuat `build\controller\TJBX.Rebuild.exe` dan menyalin `TJBX.txt` dari root proyek ke folder yang sama. Exe membaca salinan di sebelahnya, bukan file di root.

Jalankan:

```text
build\controller\TJBX.Rebuild.exe
```

Dengan `TJBX.txt` bawaan, program menulis `TJBX 20170429.` lalu berhenti:

```text
The given port name does not start with COM/com or does not resolve to a valid serial port.
```

Itu terjadi karena `BTPort` masih `VSP1`. Nama itu hanya ada di OBU Windows CE. Windows desktop menolaknya. Langkah berikut baru bisa dilanjutkan setelah port diganti.

## 3. Uji sampai ke layar

Siapkan dua port:

- Satu port untuk teks masuk, misalnya pasangan virtual serial atau ujung kabel yang dibaca pengontrol.
- Satu port lain untuk adapter layar LED.

Jangan memakai `COM3` untuk keduanya.

1. Edit `TJBX.txt` di root proyek.

```xml
<BTPort>COM3</BTPort>
<RTPort>COM4</RTPort>
```

Ganti `COM3` dan `COM4` dengan port yang benar-benar `OK`. `BTPort` menerima teks pada 2400 baud. `RTPort` mengarah ke layar pada 57600 baud.

`TJBX.txt` paket resmi menaruh layar 1 pada `$000` dan layar 2–4 pada `$200`. Saat menguji konfigurasi itu, kirim kedua kanal tersebut. Kanal `$100` adalah kanal yang dikirim aplikasi bus di image OBU. Kanal yang tidak ada di `TJBX.txt` tidak tampil di layar mana pun.

2. Compile ulang supaya salinan di samping exe ikut berubah:

```text
run tjbx
```

Kalau `TJBX.txt` hanya diubah di `build\controller`, `run tjbx` berikutnya menimpa file itu dengan salinan dari root.

3. Jalankan pengontrol dari folder `build\controller`:

```text
build\controller\TJBX.Rebuild.exe
```

Yang diharapkan: baris `TJBX 20170429.` tetap di layar, dan program menunggu. Tidak ada pesan penolakan nama port.

4. Di jendela lain, jalankan pengirim serial pada port `BTPort`, baud `2400`. Tekan **Buka port**, lalu **Kirim**.

Yang diharapkan di konsol pengontrol: teks yang masuk, lalu `Screen 1: write program success.` untuk kanal yang `BTID`-nya cocok. `write program failed` berarti port layar terbuka tetapi perangkat tidak menjawab.

5. Ketik `q` lalu Enter di konsol pengontrol untuk keluar. Konsol menulis `Port COMx Closed.`

## Yang belum bisa dilakukan dengan satu USB serial

Satu port `COM3` hanya cukup untuk langkah 1. Pengontrol dan pengirim serial tidak bisa membuka `COM3` bersamaan, dan tidak ada port kedua untuk layar. `RTPort` bawaan `COM5` juga tidak ada di laptop ini.
