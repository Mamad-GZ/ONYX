using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace ONYX.App.Services;

// Driver-level per-application frame limiter using the NVIDIA DRS settings API.
// Writes the same "Max Frame Rate" setting the NVIDIA Control Panel exposes,
// enforced by the display driver itself. No third-party software involved.
//
// Profile handles are never cached across sessions; every lookup is done via a
// fresh EnumProfiles pass, cached by name inside a single session (driver
// profile lists on real machines can exceed 8000 entries, and handles from a
// previous session may be stale).
public static class NvFrameLimiter
{
	private const uint FRL_V3_SETTING_ID = 0x10835002;
	private const string PROFILE_PREFIX = "ONYX-FL ";
	private const uint GPU_SUPPORT_ALL = 0xFFFFFFFF;

	private static readonly object Gate = new object();
	private static bool _probed;
	private static bool _available;
	private static string _lastError = "";

	private delegate int NvInitDel();

	private delegate int DrsCreateSessionDel(ref IntPtr session);

	private delegate int DrsDestroySessionDel(IntPtr session);

	private delegate int DrsLoadSettingsDel(IntPtr session);

	private delegate int DrsSaveSettingsDel(IntPtr session);

	private delegate int DrsCreateProfileDel(IntPtr session, ref NvProfile info, ref IntPtr profile);

	private delegate int DrsDeleteProfileDel(IntPtr session, IntPtr profile);

	private delegate int DrsEnumProfilesDel(IntPtr session, uint index, ref IntPtr profile);

	private delegate int DrsGetProfileInfoDel(IntPtr session, IntPtr profile, ref NvProfile info);

	private delegate int DrsCreateApplicationDel(IntPtr session, IntPtr profile, ref NvApplication app);

	private delegate int DrsDeleteApplicationDel(IntPtr session, IntPtr profile, StringBuilder appName);

	private delegate int DrsEnumApplicationsDel(IntPtr session, IntPtr profile, uint index, ref NvApplication app);

	private delegate int DrsSetSettingDel(IntPtr session, IntPtr profile, ref NvSetting setting, uint x, uint y);

	private delegate int DrsGetSettingDel(IntPtr session, IntPtr profile, uint settingId, ref NvSetting setting, ref uint extra);

	private delegate int DrsGetSettingNameFromIdDel(uint settingId, StringBuilder name);

	private delegate int DrsGetBaseProfileDel(IntPtr session, ref IntPtr profile);

