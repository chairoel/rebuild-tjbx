namespace TJBX
{
	public class BxMessage
	{
		public const string ID = "Bx05Message";

		private BxMessageHeader _msgHeader;

		private byte[] _body;

		public byte[] Header
		{
			get
			{
				FrameBuilder frameBuilder = new FrameBuilder();
				frameBuilder.AppendBytes(_msgHeader.Serialize());
				frameBuilder.AppendInt(_body.Length, 2);
				frameBuilder.AppendBytes(Checksum.CRC16(_body));
				frameBuilder.AppendByte(Checksum.XOR(frameBuilder.Buffer));
				return frameBuilder.Buffer;
			}
		}

		public byte[] Body
		{
			get
			{
				return _body;
			}
			set
			{
				_body = value;
			}
		}

		public BxMessage(byte[] body)
		{
			_msgHeader = new BxMessageHeader();
			_body = body;
		}

		public BxMessage(BxMessageHeader msgHeader, byte[] body)
		{
			_msgHeader = msgHeader;
			_body = body;
		}

		public byte[] Serialize()
		{
			FrameBuilder frameBuilder = new FrameBuilder();
			frameBuilder.AppendBytes(Header);
			frameBuilder.AppendBytes(Body);
			return frameBuilder.Buffer;
		}

		public static byte[] Escape(byte[] bytes)
		{
			bytes = BxUtility.ReplaceBytes(bytes, new byte[1] { 91 }, new byte[2] { 91, 1 });
			bytes = BxUtility.ReplaceBytes(bytes, new byte[1] { 90 }, new byte[2] { 91, 2 });
			bytes = BxUtility.ReplaceBytes(bytes, new byte[1] { 166 }, new byte[2] { 166, 1 });
			bytes = BxUtility.ReplaceBytes(bytes, new byte[1] { 165 }, new byte[2] { 166, 2 });
			FrameBuilder frameBuilder = new FrameBuilder();
			frameBuilder.AppendBytes(new byte[8] { 165, 165, 165, 165, 165, 165, 165, 165 });
			frameBuilder.AppendBytes(bytes);
			frameBuilder.AppendBytes(new byte[2] { 90, 90 });
			return frameBuilder.Buffer;
		}

		public static byte[] Unescape(byte[] bytes)
		{
			bytes = BxUtility.ReplaceBytes(bytes, new byte[2] { 166, 2 }, new byte[1] { 165 });
			bytes = BxUtility.ReplaceBytes(bytes, new byte[2] { 166, 1 }, new byte[1] { 166 });
			bytes = BxUtility.ReplaceBytes(bytes, new byte[2] { 91, 2 }, new byte[1] { 90 });
			bytes = BxUtility.ReplaceBytes(bytes, new byte[2] { 91, 1 }, new byte[1] { 91 });
			int num = 0;
			byte[] array = bytes;
			foreach (byte b in array)
			{
				if (b != 165)
				{
					break;
				}
				num++;
			}
			return bytes.SubArray(num, bytes.Length - 10);
		}
	}
}
