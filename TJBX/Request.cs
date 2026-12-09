namespace TJBX
{
	public abstract class Request
	{
		private byte _rtnReq;

		private int _cmdGroup;

		private int _cmd;

		public byte RtnReq
		{
			get
			{
				return _rtnReq;
			}
			set
			{
				_rtnReq = value;
			}
		}

		public int CmdGroup
		{
			get
			{
				return _cmdGroup;
			}
			set
			{
				_cmdGroup = value;
			}
		}

		public int Cmd
		{
			get
			{
				return _cmd;
			}
			set
			{
				_cmd = value;
			}
		}

		public abstract int DataLen { get; }

		public Request()
		{
			_rtnReq = 1;
		}
	}
}