	private delegate int DrsDeleteProfileSettingDel(IntPtr session, IntPtr profile, uint settingId, uint loc);

	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	private struct NvSettingUnion
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4100)]
		public byte[] raw;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 8, CharSet = CharSet.Unicode)]
	private struct NvSetting
	{
		public uint version;
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
		public string settingName;
		public uint settingId;
		public int settingType;
		public int settingLocation;
		public uint isCurrentPredefined;
		public uint isPredefinedValid;
		public NvSettingUnion predefinedValue;
		public NvSettingUnion currentValue;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 8, CharSet = CharSet.Unicode)]
	private struct NvProfile
	{
		public uint version;
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
		public string profileName;
		public uint gpuSupport;
		public uint isPredefined;
		public uint numOfApps;
		public uint numOfSettings;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 8, CharSet = CharSet.Unicode)]
	private struct NvApplication
	{
		public uint version;
		public uint isPredefined;
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
		public string appName;
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
		public string userFriendlyName;
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
		public string launcher;
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
		public string fileInFolder;
		public uint flags;
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
		public string commandLine;
	}

	private static NvInitDel Initialize;
	private static DrsCreateSessionDel CreateSession;
	private static DrsDestroySessionDel DestroySession;
	private static DrsLoadSettingsDel LoadSettings;
	private static DrsSaveSettingsDel SaveSettings;
	private static DrsCreateProfileDel CreateProfile;
	private static DrsDeleteProfileDel DeleteProfile;
	private static DrsEnumProfilesDel EnumProfiles;
	private static DrsGetProfileInfoDel GetProfileInfo;
	private static DrsCreateApplicationDel CreateApplication;
	private static DrsDeleteApplicationDel DeleteApplication;
	private static DrsEnumApplicationsDel EnumApplications;
	private static DrsSetSettingDel SetSetting;
	private static DrsGetSettingDel GetSetting;
	private static DrsGetSettingNameFromIdDel GetSettingNameFromId;
	private static DrsGetBaseProfileDel GetBaseProfile;
	private static DrsDeleteProfileSettingDel DeleteProfileSetting;
	private const uint DrsGetBaseProfileId = 0xDA8466A0;
	private const uint DrsDeleteProfileSettingId = 0xD20D29DF;
	private static bool _delegatesReady;

	private delegate IntPtr NvQueryInterfaceDel(uint id);

	[DllImport("kernel32", SetLastError = true)]
	private static extern IntPtr LoadLibrary(string name);

	[DllImport("kernel32", SetLastError = true)]
	private static extern IntPtr GetProcAddress(IntPtr module, string name);

	private static IntPtr QueryInterface(uint id)
	{
		IntPtr lib = LoadLibrary("nvapi64.dll");
		if (lib == IntPtr.Zero)
		{
			lib = LoadLibrary("nvapi.dll");
			if (lib == IntPtr.Zero)
			{
				return IntPtr.Zero;
			}
		}
		IntPtr qiAddr = GetProcAddress(lib, "nvapi_QueryInterface");
		if (qiAddr == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		NvQueryInterfaceDel qi = Marshal.GetDelegateForFunctionPointer<NvQueryInterfaceDel>(qiAddr);
		return qi(id);
	}

	private static T Bind<T>(uint id) where T : class
	{
		try
		{
			IntPtr ptr = QueryInterface(id);
			if (ptr == IntPtr.Zero)
			{
				return null;
			}
			return Marshal.GetDelegateForFunctionPointer<T>(ptr);
		}
		catch
		{
			return null;
		}
	}

	private static void BindDelegates()
	{
		if (_delegatesReady)
		{
			return;
		}
		try
		{
			Initialize = Bind<NvInitDel>(0x0150E828);
			CreateSession = Bind<DrsCreateSessionDel>(0x0694D52E);
			DestroySession = Bind<DrsDestroySessionDel>(0xDAD9CFF8);
			LoadSettings = Bind<DrsLoadSettingsDel>(0x375DBD6B);
			SaveSettings = Bind<DrsSaveSettingsDel>(0xFCBC7E14);
			CreateProfile = Bind<DrsCreateProfileDel>(0xCC176068);
			DeleteProfile = Bind<DrsDeleteProfileDel>(0x17093206);
			EnumProfiles = Bind<DrsEnumProfilesDel>(0xBC371EE0);
			GetProfileInfo = Bind<DrsGetProfileInfoDel>(0x61CD6FD6);
			CreateApplication = Bind<DrsCreateApplicationDel>(0x4347A9DE);
			DeleteApplication = Bind<DrsDeleteApplicationDel>(0x2C694BC6);
			EnumApplications = Bind<DrsEnumApplicationsDel>(0x7FA2173A);
			SetSetting = Bind<DrsSetSettingDel>(0x8A2CF5F5) ?? Bind<DrsSetSettingDel>(0x577DD202);
			GetSetting = Bind<DrsGetSettingDel>(0xEA99498D) ?? Bind<DrsGetSettingDel>(0x73BF8338);
			GetSettingNameFromId = Bind<DrsGetSettingNameFromIdDel>(0x1EB13791) ?? Bind<DrsGetSettingNameFromIdDel>(0xD61CBE6E);
			GetBaseProfile = Bind<DrsGetBaseProfileDel>(DrsGetBaseProfileId);
			DeleteProfileSetting = Bind<DrsDeleteProfileSettingDel>(DrsDeleteProfileSettingId);
			if (Initialize != null && CreateSession != null && DestroySession != null && LoadSettings != null
				&& SaveSettings != null && CreateProfile != null && DeleteProfile != null
				&& EnumProfiles != null && GetProfileInfo != null && CreateApplication != null
				&& DeleteApplication != null && SetSetting != null)
			{
				_delegatesReady = true;
			}
		}
		catch
		{
			_delegatesReady = false;
		}
	}

	private static uint Ver<T>(int version)
	{
		return (uint)((Marshal.SizeOf(typeof(T)) & 0xFFFF) | (version << 16));
	}

	private static string ProfileName(string exeName)
	{
		StringBuilder sb = new StringBuilder(PROFILE_PREFIX);
		foreach (char c in exeName)
		{
			sb.Append(char.IsLetterOrDigit(c) || c == '.' || c == '_' || c == '-' || c == ' ' ? c : '_');
		}
		string s = sb.ToString();
		return s.Length > 60 ? s.Substring(0, 60) : s;
	}

	private static StringBuilder ShortBuf(string s)
	{
		StringBuilder sb = new StringBuilder(s);
		sb.Capacity = 2048;
		return sb;
	}

	// session-scoped name -> handle map (fresh per session, never reused across sessions)
	private sealed class SessionCtx
	{
		public IntPtr Session;
		public readonly Dictionary<string, IntPtr> ByName = new Dictionary<string, IntPtr>(StringComparer.OrdinalIgnoreCase);
		public int ScanErrors;
	}

	private static int SessionInit(out SessionCtx ctx)
	{
		ctx = null;
		int r = Initialize();
		IntPtr s = IntPtr.Zero;
		r = CreateSession(ref s);
		if (r != 0)
		{
			return r;
		}
		r = LoadSettings(s);
		if (r != 0)
		{
			DestroySession(s);
			return r;
		}
		ctx = new SessionCtx();
		ctx.Session = s;
		return 0;
	}

	private static void SessionEnd(SessionCtx ctx)
	{
		if (ctx != null && ctx.Session != IntPtr.Zero)
		{
			try
			{
				DestroySession(ctx.Session);
			}
			catch
			{
			}
		}
	}

	private static NvProfile ProfileInfo(SessionCtx c, IntPtr h)
	{
		NvProfile info = default(NvProfile);
		info.version = Ver<NvProfile>(1);
		info.profileName = "";
		GetProfileInfo(c.Session, h, ref info);
		return info;
	}

	// single full pass; fills ByName for ONYX-FL profiles and returns the one we want
	private static IntPtr EnsureScan(SessionCtx c, string wanted)
	{
		if (c.ByName.TryGetValue(wanted, out IntPtr known))
		{
			return known;
		}
		if (!c.ByName.ContainsKey(wanted + "?"))
		{
			for (uint i = 0; i < 30000; i++)
			{
				IntPtr h = IntPtr.Zero;
				int er = EnumProfiles(c.Session, i, ref h);
				if (er != 0)
				{
					if (er != -103 && er != -1)
					{
						c.ScanErrors++;
					}
					break;
				}
				if (h == IntPtr.Zero)
				{
					break;
				}
				NvProfile info = ProfileInfo(c, h);
				string nm = info.profileName ?? "";
				if (nm.Length == 0)
				{
					continue;
				}
				if (nm.StartsWith(PROFILE_PREFIX, StringComparison.OrdinalIgnoreCase))
				{
					c.ByName[nm] = h;
				}
				c.ByName[nm + "?"] = h;
			}
		}
		c.ByName.TryGetValue(wanted, out IntPtr result);
		return result;
	}

	private static IntPtr AnyProfile(SessionCtx c, string name)
	{
		EnsureScan(c, name);
		return c.ByName.TryGetValue(name + "?", out IntPtr h) ? h : IntPtr.Zero;
	}

	private static int AddApp(SessionCtx c, IntPtr profile, string exeName)
	{
		NvApplication app = default(NvApplication);
		app.version = Ver<NvApplication>(4);
		app.isPredefined = 0;
		app.appName = exeName.ToLowerInvariant();
		app.userFriendlyName = string.Empty;
		app.launcher = string.Empty;
		app.fileInFolder = string.Empty;
		app.flags = 0;
		app.commandLine = string.Empty;
		return CreateApplication(c.Session, profile, ref app);
	}

	// ONYX-FL profiles are exclusive to this app (unique prefix per exe), so any
	// bound application necessarily references our executable. EnumApplications
	// is struct-version fragile across driver releases; rely on numOfApps.
	private static bool ProfileHasApp(SessionCtx c, IntPtr profile)
	{
		NvProfile info = ProfileInfo(c, profile);
		return info.numOfApps > 0;
	}

	public static bool Available()
	{
		lock (Gate)
		{
			if (_probed)
			{
				return _available;
			}
			_probed = true;
			try
			{
				BindDelegates();
				if (!_delegatesReady)
				{
					_available = false;
					_lastError = "nvapi-delegates";
					return false;
				}
				SessionCtx c;
				int rc = SessionInit(out c);
				if (rc != 0)
				{
					_available = false;
					_lastError = "session:" + rc;
					return false;
				}
				try
				{
					if (GetSettingNameFromId != null)
					{
						StringBuilder name = new StringBuilder(2048);
						int nr = GetSettingNameFromId(FRL_V3_SETTING_ID, name);
						_available = nr == 0;
						_lastError = nr == 0 ? "" : "setting:" + nr;
					}
					else
					{
						_available = false;
					}
				}
				finally
				{
					SessionEnd(c);
				}
				return _available;
			}
			catch (Exception ex)
			{
				_available = false;
				_lastError = ex.GetType().Name;
				return false;
			}
		}
	}

	public static string LastError => _lastError;

	private static NvSetting MakeSetting(uint fps)
	{
		NvSetting st = default(NvSetting);
		st.version = Ver<NvSetting>(1);
		st.settingId = FRL_V3_SETTING_ID;
		st.settingType = 0; // DWORD
		st.settingLocation = 0; // current profile
		st.isCurrentPredefined = 0;
		st.isPredefinedValid = 0;
		st.predefinedValue.raw = new byte[4100];
		st.currentValue.raw = new byte[4100];
		Array.Copy(BitConverter.GetBytes(fps), 0, st.currentValue.raw, 0, 4);
		return st;
	}

	// fps > 0: create/update driver profile limiting this exe. Returns NVAPI rc (0 = ok).
	public static int Apply(string exeName, int fps)
	{
		lock (Gate)
		{
			if (!Available())
			{
				return -999;
			}
			try
			{
				SessionCtx c;
				int rc = SessionInit(out c);
				if (rc != 0)
				{
					return rc;
				}
				try
				{
					string wanted = ProfileName(exeName);
					IntPtr profile = EnsureScan(c, wanted);
					if (profile == IntPtr.Zero)
					{
						NvProfile info = default(NvProfile);
						info.version = Ver<NvProfile>(1);
						info.profileName = wanted;
						info.gpuSupport = GPU_SUPPORT_ALL;
						profile = IntPtr.Zero;
						rc = CreateProfile(c.Session, ref info, ref profile);
						if (rc == -164)
						{
							profile = AnyProfile(c, wanted);
							if (profile == IntPtr.Zero)
							{
								_lastError = "apply:name-in-use";
								return rc;
							}
						}
						else if (rc != 0 || profile == IntPtr.Zero)
						{
							return rc != 0 ? rc : -1;
						}
					}
					if (!ProfileHasApp(c, profile))
					{
						// exe may be associated with another driver profile: unassociate
						// it there so the ONYX cap owns the executable (settings only,
						// the other profile itself is untouched). Reuse the scan map.
						EnsureScan(c, wanted);
						List<IntPtr> others = new List<IntPtr>();
						foreach (KeyValuePair<string, IntPtr> kv in c.ByName)
						{
							if (kv.Key.EndsWith("?") && kv.Value != IntPtr.Zero && kv.Value != profile)
							{
								others.Add(kv.Value);
							}
						}
						foreach (IntPtr h in others)
						{
							for (uint j = 0; j < 64; j++)
							{
								NvApplication app = default(NvApplication);
								app.version = Ver<NvApplication>(4);
								if (EnumApplications == null || EnumApplications(c.Session, h, j, ref app) != 0)
								{
									break;
								}
								if (string.Equals(app.appName, exeName.ToLowerInvariant(), StringComparison.OrdinalIgnoreCase))
								{
									DeleteApplication(c.Session, h, ShortBuf(app.appName));
									break;
								}
							}
						}
						rc = AddApp(c, profile, exeName);
						if (rc != 0)
						{
							return rc;
						}
					}
					NvSetting st = MakeSetting((uint)fps);
					rc = SetSetting(c.Session, profile, ref st, 0u, 0u);
					if (rc != 0)
					{
						return rc;
					}
					return SaveSettings(c.Session);
				}
				finally
				{
					SessionEnd(c);
				}
			}
			catch (Exception ex)
			{
				_lastError = "apply:" + ex.GetType().Name;
				return -998;
			}
		}
	}

	// Desktop-wide cap written to the DRS base profile as a GLOBAL setting -
	// exactly what the NVIDIA Control Panel "Max Frame Rate (global)" option
	// does. System executables (dwm.exe) cannot own app profiles, so the
	// desktop lock uses this route. Per-app profiles (game caps) override it.
	// fps <= 0 removes the global cap. Returns NVAPI rc (0 = ok).
	public static int ApplyGlobal(int fps)
	{
		lock (Gate)
		{
			if (!Available())
			{
				return -999;
			}
			if (GetBaseProfile == null || DeleteProfileSetting == null)
			{
				_lastError = "global:nobind";
				return -99;
			}
			try
			{
				SessionCtx c;
				int rc = SessionInit(out c);
				if (rc != 0)
				{
					return rc;
				}
				try
				{
					IntPtr baseProfile = IntPtr.Zero;
					rc = GetBaseProfile(c.Session, ref baseProfile);
					if (rc != 0 || baseProfile == IntPtr.Zero)
					{
						_lastError = "base:" + rc;
						return rc != 0 ? rc : -8;
					}
					if (fps <= 0)
					{
						rc = DeleteProfileSetting(c.Session, baseProfile, FRL_V3_SETTING_ID, 0u);
						if (rc == 0 || rc == -160)
						{
							_lastError = "";
							return SaveSettings(c.Session);
						}
						_lastError = "gdel:" + rc;
						return rc;
					}
					if (fps > 1000)
					{
						fps = 1000;
					}
					NvSetting st = MakeSetting((uint)fps);
					st.settingLocation = 1; // GLOBAL
					rc = SetSetting(c.Session, baseProfile, ref st, 0u, 0u);
					if (rc != 0)
					{
						_lastError = "gset:" + rc;
						return rc;
					}
					_lastError = "";
					return SaveSettings(c.Session);
				}
				finally
				{
					SessionEnd(c);
				}
			}
			catch (Exception ex)
			{
				_lastError = "global:" + ex.GetType().Name;
				return -998;
			}
		}
	}

	// Current desktop-wide cap: 0 = uncapped, -1 = unavailable.
	public static int GetAppliedGlobal()
	{
		lock (Gate)
		{
			if (!Available() || GetBaseProfile == null || GetSetting == null)
			{
				return -1;
			}
			try
			{
				SessionCtx c;
				int rc = SessionInit(out c);
				if (rc != 0)
				{
					return -1;
				}
				try
				{
					IntPtr baseProfile = IntPtr.Zero;
					if (GetBaseProfile(c.Session, ref baseProfile) != 0 || baseProfile == IntPtr.Zero)
					{
						return -1;
					}
					NvSetting st = MakeSetting(0);
					uint gextra = 0u;
					int gr = GetSetting(c.Session, baseProfile, FRL_V3_SETTING_ID, ref st, ref gextra);
					if (gr != 0 || st.currentValue.raw == null)
					{
						return 0; // not set = uncapped
					}
					return (int)BitConverter.ToUInt32(st.currentValue.raw, 0);
				}
				finally
				{
					SessionEnd(c);
				}
			}
			catch
			{
				return -1;
						}
		}
	}

	public static int Remove(string exeName)
	{
		lock (Gate)
		{
			if (!Available())
			{
				return -999;
			}
			try
			{
				SessionCtx c;
				int rc = SessionInit(out c);
				if (rc != 0)
				{
					return rc;
				}
				try
				{
					string wanted = ProfileName(exeName);
					IntPtr profile = EnsureScan(c, wanted);
					if (profile == IntPtr.Zero)
					{
						return 0; // nothing to remove
					}
					rc = DeleteProfile(c.Session, profile);
					if (rc != 0)
					{
						return rc;
					}
					return SaveSettings(c.Session);
				}
				finally
				{
					SessionEnd(c);
				}
			}
			catch (Exception ex)
			{
				_lastError = "remove:" + ex.GetType().Name;
				return -998;
			}
		}
	}

	public static int GetApplied(string exeName)
	{
		lock (Gate)
		{
			if (!Available())
			{
				_lastError = "ga:notavail";
				return -1;
			}
			try
			{
				SessionCtx c;
				int rc = SessionInit(out c);
				if (rc != 0)
				{
					_lastError = "ga:init" + rc;
					return -1;
				}
				try
				{
					IntPtr profile = EnsureScan(c, ProfileName(exeName));
					if (profile == IntPtr.Zero)
					{
						_lastError = "ga:nofind";
						return -1;
					}
					if (GetSetting == null)
					{
						_lastError = "ga:nobind";
						return -1;
					}
					NvSetting st = MakeSetting(0);
					uint gextra = 0u;
					int gr = GetSetting(c.Session, profile, FRL_V3_SETTING_ID, ref st, ref gextra);
					if (gr != 0 || st.settingType != 0 || st.currentValue.raw == null)
					{
						_lastError = "ga:get" + gr + " type" + st.settingType;
						return -1;
					}
					return (int)BitConverter.ToUInt32(st.currentValue.raw, 0);
				}
				finally
				{
					SessionEnd(c);
				}
			}
			catch (Exception ex)
			{
				_lastError = "ga:ex:" + ex.GetType().Name;
				return -1;
			}
		}
	}
}
