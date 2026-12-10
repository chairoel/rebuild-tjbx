using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;

/// <summary>
/// Probe yang menggunakan frame format PERSIS dari decompiled TJBX.
/// Semua field header, body, CRC, dan escape mengikuti kode asli.
/// Dikombinasikan dengan Win32 API untuk serial port.
/// </summary>
class CorrectProbe
{
    #region Win32 Serial API
    const uint GENERIC_READ = 0x80000000;
    const uint GENERIC_WRITE = 0x40000000;
    const uint OPEN_EXISTING = 3;
    const int PURGE_RXCLEAR = 0x0008;
    const int PURGE_TXCLEAR = 0x0004;
    const int RTS_CONTROL_TOGGLE = 3;
    const int RTS_CONTROL_ENABLE = 1;
    const int RTS_CONTROL_DISABLE = 0;

    [StructLayout(LayoutKind.Sequential)]
    struct DCB
    {
        public int DCBlength;
        public int BaudRate;
        public uint flags;
        public short wReserved;
        public short XonLim;
        public short XoffLim;
        public byte ByteSize;
        public byte Parity;
        public byte StopBits;
        public byte XonChar;
        public byte XoffChar;
        public byte ErrorChar;
        public byte EofChar;
        public byte EvtChar;
        public short wReserved1;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct COMMTIMEOUTS
    {
        public int ReadIntervalTimeout;
        public int ReadTotalTimeoutMultiplier;
        public int ReadTotalTimeoutConstant;
        public int WriteTotalTimeoutMultiplier;
        public int WriteTotalTimeoutConstant;
    }

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    static extern SafeFileHandle CreateFile(string lpFileName, uint dwDesiredAccess,
        uint dwShareMode, IntPtr lpSecurityAttributes, uint dwCreationDisposition,
        uint dwFlagsAndAttributes, IntPtr hTemplateFile);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool GetCommState(SafeFileHandle hFile, ref DCB lpDCB);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool SetCommState(SafeFileHandle hFile, ref DCB lpDCB);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool SetupComm(SafeFileHandle hFile, int dwInQueue, int dwOutQueue);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool SetCommTimeouts(SafeFileHandle hFile, ref COMMTIMEOUTS lpCommTimeouts);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool PurgeComm(SafeFileHandle hFile, int dwFlags);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool WriteFile(SafeFileHandle hFile, byte[] lpBuffer, int nNumberOfBytesToWrite,
        out int lpNumberOfBytesWritten, IntPtr lpOverlapped);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool ReadFile(SafeFileHandle hFile, byte[] lpBuffer, int nNumberOfBytesToRead,
        out int lpNumberOfBytesRead, IntPtr lpOverlapped);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool FlushFileBuffers(SafeFileHandle hFile);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool EscapeCommFunction(SafeFileHandle hFile, int dwFunc);
    const int SETRTS = 3;
    const int CLRRTS = 4;
    #endregion

