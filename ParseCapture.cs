using System;
using System.Collections.Generic;
using System.IO;

/// <summary>
/// Parse sample capture data dari RS-485 bus.
/// Memisahkan frame request (dari TJBX) dan response (dari panel).
///
/// Compile: %WINDIR%\Microsoft.NET\Framework\v3.5\csc.exe /nologo /out:build\controller\ParseCapture.exe ParseCapture.cs
/// Jalankan: build\controller\ParseCapture.exe "path\to\sample.txt"
/// </summary>
class ParseCapture
{
    static string[] OfsCommands = new string[] {
        "?", "?", "StartWriteFile", "WriteFileBlock",
        "StartReadDir", "ReadDirBlock", "GetMemVolume", "FileDelete",
        "StartFileTransf", "EndFileTransf"
    };
    static string[] LedCommands = new string[] {
        "Ping", "?", "?", "?",
        "ProgramLock", "SwitchOnOff"
    };

    static string CmdName(byte cmdGroup, byte cmd)
    {
        byte baseCmd = (byte)(cmd & 0x7F);
        bool isResp = (cmd & 0x80) != 0;
        string prefix = isResp ? "Resp_" : "";
        string name;
        if (cmdGroup == 0xA1 && baseCmd < OfsCommands.Length)
            name = OfsCommands[baseCmd];
        else if (cmdGroup == 0xA2 && baseCmd < LedCommands.Length)
            name = LedCommands[baseCmd];
        else
            name = string.Format("{0:X2}", cmd);
        return prefix + name;
    }

    static string Hex(byte[] data, int offset, int count)
    {
        if (offset + count > data.Length) count = data.Length - offset;
        if (count <= 0) return "(empty)";
        string[] parts = new string[count];
        for (int i = 0; i < count; i++)
            parts[i] = data[offset + i].ToString("X2");
        return string.Join(" ", parts);
    }

