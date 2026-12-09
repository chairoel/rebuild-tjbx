using System;

namespace TJBX
{
	public class ReturnDirSize : AbstractOfsResp
	{
		public const string ID = "ofs.ReturnDirSize";

		private int _dirNum;

		public override int DataLen
		{
			get
			{
				return 2;
			}
		}

		public int DirNum
		{
			get
			{
				return _dirNum;
			}
			set
			{
				_dirNum = value;
			}
		}

		public ReturnDirSize()
			: base(134)
		{
		}

		public override void Deserialize(byte[] bytes)
		{
			bytes = bytes.SubArray(36, bytes.Length - 36);
			int startIndex = 0;
			DirNum = BitConverter.ToInt16(bytes, startIndex);
		}
	}
}
