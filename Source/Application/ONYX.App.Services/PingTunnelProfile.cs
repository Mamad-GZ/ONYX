using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class PingTunnelProfile
{
	public static bool PublicV4(string host)
	{
		if (!IPAddress.TryParse(host, out IPAddress address) || address.AddressFamily != AddressFamily.InterNetwork || address.ToString() != host)
		{
			return false;
		}
		byte[] addressBytes = address.GetAddressBytes();
		byte b = addressBytes[0];
		if (b > 0 && b < 224 && addressBytes[0] != 10 && addressBytes[0] != 127 && (addressBytes[0] != 169 || addressBytes[1] != 254))
		{
			if (addressBytes[0] == 172)
			{
				b = addressBytes[1];
				if (b >= 16 && b <= 31)
				{
					goto IL_00a2;
				}
			}
			if (addressBytes[0] != 192 || addressBytes[1] != 168)
			{
				if (addressBytes[0] == 100)
				{
					b = addressBytes[1];
					if (b >= 64)
					{
						return b > 127;
					}
					return true;
				}
				return true;
			}
		}
		goto IL_00a2;
		IL_00a2:
		return false;
	}

	public static string Canonical(string encoded, string host, int port)
	{
		bool flag = !PublicV4(host);
		if (!flag)
		{
			flag = ((port < 1 || port > 65535) ? true : false);
		}
		bool flag2 = flag;
		if (!flag2)
		{
			int length = encoded.Length;
			flag2 = ((length < 100 || length > 100000) ? true : false);
		}
		if (flag2)
		{
			throw new FormatException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eef());
		}
		string @string = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(Convert.FromBase64String(encoded));
		if (@string.Length > 65536 || @string.Contains('\0'))
		{
			throw new FormatException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eef());
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string text = null;
		string text2 = null;
		StringBuilder stringBuilder = new StringBuilder();
		bool flag3 = false;
		bool flag4 = false;
		string[] array = @string.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text3 = array[i].Trim();
			if (text != null)
			{
				if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeG() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QV())
				{
					dictionary.Add(text, stringBuilder.ToString());
					text = null;
					stringBuilder.Clear();
					continue;
				}
				if (!Regex.IsMatch(text3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eeg()) || text3.Length > 256)
				{
					throw new FormatException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eef());
				}
				stringBuilder.AppendLine(text3);
				continue;
			}
			flag2 = text3.Length == 0;
			if (!flag2)
			{
				char c = text3[0];
				flag = ((c == '#' || c == ';') ? true : false);
				flag2 = flag;
			}
			if (flag2)
			{
				continue;
			}
			if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeH() || text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eeh() || text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeI() || ((text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eei()) ? true : false))
			{
				string text4 = text3;
				text = text4.Substring(1, text4.Length - 1 - 1);
				if (dictionary.ContainsKey(text))
				{
					throw new FormatException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeJ());
				}
				continue;
			}
			string[] array2 = text3.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
			if (array2[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eej())
			{
				if (flag3 || array2.Length != 3 || array2[1] != host || array2[2] != port.ToString(CultureInfo.InvariantCulture))
				{
					throw new FormatException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeK());
				}
				flag3 = true;
				continue;
			}
			if (array2[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eek())
			{
				if (text2 != null || array2.Length != 3 || array2[2] != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw() || !Regex.IsMatch(array2[1], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeL()))
				{
					throw new FormatException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eel());
				}
				text2 = array2[1];
				continue;
			}
			if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeM())
			{
				flag4 = true;
				continue;
			}
			if (text3 != null)
			{
				switch (text3.Length)
				{
				case 6:
				{
					char c4 = text3[5];
					if ((uint)c4 <= 51u)
					{
						if (c4 != '2')
						{
							if (c4 != '3' || !(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeN()))
							{
								break;
							}
						}
						else if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Een()))
						{
							break;
						}
					}
					else if (c4 != 'd')
					{
						if (c4 != 't' || !(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKT()))
						{
							break;
						}
					}
					else if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eem()))
					{
						break;
					}
					goto IL_053c;
				}
				case 11:
				{
					char c3 = text3[8];
					if ((uint)c3 <= 100u)
					{
						if (c3 != '2')
						{
							if (c3 != 'd' || !(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eeq()))
							{
								break;
							}
						}
						else if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeR()))
						{
							break;
						}
					}
					else if (c3 != 'k')
					{
						if (c3 != 't' || !(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeQ()))
						{
							break;
						}
					}
					else if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eep()))
					{
						break;
					}
					goto IL_053c;
				}
				case 21:
				{
					char c5 = text3[2];
					if (c5 != 'd')
					{
						if (c5 != 's' || !(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eer()))
						{
							break;
						}
					}
					else if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeS()))
					{
						break;
					}
					goto IL_053c;
				}
				case 12:
				{
					char c2 = text3[0];
					if (c2 != 'a')
					{
						if (c2 != 't' || !(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ees()))
						{
							break;
						}
					}
					else if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeT()))
					{
						break;
					}
					goto IL_053c;
				}
				case 7:
					if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeO()))
					{
						break;
					}
					goto IL_053c;
				case 9:
					if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eeo()))
					{
						break;
					}
					goto IL_053c;
				case 10:
					if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeP()))
					{
						break;
					}
					goto IL_053c;
				case 8:
					if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eet()))
					{
						break;
					}
					goto IL_053c;
				case 18:
					if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeU()))
					{
						break;
					}
					goto IL_053c;
				case 54:
					if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eeu()))
					{
						break;
					}
					goto IL_053c;
				case 36:
					if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeV()))
					{
						break;
					}
					goto IL_053c;
				case 17:
					if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eev()))
					{
						break;
					}
					goto IL_053c;
				case 22:
					{
						if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeW()))
						{
							break;
						}
						goto IL_053c;
					}
					IL_053c:
					flag2 = true;
					goto IL_0542;
				}
			}
			flag2 = false;
			goto IL_0542;
			IL_0542:
			if (!flag2)
			{
				throw new FormatException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eew());
			}
		}
		if (text != null || !flag3 || !flag4 || text2 == null || !new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeX(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eex(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeY()
		}.All(dictionary.ContainsKey))
		{
			throw new FormatException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eey());
		}
		if (!dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeX()].Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeZ()) || !dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eex()].Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeZ()) || !dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKU()].Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eez()) || !dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeY()].Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFA()))
		{
			throw new FormatException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFa());
		}
		StringBuilder stringBuilder2 = new StringBuilder(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFB());
		stringBuilder2.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFb()).Append(host).Append(' ')
			.Append(port.ToString(CultureInfo.InvariantCulture))
			.Append('\n');
		stringBuilder2.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFC()).Append(text2).Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFc());
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			stringBuilder2.Append('<').Append(item.Key).Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFD())
				.Append(item.Value)
				.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeG())
				.Append(item.Key)
				.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFD());
		}
		return stringBuilder2.ToString();
	}
}