    #region CRC16 (dari TJBX Checksum.cs - initial 0, BUKAN 0xFFFF!)
    static readonly int[] CRC_TABLE = {
        0, 49345, 49537, 320, 49921, 960, 640, 49729, 50689, 1728,
        1920, 51009, 1280, 50625, 50305, 1088, 52225, 3264, 3456, 52545,
        3840, 53185, 52865, 3648, 2560, 51905, 52097, 2880, 51457, 2496,
        2176, 51265, 55297, 6336, 6528, 55617, 6912, 56257, 55937, 6720,
        7680, 57025, 57217, 8000, 56577, 7616, 7296, 56385, 5120, 54465,
        54657, 5440, 55041, 6080, 5760, 54849, 53761, 4800, 4992, 54081,
        4352, 53697, 53377, 4160, 61441, 12480, 12672, 61761, 13056, 62401,
        62081, 12864, 13824, 63169, 63361, 14144, 62721, 13760, 13440, 62529,
        15360, 64705, 64897, 15680, 65281, 16320, 16000, 65089, 64001, 15040,
        15232, 64321, 14592, 63937, 63617, 14400, 10240, 59585, 59777, 10560,
        60161, 11200, 10880, 59969, 60929, 11968, 12160, 61249, 11520, 60865,
        60545, 11328, 58369, 9408, 9600, 58689, 9984, 59329, 59009, 9792,
        8704, 58049, 58241, 9024, 57601, 8640, 8320, 57409, 40961, 24768,
        24960, 41281, 25344, 41921, 41601, 25152, 26112, 42689, 42881, 26432,
        42241, 26048, 25728, 42049, 27648, 44225, 44417, 27968, 44801, 28608,
        28288, 44609, 43521, 27328, 27520, 43841, 26880, 43457, 43137, 26688,
        30720, 47297, 47489, 31040, 47873, 31680, 31360, 47681, 48641, 32448,
        32640, 48961, 32000, 48577, 48257, 31808, 46081, 29888, 30080, 46401,
        30464, 47041, 46721, 30272, 29184, 45761, 45953, 29504, 45313, 29120,
        28800, 45121, 20480, 37057, 37249, 20800, 37633, 21440, 21120, 37441,
        38401, 22208, 22400, 38721, 21760, 38337, 38017, 21568, 39937, 23744,
        23936, 40257, 24320, 40897, 40577, 24128, 23040, 39617, 39809, 23360,
        39169, 22976, 22656, 38977, 34817, 18624, 18816, 35137, 19200, 35777,
        35457, 19008, 19968, 36545, 36737, 20288, 36097, 19904, 19584, 35905,
        17408, 33985, 34177, 17728, 34561, 18368, 18048, 34369, 33281, 17088,
        17280, 33601, 16640, 33217, 32897, 16448
    };

    static byte[] CRC16(byte[] data)
    {
        int crc = 0; // TJBX: initial = 0
        for (int i = 0; i < data.Length; i++)
            crc = (crc >> 8) ^ CRC_TABLE[(crc ^ (0xFF & data[i])) & 0xFF];
        return BitConverter.GetBytes((short)crc);
    }

    static byte XOR(byte[] data)
    {
        int x = 0;
        for (int i = 0; i < data.Length; i++) x ^= data[i];
        return (byte)(x & 0xFF);
    }
    #endregion

    #region Frame Builder (persis dari TJBX)
    static byte[] BuildPingBody()
    {
        // Ping.Serialize() dari TJBX:
        // RtnReq=1, CmdGroup=0xA2, Cmd=0, DataLen=0 (2 bytes LE)
        return new byte[] { 0x01, 0xA2, 0x00, 0x00, 0x00 };
    }

    static byte[] BuildHeader(byte[] body, int screenAddr)
    {
        var hdr = new MemoryStream();

        // DstAddr (2 bytes LE) - alamat panel
        hdr.WriteByte((byte)(screenAddr & 0xFF));
        hdr.WriteByte((byte)((screenAddr >> 8) & 0xFF));

        // SrcAddr (2 bytes) - {0x00, 0x00} dari TJBX default
        hdr.WriteByte(0x00); hdr.WriteByte(0x00);

        // ProtocolVer = 5
        hdr.WriteByte(0x05);

        // ProtocolType = 0
        hdr.WriteByte(0x00);

        // DeviceType = {0x55, 0x02} = 597 = BX-5U1 (dari base64 "VQI=" di TJBX.txt)
        hdr.WriteByte(0x55); hdr.WriteByte(0x02);

        // PhyType = RS232 (0) - BxScreen sets this for serial
        hdr.WriteByte(0x00);

        // Reserved1 = 0
        hdr.WriteByte(0x00);

        // MsgSeq = 10 (2 bytes LE) - TJBX default
        hdr.WriteByte(0x0A); hdr.WriteByte(0x00);

        // Reserved2 = 0
        hdr.WriteByte(0x00);

        // FrameLenMax = 400 truncated to 1 byte = 0x90 (144)
        hdr.WriteByte(0x90);

        // EncryptType = NO (150 = 0x96)
        hdr.WriteByte(0x96);

        // RandomNumber (1 byte)
        hdr.WriteByte((byte)(((DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond) % 127) + 1));

        // Secret (6 bytes) = all zeros
        for (int i = 0; i < 6; i++) hdr.WriteByte(0x00);

        // BodyLen (2 bytes LE)
        hdr.WriteByte((byte)(body.Length & 0xFF));
        hdr.WriteByte((byte)((body.Length >> 8) & 0xFF));

        // BodyCRC (2 bytes LE)
        byte[] crc = CRC16(body);
        hdr.WriteByte(crc[0]); hdr.WriteByte(crc[1]);

        // HeaderXOR
        byte[] headerSoFar = hdr.ToArray();
        hdr.WriteByte(XOR(headerSoFar));

        return hdr.ToArray();
    }

