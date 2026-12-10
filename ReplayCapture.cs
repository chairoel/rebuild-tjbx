using System;
using System.IO.Ports;
using System.Threading;
using System.Collections.Generic;

/// <summary>
/// Replay frame dari sample capture ke panel.
/// Kirim StartFileTransf yang persis sama dari capture, tunggu jawaban.
///
/// Compile: %WINDIR%\Microsoft.NET\Framework\v3.5\csc.exe /nologo /out:build\controller\ReplayCapture.exe ReplayCapture.cs
/// Jalankan: build\controller\ReplayCapture.exe [port]
/// </summary>
class ReplayCapture
{
    static string Hex(byte[] data, int offset, int count)
    {
        if (count <= 0) return "(kosong)";
        string[] parts = new string[count];
        for (int i = 0; i < count; i++)
            parts[i] = data[offset + i].ToString("X2");
        return string.Join("-", parts);
    }

    static void Main(string[] args)
    {
        string portName = args.Length > 0 ? args[0] : "COM3";

        // Frame StartFileTransf ASLI dari capture — persis byte-per-byte
        // Ini request ke screen 2 (DstAddr 02 00), tapi kita coba broadcast juga
        byte[] sftScreen2 = new byte[] {
            0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5,
            0x02, 0x00, 0x00, 0x00, 0x05, 0x00, 0x52, 0x05,
            0x00, 0x00, 0x0A, 0x00, 0x00, 0x90, 0x96, 0x34,
            0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x05, 0x00,
            0x9F, 0xFE, 0x0C, 0x01, 0xA1, 0x08, 0x00, 0x00,
            0x5A, 0x5A
        };

        // Frame StartFileTransf ke screen 1 (DstAddr 01 00) dari capture
        byte[] sftScreen1 = new byte[] {
            0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5,
            0x01, 0x00, 0x00, 0x00, 0x05, 0x00, 0x52, 0x05,
            0x00, 0x00, 0x0A, 0x00, 0x00, 0x90, 0x96, 0x34,
            0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x05, 0x00,
            0x9F, 0xFE, 0x0F, 0x01, 0xA1, 0x08, 0x00, 0x00,
            0x5A, 0x5A
        };

        // Frame StartFileTransf ke screen 4 (DstAddr 04 00) dari capture
        byte[] sftScreen4 = new byte[] {
            0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5,
            0x04, 0x00, 0x00, 0x00, 0x05, 0x00, 0x52, 0x05,
            0x00, 0x00, 0x0A, 0x00, 0x00, 0x90, 0x96, 0x34,
            0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x05, 0x00,
            0x9F, 0xFE, 0x0A, 0x01, 0xA1, 0x08, 0x00, 0x00,
            0x5A, 0x5A
        };

        // Frame StartFileTransf ke screen 3 (DstAddr 03 00) dari capture
        byte[] sftScreen3 = new byte[] {
            0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5,
            0x03, 0x00, 0x00, 0x00, 0x05, 0x00, 0x52, 0x05,
            0x00, 0x00, 0x0A, 0x00, 0x00, 0x90, 0x96, 0x34,
            0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x05, 0x00,
            0x9F, 0xFE, 0x0D, 0x01, 0xA1, 0x08, 0x00, 0x00,
            0x5A, 0x5A
        };

        byte[][] frames = new byte[][] { sftScreen1, sftScreen2, sftScreen3, sftScreen4 };
        string[] labels = new string[] { "Screen 1 (01 00)", "Screen 2 (02 00)", "Screen 3 (03 00)", "Screen 4 (04 00)" };

        Console.WriteLine("=== Replay Capture: StartFileTransf ===");
        Console.WriteLine("Port: " + portName + " @ 57600");
        Console.WriteLine("Kirim frame StartFileTransf ASLI dari capture.");
        Console.WriteLine();

        SerialPort port = new SerialPort(portName, 57600);
        port.DtrEnable = true;
        port.RtsEnable = true;
        port.ReadTimeout = 3000;
        port.WriteTimeout = 1000;

        try { port.Open(); }
        catch (Exception ex)
        {
            Console.WriteLine("Gagal buka port: " + ex.Message);
            return;
        }

        Console.WriteLine(portName + " terbuka. DTR=True, RTS=True");
        Console.WriteLine();

        Thread.Sleep(200);
        port.DiscardInBuffer();

        for (int i = 0; i < frames.Length; i++)
        {
            Console.WriteLine("--- " + labels[i] + " ---");
            Console.WriteLine("  TX " + frames[i].Length + " byte: " + Hex(frames[i], 0, frames[i].Length));

            port.DiscardInBuffer();
            port.Write(frames[i], 0, frames[i].Length);

            // Tunggu byte terakhir selesai terkirim
            int txTimeMs = (int)Math.Ceiling(frames[i].Length * 10.0 / (port.BaudRate / 1000.0)) + 10;
            Thread.Sleep(txTimeMs);

            // Tunggu respons — polling sampai 3 detik
            int waited = 0;
            int totalTimeout = 3000;
            List<byte> received = new List<byte>();

            while (waited < totalTimeout)
            {
                Thread.Sleep(50);
                waited += 50;

                if (port.BytesToRead > 0)
                {
                    // Ada data masuk — baca semua, tunggu sedikit lagi
                    Thread.Sleep(100);
                    byte[] buf = new byte[port.BytesToRead];
                    int read = port.Read(buf, 0, buf.Length);
                    for (int j = 0; j < read; j++) received.Add(buf[j]);

                    // Tunggu 200ms lagi, mungkin ada lanjutan
                    Thread.Sleep(200);
                    if (port.BytesToRead > 0)
                    {
                        buf = new byte[port.BytesToRead];
                        read = port.Read(buf, 0, buf.Length);
                        for (int j = 0; j < read; j++) received.Add(buf[j]);
                    }
                    break;
                }
            }

            if (received.Count > 0)
            {
                byte[] rx = received.ToArray();
                Console.WriteLine("  >>> JAWAB! RX " + rx.Length + " byte:");
                Console.WriteLine("  " + Hex(rx, 0, rx.Length));
            }
            else
            {
                Console.WriteLine("  RX: diam (3 detik timeout).");
            }
            Console.WriteLine();

            Thread.Sleep(500); // jeda antar screen
        }

        port.Close();
        Console.WriteLine("Port ditutup.");
        Console.WriteLine();
        Console.WriteLine("Jika ada yang JAWAB: panel bekerja, adapter bisa receive!");
        Console.WriteLine("Jika semua diam: masalah fisik (kabel/adapter/panel).");
    }
}
