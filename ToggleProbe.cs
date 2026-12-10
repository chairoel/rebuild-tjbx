using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;

/// <summary>
/// RS-485 probe yang menggunakan Win32 API langsung dengan RTS_CONTROL_TOGGLE.
/// Ini mode yang sama yang dipakai LedshowTW untuk kontrol arah RS-485 otomatis.
/// .NET SerialPort tidak mendukung mode ini.
/// </summary>
class ToggleProbe
{
    // Win32 constants
    const uint GENERIC_READ = 0x80000000;
    const uint GENERIC_WRITE = 0x40000000;
    const uint OPEN_EXISTING = 3;
    const uint FILE_FLAG_OVERLAPPED = 0x40000000;
    const byte NOPARITY = 0;
    const byte ONESTOPBIT = 0;
    const int PURGE_RXCLEAR = 0x0008;
    const int PURGE_TXCLEAR = 0x0004;

    // RTS control modes
    const int RTS_CONTROL_DISABLE = 0;
    const int RTS_CONTROL_ENABLE = 1;
    const int RTS_CONTROL_HANDSHAKE = 2;
    const int RTS_CONTROL_TOGGLE = 3; // <-- kunci RS-485 auto-direction!

    // DTR control modes
    const int DTR_CONTROL_DISABLE = 0;
    const int DTR_CONTROL_ENABLE = 1;

    [StructLayout(LayoutKind.Sequential)]
    struct DCB
    {
        public int DCBlength;
        public int BaudRate;
        public uint flags; // packed bit fields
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

    // DCB flag helpers
    static uint SetDCBFlags(int fDtrControl, int fRtsControl)
    {
        // DCB flags bit layout:
        // bit 0: fBinary (always 1)
        // bit 1: fParity
        // bit 2: fOutxCtsFlow
        // bit 3: fOutxDsrFlow
        // bits 4-5: fDtrControl
        // bit 6: fDsrSensitivity
        // bit 7: fTXContinueOnXoff
        // bit 8: fOutX
        // bit 9: fInX
        // bit 10: fErrorChar
        // bit 11: fNull
        // bits 12-13: fRtsControl
        // bit 14: fAbortOnError
        uint flags = 1; // fBinary = 1
        flags |= (uint)(fDtrControl & 3) << 4;
        flags |= (uint)(fRtsControl & 3) << 12;
        return flags;
    }

    static byte[] BuildPingFrame(int screenAddr)
    {
        // Build BX-5 OFS Ping frame (CmdGroup=0xA2, Cmd=0x00)
        byte addrLo = (byte)(screenAddr & 0xFF);
        byte addrHi = (byte)((screenAddr >> 8) & 0xFF);

        // Body: CmdGroup(1) + Cmd(1) = 2 bytes
        byte[] body = new byte[] { 0xA2, 0x00 };

        // Header (27 bytes before body)
        byte[] header = new byte[27 + body.Length];
        header[0] = addrLo; header[1] = addrHi;  // DstAddr
        header[2] = 0x00; header[3] = 0x80;      // SrcAddr = 0x8000 (sama dengan LedshowTW)
        header[4] = 5;                            // ProtocolVer = 5
        header[5] = 0;                            // ProtocolType
        header[6] = 0x52; header[7] = 0x05;      // DeviceType (BX-5U1)
        header[8] = 0;                            // PhyType = RS232
        header[9] = 0;                            // Reserved1
        header[10] = 0x0A; header[11] = 0x00;    // MsgSeq = 10
        header[12] = 0;                           // Reserved2
        header[13] = 0x90;                        // FrameLenMax = 144
        header[14] = 0x96;                        // EncryptType = NO (150)
        header[15] = (byte)(new Random().Next(256)); // RandomNumber
        // Secret (6 bytes) = 0
        header[16] = 0; header[17] = 0; header[18] = 0;
        header[19] = 0; header[20] = 0; header[21] = 0;
        // BodyLen
        header[22] = (byte)(body.Length & 0xFF);
        header[23] = (byte)((body.Length >> 8) & 0xFF);
        // BodyCRC (CRC16 of body)
        ushort crc = CRC16(body);
        header[24] = (byte)(crc & 0xFF);
        header[25] = (byte)((crc >> 8) & 0xFF);
        // HeaderXOR
        byte xor = 0;
        for (int i = 0; i < 26; i++) xor ^= header[i];
        header[26] = xor;
        // Append body
        Array.Copy(body, 0, header, 27, body.Length);

        // Escape
        byte[] escaped = Escape(header);

        // Build frame: preamble(8×0xA5) + escaped + trailer(2×0x5A)
        byte[] frame = new byte[8 + escaped.Length + 2];
        for (int i = 0; i < 8; i++) frame[i] = 0xA5;
        Array.Copy(escaped, 0, frame, 8, escaped.Length);
        frame[frame.Length - 2] = 0x5A;
        frame[frame.Length - 1] = 0x5A;

        return frame;
    }

    static byte[] Escape(byte[] data)
    {
        var ms = new System.IO.MemoryStream();
        foreach (byte b in data)
        {
            if (b == 0xA5) { ms.WriteByte(0xA6); ms.WriteByte(0x02); }
            else if (b == 0xA6) { ms.WriteByte(0xA6); ms.WriteByte(0x01); }
            else if (b == 0x5A) { ms.WriteByte(0x5B); ms.WriteByte(0x02); }
            else if (b == 0x5B) { ms.WriteByte(0x5B); ms.WriteByte(0x01); }
            else ms.WriteByte(b);
        }
        return ms.ToArray();
    }

