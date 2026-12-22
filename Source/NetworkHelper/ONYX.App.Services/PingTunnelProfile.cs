using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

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
					goto IL_00a9;
				}
			}
			if (addressBytes[0] != 192 || addressBytes[1] != 168)
			{
				if (addressBytes[0] == 100)
				{
					b = addressBytes[1];
					return b < 64 || b > 127;
				}
				return true;
			}
		}
		goto IL_00a9;
		IL_00a9:
		return false;
	}

	public static string Canonical(string encoded, string host, int port)
	{
		bool flag = !PublicV4(host);
		if (!flag)
		{
			bool flag2 = ((port < 1 || port > 65535) ? true : false);
			flag = flag2;
		}
		bool flag3 = flag;
		if (!flag3)
		{
			int length = encoded.Length;
			bool flag2 = ((length < 100 || length > 100000) ? true : false);
			flag3 = flag2;
		}
		if (flag3)
		{
			throw new FormatException("invalid_profile");
		}
		string text = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(Convert.FromBase64String(encoded));
		if (text.Length > 65536 || text.Contains('\0'))
		{
			throw new FormatException("invalid_profile");
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string text2 = null;
		string text3 = null;
		StringBuilder stringBuilder = new StringBuilder();
		bool flag4 = false;
		bool flag5 = false;
		string[] array = text.Replace("\r", "").Split('\n');
		for (int length = 0; length < array.Length; length++)
		{
			string text4 = array[length].Trim();
			if (text2 != null)
			{
				if (text4 == "</" + text2 + ">")
				{
					dictionary.Add(text2, stringBuilder.ToString());
					text2 = null;
					stringBuilder.Clear();
					continue;
				}
				if (!Regex.IsMatch(text4, "^[A-Za-z0-9+/= #:_-]*$") || text4.Length > 256)
				{
					throw new FormatException("invalid_profile");
				}
				stringBuilder.AppendLine(text4);
				continue;
			}
			flag3 = text4.Length == 0;
			if (!flag3)
			{
				char c = text4[0];
				flag = ((c == '#' || c == ';') ? true : false);
				flag3 = flag;
			}
			if (flag3)
			{
				continue;
			}
			switch (text4)
			{
			case "<ca>":
			case "<cert>":
			case "<key>":
			case "<tls-crypt>":
				flag3 = true;
				break;
			default:
				flag3 = false;
				break;
			}
			if (flag3)
			{
				string text5 = text4;
				text2 = text5.Substring(1, text5.Length - 1 - 1);
				if (dictionary.ContainsKey(text2))
				{
					throw new FormatException("duplicate_material");
				}
				continue;
			}
			string[] array2 = text4.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
			if (array2[0] == "remote")
			{
				if (flag4 || array2.Length != 3 || array2[1] != host || array2[2] != port.ToString(CultureInfo.InvariantCulture))
				{
					throw new FormatException("endpoint_mismatch");
				}
				flag4 = true;
				continue;
			}
			if (array2[0] == "verify-x509-name")
			{
				if (text3 != null || array2.Length != 3 || array2[2] != "name" || !Regex.IsMatch(array2[1], "^[A-Za-z0-9][A-Za-z0-9._-]{0,127}$"))
				{
					throw new FormatException("invalid_peer");
				}
				text3 = array2[1];
				continue;
			}
			if (text4 == "remote-cert-tls server")
			{
				flag5 = true;
				continue;
			}
			switch (text4)
			{
			case "nobind":
			case "client":
			case "verb 2":
			case "verb 3":
			case "persist-key":
			case "persist-tun":
			case "auth SHA256":
			case "disable-dco":
			case "redirect-gateway def1":
			case "resolv-retry infinite":
			case "auth-nocache":
			case "tun-mtu 1280":
			case "dev tun":
			case "proto udp":
			case "proto udp4":
			case "mssfix 0":
			case "cipher AES-256-GCM":
			case "data-ciphers AES-256-GCM:AES-128-GCM:CHACHA20-POLY1305":
			case "data-ciphers AES-256-GCM:AES-128-GCM":
			case "block-outside-dns":
			case "explicit-exit-notify 1":
				flag3 = true;
				break;
			default:
				flag3 = false;
				break;
			}
			if (!flag3)
			{
				throw new FormatException("unsupported_profile_option");
			}
		}
		if (text2 != null || !flag4 || !flag5 || text3 == null || !new string[4] { "ca", "cert", "key", "tls-crypt" }.All(dictionary.ContainsKey))
		{
			throw new FormatException("incomplete_profile");
		}
		if (!dictionary["ca"].Contains("-----BEGIN CERTIFICATE-----") || !dictionary["cert"].Contains("-----BEGIN CERTIFICATE-----") || !dictionary["key"].Contains("PRIVATE KEY-----") || !dictionary["tls-crypt"].Contains("-----BEGIN OpenVPN Static key V1-----"))
		{
			throw new FormatException("invalid_material");
		}
		StringBuilder stringBuilder2 = new StringBuilder("client\ndev tun\nproto udp4\nnobind\npersist-key\npull-filter ignore persist-tun\nwindows-driver tap-windows6\nroute-delay 0 30\ndisable-dco\nscript-security 1\nauth-nocache\nremote-cert-tls server\ntls-version-min 1.2\ntun-mtu 1280\nmssfix 0\nverb 3\nconnect-timeout 15\nconnect-retry-max 2\nping 10\nping-restart 30\nexplicit-exit-notify 1\nredirect-gateway def1 ipv6\nifconfig-ipv6 fd15:53b6:dead::2/64 fd15:53b6:dead::1\nblock-ipv6\nblock-outside-dns\ndata-ciphers AES-256-GCM:AES-128-GCM:CHACHA20-POLY1305\n");
		stringBuilder2.Append("remote ").Append(host).Append(' ')
			.Append(port.ToString(CultureInfo.InvariantCulture))
			.Append('\n');
		stringBuilder2.Append("verify-x509-name ").Append(text3).Append(" name\n");
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			stringBuilder2.Append('<').Append(item.Key).Append(">\n")
				.Append(item.Value)
				.Append("</")
				.Append(item.Key)
				.Append(">\n");
		}
		return stringBuilder2.ToString();
	}
}
