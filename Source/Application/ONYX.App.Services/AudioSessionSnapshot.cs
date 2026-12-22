using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class AudioSessionSnapshot
{
	private readonly record struct DeadEndpoint(string Flow, int Index, string Label, bool Named, string Key, string Site, int HResult)
	{
		public override string ToString()
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 6);
			defaultInterpolatedStringHandler.AppendFormatted(Flow);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fH());
			defaultInterpolatedStringHandler.AppendFormatted(Index);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiD());
			defaultInterpolatedStringHandler.AppendFormatted(Label);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			defaultInterpolatedStringHandler.AppendFormatted((Key.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + Tail(Key)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Crn());
			defaultInterpolatedStringHandler.AppendFormatted(Site);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ES());
			defaultInterpolatedStringHandler.AppendFormatted((uint)HResult, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		private static string Tail(string id)
		{
			if (id.Length > 12)
			{
				string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDv();
				int length = id.Length;
				int num = length - 12;
				return text + id.Substring(num, length - num);
			}
			return id;
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTQ());
			builder.Append((object?)Flow);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eg());
			builder.Append(Index.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwm());
			builder.Append((object?)Label);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTq());
			builder.Append(Named.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etr());
			builder.Append((object?)Key);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTR());
			builder.Append((object?)Site);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZY());
			builder.Append(HResult.ToString());
			return true;
		}
	}

	private sealed class Pass
	{
		public readonly HashSet<int> Pids = new HashSet<int>();

		public readonly HashSet<string> FlowsUnread = new HashSet<string>();

		public readonly HashSet<string> FlowsListed = new HashSet<string>();

		public readonly List<string> UnknownSessions = new List<string>();

		public readonly HashSet<string> Read = new HashSet<string>();

		public int SessionFailures;

		public int Unattributed;

		public int Devices;

		public readonly List<DeadEndpoint> Dead = new List<DeadEndpoint>();
	}

	private enum EDataFlow
	{
		eRender,
		eCapture,
		eAll
	}

	private enum AudioSessionState
	{
		Inactive,
		Active,
		Expired
	}

	private struct PropertyKey
	{
		public Guid FmtId;

		public uint Pid;

		public PropertyKey(Guid fmtId, uint pid)
		{
			FmtId = fmtId;
			Pid = pid;
		}
	}

	private struct PropVariant
	{
		public ushort vt;

		public ushort r1;

		public ushort r2;

		public ushort r3;

		public nint p;

		public nint p2;
	}

	[ComImport]
	[Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IMMDeviceEnumerator
	{
		int EnumAudioEndpoints(EDataFlow dataFlow, uint stateMask, out IMMDeviceCollection devices);

		int GetDefaultAudioEndpoint(EDataFlow dataFlow, int role, out IMMDevice device);

		int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string id, out IMMDevice device);

		int RegisterEndpointNotificationCallback(nint client);

		int UnregisterEndpointNotificationCallback(nint client);
	}

	[ComImport]
	[Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IMMDeviceCollection
	{
		int GetCount(out uint count);

		int Item(uint index, out IMMDevice device);
	}

	[ComImport]
	[Guid("D666063F-1587-4E43-81F1-B948E807363F")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IMMDevice
	{
		int Activate(ref Guid iid, uint clsCtx, nint activationParams, [MarshalAs(UnmanagedType.IUnknown)] out object iface);

		int OpenPropertyStore(uint access, out nint properties);

		int GetId([MarshalAs(UnmanagedType.LPWStr)] out string id);

		int GetState(out uint state);
	}

	[ComImport]
	[Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IPropertyStore
	{
		int GetCount(out uint count);

		int GetAt(uint index, out PropertyKey key);

		int GetValue(ref PropertyKey key, out PropVariant value);

		int SetValue(ref PropertyKey key, ref PropVariant value);

		int Commit();
	}

	[ComImport]
	[Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IAudioSessionManager2
	{
		int GetAudioSessionControl(nint sessionGuid, uint streamFlags, out nint sessionControl);

		int GetSimpleAudioVolume(nint sessionGuid, uint streamFlags, out nint audioVolume);

		int GetSessionEnumerator(out IAudioSessionEnumerator sessionEnum);

		int RegisterSessionNotification(nint sessionNotification);

		int UnregisterSessionNotification(nint sessionNotification);

		int RegisterDuckNotification([MarshalAs(UnmanagedType.LPWStr)] string sessionId, nint duckNotification);

		int UnregisterDuckNotification(nint duckNotification);
	}

	[ComImport]
	[Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IAudioSessionEnumerator
	{
		int GetCount(out int count);

		int GetSession(int index, [MarshalAs(UnmanagedType.IUnknown)] out object session);
	}

	[ComImport]
	[Guid("BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IAudioSessionControl2
	{
		int GetState(out AudioSessionState state);

		int GetDisplayName([MarshalAs(UnmanagedType.LPWStr)] out string name);

		int SetDisplayName([MarshalAs(UnmanagedType.LPWStr)] string name, nint eventContext);

		int GetIconPath([MarshalAs(UnmanagedType.LPWStr)] out string path);

		int SetIconPath([MarshalAs(UnmanagedType.LPWStr)] string path, nint eventContext);

		int GetGroupingParam(out Guid group);

		int SetGroupingParam(ref Guid group, nint eventContext);

		int RegisterAudioSessionNotification(nint notifications);

		int UnregisterAudioSessionNotification(nint notifications);

		int GetSessionIdentifier([MarshalAs(UnmanagedType.LPWStr)] out string id);

		int GetSessionInstanceIdentifier([MarshalAs(UnmanagedType.LPWStr)] out string id);

		int GetProcessId(out uint pid);

		int IsSystemSoundsSession();

		int SetDuckingPreference(bool optOut);
	}

	internal const int TimeoutMs = 2500;

	private const int RetryBudgetMs = 500;

	private const int RetryGapMs = 120;

	private const int MaxDiagEntries = 3;

	private const int MaxLabelChars = 48;

	internal static Func<string, int, Exception?>? FaultHook;

	internal static Func<string, int?>? CountHook;

	internal const string ClsidMMDeviceEnumeratorText = "BCDE0395-E52F-467C-8E3D-C4579291692E";

	internal static readonly Guid CLSID_MMDeviceEnumerator = new Guid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSD());

	private static readonly Guid IID_IUnknown = new Guid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSd());

	private const uint DEVICE_STATE_ACTIVE = 1u;

	private const uint CLSCTX_ALL = 23u;

	private const uint COINIT_MULTITHREADED = 0u;

	private const uint STGM_READ = 0u;

	private const ushort VT_LPWSTR = 31;

	private static PropertyKey PKEY_Device_FriendlyName => new PropertyKey(new Guid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSc()), 14u);

	private static void AddDead(Pass pass, string flow, int index, IMMDevice? dev, string key, string site, int hr)
	{
		var (label, named) = Label(dev);
		pass.Dead.Add(new DeadEndpoint(flow, index, label, named, key, site, hr));
	}

	private static void Note(Pass pass, string flow, int index, IMMDevice? dev, string site, int hr)
	{
		if (pass.UnknownSessions.Count < 3)
		{
			string item = Label(dev).Text;
			List<string> unknownSessions = pass.UnknownSessions;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 5);
			defaultInterpolatedStringHandler.AppendFormatted(flow);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fH());
			defaultInterpolatedStringHandler.AppendFormatted(index);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiD());
			defaultInterpolatedStringHandler.AppendFormatted(item);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dru());
			defaultInterpolatedStringHandler.AppendFormatted(site);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ES());
			defaultInterpolatedStringHandler.AppendFormatted((uint)hr, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS());
			unknownSessions.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private static void Fault(string site, int index)
	{
		Exception ex = FaultHook?.Invoke(site, index);
		if (ex != null)
		{
			throw ex;
		}
	}

	internal static AudioSnapshot Capture()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		AudioSnapshot? fatal;
		Pass pass = RunPass(out fatal);
		if (fatal.HasValue)
		{
			return fatal.Value;
		}
		HashSet<int> hashSet = new HashSet<int>(pass.Pids);
		HashSet<string> hashSet2 = new HashSet<string>(pass.FlowsUnread);
		List<DeadEndpoint> list = pass.Dead;
		int num = pass.Unattributed;
		List<string> list2 = new List<string>(pass.UnknownSessions);
		int num2 = pass.SessionFailures;
		int num3 = pass.Devices;
		if ((list.Count > 0 || hashSet2.Count > 0) && stopwatch.ElapsedMilliseconds < 500)
		{
			Thread.Sleep(120);
			AudioSnapshot? fatal2;
			Pass pass2 = RunPass(out fatal2);
			if (!fatal2.HasValue)
			{
				hashSet.UnionWith(pass2.Pids);
				num += pass2.Unattributed;
				foreach (string unknownSession in pass2.UnknownSessions)
				{
					if (list2.Count < 3 && !list2.Contains(unknownSession))
					{
						list2.Add(unknownSession);
					}
				}
				num2 += pass2.SessionFailures;
				num3 = Math.Max(num3, pass2.Devices);
				hashSet2.ExceptWith(pass2.FlowsListed);
				List<DeadEndpoint> list3 = new List<DeadEndpoint>(pass2.Dead);
				HashSet<string> hashSet3 = new HashSet<string>(pass2.Dead.Where(delegate(DeadEndpoint d)
				{
					DeadEndpoint deadEndpoint2 = d;
					return deadEndpoint2.Key.Length > 0;
				}).Select(delegate(DeadEndpoint d)
				{
					DeadEndpoint deadEndpoint = d;
					return deadEndpoint.Key;
				}));
				foreach (DeadEndpoint item in list)
				{
					if ((item.Key.Length <= 0 || !pass2.Read.Contains(item.Key)) && (item.Key.Length <= 0 || hashSet3.Add(item.Key)))
					{
						list3.Add(item);
					}
				}
				list = list3;
			}
		}
		bool flag = hashSet2.Count == 0 && num == 0 && list.Count == 0;
		string text = Describe(list, list2);
		string text2;
		if (!flag)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(70, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrV());
			defaultInterpolatedStringHandler.AppendFormatted(hashSet2.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drv());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrW());
			defaultInterpolatedStringHandler.AppendFormatted(list.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(num3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear() + ((text.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + text) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		else
		{
			text2 = string.Empty;
		}
		string error = text2;
		AudioSnapshot result = new AudioSnapshot(flag, error, hashSet.ToList(), hashSet2.Count, num2, list.Count, text)
		{
			BlockingDevice = list.FirstOrDefault((DeadEndpoint d) => d.Named).Label ?? string.Empty
		};
		return result;
	}

	private static string Describe(List<DeadEndpoint> dead, List<string> unknownSessions)
	{
		List<string> list = new List<string>();
		if (dead.Count > 0)
		{
			IEnumerable<string> values = dead.Take(3).Select(delegate(DeadEndpoint d)
			{
				DeadEndpoint deadEndpoint = d;
				return deadEndpoint.ToString();
			});
			string text;
			if (dead.Count <= 3)
			{
				text = string.Empty;
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drw());
				defaultInterpolatedStringHandler.AppendFormatted(dead.Count - 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFC());
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			string text2 = text;
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrX() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), values) + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		}
		if (unknownSessions.Count > 0)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrA() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), unknownSessions) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		}
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list);
	}

	private static Pass RunPass(out AudioSnapshot? fatal)
	{
		fatal = null;
		Pass pass = new Pass();
		int num = CoInitializeEx(IntPtr.Zero, 0u);
		bool flag = num == 0 || num == 1;
		nint ppv = IntPtr.Zero;
		object obj = null;
		IMMDeviceEnumerator iMMDeviceEnumerator;
		try
		{
			Guid rclsid = CLSID_MMDeviceEnumerator;
			Guid riid = IID_IUnknown;
			int num2 = CoCreateInstance(ref rclsid, IntPtr.Zero, 23u, ref riid, out ppv);
			if (num2 < 0 || ppv == IntPtr.Zero)
			{
				if (flag)
				{
					CoUninitialize();
				}
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drx());
				defaultInterpolatedStringHandler.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS());
				fatal = new AudioSnapshot(Ok: false, defaultInterpolatedStringHandler.ToStringAndClear(), new List<int>(), 0, 0, 0, string.Empty);
				return pass;
			}
			obj = Marshal.GetUniqueObjectForIUnknown(ppv);
			iMMDeviceEnumerator = (IMMDeviceEnumerator)obj;
		}
		catch (Exception ex)
		{
			if (obj != null)
			{
				try
				{
					Marshal.FinalReleaseComObject(obj);
				}
				catch
				{
				}
			}
			if (ppv != IntPtr.Zero)
			{
				Marshal.Release(ppv);
			}
			if (flag)
			{
				CoUninitialize();
			}
			fatal = new AudioSnapshot(Ok: false, ex.GetType().Name, new List<int>(), 0, 0, 0, string.Empty);
			return pass;
		}
		int num3 = 0;
		try
		{
			EDataFlow[] array = new EDataFlow[2]
			{
				EDataFlow.eRender,
				EDataFlow.eCapture
			};
			foreach (EDataFlow eDataFlow in array)
			{
				string text = ((eDataFlow == EDataFlow.eRender) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dry() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrY());
				IMMDeviceCollection devices = null;
				try
				{
					Fault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrZ(), -1);
					iMMDeviceEnumerator.EnumAudioEndpoints(eDataFlow, 1u, out devices);
				}
				catch
				{
					pass.FlowsUnread.Add(text);
					continue;
				}
				if (devices == null)
				{
					pass.FlowsUnread.Add(text);
					continue;
				}
				try
				{
					uint count = 0u;
					try
					{
						Fault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kc(), -1);
						devices.GetCount(out count);
					}
					catch
					{
						pass.FlowsUnread.Add(text);
						goto end_IL_019d;
					}
					int? num4 = CountHook?.Invoke(text);
					if (num4.HasValue)
					{
						count = (uint)Math.Max(0, num4.Value);
					}
					if (count != 0)
					{
						pass.FlowsListed.Add(text);
					}
					for (uint num5 = 0u; num5 < count; num5++)
					{
						int index = num3++;
						pass.Devices++;
						IMMDevice device = null;
						object iface = null;
						IAudioSessionEnumerator sessionEnum = null;
						string site = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drz();
						string text2 = string.Empty;
						try
						{
							Fault(site, index);
							devices.Item(num5, out device);
							if (device == null)
							{
								pass.Dead.Add(new DeadEndpoint(text, index, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj(), Named: false, string.Empty, site, 0));
								continue;
							}
							text2 = DeviceId(device);
							site = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSA();
							Fault(site, index);
							Guid iid = typeof(IAudioSessionManager2).GUID;
							device.Activate(ref iid, 23u, IntPtr.Zero, out iface);
							if (!(iface is IAudioSessionManager2 audioSessionManager))
							{
								AddDead(pass, text, index, device, text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSa(), 0);
								continue;
							}
							site = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSB();
							Fault(site, index);
							audioSessionManager.GetSessionEnumerator(out sessionEnum);
							if (sessionEnum == null)
							{
								AddDead(pass, text, index, device, text2, site, 0);
								continue;
							}
							site = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSb();
							int count2 = 0;
							try
							{
								Fault(site, index);
								sessionEnum.GetCount(out count2);
							}
							catch
							{
								pass.SessionFailures++;
								pass.Unattributed++;
								AddDead(pass, text, index, device, text2, site, 0);
								goto end_IL_0249;
							}
							for (int j = 0; j < count2; j++)
							{
								uint pid = 0u;
								object session = null;
								try
								{
									Fault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF(), index);
									sessionEnum.GetSession(j, out session);
									if (!(session is IAudioSessionControl2 audioSessionControl))
									{
										pass.SessionFailures++;
										pass.Unattributed++;
										Note(pass, text, index, device, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSC(), 0);
										continue;
									}
									audioSessionControl.GetProcessId(out pid);
									audioSessionControl.GetState(out var state);
									if (state == AudioSessionState.Active && pid != 0)
									{
										pass.Pids.Add((int)pid);
									}
								}
								catch (Exception ex2)
								{
									pass.SessionFailures++;
									if (pid != 0)
									{
										pass.Pids.Add((int)pid);
										continue;
									}
									pass.Unattributed++;
									Note(pass, text, index, device, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF(), ex2.HResult);
								}
								finally
								{
									Release(session);
								}
							}
							if (text2.Length > 0)
							{
								pass.Read.Add(text2);
							}
							end_IL_0249:;
						}
						catch (Exception ex3)
						{
							AddDead(pass, text, index, device, text2, site, ex3.HResult);
						}
						finally
						{
							Release(sessionEnum);
							Release(iface);
							Release(device);
						}
					}
					end_IL_019d:;
				}
				finally
				{
					Release(devices);
				}
			}
			return pass;
		}
		finally
		{
			try
			{
				Marshal.FinalReleaseComObject(obj);
			}
			catch
			{
			}
			Marshal.Release(ppv);
			if (flag)
			{
				CoUninitialize();
			}
		}
	}

	private static string DeviceId(IMMDevice? dev)
	{
		if (dev == null)
		{
			return string.Empty;
		}
		try
		{
			dev.GetId(out var id);
			return id ?? string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	private static (string Text, bool Named) Label(IMMDevice? dev)
	{
		if (dev == null)
		{
			return (Text: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj(), Named: false);
		}
		nint properties = IntPtr.Zero;
		object obj = null;
		try
		{
			dev.OpenPropertyStore(0u, out properties);
			if (properties == IntPtr.Zero)
			{
				return (Text: ShortId(dev), Named: false);
			}
			obj = Marshal.GetUniqueObjectForIUnknown(properties);
			if (!(obj is IPropertyStore propertyStore))
			{
				return (Text: ShortId(dev), Named: false);
			}
			PropertyKey key = PKEY_Device_FriendlyName;
			propertyStore.GetValue(ref key, out var value);
			try
			{
				string text = ((value.vt == 31 && value.p != IntPtr.Zero) ? Marshal.PtrToStringUni(value.p) : null);
				return string.IsNullOrWhiteSpace(text) ? (Text: ShortId(dev), Named: false) : (Text: Sanitize(text), Named: true);
			}
			finally
			{
				try
				{
					PropVariantClear(ref value);
				}
				catch
				{
				}
			}
		}
		catch
		{
			return (Text: ShortId(dev), Named: false);
		}
		finally
		{
			if (obj != null)
			{
				try
				{
					Marshal.FinalReleaseComObject(obj);
				}
				catch
				{
				}
			}
			if (properties != IntPtr.Zero)
			{
				Marshal.Release(properties);
			}
		}
	}

	private static string Sanitize(string name)
	{
		string text = new string(name.Select((char c) => (char.IsControl(c) || c == '\'') ? ' ' : c).ToArray()).Trim();
		if (text.Length == 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
		}
		if (text.Length > 48)
		{
			return text.Substring(0, 48) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDv();
		}
		return text;
	}

	private static string ShortId(IMMDevice dev)
	{
		try
		{
			dev.GetId(out var id);
			if (string.IsNullOrEmpty(id))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
			}
			string result;
			if (id.Length > 12)
			{
				string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDv();
				string text2 = id;
				int length = text2.Length;
				int num = length - 12;
				result = text + text2.Substring(num, length - num);
			}
			else
			{
				result = id;
			}
			return result;
		}
		catch
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
		}
	}

	private static void Release(object? o)
	{
		if (o == null)
		{
			return;
		}
		try
		{
			Marshal.ReleaseComObject(o);
		}
		catch
		{
		}
	}

	[DllImport("ole32.dll")]
	private static extern int CoCreateInstance(ref Guid rclsid, nint pUnkOuter, uint dwClsContext, ref Guid riid, out nint ppv);

	[DllImport("ole32.dll")]
	private static extern int CoInitializeEx(nint reserved, uint coInit);

	[DllImport("ole32.dll")]
	private static extern void CoUninitialize();

	[DllImport("ole32.dll")]
	private static extern int PropVariantClear(ref PropVariant pvar);
}
