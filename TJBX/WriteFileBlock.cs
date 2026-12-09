namespace TJBX
{
	public class WriteFileBlock : AbstractOfsReq
	{
		public const string ID = "ofs.WriteFileBlock";

		private string _fileName;

		private int _lastBlockFlag;

		private int _fileOffset;

		private byte[] _data;

		public override int DataLen
		{
			get
			{
				return _data.Length + 9;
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

		public int LastBlockFlag
		{
			get
			{
				return _lastBlockFlag;
			}
			set
			{
				_lastBlockFlag = value;
			}
		}

		public int FileOffset
		{
			get
			{
				return _fileOffset;
			}
			set
			{
				_fileOffset = value;
			}
		}

		public byte[] Data
		{
			get
			{
				return _data;
			}
			set
			{
				_data = value;
			}
		}

		public WriteFileBlock()
			: this(true)
		{
		}

		public WriteFileBlock(bool ofs)
			: base((byte)(ofs ? 3u : 12u))
		{
			_fileName = "P000";
			_data = new byte[0];
		}

		public override byte[] Serialize()
		{
			FrameBuilder frameBuilder = new FrameBuilder();
			frameBuilder.AppendByte(RtnReq);
			frameBuilder.AppendInt(CmdGroup, 1);
			frameBuilder.AppendInt(Cmd, 1);
			frameBuilder.AppendInt(DataLen, 2);
			frameBuilder.AppendString(FileName, 4);
			frameBuilder.AppendInt(LastBlockFlag, 1);
			frameBuilder.AppendInt(FileOffset, 4);
			frameBuilder.AppendBytes(Data);
			return frameBuilder.Buffer;
		}
	}
}
