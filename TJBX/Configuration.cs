using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml;

namespace TJBX
{
	public class Configuration
	{
		private static string _fileName;

		private static XmlDocument _doc;

		public static string BTPort
		{
			get
			{
				return _doc.SelectSingleNode("Configuration/BTPort").InnerText;
			}
		}

		public static string RTPort
		{
			get
			{
				return _doc.SelectSingleNode("Configuration/RTPort").InnerText;
			}
		}

		static Configuration()
		{
			_fileName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().GetName().CodeBase) + "\\TJBX.txt";
			_doc = new XmlDocument();
			_doc.PreserveWhitespace = true;
			try
			{
				_doc.Load(_fileName);
			}
			catch
			{
				Init();
			}
		}

		public static void Init()
		{
			_doc.LoadXml("<?xml version=\"1.0\" encoding=\"utf-8\"?> \n<Configuration> \n  <BTPort>VSP1</BTPort> \n  <RTPort>COM5</RTPort> \n  <Screens> \n    <Screen id=\"1\"> \n      <DeviceType>VQI=</DeviceType> \n      <ColorType>1</ColorType> \n      <Width>64</Width> \n      <Height>16</Height> \n      <FontSize>12</FontSize> \n      <Speed>2</Speed> \n      <BTID>$000</BTID> \n    </Screen> \n    <Screen id=\"2\"> \n      <DeviceType>VQI=</DeviceType> \n      <ColorType>1</ColorType> \n      <Width>64</Width> \n      <Height>16</Height> \n      <FontSize>12</FontSize> \n      <Speed>2</Speed> \n      <BTID>$000</BTID> \n    </Screen> \n    <Screen id=\"3\"> \n      <DeviceType>VQI=</DeviceType> \n      <ColorType>1</ColorType> \n      <Width>64</Width> \n      <Height>16</Height> \n      <FontSize>12</FontSize> \n      <Speed>2</Speed> \n      <BTID>$000</BTID> \n    </Screen> \n    <Screen id=\"4\"> \n      <DeviceType>VQI=</DeviceType> \n      <ColorType>1</ColorType> \n      <Width>64</Width> \n      <Height>16</Height> \n      <FontSize>12</FontSize> \n      <Speed>2</Speed> \n      <BTID>$000</BTID> \n    </Screen> \n  </Screens> \n</Configuration>");
			_doc.Save(_fileName);
		}

		public static Dictionary<int, BxScreen> GetScreens()
		{
			Dictionary<int, BxScreen> dictionary = new Dictionary<int, BxScreen>();
			for (int i = 1; i <= 4; i++)
			{
				BxScreen screen = GetScreen(i);
				dictionary.Add(i, screen);
			}
			return dictionary;
		}

		public static BxScreen GetScreen(int id)
		{
			XmlNode xmlNode = _doc.SelectSingleNode("Configuration/Screens/Screen[@id='" + id + "']");
			BxScreen bxScreen = new BxScreen(RTPort);
			bxScreen.DeviceType = Convert.FromBase64String(xmlNode.SelectSingleNode("DeviceType").InnerText);
			bxScreen.ColorType = int.Parse(xmlNode.SelectSingleNode("ColorType").InnerText);
			bxScreen.Width = int.Parse(xmlNode.SelectSingleNode("Width").InnerText);
			bxScreen.Height = int.Parse(xmlNode.SelectSingleNode("Height").InnerText);
			bxScreen.FontSize = float.Parse(xmlNode.SelectSingleNode("FontSize").InnerText);
			bxScreen.Speed = int.Parse(xmlNode.SelectSingleNode("Speed").InnerText);
			bxScreen.BTID = xmlNode.SelectSingleNode("BTID").InnerText;
			FrameBuilder frameBuilder = new FrameBuilder();
			frameBuilder.AppendInt(id, 2);
			bxScreen.ControllerAddress = frameBuilder.Buffer;
			return bxScreen;
		}
	}
}
