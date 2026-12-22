using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class MysticLegacyGen2Device : IRgbDevice, IRgbDeviceExtras, IRgbFrameOutcomeSource
{
	internal static readonly RgbDeviceCaps DirectCaps = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.None, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);

	private static readonly IReadOnlyList<string> Keys = Array.AsReadOnly(new string[4] { "jargb1", "jargb2", "jargb3", "jrgb1" });

	private static readonly IReadOnlyDictionary<string, RgbGroup> Groups = new ReadOnlyDictionary<string, RgbGroup>(Keys.ToDictionary((string k) => k, (string _) => RgbGroup.Argb));

	private readonly HidPort _port;

	private readonly RgbDriverContext _ctx;

	private readonly MysticLegacyGen2Profile _profile;

	private readonly MysticLegacyGen2Policy _policy;

	private byte[]?[] _shadow = new byte[4][];

	private RgbFrameOutcome _outcome;

	private long _applies;

	private long _completedChanged;

	private long _completedUnchanged;

	private long _partial;

	private long _failed;

	private long _sent;

	private long _duplicates;

	private long _configs;

	private long _reinits;

	private long _sendMs;

	private long _sendMaxMs;

	private long _applyMs;

	private long _applyMaxMs;

	private long _lastTelemetry = long.MinValue;

	private bool _acceptedLogged;

	private readonly int _frameLength;

	public string Id { get; }

	public string Name { get; }

	public string FieldLine { get; }

	public RgbFamily Family => RgbFamily.MysticLight;

	public RgbBusKind Bus => RgbBusKind.Hid;

	public string Brand => "msi";

	public RgbDeviceCaps Caps => DirectCaps;

	public IReadOnlyList<RgbZone> Zones { get; }

	public IRgbPortControl Port => _port;

	public RgbFanInfo? Fans => null;

	public IReadOnlyList<string> NamedZones => Keys;

	public IReadOnlyDictionary<string, RgbGroup> NamedZoneGroups => Groups;

	internal MysticLegacyGen2Policy Policy => _policy;

	internal long CompletedChanged => _completedChanged;

	internal long CompletedUnchanged => _completedUnchanged;

	internal long Partial => _partial;

	internal long Sent => _sent;

	private MysticLegacyGen2Device(HidPort port, RgbDriverContext ctx, string id, MysticLegacyGen2Profile profile, MysticLegacyGen2Policy policy, string fieldLine)
	{
		_port = port;
		_ctx = ctx;
		_profile = profile;
		_policy = policy;
		Id = id;
		Name = "MSI " + profile.Name;
		FieldLine = fieldLine;
		List<RgbZone> list = new List<RgbZone>();
		if (profile.DirectOnboard > 0)
		{
			list.Add(new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, profile.DirectOnboard));
		}
		list.Add(new RgbZone(RgbGroup.Argb, RgbZoneKind.Rgb12vHeader, 0, 1));
		for (int i = 0; i < 3; i++)
		{
			list.Add(new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, i, policy.Counts[i])
			{
				MaxLeds = 200
			});
		}
		Zones = list.AsReadOnly();
		_frameLength = list.Sum((RgbZone z) => z.LedCount);
	}

	internal static MysticLegacyGen2Device Create(HidPort port, RgbDriverContext ctx, string id, MysticLegacyGen2Profile profile, MysticLegacyGen2Policy policy, string fieldLine)
	{
		return new MysticLegacyGen2Device(port, ctx, id, profile, policy, fieldLine);
	}

	public void Apply(RgbOutput output)
	{
		_applies++;
		_outcome = RgbFrameOutcome.Failed;
		int num = 0;
		long nowMs = _ctx.Clock.NowMs;
		try
		{
			bool flag = output == null;
			if (!flag)
			{
				DeviceHealthState health = _port.Health;
				bool flag2 = (uint)(health - 1) <= 1u;
				flag = !flag2;
			}
			if (flag)
			{
				return;
			}
			RgbOutputKind kind = output.Kind;
			flag = (uint)kind <= 1u;
			if (!flag || (output.Kind == RgbOutputKind.Frame && output.Frame.Length != _frameLength))
			{
				RgbLog.Once("mystic-gen2:shape:" + Id, "mystic legacy185_gen2 output refused on " + Id + " shape_or_kind");
				return;
			}
			if (!_policy.ConfigDone)
			{
				_policy.ArmConfig();
				TxResult txResult = Send(_policy.Config);
				if (txResult != TxResult.Ok)
				{
					Refused(txResult, "config52", num);
					return;
				}
				_policy.NoteConfigSent();
				_configs++;
				num++;
			}
			bool[] enabled = Keys.Select((string key) => _ctx.OptFor(Id, "z:" + key) != "off").ToArray();
			foreach (MysticLegacyGen2Report item in MysticLegacyGen2Builder.Reports(_profile, _policy.Counts, output.Frame, output.Kind == RgbOutputKind.Off, enabled))
			{
				byte[] array = _shadow[item.Slot];
				if (array != null && array.AsSpan().SequenceEqual(item.Bytes))
				{
					_duplicates++;
					continue;
				}
				TxResult txResult2 = Send(item.Bytes);
				if (txResult2 != TxResult.Ok)
				{
					Refused(txResult2, "frame53 slot=" + item.Slot, num);
					return;
				}
				_shadow[item.Slot] = item.Bytes;
				_sent++;
				num++;
			}
			_outcome = ((num > 0) ? RgbFrameOutcome.CompletedChanged : RgbFrameOutcome.CompletedUnchanged);
			if (_outcome == RgbFrameOutcome.CompletedChanged)
			{
				_completedChanged++;
			}
			else
			{
				_completedUnchanged++;
			}
			if (!_acceptedLogged)
			{
				_acceptedLogged = true;
				RgbLog.Info("mystic legacy185_gen2 first_complete id=" + Id + " layout=" + (_policy.Packed ? "packed" : "split") + " counts=" + string.Join(",", _policy.Counts) + " direct_onboard=" + _profile.DirectOnboard + " native_onboard=" + _profile.Onboard + " transport_accepted=true physical_output=unverified save=false");
			}
		}
		finally
		{
			long num2 = Math.Max(0L, _ctx.Clock.NowMs - nowMs);
			_applyMs += num2;
			_applyMaxMs = Math.Max(_applyMaxMs, num2);
			if (_outcome == RgbFrameOutcome.Failed && num > 0)
			{
				_outcome = RgbFrameOutcome.Partial;
			}
			RgbFrameOutcome outcome;
			if (_outcome == RgbFrameOutcome.Partial)
			{
				_partial++;
			}
			else
			{
				outcome = _outcome;
				if ((uint)(outcome - 4) <= 2u)
				{
					_failed++;
				}
			}
			outcome = _outcome;
			bool flag = ((outcome == RgbFrameOutcome.Partial || outcome == RgbFrameOutcome.Failed) ? true : false);
			ReportTelemetry(flag);
		}
	}

	private TxResult Send(byte[] report)
	{
		long nowMs = _ctx.Clock.NowMs;
		TxResult result = _port.Send(HidReportKind.FeatureSet, report);
		long num = Math.Max(0L, _ctx.Clock.NowMs - nowMs);
		_sendMs += num;
		_sendMaxMs = Math.Max(_sendMaxMs, num);
		return result;
	}

	private void Refused(TxResult tx, string stage, int accepted)
	{
		RgbFrameOutcome outcome = ((accepted <= 0) ? (tx switch
		{
			TxResult.Held => RgbFrameOutcome.Held, 
			TxResult.RateLimited => RgbFrameOutcome.Deferred, 
			_ => RgbFrameOutcome.Failed, 
		}) : RgbFrameOutcome.Partial);
		_outcome = outcome;
		RgbLog.Once("mystic-gen2:refused:" + Id + ":" + stage + ":" + tx, "mystic legacy185_gen2 transfer id=" + Id + " stage=" + stage + " result=" + tx.ToString() + " accepted_reports=" + accepted + " complete=false physical_output=unverified");
	}

	private void ReportTelemetry(bool force)
	{
		long nowMs = _ctx.Clock.NowMs;
		if ((_lastTelemetry == long.MinValue || nowMs - _lastTelemetry >= 60000) && (force || _applies >= 1))
		{
			_lastTelemetry = nowMs;
			RgbLog.Info("mystic legacy185_gen2 counters id=" + Id + " applies=" + _applies + " completed_changed=" + _completedChanged + " completed_unchanged=" + _completedUnchanged + " partial=" + _partial + " failed_or_deferred=" + _failed + " accepted_reports=" + _sent + " duplicate_reports=" + _duplicates + " config52=" + _configs + " reinits=" + _reinits + " send_ms=" + _sendMs + " send_max_ms=" + _sendMaxMs + " apply_ms=" + _applyMs + " apply_max_ms=" + _applyMaxMs + " outcome=" + _outcome.ToString() + " physical_output=unverified");
		}
	}

	public RgbFrameOutcome TakeFrameOutcome()
	{
		RgbFrameOutcome outcome = _outcome;
		_outcome = RgbFrameOutcome.Unknown;
		return outcome;
	}

	public void Reinit(RgbReinitReason reason)
	{
		_reinits++;
		_shadow = new byte[4][];
		_policy.ForgetConfig();
		RgbLog.Once("mystic-gen2:reinit:" + Id + ":" + reason, "mystic legacy185_gen2 reinit id=" + Id + " reason=" + reason.ToString() + " config_pending=true");
	}

	public void Close()
	{
		_port.Close();
	}
}