    static byte[] Escape(byte[] data)
    {
        // BxMessage.Escape() dari TJBX - urutan replace PENTING!
        // 1. 0x5B → {0x5B, 0x01}
        data = ReplaceBytes(data, new byte[] { 0x5B }, new byte[] { 0x5B, 0x01 });
        // 2. 0x5A → {0x5B, 0x02}
        data = ReplaceBytes(data, new byte[] { 0x5A }, new byte[] { 0x5B, 0x02 });
        // 3. 0xA6 → {0xA6, 0x01}
        data = ReplaceBytes(data, new byte[] { 0xA6 }, new byte[] { 0xA6, 0x01 });
        // 4. 0xA5 → {0xA6, 0x02}
        data = ReplaceBytes(data, new byte[] { 0xA5 }, new byte[] { 0xA6, 0x02 });
        return data;
    }

    static byte[] ReplaceBytes(byte[] source, byte[] find, byte[] replace)
    {
        var ms = new MemoryStream();
        for (int i = 0; i < source.Length; i++)
        {
            bool match = true;
            if (i + find.Length > source.Length) match = false;
            else
            {
                for (int j = 0; j < find.Length; j++)
                    if (source[i + j] != find[j]) { match = false; break; }
            }
            if (match)
            {
                ms.Write(replace, 0, replace.Length);
                i += find.Length - 1;
            }
            else
                ms.WriteByte(source[i]);
        }
        return ms.ToArray();
    }

    static byte[] BuildFrame(int screenAddr)
    {
        byte[] body = BuildPingBody();
        byte[] header = BuildHeader(body, screenAddr);

        // Combine header + body
        byte[] headerBody = new byte[header.Length + body.Length];
        Array.Copy(header, headerBody, header.Length);
        Array.Copy(body, 0, headerBody, header.Length, body.Length);

        // Escape
        byte[] escaped = Escape(headerBody);

        // Preamble (8×0xA5) + escaped + trailer (2×0x5A)
        byte[] frame = new byte[8 + escaped.Length + 2];
        for (int i = 0; i < 8; i++) frame[i] = 0xA5;
        Array.Copy(escaped, 0, frame, 8, escaped.Length);
        frame[frame.Length - 2] = 0x5A;
        frame[frame.Length - 1] = 0x5A;

        return frame;
    }
    #endregion

    static uint MakeDCBFlags(int fDtrControl, int fRtsControl)
    {
        uint flags = 1; // fBinary = 1
        flags |= (uint)(fDtrControl & 3) << 4;
        flags |= (uint)(fRtsControl & 3) << 12;
        return flags;
    }

