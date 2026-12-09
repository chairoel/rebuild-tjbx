using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Threading;

namespace TJBX
{
	public class BxScreen
	{
		private SerialPort _client;

		private BxMessageHeader _msgHeader;

		private int _width;

		private int _height;

		private float _fontSize;

		private int _colorType;

		private int _speed;

		private string _btID;

		private static List<byte> _expectedResponse = null;

		private static object _expectedResponseLock = new object();

		private static AutoResetEvent _autoEvent = new AutoResetEvent(false);

		public string PortName
		{
			get
			{
				return _client.PortName;
			}
			set
			{
				_client.PortName = value;
			}
		}

		public byte[] ControllerAddress
		{
			get
			{
				return _msgHeader.DstAddr;
			}
			set
			{
				_msgHeader.DstAddr = value;
			}
		}

		public byte[] DeviceType
		{
			get
			{
				return _msgHeader.DeviceType;
			}
			set
			{
				_msgHeader.DeviceType = value;
			}
		}

		public int Width
		{
			get
			{
				return _width;
			}
			set
			{
				_width = value;
			}
		}

		public int Height
		{
			get
			{
				return _height;
			}
			set
			{
				_height = value;
			}
		}

		public float FontSize
		{
			get
			{
				return _fontSize;
			}
			set
			{
				_fontSize = value;
			}
		}

		public int ColorType
		{
			get
			{
				return _colorType;
			}
			set
			{
				_colorType = value;
			}
		}

		public int Speed
		{
			get
			{
				return _speed;
			}
			set
			{
				_speed = value;
			}
		}

		public string BTID
		{
			get
			{
				return _btID;
			}
			set
			{
				_btID = value;
			}
		}

		public BxScreen(string portName)
		{
			_client = new SerialPort();
			_client.PortName = portName;
			_client.BaudRate = 57600;
			_client.DtrEnable = true;
			_client.RtsEnable = true;
			_client.DataReceived += _client_DataReceived;
			_msgHeader = new BxMessageHeader();
			_msgHeader.PhyType = BxMessageHeader.PhyTypes.RS232;
		}

		private void _client_DataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			if (!_client.IsOpen)
			{
				return;
			}
			try
			{
				while (_client.BytesToRead > 0)
				{
					byte[] array = new byte[_client.BytesToRead];
					int count = _client.Read(array, 0, array.Length);
					Console.WriteLine(string.Format("  RX chunk {0} byte: {1}", count, BitConverter.ToString(array, 0, count)));
					_expectedResponse.AddRange(array.SubArray(0, count));
					Thread.Sleep(20);
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("  RX error: " + ex.Message);
				Thread.Sleep(20);
			}
			_autoEvent.Set();
		}

		public bool Connect()
		{
			try
			{
				Console.WriteLine(string.Format("  Open {0} @ {1} baud...", _client.PortName, _client.BaudRate));
				_client.Open();
				Console.WriteLine(string.Format("  {0} terbuka. DTR={1}, RTS={2}", _client.PortName, _client.DtrEnable, _client.RtsEnable));
				return true;
			}
			catch (Exception ex)
			{
				Console.WriteLine(string.Format("  Gagal membuka {0}: {1}", _client.PortName, ex.Message));
				return false;
			}
		}

		public void Disconnect()
		{
			try
			{
				Console.WriteLine(string.Format("  Close {0}.", _client.PortName));
				_client.Close();
			}
			catch
			{
			}
		}

		public bool IsConnected()
		{
			return _client.IsOpen;
		}

		public byte[] Send(byte[] body)
		{
			BxMessage bxMessage = new BxMessage(_msgHeader, body);
			byte[] array = BxMessage.Escape(bxMessage.Serialize());
			Console.WriteLine(string.Format("  TX {0} byte: {1}", array.Length, BitConverter.ToString(array)));
			_client.Write(array, 0, array.Length);
			_expectedResponse = new List<byte>();
			lock (_autoEvent)
			{
				_autoEvent.Reset();
			}
			bool signaled = _autoEvent.WaitOne(2000, false);
			byte[] raw = _expectedResponse.ToArray();
			if (raw.Length == 0)
			{
				Console.WriteLine(string.Format("  RX kosong (timeout={0}). Panel tidak menjawab.", !signaled));
			}
			else
			{
				Console.WriteLine(string.Format("  RX total {0} byte: {1}", raw.Length, BitConverter.ToString(raw)));
			}
			try
			{
				byte[] unescaped = BxMessage.Unescape(raw);
				Console.WriteLine(string.Format("  Unescape OK, {0} byte.", unescaped.Length));
				return unescaped;
			}
			catch (Exception ex)
			{
				Console.WriteLine(string.Format("  Unescape gagal: {0}", ex.Message));
				return null;
			}
		}

