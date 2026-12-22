using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal static class RgbRamIdentityDiagnostic
{
	private sealed class Capture
	{
		private readonly GuardedSmbus _bus;

		private readonly IRgbClock _clock;

		private readonly Func<bool> _allowed;

		private readonly Action<string>? _evidence;

		private readonly string _model;

		private readonly bool _gigabyte;

		private readonly int _moduleCount;

		private readonly long _start;

		private readonly List<string> _addresses = new List<string>();

		private int _signatureReads;

		private int _pairsRequested;

		private int _pairsCompleted;

		private int _identityAddresses;

		private int _calls;

		private long _pairElapsedTotal;

		private long _pairElapsedMax;

		private long _lastPairElapsed;

		private ushort _lastPairRegister;

		private TxResult? _lastPairResult;

		private string? _stop;

		public Capture(GuardedSmbus bus, SmbiosInfo smbios, IRgbClock clock, Func<bool> allowed, Action<string>? evidence, string cls)
		{
			_bus = bus;
			_clock = clock;
			_allowed = allowed;
			_evidence = evidence;
			_start = clock.NowMs;
			_model = ((cls == "kingmax_archon_ddr5") ? "HZH2MH4-S28" : "AX5U5200C3816G-DCLAR");
			_moduleCount = smbios.Memory.Count;
			_gigabyte = smbios.BoardManufacturer.Contains("gigabyte", StringComparison.OrdinalIgnoreCase);
		}

		private bool Before(bool gap = true)
		{
			if (gap && _calls++ > 0)
			{
				_clock.Sleep(25);
			}
			if (!_allowed())
			{
				_stop = "held";
			}
			else if (_clock.NowMs - _start >= 15000)
			{
				_stop = "budget";
			}
			else if (_bus.Closed || _bus.Paused)
			{
				_stop = "bus_closed_or_paused";
			}
			return _stop == null;
		}

		private string Finish(string reason)
		{
			string[] array = new string[33]
			{
				"model=",
				_model,
				" result=",
				reason,
				" signature_reads_requested=",
				_signatureReads.ToString(),
				" pointer_writes_requested=",
				_pairsRequested.ToString(),
				" identity_reads_requested=",
				_pairsRequested.ToString(),
				" identity_pairs_completed=",
				_pairsCompleted.ToString(),
				" pair_ms_total=",
				_pairElapsedTotal.ToString(),
				" pair_ms_max=",
				_pairElapsedMax.ToString(),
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
				null,
				null,
				null
			};
			TxResult? lastPairResult = _lastPairResult;
			array[17] = ((!lastPairResult.HasValue) ? "none" : _lastPairRegister.ToString("X4"));
			array[18] = " last_pair_ms=";
			array[19] = _lastPairElapsed.ToString();
			array[20] = " last_pair_tx=";
			array[21] = _lastPairResult?.ToString() ?? "none";
			array[22] = " data_writes=0 promoted=false support=diagnostic_only modules=";
			array[23] = _moduleCount.ToString();
			array[24] = " ms=";
			array[25] = (_clock.NowMs - _start).ToString();
			array[26] = " budget_ms=";
			array[27] = 15000.ToString();
			array[28] = " pair_cap=";
			array[29] = 736.ToString();
			array[30] = (_gigabyte ? " skip=74" : "");
			array[31] = " addresses=";
			array[32] = string.Join(",", _addresses);
			return string.Concat(array);
		}

		public string Run()
		{
			_bus.BeginDetectionPass();
			for (byte b = 112; b <= 119; b++)
			{
				if (!_gigabyte || b != 116)
				{
					bool flag = true;
					string text = b.ToString("X2");
					for (byte b2 = 160; b2 <= 175; b2++)
					{
						if (!Before())
						{
							return Finish(_stop);
						}
						long nowMs = _clock.NowMs;
						TxResult txResult = _bus.Probe.ReadByteData(b, b2, out var value);
						_signatureReads++;
						if (_clock.NowMs - nowMs >= 100)
						{
							_addresses.Add(text + "=slow:" + txResult);
							return Finish("slow");
						}
						switch (txResult)
						{
						case TxResult.Nack:
							_addresses.Add(text + "=nak@" + b2.ToString("X2"));
							flag = false;
							break;
						default:
							_addresses.Add(text + "=" + txResult);
							return Finish("stopped");
						case TxResult.Ok:
							if (value == b2 - 160)
							{
								continue;
							}
							_addresses.Add(text + "=" + b2.ToString("X2") + ":" + value.ToString("X2"));
							flag = false;
							break;
						}
						break;
					}
					if (flag)
					{
						_addresses.Add(text + "=ene-signature");
						if (b == 119)
						{
							Emit(b, "result=default_address_identity_deferred pointer_writes_requested=0");
						}
						else
						{
							if (_identityAddresses++ >= 4)
							{
								return Finish("address_cap");
							}
							if (!Identity(b))
							{
								return Finish(_stop ?? "identity_stopped");
							}
						}
					}
				}
			}
			return Finish("complete");
		}

		private bool Identity(byte addr)
		{
			SmbusDeviceHandle handle;
			try
			{
				handle = _bus.Bind(addr, EneIdentityPolicy.Diagnostic, DiagnosticCaps, "ram-diagnostic:" + addr.ToString("X2"));
			}
			catch (InvalidOperationException)
			{
				_stop = "bind_refused";
				Emit(addr, "result=bind_refused");
				return false;
			}
			try
			{
				string text = null;
				(string, ushort, int)[] array = new (string, ushort, int)[4]
				{
					("name", 4096, 16),
					("micron_a", 4133, 6),
					("micron_b", 4144, 6),
					("config", 7168, 64)
				};
				for (int num = 0; num < array.Length; num++)
				{
					(string, ushort, int) tuple = array[num];
					byte[] array2 = new byte[tuple.Item3];
					byte[] array3 = new byte[tuple.Item3];
					int num2 = Read(handle, tuple.Item2, array2);
					int num3 = ((num2 == array2.Length && _stop == null) ? Read(handle, tuple.Item2, array3) : 0);
					bool flag = num2 == array2.Length && num3 == array3.Length && _stop == null;
					bool flag2 = flag && array2.AsSpan().SequenceEqual(array3);
					string[] array4 = new string[18]
					{
						"field=",
						tuple.Item1,
						" range=",
						tuple.Item2.ToString("X4"),
						"-",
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
					int leds = tuple.Item2 + tuple.Item3 - 1;
					array4[5] = leds.ToString("X4");
					array4[6] = " bytes_first=";
					array4[7] = num2.ToString();
					array4[8] = " bytes_second=";
					array4[9] = num3.ToString();
					array4[10] = " first=";
					array4[11] = Convert.ToHexString(array2.AsSpan(0, num2));
					array4[12] = " second=";
					array4[13] = Convert.ToHexString(array3.AsSpan(0, num3));
					array4[14] = " consistent=";
					array4[15] = (flag2 ? "true" : "false");
					array4[16] = " result=";
					ref string reference = ref array4[17];
					object obj;
					if (flag)
					{
						obj = (flag2 ? "captured" : "unstable");
					}
					else
					{
						obj = _stop ?? "incomplete";
					}
					reference = (string)obj;
					string text2 = string.Concat(array4);
					if ((tuple.Item1 == "name") & flag2)
					{
						string text3 = Encoding.ASCII.GetString(array2).TrimEnd('\0');
						text = text3;
						text2 = text2 + " name=" + new string(text3.Select((char c) => (c < '!' || c > '~' || c == '=') ? '_' : c).ToArray()) + " known_generation=" + (EneDram.Generation(text3).HasValue ? "true" : "false") + " ddr5_profile_permitted=" + ((text3 == "AUDA0-E6K5-0101") ? "true" : "false");
					}
					int num4;
					if ((tuple.Item1 == "config") & flag2)
					{
						(ushort, int)? tuple2 = ((text == null) ? (((ushort, int)?)null) : EneDram.Generation(text));
						if (tuple2.HasValue)
						{
							(ushort, int) valueOrDefault = tuple2.GetValueOrDefault();
							if (text == "AUDA0-E6K5-0101")
							{
								num4 = (EneDram.ConfigSane(array2, valueOrDefault.Item2, out leds) ? 1 : 0);
								goto IL_03a4;
							}
						}
						num4 = 0;
						goto IL_03a4;
					}
					goto IL_0432;
					IL_03a4:
					bool flag3 = (byte)num4 != 0;
					text2 = text2 + " reported_leds=" + array2[2] + " zone_counts=" + Convert.ToHexString(array2.AsSpan(3, 8)) + " zone_channels=" + Convert.ToHexString(array2.AsSpan(19, 8)) + " standard_ddr5_config_valid=" + (flag3 ? "true" : "false") + " control_supported=false";
					goto IL_0432;
					IL_0432:
					if (tuple.Item1.StartsWith("micron", StringComparison.Ordinal) & flag2)
					{
						text2 = text2 + " micron_marker=" + (array2.AsSpan().SequenceEqual(EneDram.Micron) ? "true" : "false");
					}
					Emit(addr, text2);
					if (!flag)
					{
						return false;
					}
					if (!flag2)
					{
						_stop = "unstable";
						return false;
					}
					if (tuple.Item1.StartsWith("micron", StringComparison.Ordinal) && array2.AsSpan().SequenceEqual(EneDram.Micron))
					{
						_stop = "micron_excluded";
						return false;
					}
				}
				return true;
			}
			finally
			{
				_bus.RemovePermit(addr);
			}
		}

		private int Read(SmbusDeviceHandle handle, ushort reg, byte[] target)
		{
			byte[] array = new byte[1];
			int num = 0;
			while (num < target.Length)
			{
				int num2 = Math.Min(2, target.Length - num);
				if (_pairsRequested + num2 > 736)
				{
					_stop = "pair_cap";
					break;
				}
				if (!Before())
				{
					break;
				}
				for (int i = 0; i < num2; i++)
				{
					if (!Before(gap: false))
					{
						break;
					}
					long nowMs = _clock.NowMs;
					ushort num3 = (ushort)(reg + num);
					_pairsRequested++;
					TxResult txResult = handle.Execute(EneDram.ReadRegs(num3), array);
					long num4 = _clock.NowMs - nowMs;
					_pairElapsedTotal += num4;
					_pairElapsedMax = Math.Max(_pairElapsedMax, num4);
					_lastPairRegister = num3;
					_lastPairElapsed = num4;
					_lastPairResult = txResult;
					if (txResult == TxResult.Ok)
					{
						target[num++] = array[0];
						_pairsCompleted++;
					}
					if (txResult != TxResult.Ok)
					{
						_stop = "io_" + txResult;
						break;
					}
					if (num4 >= 100)
					{
						_stop = "slow";
						break;
					}
				}
				if (_stop != null)
				{
					break;
				}
			}
			return num;
		}

		private void Emit(byte addr, string detail)
		{
			string text = "ram identity evidence model=" + _model + " addr=" + addr.ToString("X2") + " " + detail + " data_writes=0 promoted=false";
			if (_evidence != null)
			{
				_evidence(text);
			}
			else
			{
				RetainEvidence(text);
			}
		}
	}

	public const string Class = "kingmax_archon_ddr5";

	public const string AdataClass = "adata_lancer_ddr5";

	public const int GapMs = 25;

	public const int BudgetMs = 15000;

	public const int SlowReadMs = 100;

	public const int ConfigCaptureLength = 64;

	public const int MaxIdentityAddresses = 4;

	public const int MaxIdentityPairs = 736;

	private static readonly RgbDeviceCaps DiagnosticCaps = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 0, HwSpeed: false, HwBrightness: false, PreferHwForFree: false, ReadOnly: true);

	internal static string EvidenceKey(string line)
	{
		string text = Token(line, "field");
		return "support/" + ((text == "config") ? "config" : "controller_identity") + ":ram-diagnostic:" + Token(line, "model") + ":" + Token(line, "addr") + ":" + text;
		static string Token(string text2, string key)
		{
			string[] array = text2.Split(' ', StringSplitOptions.RemoveEmptyEntries);
			foreach (string text3 in array)
			{
				if (text3.StartsWith(key + "=", StringComparison.Ordinal))
				{
					string text4 = text3;
					int num = key.Length + 1;
					return text4.Substring(num, text4.Length - num).Substring(0, Math.Min(64, text3.Length - key.Length - 1));
				}
			}
			return "unknown";
		}
	}

	internal static void RetainEvidence(string line)
	{
		RgbLog.Evidence(EvidenceKey(line), "diagnostic:ram-controller:" + line, line);
	}

	public static string? Classify(SmbiosInfo s)
	{
		int count = s.Memory.Count;
		bool flag = ((count < 1 || count > 4) ? true : false);
		if (flag || s.Memory.Any((SmbiosMemory m) => m.MemoryType != 34 || m.FormFactor != 9))
		{
			return null;
		}
		if (s.Memory.All((SmbiosMemory m) => DramIdentity.IsKingmaxManufacturer(m.Manufacturer) && string.Equals(m.PartNumber?.Trim(), "HZH2MH4-S28", StringComparison.OrdinalIgnoreCase)))
		{
			return "kingmax_archon_ddr5";
		}
		if (s.Memory.All((SmbiosMemory m) =>
		{
			string text = DramIdentity.Normalize(m.Manufacturer);
			return ((text == "adata" || text == "adatatechnology") ? true : false) && string.Equals(m.PartNumber?.Trim(), "AX5U5200C3816G-DCLAR", StringComparison.OrdinalIgnoreCase);
		}))
		{
			return "adata_lancer_ddr5";
		}
		return null;
	}

	public static bool Candidate(SmbiosInfo s)
	{
		return Classify(s) != null;
	}

	public static string Run(GuardedSmbus bus, SmbiosInfo smbios, IRgbClock clock, Func<bool> allowed, Action<string>? evidence = null)
	{
		string text = Classify(smbios);
		if (text == null || !SmbusDimm.IsDdr5(bus.Generation))
		{
			return "ineligible reads=0 writes=0";
		}
		return new Capture(bus, smbios, clock, allowed, evidence, text).Run();
	}
}