    static SafeFileHandle OpenSerial(string port, int baud, int rtsMode, int dtrMode)
    {
        SafeFileHandle handle = CreateFile(
            "\\\\.\\" + port, GENERIC_READ | GENERIC_WRITE,
            0, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);

        if (handle.IsInvalid) return handle;

        SetupComm(handle, 40960, 40960);

        DCB dcb = new DCB();
        dcb.DCBlength = Marshal.SizeOf(dcb);
        GetCommState(handle, ref dcb);
        dcb.BaudRate = baud;
        dcb.ByteSize = 8;
        dcb.Parity = 0;
        dcb.StopBits = 0;
        dcb.flags = MakeDCBFlags(dtrMode, rtsMode);

        if (!SetCommState(handle, ref dcb))
        {
            Console.WriteLine("  SetCommState gagal: error {0}", Marshal.GetLastWin32Error());
            handle.Close();
            return new SafeFileHandle(IntPtr.Zero, true); // invalid
        }

        COMMTIMEOUTS to = new COMMTIMEOUTS();
        to.ReadIntervalTimeout = 50;
        to.ReadTotalTimeoutMultiplier = 0;
        to.ReadTotalTimeoutConstant = 3000;
        to.WriteTotalTimeoutMultiplier = 0;
        to.WriteTotalTimeoutConstant = 3000;
        SetCommTimeouts(handle, ref to);

        PurgeComm(handle, PURGE_RXCLEAR | PURGE_TXCLEAR);
        return handle;
    }

    static int SendAndReceive(SafeFileHandle handle, byte[] frame, byte[] rxBuf)
    {
        PurgeComm(handle, PURGE_RXCLEAR | PURGE_TXCLEAR);

        int written;
        WriteFile(handle, frame, frame.Length, out written, IntPtr.Zero);
        FlushFileBuffers(handle);
        Thread.Sleep(50);

        int totalRead = 0;
        DateTime deadline = DateTime.Now.AddMilliseconds(3000);
        while (DateTime.Now < deadline && totalRead < rxBuf.Length)
        {
            int read;
            byte[] chunk = new byte[rxBuf.Length - totalRead];
            ReadFile(handle, chunk, chunk.Length, out read, IntPtr.Zero);
            if (read > 0)
            {
                Array.Copy(chunk, 0, rxBuf, totalRead, read);
                totalRead += read;
                Thread.Sleep(50);
            }
            else break;
        }
        return totalRead;
    }

    static void PrintHex(byte[] data, int len)
    {
        for (int i = 0; i < Math.Min(len, 120); i++)
        {
            Console.Write("{0:X2}", data[i]);
            if (i < len - 1) Console.Write("-");
        }
        Console.WriteLine();
    }

