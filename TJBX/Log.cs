using System;

namespace TJBX
{
	public static class Log
	{
		public static void Info(string msg)
		{
			Write(ConsoleColor.Cyan, msg);
		}

		public static void Ok(string msg)
		{
			Write(ConsoleColor.Green, msg);
		}

		public static void Fail(string msg)
		{
			Write(ConsoleColor.Red, msg);
		}

		public static void Warn(string msg)
		{
			Write(ConsoleColor.Yellow, msg);
		}

		public static void Data(string msg)
		{
			Write(ConsoleColor.DarkGray, msg);
		}

		public static void Text(string msg)
		{
			Console.WriteLine(msg);
		}

		private static void Write(ConsoleColor color, string msg)
		{
			ConsoleColor prev = Console.ForegroundColor;
			Console.ForegroundColor = color;
			Console.WriteLine(msg);
			Console.ForegroundColor = prev;
		}
	}
}
