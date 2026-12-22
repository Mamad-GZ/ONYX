using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class EneDramFamily : ISmbusFamily, IRgbFamilyInfo, ISmbusSessionLatches, ISmbusPassResult, ISmbusIoAmnesty
{
	internal enum Path
	{
		None,
		Ddr4,
		Ddr5
	}

	private enum Step
	{
		Value,
		Absent,
		Abort
	}

	private sealed record CrasXField(byte[] First, byte[] Second, bool Complete, bool Stable, string? Name = null);

	private sealed class CrasXCapture
	{
		private readonly EneDramFamily _family;

		private readonly GuardedSmbus _bus;

		private readonly RgbDriverContext _ctx;

		private readonly byte _addr;

		private readonly SmbusDeviceHandle _handle;

		private readonly long _started;

		private readonly Action<string>? _modelEvidence;

		private int _chunks;

		private int _requested;

		private int _completed;

		private long _pairTotalMs;

		private long _pairMaxMs;

		private ushort _lastReg;

		private TxResult? _lastResult;

		internal string? Stop { get; private set; }

		internal CrasXCapture(EneDramFamily family, GuardedSmbus bus, RgbDriverContext ctx, byte addr, SmbusDeviceHandle handle, Action<string>? modelEvidence = null)
		{
			_family = family;
			_bus = bus;
			_ctx = ctx;
			_addr = addr;
			_handle = handle;
			_started = ctx.Clock.NowMs;
			_modelEvidence = modelEvidence;
		}

		private bool Before(bool chunk)
		{
			if (Stop != null)
			{
				return false;
			}
			if (chunk && _chunks++ > 0)
			{
				_ctx.Clock.Sleep(25);
			}
			Stop = _family.CrasXStop(_bus, _ctx);
			return Stop == null;
		}

		private int Read(ushort start, byte[] into)
		{
			int num = 0;
			byte[] array = new byte[1];
			while (num < into.Length && Before(chunk: true))
			{
				int num2 = Math.Min(2, into.Length - num);
				for (int i = 0; i < num2; i++)
				{
					if (!Before(chunk: false))
					{
						break;
					}
					ushort num3 = (ushort)(start + num);
					long nowMs = _ctx.Clock.NowMs;
					_requested++;
					TxResult txResult = _handle.Execute(EneDram.ReadRegs(num3), array);
					long num4 = Math.Max(0L, _ctx.Clock.NowMs - nowMs);
					_pairTotalMs += num4;
					_pairMaxMs = Math.Max(_pairMaxMs, num4);
					_lastReg = num3;
					_lastResult = txResult;
					if (txResult == TxResult.Ok)
					{
						into[num++] = array[0];
						_completed++;
					}
					if (txResult != TxResult.Ok)
					{
						Stop = "io_" + txResult;
					}
					else if (num4 >= 100)
					{
						Stop = "slow";
					}
					if (Stop != null)
					{
						break;
					}
				}
				if (Stop != null)
				{
					break;
				}
			}
			return num;
		}

		internal CrasXField Field(string field, ushort reg, int length)
		{
			byte[] array = new byte[length];
			byte[] array2 = new byte[length];
			int requested = _requested;
			int completed = _completed;
			long nowMs = _ctx.Clock.NowMs;
			int num = Read(reg, array);
			int num2 = ((num == length && Stop == null) ? Read(reg, array2) : 0);
			bool flag = num == length && num2 == length && Stop == null;
			bool flag2 = flag && array.AsSpan().SequenceEqual(array2);
			string text = null;
			string text2 = "field=" + field + " range=" + reg.ToString("X4") + "-" + (reg + length - 1).ToString("X4") + " bytes_first=" + num + " bytes_second=" + num2 + " first=" + Convert.ToHexString(array.AsSpan(0, num)) + " second=" + Convert.ToHexString(array2.AsSpan(0, num2)) + " consistent=" + (flag2 ? "true" : "false") + " reads_requested=" + (_requested - requested) + " reads_completed=" + (_completed - completed) + " pointer_writes_requested=" + (_requested - requested) + " ms=" + (_ctx.Clock.NowMs - nowMs) + " result=" + ((!flag) ? (Stop ?? "incomplete") : (flag2 ? "captured" : "unstable"));
			if ((field == "name") & flag2)
			{
				byte[] array3 = array.ToArray();
				array3[15] = 0;
				int num3 = Array.IndexOf(array3, (byte)0);
				text = Encoding.ASCII.GetString(array3, 0, (num3 < 0) ? array3.Length : num3);
				text2 = text2 + " name=" + new string(text.Select((char c) => (c < '!' || c > '~' || c == '=') ? '_' : c).ToArray()) + " known_generation=" + ((!EneDram.Generation(text).HasValue) ? "false" : "true");
			}
			Emit(text2);
			return new CrasXField(array, array2, flag, flag2, text);
		}

		internal byte[] State()
		{
			byte[] array = new byte[4];
			Read(32800, array);
			return array;
		}

		private void Emit(string detail)
		{
			if (_modelEvidence != null)
			{
				_modelEvidence(detail);
			}
			else
			{
				CrasXEvidence(_addr, detail);
			}
		}

		internal void Summary(string result)
		{
			string[] array = new string[27]
			{
				"field=summary result=",
				result,
				" reads_requested=",
				_requested.ToString(),
				" reads_completed=",
				_completed.ToString(),
				" pointer_writes_requested=",
				_requested.ToString(),
				" pair_ms_total=",
				_pairTotalMs.ToString(),
				" pair_ms_max=",
				_pairMaxMs.ToString(),
				" last_pair_reg=",
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null
			};
			TxResult? lastResult = _lastResult;
			array[13] = ((!lastResult.HasValue) ? "none" : _lastReg.ToString("X4"));
			array[14] = " last_pair_tx=";
			array[15] = _lastResult?.ToString() ?? "none";
			array[16] = " ms=";
			array[17] = (_ctx.Clock.NowMs - _started).ToString();
			array[18] = " session_ms=";
			array[19] = ((_family._geilBudgetActive ? _family._geilSpentMs : (_family._ocpcBudgetActive ? _family._ocpcDiscoverySpentMs : _family._crasXSpentMs)) + Math.Max(0L, _ctx.Clock.NowMs - _family._crasXPassStart)).ToString();
			array[20] = " budget_ms=";
			array[21] = _family.IdentityBudgetMs.ToString();
			array[22] = " budget_scope=";
			array[23] = ((_family._ocpcBudgetActive || _family._geilBudgetActive) ? "pass" : "bus_session");
			array[24] = " pass_ms=";
			array[25] = Math.Max(0L, _ctx.Clock.NowMs - _family._crasXPassStart).ToString();
			array[26] = " remap=false";
			Emit(string.Concat(array));
		}
	}

	private sealed class IdentityReadBudget
	{
		internal int Used { get; private set; }

		internal bool TryAgain(SmbusDeviceHandle h, RgbDriverContext ctx, ushort register)
		{
			if (Used >= 2)
			{
				return false;
			}
			Used++;
			RgbLog.Once("ene:identity-retry:" + h.DeviceId + ":" + Used, "ene identity retry device=" + h.DeviceId + " register=0x" + register.ToString("X4") + " result=Aborted retry=" + Used + "/" + 2 + " scope=controller_identity pointer_reads_only=true");
			ctx.Clock.Sleep(10);
			return true;
		}
	}

	public const int DetectGapMs = 10;

	public const int IdentityRetryMs = 10;

	public const int RemapSettleMs = 5;

	public const int NameAttempts = 3;

	internal const string AbortIdentityIncomplete = "identity_incomplete";

	public const int ProbeBurst = 40;

	public const int ProbePauseMs = 500;

	internal const int CrasXBudgetMs = 15000;

	internal const int CrasXPairGapMs = 25;

	internal const int CrasXSlowPairMs = 100;

	internal const int CrasXConfigCaptureLength = 64;

	internal const int OcpcInitializationBudgetMs = 30000;

	internal const int OcpcDiscoveryLifetimeBudgetMs = 180000;

	internal const int OcpcDiscoveryMaxPasses = 12;

	internal const int GeilIdentityPassBudgetMs = 30000;

	internal const int GeilIdentitySessionBudgetMs = 60000;

	internal const string VColorXfinityPart = "TMXFCL2480838KS-DK";

	internal const string VColorXfinityForwardProfile = "vcolor-xfinity-ddr5-tmxfcl2480838ks-dk";

	public const string ReasonOk = "ok";

	public const string ReasonNoEne = "no_ene";

	public const string ReasonMixed = "mixed";

	public const string ReasonUnknown = "unknown";

	public const string ReasonVColorDdr4 = "vcolor_ddr4";

	private static readonly string[] NoRemapBoards = new string[3] { "B760 Pro RS", "X670E Steel Legend", "MPG Z690 CARBON WIFI" };

	private static readonly RgbDeviceCaps BindCaps = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);

	private readonly object _sync = new object();

	private readonly Dictionary<byte, SmbusDeviceHandle> _handles = new Dictionary<byte, SmbusDeviceHandle>();

	private readonly HashSet<byte> _givenUp = new HashSet<byte>();

	private readonly HashSet<byte> _failed = new HashSet<byte>();

	private readonly HashSet<byte> _reported = new HashSet<byte>();

	private bool _remapTried;

	private bool _familyOff;

	private int _probeReads;

	private readonly HashSet<byte> _xtreemHits = new HashSet<byte>();

	private bool _xtreemAllowed;

	private readonly HashSet<byte> _crasXCaptured = new HashSet<byte>();

	private long _crasXSpentMs;

	private long _crasXPassStart;

	private bool _crasXPass;

	private bool _ocpcBudgetActive;

	private int _ocpcDiscoveryPasses;

	private long _ocpcDiscoverySpentMs;

	private bool _geilBudgetActive;

	private bool _geilContinuationUsed;

	private long _geilSpentMs;

	private int _ocpcAttemptedSlots;

	private bool _ocpcInitQuarantined;

	private readonly HashSet<byte> _ocpcUnverifiedAssignments = new HashSet<byte>();

	private readonly bool _allowOcpcInitialization;

	private int IdentityBudgetMs
	{
		get
		{
			if (!_geilBudgetActive)
			{
				if (!_ocpcBudgetActive)
				{
					return 15000;
				}
				return 30000;
			}
			return 30000;
		}
	}

	public RgbFamily Family => RgbFamily.EneDram;

	public string? LastAbort { get; private set; }

	private IReadOnlyList<IRgbDevice> DetectModelCandidates(GuardedSmbus bus, RgbPlatformFacts facts, RgbDriverContext ctx, EneCandidateDramModels.Model model)
	{
		List<IRgbDevice> list = new List<IRgbDevice>();
		LastAbort = null;
		SmbusDimmGen smbusDimmGen = ((model.Generation == 4) ? SmbusDimmGen.Ddr4 : SmbusDimmGen.Ddr5);
		if (bus.Generation != smbusDimmGen || bus.Closed || _familyOff)
		{
			return list;
		}
		int count = facts.Smbios.Memory.Count;
		IEnumerable<int> first = Enumerable.Range(112, model.GeilFieldCohort ? 4 : 8);
		IEnumerable<int> second;
		if (model.Generation != 4)
		{
			IEnumerable<int> enumerable = Array.Empty<int>();
			second = enumerable;
		}
		else
		{
			second = Enumerable.Range(57, 5);
		}
		byte[] array = (from a in first.Concat(second)
			where a != 116 || !facts.Smbios.BoardManufacturer.Contains("gigabyte", StringComparison.OrdinalIgnoreCase)
			select (byte)a).ToArray();
		List<byte> list2 = new List<byte>();
		byte[] array2;
		lock (_sync)
		{
			array2 = _reported.ToArray();
		}
		bool flag = model.Generation == 4 && array.Length == 13;
		int num = 0;
		bus.BeginDetectionPass();
		if (model.GeilFieldCohort)
		{
			ModelEvidence(model, 0, "field=address_scan result=scope addresses=70-73 modules=2 default77_probed=false remap=false");
		}
		else if (!((IEnumerable<byte>)array).Contains((byte)116))
		{
			ModelEvidence(model, 116, "field=address_scan result=skipped reason=gigabyte_collision_guard reads=0 additional_io=0");
		}
		byte[] array3 = array;
		for (int num2 = 0; num2 < array3.Length; num2++)
		{
			byte addr = array3[num2];
			string text = SessionLatch(addr);
			if (text != null)
			{
				flag = false;
				ModelEvidence(model, addr, "field=address_scan result=skipped reason=" + text + " reads=0 additional_io=0");
				continue;
			}
			bool flag2 = true;
			List<byte> observed = new List<byte>(16);
			int attempts = 0;
			byte? lastAttempted = null;
			for (byte b = 160; b <= 175; b++)
			{
				string text2 = CrasXStop(bus, ctx);
				if (text2 != null)
				{
					LastAbort = "candidate_" + text2;
					ScanEvidence(text2, b, " complete_scan=false");
					ModelEvidence(model, addr, "field=signature result=" + text2 + " complete_scan=false");
					return list;
				}
				if (num > 0)
				{
					ctx.Clock.Sleep((num % 40 == 0) ? 500 : 10);
				}
				string text3 = CrasXStop(bus, ctx);
				if (text3 != null)
				{
					LastAbort = "candidate_" + text3;
					ScanEvidence(text3, b, " complete_scan=false");
					ModelEvidence(model, addr, "field=signature result=" + text3 + " complete_scan=false");
					return list;
				}
				long nowMs = ctx.Clock.NowMs;
				lastAttempted = b;
				attempts++;
				TxResult txResult = bus.Probe.ReadByteData(addr, b, out var value);
				num++;
				if (txResult == TxResult.Ok)
				{
					observed.Add(value);
				}
				bool flag3 = ctx.Clock.NowMs - nowMs >= 100;
				if (!flag3)
				{
					bool flag4 = (uint)txResult <= 1u;
					flag3 = !flag4;
				}
				if (flag3)
				{
					LastAbort = "candidate_" + ((txResult == TxResult.Ok) ? "slow" : txResult.ToString());
					ScanEvidence(txResult.ToString(), b, " complete_scan=false");
					ModelEvidence(model, addr, "field=signature result=" + txResult.ToString() + " elapsed_ms=" + (ctx.Clock.NowMs - nowMs) + " complete_scan=false");
					return list;
				}
				if (txResult == TxResult.Nack || value != b - 160)
				{
					flag2 = false;
					ScanEvidence((txResult == TxResult.Nack) ? "nack" : "signature_mismatch", b);
					break;
				}
			}
			if (flag2)
			{
				list2.Add(addr);
				ScanEvidence("standard_A0_AF", 175);
			}
			else if (OcpcInitializationModel(model) && _ocpcUnverifiedAssignments.Contains(addr))
			{
				_ocpcInitQuarantined = true;
				OcpcEvidence(model, "field=stage result=assigned_destination_signature_lost addr=" + addr.ToString("X2") + " initialization_quarantined=true automatic_retry_eligible=false");
			}
			void ScanEvidence(string result, byte register, string extra = "")
			{
				ModelEvidence(model, addr, "field=address_scan result=" + result + " at_reg=" + register.ToString("X2") + " last_attempted_reg=" + (lastAttempted?.ToString("X2") ?? "none") + " bytes=" + Convert.ToHexString(observed.ToArray()) + " reads_requested=" + attempts + " reads_completed=" + observed.Count + " signature_matched=" + ((result == "standard_A0_AF") ? "true" : "false") + " additional_io=0" + extra);
			}
		}
		if (list2.Union(array2).Count() > count)
		{
			ModelEvidence(model, 0, "field=summary result=controller_population_ambiguous signatures=" + list2.Count + " modules=" + count);
			return list;
		}
		if (list2.Count == 0)
		{
			ModelEvidence(model, 0, "field=summary result=no_standard_ene_signature modules=" + count + " reads=" + num + " remap=false");
		}
		array3 = list2.OrderBy((byte a) => (a == 119) ? 1 : 0).ToArray();
		for (int num2 = 0; num2 < array3.Length; num2++)
		{
			byte b2 = array3[num2];
			if (b2 == 119 && OcpcInitializationModel(model))
			{
				InitializeOcpcDefault(bus, facts, ctx, model, list2, array2, list, num);
				break;
			}
			if (b2 == 119 && (!flag || count != 1 || list2.Count != 1))
			{
				ModelEvidence(model, b2, "field=signature result=default_address_identity_deferred modules=" + count + " signatures=" + list2.Count + " pointer_writes_requested=0 remap=false reason=exclusive_controller_address_needed");
				continue;
			}
			bool flag5 = IdentifyModelCandidate(bus, ctx, model, b2, list, out string outcome, OcpcInitializationModel(model) && _ocpcUnverifiedAssignments.Contains(b2));
			if (OcpcInitializationModel(model) && _ocpcUnverifiedAssignments.Contains(b2))
			{
				if (flag5)
				{
					_ocpcUnverifiedAssignments.Remove(b2);
				}
				else if (!CrasXTransient(outcome))
				{
					_ocpcInitQuarantined = true;
					OcpcEvidence(model, "field=stage result=assigned_destination_identity_rejected addr=" + b2.ToString("X2") + " reason=" + outcome + " initialization_quarantined=true automatic_retry_eligible=false");
				}
			}
			if (!flag5 && (LastAbort != null || CrasXTransient(outcome)))
			{
				break;
			}
			if (flag5 && model.GeilFieldCohort)
			{
				string text4 = CrasXStop(bus, ctx);
				if (text4 != null)
				{
					LastAbort = "candidate_" + text4;
				}
				else if (!_geilContinuationUsed && list2.Any((byte a) => SessionLatch(a) == null))
				{
					_geilContinuationUsed = true;
					LastAbort = "candidate_stage_pending";
				}
				ModelEvidence(model, b2, "field=stage result=" + (LastAbort ?? "pass_complete") + " completed=independent_identity_complete incomplete_identity_cached=false automatic_retry_eligible=" + ((LastAbort == "candidate_stage_pending") ? "true" : "false"));
				break;
			}
			if (model.GeilFieldCohort)
			{
				break;
			}
			if (flag5 && OcpcInitializationModel(model) && OcpcObservedWorkPending(list2, count))
			{
				YieldOcpcStage(bus, ctx, model, "independent_identity_complete", b2);
				break;
			}
		}
		return list;
	}

	private bool OcpcObservedWorkPending(IEnumerable<byte> hits, int population)
	{
		lock (_sync)
		{
			if (_reported.Count >= population)
			{
				return false;
			}
		}
		return hits.Any((byte addr) => SessionLatch(addr) == null && (addr != 119 || (_allowOcpcInitialization && !_ocpcInitQuarantined && _ocpcAttemptedSlots != 15)));
	}

	private void YieldOcpcStage(GuardedSmbus bus, RgbDriverContext ctx, EneCandidateDramModels.Model model, string stage, byte address)
	{
		string text = CrasXStop(bus, ctx);
		if (text == null && _ocpcInitQuarantined)
		{
			text = "initialization_quarantined";
		}
		if (text == null && _ocpcDiscoveryPasses >= 12)
		{
			text = "lifetime_exhausted";
		}
		LastAbort = "candidate_" + (text ?? "stage_pending");
		OcpcEvidence(model, "field=stage result=" + (text ?? "stage_pending") + " completed=" + stage + " addr=" + address.ToString("X2") + " pass=" + _ocpcDiscoveryPasses + " max_passes=" + 12 + " incomplete_identity_cached=false automatic_retry_eligible=" + ((text == null) ? "true" : "false"));
	}

	private bool IdentifyModelCandidate(GuardedSmbus bus, RgbDriverContext ctx, EneCandidateDramModels.Model model, byte addr, List<IRgbDevice> devices, out string outcome, bool remapped = false)
	{
		outcome = "capture_already_attempted";
		string text = CrasXStop(bus, ctx);
		if (text != null)
		{
			outcome = text;
			LastAbort = "candidate_" + text;
			ModelEvidence(model, addr, "field=summary result=" + text);
			return false;
		}
		if (!_crasXCaptured.Add(addr))
		{
			return false;
		}
		string text2 = EneDramDevice.DeviceIdFor(addr);
		if (!TryBind(bus, addr, EneIdentityPolicy.Instance, text2, out SmbusDeviceHandle h, out string abortReason))
		{
			_crasXCaptured.Remove(addr);
			LastAbort = "candidate_" + abortReason;
			ModelEvidence(model, addr, "field=summary result=bind_refused reason=" + abortReason);
			outcome = abortReason;
			return false;
		}
		bool flag = false;
		bool flag2 = true;
		bool flag3;
		try
		{
			CrasXCapture crasXCapture = new CrasXCapture(this, bus, ctx, addr, h, (string detail) =>
			{
				ModelEvidence(model, addr, detail);
			});
			CrasXField crasXField = crasXCapture.Field("name", 4096, 16);
			CrasXField crasXField2 = crasXCapture.Field("micron_a", 4133, 6);
			CrasXField crasXField3 = crasXCapture.Field("micron_b", 4144, 6);
			CrasXField crasXField4 = crasXCapture.Field("config", 7168, 64);
			string name = crasXField.Name;
			(ushort, int)? tuple = ((name != null) ? EneDram.Generation(name) : (((ushort, int)?)null));
			string text3 = crasXCapture.Stop;
			if (text3 == null && (!crasXField.Stable || !tuple.HasValue || (model.Generation == 5 && crasXField.Name != "AUDA0-E6K5-0101")))
			{
				text3 = "firmware_not_accepted";
			}
			if (text3 == null && (!crasXField2.Stable || !crasXField3.Stable || crasXField2.First.AsSpan().SequenceEqual(EneDram.Micron) || crasXField3.First.AsSpan().SequenceEqual(EneDram.Micron)))
			{
				text3 = "micron_identity_excluded";
			}
			int leds = 0;
			if (text3 == null && (!crasXField4.Stable || !EneDram.ConfigSane(crasXField4.First, tuple.Value.Item2, out leds)))
			{
				text3 = "config_not_sane_or_stable";
			}
			if (text3 != null)
			{
				outcome = text3;
				flag2 = !CrasXTransient(text3);
				if (!flag2)
				{
					LastAbort = "candidate_" + text3;
				}
				crasXCapture.Summary(text3);
				flag3 = !flag2;
				if (flag3)
				{
					DeviceHealthState health = h.Health;
					bool flag4 = (uint)(health - 3) <= 1u;
					flag3 = flag4;
				}
				if (flag3)
				{
					ModelEvidence(model, addr, "field=retry device_health=" + h.Health.ToString() + " retry_requires_io_amnesty=true automatic_retry_eligible=false");
				}
				flag3 = false;
			}
			else
			{
				crasXCapture.State();
				string text4 = crasXCapture.Stop ?? CrasXStop(bus, ctx);
				if (text4 != null)
				{
					outcome = text4;
					flag2 = !CrasXTransient(text4);
					if (!flag2)
					{
						LastAbort = "candidate_" + text4;
					}
					crasXCapture.Summary(text4);
					bool flag4 = !flag2;
					if (flag4)
					{
						DeviceHealthState health = h.Health;
						bool flag5 = (uint)(health - 3) <= 1u;
						flag4 = flag5;
					}
					if (flag4)
					{
						ModelEvidence(model, addr, "field=retry device_health=" + h.Health.ToString() + " retry_requires_io_amnesty=true automatic_retry_eligible=false");
					}
					flag3 = false;
				}
				else
				{
					crasXCapture.Summary("validated_for_control");
					h.Promote(new EneDirectPolicy(tuple.Value.Item1, leds, xtreem: false, 5), 2);
					flag = true;
					int value = ((addr != 119) ? EneDramDevice.ZoneIndexFor(addr) : 0);
					string text5 = "ene model_candidate model=" + model.Part + " device=" + text2 + " addr=" + addr.ToString("X2") + " firmware=" + crasXField.Name + " leds=" + leds + " config_exact64=true controller_identity=verified physical_output=unverified physical_orientation=unverified remap=" + (remapped ? "true" : "false") + " save=false";
					devices.Add(new EneDramDevice(h, ctx.Clock, model.Display, leds, tuple.Value.Item1, text5, value, model.Generation == 5));
					lock (_sync)
					{
						_reported.Add(addr);
					}
					RgbLog.Once("ene:model-promoted:" + text2, text5 + " promoted=true data_writes=0");
					outcome = "validated_for_control";
					flag3 = true;
				}
			}
		}
		finally
		{
			if (!flag)
			{
				if (flag2)
				{
					GiveUp(addr);
				}
				else
				{
					_crasXCaptured.Remove(addr);
				}
				bus.RemovePermit(addr);
			}
		}
		return flag3;
	}

	private static void ModelEvidence(EneCandidateDramModels.Model model, byte addr, string detail)
	{
		EneEvidence("model:" + model.Part + ":" + addr.ToString("X2"), "ene:model:" + model.Part + ":" + addr.ToString("X2") + ":" + detail, "ene model_candidate evidence model=" + model.Part + " class=" + model.Class + " addr=" + addr.ToString("X2") + " " + detail + " data_writes=0 promoted=false", detail);
	}

	private static bool EneEvidence(string scope, string onceKey, string line, string detail)
	{
		string text = Value(detail, "field");
		string text2;
		bool flag;
		switch (text)
		{
		case "config":
			text2 = "config";
			break;
		case "signature":
		case "address_scan":
			flag = true;
			goto IL_0043;
		default:
			{
				flag = false;
				goto IL_0043;
			}
			IL_0043:
			text2 = (flag ? "address_scan" : "controller_identity");
			break;
		}
		string text3 = text2;
		string text4 = ((text == "slot") ? (text + ":" + Value(detail, "slot") + ":" + Value(detail, "result")) : text);
		return RgbLog.Evidence("support/" + text3 + ":" + scope + ":" + text4, onceKey, line);
		static string Value(string text5, string key)
		{
			string[] array = text5.Split(' ', StringSplitOptions.RemoveEmptyEntries);
			foreach (string text6 in array)
			{
				if (text6.StartsWith(key + "=", StringComparison.Ordinal))
				{
					string text7 = text6;
					int num = key.Length + 1;
					return text7.Substring(num, text7.Length - num);
				}
			}
			return "unknown";
		}
	}

	internal static bool VColorXfinityForward(SmbiosInfo? smbios, string? name, ushort colourBase, ReadOnlySpan<byte> firstConfig, ReadOnlySpan<byte> secondConfig)
	{
		if (!(name != "AUDA0-E6K5-0101") && colourBase == 33024 && firstConfig.Length == 35 && secondConfig.Length == 35 && firstConfig.SequenceEqual(secondConfig) && EneDram.ConfigSane(firstConfig, 8, out var leds, allowUnnamed: true) && leds == 8)
		{
			IReadOnlyList<SmbiosMemory> readOnlyList = smbios?.Memory;
			if (readOnlyList != null && readOnlyList.Count > 0)
			{
				return readOnlyList.All((SmbiosMemory m) => m.MemoryType == 34 && m.FormFactor == 9 && EneBrands.Of(m) == EneBrand.VColor && string.Equals(m.PartNumber?.Trim(), "TMXFCL2480838KS-DK", StringComparison.OrdinalIgnoreCase));
			}
		}
		return false;
	}

	public bool PreGate(RgbPlatformFacts facts, out string reason)
	{
		EneBrand brand;
		return Gate(facts?.Smbios, out reason, out brand) != Path.None;
	}

	internal static Path Gate(SmbiosInfo? smbios, out string reason, out EneBrand brand)
	{
		brand = EneBrand.None;
		IReadOnlyList<SmbiosMemory> readOnlyList = smbios?.Memory;
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			reason = "unknown";
			return Path.None;
		}
		if (KlevvDramModels.IsCrasXPopulation(smbios))
		{
			brand = EneBrand.Klevv;
			reason = "ok";
			return Path.Ddr4;
		}
		if (EneCandidateDramModels.TryPopulation(smbios, out EneCandidateDramModels.Model model))
		{
			reason = "ok";
			if (model.Generation != 4)
			{
				return Path.Ddr5;
			}
			return Path.Ddr4;
		}
		List<EneBrand> list = readOnlyList.Select(EneBrands.Of).ToList();
		if (list.All((EneBrand b) => b == EneBrand.None))
		{
			reason = "no_ene";
			return Path.None;
		}
		if (list.Any((EneBrand b) => b == EneBrand.None) || readOnlyList.Any(PatriotDram.IsPatriotLooking))
		{
			reason = "mixed";
			return Path.None;
		}
		brand = ((list.Distinct().Count() == 1) ? list[0] : EneBrand.None);
		if (list.Contains(EneBrand.Kingmax) && !DramIdentity.KingmaxArchonPopulation(smbios))
		{
			reason = "kingmax_model_or_mix";
			return Path.None;
		}
		if (list.Contains(EneBrand.Klevv) && (brand != EneBrand.Klevv || !readOnlyList.All(KlevvDramModels.Candidate)))
		{
			reason = "klevv_model_or_mix";
			return Path.None;
		}
		SmbusDimmGen smbusDimmGen = SmbusDimm.FromSmbios(smbios);
		foreach (SmbiosMemory item in readOnlyList)
		{
			string text = item.PartNumber?.Trim() ?? "";
			if (EneBrands.Of(item) == EneBrand.GSkill && ((text.StartsWith("F4-", StringComparison.OrdinalIgnoreCase) && item.MemoryType != 26) || (text.StartsWith("F5-", StringComparison.OrdinalIgnoreCase) && item.MemoryType != 34)))
			{
				smbusDimmGen = SmbusDimmGen.Unknown;
			}
		}
		switch (smbusDimmGen)
		{
		case SmbusDimmGen.Ddr4:
			if (list.Contains(EneBrand.VColor))
			{
				reason = "vcolor_ddr4";
				return Path.None;
			}
			reason = "ok";
			return Path.Ddr4;
		case SmbusDimmGen.Ddr5:
			reason = "ok";
			return Path.Ddr5;
		default:
			reason = "unknown";
			return Path.None;
		}
	}

	public static string? SmbiosClass(SmbiosInfo? smbios)
	{
		IReadOnlyList<SmbiosMemory> readOnlyList = smbios?.Memory;
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			return null;
		}
		if (EneCandidateDramModels.TryPopulation(smbios, out EneCandidateDramModels.Model model))
		{
			return model.Class;
		}
		if (DramIdentity.KingmaxArchonPopulation(smbios))
		{
			return "kingmax_archon_ddr5";
		}
		List<EneBrand> list = readOnlyList.Select(EneBrands.Of).ToList();
		EneBrand brand;
		if (list.Contains(EneBrand.Klevv))
		{
			if (KlevvDramModels.IsCrasXPopulation(smbios))
			{
				return "klevv_ddr4";
			}
			if (Gate(smbios, out string _, out brand) != Path.Ddr5)
			{
				return "klevv_other";
			}
			return "klevv_ddr5";
		}
		if (list.All((EneBrand b) => b == EneBrand.None))
		{
			return null;
		}
		List<EneBrand> list2 = list.Where((EneBrand b) => b != EneBrand.None).Distinct().ToList();
		string text = ((list2.Count == 1) ? EneBrands.Wire(list2[0]) : "ene");
		Path path = Gate(smbios, out string reason2, out brand);
		if (reason2 == "vcolor_ddr4")
		{
			return "vcolor_ddr4";
		}
		return path switch
		{
			Path.Ddr4 => text + "_ddr4", 
			Path.Ddr5 => text + "_ddr5", 
			_ => text + "_mixed", 
		};
	}

	public IReadOnlyList<IRgbDevice> Detect(GuardedSmbus bus, RgbPlatformFacts facts, RgbDriverContext ctx)
	{
		if (bus == null || (object)facts == null || ctx == null)
		{
			return DetectCore(bus, facts, ctx);
		}
		if (!KlevvDramModels.IsCrasXPopulation(facts.Smbios) && !EneCandidateDramModels.TryPopulation(facts.Smbios, out EneCandidateDramModels.Model _))
		{
			return DetectCore(bus, facts, ctx);
		}
		bool flag = EneCandidateDramModels.TryPopulation(facts.Smbios, out EneCandidateDramModels.Model model2) && OcpcInitializationModel(model2);
		bool flag2 = model2?.GeilFieldCohort ?? false;
		if ((flag | flag2) && !bus.Closed && !bus.Paused && OcpcPopulationReported(facts.Smbios.Memory.Count))
		{
			LastAbort = null;
			return Array.Empty<IRgbDevice>();
		}
		bool flag3 = flag && _allowOcpcInitialization;
		if (flag3 && (_ocpcDiscoveryPasses >= 12 || _ocpcDiscoverySpentMs >= 180000))
		{
			LastAbort = "candidate_lifetime_exhausted";
			OcpcEvidence(model2, "field=stage result=lifetime_exhausted passes=" + _ocpcDiscoveryPasses + " max_passes=" + 12 + " lifetime_ms=" + _ocpcDiscoverySpentMs + " lifetime_budget_ms=" + 180000 + " additional_io=0 automatic_retry_eligible=false");
			return Array.Empty<IRgbDevice>();
		}
		_crasXPass = true;
		_ocpcBudgetActive = flag;
		_geilBudgetActive = flag2;
		_crasXPassStart = ctx.Clock.NowMs;
		bool flag4 = false;
		try
		{
			if (flag | flag2)
			{
				string text = CrasXStop(bus, ctx);
				if (text != null)
				{
					LastAbort = "candidate_" + text;
					return Array.Empty<IRgbDevice>();
				}
			}
			if (flag3 && bus.Generation == SmbusDimmGen.Ddr4 && !_familyOff)
			{
				_ocpcDiscoveryPasses++;
				flag4 = true;
			}
			return DetectCore(bus, facts, ctx);
		}
		finally
		{
			long num = Math.Max(0L, ctx.Clock.NowMs - _crasXPassStart);
			if (flag)
			{
				if (flag4)
				{
					_ocpcDiscoverySpentMs += num;
				}
				OcpcEvidence(model2, "field=stage result=" + (LastAbort ?? "pass_complete") + " pass=" + _ocpcDiscoveryPasses + " max_passes=" + 12 + " pass_ms=" + num + " pass_budget_ms=" + 30000 + " lifetime_ms=" + _ocpcDiscoverySpentMs + " lifetime_budget_ms=" + 180000 + " lifetime_scope=" + (flag3 ? "experimental_initializer" : "not_applicable_independent_identity") + " automatic_retry_eligible=" + ((LastAbort == "candidate_stage_pending") ? "true" : "false"));
			}
			else if (flag2)
			{
				_geilSpentMs += num;
				ModelEvidence(model2, 0, "field=stage result=" + (LastAbort ?? "pass_complete") + " pass_ms=" + num + " pass_budget_ms=" + 30000 + " session_ms=" + _geilSpentMs + " session_budget_ms=" + 60000 + " budget_scope=bus_session automatic_retry_eligible=" + ((LastAbort == "candidate_stage_pending") ? "true" : "false"));
			}
			else
			{
				_crasXSpentMs += num;
			}
			_crasXPass = false;
			_ocpcBudgetActive = false;
			_geilBudgetActive = false;
		}
	}

	private bool OcpcPopulationReported(int population)
	{
		lock (_sync)
		{
			return population > 0 && _reported.Count >= population && _reported.All((byte addr) =>
			{
				bool flag = _handles.TryGetValue(addr, out SmbusDeviceHandle value);
				if (flag)
				{
					DeviceHealthState health = value.Health;
					bool flag2 = (uint)(health - 1) <= 1u;
					flag = flag2;
				}
				return flag;
			});
		}
	}

	private IReadOnlyList<IRgbDevice> DetectCore(GuardedSmbus bus, RgbPlatformFacts facts, RgbDriverContext ctx)
	{
		LastAbort = null;
		if (bus == null || (object)facts == null || ctx == null)
		{
			return Array.Empty<IRgbDevice>();
		}
		if (EneCandidateDramModels.TryPopulation(facts.Smbios, out EneCandidateDramModels.Model model))
		{
			return DetectModelCandidates(bus, facts, ctx, model);
		}
		Path path = Gate(facts.Smbios, out string reason, out EneBrand brand);
		int num;
		switch (path)
		{
		case Path.None:
			RgbLog.Once("ene:detect:gate:" + reason, "ene: detect skipped, smbios gate " + reason);
			return Array.Empty<IRgbDevice>();
		default:
			num = 2;
			break;
		case Path.Ddr4:
			num = 1;
			break;
		}
		SmbusDimmGen smbusDimmGen = (SmbusDimmGen)num;
		if (bus.Generation != smbusDimmGen && (smbusDimmGen != SmbusDimmGen.Ddr5 || !SmbusDimm.IsDdr5(bus.Generation)))
		{
			RgbLog.Once("ene:detect:gen", "ene: detect skipped, bus generation " + bus.Generation.ToString() + " != " + smbusDimmGen);
			return Array.Empty<IRgbDevice>();
		}
		if (_familyOff)
		{
			RgbLog.Once("ene:detect:off", "ene: family off for this session after a remap anomaly");
			return Array.Empty<IRgbDevice>();
		}
		if (bus.Closed)
		{
			LastAbort = "closed";
			return Array.Empty<IRgbDevice>();
		}
		int num2 = KlevvDramModels.CrasXModuleCount(facts.Smbios);
		bool flag = num2 > 0;
		if (flag)
		{
			string text = CrasXStop(bus, ctx);
			if (text != null)
			{
				LastAbort = "crasx_" + text;
				CrasXEvidence(0, "field=summary result=" + text + " reads_requested=0 reads_completed=0 pointer_writes_requested=0");
				return Array.Empty<IRgbDevice>();
			}
		}
		string text2 = ((brand == EneBrand.None) ? "RAM" : EneBrands.Display(brand));
		bool flag2 = facts.Smbios.BoardManufacturer.Contains("gigabyte", StringComparison.OrdinalIgnoreCase);
		List<byte> list = new List<byte>();
		for (byte b = 112; b <= 119; b++)
		{
			if (!((b == 116) & flag2) || (path != Path.Ddr4 && brand != EneBrand.Kingmax))
			{
				list.Add(b);
			}
		}
		if (path == Path.Ddr4)
		{
			for (byte b2 = 57; b2 <= 61; b2++)
			{
				list.Add(b2);
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		List<byte> list2 = new List<byte>();
		_xtreemHits.Clear();
		_xtreemAllowed = path == Path.Ddr4 && brand == EneBrand.TeamGroup;
		List<IRgbDevice> list3 = new List<IRgbDevice>();
		bool flag3 = false;
		bool flag4 = list.Count == 13;
		_probeReads = 0;
		bus.BeginDetectionPass();
		foreach (byte item in list)
		{
			if (flag)
			{
				string text3 = CrasXStop(bus, ctx);
				if (text3 != null)
				{
					flag4 = false;
					LastAbort = "crasx_" + text3;
					CrasXEvidence(item, "field=signature result=" + text3 + " reads_requested=0 reads_completed=0 pointer_writes_requested=0");
					break;
				}
			}
			string text4 = SessionLatch(item);
			if (text4 != null)
			{
				flag4 = false;
				stringBuilder.Append(' ').Append(item.ToString("X2")).Append('=')
					.Append(text4);
				continue;
			}
			if (flag3)
			{
				ctx.Clock.Sleep(10);
			}
			flag3 = true;
			Step step = Signature(bus, ctx, item, out string note);
			if (step == Step.Abort)
			{
				return AbortPass(note, item, stringBuilder);
			}
			if (note.StartsWith("io:", StringComparison.Ordinal))
			{
				flag4 = false;
			}
			stringBuilder.Append(' ').Append(item.ToString("X2")).Append('=')
				.Append(note);
			if (step == Step.Value)
			{
				list2.Add(item);
			}
		}
		int num3;
		if (((flag && path == Path.Ddr4) & flag4) && LastAbort == null)
		{
			IReadOnlyList<SmbiosMemory> memory = facts.Smbios.Memory;
			if (memory != null && memory.Count == 1 && KlevvDramModels.CrasXCandidate(memory[0]) && list2.Count == 1)
			{
				num3 = ((list2[0] == 119) ? 1 : 0);
				goto IL_03bb;
			}
		}
		num3 = 0;
		goto IL_03bb;
		IL_03bb:
		bool flag5 = (byte)num3 != 0;
		if (list2.Contains(119))
		{
			if (flag)
			{
				if (flag5)
				{
					CrasXEvidence(119, "field=signature result=default_address_singleton_candidate scope=exact_singleton_sole_signature logical_zone=0 physical_slot=unknown signature_scan_complete=true reads_requested=16 reads_completed=16 pointer_writes_requested=0 remap=false");
				}
				else
				{
					CrasXEvidence(119, "field=signature result=default_address_identity_deferred modules=" + facts.Smbios.Memory.Count + " ene_hits=" + list2.Count + " signature_scan_complete=" + (flag4 ? "true" : "false") + " reads_requested=16 reads_completed=16 pointer_writes_requested=0 remap=false reason=" + ((!flag4) ? "incomplete_address_scan" : ((facts.Smbios.Memory.Count != 1) ? "shared_dimm_population" : "multiple_controller_hits")) + " identity_required=exclusive_controller_address slot_protocol=unverified");
					if (flag4)
					{
						GiveUp(119);
					}
				}
			}
			else if (path == Path.Ddr5)
			{
				RgbLog.Once("ene:ddr5-77", "ene: signature at 0x77 on ddr5, needs remap, not supported on ddr5 (zero writes)");
			}
			else
			{
				if (RemapOnce(bus, facts, ctx, text2, brand, list2, list3, stringBuilder) == Step.Abort)
				{
					return AbortPass(LastAbort ?? "bug", 119, stringBuilder, list3);
				}
				if (_familyOff)
				{
					return list3;
				}
			}
		}
		foreach (byte addr in list2)
		{
			if ((addr != 119 || flag5) && !list3.Any((IRgbDevice d) => d is EneDramDevice eneDramDevice2 && eneDramDevice2.Address == addr))
			{
				if (flag && _crasXCaptured.Count >= num2)
				{
					CrasXEvidence(addr, "field=summary result=module_cap module_cap=" + num2 + " reads_requested=0 reads_completed=0 pointer_writes_requested=0");
					break;
				}
				if ((flag ? IdentifyCrasX(bus, ctx, addr, text2, out EneDramDevice device, out string abortReason, (addr != 119) ? ZoneFor(addr, list2, path) : 0, flag5) : Identify(bus, ctx, addr, path, text2, brand, out device, out abortReason, ZoneFor(addr, list2, path), facts.Smbios)) == Step.Abort)
				{
					return AbortPass(abortReason, addr, stringBuilder, list3);
				}
				if (device != null)
				{
					list3.Add(device);
				}
				else
				{
					stringBuilder.Append(" ").Append(addr.ToString("X2")).Append(":x");
				}
				if (flag && LastAbort != null)
				{
					break;
				}
			}
		}
		lock (_sync)
		{
			foreach (IRgbDevice item2 in list3)
			{
				if (item2 is EneDramDevice eneDramDevice)
				{
					_reported.Add(eneDramDevice.Address);
				}
			}
		}
		RgbLog.Once("ene:scan", "ene: scan path=" + path.ToString() + " brand=" + text2 + stringBuilder);
		return list3;
	}

	private TxResult ProbeRead(GuardedSmbus bus, RgbDriverContext ctx, byte addr, byte reg, out byte value)
	{
		value = 0;
		if (!ctx.CanDetectRam())
		{
			return TxResult.Held;
		}
		if (_crasXPass)
		{
			string text = CrasXStop(bus, ctx);
			if (text != null)
			{
				CrasXEvidence(addr, "field=signature result=" + text + " last_pair_reg=" + reg.ToString("X2") + " reads_requested=0 reads_completed=0 pointer_writes_requested=0");
				return TxResult.Held;
			}
		}
		if (_probeReads > 0 && _probeReads % 40 == 0)
		{
			ctx.Clock.Sleep(500);
		}
		if (!ctx.CanDetectRam())
		{
			return TxResult.Held;
		}
		if (_crasXPass)
		{
			string text2 = CrasXStop(bus, ctx);
			if (text2 != null)
			{
				CrasXEvidence(addr, "field=signature result=" + text2 + " last_pair_reg=" + reg.ToString("X2") + " reads_requested=0 reads_completed=0 pointer_writes_requested=0");
				return TxResult.Held;
			}
		}
		_probeReads++;
		TxResult result = bus.Probe.ReadByteData(addr, reg, out value);
		if (!ctx.CanDetectRam())
		{
			return TxResult.Held;
		}
		return result;
	}

	private Step Signature(GuardedSmbus bus, RgbDriverContext ctx, byte addr, out string note)
	{
		for (byte b = 160; b <= 175; b++)
		{
			TxResult txResult = ProbeRead(bus, ctx, addr, b, out var value);
			switch (txResult)
			{
			case TxResult.Ok:
				if (value != b - 160)
				{
					if (b == 160 && value == 32 && _xtreemAllowed)
					{
						return XtreemSignature(bus, ctx, addr, out note);
					}
					note = "sig" + b.ToString("X2") + ":" + value.ToString("X2");
					return Step.Absent;
				}
				break;
			case TxResult.Nack:
				note = ((b == 160) ? "nak" : ("nak@" + b.ToString("X2")));
				return Step.Absent;
			case TxResult.Timeout:
				if (bus.ConsecutiveMutexTimeouts > 0 || bus.Paused)
				{
					note = "mutex";
					return Step.Abort;
				}
				goto case TxResult.Busy;
			case TxResult.Busy:
			case TxResult.BusError:
				note = "io:" + txResult;
				return Step.Absent;
			default:
				note = AbortReasonFor(txResult);
				return Step.Abort;
			}
		}
		note = "ene";
		return Step.Value;
	}

	private Step XtreemSignature(GuardedSmbus bus, RgbDriverContext ctx, byte addr, out string note)
	{
		for (byte b = 144; b <= 159; b++)
		{
			TxResult txResult = ProbeRead(bus, ctx, addr, b, out var value);
			if (txResult != TxResult.Ok || value != b - 128)
			{
				bool flag = (((uint)(txResult - 9) <= 1u || txResult == TxResult.TransportClosed) ? true : false);
				if (flag || (txResult == TxResult.Timeout && (bus.ConsecutiveMutexTimeouts > 0 || bus.Paused)))
				{
					note = AbortReasonFor(txResult);
					return Step.Abort;
				}
				note = "xt" + b.ToString("X2") + ":" + ((txResult == TxResult.Ok) ? value.ToString("X2") : txResult.ToString());
				return Step.Absent;
			}
		}
		_xtreemHits.Add(addr);
		note = "xtreem";
		return Step.Value;
	}

	private static string AbortReasonFor(TxResult r)
	{
		return r switch
		{
			TxResult.Timeout => "mutex", 
			TxResult.Held => "held", 
			TxResult.TransportClosed => "closed", 
			TxResult.RateLimited => "rate", 
			TxResult.Aborted => "identity_incomplete", 
			_ => "bug", 
		};
	}

	internal static int ZoneFor(byte addr, IReadOnlyCollection<byte> hits, Path path)
	{
		if (addr < 112)
		{
			return EneDramDevice.ZoneIndexFor(addr);
		}
		if (path == Path.Ddr5 && addr >= 116 && !hits.Contains((byte)(addr - 4)))
		{
			return addr - 116;
		}
		return addr - 112;
	}

	private string? CrasXStop(GuardedSmbus bus, RgbDriverContext ctx)
	{
		long num = (_crasXPass ? Math.Max(0L, ctx.Clock.NowMs - _crasXPassStart) : 0);
		if (_geilBudgetActive)
		{
			if (_geilSpentMs + num >= 60000)
			{
				return "session_budget";
			}
			if (num >= 30000)
			{
				return "budget";
			}
		}
		else if (_ocpcBudgetActive)
		{
			if (_allowOcpcInitialization && _ocpcDiscoverySpentMs + num >= 180000)
			{
				return "lifetime_exhausted";
			}
			if (num >= 30000)
			{
				return "budget";
			}
		}
		else if (_crasXSpentMs + num >= 15000)
		{
			return "budget";
		}
		if (bus.Closed || bus.Paused)
		{
			return "bus_closed_or_paused";
		}
		if (!ctx.CanDetectRam())
		{
			return "held";
		}
		HoldGate hold = ctx.Hold;
		if (hold != null && hold.Policy != RgbPolicy.Animate)
		{
			return "held";
		}
		return null;
	}

	private static void CrasXEvidence(byte addr, string detail)
	{
		EneEvidence("crasx:" + addr.ToString("X2"), "ene:crasx:" + addr.ToString("X2") + ":" + detail, "ene crasx evidence model=KD48GU880-32A160X addr=" + addr.ToString("X2") + " " + detail + " data_writes=0 promoted=false", detail);
	}

	private Step IdentifyCrasX(GuardedSmbus bus, RgbDriverContext ctx, byte addr, string display, out EneDramDevice? device, out string abortReason, int zoneIndex, bool allowDefaultControl)
	{
		device = null;
		abortReason = "";
		if ((addr == 119 && !allowDefaultControl) || !_crasXCaptured.Add(addr))
		{
			return Step.Value;
		}
		string text = EneDramDevice.DeviceIdFor(addr);
		if (!TryBind(bus, addr, EneIdentityPolicy.Instance, text, out SmbusDeviceHandle h, out abortReason))
		{
			CrasXEvidence(addr, "field=summary result=bind_refused reads_requested=0 reads_completed=0 pointer_writes_requested=0");
			GiveUp(addr);
			return Step.Value;
		}
		bool flag = true;
		try
		{
			CrasXCapture crasXCapture = new CrasXCapture(this, bus, ctx, addr, h);
			CrasXField crasXField = crasXCapture.Field("name", 4096, 16);
			CrasXField crasXField2 = crasXCapture.Field("micron_a", 4133, 6);
			CrasXField crasXField3 = crasXCapture.Field("micron_b", 4144, 6);
			CrasXField crasXField4 = crasXCapture.Field("config", 7168, 64);
			string text2 = crasXCapture.Stop;
			string name = crasXField.Name;
			(ushort, int)? tuple = ((name != null) ? EneDram.Generation(name) : (((ushort, int)?)null));
			if (text2 == null && (!crasXField.Stable || !tuple.HasValue))
			{
				text2 = "firmware_not_accepted";
			}
			if (text2 == null && (!crasXField2.Stable || !crasXField3.Stable))
			{
				text2 = "micron_identity_unstable";
			}
			if (text2 == null && (crasXField2.First.AsSpan().SequenceEqual(EneDram.Micron) || crasXField3.First.AsSpan().SequenceEqual(EneDram.Micron)))
			{
				text2 = "micron_excluded";
			}
			int leds = 0;
			if (text2 == null && (!crasXField4.Complete || !crasXField4.First.AsSpan(0, 35).SequenceEqual(crasXField4.Second.AsSpan(0, 35)) || !EneDram.ConfigSane(crasXField4.First, tuple.Value.Item2, out leds)))
			{
				text2 = "config_not_sane";
			}
			if (text2 != null)
			{
				flag = !CrasXTransient(text2);
				if (!flag)
				{
					LastAbort = (abortReason = "crasx_" + text2);
				}
				crasXCapture.Summary(text2);
				return Step.Value;
			}
			byte[] b = crasXCapture.State();
			string stop = crasXCapture.Stop;
			if (stop != null)
			{
				flag = !CrasXTransient(stop);
				if (!flag)
				{
					LastAbort = (abortReason = "crasx_" + stop);
				}
				crasXCapture.Summary(stop);
				return Step.Value;
			}
			crasXCapture.Summary("validated_for_control");
			h.Promote(new EneDirectPolicy(tuple.Value.Item1, leds, xtreem: false, 5), 2);
			string fieldLine = "ene " + text + " addr=0x" + addr.ToString("X2") + " path=Ddr4 brand=" + display + " name=" + crasXField.Name + " leds=" + leds + " base=0x" + tuple.Value.Item1.ToString("X4") + " state=" + Hex(b, 0, 4) + " driven zone=" + zoneIndex + ((addr == 119) ? " scope=exact_singleton_default77 physical_slot=unknown remap=false" : "");
			device = new EneDramDevice(h, ctx.Clock, display, leds, tuple.Value.Item1, fieldLine, zoneIndex);
			return Step.Value;
		}
		catch (InvalidOperationException ex)
		{
			CrasXEvidence(addr, "field=summary result=promote_refused detail=" + Printable(ex.Message));
			return Step.Value;
		}
		finally
		{
			if (device == null)
			{
				if (flag)
				{
					GiveUp(addr);
				}
				else
				{
					_crasXCaptured.Remove(addr);
				}
				bus.RemovePermit(addr);
			}
		}
	}

	private static bool CrasXTransient(string reason)
	{
		switch (reason)
		{
		case "io_RateLimited":
		case "session_budget":
		case "io_TransportClosed":
		case "lifetime_exhausted":
		case "io_Aborted":
		case "io_Timeout":
		case "budget":
		case "held":
		case "bus_closed_or_paused":
		case "io_Held":
			return true;
		default:
			return false;
		}
	}

	private Step Identify(GuardedSmbus bus, RgbDriverContext ctx, byte addr, Path path, string display, EneBrand brand, out EneDramDevice? device, out string abortReason, int? zoneIndex = null, SmbiosInfo? smbios = null)
	{
		device = null;
		abortReason = "";
		if (!ctx.CanDetectRam())
		{
			abortReason = "held";
			return Step.Abort;
		}
		try
		{
			return IdentifyCore(bus, ctx, addr, path, display, brand, out device, out abortReason, zoneIndex, smbios);
		}
		finally
		{
			if (device == null)
			{
				bus.RemovePermit(addr);
			}
		}
	}

	private Step IdentifyCore(GuardedSmbus bus, RgbDriverContext ctx, byte addr, Path path, string display, EneBrand brand, out EneDramDevice? device, out string abortReason, int? zoneIndex, SmbiosInfo? smbios)
	{
		device = null;
		abortReason = "";
		string text = EneDramDevice.DeviceIdFor(addr);
		if (_xtreemHits.Contains(addr))
		{
			return IdentifyXtreem(bus, ctx, addr, display, out device, out abortReason, zoneIndex);
		}
		if (!TryBind(bus, addr, EneIdentityPolicy.Instance, text, out SmbusDeviceHandle h, out abortReason))
		{
			return Step.Abort;
		}
		IdentityReadBudget budget = new IdentityReadBudget();
		string text2 = ReadName(h, ctx, out var r, budget);
		if (r != TxResult.Ok)
		{
			return IoOutcome(h, r, out abortReason);
		}
		(ushort, int)? tuple = ((text2 == null) ? (((ushort, int)?)null) : EneDram.Generation(text2));
		if (text2 == null || !tuple.HasValue || (path == Path.Ddr5 && text2 != "AUDA0-E6K5-0101"))
		{
			GiveUp(addr);
			RgbLog.Once("ene:name:" + text, "ene " + text + ": name \"" + Printable(text2) + "\" not accepted on " + path.ToString() + ", not driven");
			return Step.Value;
		}
		byte[] array = new byte[6];
		byte[] array2 = new byte[6];
		r = ReadRegs(h, ctx, 4133, array, budget);
		if (r == TxResult.Ok)
		{
			r = ReadRegs(h, ctx, 4144, array2, budget);
		}
		if (r != TxResult.Ok)
		{
			return IoOutcome(h, r, out abortReason);
		}
		if (array.AsSpan().SequenceEqual(EneDram.Micron) || array2.AsSpan().SequenceEqual(EneDram.Micron))
		{
			GiveUp(addr);
			RgbLog.Once("ene:micron:" + text, "ene " + text + ": micron marker, not driven");
			return Step.Value;
		}
		int num = ((brand == EneBrand.Kingmax) ? 64 : 35);
		byte[] array3 = new byte[num];
		byte[] array4 = new byte[num];
		r = ReadRegs(h, ctx, 7168, array3, budget);
		if (r == TxResult.Ok)
		{
			r = ReadRegs(h, ctx, 7168, array4, budget);
		}
		if (r != TxResult.Ok)
		{
			return IoOutcome(h, r, out abortReason);
		}
		bool flag = array3.AsSpan().SequenceEqual(array4);
		bool flag2 = EneDram.ConfigSane(array3, tuple.Value.Item2, out var leds, brand == EneBrand.VColor);
		if (brand == EneBrand.Kingmax)
		{
			flag2 = flag2 && EneDram.KingmaxArchonConfigMatches(smbios, text2, array3, out leds);
		}
		bool flag3 = false;
		if (flag && !flag2 && path == Path.Ddr5 && brand == EneBrand.TeamGroup && EneDram.TryTeamDdr5AudaZone10(smbios, text2, array3, out var leds2))
		{
			leds = leds2;
			flag2 = true;
			flag3 = true;
		}
		if (!flag || !flag2)
		{
			GiveUp(addr);
			RgbLog.Once("ene:cfg:" + text, "ene " + text + ": config not sane leds=" + array3[2] + " zones=" + Hex(array3, 3, 8) + " ch=" + Hex(array3, 19, 8) + ", not driven profile=" + text2 + " path=" + path.ToString() + " max_leds=" + tuple.Value.Item2 + " config_consistent=" + (array3.AsSpan().SequenceEqual(array4) ? "true" : "false") + " config_first=" + Convert.ToHexString(array3) + " config_second=" + Convert.ToHexString(array4) + ((brand == EneBrand.Kingmax) ? " required_profile=kingmax_archon_ddr5_auda8_exact data_writes=0 promoted=false" : ""));
			return Step.Value;
		}
		byte[] array5 = new byte[4];
		r = ReadRegs(h, ctx, 32800, array5, budget);
		if (r != TxResult.Ok)
		{
			return IoOutcome(h, r, out abortReason);
		}
		if (!ctx.CanDetectRam())
		{
			abortReason = "held";
			return Step.Abort;
		}
		try
		{
			h.Promote(new EneDirectPolicy(tuple.Value.Item1, leds, xtreem: false, 5), 2);
		}
		catch (InvalidOperationException ex)
		{
			RgbLog.Once("ene:promote:" + text, "ene " + text + ": promote refused " + ex.Message);
			return Step.Value;
		}
		string text3 = "ene " + text + " addr=0x" + addr.ToString("X2") + " path=" + path.ToString() + " brand=" + display + " name=" + text2 + " leds=" + leds + " base=0x" + tuple.Value.Item1.ToString("X4") + " state=" + Hex(array5, 0, 4) + " driven";
		if (flag3)
		{
			text3 += " compatibility=team_ddr5_auda_zone10_exact";
			RgbLog.Once("ene:compatibility:" + text, "ene compatibility device=" + text + " addr=" + addr.ToString("X2") + " profile=team_ddr5_auda_zone10_exact firmware=" + text2 + " raw_total=1 zone_leds=10 resolved_leds=" + leds + " channel=19 config_consistent=true config=" + Convert.ToHexString(array3) + " colour_bounds=8100-811D remap=false save=false physical_output=unverified");
		}
		if (brand == EneBrand.Kingmax)
		{
			text3 += " compatibility=kingmax_archon_ddr5_auda8_exact";
			RgbLog.Once("ene:kingmax-profile:" + text, "ene compatibility device=" + text + " addr=" + addr.ToString("X2") + " profile=kingmax_archon_ddr5_auda8_exact firmware=" + text2 + " leds=8 config_consistent=true config_exact64=true config=" + Convert.ToHexString(array3) + " colour_bounds=8100-8117 remap=false save=false physical_output=unverified");
		}
		bool flag4 = path == Path.Ddr5 && VColorXfinityForward(smbios, text2, tuple.Value.Item1, array3, array4);
		if (flag4)
		{
			text3 += " orientation=forward profile=vcolor-xfinity-ddr5-tmxfcl2480838ks-dk physical_evidence=user_direction";
		}
		device = new EneDramDevice(h, ctx.Clock, display, leds, tuple.Value.Item1, text3 + " zone=" + (zoneIndex ?? EneDramDevice.ZoneIndexFor(addr)), zoneIndex, path == Path.Ddr5, xtreem: false, !flag4);
		return Step.Value;
	}

	private Step IdentifyXtreem(GuardedSmbus bus, RgbDriverContext ctx, byte addr, string display, out EneDramDevice? device, out string abortReason, int? zoneIndex)
	{
		device = null;
		string text = EneDramDevice.DeviceIdFor(addr);
		if (!TryBind(bus, addr, EneIdentityPolicy.Xtreem, text, out SmbusDeviceHandle h, out abortReason))
		{
			return Step.Abort;
		}
		TxResult txResult = ReadXtreemIdentity(h, ctx, out var ok);
		if (txResult != TxResult.Ok)
		{
			return IoOutcome(h, txResult, out abortReason);
		}
		if (!ok)
		{
			GiveUp(addr);
			RgbLog.Once("ene:xt-id:" + text, "ene " + text + ": xtreem identity registers not 00 00 77 42, not driven");
			return Step.Value;
		}
		byte[] array = new byte[4];
		txResult = ReadRegs(h, ctx, 57376, array);
		if (txResult != TxResult.Ok)
		{
			return IoOutcome(h, txResult, out abortReason);
		}
		if (!ctx.CanDetectRam())
		{
			abortReason = "held";
			return Step.Abort;
		}
		try
		{
			h.Promote(new EneDirectPolicy(57600, 15, xtreem: true), 2);
		}
		catch (InvalidOperationException ex)
		{
			RgbLog.Once("ene:promote:" + text, "ene " + text + ": promote refused " + ex.Message);
			return Step.Value;
		}
		string fieldLine = "ene " + text + " addr=0x" + addr.ToString("X2") + " path=Ddr4 brand=" + display + " name=T-Force Xtreem leds=15 base=0xE100 state=" + Hex(array, 0, 4) + " driven zone=" + (zoneIndex ?? EneDramDevice.ZoneIndexFor(addr));
		device = new EneDramDevice(h, ctx.Clock, display + " Xtreem", 15, 57600, fieldLine, zoneIndex, persistentBreaker: false, xtreem: true);
		return Step.Value;
	}

	private static TxResult ReadXtreemIdentity(SmbusDeviceHandle h, RgbDriverContext ctx, out bool ok)
	{
		ok = false;
		byte[] array = new byte[2];
		byte[] array2 = new byte[8];
		for (int i = 0; i < 2; i++)
		{
			if (!ctx.CanDetectRam())
			{
				return TxResult.Held;
			}
			TxResult txResult = h.Execute(EneDram.ReadRegs(61468, 61469), array);
			if (txResult != TxResult.Ok)
			{
				return txResult;
			}
			if (!ctx.CanDetectRam())
			{
				return TxResult.Held;
			}
			array2[i * 4] = array[0];
			array2[i * 4 + 1] = array[1];
			if (!ctx.CanDetectRam())
			{
				return TxResult.Held;
			}
			txResult = h.Execute(EneDram.ReadRegs(16384, 16385), array);
			if (txResult != TxResult.Ok)
			{
				return txResult;
			}
			if (!ctx.CanDetectRam())
			{
				return TxResult.Held;
			}
			array2[i * 4 + 2] = array[0];
			array2[i * 4 + 3] = array[1];
		}
		ok = array2.AsSpan(0, 4).SequenceEqual(EneDram.XtIdentity) && array2.AsSpan(4, 4).SequenceEqual(EneDram.XtIdentity);
		return TxResult.Ok;
	}

	private bool TryBind(GuardedSmbus bus, byte addr, SmbusRegisterPolicy policy, string id, out SmbusDeviceHandle h, out string abortReason)
	{
		abortReason = "";
		try
		{
			h = bus.Bind(addr, policy, BindCaps, id);
		}
		catch (InvalidOperationException ex)
		{
			RgbLog.Once("ene:bind:" + id, "ene " + id + ": bind refused " + ex.Message);
			abortReason = (bus.Closed ? "closed" : "bug");
			h = null;
			return false;
		}
		lock (_sync)
		{
			bool flag = _handles.TryGetValue(addr, out SmbusDeviceHandle value);
			if (flag)
			{
				DeviceHealthState health = value.Health;
				bool flag2 = (uint)(health - 3) <= 1u;
				flag = flag2;
			}
			if (flag)
			{
				_failed.Add(addr);
			}
			_handles[addr] = h;
		}
		return true;
	}

	private static Step IoOutcome(SmbusDeviceHandle h, TxResult r, out string abortReason)
	{
		abortReason = "";
		DeviceHealthState health = h.Health;
		if ((uint)(health - 3) <= 1u)
		{
			return Step.Value;
		}
		abortReason = AbortReasonFor(r);
		return Step.Abort;
	}

	private static string? ReadName(SmbusDeviceHandle h, RgbDriverContext ctx, out TxResult r, IdentityReadBudget? budget = null)
	{
		byte[] array = new byte[16];
		byte[] array2 = new byte[16];
		r = TxResult.Ok;
		for (int i = 0; i < 3; i++)
		{
			if (i > 0)
			{
				ctx.Clock.Sleep(10);
			}
			r = ReadRegs(h, ctx, 4096, array, budget);
			if (r == TxResult.Ok)
			{
				r = ReadRegs(h, ctx, 4096, array2, budget);
			}
			if (r == TxResult.Aborted)
			{
				if (budget != null)
				{
					return null;
				}
				continue;
			}
			if (r != TxResult.Ok)
			{
				return null;
			}
			if (array.AsSpan().SequenceEqual(array2))
			{
				string text = Convert.ToHexString(array);
				array[15] = 0;
				int num = Array.IndexOf(array, (byte)0);
				string text2 = Encoding.ASCII.GetString(array, 0, (num < 0) ? 16 : num);
				if (!EneDram.Generation(text2).HasValue)
				{
					RgbLog.Once("ene:unknown-name-evidence:" + h.DeviceId, "ene identity evidence device=" + h.DeviceId + " addr=" + h.Address.ToString("X2") + " field=name first=" + text + " second=" + Convert.ToHexString(array2) + " consistent=true result=unknown_firmware data_writes=0 promoted=false");
				}
				return text2;
			}
		}
		RgbLog.Once("ene:unstable-name-evidence:" + h.DeviceId, "ene identity evidence device=" + h.DeviceId + " addr=" + h.Address.ToString("X2") + " field=name first=" + Convert.ToHexString(array) + " second=" + Convert.ToHexString(array2) + " consistent=false result=" + ((r == TxResult.Aborted) ? "aborted" : "unstable") + " attempts=" + 3 + " data_writes=0 promoted=false");
		if (r == TxResult.Aborted)
		{
			r = TxResult.Ok;
		}
		return null;
	}

	private static TxResult ReadRegs(SmbusDeviceHandle h, RgbDriverContext ctx, ushort start, byte[] into, IdentityReadBudget? budget = null)
	{
		byte[] array = new byte[2];
		for (int i = 0; i < into.Length; i += 2)
		{
			if (!ctx.CanDetectRam())
			{
				return TxResult.Held;
			}
			ushort num = (ushort)(start + i);
			bool flag = i + 1 < into.Length;
			SmbusBatch batch = (flag ? EneDram.ReadRegs(num, (ushort)(num + 1)) : EneDram.ReadRegs(num));
			TxResult txResult;
			do
			{
				if (!ctx.CanDetectRam())
				{
					return TxResult.Held;
				}
				Array.Clear(array);
				txResult = h.Execute(batch, array);
				if (txResult != TxResult.Aborted || budget == null)
				{
					break;
				}
				if (!ctx.CanDetectRam())
				{
					return TxResult.Held;
				}
			}
			while (budget.TryAgain(h, ctx, num));
			if (txResult != TxResult.Ok)
			{
				if (budget != null)
				{
					RgbLog.Once("ene:identity-stop:" + h.DeviceId + ":" + txResult, "ene identity stopped device=" + h.DeviceId + " register=0x" + num.ToString("X4") + " result=" + txResult.ToString() + " read_retries=" + budget.Used + " promoted=false");
				}
				return txResult;
			}
			if (!ctx.CanDetectRam())
			{
				return TxResult.Held;
			}
			into[i] = array[0];
			if (flag)
			{
				into[i + 1] = array[1];
			}
		}
		return TxResult.Ok;
	}

	private Step RemapOnce(GuardedSmbus bus, RgbPlatformFacts facts, RgbDriverContext ctx, string display, EneBrand brand, List<byte> hits, List<IRgbDevice> found, StringBuilder scan)
	{
		if (_remapTried)
		{
			RgbLog.Once("ene:remap:once", "ene: modules still at 0x77, remap already tried this session");
			return Step.Value;
		}
		string board = facts.Smbios.BoardProduct ?? "";
		if (NoRemapBoards.Any((string b) => board.Contains(b, StringComparison.OrdinalIgnoreCase)))
		{
			RgbLog.Once("ene:remap:board", "ene: remap skipped on board \"" + Printable(board) + "\"");
			return Step.Value;
		}
		_remapTried = true;
		bool addressStarted = false;
		bool flag = _xtreemHits.Contains(119);
		if (!TryBind(bus, 119, flag ? EneRemapPolicy.Xtreem : EneRemapPolicy.Instance, "ram:e77-remap", out SmbusDeviceHandle h, out string abortReason))
		{
			LastAbort = abortReason;
			return Step.Abort;
		}
		try
		{
			if (flag)
			{
				TxResult txResult = ReadXtreemIdentity(h, ctx, out var ok);
				if (txResult != TxResult.Ok)
				{
					Step result = IoOutcome(h, txResult, out abortReason);
					LastAbort = abortReason;
					return result;
				}
				if (!ok)
				{
					RgbLog.Once("ene:remap:xt-id", "ene: xtreem identity at 0x77 not 00 00 77 42, no remap");
					return Step.Value;
				}
				return RemapSlots(bus, ctx, display, brand, hits, found, scan, h, ref addressStarted, xtreem: true);
			}
			string text = ReadName(h, ctx, out var r);
			if (r != TxResult.Ok)
			{
				Step result2 = IoOutcome(h, r, out abortReason);
				LastAbort = abortReason;
				return result2;
			}
			if (text == null || !EneDram.Generation(text).HasValue)
			{
				RgbLog.Once("ene:remap:name", "ene: name at 0x77 \"" + Printable(text) + "\" not accepted, no remap");
				return Step.Value;
			}
			byte[] array = new byte[6];
			byte[] array2 = new byte[6];
			r = ReadRegs(h, ctx, 4133, array);
			if (r == TxResult.Ok)
			{
				r = ReadRegs(h, ctx, 4144, array2);
			}
			if (r != TxResult.Ok)
			{
				Step result3 = IoOutcome(h, r, out abortReason);
				LastAbort = abortReason;
				return result3;
			}
			if (array.AsSpan().SequenceEqual(EneDram.Micron) || array2.AsSpan().SequenceEqual(EneDram.Micron))
			{
				RgbLog.Once("ene:remap:micron", "ene: micron marker at 0x77, no remap");
				return Step.Value;
			}
			return RemapSlots(bus, ctx, display, brand, hits, found, scan, h, ref addressStarted, xtreem: false);
		}
		finally
		{
			if (!addressStarted && LastAbort == "held")
			{
				_remapTried = false;
			}
			bus.RemovePermit(119);
		}
	}

	private Step RemapSlots(GuardedSmbus bus, RgbDriverContext ctx, string display, EneBrand brand, List<byte> hits, List<IRgbDevice> found, StringBuilder scan, SmbusDeviceHandle h77, ref bool addressStarted, bool xtreem)
	{
		byte b = (byte)(xtreem ? 32 : 0);
		try
		{
			for (byte b2 = 0; b2 <= 3; b2++)
			{
				TxResult txResult = ProbeRead(bus, ctx, 119, 160, out var value);
				switch (txResult)
				{
				default:
					LastAbort = AbortReasonFor(txResult);
					return Step.Abort;
				case TxResult.Ok:
				{
					if (value != b)
					{
						return Anomaly("0x77 signature changed to " + value.ToString("X2") + " before slot " + b2);
					}
					byte b3 = (byte)(112 + b2);
					if (hits.Contains(b3))
					{
						scan.Append(" remap").Append(b2).Append("=occupied");
						continue;
					}
					TxResult txResult2 = ProbeRead(bus, ctx, b3, 160, out var value2);
					TxResult txResult3 = ((txResult2 == TxResult.Nack) ? ProbeRead(bus, ctx, b3, 0, out value2) : txResult2);
					bool flag = (((uint)(txResult2 - 9) <= 1u || txResult2 == TxResult.TransportClosed) ? true : false);
					bool flag2 = flag;
					if (!flag2)
					{
						bool flag3 = (((uint)(txResult3 - 9) <= 1u || txResult3 == TxResult.TransportClosed) ? true : false);
						flag2 = flag3;
					}
					if (flag2)
					{
						LastAbort = AbortReasonFor((txResult2 == TxResult.Nack) ? txResult3 : txResult2);
						return Step.Abort;
					}
					if (txResult2 != TxResult.Nack || txResult3 != TxResult.Nack)
					{
						scan.Append(" remap").Append(b2).Append("=busy");
						continue;
					}
					if (!ctx.CanDetectRam())
					{
						LastAbort = "held";
						return Step.Abort;
					}
					addressStarted = true;
					TxResult txResult4 = h77.Execute(xtreem ? EneDram.RemapXtreem(b2, b3) : EneDram.Remap(b2, b3));
					if (txResult4 != TxResult.Ok)
					{
						DeviceHealthState health = h77.Health;
						if ((uint)(health - 3) <= 1u)
						{
							return Anomaly("remap write failed at slot " + b2 + " (" + txResult4.ToString() + ")");
						}
						LastAbort = AbortReasonFor(txResult4);
						return Step.Abort;
					}
					ctx.Clock.Sleep(5);
					TxResult txResult5 = ProbeRead(bus, ctx, b3, 160, out var value3);
					flag2 = (((uint)(txResult5 - 9) <= 1u || txResult5 == TxResult.TransportClosed) ? true : false);
					if (flag2 || (txResult5 == TxResult.Timeout && (bus.ConsecutiveMutexTimeouts > 0 || bus.Paused)))
					{
						LastAbort = AbortReasonFor(txResult5);
						return Step.Abort;
					}
					switch (txResult5)
					{
					case TxResult.Nack:
						scan.Append(" remap").Append(b2).Append("=empty");
						break;
					case TxResult.Ok:
						if (value3 == b)
						{
							string note;
							switch (Signature(bus, ctx, b3, out note))
							{
							case Step.Abort:
								LastAbort = note;
								return Step.Abort;
							case Step.Value:
								if (_xtreemHits.Contains(b3) == xtreem)
								{
									if (Identify(bus, ctx, b3, Path.Ddr4, display, brand, out EneDramDevice device, out string abortReason) == Step.Abort)
									{
										LastAbort = abortReason;
										return Step.Abort;
									}
									if (device == null)
									{
										return Anomaly("identity failed at 0x" + b3.ToString("X2") + " after slot " + b2);
									}
									hits.Add(b3);
									found.Add(device);
									scan.Append(" remap").Append(b2).Append("=0x")
										.Append(b3.ToString("X2"));
									break;
								}
								goto default;
							default:
								return Anomaly("after slot " + b2 + " signature at 0x" + b3.ToString("X2") + " " + note);
							}
							break;
						}
						goto default;
					default:
						return Anomaly("after slot " + b2 + " target 0x" + b3.ToString("X2") + " answered " + txResult5.ToString() + "/" + value3.ToString("X2"));
					}
					continue;
				}
				case TxResult.Nack:
					break;
				}
				break;
			}
			return Step.Value;
		}
		finally
		{
			bus.RemovePermit(119);
		}
	}

	private Step Anomaly(string what)
	{
		_familyOff = true;
		RgbLog.Once("ene:remap:anomaly", "ene: remap aborted, family off for the session: " + what);
		return Step.Value;
	}

	private string? SessionLatch(byte addr)
	{
		lock (_sync)
		{
			if (_givenUp.Contains(addr))
			{
				return "given_up";
			}
			bool flag = _handles.TryGetValue(addr, out SmbusDeviceHandle value);
			bool flag2 = flag;
			if (flag2)
			{
				DeviceHealthState health = value.Health;
				bool flag3 = (uint)(health - 3) <= 1u;
				flag2 = flag3;
			}
			if (flag2)
			{
				_failed.Add(addr);
			}
			if (_failed.Contains(addr))
			{
				return "disabled";
			}
			if (flag && _reported.Contains(addr))
			{
				return "bound";
			}
			return null;
		}
	}

	public void BeginBusSession()
	{
		lock (_sync)
		{
			foreach (var (item, smbusDeviceHandle2) in _handles)
			{
				DeviceHealthState health = smbusDeviceHandle2.Health;
				if ((uint)(health - 3) <= 1u)
				{
					_failed.Add(item);
				}
			}
			_handles.Clear();
			_reported.Clear();
			_crasXCaptured.Clear();
			_crasXSpentMs = 0L;
			_geilSpentMs = 0L;
			_geilContinuationUsed = false;
		}
	}

	public int ForgetIoFailures()
	{
		lock (_sync)
		{
			int count = _failed.Count;
			_failed.Clear();
			return count;
		}
	}

	private void GiveUp(byte addr)
	{
		lock (_sync)
		{
			_givenUp.Add(addr);
		}
	}

	private IReadOnlyList<IRgbDevice> AbortPass(string reason, byte addr, StringBuilder scan, IReadOnlyList<IRgbDevice>? confirmed = null)
	{
		LastAbort = reason;
		RgbLog.Once("ene:abort:" + reason, "ene: detection aborted (" + reason + ") at 0x" + addr.ToString("X2") + ", nothing marked absent;" + scan);
		if (confirmed == null)
		{
			return Array.Empty<IRgbDevice>();
		}
		lock (_sync)
		{
			foreach (EneDramDevice item in confirmed.OfType<EneDramDevice>())
			{
				_reported.Add(item.Address);
			}
			return confirmed;
		}
	}

	private static string Hex(byte[] b, int start, int n)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = start; i < start + n && i < b.Length; i++)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append(b[i].ToString("X2"));
		}
		return stringBuilder.ToString();
	}

	private static string Printable(string? s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder(Math.Min(s.Length, 32));
		foreach (char c in s)
		{
			if (stringBuilder.Length >= 32)
			{
				break;
			}
			stringBuilder.Append((c >= ' ' && c <= '~' && c != '"') ? c : '?');
		}
		return stringBuilder.ToString();
	}

	private static bool OcpcInitializationModel(EneCandidateDramModels.Model model)
	{
		if (model.Vendor == "ocpc" && model.Generation == 4)
		{
			return model.Part == "MMX3A2K16GD436C18";
		}
		return false;
	}

	private void InitializeOcpcDefault(GuardedSmbus bus, RgbPlatformFacts facts, RgbDriverContext ctx, EneCandidateDramModels.Model model, List<byte> hits, byte[] existing, List<IRgbDevice> devices, int initialProbeReads)
	{
		if (!OcpcInitializationModel(model) || bus.Generation != SmbusDimmGen.Ddr4 || !OcpcAddressInitializationAllowed(model))
		{
			return;
		}
		int count = facts.Smbios.Memory.Count;
		HashSet<byte> hashSet = (from a in hits.Concat(existing)
			where a != 119
			select a).ToHashSet();
		if (_ocpcInitQuarantined || _ocpcAttemptedSlots == 15 || VerifiedCount() >= count)
		{
			OcpcEvidence(model, "field=summary result=" + (_ocpcInitQuarantined ? "initialization_quarantined" : ((VerifiedCount() >= count) ? "mapped_population_limit" : "slot_attempt_limit")) + " signature_addresses=" + hashSet.Count + " verified_controllers=" + VerifiedCount() + " modules=" + count + " remaining77=observed");
			return;
		}
		string text = CrasXStop(bus, ctx);
		if (text != null)
		{
			LastAbort = "candidate_" + text;
			OcpcEvidence(model, "field=summary result=" + text);
			return;
		}
		if (!TryBind(bus, 119, EneIdentityPolicy.Diagnostic, "ram:ocpc77-init", out SmbusDeviceHandle h, out string abortReason))
		{
			LastAbort = "candidate_" + abortReason;
			OcpcEvidence(model, "field=summary result=preflight_bind_refused reason=" + abortReason);
			bus.RemovePermit(119);
			return;
		}
		_probeReads = initialProbeReads;
		string note = "observed";
		try
		{
			CrasXCapture crasXCapture = new CrasXCapture(this, bus, ctx, 119, h, (string detail) =>
			{
				OcpcEvidence(model, "scope=shared_default_address controller_count=unknown physical_slot=unknown identity_per_module=false " + detail);
			});
			CrasXField crasXField = crasXCapture.Field("name", 4096, 16);
			CrasXField crasXField2 = crasXCapture.Field("micron_a", 4133, 6);
			CrasXField crasXField3 = crasXCapture.Field("micron_b", 4144, 6);
			CrasXField crasXField4 = crasXCapture.Field("config", 7168, 64);
			string name = crasXField.Name;
			(ushort, int)? tuple = ((name != null) ? EneDram.Generation(name) : (((ushort, int)?)null));
			string text2 = crasXCapture.Stop;
			if (text2 == null && (!crasXField.Stable || !tuple.HasValue))
			{
				text2 = "firmware_not_accepted";
			}
			if (text2 == null && (!crasXField2.Stable || !crasXField3.Stable || crasXField2.First.AsSpan().SequenceEqual(EneDram.Micron) || crasXField3.First.AsSpan().SequenceEqual(EneDram.Micron)))
			{
				text2 = "micron_identity_excluded";
			}
			if (text2 == null && (!crasXField4.Stable || !EneDram.ConfigSane(crasXField4.First, tuple.Value.Item2, out var _)))
			{
				text2 = "config_not_sane_or_stable";
			}
			if (text2 != null)
			{
				crasXCapture.Summary(text2);
				if (CrasXTransient(text2))
				{
					LastAbort = "candidate_" + text2;
				}
				else
				{
					GiveUp(119);
				}
				return;
			}
			crasXCapture.Summary("shared_response_accepted_for_bounded_initialization_only");
			string board = facts.Smbios.BoardProduct ?? "";
			if (NoRemapBoards.Any((string value2) => board.Contains(value2, StringComparison.OrdinalIgnoreCase)))
			{
				GiveUp(119);
				OcpcEvidence(model, "field=summary result=board_remap_denied board=" + Printable(board));
				return;
			}
			string text3 = CrasXStop(bus, ctx);
			if (text3 != null)
			{
				LastAbort = "candidate_" + text3;
				OcpcEvidence(model, "field=summary result=" + text3);
				return;
			}
			h.Promote(EneRemapPolicy.Instance);
			for (byte b = 0; b < 4 && VerifiedCount() < count; b++)
			{
				if ((_ocpcAttemptedSlots & (1 << (int)b)) != 0)
				{
					continue;
				}
				byte b2 = (byte)(112 + b);
				if (hashSet.Contains(b2) || SessionLatch(b2) != null)
				{
					OcpcEvidence(model, "field=slot slot=" + b + " target=" + b2.ToString("X2") + " result=occupied_or_latched");
					continue;
				}
				TxResult txResult = OcpcProbe(bus, ctx, b2, 160, out byte value, out string abort);
				string abort2 = null;
				TxResult txResult2 = ((txResult == TxResult.Nack && abort == null) ? OcpcProbe(bus, ctx, b2, 0, out value, out abort2) : txResult);
				if (abort != null || abort2 != null)
				{
					LastAbort = "candidate_" + (abort ?? abort2);
					OcpcEvidence(model, "field=slot slot=" + b + " target=" + b2.ToString("X2") + " result=vacancy_probe_aborted reason=" + (abort ?? abort2));
					return;
				}
				if (txResult != TxResult.Nack || txResult2 != TxResult.Nack)
				{
					OcpcEvidence(model, "field=slot slot=" + b + " target=" + b2.ToString("X2") + " result=target_not_free nack_a=" + txResult.ToString() + " nack_b=" + txResult2);
					bool flag = (uint)txResult <= 1u;
					bool flag2 = !flag;
					if (!flag2)
					{
						bool flag3 = (uint)txResult2 <= 1u;
						flag2 = !flag3;
					}
					if (!flag2)
					{
						continue;
					}
					LastAbort = "candidate_" + (abort ?? ("io_" + ((txResult == TxResult.Nack) ? txResult2 : txResult)));
					return;
				}
				Step step = OcpcSignature(bus, ctx, 119, out string note2);
				note = note2;
				OcpcEvidence(model, "field=slot slot=" + b + " target=" + b2.ToString("X2") + " result=source_signature observed=" + note2);
				switch (step)
				{
				case Step.Abort:
					return;
				case Step.Value:
				{
					string text4 = CrasXStop(bus, ctx);
					if (text4 != null)
					{
						LastAbort = "candidate_" + text4;
						OcpcEvidence(model, "field=summary result=" + text4);
						return;
					}
					_ocpcAttemptedSlots |= 1 << (int)b;
					long nowMs = ctx.Clock.NowMs;
					TxResult txResult3 = h.Execute(EneDram.Remap(b, b2));
					note = "not_rechecked_after_address_write";
					OcpcEvidence(model, "field=slot slot=" + b + " target=" + b2.ToString("X2") + " result=address_write tx=" + txResult3.ToString() + " slot_register=80F8 address_register=80F9 slot_value=" + b + " address_value=" + (b2 << 1).ToString("X2") + " requested_data_writes=2 actual_write_completion=transport_result ms=" + Math.Max(0L, ctx.Clock.NowMs - nowMs));
					if (txResult3 != TxResult.Ok)
					{
						_ocpcInitQuarantined = true;
						LastAbort = "candidate_io_" + txResult3;
						return;
					}
					ctx.Clock.Sleep(5);
					Step step2 = OcpcSignature(bus, ctx, b2, out string note3);
					OcpcEvidence(model, "field=slot slot=" + b + " target=" + b2.ToString("X2") + " result=destination_signature observed=" + note3);
					switch (step2)
					{
					case Step.Abort:
						return;
					default:
						if (!(note3 == "nack@A0"))
						{
							_ocpcInitQuarantined = true;
							return;
						}
						break;
					case Step.Value:
						hashSet.Add(b2);
						if (!hits.Contains(b2))
						{
							hits.Add(b2);
						}
						_ocpcUnverifiedAssignments.Add(b2);
						OcpcEvidence(model, "field=slot slot=" + b + " target=" + b2.ToString("X2") + " result=destination_signature_verified identity_pending=true direct_permit=false physical_output=unverified");
						YieldOcpcStage(bus, ctx, model, "address_assignment_and_signature", b2);
						return;
					}
					continue;
				}
				}
				if (note2 != "nack@A0")
				{
					_ocpcInitQuarantined = true;
				}
				break;
			}
			if (CrasXStop(bus, ctx) == null)
			{
				OcpcSignature(bus, ctx, 119, out note);
			}
		}
		finally
		{
			bus.RemovePermit(119);
			int count2;
			lock (_sync)
			{
				count2 = _reported.Count;
			}
			DeviceHealthState health = h.Health;
			bool flag2 = (uint)(health - 3) <= 1u;
			bool flag4 = flag2;
			string text5 = SessionLatch(119);
			OcpcEvidence(model, "field=summary result=initialization_pass_complete attempted_slot_mask=" + _ocpcAttemptedSlots.ToString("X1") + " signature_addresses=" + hashSet.Count + " verified_controllers=" + count2 + " modules=" + count + " remaining77=" + note + " quarantined=" + (_ocpcInitQuarantined ? "true" : "false") + " device_health=" + h.Health.ToString() + " retry_requires_io_amnesty=" + (flag4 ? "true" : "false") + " automatic_retry_eligible=" + ((!_ocpcInitQuarantined && text5 == null && LastAbort == "candidate_stage_pending") ? "true" : "false") + " default_permit_removed=true direct_output77=false save=false");
		}
		int VerifiedCount()
		{
			lock (_sync)
			{
				return _reported.Count;
			}
		}
	}

	private TxResult OcpcProbe(GuardedSmbus bus, RgbDriverContext ctx, byte addr, byte reg, out byte value, out string? abort)
	{
		value = 0;
		abort = CrasXStop(bus, ctx);
		if (abort != null)
		{
			return TxResult.Held;
		}
		if (_probeReads > 0)
		{
			ctx.Clock.Sleep((_probeReads % 40 == 0) ? 500 : 10);
		}
		abort = CrasXStop(bus, ctx);
		if (abort != null)
		{
			return TxResult.Held;
		}
		long nowMs = ctx.Clock.NowMs;
		TxResult txResult = bus.Probe.ReadByteData(addr, reg, out value);
		_probeReads++;
		if (ctx.Clock.NowMs - nowMs >= 100)
		{
			abort = "slow";
		}
		else if ((uint)txResult > 1u)
		{
			abort = "io_" + txResult;
		}
		return txResult;
	}

	private Step OcpcSignature(GuardedSmbus bus, RgbDriverContext ctx, byte addr, out string note)
	{
		for (byte b = 160; b <= 175; b++)
		{
			TxResult txResult = OcpcProbe(bus, ctx, addr, b, out byte value, out string abort);
			if (abort != null)
			{
				LastAbort = "candidate_" + abort;
				note = abort + "@" + b.ToString("X2");
				return Step.Abort;
			}
			if (txResult == TxResult.Nack)
			{
				note = "nack@" + b.ToString("X2");
				return Step.Absent;
			}
			if (value != b - 160)
			{
				note = "mismatch@" + b.ToString("X2") + ":" + value.ToString("X2");
				return Step.Absent;
			}
		}
		note = "standard_A0_AF";
		return Step.Value;
	}

	private static void OcpcEvidence(EneCandidateDramModels.Model model, string detail)
	{
		EneEvidence("ocpc-default77:" + model.Part, "ene:ocpc-init:" + detail, "ene ocpc_initialization model=" + model.Part + " " + detail + " rgb_data_writes=0 physical_support=unverified", detail);
	}

	public EneDramFamily()
		: this(allowOcpcInitialization: false)
	{
	}

	internal EneDramFamily(bool allowOcpcInitialization)
	{
		_allowOcpcInitialization = allowOcpcInitialization;
	}

	private bool OcpcAddressInitializationAllowed(EneCandidateDramModels.Model model)
	{
		if (_allowOcpcInitialization)
		{
			return true;
		}
		OcpcEvidence(model, "field=summary result=automatic_address_writes_suspended reason=restart_regression_under_investigation default77_pointer_writes=0 address_data_writes=0 existing_independent_control=requires_full_identity automatic_retry_eligible=false");
		return false;
	}
}
