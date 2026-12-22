using System;
using System.Collections.Generic;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Shared;

internal static class RtssIni
{
	public static string? Get(string ini, string section, string key)
	{
		bool flag = false;
		string[] array = ini.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].TrimEnd('\r').Trim();
			if (text.StartsWith('['))
			{
				flag = text.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cx() + section + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY(), StringComparison.OrdinalIgnoreCase);
			}
			else if (flag)
			{
				int num = text.IndexOf('=');
				if (num > 0 && text.Substring(0, num).Trim().Equals(key, StringComparison.OrdinalIgnoreCase))
				{
					string text2 = text;
					int num2 = num + 1;
					return text2.Substring(num2, text2.Length - num2).Trim();
				}
			}
		}
		return null;
	}

	public static string Set(string ini, string section, string key, string value)
	{
		string text = (ini.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cy()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ());
		List<string> list = ini.Split('\n').ToList();
		int num = -1;
		int num2 = list.Count;
		for (int i = 0; i < list.Count; i++)
		{
			string text2 = list[i].TrimEnd('\r').Trim();
			if (text2.StartsWith('['))
			{
				if (num >= 0)
				{
					num2 = i;
					break;
				}
				if (text2.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cx() + section + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY(), StringComparison.OrdinalIgnoreCase))
				{
					num = i;
				}
			}
		}
		if (num < 0)
		{
			string text3 = ((ini.Length == 0 || ini.EndsWith('\n')) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : text);
			return ini + text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cx() + section + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY() + text + key + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz() + value + text;
		}
		for (int j = num + 1; j < num2; j++)
		{
			bool flag = list[j].EndsWith('\r');
			string text4 = list[j].TrimEnd('\r');
			int num3 = text4.IndexOf('=');
			if (num3 > 0 && text4.Substring(0, num3).Trim().Equals(key, StringComparison.OrdinalIgnoreCase))
			{
				string text5 = text4;
				int num4 = num3 + 1;
				if (text5.Substring(num4, text5.Length - num4).Trim() == value)
				{
					return ini;
				}
				list[j] = text4.Substring(0, num3 + 1) + value + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				return string.Join('\n', list);
			}
		}
		list.Insert(num + 1, key + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz() + value + ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cy()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		return string.Join('\n', list);
	}
}
