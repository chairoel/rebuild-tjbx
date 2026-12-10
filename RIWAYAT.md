# Riwayat pengerjaan TJBX Rebuild

Catatan urut seluruh langkah 9–10 Desember 2026: yang berhasil, yang gagal, yang sempat diduga lalu disingkirkan, dan yang diunduh tetapi tidak dipakai. Detail hex dan tabel probe ada di [DIAGNOSTIK.md](DIAGNOSTIK.md). Perbandingan tiga salinan exe ada di [RINGKASAN.md](RINGKASAN.md). Cara menjalankan ada di [MENJALANKAN.md](MENJALANKAN.md).

`PENGUJIAN.md` berhenti pada 10 Desember pukul 17:40, saat panel masih diam. Kesimpulan di bagian atas berkas itu sudah tidak berlaku.

## Hasil akhir

`TJBX.Rebuild.exe` mengirim teks ke panel ONBON BX-5U1 di `COM3` dan panel menampilkannya. Jalur teks dari jendela pengirim ke pengontrol memakai `127.0.0.1:5000`. Frame biner ke layar memakai protokol yang sudah ada di source hasil decompile tahun 2017, lewat `System.IO.Ports.SerialPort`. SDK ONBON yang diunduh tidak ikut di-compile dan tidak dipanggil.

Panel uji hanya ada di address 3. Screen 1, 2, dan 4 timeout. Itu sesuai dengan hardware yang terpasang di meja.

## 9 Desember — sumber, pengirim, dan port

