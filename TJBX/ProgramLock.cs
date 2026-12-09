namespace TJBX
{
	public class ProgramLock : AbstractLedReq
	{
		public const string ID = "led.ProgramLock";

		public const byte LOCK = 1;

		public const byte UNLOCK = 0;

		public const byte SAVE_NO_POWER = 1;

		public const byte UNSAVE_NO_POWER = 0;

		private byte _nonvolatile;

		private byte _locked;

		private string _programName;

		private int _lockDuration;

		public override int DataLen
		{
			get
			{
				return 10;
			}
		}

		public byte Nonvolatile
		{
			get
			{
				return _nonvolatile;
			}
			set
			{
				_nonvolatile = value;
			}
		}

		public byte Locked
		{
			get
			{
				return _locked;
			}
			set
			{
				_locked = value;
			}
		}

		public string ProgramName
		{
			get
			{
				return _programName;
			}
			set
			{
				_programName = value;
			}
		}

		public int LockDuration
		{
			get
			{
				return _lockDuration;
			}
			set
			{
				_lockDuration = value;
			}
		}

		public ProgramLock()
			: base(14)
		{
			_nonvolatile = 1;
			_locked = 1;
			_programName = "P001";
			_lockDuration = -1;
		}

		public override byte[] Serialize()
		{
			FrameBuilder frameBuilder = new FrameBuilder();
			frameBuilder.AppendByte(RtnReq);
			frameBuilder.AppendInt(CmdGroup, 1);
			frameBuilder.AppendInt(Cmd, 1);
			frameBuilder.AppendInt(DataLen, 2);
			frameBuilder.AppendByte(Nonvolatile);
			frameBuilder.AppendByte(Locked);
			frameBuilder.AppendString(ProgramName, 4);
			frameBuilder.AppendInt(LockDuration, 4);
			return frameBuilder.Buffer;
		}
	}
}
