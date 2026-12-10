namespace TJBX
{
	public class Ping : AbstractLedReq
	{
		public const string ID = "led.Ping";

		public override int DataLen
		{
			get
			{
				return 0;
			}
		}

		public Ping()
			: base(0)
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
