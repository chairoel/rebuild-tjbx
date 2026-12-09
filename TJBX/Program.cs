using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Threading;

namespace TJBX
{
	internal class Program
	{
		public class BTMessage
		{
			private Color _color;

			private string _text;

			public Color Color
			{
				get
				{
					return _color;
				}
				set
				{
					_color = value;
				}
			}

			public string Text
			{
				get
				{
					return _text;
				}
				set
				{
					_text = value;
				}
			}

			public BTMessage()
			{
				_color = Color.Yellow;
				_text = "";
			}
		}

		private static bool _continue;

		private static SerialPort _tjSerialPort;

		private static Dictionary<int, BxScreen> _screens;

		public static void Main()
		{
			Console.WriteLine("TJBX 20170429.");
			StringComparer ordinalIgnoreCase = StringComparer.OrdinalIgnoreCase;
			Thread thread = new Thread(Read);
			_tjSerialPort = new SerialPort();
			_tjSerialPort.NewLine = "%";
			_tjSerialPort.PortName = Configuration.BTPort;
			_tjSerialPort.BaudRate = 2400;
			_tjSerialPort.ReadTimeout = 500;
			_tjSerialPort.WriteTimeout = 500;
			_screens = Configuration.GetScreens();
			_tjSerialPort.Open();
			_continue = true;
			thread.Start();
			while (_continue)
			{
				string y = Console.ReadLine();
				if (ordinalIgnoreCase.Equals("q", y))
				{
					_continue = false;
				}
			}
			thread.Join();
			_tjSerialPort.Close();
			Console.WriteLine(string.Format("Port {0} Closed.", _tjSerialPort.PortName));
		}

		public static void Read()
		{
			while (_continue)
			{
				try
				{
					string text = _tjSerialPort.ReadLine();
					text = text.Trim();
					Console.WriteLine(text);
					string text2 = text.Substring(0, 4);
					text = text.TrimStart(text2.ToCharArray());
					List<BTMessage> list = new List<BTMessage>();
					int num = 0;
					while (num < text.Length)
					{
						Color color = Color.Yellow;
						switch (text[num])
						{
						case '~':
							color = Color.Yellow;
							break;
						case '{':
							color = Color.Red;
							break;
						case '}':
							color = Color.Green;
							break;
						}
						BTMessage bTMessage = new BTMessage();
						bTMessage.Color = color;
						if (++num >= text.Length)
						{
							break;
						}
						int num2 = text.IndexOfAny(new char[3] { '~', '{', '}' }, num);
						if (num2.Equals(-1))
						{
							bTMessage.Text = text.Substring(num);
							num = text.Length;
						}
						else
						{
							bTMessage.Text = text.Substring(num, num2 - num);
							num = num2;
						}
						list.Add(bTMessage);
					}
					if (list.Count == 0)
					{
						continue;
					}
					foreach (KeyValuePair<int, BxScreen> screen in _screens)
					{
						if (screen.Value.BTID == text2)
						{
							List<BxProgramFile> list2 = new List<BxProgramFile>();
							if (Enumerable.Count(list) == 1)
							{
								List<BxTextCaptionArea> list3 = new List<BxTextCaptionArea>();
								BxTextCaptionArea item = new BxTextCaptionArea(0, 0, screen.Value.Width, screen.Value.Height, screen.Value.ColorType, list[0].Color, screen.Value.FontSize, list[0].Text, 4, screen.Value.Speed);
								list3.Add(item);
								BxProgramFile item2 = BxProgramFile.GenerateBxProgramFile("P000", list3);
								list2.Add(item2);
							}
							else if (Enumerable.Count(list) == 2)
							{
								List<BxTextCaptionArea> list3 = new List<BxTextCaptionArea>();
								FontMetrics fontMetrics = new FontMetrics(new Font("Tahoma", screen.Value.FontSize, FontStyle.Regular));
								int num3 = fontMetrics.stringWidth(list[0].Text);
								int num4 = fontMetrics.stringWidth(list[1].Text);
								int num5 = 8 * Convert.ToInt32(Math.Ceiling((double)num3 / 8.0));
								BxTextCaptionArea item = new BxTextCaptionArea(0, 0, num5, screen.Value.Height, screen.Value.ColorType, list[0].Color, screen.Value.FontSize, list[0].Text, 1, screen.Value.Speed);
								BxTextCaptionArea item3 = new BxTextCaptionArea(num5, 0, screen.Value.Width - num5, screen.Value.Height, screen.Value.ColorType, list[1].Color, screen.Value.FontSize, list[1].Text, 4, screen.Value.Speed);
								list3.Add(item);
								list3.Add(item3);
								BxProgramFile item2 = BxProgramFile.GenerateBxProgramFile("P000", list3);
								list2.Add(item2);
							}
							screen.Value.Connect();
							try
							{
								screen.Value.WriteProgram(list2);
								Console.WriteLine(string.Format("Screen {0}: write program success.", screen.Key));
							}
							catch
							{
								Console.WriteLine(string.Format("Screen {0}: write program failed.", screen.Key));
							}
							screen.Value.Disconnect();
						}
					}
				}
				catch (TimeoutException)
				{
				}
			}
		}
	}
}
