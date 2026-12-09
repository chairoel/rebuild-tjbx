namespace TJBX
{
	public class ReadDirBlock : AbstractOfsReq
	{
		public const string ID = "ofs.ReadDirBlock";

		private int _dirOffset;

		public override int DataLen
		{
			get
			{
				return 2;
			}
		}

		public int DirOffset
		{
			get
			{
				return _dirOffset;
			}
			set
			{
				_dirOffset = value;
			}
		}

		public ReadDirBlock()
			: base(7)
		{
		}

		public override byte[] Serialize()
		{
			FrameBuilder frameBuilder = new FrameBuilder();
			frameBuilder.AppendByte(RtnReq);
			frameBuilder.AppendInt(CmdGroup, 1);
			frameBuilder.AppendInt(Cmd, 1);
			frameBuilder.AppendInt(DataLen, 2);
			frameBuilder.AppendInt(DirOffset, 2);
			return frameBuilder.Buffer;
		}
	}
}
