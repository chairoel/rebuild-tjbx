using System;

namespace TJBX
{
	public class ReturnMemVolume : AbstractOfsResp
	{
		public const string ID = "ofs.ReturnMemVolume";

		private int _totalMemVolume;

		private int _availableMemVolume;

		public override int DataLen
		{
			get
			{
				return 8;
			}
		}

		public int TotalMemVolume
		{
			get
			{
				return _totalMemVolume;
			}
			set
			{
				_totalMemVolume = value;
			}
		}

		public int AvailableMemVolume
		{
			get
			{
				return _availableMemVolume;
			}
			set
			{
				_availableMemVolume = value;
			}
		}

		public ReturnMemVolume()
			: base(146)
		{
		}

		public override void Deserialize(byte[] bytes)
		{
			bytes = bytes.SubArray(36, bytes.Length - 36);
			int num = 0;
			TotalMemVolume = BitConverter.ToInt32(bytes, num);
			num += 4;
			AvailableMemVolume = BitConverter.ToInt32(bytes, num);
		}
	}
}