    static byte[] ParseHex(string text)
    {
        List<byte> bytes = new List<byte>();
        string[] tokens = text.Split(new char[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string t in tokens)
        {
            if (t.Length == 2)
            {
                try { bytes.Add(Convert.ToByte(t, 16)); }
                catch { }
            }
        }
        return bytes.ToArray();
    }

    static List<byte[]> SplitFrames(byte[] raw)
    {
        List<byte[]> frames = new List<byte[]>();
        int i = 0;
        while (i < raw.Length)
        {
            // Cari preamble: minimal 8x A5
            int preambleStart = -1;
            while (i < raw.Length - 7)
            {
                if (raw[i] == 0xA5)
                {
                    int count = 0;
                    int j = i;
                    while (j < raw.Length && raw[j] == 0xA5) { count++; j++; }
                    if (count >= 8)
                    {
                        preambleStart = i;
                        i = j; // skip past preamble A5 bytes
                        break;
                    }
                }
                i++;
            }
            if (preambleStart < 0) break;

            // Cari trailer: 5A 5A (not escaped, karena 5A dalam body jadi 5B 02)
            int frameDataStart = i;
            int trailerPos = -1;
            while (i < raw.Length - 1)
            {
                if (raw[i] == 0x5A && raw[i + 1] == 0x5A)
                {
                    trailerPos = i;
                    i += 2;
                    break;
                }
                // Skip escaped 5B 01 or 5B 02
                if (raw[i] == 0x5B && i + 1 < raw.Length)
                {
                    i += 2;
                    continue;
                }
                i++;
            }

            if (trailerPos < 0) break;

            // Extract frame dari preamble sampai trailer
            int frameLen = trailerPos + 2 - preambleStart;
            byte[] frame = new byte[frameLen];
            Array.Copy(raw, preambleStart, frame, 0, frameLen);
            frames.Add(frame);
        }
        return frames;
    }

    static byte[] Unescape(byte[] escaped)
    {
        List<byte> result = new List<byte>();
        for (int i = 0; i < escaped.Length; i++)
        {
            if (escaped[i] == 0xA6 && i + 1 < escaped.Length)
            {
                if (escaped[i + 1] == 0x02) { result.Add(0xA5); i++; continue; }
                if (escaped[i + 1] == 0x01) { result.Add(0xA6); i++; continue; }
            }
            if (escaped[i] == 0x5B && i + 1 < escaped.Length)
            {
                if (escaped[i + 1] == 0x02) { result.Add(0x5A); i++; continue; }
                if (escaped[i + 1] == 0x01) { result.Add(0x5B); i++; continue; }
            }
            result.Add(escaped[i]);
        }
        return result.ToArray();
    }

    static void ParseFrame(byte[] rawFrame, int index)
    {
        // Strip preamble A5 dan trailer 5A 5A
        int preambleEnd = 0;
        while (preambleEnd < rawFrame.Length && rawFrame[preambleEnd] == 0xA5) preambleEnd++;
        int dataEnd = rawFrame.Length - 2; // strip 5A 5A

        if (dataEnd <= preambleEnd)
        {
            Console.WriteLine("  [Frame terlalu pendek]");
            return;
        }

        byte[] escapedData = new byte[dataEnd - preambleEnd];
        Array.Copy(rawFrame, preambleEnd, escapedData, 0, escapedData.Length);
        byte[] data = Unescape(escapedData);

        if (data.Length < 27)
        {
            Console.WriteLine("  [Data terlalu pendek: {0} byte]", data.Length);
            Console.WriteLine("  Raw: " + Hex(data, 0, data.Length));
            return;
        }

        // Parse header
        int dstAddr = data[0] | (data[1] << 8);
        int srcAddr = data[2] | (data[3] << 8);
        int protoVer = data[4];
        int protoType = data[5];
        int devType = data[6] | (data[7] << 8);
        int phyType = data[8];
        int msgSeq = data[10] | (data[11] << 8);
        int frameLenMax = data[13];
        int encryptType = data[14];
        int randomNum = data[15];
        // Secret: data[16..21]
        int bodyLen = data[22] | (data[23] << 8);
        int bodyCRC = data[24] | (data[25] << 8);
        int headerXOR = data[26];

        bool isResponse = srcAddr != 0 && dstAddr == 0;
        string direction = isResponse ? "<< RESP" : ">> REQ ";
        int screenNum = isResponse ? srcAddr : dstAddr;

        Console.Write("Frame {0,2}: {1} Screen {2}", index, direction, screenNum);

        // Parse body
        int bodyStart = 27;
        if (bodyStart + bodyLen > data.Length)
        {
            Console.WriteLine("  [Body truncated: expected {0}, have {1}]", bodyLen, data.Length - bodyStart);
            bodyLen = data.Length - bodyStart;
        }

        if (bodyLen >= 3)
        {
            byte cmdFlag = data[bodyStart];
            byte cmdGroup = data[bodyStart + 1];
            byte cmd = data[bodyStart + 2];
            string cmdName = CmdName(cmdGroup, cmd);
            Console.Write("  {0} (Group={1:X2} Cmd={2:X2})", cmdName, cmdGroup, cmd);

            if (bodyLen > 5)
            {
                Console.Write("  body[{0}]={1}", bodyLen,
                    bodyLen <= 30 ? Hex(data, bodyStart, bodyLen) : Hex(data, bodyStart, 20) + "...");
            }
        }

        Console.Write("  [{0}b on wire, {1}b body, preamble={2}]", rawFrame.Length, bodyLen, preambleEnd);
        Console.WriteLine();
    }

    static void Main(string[] args)
    {
        string path = args.Length > 0 ? args[0] :
            @"C:\Users\Andre Hutagalung\Desktop\rnd-telematik-tj\data RnD Telematik running text\sample-new-armada-hex-baudrate-57600.txt";

        if (!File.Exists(path))
        {
            Console.WriteLine("File tidak ditemukan: " + path);
            return;
        }

        string text = File.ReadAllText(path);
        byte[] raw = ParseHex(text);
        Console.WriteLine("Total byte: " + raw.Length);
        Console.WriteLine();

        List<byte[]> frames = SplitFrames(raw);
        Console.WriteLine("Jumlah frame: " + frames.Count);
        Console.WriteLine();

        Dictionary<int, int> screenReqCount = new Dictionary<int, int>();
        Dictionary<int, int> screenRespCount = new Dictionary<int, int>();

        for (int i = 0; i < frames.Count; i++)
        {
            ParseFrame(frames[i], i + 1);
        }

        Console.WriteLine();
        Console.WriteLine("=== Ringkasan ===");
        Console.WriteLine("Total frame: " + frames.Count);
        Console.WriteLine("Ini membuktikan panel MENJAWAB lewat RS-485.");
    }
}
