namespace TJBX
{
	public class StartWriteFile : AbstractOfsReq
	{
		public const string ID = "ofs.StartWriteFile";

		private string _fileName;

		private FileInfo.FileTypes _fileType;

		private int _fileLen;

		private int _overwrite;

		private byte[] _crc;

		public override int DataLen
		{
			get
			{
				return 14;
			}
		}

		public string FileName
		{
			get
			{
				return _fileName;
			}
			set
			{
				_fileName = value;
			}
		}

		public FileInfo.FileTypes FileType
		{
			get
			{
				return _fileType;
			}
			set
			{
				_fileType = value;
			}
		}

		public int FileLen
		{
			get
			{
				return _fileLen;
			}
			set
			{
				_fileLen = value;
			}
		}

		public int Overwrite
		{
			get
			{
				return _overwrite;
			}
			set
			{
				_overwrite = value;
			}
		}

		public byte[] CRC
		{
			get
			{
				return _crc;
			}
			set
			{
				_crc = value;
			}
		}

		public StartWriteFile()
			: this(true)
		{
		}

		public StartWriteFile(bool ofs)
			: base((byte)(ofs ? 2u : 11u))
		{
			_fileType = FileInfo.FileTypes.PROGRAM;
			_fileName = "P001";
			_overwrite = 1;
			_crc = new byte[4];
		}

		public StartWriteFile(bool ofs, string fileName, FileInfo.FileTypes fileType, int fileLen, int overwrite, byte[] crc)
			: base((byte)(ofs ? 2u : 11u))
		{
			_fileName = fileName;
			_fileType = fileType;
			_fileLen = fileLen;
			_overwrite = overwrite;
			_crc = crc;
		}

		public override byte[] Serialize()
		{
			FrameBuilder frameBuilder = new FrameBuilder();
			frameBuilder.AppendByte(RtnReq);
			frameBuilder.AppendInt(CmdGroup, 1);
			frameBuilder.AppendInt(Cmd, 1);
			frameBuilder.AppendInt(DataLen, 2);
			frameBuilder.AppendString(FileName, 4);
			frameBuilder.AppendByte((byte)FileType);
			frameBuilder.AppendInt(FileLen, 4);
			frameBuilder.AppendInt(Overwrite, 1);
			frameBuilder.AppendBytes(CRC);
			return frameBuilder.Buffer;
		}
	}
}
