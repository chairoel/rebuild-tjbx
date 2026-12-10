using System;
using System.IO.Ports;
using System.Threading;

/// <summary>
/// Tes timing RS485 — coba berbagai delay antara kirim dan dengarkan.
/// Juga tes polaritas: kirim lalu dengarkan, ulang dengan A/B terbalik.
/// </summary>
class TimingProbe
{
    static byte[] pingFrame = new byte[] {
        0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5,
        0xFE, 0xFF, 0x00, 0x00, 0x05, 0x00, 0x52, 0x05,
        0x00, 0x00, 0x0A, 0x00, 0x00, 0x90, 0x96, 0x42,
        0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x05, 0x00,
        0x9F, 0xFE, 0x79, 0x01, 0xA2, 0x00, 0x00, 0x00,
        0x5A, 0x5A
    };

    static string Hex(byte[] d, int c)
    {
        if (c == 0) return "(kosong)";
        string[] p = new string[Math.Min(c, 32)];
        for (int i = 0; i < p.Length; i++) p[i] = d[i].ToString("X2");
        return string.Join("-", p) + (c > 32 ? "...+" + (c - 32) : "");
    }

    static void TestTiming(string portName, int baud, int preDelayMs,
                            int postTxDelayMs, bool rtsHigh, string label)
    {
        Console.Write("  " + label + "... ");
        SerialPort port = new SerialPort(portName, baud);
        port.DtrEnable = true;
        port.RtsEnable = rtsHigh;
        port.ReadBufferSize = 4096;

        try { port.Open(); }
        catch (Exception ex) { Console.WriteLine("gagal: " + ex.Message); return; }

        Thread.Sleep(preDelayMs);
        port.DiscardInBuffer();

        // Kirim
        port.Write(pingFrame, 0, pingFrame.Length);

        // Delay setelah kirim sebelum ganti arah
        Thread.Sleep(postTxDelayMs);

        // Ganti ke mode terima
        port.RtsEnable = !rtsHigh;
        
        // Polling 4 detik
        int totalRead = 0;
        byte[] buf = new byte[4096];
        DateTime start = DateTime.Now;
        while ((DateTime.Now - start).TotalMilliseconds < 4000)
        {
            if (port.BytesToRead > 0)
            {
                int r = port.Read(buf, totalRead, Math.Min(port.BytesToRead, buf.Length - totalRead));
                totalRead += r;
            }
            Thread.Sleep(2);
        }

        if (totalRead > 0)
            Console.WriteLine(">>> JAWAB " + totalRead + "b: " + Hex(buf, totalRead));
        else
            Console.WriteLine("diam.");

        port.Close();
    }

    static void Main(string[] args)
    {
        string portName = args.Length > 0 ? args[0] : "COM3";
        Console.WriteLine("Timing Probe RS485 — " + portName + " @ 57600\n");

        // Grup A: RTS=HIGH saat kirim, LOW saat terima, berbagai delay
        Console.WriteLine("=== A: RTS=HIGH kirim ===");
        int[] delays = new int[] { 0, 1, 5, 10, 20, 50, 100 };
        for (int i = 0; i < delays.Length; i++)
            TestTiming(portName, 57600, 100, delays[i], true,
                       "postTxDelay=" + delays[i] + "ms");

        // Grup B: RTS=LOW saat kirim, HIGH saat terima
        Console.WriteLine("\n=== B: RTS=LOW kirim (inverted) ===");
        for (int i = 0; i < delays.Length; i++)
            TestTiming(portName, 57600, 100, delays[i], false,
                       "postTxDelay=" + delays[i] + "ms");

        // Grup C: Tanpa toggle RTS (auto-direction adapter)
        Console.WriteLine("\n=== C: RTS tetap, tidak toggle (auto-direction) ===");
        foreach (bool rts in new bool[] { true, false })
        {
            Console.Write("  RTS=" + (rts ? "HIGH" : "LOW") + " tetap... ");
            SerialPort port = new SerialPort(portName, 57600);
            port.DtrEnable = true;
            port.RtsEnable = rts;
            try { port.Open(); }
            catch { Console.WriteLine("gagal."); continue; }

            Thread.Sleep(100);
            port.DiscardInBuffer();
            port.Write(pingFrame, 0, pingFrame.Length);
            // Jangan toggle RTS — biar adapter auto-direction yang atur

            int total = 0;
            byte[] buf = new byte[4096];
            DateTime start = DateTime.Now;
            while ((DateTime.Now - start).TotalMilliseconds < 4000)
            {
                if (port.BytesToRead > 0)
                {
                    int r = port.Read(buf, total, Math.Min(port.BytesToRead, buf.Length - total));
                    total += r;
                }
                Thread.Sleep(2);
            }
            if (total > 0)
                Console.WriteLine(">>> JAWAB " + total + "b: " + Hex(buf, total));
            else
                Console.WriteLine("diam.");
            port.Close();
        }

        // Grup D: Cek apakah panel kirim sesuatu sendiri (tanpa prompt)
        Console.WriteLine("\n=== D: Dengarkan 5 detik tanpa kirim (cek panel broadcast) ===");
        foreach (bool rts in new bool[] { false, true })
        {
            Console.Write("  RTS=" + (rts ? "HIGH" : "LOW") + "... ");
            SerialPort port = new SerialPort(portName, 57600);
            port.DtrEnable = true;
            port.RtsEnable = rts;
            try { port.Open(); }
            catch { Console.WriteLine("gagal."); continue; }

            int total = 0;
            byte[] buf = new byte[4096];
            DateTime start = DateTime.Now;
            while ((DateTime.Now - start).TotalMilliseconds < 5000)
            {
                if (port.BytesToRead > 0)
                {
                    int r = port.Read(buf, total, Math.Min(port.BytesToRead, buf.Length - total));
                    total += r;
                }
                Thread.Sleep(2);
            }
            if (total > 0)
                Console.WriteLine(">>> DATA " + total + "b: " + Hex(buf, total));
            else
                Console.WriteLine("diam.");
            port.Close();
        }

        Console.WriteLine("\nSelesai.");
    }
}
