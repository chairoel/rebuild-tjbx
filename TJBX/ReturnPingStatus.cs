using System;
using System.Text;

namespace TJBX
{
	public class ReturnPingStatus : AbstractLedResp
	{
		public const string ID = "led.ReturnPingStatus";

		private byte[] _controllerType;

		private string _firmwareVersion;

		private int _screenParaStatus;

		private byte[] _address;

		private int _baudrate;

		private int _screenWidth;

		private int _screenHeight;

		private int _color;

		private int _currentBrigtness;

		private int _currentOnOffStatus;

		private int _scanConfNumber;

		private int _rowsPerChanel;

		private int _grayFlag;

		private int _unitWidth;

		private int _cascadeMode;

		private int _hostFlag;

		private int _packageMode;

		private byte _backup;

		public override int DataLen
		{
			get
			{
				return 31;
			}
		}

		public byte[] ControllerType
		{
			get
			{
				return _controllerType;
			}
			set
			{
				_controllerType = value;
			}
		}

		public string FirmwareVersion
		{
			get
			{
				return _firmwareVersion;
			}
			set
			{
				_firmwareVersion = value;
			}
		}

		public int ScreenParaStatus
		{
			get
			{
				return _screenParaStatus;
			}
			set
			{
				_screenParaStatus = value;
			}
		}

		public byte[] Address
		{
			get
			{
				return _address;
			}
			set
			{
				_address = value;
			}
		}

		public int Baudrate
		{
			get
			{
				return _baudrate;
			}
			set
			{
				_baudrate = value;
			}
		}

		public int ScreenWidth
		{
			get
			{
				return _screenWidth;
			}
			set
			{
				_screenWidth = value;
			}
		}

		public int ScreenHeight
		{
			get
			{
				return _screenHeight;
			}
			set
			{
				_screenHeight = value;
			}
		}

		public int Color
		{
			get
			{
				return _color;
			}
			set
			{
				_color = value;
			}
		}

		public int CurrentBrigtness
		{
			get
			{
				return _currentBrigtness;
			}
			set
			{
				_currentBrigtness = value;
			}
		}

		public int CurrentOnOffStatus
		{
			get
			{
				return _currentOnOffStatus;
			}
			set
			{
				_currentOnOffStatus = value;
			}
		}

		public int ScanConfNumber
		{
			get
			{
				return _scanConfNumber;
			}
			set
			{
				_scanConfNumber = value;
			}
		}

		public int RowsPerChanel
		{
			get
			{
				return _rowsPerChanel;
			}
			set
			{
				_rowsPerChanel = value;
			}
		}

		public int GrayFlag
		{
			get
			{
				return _grayFlag;
			}
			set
			{
				_grayFlag = value;
			}
		}

		public int UnitWidth
		{
			get
			{
				return _unitWidth;
			}
			set
			{
				_unitWidth = value;
			}
		}

		public int CascadeMode
		{
			get
			{
				return _cascadeMode;
			}
			set
			{
				_cascadeMode = value;
			}
		}

		public int HostFlag
		{
			get
			{
				return _hostFlag;
			}
			set
			{
				_hostFlag = value;
			}
		}

		public int PackageMode
		{
			get
			{
				return _packageMode;
			}
			set
			{
				_packageMode = value;
			}
		}

		public byte Backup
		{
			get
			{
				return _backup;
			}
			set
			{
				_backup = value;
			}
		}

		public ReturnPingStatus()
			: base(0)
		{
			_controllerType = new byte[2] { 83, 4 };
			_firmwareVersion = "VER 0.0";
			_address = new byte[2] { 254, 255 };
			_baudrate = 1;
			_screenWidth = 192;
			_screenHeight = 96;
			_color = 1;
			_hostFlag = 1;
			_packageMode = 1;
		}

		public override string ToString()
		{
			return string.Format("%S@%S, screen:(%s,%s), color:%s, brightness:%s, onOff:%s, ver:%s", ByteUtils.ToHexString(ControllerType), ByteUtils.ToHexString(Address), _screenWidth, _screenHeight, _color, _currentBrigtness, _currentOnOffStatus, _firmwareVersion);
		}

		public override void Deserialize(byte[] bytes)
		{
			bytes = bytes.SubArray(36, bytes.Length - 36);
			int num = 0;
			ControllerType = bytes.SubArray(num, 2);
			num += 2;
			FirmwareVersion = Encoding.ASCII.GetString(bytes, num, 8);
			num += 8;
			ScreenParaStatus = bytes[num];
			num++;
			Address = bytes.SubArray(num, 2);
			num += 2;
			Baudrate = bytes[num];
			num++;
			ScreenWidth = BitConverter.ToUInt16(bytes, num);
			num += 2;
			ScreenHeight = BitConverter.ToUInt16(bytes, num);
			num += 2;
			Color = bytes[num];
			num++;
			CurrentBrigtness = bytes[num];
			num++;
			CurrentOnOffStatus = bytes[num];
			num++;
			ScanConfNumber = BitConverter.ToUInt16(bytes, num);
			num += 2;
			RowsPerChanel = bytes[num];
			num++;
			GrayFlag = bytes[num];
			num++;
			UnitWidth = BitConverter.ToUInt16(bytes, num);
			num += 2;
			CascadeMode = bytes[num];
			num++;
			HostFlag = bytes[num];
			num++;
			PackageMode = bytes[num];
			num++;
			Backup = bytes[num];
		}
	}
}
