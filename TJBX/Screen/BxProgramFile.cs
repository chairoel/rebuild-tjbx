using System.Collections.Generic;

namespace TJBX
{
	public class BxProgramFile
	{
		private string _name;

		private byte[] _full;

		private byte[] _crc;

		public string Name
		{
			get
			{
				return _name;
			}
			set
			{
				_name = value;
			}
		}

		public FileInfo.FileTypes Type
		{
			get
			{
				return FileInfo.FileTypes.PROGRAM;
			}
		}

		public byte[] Full
		{
			get
			{
				return _full;
			}
			set
			{
				_full = value;
			}
		}

		public int Len
		{
			get
			{
				return _full.Length;
			}
		}

		public byte[] CRC
		{
			get
			{
				return _crc;
			}
		}

		public BxProgramFile(string name, byte[] fileBytes)
		{
			_name = name;
			_full = fileBytes;
			_crc = fileBytes.SubArray(fileBytes.Length - 4, 4);
		}

		public static BxProgramFile GenerateBxProgramFile(string name, List<BxTextCaptionArea> areas)
		{
			FrameBuilder frameBuilder = new FrameBuilder();
			frameBuilder.AppendInt(0, 1);
			frameBuilder.AppendString(name, 4);
			frameBuilder.AppendInt(0, 1);
			frameBuilder.AppendInt(0, 1);
			frameBuilder.AppendInt(1, 1);
			frameBuilder.AppendInt(0, 2);
			frameBuilder.AppendByte(byte.MaxValue);
			frameBuilder.AppendBytes(new byte[2] { 255, 255 });
			frameBuilder.AppendBytes(new byte[1] { 4 });
			frameBuilder.AppendBytes(new byte[1] { 3 });
			frameBuilder.AppendBytes(new byte[2] { 153, 32 });
			frameBuilder.AppendBytes(new byte[1] { 18 });
			frameBuilder.AppendBytes(new byte[1] { 49 });
			frameBuilder.AppendInt(0, 1);
			frameBuilder.AppendByte(0);
			frameBuilder.AppendInt(0, 1);
			frameBuilder.AppendInt(areas.Count, 1);
			foreach (BxTextCaptionArea area in areas)
			{
				frameBuilder.AppendInt(area.Data.Length, 4);
				frameBuilder.AppendBytes(area.Data);
			}
			frameBuilder.AppendBytes(Checksum.CRC32(frameBuilder.Buffer));
			return new BxProgramFile(name, frameBuilder.Buffer);
		}
	}
}
