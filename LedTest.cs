using System;
using System.IO.Ports;
using System.Threading;

/// <summary>
/// Tes LED adapter RS485.
/// Kirim 5 paket dengan jeda 3 detik. Perhatikan LED TX di adapter.
/// </summary>
class LedTest
{
    static string Hex(byte[] data, int count)
    {
        string[] p = new string[count];
        for (int i = 0; i < count; i++) p[i] = data[i].ToString("X2");
        return string.Join("-", p);
    }

    static void Main(string[] args)
    {
        string portName = args.Length > 0 ? args[0] : "COM3";
        SerialPort port = new SerialPort(portName, 57600);
        port.DtrEnable = true;
        port.RtsEnable = true;

        Console.WriteLine("Tes LED adapter — " + portName + " @ 57600");
        Console.WriteLine("Perhatikan LED TX di adapter.\n");

        try { port.Open(); }
        catch (Exception ex)
        {
            Console.WriteLine("Gagal: " + ex.Message);
            return;
        }

        byte[] data = new byte[] {
            0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5, 0xA5,
            0x01, 0x00, 0x00, 0x00, 0x05, 0x00, 0x52, 0x05,
            0x00, 0x00, 0x0A, 0x00, 0x00, 0x90, 0x96, 0x42,
            0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x05, 0x00,
            0x9F, 0xFE, 0x79, 0x01, 0xA2, 0x00, 0x00, 0x00,
            0x5A, 0x5A
        };

        for (int i = 1; i <= 5; i++)
        {
            Console.Write(">>> Kirim #" + i + " dalam 3 detik... ");
            Thread.Sleep(3000);
            port.Write(data, 0, data.Length);
            Console.Write("TERKIRIM " + data.Length + " byte. ");

            Thread.Sleep(200);
            if (port.BytesToRead > 0)
            {
                byte[] buf = new byte[port.BytesToRead];
                int read = port.Read(buf, 0, buf.Length);
                Console.WriteLine("RX: " + read + " byte: " + Hex(buf, read));
            }
            else
            {
                Console.WriteLine("RX: kosong.");
            }
        }

        port.Close();
        Console.WriteLine("\nSelesai. Apakah LED TX berkedip setiap kali ada tulisan TERKIRIM?");
    }
}
