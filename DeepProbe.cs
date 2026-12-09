using System;
using System.IO.Ports;
using System.Threading;

/// <summary>
/// Probe mendalam — coba beberapa konfigurasi port dan polling ketat.
/// Juga cek apakah GND tersambung lewat test sederhana.
/// </summary>
class DeepProbe
{
    static byte[] pingFrame = new byte[] {
        0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5,
        0xFE, 0xFF, 0x00, 0x00, 0x05, 0x00, 0x52, 0x05,
        0x00, 0x00, 0x0A, 0x00, 0x00, 0x90, 0x96, 0x42,
        0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x05, 0x00,
        0x9F, 0xFE, 0x79, 0x01, 0xA2, 0x00, 0x00, 0x00,
        0x5A, 0x5A
    };

    static string Hex(byte[] data, int count)
    {
        if (count == 0) return "(kosong)";
        string[] p = new string[Math.Min(count, 64)];
        for (int i = 0; i < p.Length; i++) p[i] = data[i].ToString("X2");
        string s = string.Join("-", p);
        if (count > 64) s += "... +" + (count - 64) + " byte lagi";
        return s;
    }

    static void TryConfig(string portName, int baud, bool dtr, bool rts,
                           Handshake hs, string label)
    {
        Console.WriteLine("\n--- " + label + " ---");
        Console.WriteLine("    " + portName + " @ " + baud + ", DTR=" + dtr +
                          ", RTS=" + rts + ", Handshake=" + hs);

        SerialPort port = new SerialPort(portName, baud);
        port.DtrEnable = dtr;
        port.RtsEnable = rts;
        port.Handshake = hs;
        port.ReadTimeout = 100;
        port.WriteTimeout = 1000;
        port.ReadBufferSize = 4096;

        try { port.Open(); }
        catch (Exception ex)
        {
            Console.WriteLine("    Gagal buka: " + ex.Message);
            return;
        }

        Thread.Sleep(100);
        port.DiscardInBuffer();

        // Kirim ping broadcast
        Console.Write("    Kirim ping broadcast (42 byte)... ");
        try { port.Write(pingFrame, 0, pingFrame.Length); }
        catch (Exception ex)
        {
            Console.WriteLine("gagal: " + ex.Message);
            port.Close();
            return;
        }
        Console.WriteLine("terkirim.");

        // Kalau pakai RTS untuk arah, matikan setelah kirim
        if (rts && hs == Handshake.None)
        {
            // Tunggu byte terakhir selesai terkirim
            int txMs = (int)Math.Ceiling(pingFrame.Length * 10.0 / (baud / 1000.0)) + 2;
            Thread.Sleep(txMs);
            port.RtsEnable = false;
        }

        // Polling ketat 5 detik
        Console.Write("    Polling 5 detik");
        DateTime start = DateTime.Now;
        int totalRead = 0;
        byte[] allData = new byte[4096];

        while ((DateTime.Now - start).TotalMilliseconds < 5000)
        {
            int avail = port.BytesToRead;
            if (avail > 0)
            {
                int read = port.Read(allData, totalRead, Math.Min(avail, allData.Length - totalRead));
                totalRead += read;
                Console.Write(" [" + read + "b @" + (int)(DateTime.Now - start).TotalMilliseconds + "ms]");
            }
            Thread.Sleep(5);
        }

        if (totalRead > 0)
        {
            Console.WriteLine("\n    >>> RESPONS! " + totalRead + " byte: " + Hex(allData, totalRead));
        }
        else
        {
            Console.WriteLine(" — kosong.");
        }

        // Info pin status
        try
        {
            Console.WriteLine("    Pin status: CTS=" + port.CtsHolding +
                              ", DSR=" + port.DsrHolding +
                              ", CD=" + port.CDHolding);
        }
        catch { }

        port.Close();
    }

    static void Main(string[] args)
    {
        string portName = args.Length > 0 ? args[0] : "COM3";

        Console.WriteLine("Deep Probe ONBON BX — " + portName);
        Console.WriteLine("Panel harus menyala dan kabel tersambung.\n");

        // Daftar port yang terlihat
        Console.Write("Port tersedia: ");
        string[] ports = SerialPort.GetPortNames();
        Console.WriteLine(ports.Length > 0 ? string.Join(", ", ports) : "(tidak ada)");

        // Konfigurasi 1: Original (seperti kode TJBX asli, tanpa DTR/RTS)
        TryConfig(portName, 57600, false, false, Handshake.None,
                  "1. Original (DTR=off, RTS=off)");

        // Konfigurasi 2: DTR+RTS on
        TryConfig(portName, 57600, true, true, Handshake.None,
                  "2. DTR+RTS on");

        // Konfigurasi 3: RTS toggle (RS485 half-duplex, RTS=high kirim)
        TryConfig(portName, 57600, true, true, Handshake.None,
                  "3. RTS toggle (high kirim, low terima)");

        // Konfigurasi 4: Handshake.RequestToSend
        TryConfig(portName, 57600, true, false, Handshake.RequestToSend,
                  "4. Handshake=RTS (hardware flow control)");

        // Konfigurasi 5: 9600 baud (beberapa panel BX-5U default 9600)
        TryConfig(portName, 9600, true, true, Handshake.None,
                  "5. Baud 9600, DTR+RTS on");

        // Konfigurasi 6: 115200 baud
        TryConfig(portName, 115200, true, true, Handshake.None,
                  "6. Baud 115200, DTR+RTS on");

        // Konfigurasi 7: DTR on saja, RTS off
        TryConfig(portName, 57600, true, false, Handshake.None,
                  "7. DTR=on, RTS=off");

        // Konfigurasi 8: Kirim setelah delay panjang (panel mungkin butuh waktu boot)
        Console.WriteLine("\n--- 8. Pasif: dengarkan 10 detik tanpa kirim apa-apa ---");
        SerialPort listenPort = new SerialPort(portName, 57600);
        listenPort.DtrEnable = true;
        listenPort.RtsEnable = false;
        try
        {
            listenPort.Open();
            Console.Write("    Mendengarkan");
            DateTime s = DateTime.Now;
            int total = 0;
            byte[] buf = new byte[4096];
            while ((DateTime.Now - s).TotalMilliseconds < 10000)
            {
                if (listenPort.BytesToRead > 0)
                {
                    int r = listenPort.Read(buf, total, Math.Min(listenPort.BytesToRead, buf.Length - total));
                    total += r;
                    Console.Write(" [" + r + "b]");
                }
                Thread.Sleep(10);
            }
            if (total > 0)
                Console.WriteLine("\n    >>> DATA MASUK! " + total + " byte: " + Hex(buf, total));
            else
                Console.WriteLine(" — tidak ada data masuk.");

            Console.WriteLine("    Pin: CTS=" + listenPort.CtsHolding +
                              ", DSR=" + listenPort.DsrHolding +
                              ", CD=" + listenPort.CDHolding);
            listenPort.Close();
        }
        catch (Exception ex) { Console.WriteLine("    " + ex.Message); }

        Console.WriteLine("\nSelesai.");
    }
}
