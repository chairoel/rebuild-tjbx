namespace TJBX
{
	public class GetMemVolume : AbstractOfsReq
	{
		public const string ID = "ofs.GetMemVolume";

		public override int DataLen
		{
			get
			{
				return 0;
			}
		}

		public GetMemVolume()
			: base(18)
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
