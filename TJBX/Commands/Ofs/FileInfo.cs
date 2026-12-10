namespace TJBX
{
	public class FileInfo
	{
		public enum FileTypes
		{
			PROGRAM,
			CONTROL_CONFIG,
			SCAN_CONFIG,
			PLAYING_LIST,
			FIRMWARE,
			FONT_LIBRARY,
			LOG_FILE,
			INFO_LIBRARY,
			CUSTOMIZE
		}

		private string _fileName;

		private FileTypes _fileType;

		private uint _fileLen;

		private byte[] _crc;

		public string FileName
		{
			get
			{
				return _fileName;
			}
			set
			{
				_fileName = value;
			}
		}

		public FileTypes FileType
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

		public uint FileLen
		{
			get
			{
				return _fileLen;
			}
			set
			{
				_fileLen = value;
			}
		}

		public byte[] CRC
		{
			get
			{
				return _crc;
			}
			set
			{
				_crc = value;
			}
		}

		public FileInfo(string fileName, FileTypes fileType, uint fileLen, byte[] crc)
		{
			_fileName = fileName;
			_fileType = fileType;
			_fileLen = fileLen;
			_crc = crc;
		}
	}
}
