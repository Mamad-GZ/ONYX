using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Text;
using Microsoft.Win32;
using ONYX.NetworkHelper.Lighting.Transports;

namespace ONYX.HydroShift2LcdLab;

public static class InventoryScanner
{
	private static class Native
	{
		internal struct DeviceInfo
		{
			internal int Size;

			internal Guid ClassGuid;

			internal uint DevInst;

			internal nint Reserved;
		}

		internal struct InterfaceData
		{
			internal int Size;

			internal Guid ClassGuid;

			internal uint Flags;

			internal nint Reserved;
		}

		[DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern nint SetupDiGetClassDevsW(nint guid, string enumerator, nint parent, uint flags);

		[DllImport("setupapi.dll", CharSet = CharSet.Unicode, EntryPoint = "SetupDiGetClassDevsW", SetLastError = true)]
		internal static extern nint SetupDiGetClassDevsGuidW(ref Guid guid, string enumerator, nint parent, uint flags);

		[DllImport("setupapi.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool SetupDiEnumDeviceInfo(nint set, uint index, ref DeviceInfo info);

		[DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool SetupDiGetDeviceInstanceIdW(nint set, ref DeviceInfo info, StringBuilder text, int chars, out int required);

		[DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool SetupDiGetDeviceRegistryPropertyW(nint set, ref DeviceInfo info, uint property, out uint type, byte[] data, uint capacity, out uint required);

		[DllImport("setupapi.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool SetupDiEnumDeviceInterfaces(nint set, nint info, ref Guid guid, uint index, ref InterfaceData iface);

		[DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool SetupDiGetDeviceInterfaceDetailW(nint set, ref InterfaceData iface, nint detail, uint capacity, out uint required, ref DeviceInfo info);

		[DllImport("setupapi.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool SetupDiDestroyDeviceInfoList(nint set);

		[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
		internal static extern uint CM_Get_Device_Interface_List_SizeW(out uint chars, ref Guid guid, string instance, uint flags);

		[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
		internal static extern uint CM_Get_Device_Interface_ListW(ref Guid guid, string instance, [Out] char[] buffer, uint chars, uint flags);

		[DllImport("cfgmgr32.dll")]
		internal static extern uint CM_Get_Parent(out uint parent, uint child, uint flags);

		[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
		internal static extern uint CM_Get_Device_IDW(uint devInst, StringBuilder text, int chars, uint flags);
	}

	private const uint Present = 2u;

	private const uint AllClasses = 4u;

	private const uint DeviceInterface = 16u;

	private const int NoMoreItems = 259;

	private const int InsufficientBuffer = 122;

	private static readonly nint InvalidHandle = new IntPtr(-1);

	public static InventoryReport Scan()
	{
		InventoryReport inventoryReport = new InventoryReport();
		if (Environment.OSVersion.Platform != PlatformID.Win32NT)
		{
			inventoryReport.Warnings.Add("Windows PnP inventory is unavailable on this platform.");
			return inventoryReport;
		}
		ScanDevices(inventoryReport);
		ScanWriters(inventoryReport);
		HydroShift2HostInventory.ClassifyOwnInstallation(inventoryReport);
		return inventoryReport;
	}

	public static InventoryReport ScanDevicesOnly()
	{
		InventoryReport inventoryReport = new InventoryReport();
		if (Environment.OSVersion.Platform == PlatformID.Win32NT)
		{
			ScanDevices(inventoryReport);
		}
		return inventoryReport;
	}

	internal static InventoryReport ScanWritersForOpenTarget(CandidateDevice admitted)
	{
		if (admitted == null || admitted.Identity != "1CBE:A021" || admitted.DiagnosticOnly)
		{
			throw new ArgumentException("An admitted HydroShift II target is required.", "admitted");
		}
		InventoryReport inventoryReport = new InventoryReport();
		inventoryReport.Candidates.Add(admitted);
		if (Environment.OSVersion.Platform == PlatformID.Win32NT)
		{
			ScanWriters(inventoryReport);
		}
		HydroShift2HostInventory.ClassifyOwnInstallation(inventoryReport);
		return inventoryReport;
	}

	private static void ScanDevices(InventoryReport report)
	{
		nint num = Native.SetupDiGetClassDevsW(IntPtr.Zero, null, IntPtr.Zero, 6u);
		if (num == InvalidHandle)
		{
			report.Warnings.Add("Present PnP enumeration failed (native " + Marshal.GetLastWin32Error() + ").");
			return;
		}
		bool complete = true;
		Dictionary<string, CandidateDevice> dictionary = new Dictionary<string, CandidateDevice>(StringComparer.OrdinalIgnoreCase);
		try
		{
			for (uint num2 = 0u; num2 < 65536; num2++)
			{
				Native.DeviceInfo info = NewDeviceInfo();
				if (!Native.SetupDiEnumDeviceInfo(num, num2, ref info))
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					if (lastWin32Error != 259)
					{
						complete = false;
						report.Warnings.Add("PnP enumeration stopped unexpectedly (native " + lastWin32Error + ").");
					}
					break;
				}
				if (num2 == 65535)
				{
					complete = false;
					report.Warnings.Add("Present PnP enumeration reached its bounded device limit.");
				}
				string text = InstanceId(num, ref info);
				if (text == null)
				{
					complete = false;
				}
				else
				{
					if (!DeviceIdentity.TryParse(text, out var vendor, out var product, out var interfaceNumber) || (!DeviceIdentity.IsSupportedLcd(vendor, product) && !DeviceIdentity.IsDiagnosticDesktop(vendor, product)))
					{
						continue;
					}
					string text2 = PhysicalId(info.DevInst, text, vendor, product);
					if (text2 == null)
					{
						complete = false;
						report.Warnings.Add("Cannot establish the physical owner of a matching USB interface.");
						continue;
					}
					if (!dictionary.TryGetValue(text2, out var value))
					{
						value = new CandidateDevice
						{
							Selector = "usb-" + DeviceIdentity.Fingerprint(text2),
							Identity = vendor.ToString("X4") + ":" + product.ToString("X4"),
							DiagnosticOnly = DeviceIdentity.IsDiagnosticDesktop(vendor, product),
							PhysicalInstanceId = text2
						};
						dictionary.Add(text2, value);
					}
					PnpInterfaceRecord pnpInterfaceRecord = ReadNode(num, ref info, text, interfaceNumber, report, ref complete);
					value.Interfaces.Add(pnpInterfaceRecord);
					if (value.Description.Length == 0 || !interfaceNumber.HasValue)
					{
						value.Description = pnpInterfaceRecord.Description;
					}
					if (string.Equals(pnpInterfaceRecord.DriverService, "WinUSB", StringComparison.OrdinalIgnoreCase) && (!interfaceNumber.HasValue || interfaceNumber == 0))
					{
						value.DriverService = pnpInterfaceRecord.DriverService;
						value.DriverVersion = pnpInterfaceRecord.DriverVersion;
						value.DriverProvider = pnpInterfaceRecord.DriverProvider;
						value.DriverInf = pnpInterfaceRecord.DriverInf;
					}
					foreach (string registeredInterfaceGuid in pnpInterfaceRecord.RegisteredInterfaceGuids)
					{
						foreach (string path in InterfacePaths(new Guid(registeredInterfaceGuid), text, report, ref complete))
						{
							if (!pnpInterfaceRecord.PresentPathFingerprints.Contains(DeviceIdentity.Fingerprint(path)))
							{
								pnpInterfaceRecord.PresentPathFingerprints.Add(DeviceIdentity.Fingerprint(path));
							}
							if (!value.ResolvedPaths.Any((ResolvedInterface x) => string.Equals(x.Path, path, StringComparison.OrdinalIgnoreCase)))
							{
								value.ResolvedPaths.Add(new ResolvedInterface
								{
									Path = path,
									InstanceId = text,
									DriverService = pnpInterfaceRecord.DriverService,
									InterfaceNumber = interfaceNumber
								});
							}
						}
					}
				}
			}
		}
		finally
		{
			Native.SetupDiDestroyDeviceInfoList(num);
		}
		foreach (CandidateDevice value2 in dictionary.Values)
		{
			value2.EligibleWinUsbPathCount = Enumerable.Count(value2.ResolvedPaths, (ResolvedInterface x) => string.Equals(x.DriverService, "WinUSB", StringComparison.OrdinalIgnoreCase) && (!x.InterfaceNumber.HasValue || x.InterfaceNumber == 0));
			value2.CanOpenWinUsb = !value2.DiagnosticOnly && value2.EligibleWinUsbPathCount == 1;
			CandidateDevice candidateDevice = value2;
			string readiness;
			if (value2.DiagnosticOnly)
			{
				readiness = "Desktop-mode identity only; cannot be opened by this phase-one lab.";
			}
			else if (value2.EligibleWinUsbPathCount == 1)
			{
				readiness = "Unique installed WinUSB path; descriptors remain unverified until explicit hardware test.";
			}
			else
			{
				readiness = ((value2.EligibleWinUsbPathCount == 0) ? "No installed interface-0 WinUSB path. Do not replace drivers or switch modes." : "Ambiguous WinUSB interface paths; opening is blocked.");
			}
			candidateDevice.Readiness = readiness;
			if (value2.DriverService.Length == 0)
			{
				value2.DriverService = string.Join(", ", (from x in value2.Interfaces
					select x.DriverService into x
					where x.Length > 0
					select x).Distinct());
				value2.DriverVersion = string.Join(", ", (from x in value2.Interfaces
					select x.DriverVersion into x
					where x.Length > 0
					select x).Distinct());
			}
		}
		report.Candidates = (from x in dictionary.Values
			orderby x.Identity, x.Selector
			select x).ToList();
		report.DiscoveryComplete = complete;
	}

	private static PnpInterfaceRecord ReadNode(nint set, ref Native.DeviceInfo node, string instance, int? mi, InventoryReport report, ref bool complete)
	{
		PnpInterfaceRecord pnpInterfaceRecord = new PnpInterfaceRecord
		{
			InstanceFingerprint = DeviceIdentity.Fingerprint(instance),
			InterfaceNumber = mi,
			Description = (PropertyText(set, ref node, 12u) ?? PropertyText(set, ref node, 0u) ?? ""),
			DriverService = (PropertyText(set, ref node, 4u) ?? "")
		};
		try
		{
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Enum\\" + instance, writable: false))
			{
				if (registryKey == null)
				{
					complete = false;
					report.Warnings.Add("Present matching device registry metadata is unavailable.");
					return pnpInterfaceRecord;
				}
				if (!ReadGuids(registryKey, pnpInterfaceRecord.RegisteredInterfaceGuids))
				{
					complete = false;
					report.Warnings.Add("Registered interface GUID metadata exceeded its limit or contained invalid GUIDs.");
				}
				using RegistryKey registryKey2 = registryKey.OpenSubKey("Device Parameters", writable: false);
				if (registryKey2 != null && !ReadGuids(registryKey2, pnpInterfaceRecord.RegisteredInterfaceGuids))
				{
					complete = false;
					report.Warnings.Add("Device Parameters interface GUID metadata exceeded its limit or contained invalid GUIDs.");
				}
			}
			string text = PropertyText(set, ref node, 9u);
			if (!string.IsNullOrEmpty(text))
			{
				using RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Class\\" + text, writable: false);
				if (registryKey3 == null)
				{
					complete = false;
					report.Warnings.Add("Installed driver metadata is unavailable for a matching device.");
				}
				else
				{
					pnpInterfaceRecord.DriverVersion = RegistryText(registryKey3, "DriverVersion");
					pnpInterfaceRecord.DriverProvider = RegistryText(registryKey3, "ProviderName");
					pnpInterfaceRecord.DriverInf = RegistryText(registryKey3, "InfPath");
				}
			}
		}
		catch (Exception ex)
		{
			complete = false;
			report.Warnings.Add("Matching device registry metadata could not be read (" + ex.GetType().Name + ").");
		}
		return pnpInterfaceRecord;
	}

	private static bool ReadGuids(RegistryKey key, List<string> guids)
	{
		bool result = true;
		string[] array = new string[2] { "DeviceInterfaceGUIDs", "DeviceInterfaceGUID" };
		foreach (string name in array)
		{
			object value = key.GetValue(name, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
			if (value != null && !(value is string[]) && !(value is string))
			{
				result = false;
			}
			string[] obj = (value as string[]) ?? ((!(value is string text)) ? Array.Empty<string>() : new string[1] { text });
			if (obj.Length > 128)
			{
				result = false;
			}
			foreach (string item in obj.Take(128))
			{
				if (!Guid.TryParse(item, out var result2))
				{
					result = false;
				}
				else if (!guids.Contains(result2.ToString("B")))
				{
					guids.Add(result2.ToString("B"));
				}
			}
		}
		return result;
	}

	private static string RegistryText(RegistryKey key, string name)
	{
		if (key.GetValue(name, null, RegistryValueOptions.DoNotExpandEnvironmentNames) is string text)
		{
			return text.Substring(0, Math.Min(text.Length, 256));
		}
		return "";
	}

	private static List<string> InterfacePaths(Guid guid, string ownerInstance, InventoryReport report, ref bool complete)
	{
		List<string> list = new List<string>();
		uint num = Native.CM_Get_Device_Interface_List_SizeW(out var chars, ref guid, ownerInstance, 0u);
		if (num != 0 || chars > 65536)
		{
			complete = false;
			report.Warnings.Add("Registered interface-list sizing failed (CM " + num + ").");
			return list;
		}
		if (chars <= 1)
		{
			return list;
		}
		char[] array = new char[chars];
		num = Native.CM_Get_Device_Interface_ListW(ref guid, ownerInstance, array, chars, 0u);
		if (num != 0)
		{
			complete = false;
			report.Warnings.Add("Registered interface-list read failed (CM " + num + "); rescan after USB state settles.");
			return list;
		}
		HashSet<string> hashSet = new HashSet<string>(new string(array).Split(new char[1], StringSplitOptions.RemoveEmptyEntries), StringComparer.OrdinalIgnoreCase);
		nint num2 = Native.SetupDiGetClassDevsGuidW(ref guid, null, IntPtr.Zero, 18u);
		if (num2 == InvalidHandle)
		{
			complete = false;
			report.Warnings.Add("Registered interface-owner enumeration failed (native " + Marshal.GetLastWin32Error() + ").");
			return list;
		}
		try
		{
			for (uint num3 = 0u; num3 < 65536; num3++)
			{
				Native.InterfaceData iface = new Native.InterfaceData
				{
					Size = Marshal.SizeOf(typeof(Native.InterfaceData))
				};
				if (!Native.SetupDiEnumDeviceInterfaces(num2, IntPtr.Zero, ref guid, num3, ref iface))
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					if (lastWin32Error != 259)
					{
						complete = false;
						report.Warnings.Add("Interface enumeration stopped unexpectedly (native " + lastWin32Error + ").");
					}
					break;
				}
				if (num3 == 65535)
				{
					complete = false;
					report.Warnings.Add("Registered interface enumeration reached its bounded limit.");
				}
				Native.DeviceInfo info = NewDeviceInfo();
				Native.SetupDiGetDeviceInterfaceDetailW(num2, ref iface, IntPtr.Zero, 0u, out var required, ref info);
				if (required < 6 || required > 65536)
				{
					complete = false;
					continue;
				}
				nint num4 = Marshal.AllocHGlobal((int)required);
				try
				{
					Marshal.WriteInt32(num4, (IntPtr.Size == 8) ? 8 : 6);
					if (!Native.SetupDiGetDeviceInterfaceDetailW(num2, ref iface, num4, required, out required, ref info))
					{
						complete = false;
						continue;
					}
					string text = InstanceId(num2, ref info);
					if (text == null)
					{
						complete = false;
					}
					else if (string.Equals(text, ownerInstance, StringComparison.OrdinalIgnoreCase))
					{
						string text2 = Marshal.PtrToStringUni(IntPtr.Add(num4, 4));
						if (!string.IsNullOrEmpty(text2) && hashSet.Contains(text2) && DeviceIdentity.IsExactInterfacePath(text2, ownerInstance, guid))
						{
							list.Add(text2);
							continue;
						}
						complete = false;
						report.Warnings.Add("A registered interface did not match its exact PnP owner/path identity.");
					}
				}
				finally
				{
					Marshal.FreeHGlobal(num4);
				}
			}
		}
		finally
		{
			Native.SetupDiDestroyDeviceInfoList(num2);
		}
		return list;
	}

	private static string PhysicalId(uint devInst, string instance, ushort vendor, ushort product)
	{
		string text = instance;
		for (int i = 0; i < 16; i++)
		{
			if (DeviceIdentity.TryParse(text, out var vendor2, out var product2, out var interfaceNumber) && vendor2 == vendor && product2 == product && !interfaceNumber.HasValue)
			{
				return text;
			}
			if (Native.CM_Get_Parent(out devInst, devInst, 0u) != 0)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder(4096);
			if (Native.CM_Get_Device_IDW(devInst, stringBuilder, stringBuilder.Capacity, 0u) != 0)
			{
				return null;
			}
			text = stringBuilder.ToString();
		}
		return null;
	}

	private static Native.DeviceInfo NewDeviceInfo()
	{
		return new Native.DeviceInfo
		{
			Size = Marshal.SizeOf(typeof(Native.DeviceInfo))
		};
	}

	private static string InstanceId(nint set, ref Native.DeviceInfo node)
	{
		StringBuilder stringBuilder = new StringBuilder(4096);
		if (!Native.SetupDiGetDeviceInstanceIdW(set, ref node, stringBuilder, stringBuilder.Capacity, out var _))
		{
			return null;
		}
		return stringBuilder.ToString();
	}

	private static string PropertyText(nint set, ref Native.DeviceInfo node, uint property)
	{
		byte[] array = new byte[8192];
		if (!Native.SetupDiGetDeviceRegistryPropertyW(set, ref node, property, out var type, array, (uint)array.Length, out var required) || type != 1 || required < 2 || required > array.Length)
		{
			return null;
		}
		return Encoding.Unicode.GetString(array, 0, (int)required).TrimEnd('\0');
	}

	private static void ScanWriters(InventoryReport report)
	{
		bool conflictScanComplete = true;
		try
		{
			int id;
			using (Process process = Process.GetCurrentProcess())
			{
				id = process.Id;
			}
			Process[] processes = Process.GetProcesses();
			foreach (Process process2 in processes)
			{
				using (process2)
				{
					try
					{
						string processName = process2.ProcessName;
						if (process2.Id != id && !ServiceRecovery.IsOwnWatchdog(process2.Id) && DeviceIdentity.IsRelevantInventoryName(processName))
						{
							report.Processes.Add(ProcessIdentityReader.Read(processName, process2.Id, LcdTarget(report)));
						}
					}
					catch (InvalidOperationException)
					{
					}
					catch (Exception ex2)
					{
						conflictScanComplete = false;
						report.Warnings.Add("Process identity could not be read (" + ex2.GetType().Name + ").");
					}
				}
			}
		}
		catch (Exception ex3)
		{
			conflictScanComplete = false;
			report.Warnings.Add("Process enumeration failed (" + ex3.GetType().Name + ").");
		}
		try
		{
			ServiceController[] services = ServiceController.GetServices();
			foreach (ServiceController serviceController in services)
			{
				using (serviceController)
				{
					try
					{
						string serviceName = serviceController.ServiceName;
						string displayName = serviceController.DisplayName;
						bool flag = DeviceIdentity.IsConflictingWriter(serviceName) || DeviceIdentity.IsConflictingWriter(displayName);
						string text = "";
						using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + serviceName, writable: false))
						{
							if (registryKey == null)
							{
								conflictScanComplete = false;
								continue;
							}
							text = (registryKey.GetValue("ImagePath", null, RegistryValueOptions.DoNotExpandEnvironmentNames) as string) ?? "";
							if (text.Length > 32768)
							{
								conflictScanComplete = false;
								continue;
							}
							flag |= DeviceIdentity.IsConflictingWriter(text);
						}
						if (!flag && !DeviceIdentity.IsKnownMotherboardCoolingService(serviceName) && !DeviceIdentity.IsKnownMotherboardCoolingService(displayName))
						{
							continue;
						}
						ServiceControllerStatus status = serviceController.Status;
						ServiceRecord serviceRecord = new ServiceRecord
						{
							Name = serviceName,
							DisplayName = displayName,
							Status = status.ToString(),
							BlocksUpload = (flag && status != ServiceControllerStatus.Stopped)
						};
						if (!flag)
						{
							serviceRecord.ConflictReason = "not_lcd_writer";
						}
						if (status == ServiceControllerStatus.Stopped)
						{
							serviceRecord.ConflictReason = "service_stopped";
						}
						else if (OnyxHelperPolicy.IsExactHelperName(serviceName))
						{
							OnyxHelperVerification helperVerification = OnyxHelperPolicy.Evaluate(serviceName, ServiceExecutable(text), LcdTarget(report));
							serviceRecord.BinaryExeSha256 = helperVerification.ExeSha256;
							serviceRecord.BinaryPayloadSha256 = helperVerification.PayloadSha256;
							serviceRecord.ConflictReason = helperVerification.Reason;
							if (helperVerification.AllowsTarget)
							{
								serviceRecord.BlocksUpload = false;
							}
						}
						report.Services.Add(serviceRecord);
					}
					catch (Exception ex4)
					{
						conflictScanComplete = false;
						report.Warnings.Add("Service identity/status could not be read (" + ex4.GetType().Name + ").");
					}
				}
			}
		}
		catch (Exception ex5)
		{
			conflictScanComplete = false;
			report.Warnings.Add("Service enumeration failed (" + ex5.GetType().Name + ").");
		}
		report.ConflictScanComplete = conflictScanComplete;
	}

	private static string LcdTarget(InventoryReport report)
	{
		if (!report.Candidates.Any((CandidateDevice x) => !x.DiagnosticOnly && x.Identity == "1CBE:A021"))
		{
			return "";
		}
		return "1CBE:A021";
	}

	internal static string ServiceExecutable(string image)
	{
		string text = Environment.ExpandEnvironmentVariables(image ?? "").Trim();
		if (text.StartsWith("\"", StringComparison.Ordinal))
		{
			int num = text.IndexOf('"', 1);
			if (num < 0 || text.Substring(num + 1).Trim().Length != 0)
			{
				return "";
			}
			text = text.Substring(1, num - 1);
		}
		else if (text.Any(char.IsWhiteSpace))
		{
			return "";
		}
		if (!Path.IsPathRooted(text) || !text.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			return "";
		}
		return text;
	}
}
