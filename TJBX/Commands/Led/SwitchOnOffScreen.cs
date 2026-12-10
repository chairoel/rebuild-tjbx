namespace TJBX
{
	public class SwitchOnOffScreen : AbstractLedReq
	{
		public const string ID = "led.SwitchOnOffScreen";

		public const byte ON = 1;

		public const byte OFF = 0;

		private byte _screenStatus;

		public override int DataLen
		{
			get
			{
				return 1;
			}
		}

		public byte ScreenStatus
		{
			get
			{
				return _screenStatus;
			}
			set
			{
				_screenStatus = value;
			}
		}

		public SwitchOnOffScreen()
			: base(5)
		{
			_screenStatus = 1;
		}

		public override byte[] Serialize()
		{
			FrameBuilder frameBuilder = new FrameBuilder();
			frameBuilder.AppendByte(RtnReq);
			frameBuilder.AppendInt(CmdGroup, 1);
			frameBuilder.AppendInt(Cmd, 1);
			frameBuilder.AppendInt(DataLen, 2);
			frameBuilder.AppendByte(ScreenStatus);
			return frameBuilder.Buffer;
		}
	}
}
