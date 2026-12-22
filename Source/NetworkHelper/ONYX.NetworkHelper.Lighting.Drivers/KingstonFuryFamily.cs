using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class KingstonFuryFamily : ISmbusFamily, IRgbFamilyInfo, ISmbusSessionLatches, ISmbusPassResult
{
	private static readonly Regex Sku = new Regex("\\AKF(?<gen>[45])[0-9]{2,3}C[0-9]{2}(?<series>[BR])(?<colour>[BWS])(?<profile>E?)(?<revision>[1-4]?)A(?:K[24])?[/\\-](?:8|16|24|32|48|64|96|128|256)\\z", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);

	private static readonly RgbDeviceCaps BindCaps = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 4, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);

	private readonly object _sync = new object();

	private readonly HashSet<byte> _failed = new HashSet<byte>();

	private readonly HashSet<byte> _reported = new HashSet<byte>();

	private readonly HashSet<byte> _identityIncomplete = new HashSet<byte>();

	private readonly Dictionary<byte, SmbusDeviceHandle> _handles = new Dictionary<byte, SmbusDeviceHandle>();

	public RgbFamily Family => RgbFamily.KingstonFuryDram;

	public string? LastAbort { get; private set; }

	public static bool IsPopulationSupported(SmbiosInfo? smbios)
	{
		bool ddr;
		string reason;
		return Gate(smbios, out ddr, out reason);
	}

	public static bool Ddr5Gate(SmbiosInfo? smbios)
	{
		bool ddr;
		string reason;
		return Gate(smbios, out ddr, out reason) & ddr;
	}

	public static string? SmbiosClass(SmbiosInfo? smbios)
	{
		if (!Gate(smbios, out bool ddr, out string _))
		{
			return null;
		}
		if (!ddr)
		{
			return "kingston_fury_ddr4";
		}
		return "kingston_fury_ddr5";
	}

	public bool PreGate(RgbPlatformFacts facts, out string reason)
	{
		bool ddr;
		return Gate(facts?.Smbios, out ddr, out reason);
	}

	internal static bool Gate(SmbiosInfo? smbios, out bool ddr5, out string reason)
	{
		ddr5 = false;
		IReadOnlyList<SmbiosMemory> readOnlyList = smbios?.Memory;
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			reason = "unknown";
			return false;
		}
		if (!readOnlyList.Any((SmbiosMemory m) => (m.PartNumber ?? "").Trim().StartsWith("KF", StringComparison.OrdinalIgnoreCase)))
		{
			reason = "no_kingston_fury";
			return false;
		}
		if (readOnlyList.Count > 4)
		{
			reason = "population";
			return false;
		}
		int generation = readOnlyList[0].MemoryType;
		int num = generation;
		bool flag = ((num == 26 || num == 34) ? true : false);
		if (!flag || readOnlyList.Any((SmbiosMemory m) => m.MemoryType != generation || m.FormFactor != 9))
		{
			reason = "generation_or_form";
			return false;
		}
		ddr5 = generation == 34;
		foreach (SmbiosMemory item in readOnlyList)
		{
			switch (DramIdentity.Normalize(item.Manufacturer))
			{
			case "kingston":
			case "kingstontechnology":
			case "kingstontechnologycompanyinc":
			case "kingstontechnologycompanylimited":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (!flag)
			{
				reason = "manufacturer";
				flag = false;
			}
			else
			{
				string text = (item.PartNumber ?? "").Trim();
				Match match = ((text.Length <= 40) ? Sku.Match(text) : Match.Empty);
				if (!match.Success || match.Groups["gen"].Value == "5" != ddr5)
				{
					reason = "rgb_sku";
					flag = false;
				}
				else
				{
					string text2 = match.Groups["series"].Value.ToUpperInvariant();
					string text3 = match.Groups["colour"].Value.ToUpperInvariant();
					bool flag2 = !ddr5;
					if (flag2)
					{
						bool flag3 = text2 != "B";
						if (!flag3)
						{
							bool flag4 = ((text3 == "B" || text3 == "W") ? true : false);
							flag3 = !flag4;
						}
						flag2 = flag3 || match.Groups["profile"].Length != 0;
					}
					bool flag5 = flag2;
					if (!flag5)
					{
						bool flag3 = ddr5;
						if (flag3)
						{
							bool flag4;
							if (text2 == "B")
							{
								bool flag6 = ((text3 == "B" || text3 == "W") ? true : false);
								flag4 = !flag6;
							}
							else
							{
								bool flag6 = ((text3 == "S" || text3 == "W") ? true : false);
								flag4 = !flag6;
							}
							flag3 = flag4;
						}
						flag5 = flag3;
					}
					if (!flag5)
					{
						continue;
					}
					reason = "variant";
					flag = false;
				}
			}
			goto IL_02fa;
		}
		reason = "ok";
		return true;
		IL_02fa:
		return flag;
	}

	public IReadOnlyList<IRgbDevice> Detect(GuardedSmbus bus, RgbPlatformFacts facts, RgbDriverContext ctx)
	{
		LastAbort = null;
		if (bus == null || (object)facts == null || ctx == null || !Gate(facts.Smbios, out bool ddr, out string _))
		{
			return Array.Empty<IRgbDevice>();
		}
		if (bus.Closed || (ddr ? (bus.Generation != SmbusDimmGen.Ddr5Fury) : (bus.Generation != SmbusDimmGen.Ddr4)))
		{
			return Array.Empty<IRgbDevice>();
		}
		using GuardedSmbus.DetectionScope detectionScope = bus.BeginDetectionScope(ctx.CanDetectRam);
		try
		{
			return DetectAdmitted(bus, facts, ctx, ddr, detectionScope);
		}
		finally
		{
			if (detectionScope.Cancelled)
			{
				lock (_sync)
				{
					byte[] array = (from pair in _handles
						where !pair.Value.Promoted
						select pair.Key).ToArray();
					foreach (byte b in array)
					{
						DeviceHealthState health = _handles[b].Health;
						if ((uint)(health - 3) <= 1u)
						{
							_failed.Add(b);
						}
						_handles.Remove(b);
					}
				}
			}
		}
	}

	private IReadOnlyList<IRgbDevice> DetectAdmitted(GuardedSmbus bus, RgbPlatformFacts facts, RgbDriverContext ctx, bool ddr5, GuardedSmbus.DetectionScope admission)
	{
		List<(byte, byte, SmbusDeviceHandle)> list = new List<(byte, byte, SmbusDeviceHandle)>();
		bool flag = false;
		byte b = (byte)(ddr5 ? 96 : 88);
		for (int i = 0; i < 4; i++)
		{
			if (!admission.Allowed)
			{
				LastAbort = "held";
				break;
			}
			byte b2 = (byte)(b + i);
			lock (_sync)
			{
				if (_identityIncomplete.Contains(b2))
				{
					flag = true;
					continue;
				}
				bool flag2 = _handles.TryGetValue(b2, out SmbusDeviceHandle value);
				if (flag2)
				{
					DeviceHealthState health = value.Health;
					bool flag3 = (uint)(health - 3) <= 1u;
					flag2 = flag3;
				}
				if (flag2)
				{
					_failed.Add(b2);
				}
				if (_failed.Contains(b2) || _reported.Contains(b2))
				{
					continue;
				}
				goto IL_00eb;
			}
			IL_00eb:
			Func<bool>? gpuDeferred = ctx.GpuDeferred;
			if (gpuDeferred != null && gpuDeferred())
			{
				LastAbort = "gpu_deferred";
				break;
			}
			TxResult txResult = bus.Probe.ReadByteData(b2, 221, out var value2);
			if (!admission.Allowed)
			{
				LastAbort = "held";
				break;
			}
			if (txResult != TxResult.Ok)
			{
				if (!Refuse(b2, txResult))
				{
					break;
				}
				continue;
			}
			if ((value2 == 114 || value2 == 120) ? true : false)
			{
				Reject(b2, "pwm_collision_" + value2.ToString("X2"));
				continue;
			}
			ctx.Clock.Sleep(10);
			TxResult txResult2 = bus.Probe.ReadByteData(b2, 221, out var value3);
			if (!admission.Allowed)
			{
				LastAbort = "held";
				break;
			}
			if (txResult2 != TxResult.Ok)
			{
				if (!Refuse(b2, txResult2))
				{
					break;
				}
				continue;
			}
			bool flag4 = ((value3 == 114 || value3 == 120) ? true : false);
			if (flag4 || value2 != value3)
			{
				Reject(b2, "pwm_collision_or_unstable_" + value2.ToString("X2") + "_" + value3.ToString("X2"));
				continue;
			}
			SmbusDeviceHandle smbusDeviceHandle;
			try
			{
				smbusDeviceHandle = bus.Bind(b2, new KingstonFuryIdentityPolicy(), BindCaps, KingstonFuryDevice.DeviceIdFor(b2));
			}
			catch (InvalidOperationException)
			{
				LastAbort = (admission.Cancelled ? "held" : "bind_refused");
				break;
			}
			lock (_sync)
			{
				_handles[b2] = smbusDeviceHandle;
			}
			TxResult txResult3 = Identity(smbusDeviceHandle, ctx.Clock, ddr5, () => admission.Allowed, out byte model, out string rejection, out bool transactionOpen);
			if (!admission.Allowed)
			{
				bus.RemovePermit(b2);
				LastAbort = (transactionOpen ? "identity_incomplete" : "held");
				if (transactionOpen)
				{
					lock (_sync)
					{
						_identityIncomplete.Add(b2);
					}
					RgbLog.Once("fury:identity-incomplete:" + b2, "fury address=" + b2.ToString("X2") + " identity_incomplete=cancelled_after_begin end_confirmed=false session_quarantined=true automatic_retry=false unsupported=false colour_writes=0");
				}
				break;
			}
			if (txResult3 != TxResult.Ok || rejection != null)
			{
				bus.RemovePermit(b2);
				if (rejection != null)
				{
					Reject(b2, rejection);
				}
				else if (!Refuse(b2, txResult3))
				{
					break;
				}
			}
			else
			{
				list.Add((b2, model, smbusDeviceHandle));
			}
		}
		if (!admission.Allowed && LastAbort == null)
		{
			LastAbort = "held";
		}
		if (LastAbort != null || list.Count + _reported.Count > facts.Smbios.Memory.Count)
		{
			foreach (var item in list)
			{
				bus.RemovePermit(item.Item1);
			}
			if (LastAbort == null)
			{
				LastAbort = "controller_population_mismatch";
			}
			RgbLog.Once("fury:abort:" + LastAbort, "fury: identity pass stopped reason=" + LastAbort + "; no colour promotion");
			return Array.Empty<IRgbDevice>();
		}
		List<IRgbDevice> list2 = new List<IRgbDevice>();
		foreach (var item2 in list)
		{
			if (!admission.Allowed)
			{
				LastAbort = "held";
				break;
			}
			int leds = (ddr5 ? 12 : 10);
			if (!item2.Item3.TryPromote(new KingstonFuryActivePolicy(leds), 20))
			{
				LastAbort = "held";
				break;
			}
			string text = "fury " + KingstonFuryDevice.DeviceIdFor(item2.Item1) + " address=" + item2.Item1.ToString("X2") + " model=" + item2.Item2.ToString("X2") + " identity=FURY_twice generation=" + (ddr5 ? "ddr5" : "ddr4") + " leds=" + leds + " slots=address pwm_excluded=1 persistence=volatile";
			list2.Add(new KingstonFuryDevice(item2.Item3, ctx.Clock, ddr5, item2.Item2, text));
			lock (_sync)
			{
				_reported.Add(item2.Item1);
			}
			RgbLog.Once("fury:identified:" + item2.Item1, text);
		}
		if (flag && LastAbort == null)
		{
			LastAbort = "identity_incomplete";
		}
		return list2;
	}

	private static TxResult Identity(SmbusDeviceHandle handle, IRgbClock clock, bool ddr5, Func<bool> allowed, out byte model, out string? rejection, out bool transactionOpen)
	{
		model = 0;
		rejection = null;
		transactionOpen = false;
		Span<byte> span = stackalloc byte[4];
		Span<byte> readInto = stackalloc byte[2];
		for (int i = 0; i < 2; i++)
		{
			if (!allowed())
			{
				return TxResult.Held;
			}
			TxResult txResult = handle.Execute(new SmbusBatch(SmbusOp.WriteByteData(8, 83)));
			if (txResult != TxResult.Ok)
			{
				return txResult;
			}
			transactionOpen = true;
			clock.Sleep(10);
			byte b = 0;
			for (byte b2 = 1; b2 <= 6; b2++)
			{
				if (b2 != 5)
				{
					if (!allowed())
					{
						return TxResult.Held;
					}
					txResult = handle.Execute(new SmbusBatch(SmbusOp.ReadWordData(b2)), readInto);
					if (txResult != TxResult.Ok)
					{
						return txResult;
					}
					clock.Sleep(10);
					if (b2 <= 4)
					{
						span[b2 - 1] = readInto[1];
					}
					else
					{
						b = readInto[1];
					}
				}
			}
			if (!allowed())
			{
				return TxResult.Held;
			}
			txResult = handle.Execute(new SmbusBatch(SmbusOp.WriteByteData(8, 68)));
			if (txResult != TxResult.Ok)
			{
				return txResult;
			}
			transactionOpen = false;
			clock.Sleep(10);
			if (!allowed())
			{
				return TxResult.Held;
			}
			if (!span.SequenceEqual("FURY"u8))
			{
				rejection = "signature_" + Convert.ToHexString(span);
				return TxResult.Ok;
			}
			if (!KingstonFuryProtocol.ModelAccepted(b, ddr5))
			{
				rejection = "model_" + b.ToString("X2") + "_not_accepted_" + (ddr5 ? "ddr5" : "ddr4");
				return TxResult.Ok;
			}
			if (i == 0)
			{
				model = b;
			}
			else if (b != model)
			{
				rejection = "unstable_model_" + model.ToString("X2") + "_" + b.ToString("X2");
				return TxResult.Ok;
			}
		}
		return TxResult.Ok;
	}

	private bool Refuse(byte address, TxResult result)
	{
		if ((result == TxResult.Timeout || (uint)(result - 9) <= 2u || result == TxResult.TransportClosed) ? true : false)
		{
			LastAbort = result.ToString().ToLowerInvariant();
			return false;
		}
		Reject(address, "io_" + result.ToString().ToLowerInvariant());
		return true;
	}

	private void Reject(byte address, string why)
	{
		lock (_sync)
		{
			_failed.Add(address);
		}
		RgbLog.Once("fury:reject:" + address, "fury address=" + address.ToString("X2") + " rejected=" + why + "; no colour writes");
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
		}
	}
}
