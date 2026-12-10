namespace TJBX
{
	public class BxMessageHeader
	{
		public enum PhyTypes
		{
			RS232,
			TCP,
			GPRS
		}

		public enum EncryptionTypes
		{
			NO = 150,
			DEFAULT = 1,
			CUSTOM = 2
		}

		public const byte PROTOCOL_3G = 0;

		public const byte PROTOCOL_4G = 4;

		public const byte PROTOCOL_5G = 5;

		private const long serialVersionUID = 6350773201742091076L;

		private byte[] _dstAddr;

		private byte[] _srcAddr;

		private int _protocolVer;

		private int _protocolType;

		private byte[] _deviceType;

		private PhyTypes _phyType;

		private int _msgSeq;

		private int _frameLenMax;

		private EncryptionTypes _encryptionType;

		private int _randomNumber;

		private byte[] _secret;

		public byte[] DstAddr
		{
			get
			{
				return _dstAddr;
			}
			set
			{
				_dstAddr = value;
			}
		}

		public byte[] SrcAddr
		{
			get
			{
				return _srcAddr;
			}
			set
			{
				_srcAddr = value;
			}
		}

		public int ProtocolVer
		{
			get
			{
				return _protocolVer;
			}
			set
			{
				_protocolVer = value;
			}
		}

		public int ProtocolType
		{
			get
			{
				return _protocolType;
			}
			set
			{
				_protocolType = value;
			}
		}

		public byte[] DeviceType
		{
			get
			{
				return _deviceType;
			}
			set
			{
				_deviceType = value;
			}
		}

		public PhyTypes PhyType
		{
			get
			{
				return _phyType;
			}
			set
			{
				_phyType = value;
			}
		}

		public byte FrmRsved1
		{
			get
			{
				return 0;
			}
		}

		public int MsgSeq
		{
			get
			{
				return _msgSeq;
			}
			set
			{
				_msgSeq = value;
			}
		}

		public byte FrmRsved2
		{
			get
			{
				return 0;
			}
		}

		public int FrameLenMax
		{
			get
			{
				return _frameLenMax;
			}
			set
			{
				_frameLenMax = value;
			}
		}

		public EncryptionTypes EncryptionType
		{
			get
			{
				return _encryptionType;
			}
			set
			{
				_encryptionType = value;
			}
		}

		public int RandomNumber
		{
			get
			{
				return _randomNumber;
			}
			set
			{
				_randomNumber = value;
			}
		}

		public byte[] Secret
		{
			get
			{
				return _secret;
			}
			set
			{
				_secret = value;
			}
		}

		public BxMessageHeader()
		{
			_dstAddr = new byte[2] { 254, 255 };
			byte[] srcAddr = new byte[2];
			_srcAddr = srcAddr;
			_deviceType = new byte[2] { 254, 255 };
			_protocolVer = 5;
			_phyType = PhyTypes.TCP;
			_msgSeq = 10;
			_encryptionType = EncryptionTypes.NO;
			_secret = new byte[6];
			_frameLenMax = 400;
			_randomNumber = (int)(BxUtility.CurrentTimeMillis() % 127) + 1;
		}

		public byte[] Serialize()
		{
			FrameBuilder frameBuilder = new FrameBuilder();
			frameBuilder.AppendBytes(DstAddr);
			frameBuilder.AppendBytes(SrcAddr);
			frameBuilder.AppendInt(ProtocolVer, 1);
			frameBuilder.AppendInt(ProtocolType, 1);
			frameBuilder.AppendBytes(DeviceType);
			frameBuilder.AppendByte((byte)PhyType);
			frameBuilder.AppendByte(FrmRsved1);
			frameBuilder.AppendInt(MsgSeq, 2);
			frameBuilder.AppendByte(FrmRsved2);
			frameBuilder.AppendInt(FrameLenMax, 1);
			frameBuilder.AppendByte((byte)EncryptionType);
			frameBuilder.AppendInt(RandomNumber, 1);
			frameBuilder.AppendBytes(Secret);
			return frameBuilder.Buffer;
		}
	}
}
