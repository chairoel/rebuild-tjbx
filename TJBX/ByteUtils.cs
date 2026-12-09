using System;
using System.Collections.Generic;
using System.Text;

namespace TJBX
{
	public class ByteUtils
	{
		public static byte[] Reverse(byte[] data)
		{
			byte[] array = new byte[data.Length];
			for (int i = 0; i < data.Length; i++)
			{
				array[i] = data[data.Length - i - 1];
			}
			return array;
		}

		public static int BCDValue(byte value)
		{
			return 10 * (0xF & (value >> 4)) + (0xF & value);
		}

		public static int BCDValue(byte[] value)
		{
			int num = 0;
			for (int i = 0; i < value.Length; i++)
			{
				num *= 100;
				num += BCDValue(value[i]);
			}
			return num;
		}

		public static short ShortValue(byte[] value)
		{
			int num = 0xFF & value[0];
			if (value.Length > 1)
			{
				num <<= 8;
				num += 0xFF & value[1];
			}
			return (short)num;
		}

		public static int UIntValue(byte[] value, int bitLength)
		{
			return IntValue(value, bitLength, true);
		}

		public static int IntValue(byte[] value, int bitLength)
		{
			return IntValue(value, bitLength, false);
		}

		public static int IntValue(byte[] value, int bitLength, bool unsigned)
		{
			int num = (int)Math.Ceiling((double)bitLength / 8.0);
			long num2 = (unsigned ? (0xFF & value[0]) : value[0]);
			for (int i = 1; i < num; i++)
			{
				num2 <<= 8;
				num2 |= 0xFF & value[i];
			}
			int num3 = bitLength % 8;
			if (num3 != 0)
			{
				num2 >>= 8 - num3;
			}
			if (unsigned && num2 > int.MaxValue)
			{
				throw new Exception("value(" + num2 + ") is greater of " + int.MaxValue);
			}
			return (int)num2;
		}

		public static long LongValue(byte[] value, int bitLength)
		{
			int num = (int)Math.Ceiling((double)bitLength / 8.0);
			long num2 = value[0];
			for (int i = 1; i < num; i++)
			{
				num2 <<= 8;
				num2 |= 0xFF & value[i];
			}
			int num3 = bitLength % 8;
			if (num3 != 0)
			{
				num2 >>= 8 - num3;
			}
			return num2;
		}

		public static byte[] CopyBits(byte[] data, int byteStart, int bitLength)
		{
			return CopyBits(data, byteStart, 0, bitLength);
		}

		public static byte[] CopyBits(byte[] data, int byteStart, int bitStart, int bitLength)
		{
			int num = (int)Math.Ceiling((double)bitLength / 8.0);
			byte[] array = new byte[num];
			for (int i = 0; i < num && byteStart + i < data.Length; i++)
			{
				if (bitStart == 0)
				{
					array[i] = data[byteStart + i];
					continue;
				}
				array[i] = (byte)(ValueRight(data[byteStart + i], bitStart) << bitStart);
				if (byteStart + i + 1 < data.Length)
				{
					int num2 = ValueLeft(data[byteStart + i + 1], bitStart);
					num2 = (byte)((uint)(0xFF & num2) >> 8 - bitStart);
					int num3 = i;
					byte[] array2 = array;
					array2[num3] = (byte)(array2[num3] | num2);
				}
			}
			int num4 = bitLength % 8;
			if (num4 != 0)
			{
				array[num - 1] = ValueLeft(array[num - 1], num4);
			}
			return array;
		}

		public static byte[] OffsetBits(byte[] data, int bitOffset)
		{
			return OffsetBits(data, bitOffset, 8 * data.Length);
		}

