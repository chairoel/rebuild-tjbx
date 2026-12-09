using System;
using System.IO.Ports;
using System.Threading;

/// <summary>
/// Probe serial untuk panel ONBON BX lewat RS485 half-duplex.
/// RTS mengontrol arah: RTS=true kirim, RTS=false terima.
///
/// Compile: %WINDIR%\Microsoft.NET\Framework\v3.5\csc.exe /nologo /out:build\controller\Probe.exe Probe.cs
/// Jalankan: build\controller\Probe.exe [port] [baud]
/// </summary>
class Probe
{
    static byte[] BuildPingFrame(byte addrLo, byte addrHi)
    {
        byte[] body = new byte[] { 0x01, 0xA2, 0x00, 0x00, 0x00 };

        int[] T = {
            0,49345,49537,320,49921,960,640,49729,50689,1728,1920,51009,1280,50625,50305,1088,
            52225,3264,3456,52545,3840,53185,52865,3648,2560,51905,52097,2880,51457,2496,2176,51265,
            55297,6336,6528,55617,6912,56257,55937,6720,7680,57025,57217,8000,56577,7616,7296,56385,
            5120,54465,54657,5440,55041,6080,5760,54849,53761,4800,4992,54081,4352,53697,53377,4160,
            61441,12480,12672,61761,13056,62401,62081,12864,13824,63169,63361,14144,62721,13760,13440,62529,
            15360,64705,64897,15680,65281,16320,16000,65089,64001,15040,15232,64321,14592,63937,63617,14400,
            10240,59585,59777,10560,60161,11200,10880,59969,60929,11968,12160,61249,11520,60865,60545,11328,
            58369,9408,9600,58689,9984,59329,59009,9792,8704,58049,58241,9024,57601,8640,8320,57409,
            40961,24768,24960,41281,25344,41921,41601,25152,26112,42689,42881,26432,42241,26048,25728,42049,
            27648,44225,44417,27968,44801,28608,28288,44609,43521,27328,27520,43841,26880,43457,43137,26688,
            30720,47297,47489,31040,47873,31680,31360,47681,48641,32448,32640,48961,32000,48577,48257,31808,
            46081,29888,30080,46401,30464,47041,46721,30272,29184,45761,45953,29504,45313,29120,28800,45121,
            20480,37057,37249,20800,37633,21440,21120,37441,38401,22208,22400,38721,21760,38337,38017,21568,
            39937,23744,23936,40257,24320,40897,40577,24128,23040,39617,39809,23360,39169,22976,22656,38977,
            34817,18624,18816,35137,19200,35777,35457,19008,19968,36545,36737,20288,36097,19904,19584,35905,
            17408,33985,34177,17728,34561,18368,18048,34369,33281,17088,17280,33601,16640,33217,32897,16448
        };
        int crc = 0;
        for (int i = 0; i < body.Length; i++)
            crc = (crc >> 8) ^ T[(crc ^ (0xFF & body[i])) & 0xFF];
        byte crcLo = (byte)(crc & 0xFF);
        byte crcHi = (byte)((crc >> 8) & 0xFF);

        byte rnd = (byte)((DateTime.Now.Ticks / 10000 % 127) + 1);
        byte[] header = new byte[] {
            addrLo, addrHi, 0x00, 0x00, 0x05, 0x00, 0x52, 0x05,
            0x00, 0x00, 0x0A, 0x00, 0x00, 0x90, 0x96, rnd,
            0x00, 0x00, 0x00, 0x00, 0x00, 0x00
        };

        byte blenLo = (byte)(body.Length & 0xFF);
        byte blenHi = (byte)((body.Length >> 8) & 0xFF);

        byte[] preXor = new byte[header.Length + 4];
        Array.Copy(header, 0, preXor, 0, header.Length);
        preXor[header.Length] = blenLo;
        preXor[header.Length + 1] = blenHi;
        preXor[header.Length + 2] = crcLo;
        preXor[header.Length + 3] = crcHi;
        byte xor = 0;
        for (int i = 0; i < preXor.Length; i++) xor ^= preXor[i];

        byte[] msg = new byte[preXor.Length + 1 + body.Length];
        Array.Copy(preXor, 0, msg, 0, preXor.Length);
        msg[preXor.Length] = xor;
        Array.Copy(body, 0, msg, preXor.Length + 1, body.Length);

        System.Collections.Generic.List<byte> escaped = new System.Collections.Generic.List<byte>();
        escaped.AddRange(new byte[] { 0xA5,0xA5,0xA5,0xA5,0xA5,0xA5,0xA5,0xA5 });
        for (int i = 0; i < msg.Length; i++)
        {
            byte b = msg[i];
            if (b == 0x5B) { escaped.Add(0x5B); escaped.Add(0x01); }
            else if (b == 0x5A) { escaped.Add(0x5B); escaped.Add(0x02); }
            else if (b == 0xA6) { escaped.Add(0xA6); escaped.Add(0x01); }
            else if (b == 0xA5) { escaped.Add(0xA6); escaped.Add(0x02); }
            else escaped.Add(b);
        }
        escaped.Add(0x5A); escaped.Add(0x5A);
        byte[] result = new byte[escaped.Count];
        escaped.CopyTo(result);
        return result;
    }

