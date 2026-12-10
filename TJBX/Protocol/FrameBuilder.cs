using System;
using System.Text;

namespace TJBX
{
	public class FrameBuilder
	{
		private byte[] _buffer = new byte[0];

		public byte[] Buffer
		{
			get
			{
				return _buffer;
			}
		}

		public FrameBuilder AppendBytes(byte[] bytes)
		{
			int num = _buffer.Length;
			Array.Resize(ref _buffer, num + bytes.Length);
			bytes.CopyTo(_buffer, num);
			return this;
		}

		public FrameBuilder AppendByte(byte val)
		{
			byte[] bytes = new byte[1] { val };
			return AppendBytes(bytes);
		}

		public FrameBuilder AppendString(string val, int size)
		{
			byte[] array = new byte[size];
			byte[] bytes = Encoding.ASCII.GetBytes(val);
			for (int i = 0; i < bytes.Length && i < array.Length; i++)
			{
				array[i] = bytes[i];
			}
			return AppendBytes(array);
		}

		public FrameBuilder AppendInt(int val, int size)
		{
			byte[] array = new byte[size];
			byte[] bytes = BitConverter.GetBytes(val);
			for (int i = 0; i < bytes.Length && i < array.Length; i++)
			{
				array[i] = bytes[i];
			}
			return AppendBytes(array);
		}
	}
}