| Langkah | Hasil |
|---|---|
| Proyek decompile `TJBX 20170429` dimasukkan ke repo | Berhasil. Commit awal `e1922fe` |
| Tiga salinan dibandingkan: proyek ini, image OBU `liliput-tj-bx`, paket resmi `TJBX_Transjakarta_20170429` | `TJBX.exe` image dan paket resmi sama, 49.664 byte, hash SHA-256 sama. Yang beda hanya `TJBX.txt` |
| `vspd.dll` diperiksa | DLL port virtual `VSP0`/`VSP1` untuk Windows CE ARM. Tidak dipanggil `TJBX.exe` dan tidak bisa dimuat di Windows 11 |
| com0com dipasang sebagai `COM10`/`COM11` | Gagal. Perangkat `ROOT\COM0COM\0000` Error kode 52, driver tidak bertanda tangan. Test signing tidak diaktifkan |
| Pengganti port virtual | Berhasil. `BTPort` `TCP:5000` membawa teks di laptop yang sama, peran yang di bus diisi `VSP0`/`VSP1`. `vspd.dll` tidak dimuat di Windows 11, nama `VSP1` ditolak `SerialPort`, dan com0com tertahan Error kode 52. Alasan ada di README, bagian Mengapa `TCP:5000` menggantikan port virtual |
| Jendela `TestSender` dibuat | Berhasil. Menggantikan bagian pengirim teks aplikasi bus |
| `run.cmd` dan hasil compile di `build\` | Berhasil. Pengontrol bernama `TJBX.Rebuild.exe` supaya tidak tertukar dengan exe 2017 |
| Teks dari pengirim sampai ke pengontrol | Berhasil. Konsol menulis `Menunggu teks di 127.0.0.1:5000.` lalu menerima pesan |
| Tulis program ke panel lewat `COM3` | Gagal. `StartFileTransf` kirim 42 byte, respons 0 byte, timeout |
| Log hex ditambahkan di `BxScreen` | Berhasil sebagai alat lihat. Tidak mengubah hasil: tetap 0 byte |

`TJBX.txt` resmi tetap `BTPort` `VSP1` dan `RTPort` `COM5`. Uji laptop memakai `TJBX.local.txt`. `run tjbx` menyalin berkas lokal ke `build\controller\TJBX.txt`.

## 9 Desember — probe RS-485, semuanya diam

Empat tool dibuat dan di-compile ke `build\controller\`: `Probe.exe`, `LedTest.exe`, `DeepProbe.exe`, `TimingProbe.exe`.

| Yang dicoba | Hasil |
|---|---|
| Baud 9600, 57600, 115200 | Diam |
| Alamat broadcast `FE-FF` dan address 1–4 | Diam |
| Kabel A/B normal dan terbalik | Diam |
| RTS HIGH, LOW, tetap, toggle, `Handshake.RequestToSend` | Diam |
| DTR on dan off | Diam |
| Jeda setelah kirim 0, 1, 5, 10, 20, 50, 100 ms | Diam |
| Mendengarkan tanpa mengirim, 2–10 detik | Diam |
| LED TX adapter | Berkedip. Data keluar dari laptop |

Pengukuran: tegangan A–B panel 3,8 V (bus idle valid). Adapter saat idle di bawah 1 V, normal untuk half-duplex.

Dugaan saat itu, urut dari yang paling dipercaya: tidak ada ground bersama, receiver adapter mati karena EEPROM FTDI, atau kabel masuk konektor yang salah. Baud, alamat, polaritas, timing RTS, dan DTR sudah disingkirkan.

Dokumentasi ONBON diunduh ke `document-onbon/` (sekarang `docs/onbon/`): HTML asli, markdown, terjemahan Inggris, PDF manual LedshowTW. Satu kali markdown hasil konversi sempat menggantikan HTML asli; HTML dikembalikan dan markdown disimpan di folder terpisah.

## 10 Desember — hardware masih disalahkan

| Langkah | Hasil |
|---|---|
| Kabel GND disambung ke pin 5 DB9 | Masih 0 byte. Dugaan ground bersama gugur |
| PCB panel diperiksa | IC transceiver **SP485EE**. Board adalah varian BX-5U1 (U+S), RS-485 memang ada. Pin A/B/GND ke DB9 sudah benar |
| Adapter kedua, CH340 + SP485EE di `COM4` | Hasil sama, 0 byte. Bukan satu adapter FTDI yang rusak |
| Loopback: A dan B adapter dipendekkan, `LoopbackTest.exe` | Diam di kedua adapter |
| Arti loopback itu | Belakangan dipahami: pada RS-485 half-duplex auto-direction, receiver dimatikan saat mengirim supaya tidak ada echo. Diam pada loopback **bukan bukti** receiver rusak |
| Capture bus asli `sample-new-armada-hex-baudrate-57600.txt` diurai (`ParseCapture.exe`) | 4223 byte, 23+ frame, 57600 baud. Panel di bus menjawab StartFileTransf, GetMemVolume, ReadDir, dan WriteFile |
| Frame StartFileTransf dari capture dikirim ulang apa adanya (`ReplayCapture.exe`) ke address 1–4 | Diam. Frame yang bekerja di bus tidak dijawab panel di meja |

Sampai di sini dugaan yang tersisa: kedua adapter tidak bisa menerima, panel perlu diatur lewat USB dulu, atau bagian RS-485 panel rusak.

## 10 Desember — titik balik, lalu penyebab yang salah

LedshowTW 2017 V23.08.16.00 dipasang.

| Langkah | Hasil |
|---|---|
| Parameters read-back lewat USB | Berhasil. Nama LED00003, ID **3**, tipe BX-5U1, 64×16, single color, baud **57600**, serial COM3 |
| Kirim teks "Test Transjakarta" dari LedshowTW lewat COM3 | Berhasil. Status: "Send LED00003 of the program data successfully!" |

Ini menyingkirkan "adapter tidak bisa menerima" dan "panel RS-485 rusak". COM3 dua arah. Masalah ada di frame yang dikirim tool kita.

Dugaan berikutnya: `.NET SerialPort` tidak punya `RTS_CONTROL_TOGGLE`, jadi RTS turun sebelum byte terakhir benar-benar keluar. `ToggleProbe.exe` dibuat untuk uji itu. **Dugaan ini salah.** Setelah frame diperbaiki, `SerialPort` biasa sudah cukup. P/Invoke ke `SetCommState` tidak diperlukan.

## 10 Desember — empat bug frame, lalu teks tampil

Semua tool probe menyusun frame sendiri dan salah di empat tempat. Source TJBX yang di-decompile sudah benar.

| Bagian | Yang dikirim probe | Yang dipakai TJBX |
|---|---|---|
| CRC16 nilai awal | `0xFFFF` (MODBUS) | `0` (CRC-16/ARC) |
| Body Ping | 2 byte `{A2,00}` | 5 byte `{01,A2,00,00,00}` |
| SrcAddr | `{00,80}` | `{00,00}` |
| DeviceType | `{52,05}` | `{55,02}` = 597 = BX-5U1, dari base64 `VQI=` |

`CorrectProbe.exe` lalu dapat respons 77 byte dari address 3 pada kelima pengaturan RTS, termasuk toggle manual. Broadcast dan address 1 tetap diam, karena panel hanya menjawab address 3.

Konfigurasi uji disesuaikan di `TJBX.local.txt`: `RTPort` `COM3`, `BTPort` `TCP:5000`, `DeviceType` `VQI=`, 64×16, `ColorType` 1. `TJBX.Rebuild.exe` menyelesaikan tujuh langkah untuk screen 3 (address 3):

| Langkah | TX | RX |
|---|---|---|
| StartFileTransf | 42 | 46 |
| StartReadDir | 44 | 48 |
| ReadDirBlock | 44 | 64, berkas `P000` |
| GetMemVolume | 42 | 54, sekitar 1,4 MB kosong |
| StartWriteFile | 56 | 46 |
| WriteFileBlock | 529 | 46, 478 byte |
| EndFileTransf | 42 | 46 |

Teks "Test Transjakarta" tampil di panel. Screen lain timeout karena tidak ada panel di address itu.

## Kesalahan konfigurasi yang sempat terjadi

| Kejadian | Perbaikan |
|---|---|
| `TJBX.txt` produksi sempat diubah untuk uji lokal | Dikembalikan dari git. Uji hanya lewat `TJBX.local.txt` |
| Screen uji sempat memakai BTID `$300` | `$300` tidak ada. Yang ada `$000`, `$100`, `$200` |
| Mapping BTID mengikuti paket 2017, bukan panel bus yang dipakai | Dikoreksi: `$200` screen 1 depan 128×32, `$000` screen 2 dalam 96×16, `$100` screen 3 dan 4 samping 96×16 |
| DeviceType produksi `UgU=` dipakai ke panel uji | Panel uji BX-5U1 memakai `VQI=` (597). `UgU=` tetap di `TJBX.txt` produksi |
| `TestSender` di-Sambungkan saat `TJBX.Rebuild.exe` belum jalan | Pesan: "TJBX belum menunggu di 127.0.0.1:5000". Pengontrol harus jalan lebih dulu |
| `run tjbx` / `run build` gagal menulis exe | Proses lama masih memegang berkas. Ditutup, lalu build ulang berhasil |

## SDK ONBON — diunduh, tidak dipakai

Paket **BX-5 series SDK V20241105** (sekitar 212 MB) diunduh dari situs ONBON. Contoh C# diekstrak ke `sdk-reference/`, lalu dipindah ke `docs/sdk/`. Isinya antara lain `bxdualsdk.cs`, `bx_sdk_dual.dll`, `Program_Send_txt.cs`, dan `LedSDKDemo_CSharp`.

Tidak ada yang memakai itu:

- `TJBX.Rebuild.exe` tidak memuat `bx_sdk_dual.dll`
- `TestSender` tidak mereferensikan `bxdualsdk`
- Tool di `tools/` tidak mereferensikannya
- `run.cmd` tidak meng-compile folder itu

Teks ke panel memakai frame OFS dari source TJBX 2017. API `bxDual_*` di SDK itu untuk generasi controller lain (seri G5/G6). `docs/onbon/DOKUMENTASI-ONBON.md` dan bagian akhir `PENGUJIAN.md` masih menulis "perlu download SDK" sebagai langkah berikutnya. Kalimat itu sudah kedaluwarsa: paketnya sudah ada, dan program yang berjalan tidak membutuhkannya.

## Setelah komunikasi berhasil

| Langkah | Hasil |
|---|---|
| Kanal pengirim diseragamkan | `$000`, `$100`, dan `$200` memakai bentuk yang sama. Teks statis opsional di semua kanal, termasuk `$000`. Default statis mati: satu segmen warna berarti seluruh teks bergerak |
| Log konsol berwarna | Cyan langkah, hijau sukses, merah gagal, kuning teks masuk, abu-abu hex |
| README dan MENJALANKAN diperbarui | Mapping BTID, statis opsional, dan warna log tercatat |
| Struktur folder proyek | Sembilan tool pindah ke `tools/`. Dokumentasi ONBON ke `docs/onbon/`. SDK ke `docs/sdk/`. Foto panel ke `docs/` (berkas `.jpeg` ada di `.gitignore`, jadi tidak lewat `git mv`) |
| Sumber `TJBX/` dikelompokkan | 36 berkas yang tadinya rata di `TJBX/` pindah ke `Screen/`, `Protocol/`, `Commands/Led/`, dan `Commands/Ofs/`. Empat berkas akar tetap: `Program`, `Configuration`, `Log`, `Extensions`. Namespace tetap `TJBX`, jadi frame ke panel tidak berubah. `run.cmd` meng-compile kelima lokasi karena `csc.exe` tidak masuk subfolder. `run tjbx` berhasil; tiga peringatan compiler sama seperti sebelum pemindahan. Penjelasan tiap folder dan alur teks ada di README, bagian Sumber TJBX |
| Presentasi `presentasi.html` | 17 slide. Diagram ASCII arsitektur berantakan, diganti kotak HTML. Isi slide diubah rata atas supaya tidak tertutup bar navigasi. Tiga tangkapan ditambahkan: foto panel, konsol berwarna, jendela TestSender |
| Uji ulang 10 Desember malam | TestSender kirim 63 byte. Screen 3 `write program success`. Screen 2 dan 4 (serta screen 1 pada percobaan `$200`) `write program failed` karena panel fisik hanya address 3 |

## Di mana tiap catatan berada

| Berkas | Isi | Batas |
|---|---|---|
| `RIWAYAT.md` | Seluruh langkah, berhasil dan gagal | Berkas ini |
| `DIAGNOSTIK.md` | Probe, tegangan, capture, empat bug frame, tabel TX/RX | Hanya jalur serial |
| `RINGKASAN.md` | Hash exe, `vspd.dll`, com0com, beda `TJBX.txt` | Pemeriksaan 9 Desember |
| `MENJALANKAN.md` | Perintah yang dipakai sekarang | Bukan riwayat |
| `PENGUJIAN.md` | Centang uji laptop | Terhenti 10 Des 17:40, sebelum frame diperbaiki |
| `presentasi.html` | Ringkas untuk dipresentasikan | Bukan log langkah |
| `docs/onbon/` | Dokumen ONBON yang diunduh | Bukan catatan uji |
| `docs/sdk/` | Demo C# SDK yang tidak dipakai program | Lihat bagian SDK di atas |