    static ushort CRC16(byte[] data)
    {
        ushort crc = 0xFFFF;
        foreach (byte b in data)
        {
            crc ^= b;
            for (int i = 0; i < 8; i++)
            {
                if ((crc & 1) != 0)
                    crc = (ushort)((crc >> 1) ^ 0xA001);
                else
                    crc >>= 1;
            }
        }
        return crc;
    }

    static void Main(string[] args)
    {
        string port = "COM3";
        int baud = 57600;
        if (args.Length > 0) port = args[0];
        if (args.Length > 1) int.TryParse(args[1], out baud);

        Console.WriteLine("=== ToggleProbe: RS-485 with RTS_CONTROL_TOGGLE ===");
        Console.WriteLine("Ini menggunakan Win32 API langsung, bukan .NET SerialPort.");
        Console.WriteLine("RTS_CONTROL_TOGGLE = kontrol arah RS-485 otomatis di level driver.");
        Console.WriteLine();

        // Test configurations
        var configs = new[] {
            new { Name = "RTS_TOGGLE + DTR_ENABLE", Rts = RTS_CONTROL_TOGGLE, Dtr = DTR_CONTROL_ENABLE },
            new { Name = "RTS_TOGGLE + DTR_DISABLE", Rts = RTS_CONTROL_TOGGLE, Dtr = DTR_CONTROL_DISABLE },
            new { Name = "RTS_ENABLE + DTR_ENABLE (baseline)", Rts = RTS_CONTROL_ENABLE, Dtr = DTR_CONTROL_ENABLE },
            new { Name = "RTS_DISABLE + DTR_ENABLE (baseline)", Rts = RTS_CONTROL_DISABLE, Dtr = DTR_CONTROL_ENABLE },
        };

        // Screen addresses to try: 3 (confirmed ID), broadcast 0xFEFF
        int[] addresses = { 3, 0xFEFF };

        foreach (var cfg in configs)
        {
            Console.WriteLine("--- Config: {0} ---", cfg.Name);

            // Open COM port with Win32 API
            SafeFileHandle handle = CreateFile(
                "\\\\.\\" + port,
                GENERIC_READ | GENERIC_WRITE,
                0, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);

            if (handle.IsInvalid)
            {
                Console.WriteLine("  GAGAL buka {0}: error {1}", port, Marshal.GetLastWin32Error());
                continue;
            }

            // Setup buffers (sama dengan LedshowTW: 40960)
            SetupComm(handle, 40960, 40960);

            // Get current DCB
            DCB dcb = new DCB();
            dcb.DCBlength = Marshal.SizeOf(dcb);
            GetCommState(handle, ref dcb);

            // Set parameters (sama dengan LedshowTW SysSetup.ini)
            dcb.BaudRate = baud;
            dcb.ByteSize = 8;
            dcb.Parity = NOPARITY;
            dcb.StopBits = ONESTOPBIT;
            dcb.flags = SetDCBFlags(cfg.Dtr, cfg.Rts);

            if (!SetCommState(handle, ref dcb))
            {
                Console.WriteLine("  GAGAL SetCommState: error {0}", Marshal.GetLastWin32Error());
                handle.Close();
                continue;
            }

            // Set timeouts (5 detik read timeout, sama dengan LedshowTW)
            COMMTIMEOUTS timeouts = new COMMTIMEOUTS();
            timeouts.ReadIntervalTimeout = 100;
            timeouts.ReadTotalTimeoutMultiplier = 0;
            timeouts.ReadTotalTimeoutConstant = 5000;
            timeouts.WriteTotalTimeoutMultiplier = 0;
            timeouts.WriteTotalTimeoutConstant = 5000;
            SetCommTimeouts(handle, ref timeouts);

            // Purge buffers
            PurgeComm(handle, PURGE_RXCLEAR | PURGE_TXCLEAR);

            foreach (int addr in addresses)
            {
                byte[] ping = BuildPingFrame(addr);
                string addrStr = addr == 0xFEFF ? "broadcast" : addr.ToString();
                Console.Write("  Ping ke {0} ({1}b)... ", addrStr, ping.Length);

                // Purge before each send
                PurgeComm(handle, PURGE_RXCLEAR | PURGE_TXCLEAR);

                // Write
                int written;
                WriteFile(handle, ping, ping.Length, out written, IntPtr.Zero);
                FlushFileBuffers(handle);

                // Small delay to let the last byte transmit
                Thread.Sleep(10);

                // Read response
                byte[] rxBuf = new byte[1024];
                int totalRead = 0;
                DateTime deadline = DateTime.Now.AddMilliseconds(3000);

                while (DateTime.Now < deadline && totalRead < rxBuf.Length)
                {
                    int read;
                    ReadFile(handle, rxBuf, rxBuf.Length - totalRead, out read, IntPtr.Zero);
                    if (read > 0)
                    {
                        totalRead += read;
                        Console.Write("[+{0}b] ", read);
                    }
                    else
                    {
                        break; // timeout
                    }
                }

                if (totalRead > 0)
                {
                    Console.WriteLine("RESPONS! {0} byte:", totalRead);
                    Console.Write("    ");
                    for (int i = 0; i < Math.Min(totalRead, 80); i++)
                        Console.Write("{0:X2}-", rxBuf[i]);
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine("diam (timeout).");
                }
            }

            handle.Close();
            Thread.Sleep(500);
        }

        Console.WriteLine();
        Console.WriteLine("=== Selesai ===");
        Console.WriteLine("Jika RTS_CONTROL_TOGGLE berhasil tapi baseline gagal,");
        Console.WriteLine("berarti root cause adalah .NET SerialPort yang tidak");
        Console.WriteLine("mendukung RTS_CONTROL_TOGGLE untuk RS-485 auto-direction.");
    }
}
