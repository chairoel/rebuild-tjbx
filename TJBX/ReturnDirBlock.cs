using System;
using System.Collections.Generic;
using System.Text;

namespace TJBX
{
	public class ReturnDirBlock : AbstractOfsResp
	{
		public const string ID = "ofs.ReturnDirBlock";

		public const byte LAST_BLOCK = 1;

		public const byte NOT_LAST_BLOCK = 0;

		private int _lastBlockFlag;

		private int _dirOffset;

		private List<FileInfo> _files;

		public override int DataLen
		{
			get
			{
				return 5 + _files.Count * 13;
			}
		}

		public int FileNum
		{
			get
			{
				return _files.Count;
			}
		}

		public int LastBlockFlag
		{
			get
			{
				return _lastBlockFlag;
			}
			set
			{
				_lastBlockFlag = value;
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

		public List<FileInfo> Files
		{
			get
			{
				return _files;
			}
			set
			{
				_files = value;
			}
		}

		public ReturnDirBlock()
			: base(135)
		{
			_files = new List<FileInfo>();
		}

		public override void Deserialize(byte[] bytes)
		{
			bytes = bytes.SubArray(36, bytes.Length - 36);
			int num = 0;
			LastBlockFlag = bytes[num];
			num++;
			DirOffset = BitConverter.ToUInt16(bytes, num);
			num += 2;
			num += 2;
			while (num < bytes.Length)
			{
				string fileName = Encoding.ASCII.GetString(bytes, num, 4);
				num += 4;
				FileInfo.FileTypes fileType = (FileInfo.FileTypes)bytes[num];
				num++;
				uint fileLen = BitConverter.ToUInt32(bytes, num);
				num += 4;
				byte[] crc = bytes.SubArray(num, 4);
				num += 4;
				_files.Add(new FileInfo(fileName, fileType, fileLen, crc));
			}
		}
	}
}
