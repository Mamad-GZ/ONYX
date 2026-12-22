using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class CorsairCommanderCoreFamily : IHidFamily, IRgbFamilyInfo
{
	private readonly Func<ICorsairCommanderCoreGuard> _guardFactory;

	private readonly Func<ICorsairCoreJournal> _journalFactory;

	private readonly Action<int> _wait;

	private readonly Dictionary<string, (string Epoch, long Until)> _recoveryWaits = new Dictionary<string, (string, long)>(StringComparer.Ordinal);

	public RgbFamily Family => RgbFamily.CorsairCommanderCore;

	internal bool LastIdentifyRetryable { get; private set; }

	public CorsairCommanderCoreFamily()
		: this(() => new CorsairCommanderCoreGuard())
	{
	}

	internal CorsairCommanderCoreFamily(Func<ICorsairCommanderCoreGuard> guardFactory)
		: this(guardFactory, CorsairCoreJournal.CreateWindows, Thread.Sleep)
	{
	}

	internal CorsairCommanderCoreFamily(Func<ICorsairCommanderCoreGuard> guardFactory, Func<ICorsairCoreJournal> journalFactory, Action<int> wait)
	{
		_guardFactory = guardFactory;
		_journalFactory = journalFactory;
		_wait = wait;
	}

	public bool MatchesIds(ushort vid, ushort pid)
	{
		if (vid == 6940)
		{
			return (object)CorsairCommanderCoreProfile.For(pid) != null;
		}
		return false;
	}

	public bool AcceptsCollection(in HidCandidate c)
	{
		return CorsairCommanderCoreProfile.For(c.Pid)?.Accepts(in c) ?? false;
	}

	public HidReportPolicy IdentityPolicy(in HidCandidate c)
	{
		return new CorsairCommanderCorePolicy(active: false, CorsairCommanderCoreProfile.For(c.Pid));
	}

	public IRgbDevice? Identify(HidPort port, in HidCandidate c, RgbPlatformFacts facts, RgbDriverContext ctx)
	{
		LastIdentifyRetryable = false;
		if (!AcceptsCollection(in c))
		{
			return Reject(port.DeviceId, "collection");
		}
		CorsairCommanderCoreProfile profile = CorsairCommanderCoreProfile.For(c.Pid);
		ICorsairCommanderCoreGuard corsairCommanderCoreGuard = null;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = true;
		bool flag5 = false;
		ICorsairCoreJournal corsairCoreJournal = null;
		CorsairCoreReceipt corsairCoreReceipt = null;
		string text = "";
		bool flag6 = false;
		CorsairCommanderCoreTiming timing = new CorsairCommanderCoreTiming(ctx.Clock, port.DeviceId);
		long nowMs = ctx.Clock.NowMs;
		byte[] data2;
		try
		{
			corsairCommanderCoreGuard = _guardFactory();
			if (!corsairCommanderCoreGuard.TryEnter())
			{
				LastIdentifyRetryable = true;
				return Reject(port.DeviceId, "mutex_busy");
			}
			RgbLog.BeginDefer();
			flag5 = true;
			if (!Send(CorsairCommanderCoreProtocol.Firmware(), "identity_firmware", out var data, out var reason))
			{
				return Reject(port.DeviceId, "firmware_" + reason);
			}
			if (!profile.Firmware(data, out string version))
			{
				return Reject(port.DeviceId, "unsupported_firmware_" + version);
			}
			if (profile == CorsairCommanderCoreProfile.Original)
			{
				text = CorsairCoreReceipt.Key(c.Path);
				corsairCoreJournal = _journalFactory();
				corsairCoreReceipt = corsairCoreJournal.Load(text);
				if (version != "2.11.221")
				{
					if ((object)corsairCoreReceipt != null && corsairCoreReceipt.Pending)
					{
						return Reject(port.DeviceId, "pending_session_firmware_changed");
					}
					corsairCoreJournal = null;
					corsairCoreReceipt = null;
				}
			}
			if (corsairCoreJournal != null)
			{
				if ((object)corsairCoreReceipt != null && corsairCoreReceipt.Pending)
				{
					if (corsairCoreJournal.OtherOwnerAlive(corsairCoreReceipt))
					{
						LastIdentifyRetryable = true;
						return Reject(port.DeviceId, "previous_session_owner_alive");
					}
					if (!_recoveryWaits.TryGetValue(text, out (string, long) value) || value.Item1 != corsairCoreReceipt.Epoch)
					{
						if (_recoveryWaits.Count >= 16)
						{
							return Reject(port.DeviceId, "recovery_wait_limit");
						}
						value = (_recoveryWaits[text] = (corsairCoreReceipt.Epoch, ctx.Clock.NowMs + 35000));
					}
					if (ctx.Clock.NowMs < value.Item2)
					{
						LastIdentifyRetryable = true;
						return Reject(port.DeviceId, "previous_session_watchdog_wait");
					}
				}
				else
				{
					_recoveryWaits.Remove(text);
					using Process process = Process.GetCurrentProcess();
					corsairCoreReceipt = new CorsairCoreReceipt(1, text, version, Guid.NewGuid().ToString("N"), process.Id, process.StartTime.ToUniversalTime().Ticks, null, ModePending: true, TopologyPending: false);
					corsairCoreJournal.Save(text, corsairCoreReceipt);
					flag6 = true;
				}
			}
			RgbLog.Once("commander-core:firmware:" + port.DeviceId + ":" + version, "commander_core firmware id=" + port.DeviceId + " version=" + version + " input=" + c.InputLen + " output=" + c.OutputLen);
			if (!Send(CorsairCommanderCoreProtocol.Mode(software: true), "identity_wake", out data2, out reason))
			{
				return Reject(port.DeviceId, "wake_" + reason);
			}
			flag2 = true;
			int[] array = null;
			for (int i = 0; i < 2; i++)
			{
				flag4 = false;
				if (!Send(CorsairCommanderCoreProtocol.Open(32), "identity_led_open", out data2, out reason))
				{
					return Reject(port.DeviceId, "led_open_" + reason);
				}
				flag4 = true;
				flag3 = true;
				if (corsairCoreJournal != null)
				{
					flag4 = false;
				}
				if (!Send(CorsairCommanderCoreProtocol.ReadLeds(), "identity_led_read", out var data3, out reason))
				{
					return Reject(port.DeviceId, "led_query_" + reason);
				}
				flag4 = true;
				RgbLog.Once("commander-core:led-table:" + port.DeviceId + ":" + i, "commander_core led_table id=" + port.DeviceId + " pass=" + i + " data=" + Convert.ToHexString(data3.AsSpan(0, Math.Min(31, data3.Length))));
				if (!CorsairCommanderCoreProtocol.TryLedCounts(data3, out int[] counts, out reason))
				{
					return Reject(port.DeviceId, reason);
				}
				flag3 = false;
				flag4 = false;
				if (!Send(CorsairCommanderCoreProtocol.CloseEndpoint(), "identity_led_close", out data2, out reason))
				{
					return Reject(port.DeviceId, "led_close_" + reason);
				}
				flag4 = true;
				if (array != null && !array.SequenceEqual(counts))
				{
					return Reject(port.DeviceId, "led_table_changed");
				}
				array = counts;
			}
			flag2 = false;
			if (!Send(CorsairCommanderCoreProtocol.Mode(software: false), "identity_release", out data2, out reason))
			{
				return Reject(port.DeviceId, "identity_release_" + reason);
			}
			if (corsairCoreJournal != null)
			{
				if (!Send(CorsairCommanderCoreProtocol.ReadMode(), "identity_hardware_readback", out var data4, out reason) || data4.Length < 1 || data4[0] != 1)
				{
					return Reject(port.DeviceId, "identity_hardware_mode_unconfirmed");
				}
				if (flag6)
				{
					corsairCoreReceipt = corsairCoreReceipt with
					{
						ModePending = false
					};
					corsairCoreJournal.Save(text, corsairCoreReceipt);
				}
			}
			bool flag7 = CorsairCommanderCoreProtocol.Ticket238(profile, version, array);
			if (!flag7 && (object)corsairCoreReceipt != null && corsairCoreReceipt.Pending)
			{
				return Reject(port.DeviceId, "pending_session_led_identity_changed");
			}
			CorsairCommanderCorePolicy corsairCommanderCorePolicy = new CorsairCommanderCorePolicy(active: true, profile, flag7);
			CorsairCommanderCoreDevice corsairCommanderCoreDevice = new CorsairCommanderCoreDevice(port, corsairCommanderCoreGuard, ctx.Clock, array, version, profile, flag7 ? corsairCommanderCorePolicy : null, flag7 ? corsairCoreJournal : null, corsairCoreReceipt, ctx, _wait);
			port.Promote(corsairCommanderCorePolicy, corsairCommanderCoreDevice.Caps);
			flag = true;
			RgbLog.Info(corsairCommanderCoreDevice.FieldLine);
			return corsairCommanderCoreDevice;
		}
		finally
		{
			try
			{
				if (flag2 & flag4)
				{
					bool flag8 = !flag3 || Send(CorsairCommanderCoreProtocol.CloseEndpoint(), "identity_cleanup_close", out data2, out var reason2);
					if (flag8)
					{
						flag8 = Send(CorsairCommanderCoreProtocol.Mode(software: false), "identity_cleanup_release", out data2, out reason2);
					}
					if ((flag8 & flag6) && corsairCoreJournal != null && text != null)
					{
						flag8 = Send(CorsairCommanderCoreProtocol.ReadMode(), "identity_cleanup_readback", out var data5, out reason2) && data5.Length != 0 && data5[0] == 1;
						if (flag8)
						{
							corsairCoreJournal.Save(text, corsairCoreReceipt with
							{
								ModePending = false
							});
						}
					}
					RgbLog.Once("commander-core:cleanup:" + port.DeviceId + ":" + flag8, "commander_core identity_cleanup id=" + port.DeviceId + " released=" + flag8 + " cooling_writes=0");
				}
				else if (flag2)
				{
					RgbLog.Once("commander-core:cleanup-uncertain:" + port.DeviceId, "commander_core identity_cleanup id=" + port.DeviceId + " released=false reason=endpoint_state_uncertain fallback=watchdog writes=0");
				}
			}
			finally
			{
				corsairCommanderCoreGuard?.Exit();
				if (flag5)
				{
					RgbLog.EndDefer();
				}
				if (!flag)
				{
					corsairCommanderCoreGuard?.Dispose();
				}
				timing.Summary("identity", nowMs, flag, force: true);
			}
		}
		bool Send(byte[] packet, string stage, out byte[] payload, out string reason3)
		{
			return timing.Send(port, profile.Resize(packet), stage, out payload, out reason3);
		}
	}

	private static IRgbDevice? Reject(string id, string reason)
	{
		RgbLog.Once("commander-core:identity:" + id + ":" + reason, "commander_core identity id=" + id + " result=" + reason + " cooling_writes=0");
		return null;
	}

	bool IHidFamily.AcceptsCollection(in HidCandidate c)
	{
		return AcceptsCollection(in c);
	}

	HidReportPolicy IHidFamily.IdentityPolicy(in HidCandidate c)
	{
		return IdentityPolicy(in c);
	}

	IRgbDevice? IHidFamily.Identify(HidPort port, in HidCandidate c, RgbPlatformFacts facts, RgbDriverContext ctx)
	{
		return Identify(port, in c, facts, ctx);
	}
}
