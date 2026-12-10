namespace TJBX
{
	public class StartReadDir : AbstractOfsReq
	{
		public const string ID = "ofs.StartReadDir";

		public const byte ALL_TYPE = byte.MaxValue;

		private byte _fileType;

		private int _dirSize;

		public override int DataLen
		{
			get
			{
				return 2;
			}
		}

		public byte FileType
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

		public int DirSize
		{
			get
			{
				return _dirSize;
			}
			set
			{
				_dirSize = value;
			}
		}

		public StartReadDir()
			: base(6)
		{
			_fileType = byte.MaxValue;
			_dirSize = 15;
		}

		public override byte[] Serialize()
		{
			FrameBuilder frameBuilder = new FrameBuilder();
			frameBuilder.AppendByte(RtnReq);
			frameBuilder.AppendInt(CmdGroup, 1);
			frameBuilder.AppendInt(Cmd, 1);
			frameBuilder.AppendInt(DataLen, 2);
			frameBuilder.AppendByte(FileType);
			frameBuilder.AppendInt(DirSize, 1);
			return frameBuilder.Buffer;
		}
	}
}