    static string Hex(byte[] data, int offset, int count)
    {
        string[] parts = new string[count];
        for (int i = 0; i < count; i++)
            parts[i] = data[offset + i].ToString("X2");
        return string.Join("-", parts);
    }

    /// <summary>
    /// Kirim frame lewat RS485 half-duplex.
    /// RTS=true untuk kirim, lalu RTS=false untuk dengarkan.
    /// </summary>
    static byte[] SendRS485(SerialPort port, byte[] frame, int timeoutMs, bool invertRts)
    {
        port.DiscardInBuffer();

        // Aktifkan transmitter
        port.RtsEnable = !invertRts;
        Thread.Sleep(2);

        port.Write(frame, 0, frame.Length);

        // Tunggu byte terakhir selesai terkirim.
        // Di 57600 baud, 1 byte ~ 0.17ms, 42 byte ~ 7ms.
        // Tambah margin.
        int txTimeMs = (int)Math.Ceiling(frame.Length * 10.0 / (port.BaudRate / 1000.0)) + 5;
        Thread.Sleep(txTimeMs);

        // Alihkan ke mode terima
        port.RtsEnable = invertRts;
        Thread.Sleep(1);

        // Tunggu respons
        int waited = 0;
        while (waited < timeoutMs && port.BytesToRead == 0)
        {
            Thread.Sleep(10);
            waited += 10;
        }

        if (port.BytesToRead > 0)
        {
            Thread.Sleep(50);
            byte[] buf = new byte[port.BytesToRead];
            int read = port.Read(buf, 0, buf.Length);
            byte[] result = new byte[read];
            Array.Copy(buf, result, read);
            return result;
        }
        return new byte[0];
    }

    static void Main(string[] args)
    {
        string portName = args.Length > 0 ? args[0] : "COM3";
        int baud = args.Length > 1 ? int.Parse(args[1]) : 57600;

        Console.WriteLine("Probe RS485 ONBON BX — " + portName + " @ " + baud);
        Console.WriteLine();

        byte[][] addrs = new byte[][] {
            new byte[] { 0xFE, 0xFF },
            new byte[] { 0x01, 0x00 },
            new byte[] { 0x02, 0x00 },
            new byte[] { 0x03, 0x00 },
            new byte[] { 0x04, 0x00 }
        };

        // Coba dua polaritas RTS: normal (RTS=high saat kirim) dan inverted (RTS=low saat kirim)
        bool[] rtsInverts = new bool[] { false, true };
        string[] rtsLabels = new string[] { "RTS=HIGH kirim, LOW terima", "RTS=LOW kirim, HIGH terima" };

        for (int r = 0; r < rtsInverts.Length; r++)
        {
            Console.WriteLine("=== " + rtsLabels[r] + " ===");

            SerialPort port = new SerialPort(portName, baud);
            port.DtrEnable = true;
            port.RtsEnable = false;
            port.ReadTimeout = 500;
            port.WriteTimeout = 1000;

            try { port.Open(); }
            catch (Exception ex)
            {
                Console.WriteLine("Gagal buka port: " + ex.Message);
                continue;
            }

            Thread.Sleep(200);

            // Noise check
            if (port.BytesToRead > 0)
            {
                byte[] noise = new byte[port.BytesToRead];
                int nr = port.Read(noise, 0, noise.Length);
                Console.WriteLine("  Noise: " + nr + " byte: " + Hex(noise, 0, nr));
            }

            foreach (byte[] addr in addrs)
            {
                byte[] frame = BuildPingFrame(addr[0], addr[1]);
                Console.Write("  Ping " + Hex(addr, 0, 2) + " (" + frame.Length + "b)... ");

                byte[] resp = SendRS485(port, frame, 3000, rtsInverts[r]);

                if (resp.Length > 0)
                    Console.WriteLine("JAWAB! " + resp.Length + " byte: " + Hex(resp, 0, resp.Length));
                else
                    Console.WriteLine("diam.");
            }

            // Tes tanpa RTS toggle (terus di mode terima)
            Console.Write("  Pasif 2 detik (RTS=low)... ");
            port.RtsEnable = false;
            port.DiscardInBuffer();
            Thread.Sleep(2000);
            if (port.BytesToRead > 0)
            {
                byte[] buf = new byte[port.BytesToRead];
                int read = port.Read(buf, 0, buf.Length);
                Console.WriteLine(read + " byte: " + Hex(buf, 0, read));
            }
            else
            {
                Console.WriteLine("tidak ada data.");
            }

            // Tes kirim tanpa toggle RTS sama sekali (echo test)
            Console.Write("  Echo test (RTS tetap low, kirim 3 byte)... ");
            port.RtsEnable = false;
            port.DiscardInBuffer();
            Thread.Sleep(5);
            try
            {
                port.Write(new byte[] { 0xAA, 0x55, 0xFF }, 0, 3);
                Thread.Sleep(50);
                if (port.BytesToRead > 0)
                {
                    byte[] buf = new byte[port.BytesToRead];
                    int read = port.Read(buf, 0, buf.Length);
                    Console.WriteLine(read + " byte: " + Hex(buf, 0, read));
                }
                else
                {
                    Console.WriteLine("tidak ada echo.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("gagal: " + ex.Message);
            }

            port.Close();
            Console.WriteLine();
        }

        Console.WriteLine("Probe selesai.");
    }
}
