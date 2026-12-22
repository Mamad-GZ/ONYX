using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Microsoft.Win32;
using ONYX.App.Models;
using ONYX.App.Services.Lighting;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class HardwareInfoService
{
	private const string Unknown = "نامشخص";

	private static readonly string[] JunkValues = new string[12]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqt(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqU(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqu(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqV(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cq(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqv(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqW(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqw(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqX(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqx(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqY()
	};

	public HardwareInfo Collect()
	{
		HardwareInfo hardwareInfo = new HardwareInfo
		{
			CpuModel = GetCpuModel(),
			GpuModel = GetGpuModel(),
			WindowsVersion = GetWindowsVersion(),
			MachineName = SafeMachineName()
		};
		FillMotherboard(hardwareInfo);
		FillBios(hardwareInfo);
		FillMemory(hardwareInfo);
		FillStorage(hardwareInfo);
		hardwareInfo.MotherboardSummary = BuildMotherboardSummary(hardwareInfo);
		hardwareInfo.BiosSummary = BuildBiosSummary(hardwareInfo);
		hardwareInfo.RamSummary = BuildRamSummary(hardwareInfo);
		hardwareInfo.StorageSummary = BuildStorageSummary(hardwareInfo);
		return hardwareInfo;
	}

	public string ToJson(HardwareInfo hw)
	{
		try
		{
			return JsonSerializer.Serialize(hw, new JsonSerializerOptions
			{
				WriteIndented = false
			});
		}
		catch
		{
			return string.Empty;
		}
	}

	public DeviceFingerprintPayload CollectFingerprint()
	{
		string smbiosUuid = string.Empty;
		string systemSerial = string.Empty;
		string baseboardSerial = string.Empty;
		string text = string.Empty;
		try
		{
			using IEnumerator<ManagementBaseObject> enumerator = Query(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQh()).GetEnumerator();
			if (enumerator.MoveNext())
			{
				ManagementBaseObject current = enumerator.Current;
				smbiosUuid = (current[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQI()]?.ToString() ?? string.Empty).Trim();
				systemSerial = (current[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQi()]?.ToString() ?? string.Empty).Trim();
			}
		}
		catch
		{
		}
		try
		{
			using IEnumerator<ManagementBaseObject> enumerator2 = Query(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQJ()).GetEnumerator();
			if (enumerator2.MoveNext())
			{
				baseboardSerial = (enumerator2.Current[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQj()]?.ToString() ?? string.Empty).Trim();
			}
		}
		catch
		{
		}
		try
		{
			foreach (ManagementBaseObject item in Query(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQK()))
			{
				text = (item[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQk()]?.ToString() ?? string.Empty).Trim();
				if (text.Length > 0)
				{
					break;
				}
			}
		}
		catch
		{
		}
		return new DeviceFingerprintPayload(1, smbiosUuid, systemSerial, baseboardSerial, text, CollectDiskSerials(), CollectPhysicalMacAddresses());
	}

	private List<string> CollectDiskSerials()
	{
		List<string> list = new List<string>();
		try
		{
			foreach (ManagementBaseObject item in Query(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQl()))
			{
				string text = (item[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQj()]?.ToString() ?? string.Empty).Trim();
				if (text.Length > 0 && !list.Contains<string>(text, StringComparer.OrdinalIgnoreCase))
				{
					list.Add(text);
				}
			}
		}
		catch
		{
		}
		if (list.Count == 0)
		{
			try
			{
				foreach (ManagementBaseObject item2 in Query(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQM()))
				{
					string text2 = (item2[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQj()]?.ToString() ?? string.Empty).Trim();
					if (text2.Length > 0 && !list.Contains<string>(text2, StringComparer.OrdinalIgnoreCase))
					{
						list.Add(text2);
					}
				}
			}
			catch
			{
			}
		}
		return list;
	}

	private List<string> CollectPhysicalMacAddresses()
	{
		List<string> list = new List<string>();
		try
		{
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			foreach (NetworkInterface networkInterface in allNetworkInterfaces)
			{
				try
				{
					NetworkInterfaceType networkInterfaceType = networkInterface.NetworkInterfaceType;
					if ((networkInterfaceType != NetworkInterfaceType.Ethernet && networkInterfaceType != NetworkInterfaceType.Wireless80211) || IsVirtualAdapter(networkInterface.Description) || IsVirtualAdapter(networkInterface.Name))
					{
						continue;
					}
					byte[] addressBytes = networkInterface.GetPhysicalAddress().GetAddressBytes();
					if (addressBytes.Length != 0)
					{
						string text = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU(), addressBytes.Select((byte b) => b.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt(), CultureInfo.InvariantCulture)));
						if (!list.Contains<string>(text, StringComparer.OrdinalIgnoreCase))
						{
							list.Add(text);
						}
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private static string Clean(string? value)
	{
		string text = (value ?? string.Empty).Trim();
		if (text.Length == 0)
		{
			return string.Empty;
		}
		string[] junkValues = JunkValues;
		foreach (string b in junkValues)
		{
			if (string.Equals(text, b, StringComparison.OrdinalIgnoreCase))
			{
				return string.Empty;
			}
		}
		return text;
	}

	private static string SafeMachineName()
	{
		try
		{
			return Environment.MachineName;
		}
		catch
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGM();
		}
	}

	private static IEnumerable<ManagementBaseObject> Query(string wql, string? scope = null)
	{
		ManagementObjectSearcher managementObjectSearcher = ((scope == null) ? new ManagementObjectSearcher(wql) : new ManagementObjectSearcher(new ManagementScope(scope), new ObjectQuery(wql)));
		using (managementObjectSearcher)
		{
			using ManagementObjectCollection results = managementObjectSearcher.Get();
			foreach (ManagementBaseObject item in results)
			{
				yield return item;
			}
		}
	}

	private static string GetCpuModel()
	{
		try
		{
			foreach (ManagementBaseObject item in Query(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQm()))
			{
				string text = Clean(item[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfX()]?.ToString());
				if (text.Length > 0)
				{
					return text;
				}
			}
		}
		catch
		{
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGM();
	}

	private static string GetGpuModel()
	{
		try
		{
			List<string> list = new List<string>();
			foreach (ManagementBaseObject item in Query(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQN()))
			{
				string text = Clean(item[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfX()]?.ToString());
				if (text.Length != 0 && !IsVirtualAdapter(text) && !list.Contains<string>(text, StringComparer.OrdinalIgnoreCase))
				{
					list.Add(text);
				}
			}
			if (list.Count > 0)
			{
				return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), list);
			}
		}
		catch
		{
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGM();
	}

	private static bool IsVirtualAdapter(string name)
	{
		string[] array = new string[8]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQn(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQO(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQo(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQP(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQp(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQQ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQq(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQR()
		};
		foreach (string value in array)
		{
			if (name.Contains(value, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static string GetWindowsVersion()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Da());
			if (registryKey == null)
			{
				return FallbackWindowsVersion();
			}
			string text = registryKey.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQr())?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQS();
			string value = registryKey.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DF())?.ToString() ?? string.Empty;
			string text2 = registryKey.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQs())?.ToString() ?? string.Empty;
			if (int.TryParse(text2, out var result) && result >= 22000)
			{
				text = text.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQt());
			}
			StringBuilder stringBuilder = new StringBuilder(text);
			if (!string.IsNullOrWhiteSpace(value))
			{
				stringBuilder.Append(' ').Append(value);
			}
			if (!string.IsNullOrWhiteSpace(text2))
			{
				stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQU()).Append(text2).Append(')');
			}
			return stringBuilder.ToString().Trim();
		}
		catch
		{
			return FallbackWindowsVersion();
		}
	}

	private static string FallbackWindowsVersion()
	{
		try
		{
			return Environment.OSVersion.VersionString;
		}
		catch
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGM();
		}
	}

	private void FillMotherboard(HardwareInfo hw)
	{
		try
		{
			using IEnumerator<ManagementBaseObject> enumerator = Query(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQu()).GetEnumerator();
			if (enumerator.MoveNext())
			{
				ManagementBaseObject current = enumerator.Current;
				hw.MotherboardManufacturer = Clean(current[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQV()]?.ToString());
				hw.MotherboardProduct = Clean(current[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQv()]?.ToString());
				hw.MotherboardVersion = Clean(current[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQW()]?.ToString());
			}
		}
		catch
		{
		}
	}

	private static string BuildMotherboardSummary(HardwareInfo hw)
	{
		List<string> list = new List<string>();
		if (hw.MotherboardManufacturer.Length > 0)
		{
			list.Add(hw.MotherboardManufacturer);
		}
		if (hw.MotherboardProduct.Length > 0)
		{
			list.Add(hw.MotherboardProduct);
		}
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list).Trim();
	}

	private void FillBios(HardwareInfo hw)
	{
		try
		{
			using IEnumerator<ManagementBaseObject> enumerator = Query(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQw()).GetEnumerator();
			if (enumerator.MoveNext())
			{
				ManagementBaseObject current = enumerator.Current;
				hw.BiosVendor = Clean(current[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQV()]?.ToString());
				hw.BiosVersion = Clean(current[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQX()]?.ToString());
				if (hw.BiosVersion.Length == 0)
				{
					hw.BiosVersion = Clean(current[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQW()]?.ToString());
				}
				hw.BiosReleaseDate = ParseWmiDate(current[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQx()]?.ToString());
			}
		}
		catch
		{
		}
	}

	private static string ParseWmiDate(string? raw)
	{
		if (string.IsNullOrWhiteSpace(raw) || raw.Length < 8)
		{
			return string.Empty;
		}
		try
		{
			return ManagementDateTimeConverter.ToDateTime(raw).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUL(), CultureInfo.InvariantCulture);
		}
		catch
		{
			string text = new string(raw.Substring(0, 8).Where(char.IsDigit).ToArray());
			if (text.Length == 8)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
				defaultInterpolatedStringHandler.AppendFormatted(text.Substring(0, 4));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
				defaultInterpolatedStringHandler.AppendFormatted(text.Substring(4, 2));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
				defaultInterpolatedStringHandler.AppendFormatted(text.Substring(6, 2));
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			return string.Empty;
		}
	}

	private static string BuildBiosSummary(HardwareInfo hw)
	{
		if (hw.BiosVendor.Length == 0 && hw.BiosVersion.Length == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append((hw.BiosVendor.Length > 0) ? hw.BiosVendor : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQY());
		if (hw.BiosVersion.Length > 0)
		{
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQy()).Append(hw.BiosVersion);
		}
		return stringBuilder.ToString();
	}

	private void FillMemory(HardwareInfo hw)
	{
		try
		{
			foreach (ManagementBaseObject item2 in Query(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQZ()))
			{
				long num = ToLong(item2[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQz()]);
				if (num > 0)
				{
					MemoryModuleInfo item = new MemoryModuleInfo
					{
						CapacityBytes = num,
						CapacityText = FormatBinaryCapacity(num),
						SpeedMhz = (int)ToLong(item2[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqA()]),
						ConfiguredSpeedMhz = (int)ToLong(item2[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqa()]),
						Manufacturer = Clean(item2[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQV()]?.ToString()),
						PartNumber = Clean(item2[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqB()]?.ToString()),
						SlotLabel = Clean(item2[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqb()]?.ToString())
					};
					hw.MemoryModules.Add(item);
				}
			}
		}
		catch
		{
		}
	}

	private static string BuildRamSummary(HardwareInfo hw)
	{
		if (hw.MemoryModules.Count == 0)
		{
			return string.Empty;
		}
		long num = 0L;
		foreach (MemoryModuleInfo memoryModule in hw.MemoryModules)
		{
			num += memoryModule.CapacityBytes;
		}
		List<(string, int)> list = new List<(string, int)>();
		foreach (MemoryModuleInfo i in hw.MemoryModules)
		{
			int num2 = list.FindIndex(((string Cap, int Count) g) => g.Cap == i.CapacityText);
			if (num2 >= 0)
			{
				list[num2] = (i.CapacityText, list[num2].Item2 + 1);
			}
			else
			{
				list.Add((i.CapacityText, 1));
			}
		}
		string value = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dep(), list.ConvertAll(delegate((string Cap, int Count) g)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(g.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			defaultInterpolatedStringHandler.AppendFormatted(g.Cap);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(value).Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV()).Append(FormatBinaryCapacity(num))
			.Append(')');
		int num3 = 0;
		foreach (MemoryModuleInfo memoryModule2 in hw.MemoryModules)
		{
			int num4 = ((memoryModule2.ConfiguredSpeedMhz > 0) ? memoryModule2.ConfiguredSpeedMhz : memoryModule2.SpeedMhz);
			if (num4 > num3)
			{
				num3 = num4;
			}
		}
		if (num3 > 0)
		{
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg()).Append(num3).Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
		}
		return stringBuilder.ToString();
	}

	private void FillStorage(HardwareInfo hw)
	{
		if (RgbLog.Sink == null && !RgbHardwareGuard.SelftestRunning && !LogService.DivertToSelftestFile)
		{
			RgbLog.Sink = new RgbAppLogSink();
		}
		if (TryFillStorageFromPhysicalDisk(hw, out var result))
		{
			StorageSummary(hw, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqC(), result, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqc());
			return;
		}
		string result2 = FillStorageFromDiskDrive(hw);
		StorageSummary(hw, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqD(), result2, result);
	}

	private static void StorageSummary(HardwareInfo hw, string source, string result, string primary = "unused")
	{
		RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqd() + source + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqE() + result + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqe() + primary + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqF() + hw.StorageDisks.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqf() + hw.StorageDisks.Count((StorageDiskInfo d) => RgbStorageEvidence.IsS40G(d.Model)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqG());
	}

	private static void StorageCandidate(string model, ManagementBaseObject row, string firmwareProperty, string bus, string source)
	{
		if (RgbStorageEvidence.IsS40G(model))
		{
			string firmware = null;
			try
			{
				firmware = row[firmwareProperty]?.ToString();
			}
			catch
			{
			}
			string text = RgbStorageEvidence.Describe(model, firmware, bus, source);
			if (text != null)
			{
				RgbLog.Info(text);
			}
		}
	}

	private bool TryFillStorageFromPhysicalDisk(HardwareInfo hw, out string result)
	{
		result = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqg();
		try
		{
			bool flag = false;
			foreach (ManagementBaseObject item in Query(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQl()))
			{
				long num = ToLong(item[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqh()]);
				int media = (int)ToLong(item[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqI()]);
				int bus = (int)ToLong(item[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqi()]);
				StorageDiskInfo storageDiskInfo = new StorageDiskInfo
				{
					Model = Clean(item[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqJ()]?.ToString()),
					CapacityBytes = num,
					CapacityText = FormatDecimalCapacity(num),
					MediaType = ClassifyMedia(media, bus),
					Interface = BusTypeText(bus)
				};
				if (storageDiskInfo.Model.Length != 0 || storageDiskInfo.CapacityBytes != 0L)
				{
					hw.StorageDisks.Add(storageDiskInfo);
					StorageCandidate(storageDiskInfo.Model, item, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqj(), storageDiskInfo.Interface, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqK());
					flag = true;
				}
			}
			result = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJe());
			return flag;
		}
		catch
		{
			return false;
		}
	}

	private string FillStorageFromDiskDrive(HardwareInfo hw)
	{
		try
		{
			bool flag = false;
			foreach (ManagementBaseObject item in Query(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqk()))
			{
				string model = Clean(item[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqL()]?.ToString());
				long num = ToLong(item[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqh()]);
				string @interface = Clean(item[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dql()]?.ToString());
				StorageDiskInfo storageDiskInfo = new StorageDiskInfo
				{
					Model = model,
					CapacityBytes = num,
					CapacityText = FormatDecimalCapacity(num),
					MediaType = GuessMediaFromModel(model),
					Interface = @interface
				};
				if (storageDiskInfo.Model.Length != 0 || storageDiskInfo.CapacityBytes != 0L)
				{
					hw.StorageDisks.Add(storageDiskInfo);
					StorageCandidate(storageDiskInfo.Model, item, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqM(), storageDiskInfo.Interface, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqm());
					flag = true;
				}
			}
			return flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJe();
		}
		catch
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqg();
		}
	}

	private static string ClassifyMedia(int media, int bus)
	{
		bool flag = bus == 17;
		bool flag2 = media == 4;
		bool flag3 = media == 3;
		if (flag && flag2)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqN();
		}
		if (flag)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqn();
		}
		if (flag2)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqO();
		}
		if (flag3)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqo();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE();
	}

	private static string GuessMediaFromModel(string model)
	{
		if (model.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqn(), StringComparison.OrdinalIgnoreCase))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqn();
		}
		if (model.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqO(), StringComparison.OrdinalIgnoreCase))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqO();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE();
	}

	private static string BusTypeText(int bus)
	{
		return bus switch
		{
			1 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqP(), 
			3 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqp(), 
			7 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqQ(), 
			8 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqq(), 
			10 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqR(), 
			11 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqr(), 
			17 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqn(), 
			_ => string.Empty, 
		};
	}

	private static string BuildStorageSummary(HardwareInfo hw)
	{
		if (hw.StorageDisks.Count == 0)
		{
			return string.Empty;
		}
		List<string> list = new List<string>();
		int num = 1;
		foreach (StorageDiskInfo storageDisk in hw.StorageDisks)
		{
			string text = ((storageDisk.Model.Length > 0) ? storageDisk.Model : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqS());
			if (storageDisk.CapacityText.Length > 0 && !text.Contains(storageDisk.CapacityText, StringComparison.OrdinalIgnoreCase))
			{
				text = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + storageDisk.CapacityText;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 3);
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRD());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZh());
			defaultInterpolatedStringHandler.AppendFormatted(storageDisk.MediaType);
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			num++;
		}
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ(), list);
	}

	private static long ToLong(object? value)
	{
		if (value == null)
		{
			return 0L;
		}
		try
		{
			return Convert.ToInt64(value, CultureInfo.InvariantCulture);
		}
		catch
		{
			long result;
			return long.TryParse(value.ToString(), out result) ? result : 0;
		}
	}

	private static string FormatBinaryCapacity(long bytes)
	{
		if (bytes <= 0)
		{
			return string.Empty;
		}
		double num = (double)bytes / 1024.0 / 1024.0 / 1024.0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (num >= 1024.0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
			defaultInterpolatedStringHandler.AppendFormatted(Math.Round(num / 1024.0));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqs());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
		defaultInterpolatedStringHandler.AppendFormatted(Math.Round(num));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqT());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static string FormatDecimalCapacity(long bytes)
	{
		if (bytes <= 0)
		{
			return string.Empty;
		}
		double num = (double)bytes / 1000000000.0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (num >= 1000.0)
		{
			double num2 = Math.Round(num / 1000.0 * 2.0) / 2.0;
			if (num2 != Math.Floor(num2))
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
				defaultInterpolatedStringHandler.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqs());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
			defaultInterpolatedStringHandler.AppendFormatted((int)num2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqs());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
		defaultInterpolatedStringHandler.AppendFormatted(Math.Round(num));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqT());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}
}