		public ReturnPingStatus Ping()
		{
			Ping ping = new Ping();
			ReturnPingStatus returnPingStatus = new ReturnPingStatus();
			returnPingStatus.Deserialize(Send(ping.Serialize()));
			return returnPingStatus;
		}

		public bool CanPing()
		{
			try
			{
				Ping();
				return true;
			}
			catch
			{
				return false;
			}
		}

		public byte[] LockProgram(string programName)
		{
			ProgramLock programLock = new ProgramLock();
			programLock.ProgramName = programName;
			return Send(programLock.Serialize());
		}

		public byte[] UnlockProgram(string programName)
		{
			ProgramLock programLock = new ProgramLock();
			programLock.Locked = 0;
			programLock.ProgramName = programName;
			return Send(programLock.Serialize());
		}

		public byte[] TurnOn()
		{
			SwitchOnOffScreen switchOnOffScreen = new SwitchOnOffScreen();
			switchOnOffScreen.ScreenStatus = 1;
			return Send(switchOnOffScreen.Serialize());
		}

		public byte[] TurnOff()
		{
			SwitchOnOffScreen switchOnOffScreen = new SwitchOnOffScreen();
			switchOnOffScreen.ScreenStatus = 0;
			return Send(switchOnOffScreen.Serialize());
		}

		public List<string> ReadProgramList()
		{
			List<string> list = new List<string>();
			StartReadDir startReadDir = new StartReadDir();
			startReadDir.FileType = 0;
			startReadDir.DirSize = 20;
			ReturnDirSize returnDirSize = new ReturnDirSize();
			returnDirSize.Deserialize(Send(startReadDir.Serialize()));
			ReadDirBlock readDirBlock = new ReadDirBlock();
			ReturnDirBlock returnDirBlock = new ReturnDirBlock();
			returnDirBlock.Deserialize(Send(readDirBlock.Serialize()));
			foreach (FileInfo file in returnDirBlock.Files)
			{
				list.Add(file.FileName);
			}
			return list;
		}

		public byte[] DeletePrograms(List<string> programNames)
		{
			FileDelete fileDelete = new FileDelete();
			fileDelete.FileNames = programNames;
			return Send(fileDelete.Serialize());
		}

