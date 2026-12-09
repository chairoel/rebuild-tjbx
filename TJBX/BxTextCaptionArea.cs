using System;
using System.Collections.Generic;
using System.Drawing;

namespace TJBX
{
	public class BxTextCaptionArea
	{
		private byte[] data;

		public byte[] Data
		{
			get
			{
				return data;
			}
		}

		public BxTextCaptionArea(int x, int y, int width, int height, int colorType, Color fontColor, float fontSize, string text, int displayMode, int speed)
		{
			Font font = new Font("Tahoma", fontSize, FontStyle.Regular);
			text = text.Replace("\n", "").Replace("\r", "");
			FontMetrics fontMetrics = new FontMetrics(font);
			int num = fontMetrics.stringWidth(text);
			int num2 = (int)Math.Ceiling((double)num / (double)width);
			Bitmap bitmap = new Bitmap(width * num2, height);
			int num3 = y;
			num3 += (height - fontMetrics.Height) / 2;
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.FillRectangle(new SolidBrush(Color.Black), new Rectangle(0, 0, bitmap.Width, bitmap.Height));
				graphics.DrawString(text, font, new SolidBrush(fontColor), 0f, num3);
			}
			List<Bitmap> list = new List<Bitmap>();
			for (int i = 0; i < num2; i++)
			{
				Bitmap bitmap2 = new Bitmap(width, height);
				using (Graphics graphics = Graphics.FromImage(bitmap2))
				{
					graphics.DrawImage(bitmap, 0, 0, new Rectangle(width * i, 0, width, height), GraphicsUnit.Pixel);
				}
				list.Add(bitmap2);
			}
			FrameBuilder frameBuilder = new FrameBuilder();
			frameBuilder.AppendByte(0);
			frameBuilder.AppendInt(x, 2);
			frameBuilder.AppendInt(y, 2);
			frameBuilder.AppendInt(width, 2);
			frameBuilder.AppendInt(height, 2);
			frameBuilder.AppendByte(0);
			frameBuilder.AppendInt(num2, 2);
			for (int i = 0; i < num2; i++)
			{
				FrameBuilder frameBuilder2 = new FrameBuilder();
				frameBuilder2.AppendByte(0);
				frameBuilder2.AppendInt(displayMode, 1);
				frameBuilder2.AppendInt(0, 1);
				frameBuilder2.AppendInt(speed, 1);
				frameBuilder2.AppendInt(0, 2);
				frameBuilder2.AppendInt(1, 1);
				byte[] array = new byte[0];
				switch (colorType)
				{
				case 1:
					array = BxUtility.EncodeColorR(list[i], i * width);
					break;
				case 2:
					array = BxUtility.EncodeColorRG(list[i], i * width);
					break;
				case 3:
					array = BxUtility.EncodeColor565(list[i]);
					break;
				}
				frameBuilder2.AppendInt(array.Length, 2);
				byte[] bytes = new byte[4];
				frameBuilder2.AppendBytes(bytes);
				frameBuilder2.AppendBytes(array);
				frameBuilder.AppendInt(frameBuilder2.Buffer.Length, 4);
				frameBuilder.AppendBytes(frameBuilder2.Buffer);
			}
			data = frameBuilder.Buffer;
		}
	}
}