    static void Main(string[] args)
    {
        string port = "COM3";
        int baud = 57600;
        if (args.Length > 0) port = args[0];
        if (args.Length > 1) int.TryParse(args[1], out baud);

        Console.WriteLine("=== CorrectProbe: Frame format PERSIS dari TJBX ===");
        Console.WriteLine("Port={0}, Baud={1}", port, baud);
        Console.WriteLine("Perbaikan dari ToggleProbe:");
        Console.WriteLine("  - CRC16 initial=0 (bukan 0xFFFF)");
        Console.WriteLine("  - Body=5 byte (RtnReq+CmdGroup+Cmd+DataLen)");
        Console.WriteLine("  - SrcAddr={0x00,0x00}");
        Console.WriteLine("  - DeviceType={0x55,0x02} (=597=BX-5U1)");
        Console.WriteLine();

        int[] addresses = { 3, 0xFEFF, 1 };

        // Dump frame hex untuk verifikasi
        Console.WriteLine("--- Frame hex dump (addr=3) ---");
        byte[] sampleFrame = BuildFrame(3);
        Console.Write("  ");
        PrintHex(sampleFrame, sampleFrame.Length);
        Console.WriteLine("  Total: {0} byte", sampleFrame.Length);
        Console.WriteLine();

        // Test multiple RTS configurations
        var configs = new[] {
            new { Name = "RTS=TOGGLE, DTR=ENABLE", Rts = RTS_CONTROL_TOGGLE, Dtr = 1 },
            new { Name = "RTS=ENABLE, DTR=ENABLE", Rts = RTS_CONTROL_ENABLE, Dtr = 1 },
            new { Name = "RTS=DISABLE, DTR=ENABLE", Rts = RTS_CONTROL_DISABLE, Dtr = 1 },
            new { Name = "RTS=ENABLE, DTR=DISABLE", Rts = RTS_CONTROL_ENABLE, Dtr = 0 },
            new { Name = "RTS=DISABLE, DTR=DISABLE", Rts = RTS_CONTROL_DISABLE, Dtr = 0 },
        };

        // Also test with manual RTS toggle (like .NET SerialPort would)
        bool[] manualRtsOptions = { false, true };

        foreach (var cfg in configs)
        {
            Console.WriteLine("--- {0} ---", cfg.Name);

            SafeFileHandle handle = OpenSerial(port, baud, cfg.Rts, cfg.Dtr);
            if (handle.IsInvalid)
            {
                Console.WriteLine("  GAGAL buka {0}: error {1}", port, Marshal.GetLastWin32Error());
                continue;
            }

            foreach (int addr in addresses)
            {
                byte[] frame = BuildFrame(addr);
                string addrStr = addr == 0xFEFF ? "broadcast(0xFEFF)" : "addr=" + addr;
                Console.Write("  Ping {0} ({1}b)... ", addrStr, frame.Length);

                byte[] rxBuf = new byte[1024];
                int rxLen = SendAndReceive(handle, frame, rxBuf);

                if (rxLen > 0)
                {
                    Console.Write("RESPONS! {0}b: ", rxLen);
                    PrintHex(rxBuf, rxLen);
                }
                else
                {
                    Console.WriteLine("diam.");
                }
            }

            handle.Close();
            Thread.Sleep(300);
        }

        // Manual RTS toggle test (simulating what .NET SerialPort does)
        Console.WriteLine();
        Console.WriteLine("--- Manual RTS toggle (simulasi .NET SerialPort) ---");
        {
            SafeFileHandle handle = OpenSerial(port, baud, RTS_CONTROL_DISABLE, 1);
            if (!handle.IsInvalid)
            {
                foreach (int addr in addresses)
                {
                    byte[] frame = BuildFrame(addr);
                    string addrStr = addr == 0xFEFF ? "broadcast(0xFEFF)" : "addr=" + addr;
                    Console.Write("  Ping {0} ({1}b, manual RTS)... ", addrStr, frame.Length);

                    PurgeComm(handle, PURGE_RXCLEAR | PURGE_TXCLEAR);

                    // Set RTS HIGH → transmit mode
                    EscapeCommFunction(handle, SETRTS);
                    Thread.Sleep(5);

                    int written;
                    WriteFile(handle, frame, frame.Length, out written, IntPtr.Zero);
                    FlushFileBuffers(handle);

                    // Wait for bytes to physically leave
                    Thread.Sleep(10);

                    // Set RTS LOW → receive mode
                    EscapeCommFunction(handle, CLRRTS);
                    Thread.Sleep(5);

                    // Read response
                    byte[] rxBuf = new byte[1024];
                    int totalRead = 0;
                    DateTime deadline = DateTime.Now.AddMilliseconds(3000);
                    while (DateTime.Now < deadline && totalRead < rxBuf.Length)
                    {
                        int read;
                        byte[] chunk = new byte[rxBuf.Length - totalRead];
                        ReadFile(handle, chunk, chunk.Length, out read, IntPtr.Zero);
                        if (read > 0)
                        {
                            Array.Copy(chunk, 0, rxBuf, totalRead, read);
                            totalRead += read;
                            Thread.Sleep(50);
                        }
                        else break;
                    }

                    if (totalRead > 0)
                    {
                        Console.Write("RESPONS! {0}b: ", totalRead);
                        PrintHex(rxBuf, totalRead);
                    }
                    else
                    {
                        Console.WriteLine("diam.");
                    }
                }
                handle.Close();
            }
        }

        Console.WriteLine();
        Console.WriteLine("=== Selesai ===");
    }
}
