using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using ONYX.App.Engine;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class AgentSettingsProjection
{
	private static readonly HashSet<string> RunStartKeep = new HashSet<string>(StringComparer.Ordinal)
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cTI(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMG(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cUf(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMg(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMH(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMh(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cUb(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMI(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMi(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.crR(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.crr(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.crS(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.crs(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.crT(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.crt(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMJ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.crU(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cru(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.crV(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.crv(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMj(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cUF(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMK(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMk(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DML(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMl(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMM(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMm(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSe(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSF(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAq(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAR(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBS(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBs(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBT(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAr(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMN(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMn(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMO(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMo(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMP(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cUQ()
	};

	private static readonly HashSet<string> NeverCarried = new HashSet<string>(StringComparer.Ordinal) { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cUQ() };

	private static readonly Dictionary<string, (string Sig, bool Anchor, bool CardKeyed)> MergedOnCarry = new Dictionary<string, (string, bool, bool)>(StringComparer.Ordinal)
	{
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cTI()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMG(), false, false),
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cUf()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), false, false),
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cUF()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMK(), true, false),
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAq()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAR(), false, true)
	};

	private static readonly Dictionary<string, string> MergedDeathOnCarry = new Dictionary<string, string>(StringComparer.Ordinal)
	{
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.crR()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.crr(),
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cru()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.crV(),
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.crs()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.crS()
	};

	internal static void Commit(AgentSettings s, TuneResult r)
	{
		if (r.HwSignature.Length > 0)
		{
			s.GpuTuneHwSignature = r.HwSignature;
		}
		if (r.ValidatedAtUtc.Length > 0)
		{
			s.GpuTuneValidatedAtUtc = r.ValidatedAtUtc;
		}
		if ((object)r.Ladder != null)
		{
			s.GpuTuneCalibLevel = r.CalibLevel;
		}
		Set(r.BaselineMpxs, delegate(double v)
		{
			s.GpuTuneBaselineMpxs = v;
		});
		Set(r.TempStockC, delegate(float v)
		{
			s.GpuTuneTempStockC = v;
		});
		Set(r.StockHotC, delegate(float v)
		{
			s.GpuTuneStockHotC = v;
		});
		Set(r.PowerStockW, delegate(float v)
		{
			s.GpuTunePowerStockW = v;
		});
		Set(r.StockFanPct, delegate(float v)
		{
			s.GpuTuneStockFanPct = v;
		});
		Set(r.OffsetKhz, delegate(int v)
		{
			s.GpuTuneOffsetKhz = v;
		});
		Set(r.TunedMpxs, delegate(double v)
		{
			s.GpuTuneTunedMpxs = v;
		});
		Set(r.PerfHotC, delegate(float v)
		{
			s.GpuTunePerfHotC = v;
		});
		Set(r.PerfPowerW, delegate(float v)
		{
			s.GpuTunePerfPowerW = v;
		});
		Set(r.PerfFanPct, delegate(float v)
		{
			s.GpuTunePerfFanPct = v;
		});
		Set(r.PerfPlPct, delegate(int v)
		{
			s.GpuTunePerfPlPct = v;
		});
		Set(r.EffOffsetKhz, delegate(int v)
		{
			s.GpuTuneEffOffsetKhz = v;
		});
		Set(r.EffLockMhz, delegate(int v)
		{
			s.GpuTuneEffLockMhz = v;
		});
		Set(r.EffCapPcm, delegate(int v)
		{
			s.GpuTuneEffCapPcm = v;
		});
		Set(r.TempEffC, delegate(float v)
		{
			s.GpuTuneTempEffC = v;
		});
		Set(r.EffHotC, delegate(float v)
		{
			s.GpuTuneEffHotC = v;
		});
		Set(r.PowerEffW, delegate(float v)
		{
			s.GpuTunePowerEffW = v;
		});
		Set(r.EffFanPct, delegate(float v)
		{
			s.GpuTuneEffFanPct = v;
		});
		Set(r.FanPinHeld, delegate(bool v)
		{
			s.GpuTuneFanPinHeld = v;
		});
		Set(r.UvCurve, delegate(string v)
		{
			s.GpuTuneUvCurve = v;
		});
		Set(r.UvCurveNv, delegate(string v)
		{
			s.GpuTuneUvCurveNv = v;
		});
		Set(r.UvDeltaMv, delegate(int v)
		{
			s.GpuTuneUvDeltaMv = v;
		});
		Set(r.UvMvFloor, delegate(int v)
		{
			s.GpuTuneUvMvFloor = v;
		});
		Set(r.UvLastGoodMv, delegate(int v)
		{
			s.GpuTuneUvLastGoodMv = v;
		});
		TuneResult.LadderBase ladder = r.Ladder;
		if ((object)ladder != null)
		{
			Set(ladder.L3CoreKhz, delegate(int v)
			{
				s.GpuTuneL3CoreKhz = v;
			});
			Set(ladder.L3UvOffKhz, delegate(int v)
			{
				s.GpuTuneL3UvOffKhz = v;
			});
			Set(ladder.L3AmdUvMv, delegate(int v)
			{
				s.GpuTuneL3AmdUvMv = v;
			});
			Set(ladder.L3McLockMhz, delegate(int v)
			{
				s.GpuTuneL3McLockMhz = v;
			});
			Set(ladder.L3McOffKhz, delegate(int v)
			{
				s.GpuTuneL3McOffKhz = v;
			});
		}
		Set(r.AmdUvDeltaMv, delegate(int v)
		{
			s.GpuTuneAmdUvDeltaMv = v;
		});
		Set(r.AmdUvAnchorMv, delegate(int v)
		{
			s.GpuTuneAmdUvAnchorMv = v;
		});
		Set(r.AmdUvCapMv, delegate(int v)
		{
			s.GpuTuneAmdUvCapMv = v;
		});
		Set(r.AmdUvGainPct, delegate(double v)
		{
			s.GpuTuneAmdUvGainPct = v;
		});
		Set(r.AmdPerfWithUv, delegate(bool v)
		{
			s.GpuTuneAmdPerfWithUv = v;
		});
		Set(r.AmdUvBoughtClock, delegate(bool v)
		{
			s.GpuTuneAmdUvBoughtClock = v;
		});
		Set(r.AmdMemFloorBound, delegate(bool v)
		{
			s.GpuTuneAmdMemFloorBound = v;
		});
		Set(r.AmdCoolDeltaMhz, delegate(int v)
		{
			s.GpuTuneAmdCoolDeltaMhz = v;
		});
		Set(r.AmdCoolPowerPct, delegate(int v)
		{
			s.GpuTuneAmdCoolPowerPct = v;
		});
		Set(r.AmdCoolUvMv, delegate(int v)
		{
			s.GpuTuneAmdCoolUvMv = v;
		});
		Set(r.AmdMaxCoolDeltaMhz, delegate(int v)
		{
			s.GpuTuneAmdMaxCoolDeltaMhz = v;
		});
		Set(r.AmdMaxCoolFactoryVolt, delegate(bool v)
		{
			s.GpuTuneAmdMaxCoolFactoryVolt = v;
		});
		Set(r.AmdMaxCoolCrash, delegate(string v)
		{
			s.GpuTuneAmdMaxCoolCrash = v;
		});
		TuneResult.MaxCool maxCooling = r.MaxCooling;
		if ((object)maxCooling != null)
		{
			Set(maxCooling.OffsetKhz, delegate(int v)
			{
				s.GpuTuneMaxCoolOffsetKhz = v;
			});
			Set(maxCooling.LockMhz, delegate(int v)
			{
				s.GpuTuneMaxCoolLockMhz = v;
			});
			Set(maxCooling.UvMv, delegate(int v)
			{
				s.GpuTuneMaxCoolUvMv = v;
			});
			Set(maxCooling.PerfPct, delegate(double v)
			{
				s.GpuTuneMaxCoolPerfPct = v;
			});
			Set(maxCooling.TempC, delegate(float v)
			{
				s.GpuTuneMaxCoolTempC = v;
			});
			Set(maxCooling.HotC, delegate(float v)
			{
				s.GpuTuneMaxCoolHotC = v;
			});
			Set(maxCooling.PowerW, delegate(float v)
			{
				s.GpuTuneMaxCoolPowerW = v;
			});
			Set(maxCooling.FanPct, delegate(float v)
			{
				s.GpuTuneMaxCoolFanPct = v;
			});
		}
		Set(r.CoolBlockedReason, delegate(string v)
		{
			s.GpuTuneCoolBlockedReason = v;
		});
		Set(r.MemOffsetKhz, delegate(int v)
		{
			s.GpuTuneMemOffsetKhz = v;
		});
		Set(r.MemLastCleanKhz, delegate(int v)
		{
			s.GpuTuneMemLastCleanKhz = v;
		});
		Set(r.MemValidatedMin, delegate(int v)
		{
			s.GpuTuneMemValidatedMin = v;
		});
		Set(r.MemGainBand, delegate(string v)
		{
			s.GpuTuneMemGainBand = v;
		});
		Set(r.MemBoundaryUnknown, delegate(bool v)
		{
			s.GpuTuneMemBoundaryUnknown = v;
		});
		Set(r.MemProfile, delegate(string v)
		{
			s.GpuTuneMemProfile = v;
		});
		GpuProfileMeasurement.BindCoreResult(s, r);
	}

	internal static void ClearMaxCool(AgentSettings s)
	{
		s.GpuTuneMaxCoolMeasurementBinding = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		s.GpuTuneMaxCoolLockMhz = 0;
		s.GpuTuneMaxCoolOffsetKhz = 0;
		s.GpuTuneMaxCoolPerfPct = 0.0;
		s.GpuTuneMaxCoolTempC = 0f;
		s.GpuTuneMaxCoolPowerW = 0f;
		s.GpuTuneMaxCoolHotC = 0f;
		s.GpuTuneMaxCoolFanPct = 0f;
		s.GpuTuneMaxCoolUvMv = 0;
		s.GpuTuneAmdMaxCoolDeltaMhz = 0;
		s.GpuTuneAmdMaxCoolFactoryVolt = false;
	}

	private static PropertyInfo[] TuneProps()
	{
		return (from p in typeof(AgentSettings).GetProperties()
			where p.Name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHc(), StringComparison.Ordinal) && p.CanRead && p.CanWrite
			select p).OrderBy<PropertyInfo, string>((PropertyInfo p) => p.Name, StringComparer.Ordinal).ToArray();
	}

	internal static PropertyInfo[] RunResultProps(bool mem)
	{
		return (from p in TuneProps()
			where !RunStartKeep.Contains(p.Name) && p.Name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSY(), StringComparison.Ordinal) == mem
			select p).ToArray();
	}

	internal static string[] BoundaryFieldsMissingFromCarryMap()
	{
		return (from p in TuneProps()
			where p.PropertyType == typeof(int) && (p.Name.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSv(), StringComparison.Ordinal) || p.Name.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSW(), StringComparison.Ordinal) || p.Name.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSw(), StringComparison.Ordinal) || p.Name.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSX(), StringComparison.Ordinal) || p.Name.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSx(), StringComparison.Ordinal)) && !MergedOnCarry.ContainsKey(p.Name) && !MergedDeathOnCarry.ContainsKey(p.Name)
			select p.Name).ToArray();
	}

	internal static int CarryDeathMv(string name, int ontoMv, string ontoSig, int fromMv, string fromSig)
	{
		if (!MergedDeathOnCarry.ContainsKey(name) || ontoSig.Length == 0 || !GpuIdentity.MemoryApplies(ontoSig, fromSig, GpuIdentity.Known(fromSig)))
		{
			return fromMv;
		}
		if (!(name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.crR()) && !(name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cru()))
		{
			return Math.Max(ontoMv, fromMv);
		}
		return BoundaryMemory.MergeUvDeath(ontoMv, fromMv);
	}

	internal static int CarryBoundary(string name, int ontoKhz, string ontoSig, int fromKhz, string fromSig)
	{
		if (!MergedOnCarry.TryGetValue(name, out (string, bool, bool) value))
		{
			return fromKhz;
		}
		int prevKhz = ((value.Item1.Length == 0) ? ontoKhz : (value.Item3 ? BoundaryMemory.RememberedByCard(ontoKhz, ontoSig, fromSig) : BoundaryMemory.Remembered(ontoKhz, ontoSig, fromSig)));
		if (!value.Item2)
		{
			return BoundaryMemory.MergeFatal(prevKhz, fromKhz);
		}
		return BoundaryMemory.MergeAnchor(prevKhz, fromKhz);
	}

	internal static Dictionary<string, object?> CaptureTuneState(AgentSettings s)
	{
		return TuneProps().ToDictionary<PropertyInfo, string, object>((PropertyInfo p) => p.Name, (PropertyInfo p) => p.GetValue(s), StringComparer.Ordinal);
	}

	internal static string[] CarryChangedTuneState(AgentSettings from, AgentSettings onto, Dictionary<string, object?> baseline)
	{
		List<string> list = new List<string>();
		Dictionary<string, string> dictionary = MergedDeathOnCarry.Values.ToDictionary<string, string, string>((string v) => v, (string v) => SigOf(onto, v), StringComparer.Ordinal);
		PropertyInfo[] array = TuneProps();
		foreach (PropertyInfo propertyInfo in array)
		{
			if (NeverCarried.Contains(propertyInfo.Name) || !baseline.TryGetValue(propertyInfo.Name, out object value))
			{
				continue;
			}
			object obj = propertyInfo.GetValue(from);
			if (!object.Equals(obj, value))
			{
				object value2 = propertyInfo.GetValue(onto);
				string value4;
				if (MergedOnCarry.TryGetValue(propertyInfo.Name, out (string, bool, bool) value3) && obj is int fromKhz)
				{
					obj = CarryBoundary(propertyInfo.Name, (value2 as int?).GetValueOrDefault(), SigOf(onto, value3.Item1), fromKhz, SigOf(from, value3.Item1));
				}
				else if (MergedDeathOnCarry.TryGetValue(propertyInfo.Name, out value4) && obj is int fromMv)
				{
					obj = CarryDeathMv(propertyInfo.Name, (value2 as int?).GetValueOrDefault(), dictionary[value4], fromMv, SigOf(from, value4));
				}
				else if (propertyInfo.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBs() && obj is long val)
				{
					obj = Math.Max((value2 as long?).GetValueOrDefault(), val);
				}
				if (!object.Equals(obj, value2))
				{
					propertyInfo.SetValue(onto, obj);
					list.Add(propertyInfo.Name);
				}
			}
		}
		return list.ToArray();
	}

	private static string SigOf(AgentSettings s, string prop)
	{
		object obj;
		if (prop.Length != 0)
		{
			obj = typeof(AgentSettings).GetProperty(prop)?.GetValue(s) as string;
			if (obj == null)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
		}
		else
		{
			obj = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return (string)obj;
	}

	internal static Dictionary<string, object?> CaptureRunResults(AgentSettings s, bool mem)
	{
		return RunResultProps(mem).ToDictionary<PropertyInfo, string, object>((PropertyInfo p) => p.Name, (PropertyInfo p) => p.GetValue(s), StringComparer.Ordinal);
	}

	internal static void ClearRunResults(AgentSettings s, bool mem)
	{
		PropertyInfo[] array = RunResultProps(mem);
		foreach (PropertyInfo propertyInfo in array)
		{
			propertyInfo.SetValue(s, (propertyInfo.PropertyType == typeof(string)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : Activator.CreateInstance(propertyInfo.PropertyType));
		}
	}

	internal static string SerializeSnapshot(Dictionary<string, object?> snapshot)
	{
		return JsonSerializer.Serialize(snapshot.Where<KeyValuePair<string, object>>((KeyValuePair<string, object> kv) => kv.Key != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cUQ()).ToDictionary((KeyValuePair<string, object> kv) => kv.Key, (KeyValuePair<string, object> kv) => kv.Value));
	}

	internal static int RestoreSnapshotJson(AgentSettings s, string json)
	{
		if (json.Length == 0)
		{
			return 0;
		}
		Dictionary<string, JsonElement> dictionary;
		try
		{
			dictionary = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json);
		}
		catch
		{
			return 0;
		}
		if (dictionary == null)
		{
			return 0;
		}
		int num = 0;
		PropertyInfo[] array = TuneProps();
		foreach (PropertyInfo propertyInfo in array)
		{
			if (dictionary.TryGetValue(propertyInfo.Name, out var value))
			{
				try
				{
					object value2 = JsonSerializer.Deserialize(value.GetRawText(), propertyInfo.PropertyType);
					propertyInfo.SetValue(s, value2);
					num++;
				}
				catch
				{
				}
			}
		}
		return num;
	}

	internal static Dictionary<string, object?> DeserializeRunSnapshot(AgentSettings s, string json, bool mem)
	{
		AgentSettings agentSettings = new AgentSettings();
		PropertyInfo[] array = RunResultProps(mem);
		foreach (PropertyInfo propertyInfo in array)
		{
			propertyInfo.SetValue(agentSettings, propertyInfo.GetValue(s));
		}
		RestoreSnapshotJson(agentSettings, json);
		return CaptureRunResults(agentSettings, mem);
	}

	internal static string[] SnapshotFieldsOutsideAxis(string json, bool mem)
	{
		if (json.Length == 0)
		{
			return Array.Empty<string>();
		}
		Dictionary<string, JsonElement> raw;
		try
		{
			raw = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json);
		}
		catch
		{
			return Array.Empty<string>();
		}
		if (raw == null)
		{
			return Array.Empty<string>();
		}
		HashSet<string> mine = new HashSet<string>(from p in RunResultProps(mem)
			select p.Name, StringComparer.Ordinal);
		return (from p in TuneProps()
			where raw.ContainsKey(p.Name) && !mine.Contains(p.Name)
			select p.Name).OrderBy<string, string>((string n) => n, StringComparer.Ordinal).ToArray();
	}

	internal static string[] RestoreSnapshotOutsideAxis(AgentSettings s, string json, bool mem)
	{
		string[] array = SnapshotFieldsOutsideAxis(json, mem);
		if (array.Length == 0)
		{
			return array;
		}
		AgentSettings agentSettings = new AgentSettings();
		PropertyInfo[] array2 = TuneProps();
		foreach (PropertyInfo propertyInfo in array2)
		{
			propertyInfo.SetValue(agentSettings, propertyInfo.GetValue(s));
		}
		RestoreSnapshotJson(agentSettings, json);
		HashSet<string> hashSet = new HashSet<string>(array, StringComparer.Ordinal);
		List<string> list = new List<string>();
		array2 = TuneProps();
		foreach (PropertyInfo propertyInfo2 in array2)
		{
			if (hashSet.Contains(propertyInfo2.Name))
			{
				object value = propertyInfo2.GetValue(agentSettings);
				if (!object.Equals(value, propertyInfo2.GetValue(s)))
				{
					propertyInfo2.SetValue(s, value);
					list.Add(propertyInfo2.Name);
				}
			}
		}
		return list.ToArray();
	}

	internal static void RestoreRunResults(AgentSettings s, Dictionary<string, object?> snapshot)
	{
		foreach (PropertyInfo item in RunResultProps(mem: false).Concat(RunResultProps(mem: true)))
		{
			if (snapshot.TryGetValue(item.Name, out object value))
			{
				item.SetValue(s, value);
			}
		}
	}

	internal static void ClearStalePerfMeasurement(AgentSettings s)
	{
		s.GpuTunePerfMeasurementBinding = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		s.GpuTunePerfPlPct = 0;
		s.GpuTuneTunedMpxs = 0.0;
		s.GpuTunePerfPowerW = 0f;
		s.GpuTunePerfHotC = 0f;
		s.GpuTunePerfFanPct = 0f;
	}

	internal static void ClearTuneResults(AgentSettings s)
	{
		ClearMaxCool(s);
		s.GpuTuneHwSignature = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		s.GpuTuneValidatedAtUtc = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		s.GpuTuneCalibLevel = 0;
		s.GpuTunePerfMeasurementBinding = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		s.GpuTuneCoolMeasurementBinding = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		s.GpuTuneMaxCoolMeasurementBinding = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		s.GpuTuneBaselineMpxs = 0.0;
		s.GpuTuneTempStockC = 0f;
		s.GpuTuneStockHotC = 0f;
		s.GpuTunePowerStockW = 0f;
		s.GpuTuneStockFanPct = 0f;
		s.GpuTuneOffsetKhz = 0;
		s.GpuTuneTunedMpxs = 0.0;
		s.GpuTunePerfHotC = 0f;
		s.GpuTunePerfPowerW = 0f;
		s.GpuTunePerfFanPct = 0f;
		s.GpuTunePerfPlPct = 0;
		s.GpuTuneEffOffsetKhz = 0;
		s.GpuTuneEffLockMhz = 0;
		s.GpuTuneEffCapPcm = 0;
		s.GpuTuneTempEffC = 0f;
		s.GpuTuneEffHotC = 0f;
		s.GpuTunePowerEffW = 0f;
		s.GpuTuneEffFanPct = 0f;
		s.GpuTuneFanPinHeld = false;
		s.GpuTuneUvCurve = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		s.GpuTuneUvCurveNv = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		s.GpuTuneUvDeltaMv = 0;
		s.GpuTuneUvMvFloor = 0;
		s.GpuTuneUvLastGoodMv = 0;
		s.GpuTuneL3CoreKhz = 0;
		s.GpuTuneL3UvOffKhz = 0;
		s.GpuTuneL3AmdUvMv = 0;
		s.GpuTuneL3McLockMhz = 0;
		s.GpuTuneL3McOffKhz = 0;
		s.GpuTuneAmdUvDeltaMv = 0;
		s.GpuTuneAmdUvAnchorMv = 0;
		s.GpuTuneAmdUvBoughtClock = false;
		s.GpuTuneAmdMemFloorBound = false;
		s.GpuTuneAmdUvCapMv = 0;
		s.GpuTuneAmdUvGainPct = 0.0;
		s.GpuTuneAmdPerfWithUv = false;
		s.GpuTuneAmdCoolDeltaMhz = 0;
		s.GpuTuneAmdCoolPowerPct = 0;
		s.GpuTuneAmdCoolUvMv = 0;
		s.GpuTuneCoolBlockedReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		s.GpuTuneMemOffsetKhz = 0;
		s.GpuTuneMemLastCleanKhz = 0;
		s.GpuTuneMemValidatedMin = 0;
		s.GpuTuneMemGainBand = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		s.GpuTuneMemBoundaryUnknown = false;
		s.GpuTuneMemProfile = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		s.GpuTuneCoreAnchorKhz = 0;
		s.GpuTuneCoreAnchorSig = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		s.GpuTuneLiveProfile = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		s.GpuTuneLiveDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		s.GpuTuneExpiredWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	internal static void NoteExpiry(AgentSettings s, string whyKey, int keepAnchorKhz, string keepAnchorSig)
	{
		s.GpuTuneExpiredWhy = whyKey;
		if (keepAnchorKhz > 0 && keepAnchorSig.Length != 0)
		{
			s.GpuTuneCoreAnchorKhz = keepAnchorKhz;
			s.GpuTuneCoreAnchorSig = keepAnchorSig;
		}
	}

	private static void Set<T>(T? value, Action<T> apply) where T : struct
	{
		if (value.HasValue)
		{
			T valueOrDefault = value.GetValueOrDefault();
			apply(valueOrDefault);
		}
	}

	private static void Set(string? value, Action<string> apply)
	{
		if (value != null)
		{
			apply(value);
		}
	}
}
