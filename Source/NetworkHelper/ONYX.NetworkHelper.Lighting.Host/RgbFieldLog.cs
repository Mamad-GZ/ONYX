using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal sealed class RgbFieldLog
{
	private sealed class PlanEvidenceContext
	{
		public RgbScene? Scene;

		public RgbDevicePlan? Plan;

		public RgbPolicy Policy;

		public bool Captured;
	}

	public const long StatsIntervalMs = 600000L;

	public const long FirstStatsMs = 60000L;

	internal const long EarlyEvidenceMs = 5000L;

	private long _earlyEvidenceAt = long.MinValue;

	private long _nextStatsAt = long.MinValue;

	private bool _wasStreaming;

	private int _deviceCount;

	private long _lastStatsAt = long.MinValue;

	private Action<string, string, bool>? _runtimeEvidenceSinkForTest;

	private static readonly ConditionalWeakTable<RgbHostDevice, PlanEvidenceContext> PlanEvidence = new ConditionalWeakTable<RgbHostDevice, PlanEvidenceContext>();

	internal const int EvidenceMaxChars = 1000;

	internal Action<string, string, bool>? RuntimeEvidenceSinkForTest
	{
		get
		{
			return _runtimeEvidenceSinkForTest;
		}
		set
		{
			if (!RgbHardwareGuard.SelftestRunning)
			{
				throw new InvalidOperationException("RGB selftest sink only");
			}
			_runtimeEvidenceSinkForTest = value;
		}
	}

	private static string Bounded(string line)
	{
		if (line.Length > 1000)
		{
			return line.Substring(0, 982) + " detail_omitted=1";
		}
		return line;
	}

	internal static string SceneLine(RgbScene scene)
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		stringBuilder.Append("scene scene_revision=").Append(scene.Rev).Append(" on=")
			.Append(scene.On ? 1 : 0)
			.Append(" smooth=")
			.Append(scene.Smooth ? 1 : 0)
			.Append(" active=")
			.Append(scene.PremActive ?? "none")
			.Append(" power=")
			.Append(scene.Power?.Kind.ToString() ?? "none");
		PremiumDef premiumDef = scene.PremDef(scene.PremActive);
		if ((object)premiumDef != null)
		{
			RgbPremCfg rgbPremCfg = scene.CfgFor(premiumDef.Id);
			RgbCustomFx rgbCustomFx = scene.MineBy(premiumDef.Id);
			stringBuilder.Append(" type=").Append((rgbCustomFx == null) ? "catalog" : "custom").Append(" motion=")
				.Append(premiumDef.MotionFor(rgbPremCfg.Style))
				.Append(" style=")
				.Append(RgbWireNames.Style(premiumDef.Resolve(rgbPremCfg.Style)))
				.Append(" dir=")
				.Append(RgbWireNames.Dir(rgbPremCfg.Dir))
				.Append(" speed=")
				.Append(rgbPremCfg.Speed)
				.Append(" bright=")
				.Append(scene.PremBright)
				.Append(" palette=")
				.Append(string.Join(",", rgbCustomFx?.Hex ?? premiumDef.PaletteHex))
				.Append(" render_palette=")
				.Append(string.Join(",", premiumDef.PaletteHex));
		}
		else
		{
			stringBuilder.Append(" type=free");
		}
		RgbGroup[] array = new RgbGroup[4]
		{
			RgbGroup.Mb,
			RgbGroup.Argb,
			RgbGroup.Ram,
			RgbGroup.Gpu
		};
		foreach (RgbGroup g in array)
		{
			RgbLook rgbLook = scene.LookFor(g);
			stringBuilder.Append(" | ").Append(RgbWireNames.Group(g)).Append(" on=")
				.Append(scene.GroupOn(g) ? 1 : 0)
				.Append(" premium=")
				.Append(((object)premiumDef != null && scene.PremOn(g)) ? 1 : 0)
				.Append(" fx=")
				.Append(RgbWireNames.Fx(rgbLook.Fx))
				.Append(" color=")
				.Append(rgbLook.Color.ToHex())
				.Append(" bright=")
				.Append(rgbLook.Bright)
				.Append(" speed=")
				.Append(rgbLook.Speed);
		}
		return Bounded(stringBuilder.ToString());
	}

	internal static void Scene(RgbScene scene)
	{
		string value = SceneLine(scene);
		RgbDiagnosticJournal.Current?.State("scene", value);
		RgbDiagnosticJournal.Current?.Evidence("support/scene:global", value);
	}

	internal static string TopologyLine(RgbHostDevice d)
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		stringBuilder.Append("topology device=").Append(d.Id).Append(" zones=")
			.Append(d.Zones.Count)
			.Append(" points=")
			.Append(d.Points.Length)
			.Append(" physical_wiring=unknown");
		int num = 0;
		foreach (RgbZone item in d.Zones.Take(6))
		{
			stringBuilder.Append(" | ").Append(RgbWireNames.Group(item.Group)).Append(':')
				.Append(item.Kind)
				.Append(':')
				.Append(item.Index)
				.Append(" start=")
				.Append(num)
				.Append(" leds=")
				.Append(item.LedCount);
			num += Math.Max(0, item.LedCount);
			RgbScene planScene = d.PlanScene;
			if (planScene != null && planScene.ArgbSegments.TryGetValue(RgbScene.ArgbKey(d.Id, item.Index), out IReadOnlyList<RgbArgbSegment> value) && item.Kind == RgbZoneKind.ArgbHeader)
			{
				stringBuilder.Append(" geometry=explicit_segments component_type=unspecified segments=").Append(value.Count).Append(" fits=")
					.Append(RgbTopology.Fits(value, item.LedCount) ? 1 : 0);
				foreach (RgbArgbSegment item2 in value.OrderBy((RgbArgbSegment p) => p.Order).Take(4))
				{
					stringBuilder.Append('[').Append(item2.Offset).Append('+')
						.Append(item2.Count)
						.Append(':')
						.Append(item2.Order)
						.Append(':')
						.Append(item2.Reverse ? 1 : 0)
						.Append(']');
				}
				if (value.Count > 4)
				{
					stringBuilder.Append(" segments_omitted=").Append(value.Count - 4);
				}
			}
			else if (item.Kind == RgbZoneKind.ArgbHeader)
			{
				stringBuilder.Append(" geometry=default_case");
			}
		}
		if (d.Zones.Count > 6)
		{
			stringBuilder.Append(" zones_omitted=").Append(d.Zones.Count - 6);
		}
		return Bounded(stringBuilder.ToString());
	}

	private static void PlanState(RgbHostDevice d, Action<string, string>? stateSink)
	{
		RgbDiagnosticJournal journal = RgbDiagnosticJournal.Current;
		if (stateSink == null && journal == null)
		{
			return;
		}
		PlanEvidenceContext value = PlanEvidence.GetValue(d, (RgbHostDevice _) => new PlanEvidenceContext());
		if (!value.Captured || value.Scene != d.PlanScene || value.Plan != d.Plan || value.Policy != d.PlanPolicy)
		{
			value.Captured = true;
			value.Scene = d.PlanScene;
			value.Plan = d.Plan;
			value.Policy = d.PlanPolicy;
			State("render_" + d.Id, Bounded("render device=" + d.Id + " plan=" + (d.Plan?.Code ?? "readonly") + " policy=" + RgbWireNames.Policy(d.PlanPolicy) + " premium=" + ((d.Plan?.Premium ?? false) ? 1 : 0) + " snapshot=" + ((d.Plan?.Snapshot ?? false) ? 1 : 0) + " suppress_premium=" + ((d.Plan?.SuppressPremium ?? false) ? 1 : 0) + " physical_output=not_verified"));
			RgbScene planScene = d.PlanScene;
			if (planScene != null)
			{
				State("render_scene_" + d.Id, SceneLine(planScene));
			}
			State("topology_" + d.Id, TopologyLine(d));
		}
		void State(string key, string line)
		{
			if (stateSink != null)
			{
				stateSink(key, line);
			}
			else
			{
				string text = (key.StartsWith("topology_", StringComparison.Ordinal) ? "topology" : "scene");
				journal.Evidence("support/" + text + ":" + key, line);
				if (d.Family == RgbFamily.AuraUsb)
				{
					journal.State(key, line);
				}
			}
		}
	}

	public static void Device(IRgbDevice dev, string? extra)
	{
		string text = dev.FieldLine ?? "";
		RgbLog.Evidence("support/controller_identity:device:" + dev.Id, "host:field:" + dev.Id, "field " + dev.Id + " " + text + (string.IsNullOrEmpty(extra) ? "" : (" " + extra)));
	}

	public static void Transport(string name, string state, string? detail = null)
	{
		RgbLog.Evidence("support/discovery:transport:" + name, "host:transport:" + name + ":" + state, "transport " + name + "=" + state + (string.IsNullOrEmpty(detail) ? "" : (" (" + detail + ")")));
	}

	public static void Identity(string key, string text)
	{
		RgbLog.Evidence("support/controller_identity:decision:" + key, "host:id:" + key, text);
	}

	internal static long MaybeRuntime(long nowMs, IReadOnlyList<RgbHostDevice> devices, Action<string, string, bool>? evidenceSink = null, bool force = false)
	{
		long num = long.MaxValue;
		RgbDiagnosticJournal journal = RgbDiagnosticJournal.Current;
		if (evidenceSink == null && journal == null)
		{
			return num;
		}
		foreach (RgbHostDevice device2 in devices)
		{
			RgbHostDevice device = device2;
			try
			{
				num = Math.Min(num, device.RuntimeEvidence.Capture(nowMs, out RgbRuntimeEvidence.Snapshot snapshot, force));
				if ((object)snapshot == null)
				{
					continue;
				}
				RgbRuntimeEvidence.Sample? first = snapshot.First;
				if (first.HasValue)
				{
					RgbRuntimeEvidence.Sample valueOrDefault = first.GetValueOrDefault();
					Keep("first", RgbRuntimeEvidence.SampleLine(device.Id, "first", valueOrDefault));
				}
				first = snapshot.Failure;
				if (first.HasValue)
				{
					RgbRuntimeEvidence.Sample valueOrDefault2 = first.GetValueOrDefault();
					Keep("failure", RgbRuntimeEvidence.SampleLine(device.Id, "first_failure", valueOrDefault2), failure: true);
				}
				first = snapshot.LatestFailure;
				if (first.HasValue)
				{
					RgbRuntimeEvidence.Sample valueOrDefault3 = first.GetValueOrDefault();
					RgbRuntimeEvidence.Sample value = valueOrDefault3;
					first = snapshot.Failure;
					if (value != first)
					{
						Keep("failure", RgbRuntimeEvidence.SampleLine(device.Id, "latest_failure", valueOrDefault3), failure: true);
					}
				}
				first = snapshot.Latest;
				if (first.HasValue)
				{
					RgbRuntimeEvidence.Sample valueOrDefault4 = first.GetValueOrDefault();
					Keep("latest", RgbRuntimeEvidence.SampleLine(device.Id, "latest", valueOrDefault4));
				}
				first = snapshot.LatestStatic;
				if (first.HasValue)
				{
					RgbRuntimeEvidence.Sample valueOrDefault5 = first.GetValueOrDefault();
					Keep("static", RgbRuntimeEvidence.SampleLine(device.Id, "latest_static", valueOrDefault5));
				}
				first = snapshot.LatestOff;
				if (first.HasValue)
				{
					RgbRuntimeEvidence.Sample valueOrDefault6 = first.GetValueOrDefault();
					Keep("off", RgbRuntimeEvidence.SampleLine(device.Id, "latest_off", valueOrDefault6));
				}
				Keep("summary", RgbRuntimeEvidence.SummaryLine(device.Id, snapshot));
				device.RuntimeEvidence.Published(snapshot);
			}
			catch
			{
				device.RuntimeEvidence.PublishFailed();
				num = Math.Min(num, nowMs + 5000);
			}
			void Keep(string label, string line, bool failure = false)
			{
				string text = "support/runtime:" + label + ":" + device.Id;
				if (evidenceSink != null)
				{
					evidenceSink(text, Bounded(line), failure);
				}
				else
				{
					journal.Evidence(text, Bounded(line), failure);
				}
			}
		}
		return num;
	}

	public static void MaybePlan(RgbHostDevice d, long nowMs, Action<string, string>? stateSink = null)
	{
		if (!d.PlanLogPending)
		{
			return;
		}
		PlanState(d, stateSink);
		if (nowMs >= d.NextPlanLogMs)
		{
			d.PlanLogPending = false;
			d.NextPlanLogMs = nowMs + 60000;
			string text = string.Join(",", d.Groups.Select((RgbGroup g) =>
			{
				string text2 = RgbWireNames.Group(g);
				RgbScene? planScene = d.PlanScene;
				return text2 + ":" + ((planScene != null && planScene.GroupOn(g)) ? d.PlanScene.LookFor(g).Fx.ToString() : "off");
			}));
			RgbLog.Info("render " + d.Id + " plan=" + (d.Plan?.Code ?? "readonly") + " fx=" + text + " policy=" + RgbWireNames.Policy(d.PlanPolicy) + " premium=" + ((d.Plan?.Premium ?? false) ? 1 : 0));
		}
	}

	public void MaybeStats(long nowMs, bool streaming, bool force, IReadOnlyList<RgbHostDevice> devices, IReadOnlyList<RgbHostLane> lanes, string policy, Action<string, string>? evidenceSink = null)
	{
		bool num = streaming && (!_wasStreaming || devices.Count != _deviceCount);
		_wasStreaming = streaming;
		_deviceCount = devices.Count;
		if (num)
		{
			_nextStatsAt = nowMs + 60000;
		}
		if (num)
		{
			_earlyEvidenceAt = nowMs + 5000;
		}
		if (!streaming)
		{
			_nextStatsAt = long.MinValue;
		}
		if (!streaming)
		{
			_earlyEvidenceAt = long.MinValue;
		}
		if (streaming && _earlyEvidenceAt != long.MinValue && nowMs >= _earlyEvidenceAt)
		{
			_earlyEvidenceAt = long.MinValue;
			foreach (RgbHostDevice device in devices)
			{
				Keep("support/performance:device:" + device.Id, DeviceStatsLine(device, policy));
			}
			foreach (RgbHostLane item in lanes.Where((RgbHostLane l) => l.Lane.DeviceCount > 0))
			{
				Keep("support/performance:lane:" + item.Name, LaneStatsLine(item, policy));
			}
		}
		if (!force)
		{
			if (!streaming)
			{
				_nextStatsAt = long.MinValue;
				return;
			}
			if (_nextStatsAt == long.MinValue)
			{
				_nextStatsAt = nowMs + 60000;
				return;
			}
			if (nowMs < _nextStatsAt)
			{
				return;
			}
		}
		if (force && _lastStatsAt != long.MinValue && nowMs - _lastStatsAt < 60000)
		{
			return;
		}
		_lastStatsAt = nowMs;
		if (streaming && !force)
		{
			_nextStatsAt = nowMs + 600000;
		}
		RgbLog.Info(StatsLine(devices, lanes, policy));
		foreach (RgbHostDevice device2 in devices)
		{
			string text = DeviceStatsLine(device2, policy);
			RgbDiagnosticJournal.Current?.State("stats_device_" + device2.Id, text);
			RgbDiagnosticJournal.Current?.Evidence("support/performance:device:" + device2.Id, text);
			RgbLog.Info(text);
			if (device2.Telemetry.TakeTrace(device2.Id, out string trace))
			{
				RgbLog.Info(trace);
			}
		}
		foreach (RgbHostLane lane in lanes)
		{
			if (lane.Lane.DeviceCount != 0)
			{
				string text2 = LaneStatsLine(lane, policy);
				RgbDiagnosticJournal.Current?.State("stats_lane_" + lane.Name, text2);
				RgbDiagnosticJournal.Current?.Evidence("support/performance:lane:" + lane.Name, text2);
				RgbLog.Info(text2);
			}
		}
		void Keep(string key, string line)
		{
			if (evidenceSink != null)
			{
				evidenceSink(key, line);
			}
			else
			{
				RgbDiagnosticJournal.Current?.Evidence(key, line);
			}
		}
	}

	internal static string DeviceStatsLine(RgbHostDevice device, string policy)
	{
		string text = StatsLine(new RgbHostDevice[1] { device }, Array.Empty<RgbHostLane>(), policy);
		int length = ("stats policy=" + policy).Length;
		return Bounded("stats_device policy=" + policy + text.Substring(length, text.Length - length));
	}

	internal static string LaneStatsLine(RgbHostLane lane, string policy)
	{
		string text = StatsLine(Array.Empty<RgbHostDevice>(), new RgbHostLane[1] { lane }, policy);
		int length = ("stats policy=" + policy).Length;
		return Bounded("stats_lane policy=" + policy + text.Substring(length, text.Length - length));
	}

	public static string StatsLine(IReadOnlyList<RgbHostDevice> devices, IReadOnlyList<RgbHostLane> lanes, string policy)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		stringBuilder.Append("stats policy=").Append(policy);
		foreach (RgbHostDevice device in devices)
		{
			stringBuilder.Append(" | ").Append(device.Id).Append(" plan=")
				.Append(device.Plan?.Code ?? "pending")
				.Append(" cap_fps=")
				.Append(device.Caps.StreamMaxFps)
				.Append(" sent=")
				.Append(device.Sent)
				.Append(" held=")
				.Append(device.HeldByHost)
				.Append(" deferred=")
				.Append(device.Deferred)
				.Append(" health=")
				.Append(device.Inner.Port.Health)
				.Append(" yield=")
				.Append(device.Yielded ? (device.YieldSource ?? "unknown") : "none")
				.Append(" owner_hold=")
				.Append(device.OwnershipHold ?? "none")
				.Append(" checked=")
				.Append(device.ConflictChecked ? 1 : 0);
			HidPort hidPort = device.HidPort;
			if (hidPort != null)
			{
				stringBuilder.Append(" hid_failure=").Append(hidPort.TerminalFailure?.ToString() ?? "none");
			}
			stringBuilder.Append(device.Telemetry.Summary());
		}
		foreach (RgbHostLane lane in lanes)
		{
			if (lane.Lane.DeviceCount != 0)
			{
				var (value, value2, value3) = lane.Percentiles();
				stringBuilder.Append(" | ").Append(lane.Lane.StatsLine()).Append(" p50=")
					.Append(value)
					.Append("ms p99=")
					.Append(value2)
					.Append("ms n=")
					.Append(value3);
				if (lane.Timer != null)
				{
					stringBuilder.Append(" boost_s=").Append(lane.BoostMs / 1000);
				}
			}
		}
		return stringBuilder.ToString();
	}
}
