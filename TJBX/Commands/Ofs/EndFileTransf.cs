namespace TJBX
{
	public class EndFileTransf : AbstractOfsReq
	{
		public const string ID = "ofs.EndFileTransf";

		public override int DataLen
		{
			get
			{
				return 0;
			}
		}

		public EndFileTransf()
			: base(9)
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
