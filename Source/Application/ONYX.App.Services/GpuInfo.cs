using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Management;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using Vortice.DXGI;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class GpuInfo
{
	public readonly record struct AdapterCandidate(string Description, uint VendorId, ulong DedicatedVideoMemory, ulong SharedSystemMemory, bool IsSoftware, uint DeviceId = 0u, uint SubsystemId = 0u, long Luid = 0L)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzj());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzK());
			builder.Append((object?)Description);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dy());
			builder.Append(VendorId.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzk());
			builder.Append(DedicatedVideoMemory.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzL());
			builder.Append(SharedSystemMemory.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzl());
			builder.Append(IsSoftware.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRy());
			builder.Append(DeviceId.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzM());
			builder.Append(SubsystemId.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzm());
			builder.Append(Luid.ToString());
			return true;
		}
	}

	internal readonly record struct WmiGpu(string Name, string Pnp, string Driver, int ErrorCode = 0)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzN());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBa());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dz());
			builder.Append((object?)Pnp);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsX());
			builder.Append((object?)Driver);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFL());
			builder.Append(ErrorCode.ToString());
			return true;
		}
	}

	internal readonly record struct WmiRead(IReadOnlyList<WmiGpu> List, bool Ok, string Error)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzn());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzO());
			builder.Append(List);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgc());
			builder.Append(Ok.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QM());
			builder.Append((object?)Error);
			return true;
		}
	}

	internal enum IdentityState
	{
		Known,
		Pending,
		None
	}

	internal readonly record struct Identity(GpuVendor Primary, string NameDriver, int Usable, IdentityState State, string Why, bool VendorDriverListed = false)
	{
		public bool Known => State == IdentityState.Known;

		public bool Held => State == IdentityState.Pending;

		public string Signature => NameDriver + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzo() + ((Usable > 1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FjN() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fjh());

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPB());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzP());
			builder.Append(Primary.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzp());
			builder.Append((object?)NameDriver);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzQ());
			builder.Append(Usable.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mn());
			builder.Append(State.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append((object?)Why);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzq());
			builder.Append(VendorDriverListed.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzR());
			builder.Append(Known.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzr());
			builder.Append(Held.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzS());
			builder.Append((object?)Signature);
			return true;
		}
	}

	private static readonly Lazy<IReadOnlyList<GpuVendor>> _vendors = new Lazy<IReadOnlyList<GpuVendor>>(DetectVendors);

	private static readonly Lazy<int> _primaryIndex = new Lazy<int>(() => PickPrimaryIndex(_adapters.Value));

	private static readonly Lazy<int> _usableAdapters = new Lazy<int>(() => CountUsable(_adapters.Value));

	private static readonly Lazy<GpuVendor> _primary = new Lazy<GpuVendor>(ResolvePrimary);

	private static readonly Lazy<IReadOnlyList<AdapterCandidate>> _adapters = new Lazy<IReadOnlyList<AdapterCandidate>>(SafeDxgiAdapters);

	private static volatile bool _dxgiFailed;

	private static readonly Lazy<float?> _primaryVramGb = new Lazy<float?>(ResolvePrimaryVramGb);

	private static readonly Lazy<WmiRead> _wmi = new Lazy<WmiRead>(delegate
	{
		WmiRead result2 = ReadWmi(null);
		if (!result2.Ok)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzw() + result2.Error + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzX());
		}
		return result2;
	});

	private const string WmiGpuQuery = "SELECT Name, PNPDeviceID, DriverVersion, ConfigManagerErrorCode FROM Win32_VideoController";

	private static readonly Lazy<Identity> _identity = new Lazy<Identity>(ResolveIdentity);

	private static readonly Lazy<IReadOnlyList<int>> _nvDeviceIds = new Lazy<IReadOnlyList<int>>(delegate
	{
		List<int> list = new List<int>();
		foreach (WmiGpu item in _wmi.Value.List)
		{
			string pnp = item.Pnp;
			int num = pnp.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfZ(), StringComparison.Ordinal);
			int num2 = pnp.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EI(), StringComparison.Ordinal);
			if (num >= 0 && num2 >= 0 && num2 + 8 <= pnp.Length && int.TryParse(pnp.Substring(num2 + 4, 4), NumberStyles.HexNumber, null, out var result) && !list.Contains(result))
			{
				list.Add(result);
			}
		}
		return list;
	});

	private const string GraphicsDriversKey = "SYSTEM\\CurrentControlSet\\Control\\GraphicsDrivers";

	public static IReadOnlyList<GpuVendor> Vendors => _vendors.Value;

	public static int PrimaryAdapterIndex => _primaryIndex.Value;

	public static string PrimaryDescription
	{
		get
		{
			IReadOnlyList<AdapterCandidate> value = _adapters.Value;
			int value2 = _primaryIndex.Value;
			if (value2 < 0 || value2 >= value.Count)
			{
				return string.Empty;
			}
			return value[value2].Description;
		}
	}

	public static string PrimaryPciId => PrimaryPciIdOf(_adapters.Value);

	internal static int PrimaryPciMatches => PrimaryPciMatchesOf(_adapters.Value);

	public static int UsableAdapterCount => _usableAdapters.Value;

	public static GpuVendor Primary => _primary.Value;

	public static float? PrimaryVramGb => _primaryVramGb.Value;

	public static bool HasNvidia => Vendors.Contains(GpuVendor.Nvidia);

	public static bool HasAmd => Vendors.Contains(GpuVendor.Amd);

	internal static string StoredSignatureHint { get; set; } = string.Empty;


	internal static Identity CurrentIdentity => _identity.Value;

	public static string PrimarySignature => CurrentIdentity.NameDriver;

	public static IReadOnlyList<int> NvidiaDeviceIds => _nvDeviceIds.Value;

	public static bool HagsSupported => ReadHagsMode().HasValue;

	public static bool IsLaptop
	{
		get
		{
			try
			{
				BatteryChargeStatus batteryChargeStatus = SystemInformation.PowerStatus.BatteryChargeStatus;
				return !batteryChargeStatus.HasFlag(BatteryChargeStatus.NoSystemBattery) && batteryChargeStatus != BatteryChargeStatus.Unknown;
			}
			catch
			{
				return false;
			}
		}
	}

	internal static GpuVendor PickPrimary(IReadOnlyList<AdapterCandidate> adapters)
	{
		int num = PickPrimaryIndex(adapters);
		if (num < 0)
		{
			return GpuVendor.Unknown;
		}
		return VendorFromId(adapters[num].VendorId);
	}

	internal static int PickPrimaryIndex(IReadOnlyList<AdapterCandidate> adapters)
	{
		int num = -1;
		for (int i = 0; i < adapters.Count; i++)
		{
			AdapterCandidate adapterCandidate = adapters[i];
			if (!adapterCandidate.IsSoftware && (uint)(VendorFromId(adapterCandidate.VendorId) - 1) <= 1u && adapterCandidate.DedicatedVideoMemory >= 536870912 && (num < 0 || adapterCandidate.DedicatedVideoMemory > adapters[num].DedicatedVideoMemory))
			{
				num = i;
			}
		}
		if (num >= 0)
		{
			return num;
		}
		for (int j = 0; j < adapters.Count; j++)
		{
			if ((uint)(VendorFromId(adapters[j].VendorId) - 1) <= 1u)
			{
				return j;
			}
		}
		if (adapters.Count <= 0)
		{
			return -1;
		}
		return 0;
	}

	internal static int PrimaryPciMatchesOf(IReadOnlyList<AdapterCandidate> adapters)
	{
		string key = PrimaryPciIdOf(adapters);
		if (key.Length == 0)
		{
			return 0;
		}
		HashSet<long> seenLuids = new HashSet<long>();
		return adapters.Count((AdapterCandidate a) => string.Equals(PciIdOf(a), key, StringComparison.OrdinalIgnoreCase) && (a.Luid == 0L || seenLuids.Add(a.Luid)));
	}

	internal static string FreshPrimaryPciIdForRecovery()
	{
		try
		{
			return PrimaryPciIdOf(DxgiAdapters());
		}
		catch
		{
			return string.Empty;
		}
	}

	internal static string PrimaryPciIdOf(IReadOnlyList<AdapterCandidate> adapters)
	{
		int num = PickPrimaryIndex(adapters);
		if (num < 0 || num >= adapters.Count)
		{
			return string.Empty;
		}
		return PciIdOf(adapters[num]);
	}

	internal static string PciIdOf(AdapterCandidate a)
	{
		if (a.IsSoftware || a.VendorId == 0 || a.DeviceId == 0 || a.SubsystemId == 0)
		{
			return string.Empty;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
		defaultInterpolatedStringHandler.AppendFormatted(a.VendorId & 0xFFFFu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EH());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		defaultInterpolatedStringHandler.AppendFormatted(a.DeviceId & 0xFFFFu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EH());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		defaultInterpolatedStringHandler.AppendFormatted(a.SubsystemId & 0xFFFFu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EH());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		defaultInterpolatedStringHandler.AppendFormatted(a.SubsystemId >> 16, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EH());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	internal static string ShortChip(string? name)
	{
		return Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace((name ?? string.Empty).Trim(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), RegexOptions.IgnoreCase), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), RegexOptions.IgnoreCase), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), RegexOptions.IgnoreCase), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), RegexOptions.IgnoreCase), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), RegexOptions.IgnoreCase), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), RegexOptions.IgnoreCase), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfn(), RegexOptions.IgnoreCase).Trim();
	}

	public static string DashboardName(string? wmiJoined)
	{
		return PickDashboardName(wmiJoined, _adapters.Value);
	}

	internal static string PickDashboardName(string? wmiJoined, IReadOnlyList<AdapterCandidate> adapters)
	{
		int num = PickPrimaryIndex(adapters);
		if (num >= 0 && !adapters[num].IsSoftware && !string.IsNullOrWhiteSpace(adapters[num].Description))
		{
			return adapters[num].Description.Trim();
		}
		if (string.IsNullOrWhiteSpace(wmiJoined))
		{
			return string.Empty;
		}
		string[] array = wmiJoined.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (array.Length == 0)
		{
			return wmiJoined.Trim();
		}
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (LooksDiscrete(text))
			{
				return text;
			}
		}
		return array[0];
	}

	internal static bool LooksDiscreteName(string name)
	{
		return LooksDiscrete(name);
	}

	private static bool LooksDiscrete(string name)
	{
		string text = name.ToLowerInvariant();
		if (text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfO()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfo()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfP()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfp()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfQ()))
		{
			return true;
		}
		if (!text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfq()) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dx()))
		{
			return false;
		}
		if (text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfR()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfr()))
		{
			return true;
		}
		if (!text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfS()))
		{
			return !Regex.IsMatch(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfs());
		}
		return false;
	}

	internal static string NormalizeAdapterName(string s)
	{
		if (string.IsNullOrWhiteSpace(s))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(s.Length);
		foreach (char c in s)
		{
			if (char.IsLetterOrDigit(c))
			{
				stringBuilder.Append(char.ToLowerInvariant(c));
			}
		}
		return stringBuilder.ToString().Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dft(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	internal static GpuVendor VendorOfId(uint id)
	{
		return VendorFromId(id);
	}

	internal static int CountUsable(IReadOnlyList<AdapterCandidate> adapters)
	{
		int num = 0;
		foreach (AdapterCandidate adapter in adapters)
		{
			if (!adapter.IsSoftware)
			{
				num++;
			}
		}
		return num;
	}

	private static GpuVendor VendorFromId(uint id)
	{
		switch (id)
		{
		case 4318u:
			return GpuVendor.Nvidia;
		case 4098u:
		case 4130u:
			return GpuVendor.Amd;
		case 32902u:
			return GpuVendor.Intel;
		default:
			return GpuVendor.Unknown;
		}
	}

	private static IReadOnlyList<AdapterCandidate> SafeDxgiAdapters()
	{
		try
		{
			return DxgiAdapters();
		}
		catch (Exception ex)
		{
			_dxgiFailed = true;
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfU() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return Array.Empty<AdapterCandidate>();
		}
	}

	private static float? ResolvePrimaryVramGb()
	{
		ulong num = 0uL;
		foreach (AdapterCandidate item in _adapters.Value)
		{
			if (!item.IsSoftware && item.DedicatedVideoMemory >= 536870912 && item.DedicatedVideoMemory > num)
			{
				num = item.DedicatedVideoMemory;
			}
		}
		if (num == 0L)
		{
			foreach (AdapterCandidate item2 in _adapters.Value)
			{
				if (!item2.IsSoftware && item2.DedicatedVideoMemory > num)
				{
					num = item2.DedicatedVideoMemory;
				}
			}
		}
		if (num == 0L)
		{
			return null;
		}
		return (float)num / 1.0737418E+09f;
	}

	private static GpuVendor ResolvePrimary()
	{
		try
		{
			IReadOnlyList<AdapterCandidate> value = _adapters.Value;
			if (value.Count > 0)
			{
				GpuVendor gpuVendor = PickPrimary(value);
				if (gpuVendor != 0)
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfu() + gpuVendor.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfV() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), value.Select(delegate(AdapterCandidate a)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 6);
						defaultInterpolatedStringHandler.AppendFormatted(a.Description);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzs());
						defaultInterpolatedStringHandler.AppendFormatted(a.VendorId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EH());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzT());
						defaultInterpolatedStringHandler.AppendFormatted(PciIdOf(a));
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzt());
						defaultInterpolatedStringHandler.AppendFormatted(a.DedicatedVideoMemory / 1048576);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUd());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzU());
						defaultInterpolatedStringHandler.AppendFormatted(a.SharedSystemMemory / 1048576);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUd());
						defaultInterpolatedStringHandler.AppendFormatted(a.IsSoftware ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzu() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
						return defaultInterpolatedStringHandler.ToStringAndClear();
					})));
					return gpuVendor;
				}
			}
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfU() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfv());
		}
		IReadOnlyList<GpuVendor> vendors = Vendors;
		foreach (GpuVendor item in vendors)
		{
			if ((uint)(item - 1) <= 1u)
			{
				return item;
			}
		}
		if (vendors.Count <= 0)
		{
			return GpuVendor.Unknown;
		}
		return vendors[0];
	}

	private static IReadOnlyList<AdapterCandidate> DxgiAdapters()
	{
		List<AdapterCandidate> list = new List<AdapterCandidate>();
		using IDXGIFactory1 iDXGIFactory = DXGI.CreateDXGIFactory1<IDXGIFactory1>();
		IDXGIAdapter1 adapterOut;
		for (uint num = 0u; iDXGIFactory.EnumAdapters1(num, out adapterOut).Success; num++)
		{
			using (adapterOut)
			{
				try
				{
					AdapterDescription1 description = adapterOut.Description1;
					list.Add(new AdapterCandidate(description.Description ?? string.Empty, description.VendorId, description.DedicatedVideoMemory, description.SharedSystemMemory, description.Flags.HasFlag(AdapterFlags.Software), description.DeviceId, description.SubsystemId, ((long)description.Luid.HighPart << 32) | description.Luid.LowPart));
				}
				catch
				{
				}
			}
		}
		return list;
	}

	internal static WmiRead ReadWmi(TimeSpan? timeout)
	{
		List<WmiGpu> list = new List<WmiGpu>();
		try
		{
			EnumerationOptions enumerationOptions = new EnumerationOptions();
			if (timeout.HasValue)
			{
				TimeSpan valueOrDefault = timeout.GetValueOrDefault();
				enumerationOptions.Timeout = valueOrDefault;
			}
			using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(new ManagementScope(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfW()), new ObjectQuery(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfw()), enumerationOptions);
			foreach (ManagementBaseObject item in managementObjectSearcher.Get())
			{
				list.Add(new WmiGpu((item[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfX()]?.ToString() ?? string.Empty).Trim(), (item[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfx()]?.ToString() ?? string.Empty).ToUpperInvariant(), (item[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfY()]?.ToString() ?? string.Empty).Trim(), (int)((item[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfy()] is uint num) ? num : 0)));
			}
			return new WmiRead(list, Ok: true, string.Empty);
		}
		catch (Exception ex)
		{
			return new WmiRead(Array.Empty<WmiGpu>(), Ok: false, ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
		}
	}

	internal static Identity IdentityOf(IReadOnlyList<AdapterCandidate> dxgi, bool dxgiOk, IReadOnlyList<WmiGpu> wmi, bool wmiOk, string? storedSig = null)
	{
		GpuVendor gpuVendor = ((dxgi.Count > 0) ? PickPrimary(dxgi) : GpuVendor.Unknown);
		GpuVendor gpuVendor2 = gpuVendor;
		if (gpuVendor2 == GpuVendor.Unknown)
		{
			List<GpuVendor> list = VendorsOf(wmi);
			gpuVendor2 = ((list.Count > 0) ? list[0] : GpuVendor.Unknown);
			foreach (GpuVendor item in list)
			{
				if ((uint)(item - 1) <= 1u)
				{
					gpuVendor2 = item;
					break;
				}
			}
		}
		string text = SignatureOf(wmi, gpuVendor2);
		string text2 = (((uint)(gpuVendor - 1) <= 1u) ? PickedAdapterRow(dxgi, wmi, gpuVendor) : string.Empty);
		string text3 = ((GpuIdentity.Known(text) || text2.Length == 0) ? text : text2);
		int num = CountUsable(dxgi);
		bool flag = false;
		bool vendorDriverListed = false;
		foreach (AdapterCandidate item2 in dxgi)
		{
			bool flag2 = !item2.IsSoftware;
			if (flag2)
			{
				uint vendorId = item2.VendorId;
				flag2 = ((vendorId == 4098 || vendorId == 4130 || vendorId == 4318) ? true : false);
			}
			if (flag2)
			{
				flag = true;
			}
		}
		foreach (WmiGpu item3 in wmi)
		{
			if (item3.ErrorCode != 22 && (item3.Pnp.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfZ()) || item3.Pnp.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfz()) || item3.Pnp.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGA())))
			{
				flag = true;
				if (GpuIdentity.DriverKnown(item3.Driver))
				{
					vendorDriverListed = true;
				}
			}
		}
		string text4;
		if (!dxgiOk)
		{
			text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdQ();
		}
		else
		{
			string text5;
			if (num == 0)
			{
				text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGa();
			}
			else
			{
				object obj;
				if ((uint)(gpuVendor - 1) <= 1u)
				{
					obj = ((!wmiOk) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFu() : ((wmi.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFV() : ((!GpuIdentity.Known(text3)) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj() + text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGB()) : string.Empty)));
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvd());
					defaultInterpolatedStringHandler.AppendFormatted(gpuVendor);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGb());
					obj = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				text5 = (string)obj;
			}
			text4 = text5;
		}
		string text6 = text4;
		IdentityState identityState = ((text6.Length != 0) ? (flag ? IdentityState.Pending : IdentityState.None) : IdentityState.Known);
		if (identityState == IdentityState.Known && GpuIdentity.StandIn(storedSig, text3))
		{
			string text7 = GpuIdentity.Card(storedSig);
			string text8 = NormalizeAdapterName(text7);
			bool flag3 = false;
			foreach (WmiGpu item4 in wmi)
			{
				if (item4.ErrorCode != 22 && GpuIdentity.DriverKnown(item4.Driver) && NormalizeAdapterName(item4.Name) == text8)
				{
					flag3 = true;
				}
			}
			bool flag4 = false;
			foreach (AdapterCandidate item5 in dxgi)
			{
				if (!item5.IsSoftware && NormalizeAdapterName(item5.Description) == text8)
				{
					flag4 = true;
				}
			}
			if (flag3 && !flag4)
			{
				identityState = IdentityState.Pending;
				text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj() + text7 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGC();
			}
		}
		return new Identity(gpuVendor2, text3, num, identityState, text6, vendorDriverListed);
	}

	internal static List<GpuVendor> VendorsOf(IReadOnlyList<WmiGpu> wmi)
	{
		List<GpuVendor> list = new List<GpuVendor>();
		foreach (WmiGpu item in wmi)
		{
			if (item.Name.Length != 0)
			{
				GpuVendor gpuVendor = ClassifyVendor(item.Name, item.Pnp);
				if (gpuVendor != 0 && !list.Contains(gpuVendor))
				{
					list.Add(gpuVendor);
				}
			}
		}
		return list;
	}

	internal static string PickedAdapterRow(IReadOnlyList<AdapterCandidate> dxgi, IReadOnlyList<WmiGpu> wmi, GpuVendor vendor)
	{
		int num = PickPrimaryIndex(dxgi);
		if (num < 0 || num >= dxgi.Count || dxgi[num].IsSoftware)
		{
			return string.Empty;
		}
		string text = NormalizeAdapterName(dxgi[num].Description);
		if (text.Length == 0)
		{
			return string.Empty;
		}
		foreach (WmiGpu item in wmi)
		{
			if (item.Name.Length > 0 && item.ErrorCode != 22 && ClassifyVendor(item.Name, item.Pnp) == vendor && GpuIdentity.DriverKnown(item.Driver) && NormalizeAdapterName(item.Name) == text)
			{
				return item.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + item.Driver;
			}
		}
		return string.Empty;
	}

	internal static string SignatureOf(IReadOnlyList<WmiGpu> wmi, GpuVendor vendor)
	{
		if ((uint)(vendor - 1) > 1u)
		{
			return string.Empty;
		}
		foreach (WmiGpu item in wmi)
		{
			if (item.Name.Length > 0 && ClassifyVendor(item.Name, item.Pnp) == vendor)
			{
				return item.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + item.Driver;
			}
		}
		return string.Empty;
	}

	private static Identity ResolveIdentity()
	{
		IReadOnlyList<AdapterCandidate> value = _adapters.Value;
		WmiRead value2 = _wmi.Value;
		return IdentityOf(value, !_dxgiFailed, value2.List, value2.Ok, StoredSignatureHint);
	}

	internal static Identity ProbeFresh(string? storedSig, TimeSpan wmiTimeout)
	{
		bool dxgiOk = true;
		string text = string.Empty;
		IReadOnlyList<AdapterCandidate> dxgi;
		try
		{
			dxgi = DxgiAdapters();
		}
		catch (Exception ex)
		{
			dxgi = Array.Empty<AdapterCandidate>();
			dxgiOk = false;
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGc() + ex.GetType().Name;
		}
		Task<WmiRead> task = Task.Run(() => ReadWmi(wmiTimeout));
		WmiRead wmiRead;
		if (!task.Wait(wmiTimeout + TimeSpan.FromSeconds(2.0)))
		{
			WmiGpu[] list = Array.Empty<WmiGpu>();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGD());
			defaultInterpolatedStringHandler.AppendFormatted(wmiTimeout.TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
			wmiRead = new WmiRead(list, Ok: false, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else
		{
			wmiRead = task.Result;
		}
		WmiRead wmiRead2 = wmiRead;
		if (!wmiRead2.Ok)
		{
			text = ((text.Length > 0) ? (text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGd() + wmiRead2.Error;
		}
		Identity identity = IdentityOf(dxgi, dxgiOk, wmiRead2.List, wmiRead2.Ok, storedSig);
		if (text.Length > 0)
		{
			identity = identity with
			{
				Why = identity.Why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()
			};
		}
		return identity;
	}

	internal static GpuVendor VendorFromName(string? name)
	{
		return ClassifyVendor(name ?? string.Empty, string.Empty);
	}

	internal static string IdentityEvidence()
	{
		IReadOnlyList<AdapterCandidate> value = _adapters.Value;
		WmiRead value2 = _wmi.Value;
		return string.Concat(str1: (value.Count == 0) ? (_dxgiFailed ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) : string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), value.Select(delegate(AdapterCandidate a)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(8, 4);
			defaultInterpolatedStringHandler3.AppendFormatted(a.Description);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzV());
			defaultInterpolatedStringHandler3.AppendFormatted(a.VendorId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EH());
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler3.AppendFormatted(a.DedicatedVideoMemory / 1048576);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUd());
			defaultInterpolatedStringHandler3.AppendFormatted(a.IsSoftware ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
			return defaultInterpolatedStringHandler3.ToStringAndClear();
		})), str3: (!value2.Ok) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGE() + value2.Error + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : ((value2.List.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() : string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), value2.List.Select(delegate(WmiGpu r)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 4);
			defaultInterpolatedStringHandler.AppendFormatted(r.Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzO());
			defaultInterpolatedStringHandler.AppendFormatted(VendorOfPnp(r.Pnp));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(r.Driver);
			string value3;
			if (r.ErrorCode == 0)
			{
				value3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(4, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzW());
				defaultInterpolatedStringHandler2.AppendFormatted(r.ErrorCode);
				value3 = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			defaultInterpolatedStringHandler.AppendFormatted(value3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}))), str0: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGe(), str2: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGF());
	}

	private static string VendorOfPnp(string pnp)
	{
		int num = pnp.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eh(), StringComparison.Ordinal);
		if (num < 0 || num + 8 > pnp.Length)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGf();
		}
		return pnp.Substring(num, 8);
	}

	public static IReadOnlyList<(string Name, string Driver, GpuVendor Vendor)> AllAdapters()
	{
		List<(string, string, GpuVendor)> list = new List<(string, string, GpuVendor)>();
		try
		{
			using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGG());
			foreach (ManagementBaseObject item in managementObjectSearcher.Get())
			{
				string text = (item[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfX()]?.ToString() ?? string.Empty).Trim();
				if (text.Length != 0)
				{
					string pnp = (item[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfx()]?.ToString() ?? string.Empty).ToUpperInvariant();
					list.Add((text, (item[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfY()]?.ToString() ?? string.Empty).Trim(), ClassifyVendor(text, pnp)));
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private static List<GpuVendor> DetectVendors()
	{
		return VendorsOf(_wmi.Value.List);
	}

	private static GpuVendor ClassifyVendor(string name, string pnp)
	{
		if (pnp.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfZ()))
		{
			return GpuVendor.Nvidia;
		}
		if (pnp.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfz()) || pnp.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGA()))
		{
			return GpuVendor.Amd;
		}
		if (pnp.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGg()))
		{
			return GpuVendor.Intel;
		}
		string text = name.ToUpperInvariant();
		if (text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGH()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGh()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGI()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGi()))
		{
			return GpuVendor.Nvidia;
		}
		if (text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGJ()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGj()))
		{
			return GpuVendor.Amd;
		}
		if (text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGK()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGk()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGL()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGl()))
		{
			return GpuVendor.Intel;
		}
		return GpuVendor.Unknown;
	}

	public static string VendorFa(GpuVendor v)
	{
		return v switch
		{
			GpuVendor.Nvidia => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL(), 
			GpuVendor.Amd => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR(), 
			GpuVendor.Intel => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYQ(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGM(), 
		};
	}

	public static int? ReadHagsMode()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGm());
			return registryKey?.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGN()) as int?;
		}
		catch
		{
			return null;
		}
	}
}
