using System.Drawing;

namespace TJBX
{
	public class FontMetrics
	{
		private Font font;

		private int height;

		public int Height
		{
			get
			{
				return height;
			}
		}

		public FontMetrics(Font font)
		{
			this.font = font;
			height = (int)Graphics.FromImage(new Bitmap(800, 32)).MeasureString("ABCDEFGHIJKLMNOPQRSTUVWXYZ", font).Height;
		}

		public int stringWidth(string str)
		{
			return (int)Graphics.FromImage(new Bitmap(800, 32)).MeasureString(str, font).Width;
		}
	}
}
