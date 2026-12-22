using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed record PhysicalMachineIdentity(string Key, string DeviceUuid, string Source, bool HardwareBacked)
{
	internal sealed record Firmware(string SystemUuid, string BoardSerial, string SystemSerial)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GjI());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gji());
			builder.Append((object?)SystemUuid);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GjJ());
			builder.Append((object?)BoardSerial);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBI());
			builder.Append((object?)SystemSerial);
			return true;
		}
	}

	internal static PhysicalMachineIdentity Current => Cached.Value;

	private static readonly Lazy<PhysicalMachineIdentity> Cached = new Lazy<PhysicalMachineIdentity>(ReadCurrent);

	internal static PhysicalMachineIdentity FromSignals(string? systemUuid, string? boardSerial, string? systemSerial, IEnumerable<string> physicalMacs, string? machineGuid, string? machineName)
	{
		string text;
		string text2;
		if (Guid.TryParse(systemUuid, out var result) && ValidSerial(result.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtA())))
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDW() + result.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtA());
			if (ValidSerial(boardSerial))
			{
				text = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDw() + Normalize(boardSerial);
			}
			else if (ValidSerial(systemSerial))
			{
				text = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDX() + Normalize(systemSerial);
			}
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDx();
		}
		else if (ValidSerial(boardSerial))
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDY() + Normalize(boardSerial);
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDy();
		}
		else if (ValidSerial(systemSerial))
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDZ() + Normalize(systemSerial);
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu();
		}
		else
		{
			string text3 = (from x in physicalMacs.Select(NormalizeMac)
				where x.Length != 0
				select x).OrderBy<string, string>((string x) => x, StringComparer.Ordinal).FirstOrDefault();
			text2 = ((text3 == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDz());
			text = ((text3 != null) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edb() + text3) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eda() + Normalize(machineGuid) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdB() + Normalize(machineName)));
		}
		byte[] array = SHA256.HashData(Encoding.UTF8.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdC() + text));
		return new PhysicalMachineIdentity(Convert.ToHexString(array).ToLowerInvariant(), new Guid(array.AsSpan(0, 16)).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtA()), text2, text2 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdA());
	}

	internal static string Normalize(string? value)
	{
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), (value ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim().ToUpperInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
	}

	internal static bool ValidSerial(string? value)
	{
		string text = Normalize(value);
		if (text.Length < 3 || text.Length > 256)
		{
			return false;
		}
		bool flag;
		if (text != null)
		{
			switch (text.Length)
			{
			case 14:
			{
				char c5 = text[0];
				if (c5 != 'D')
				{
					if (c5 != 'N' || !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdD()))
					{
						break;
					}
				}
				else if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edc()))
				{
					break;
				}
				goto IL_01f9;
			}
			case 4:
			{
				char c4 = text[1];
				if (c4 != 'O')
				{
					if (c4 != 'U' || !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdG()))
					{
						break;
					}
				}
				else if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edf()))
				{
					break;
				}
				goto IL_01f9;
			}
			case 7:
			{
				char c3 = text[0];
				if (c3 != 'I')
				{
					if (c3 != 'U' || !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdI()))
					{
						break;
					}
				}
				else if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edh()))
				{
					break;
				}
				goto IL_01f9;
			}
			case 22:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edd()))
				{
					break;
				}
				goto IL_01f9;
			case 19:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdE()))
				{
					break;
				}
				goto IL_01f9;
			case 20:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ede()))
				{
					break;
				}
				goto IL_01f9;
			case 24:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdF()))
				{
					break;
				}
				goto IL_01f9;
			case 3:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edg()))
				{
					break;
				}
				goto IL_01f9;
			case 13:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdH()))
				{
					break;
				}
				goto IL_01f9;
			case 6:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edi()))
				{
					break;
				}
				goto IL_01f9;
			case 9:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdJ()))
				{
					break;
				}
				goto IL_01f9;
			case 10:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edj()))
				{
					break;
				}
				goto IL_01f9;
			case 36:
				{
					if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdK()))
					{
						break;
					}
					goto IL_01f9;
				}
				IL_01f9:
				flag = true;
				goto IL_01ff;
			}
		}
		flag = false;
		goto IL_01ff;
		IL_01ff:
		if (flag)
		{
			return false;
		}
		string text2 = text.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (text2.Length != 0 && !text2.All((char c2) => c2 == '0'))
		{
			return !text2.All((char c2) => c2 == 'F');
		}
		return false;
	}

	private static string NormalizeMac(string value)
	{
		string text = value.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim()
			.ToUpperInvariant();
		if (text.Length != 12 || !text.All(Uri.IsHexDigit) || !ValidSerial(text))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		if ((Convert.ToByte(text.Substring(0, 2), 16) & 3u) != 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return text;
	}

	private static PhysicalMachineIdentity ReadCurrent()
	{
		Firmware firmware = ReadFirmware();
		List<string> list = new List<string>();
		try
		{
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			foreach (NetworkInterface networkInterface in allNetworkInterfaces)
			{
				NetworkInterfaceType networkInterfaceType = networkInterface.NetworkInterfaceType;
				if (networkInterfaceType != NetworkInterfaceType.Ethernet && networkInterfaceType != NetworkInterfaceType.Wireless80211)
				{
					continue;
				}
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edk() + networkInterface.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdL());
				if (registryKey?.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edl()) is string text && text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdM(), StringComparison.OrdinalIgnoreCase))
				{
					list.Add(networkInterface.GetPhysicalAddress().ToString());
				}
			}
		}
		catch
		{
		}
		string machineGuid = null;
		try
		{
			using RegistryKey registryKey2 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
			using RegistryKey registryKey3 = registryKey2.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edm());
			machineGuid = registryKey3?.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdN()) as string;
		}
		catch
		{
		}
		return FromSignals(firmware.SystemUuid, firmware.BoardSerial, firmware.SystemSerial, list, machineGuid, Environment.MachineName);
	}

	private static Firmware ReadFirmware()
	{
		try
		{
			uint systemFirmwareTable = GetSystemFirmwareTable(1381190978u, 0u, null, 0u);
			if (systemFirmwareTable < 8 || systemFirmwareTable > 1048576)
			{
				return new Firmware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			byte[] array = new byte[systemFirmwareTable];
			return (GetSystemFirmwareTable(1381190978u, 0u, array, systemFirmwareTable) == systemFirmwareTable) ? ParseFirmware(array) : new Firmware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		catch
		{
			return new Firmware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	internal static Firmware ParseFirmware(ReadOnlySpan<byte> raw)
	{
		Firmware firmware = new Firmware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (raw.Length < 8)
		{
			return firmware;
		}
		uint num = BinaryPrimitives.ReadUInt32LittleEndian(raw.Slice(4, 4));
		if (num > raw.Length - 8)
		{
			return firmware;
		}
		ReadOnlySpan<byte> readOnlySpan = raw.Slice(8, (int)num);
		int num2 = 0;
		while (num2 + 4 <= readOnlySpan.Length)
		{
			byte b = readOnlySpan[num2];
			byte b2 = readOnlySpan[num2 + 1];
			if (b2 < 4 || b2 > readOnlySpan.Length - num2)
			{
				break;
			}
			int i;
			for (i = num2 + b2; i + 1 < readOnlySpan.Length && (readOnlySpan[i] != 0 || readOnlySpan[i + 1] != 0); i++)
			{
			}
			if (i + 1 >= readOnlySpan.Length)
			{
				break;
			}
			ReadOnlySpan<byte> strings = readOnlySpan.Slice(num2 + b2, i - num2 - b2);
			if (b == 1 && b2 >= 8)
			{
				string systemUuid = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				if (b2 >= 24)
				{
					byte[] array = readOnlySpan.Slice(num2 + 8, 16).ToArray();
					if (raw[1] < 2 || (raw[1] == 2 && raw[2] < 6))
					{
						Array.Reverse(array, 0, 4);
						Array.Reverse(array, 4, 2);
						Array.Reverse(array, 6, 2);
					}
					systemUuid = new Guid(array).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtA());
				}
				firmware = firmware with
				{
					SystemUuid = systemUuid,
					SystemSerial = StringAt(strings, readOnlySpan[num2 + 7])
				};
			}
			else if (b == 2 && b2 >= 8 && firmware.BoardSerial.Length == 0)
			{
				firmware = firmware with
				{
					BoardSerial = StringAt(strings, readOnlySpan[num2 + 7])
				};
			}
			if (b == 127)
			{
				break;
			}
			num2 = i + 2;
		}
		return firmware;
	}

	private static string StringAt(ReadOnlySpan<byte> strings, int index)
	{
		if (index == 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		int num = 0;
		int num2 = 1;
		while (num <= strings.Length)
		{
			int num3 = num;
			int num4 = strings.Slice(num3, strings.Length - num3).IndexOf<byte>(0);
			int num5 = ((num4 < 0) ? strings.Length : (num + num4));
			if (num2 == index)
			{
				return Encoding.ASCII.GetString(strings.Slice(num, Math.Min(num5 - num, 256))).Trim();
			}
			if (num4 < 0)
			{
				break;
			}
			num = num5 + 1;
			num2++;
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern uint GetSystemFirmwareTable(uint provider, uint tableId, [Out] byte[]? buffer, uint bufferSize);

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edn());
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.El());
		builder.Append((object?)Key);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdO());
		builder.Append((object?)DeviceUuid);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edo());
		builder.Append((object?)Source);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdP());
		builder.Append(HardwareBacked.ToString());
		return true;
	}

	[CompilerGenerated]
	private PhysicalMachineIdentity(PhysicalMachineIdentity original)
	{
		Key = original.Key;
		DeviceUuid = original.DeviceUuid;
		Source = original.Source;
		HardwareBacked = original.HardwareBacked;
	}
}
