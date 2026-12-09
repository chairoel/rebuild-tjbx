namespace TJBX
{
	public abstract class Response
	{
		public enum ErrorTypes
		{
			NO = 0,
			OUT_OF_GROUP = 1,
			NOCMD = 2,
			BUSY = 3,
			MEMORY_VOLUME = 4,
			CHECKSUM = 5,
			FILE_NOT_EXIST = 6,
			FLASH = 7,
			FILE_DOWNLOAD = 8,
			FILE_NAME = 9,
			FILE_TYPE = 10,
			FILE_CRC16 = 11,
			FONT_NOT_EXIST = 12,
			FIRMWARE_TYPE = 13,
			DATE_TIME_FORMAT = 14,
			FILE_EXIST = 15,
			FILE_BLOCK_SUM = 16,
			CONTROLLER_TYPE = 17,
			SCREEN_PARAM = 18,
			CONTROLLER_ID = 19,
			USER_SECRET = 20,
			OLD_USER_SECRET = 21,
			PHY1_NO_SECRET = 22,
			PHY1_USE_SECRET = 23,
			RTC = 24,
			CMD_PARAM = 25,
			CASCADE_COMM = 26,
			NO_BATTLE_AREA = 27,
			NO_TIME_AREA = 28,
			TIMEOUT = -1,
			CONN_BROKEN = -2
		}

		private int _cmdGroup;

		private int _cmd;

		private byte[] _status;

		private ErrorTypes _error;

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

		public byte[] Status
		{
			get
			{
				return _status;
			}
			set
			{
				_status = value;
			}
		}

		public ErrorTypes Error
		{
			get
			{
				return _error;
			}
			set
			{
				_error = value;
			}
		}

		public byte Reserved0
		{
			get
			{
				return 0;
			}
		}

		public Response()
		{
			_status = new byte[2];
			_error = ErrorTypes.NO;
		}

		public bool IsConnected()
		{
			return (_status[0] & 2) == 2;
		}

		public bool IsNack()
		{
			return (_status[0] & 1) == 1;
		}
	}
}
