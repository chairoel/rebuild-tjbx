using System.Collections.Generic;

namespace TJBX
{
	public class FileDelete : AbstractOfsReq
	{
		public const string ID = "ofs.FileDelete";

		private List<string> _fileNames;

		public override int DataLen
		{
			get
			{
				return FileNum * 4 + 2;
			}
		}

		public List<string> FileNames
		{
			get
			{
				return _fileNames;
			}
			set
			{
				_fileNames = value;
			}
		}

		public int FileNum
		{
			get
			{
				return _fileNames.Count;
			}
		}

		public FileDelete()
			: this(true)
		{
		}

		public FileDelete(bool ofs)
			: base((byte)(ofs ? 1u : 10u))
		{
			_fileNames = new List<string>();
		}

		public override byte[] Serialize()
		{
			FrameBuilder frameBuilder = new FrameBuilder();
			frameBuilder.AppendByte(RtnReq);
			frameBuilder.AppendInt(CmdGroup, 1);
			frameBuilder.AppendInt(Cmd, 1);
			frameBuilder.AppendInt(DataLen, 2);
			frameBuilder.AppendInt(FileNum, 2);
			foreach (string fileName in FileNames)
			{
				frameBuilder.AppendString(fileName, 4);
			}
			return frameBuilder.Buffer;
		}
	}
}