		public static byte[] OffsetBits(byte[] data, int bitOffset, int bitLength)
		{
			int num = (int)Math.Ceiling((double)(bitOffset + bitLength) / 8.0);
			byte[] array = new byte[num];
			for (int i = 0; i < num && i < data.Length; i++)
			{
				if (bitOffset == 0)
				{
					array[i] = data[i];
					continue;
				}
				int num2 = i;
				byte[] array2 = array;
				array2[num2] |= (byte)((uint)(0xFF & data[i]) >> bitOffset);
				if (i + 1 < num)
				{
					array[i + 1] = (byte)(data[i] << 8 - bitOffset);
				}
			}
			int num3 = (int)Math.Ceiling((double)(bitOffset + bitLength) % 8.0);
			if (num3 != 0)
			{
				array[num - 1] = ValueLeft(array[num - 1], num3);
			}
			return array;
		}

		public static string ToString(byte[] data, int from, int length)
		{
			byte[] array = new byte[length];
			Buffer.BlockCopy(data, from, array, 0, length);
			return BitConverter.ToString(array);
		}

		public static string ToHexString(byte data)
		{
			return string.Format("%02x", new object[1] { data & 0xFF });
		}

		public static string ToHexString(byte[] data)
		{
			return ToHexString(data, "-");
		}

		public static string ToHexString(byte[] data, int max)
		{
			return ToHexString(data, "-", max);
		}

		public static string ToHexString(byte[] data, string split)
		{
			if (data == null || data.Length == 0)
			{
				return "";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(ToHexString(data[0]));
			for (int i = 1; i < data.Length; i++)
			{
				stringBuilder.Append(split).Append(ToHexString(data[i]));
			}
			return stringBuilder.ToString();
		}

		public static string ToHexString(byte[] data, string split, int max)
		{
			if (data == null || data.Length == 0)
			{
				return "";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(ToHexString(data[0]));
			for (int i = 1; i < Math.Min(max, data.Length); i++)
			{
				stringBuilder.Append(split).Append(ToHexString(data[i]));
			}
			if (data.Length > max)
			{
				stringBuilder.Append(" ... total:" + data.Length);
			}
			return stringBuilder.ToString();
		}

		public static string ToBitString(byte data)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < 8; i++)
			{
				if ((int)((long)data & (long)(128 >> i)) == 0)
				{
					stringBuilder.Append("0");
				}
				else
				{
					stringBuilder.Append("1");
				}
			}
			return stringBuilder.ToString();
		}

		public static string ToBitString(byte[] data)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = data.Length;
			for (int i = 0; i < num; i++)
			{
				byte data2 = data[i];
				stringBuilder.Append(ToBitString(data2)).Append(" ");
			}
			return stringBuilder.ToString().Trim();
		}

		public static byte ValueRight(byte data, int pos)
		{
			return (byte)((ulong)data & (ulong)(255 >> pos));
		}

		public static byte ValueLeft(byte data, int pos)
		{
			return (byte)(data & ((int)(255u >> pos) ^ 0xFFFFFFFFu));
		}

		public static byte[] ToArray(List<byte> data)
		{
			byte[] array = new byte[data.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = data[i];
			}
			return array;
		}

		public static void Add(List<byte> result, byte[] data)
		{
			for (int i = 0; i < data.Length; i++)
			{
				result.Add(data[i]);
			}
		}

		public static void Add(List<byte> result, byte b, int count)
		{
			for (int i = 0; i < count; i++)
			{
				result.Add(b);
			}
		}

		public static byte[] Copy(byte[] data, int from)
		{
			return Copy(data, from, data.Length - from, 0);
		}

		public static byte[] Copy(byte[] data, int from, int length)
		{
			return Copy(data, from, length, 0);
		}

		public static byte[] Copy(byte[] data, int from, int length, byte empty)
		{
			byte[] array = new byte[length];
			array.Fill(empty);
			int num = Math.Min(length, data.Length - from);
			for (int i = 0; i < num; i++)
			{
				array[i] = data[from + i];
			}
			return array;
		}

		public static bool Compare(byte[] source, byte[] target)
		{
			if (source == null || target == null || source.Length != target.Length)
			{
				return false;
			}
			for (int i = 0; i < source.Length; i++)
			{
				if (source[i] != target[i])
				{
					return false;
				}
			}
			return true;
		}
	}
}
