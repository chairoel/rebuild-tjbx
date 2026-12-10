namespace TJBX
{
	public class StartFileTransf : AbstractOfsReq
	{
		public const string ID = "ofs.StartFileTransf";

		public override int DataLen
		{
			get
			{
				return 0;
			}
		}

		public StartFileTransf()
			: base(8)
		{
		}

		public override byte[] Serialize()
		{
			FrameBuilder frameBuilder = new FrameBuilder();
			frameBuilder.AppendByte(RtnReq);
			frameBuilder.AppendInt(CmdGroup, 1);
			frameBuilder.AppendInt(Cmd, 1);
			frameBuilder.AppendInt(DataLen, 2);
			return frameBuilder.Buffer;
		}
	}
}
