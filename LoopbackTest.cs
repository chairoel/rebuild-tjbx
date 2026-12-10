using System;
using System.IO.Ports;
using System.Threading;

/// <summary>
/// Tes loopback adapter RS485.
/// Hubungkan A ke B di adapter (lepas kabel panel dulu).
/// Jika adapter bisa baca data sendiri, receiver bekerja.
///
/// Compile: %WINDIR%\Microsoft.NET\Framework\v3.5\csc.exe /nologo /out:build\controller\LoopbackTest.exe LoopbackTest.cs
/// Jalankan: build\controller\LoopbackTest.exe [port]
/// </summary>
class LoopbackTest
{
    static void Main(string[] args)
    {
        string portName = args.Length > 0 ? args[0] : "COM3";

        Console.WriteLine("=== Tes Loopback Adapter RS485 ===");
        Console.WriteLine("Port: " + portName);
        Console.WriteLine();
        Console.WriteLine("PENTING: Hubungkan A ke B di adapter (lepas kabel panel).");
        Console.WriteLine("Tekan Enter kalau sudah siap...");
        Console.ReadLine();

        byte[] testData = new byte[] { 0xAA, 0x55, 0x01, 0x02, 0x03 };

        // Konfigurasi yang dicoba
        bool[][] configs = new bool[][] {
            new bool[] { false, false },  // DTR=off, RTS=off
            new bool[] { true,  false },  // DTR=on,  RTS=off
            new bool[] { false, true  },  // DTR=off, RTS=on
            new bool[] { true,  true  },  // DTR=on,  RTS=on
        };
        string[] labels = new string[] {
            "DTR=off, RTS=off",
            "DTR=on,  RTS=off",
            "DTR=off, RTS=on",
            "DTR=on,  RTS=on",
        };

        for (int i = 0; i < configs.Length; i++)
        {
            bool dtr = configs[i][0];
            bool rts = configs[i][1];

            Console.WriteLine("--- Konfig " + (i + 1) + ": " + labels[i] + " ---");

            SerialPort port = new SerialPort(portName, 57600);
            port.DtrEnable = dtr;
            port.RtsEnable = rts;
            port.ReadTimeout = 1000;
            port.WriteTimeout = 1000;

            try { port.Open(); }
            catch (Exception ex)
            {
                Console.WriteLine("  Gagal buka: " + ex.Message);
                continue;
            }

            Thread.Sleep(100);
            port.DiscardInBuffer();

            // Kirim data
            Console.Write("  Kirim 5 byte [AA-55-01-02-03]... ");
            port.Write(testData, 0, testData.Length);

            // Tunggu data kembali
            int txTime = (int)Math.Ceiling(testData.Length * 10.0 / (port.BaudRate / 1000.0)) + 10;
            Thread.Sleep(txTime + 50);

            int avail = port.BytesToRead;
            if (avail > 0)
            {
                byte[] buf = new byte[avail];
                int read = port.Read(buf, 0, buf.Length);
                string[] hex = new string[read];
                for (int j = 0; j < read; j++) hex[j] = buf[j].ToString("X2");
                Console.WriteLine("TERIMA " + read + " byte: " + string.Join("-", hex));

                // Cek apakah data cocok
                bool match = read == testData.Length;
                if (match)
                {
                    for (int j = 0; j < testData.Length; j++)
                    {
                        if (buf[j] != testData[j]) { match = false; break; }
                    }
                }
                Console.WriteLine("  " + (match ? "COCOK! Loopback berhasil." : "Data tidak cocok, tapi ada byte masuk."));
            }
            else
            {
                Console.WriteLine("DIAM. 0 byte masuk.");
            }

            // Tes 2: Toggle RTS setelah kirim
            Console.Write("  Kirim 5 byte lalu toggle RTS... ");
            port.DiscardInBuffer();
            port.RtsEnable = rts;
            port.Write(testData, 0, testData.Length);
            Thread.Sleep(txTime);
            port.RtsEnable = !rts;  // toggle
            Thread.Sleep(50);

            avail = port.BytesToRead;
            if (avail > 0)
            {
                byte[] buf = new byte[avail];
                int read = port.Read(buf, 0, buf.Length);
                string[] hex = new string[read];
                for (int j = 0; j < read; j++) hex[j] = buf[j].ToString("X2");
                Console.WriteLine("TERIMA " + read + " byte: " + string.Join("-", hex));
            }
            else
            {
                Console.WriteLine("DIAM. 0 byte masuk.");
            }

            port.Close();
            Console.WriteLine();
        }

        Console.WriteLine("=== Tes Loopback Selesai ===");
        Console.WriteLine();
        Console.WriteLine("Jika SEMUA diam: receiver adapter tidak aktif.");
        Console.WriteLine("  -> Cek EEPROM FT232R dengan FT_PROG, cari TXDEN di CBUS.");
        Console.WriteLine("  -> Atau adapter ini transmit-only.");
        Console.WriteLine();
        Console.WriteLine("Jika ada yang TERIMA: adapter bisa receive.");
        Console.WriteLine("  -> Masalah ada di sisi panel atau protokol.");
    }
}
