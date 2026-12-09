using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace TJBX
{
	public static class BxUtility
	{
		public static long CurrentTimeMillis()
		{
			return DateTime.Now.Ticks / 10000;
		}

		public static int FindBytes(byte[] src, byte[] find, int startIndex)
		{
			int result = -1;
			int num = 0;
			for (int i = startIndex; i < src.Length; i++)
			{
				if (src[i] == find[num])
				{
					if (num == find.Length - 1)
					{
						result = i - num;
						break;
					}
					num++;
				}
				else
				{
					num = 0;
				}
			}
			return result;
		}

		public static byte[] ReplaceBytes(byte[] src, byte[] search, byte[] repl)
		{
			byte[] array = src;
			int startIndex = 0;
			while (true)
			{
				bool flag = true;
				int num = FindBytes(src, search, startIndex);
				if (num < 0)
				{
					break;
				}
				startIndex = num + repl.Length;
				array = new byte[src.Length - search.Length + repl.Length];
				Buffer.BlockCopy(src, 0, array, 0, num);
				Buffer.BlockCopy(repl, 0, array, num, repl.Length);
				Buffer.BlockCopy(src, num + search.Length, array, num + repl.Length, src.Length - (num + search.Length));
				src = array;
			}
			return array;
		}

		public static List<BxProgramFile> GetProgramFiles(byte[] bytes)
		{
			List<BxProgramFile> list = new List<BxProgramFile>();
			int num = bytes.Length - 1;
			for (int num2 = bytes.Length - 5; num2 > 0; num2--)
			{
				if (bytes[num2] == 0 && bytes[num2 + 1] == 80)
				{
					byte[] source = bytes.SubArray(num2 + 2, 3);
					if (source.Count((byte n) => n >= 48 && n <= 57) == 3)
					{
						string name = Encoding.ASCII.GetString(bytes, num2 + 1, 4);
						byte[] fileBytes = bytes.SubArray(num2, num - num2 + 1);
						list.Add(new BxProgramFile(name, fileBytes));
						num = num2 - 1;
					}
				}
			}
			list.Reverse();
			return list;
		}

		public static byte[] Encode(Bitmap orig, int targetX)
		{
			return EncodeColorR(orig, targetX);
		}

		public static byte[] EncodeColorR(Bitmap orig, int targetX)
		{
			int num = targetX % 8;
			int num2 = orig.Width + num;
			num2 = (int)(8.0 * Math.Ceiling((double)num2 / 8.0));
			int height = orig.Height;
			Bitmap bitmap = new Bitmap(num2, height);
			Graphics.FromImage(bitmap).DrawImage(orig, num, 0);
			List<byte?> list = new List<byte?>();
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < num2; j += 8)
				{
					byte b = 0;
					for (int k = 0; k < 8; k++)
					{
						int num3 = bitmap.GetPixel(j + k, i).ToArgb();
						int num4 = (0xFF0000 & num3) >> 16;
						int num5 = (0xFF00 & num3) >> 8;
						bool flag = (num4 >= 127) | (num5 >= 127);
						b += (byte)(((!flag) ? 1u : 0u) << 7 - k);
					}
					list.Add(b);
				}
			}
			byte[] array = new byte[list.Count];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = list[j].Value;
			}
			return array;
		}

		public static byte[] EncodeColorRG(Bitmap orig, int targetX)
		{
			int num = targetX % 8;
			int num2 = orig.Width + num;
			num2 = (int)(8.0 * Math.Ceiling((double)num2 / 8.0));
			int height = orig.Height;
			Bitmap bitmap = new Bitmap(num2, height);
			Graphics.FromImage(bitmap).DrawImage(orig, num, 0);
			List<byte?> list = new List<byte?>();
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < num2; j += 8)
				{
					byte b = 0;
					byte b2 = 0;
					for (int k = 0; k < 8; k++)
					{
						int num3 = 0;
						int num4 = 0;
						if (j + k < num2)
						{
							int num5 = bitmap.GetPixel(j + k, i).ToArgb();
							num3 = (0xFF0000 & num5) >> 16;
							num4 = (0xFF00 & num5) >> 8;
						}
						b += (byte)(((num3 < 127) ? 1 : 0) << 7 - k);
						b2 += (byte)(((num4 < 127) ? 1 : 0) << 7 - k);
					}
					list.Add(Convert.ToByte(b));
					list.Add(Convert.ToByte(b2));
				}
			}
			byte[] array = new byte[list.Count];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = list[j].Value;
			}
			return array;
		}

		public static byte[] EncodeColor565(Bitmap orig)
		{
			byte[] array = new byte[orig.Width * 2 * orig.Height];
			for (int i = 0; i < orig.Height; i++)
			{
				int j = 0;
				for (int width = orig.Width; j < width; j++)
				{
					Color pixel = orig.GetPixel(j, i);
					int num = 0;
					num |= (pixel.R & 0xF8) << 8;
					num |= (pixel.G & 0xFC) << 3;
					num |= (pixel.B & 0xF8) >> 3;
					int num2 = i * 2 * width + j * 2;
					array[num2 + 1] = (byte)((0xFF00 & num) >> 8);
					array[num2] = (byte)(0xFF & num);
				}
			}
			return array;
		}
	}
}