		public void WriteProgram(List<BxProgramFile> pfs)
		{
			if (pfs == null || pfs.Count == 0)
			{
				return;
			}
			int screen = BitConverter.ToUInt16(ControllerAddress, 0);
			Console.WriteLine(string.Format("Screen {0}: SFT. (StartFileTransf)", screen));
			StartFileTransf startFileTransf = new StartFileTransf();
			byte[] array = Send(startFileTransf.Serialize());
			if (array == null || array.Length == 0)
			{
				Console.WriteLine(string.Format("Screen {0}: GAGAL di SFT. Panel tidak menjawab StartFileTransf.", screen));
				throw new Exception("SFT failed");
			}
			Console.WriteLine(string.Format("Screen {0}: SFT OK, respons {1} byte.", screen, array.Length));

			Console.WriteLine(string.Format("Screen {0}: RDB. (StartReadDir)", screen));
			StartReadDir startReadDir = new StartReadDir();
			startReadDir.FileType = 0;
			startReadDir.DirSize = 5;
			array = Send(startReadDir.Serialize());
			if (array == null || array.Length == 0)
			{
				Console.WriteLine(string.Format("Screen {0}: GAGAL di RDB. Panel tidak menjawab StartReadDir.", screen));
				throw new Exception("RDB failed");
			}
			Console.WriteLine(string.Format("Screen {0}: RDB OK, respons {1} byte.", screen, array.Length));

			List<FileInfo> list = new List<FileInfo>();
			bool flag = false;
			int dirOffset = 0;
			int dirRound = 0;
			while (!flag)
			{
				dirRound++;
				Console.WriteLine(string.Format("Screen {0}: ReadDirBlock #{1}, offset={2}.", screen, dirRound, dirOffset));
				ReadDirBlock readDirBlock = new ReadDirBlock();
				readDirBlock.DirOffset = dirOffset;
				ReturnDirBlock returnDirBlock = new ReturnDirBlock();
				byte[] dirResp = Send(readDirBlock.Serialize());
				if (dirResp == null || dirResp.Length == 0)
				{
					Console.WriteLine(string.Format("Screen {0}: GAGAL di ReadDirBlock #{1}.", screen, dirRound));
					throw new Exception("ReadDirBlock failed");
				}
				returnDirBlock.Deserialize(dirResp);
				Console.WriteLine(string.Format("Screen {0}: ReadDirBlock #{1} OK, {2} file, last={3}.", screen, dirRound, returnDirBlock.Files.Count, returnDirBlock.LastBlockFlag));
				list.AddRange(returnDirBlock.Files);
				dirOffset = returnDirBlock.DirOffset;
				flag = returnDirBlock.LastBlockFlag == 1;
			}
			int num = pfs.Sum((BxProgramFile f) => f.Len);
			long num2 = list.Sum((FileInfo f) => f.FileLen);
			Console.WriteLine(string.Format("Screen {0}: GMV. (GetMemVolume) need={1}, existing={2}", screen, num, num2));
			GetMemVolume getMemVolume = new GetMemVolume();
			ReturnMemVolume returnMemVolume = new ReturnMemVolume();
			byte[] memResp = Send(getMemVolume.Serialize());
			if (memResp == null || memResp.Length == 0)
			{
				Console.WriteLine(string.Format("Screen {0}: GAGAL di GMV. Panel tidak menjawab GetMemVolume.", screen));
				throw new Exception("GMV failed");
			}
			returnMemVolume.Deserialize(memResp);
			Console.WriteLine(string.Format("Screen {0}: GMV OK, available={1}.", screen, returnMemVolume.AvailableMemVolume));
			if (num >= returnMemVolume.AvailableMemVolume + num2)
			{
				Console.WriteLine(string.Format("Screen {0}: GAGAL, memori tidak cukup. need={1}, avail+exist={2}.", screen, num, returnMemVolume.AvailableMemVolume + num2));
				throw new Exception("MEM not enough.");
			}
			int num3 = 1024;
			foreach (BxProgramFile pf in pfs)
			{
				Console.WriteLine(string.Format("Screen {0}: SWF. (StartWriteFile) name={1}, len={2}", screen, pf.Name, pf.Len));
				StartWriteFile startWriteFile = new StartWriteFile(true);
				startWriteFile.FileName = pf.Name;
				startWriteFile.FileType = pf.Type;
				startWriteFile.FileLen = pf.Len;
				startWriteFile.Overwrite = 1;
				startWriteFile.CRC = pf.CRC;
				Send(startWriteFile.Serialize());
				int num4 = pf.Len / num3;
				int num5 = pf.Len % num3;
				if (num5 != 0)
				{
					num4++;
				}
				else
				{
					num5 = num3;
				}
				Console.WriteLine(string.Format("Screen {0}: WFB. (WriteFileBlock) {1} blok.", screen, num4));
				WriteFileBlock writeFileBlock = new WriteFileBlock();
				writeFileBlock.FileName = pf.Name;
				for (int num6 = 0; num6 < num4; num6++)
				{
					bool flag2 = num6 == num4 - 1;
					byte[] data = ByteUtils.Copy(pf.Full, num6 * num3, flag2 ? num5 : num3);
					writeFileBlock.LastBlockFlag = (flag2 ? 1 : 0);
					writeFileBlock.FileOffset = num6 * num3;
					writeFileBlock.Data = data;
					Console.WriteLine(string.Format("Screen {0}: WFB blok {1}/{2}, offset={3}, size={4}, last={5}", screen, num6 + 1, num4, num6 * num3, data.Length, flag2));
					Send(writeFileBlock.Serialize());
				}
			}
			Console.WriteLine(string.Format("Screen {0}: EFT. (EndFileTransf)", screen));
			EndFileTransf endFileTransf = new EndFileTransf();
			Send(endFileTransf.Serialize());
			Console.WriteLine(string.Format("Screen {0}: Selesai.", screen));
		}
	}
}
