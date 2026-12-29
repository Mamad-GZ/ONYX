using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace ONYX.App.Engine;

/// <summary>
/// Per-fan control settings as they are stored in one profile. Every field
/// here is part of the persisted fan-control contract: the key set must stay
/// identical between <see cref="FanProfileStore.SettingsDict"/> (write) and
/// <see cref="FanProfileStore.ParseSettings"/> (read), otherwise a saved
/// setting silently reverts to its default on the next start.
/// </summary>
internal sealed class FanSettings
{
	public bool Enabled;
	public string Mode = "curve";
	// Which quick preset produced the current curve. "custom" means the user
	// edited points/mode directly. It is a label, never a control input.
	public string Preset = "custom";
	public string SourceId = "";
	public double MinTemp = 40.0;
	public double MinPct = 20.0;
	public double MaxTemp = 75.0;
	public double MaxPct = 100.0;
	public double FixedPct = 50.0;
	// Calibration-derived duty boundaries (no ONYX-level min/max limits:
	// the hardware control range is the only ceiling). StartPct/StopPct are
	// -1 until a calibration produced a measured value; AllowStop is only
	// honored when the hardware and the calibration confirmed stopping.
	public bool AllowStop;
	public double StartPct = -1.0;
	public double StopPct = -1.0;
	// Duty slew limits in percent-per-second of the commanded fan speed.
	// Spin-up caps how fast the fan may accelerate (even during sudden
	// temperature spikes); spin-down caps how fast it may decelerate.
	// 0 = instant. Applied in every mode; hysteresis is unrelated.
	public double SpinUp = 12.0;
	public double SpinDown = 6.0;
	// Temperature response shaping. ResponseSeconds is a first-order
	// low-pass on the temperature the curve sees (0 = instant, 5 = calm);
	// HysteresisC holds the last curve duty until the temperature moves
	// by at least this many degrees.
	public double ResponseSeconds = 2.0;
	public double HysteresisC = 0.5;
	// The curve the fan is driving right now (the preset's curve, or the
	// user's own points while the preset is "custom").
	public List<double[]> Curve = new List<double[]>();
	// The user's own curve for the "custom" preset, kept in its own field.
	// Curve is regenerated every time Silent/Balanced/Cool is selected, so
	// storing the custom points there too meant the next preset selection
	// destroyed them: the Custom preset then came back with whatever curve
	// was current (or the defaults). Nothing except an explicit curve edit
	// writes this field.
	public List<double[]> CustomCurve = new List<double[]>();
}

/// <summary>
/// One named profile. Built-in profiles (Silent/Balanced/Cool) are persisted
/// exactly like user profiles so a built-in keeps its edited state across
/// save, load and profile switches; <see cref="Builtin"/> only gates rename
/// and delete. Dropping built-ins from the store is what used to reset them
/// to defaults on every restart.
/// </summary>
internal sealed class Profile
{
	public string Name = "";
	public bool Builtin;
	public Dictionary<string, FanSettings> Fans = new Dictionary<string, FanSettings>();
}

/// <summary>
/// Pure persistence rules for fan profiles: deep copy, field-for-field
/// equality, and the JSON contract shared by FanControlHub.Save/Load.
/// No hardware, no file IO and no services, so the rules harness compiles
/// this file directly and can round-trip the exact production code.
/// </summary>
internal static class FanProfileStore
{
	/// <summary>Deep copy, including every curve point (no shared lists).</summary>
	internal static FanSettings Clone(FanSettings s) => new FanSettings
	{
		Enabled = s.Enabled,
		Mode = s.Mode,
		Preset = s.Preset,
		SourceId = s.SourceId,
		MinTemp = s.MinTemp,
		MinPct = s.MinPct,
		MaxTemp = s.MaxTemp,
		MaxPct = s.MaxPct,
		FixedPct = s.FixedPct,
		AllowStop = s.AllowStop,
		StartPct = s.StartPct,
		StopPct = s.StopPct,
		SpinUp = s.SpinUp,
		SpinDown = s.SpinDown,
		ResponseSeconds = s.ResponseSeconds,
		HysteresisC = s.HysteresisC,
		Curve = CloneCurve(s.Curve),
		CustomCurve = CloneCurve(s.CustomCurve)
	};

	/// <summary>Deep copy of a point list; malformed points read as (0,0).</summary>
	internal static List<double[]> CloneCurve(IReadOnlyList<double[]>? pts)
	{
		List<double[]> outPts = new List<double[]>();
		if (pts == null)
		{
			return outPts;
		}
		foreach (double[] p in pts)
		{
			outPts.Add(new double[] { p.Length > 0 ? p[0] : 0, p.Length > 1 ? p[1] : 0 });
		}
		return outPts;
	}

	internal static bool SameCurve(IReadOnlyList<double[]> a, IReadOnlyList<double[]> b)
	{
		if (a.Count != b.Count)
		{
			return false;
		}
		for (int i = 0; i < a.Count; i++)
		{
			if (a[i].Length != b[i].Length)
			{
				return false;
			}
			for (int j = 0; j < a[i].Length; j++)
			{
				if (a[i][j] != b[i][j])
				{
					return false;
				}
			}
		}
		return true;
	}

	internal static Profile CloneProfile(Profile p)
	{
		Profile q = new Profile
		{
			Name = p.Name,
			Builtin = p.Builtin,
		};
		foreach (KeyValuePair<string, FanSettings> kv in p.Fans)
		{
			q.Fans[kv.Key] = Clone(kv.Value);
		}
		return q;
	}

	internal static bool SameSettings(FanSettings a, FanSettings b)
	{
		// The stored custom curve is part of the state: a staged edit to it
		// must raise the dirty flag and a difference must never compare equal.
		return FanSafetyRules.SettingsEqual(
			a.Enabled, a.Mode, a.Preset, a.SourceId,
			a.MinTemp, a.MinPct, a.MaxTemp, a.MaxPct, a.FixedPct,
			a.AllowStop, a.StartPct, a.StopPct,
			a.SpinUp, a.SpinDown, a.ResponseSeconds, a.HysteresisC, a.Curve,
			b.Enabled, b.Mode, b.Preset, b.SourceId,
			b.MinTemp, b.MinPct, b.MaxTemp, b.MaxPct, b.FixedPct,
			b.AllowStop, b.StartPct, b.StopPct,
			b.SpinUp, b.SpinDown, b.ResponseSeconds, b.HysteresisC, b.Curve)
			&& SameCurve(a.CustomCurve, b.CustomCurve);
	}

	internal static bool ProfilesEqual(Profile a, Profile b)
	{
		HashSet<string> keys = new HashSet<string>(a.Fans.Keys, StringComparer.Ordinal);
		keys.UnionWith(b.Fans.Keys);
		foreach (string k in keys)
		{
			if (!a.Fans.TryGetValue(k, out FanSettings? x) || !b.Fans.TryGetValue(k, out FanSettings? y) || !SameSettings(x, y))
			{
				return false;
			}
		}
		return true;
	}

	/// <summary>
	/// Selects a quick preset on a fan's staged settings.
	/// <para>
	/// Curve is the preset's own shape and is regenerated here, which is
	/// exactly why the user's custom points must not live in it: they are
	/// restored from <see cref="FanSettings.CustomCurve"/> instead, so
	/// switching Silent/Balanced/Cool/Custom round-trip can never destroy a
	/// saved Custom curve and re-selecting Custom restores it point for point.
	/// </para>
	/// </summary>
	internal static void SelectPreset(FanSettings fs, string preset, string role)
	{
		string p = FanProfileRules.NormalizePreset(preset);
		fs.Mode = "curve";
		fs.Preset = p;
		if (!string.Equals(p, "custom", StringComparison.OrdinalIgnoreCase))
		{
			fs.Curve = PresetCurve(p, role);
			return;
		}
		if (fs.CustomCurve.Count > 0)
		{
			fs.Curve = CloneCurve(fs.CustomCurve);
		}
		else if (fs.Curve.Count == 0)
		{
			fs.Curve = PresetCurve("balanced", role);
		}
		if (fs.CustomCurve.Count == 0)
		{
			// First time this fan lands on Custom: whatever curve is showing
			// becomes its custom curve, so it survives the next preset hop.
			fs.CustomCurve = CloneCurve(fs.Curve);
		}
	}

	/// <summary>
	/// A user curve edit. Editing points always means "custom", and the edit
	/// is recorded as the stored custom curve as well as the live one.
	/// Returns false when the edit is too small to be a curve.
	/// </summary>
	internal static bool SetCurve(FanSettings fs, List<double[]> pts)
	{
		if (pts.Count < 2)
		{
			return false;
		}
		fs.Curve = pts;
		fs.Preset = "custom";
		fs.CustomCurve = CloneCurve(pts);
		return true;
	}

	/// <summary>
	/// Commits staged settings to the applied snapshot (always) and to the
	/// saved profile (only for a profile-wide Apply, i.e. <c>only</c> is null).
	/// <para>
	/// A single-fan "Apply Fan" is a hardware action, not a profile save: it
	/// must never write the saved profile, otherwise applying a preset
	/// overwrites the profile the user saved (its Custom curve and preset
	/// label included) without them ever pressing Save.
	/// </para>
	/// </summary>
	internal static void CommitApply(Profile staged, Profile applied, Profile? saved, IReadOnlySet<string>? only)
	{
		foreach (KeyValuePair<string, FanSettings> kv in staged.Fans)
		{
			if (only == null || only.Contains(kv.Key))
			{
				applied.Fans[kv.Key] = Clone(kv.Value);
			}
		}
		applied.Name = staged.Name;
		if (saved == null || only != null)
		{
			return;
		}
		foreach (KeyValuePair<string, FanSettings> kv in staged.Fans)
		{
			saved.Fans[kv.Key] = Clone(kv.Value);
		}
	}

	private static List<double[]> PresetCurve(string preset, string role)
	{
		return FanSafetyRules.PresetCurve(preset, role).Select(t => new double[] { t.T, t.P }).ToList();
	}

	/// <summary>The single fan-settings JSON object used for every store key.</summary>
	internal static Dictionary<string, object> SettingsDict(FanSettings v)
	{
		return new Dictionary<string, object>
		{
			["enabled"] = v.Enabled,
			["mode"] = v.Mode,
			["preset"] = v.Preset,
			["source"] = v.SourceId,
			["minTemp"] = v.MinTemp,
			["minPct"] = v.MinPct,
			["maxTemp"] = v.MaxTemp,
			["maxPct"] = v.MaxPct,
			["fixedPct"] = v.FixedPct,
			["allowStop"] = v.AllowStop,
			["startPct"] = v.StartPct,
			["stopPct"] = v.StopPct,
			["spinUp"] = v.SpinUp,
			["spinDown"] = v.SpinDown,
			["response"] = v.ResponseSeconds,
			["hysteresis"] = v.HysteresisC,
			["curve"] = v.Curve.Select(x => x.ToArray()).ToList(),
			["customCurve"] = v.CustomCurve.Select(x => x.ToArray()).ToList()
		};
	}

	/// <summary>
	/// Tolerant reader: every key is optional so files written by older or
	/// newer builds keep loading, and legacy keys (minDuty/maxDuty,
	/// fullAtTemp/stopBelowTemp, rateCps) are migrated or ignored.
	/// </summary>
	internal static FanSettings ParseSettings(JsonElement e)
	{
		FanSettings fs = new FanSettings();
		if (e.TryGetProperty("enabled", out JsonElement v))
		{
			fs.Enabled = v.ValueKind == JsonValueKind.True;
		}
		if (e.TryGetProperty("mode", out v) && v.ValueKind == JsonValueKind.String)
		{
			fs.Mode = v.GetString() ?? "curve";
		}
		if (e.TryGetProperty("preset", out v) && v.ValueKind == JsonValueKind.String)
		{
			fs.Preset = v.GetString() ?? "custom";
		}
		if (e.TryGetProperty("source", out v) && v.ValueKind == JsonValueKind.String)
		{
			fs.SourceId = v.GetString() ?? "";
		}
		if (e.TryGetProperty("minTemp", out v) && v.ValueKind == JsonValueKind.Number)
		{
			fs.MinTemp = Math.Clamp(v.GetDouble(), 0.0, 150.0);
		}
		if (e.TryGetProperty("minPct", out v) && v.ValueKind == JsonValueKind.Number)
		{
			fs.MinPct = Math.Clamp(v.GetDouble(), 0.0, 100.0);
		}
		if (e.TryGetProperty("maxTemp", out v) && v.ValueKind == JsonValueKind.Number)
		{
			fs.MaxTemp = Math.Clamp(v.GetDouble(), 0.0, 150.0);
		}
		if (e.TryGetProperty("maxPct", out v) && v.ValueKind == JsonValueKind.Number)
		{
			fs.MaxPct = Math.Clamp(v.GetDouble(), 0.0, 100.0);
		}
		if (e.TryGetProperty("fixedPct", out JsonElement fv) && fv.ValueKind == JsonValueKind.Number)
		{
			fs.FixedPct = Math.Clamp(fv.GetDouble(), 0.0, 100.0);
		}
		// Legacy migration: ONYX-level duty limits (minDuty/maxDuty) and the
		// full-speed/stop-below temperatures (fullAtTemp/stopBelowTemp) were
		// removed in favour of the calibration-derived Start % / Stop % model.
		// Old profile files may still carry those keys; they are ignored here.
		if (e.TryGetProperty("allowStop", out v))
		{
			fs.AllowStop = v.ValueKind == JsonValueKind.True;
		}
		if (e.TryGetProperty("startPct", out v) && v.ValueKind == JsonValueKind.Number)
		{
			fs.StartPct = Math.Clamp(v.GetDouble(), -1.0, 100.0);
		}
		if (e.TryGetProperty("stopPct", out v) && v.ValueKind == JsonValueKind.Number)
		{
			fs.StopPct = Math.Clamp(v.GetDouble(), -1.0, 100.0);
		}
		if (e.TryGetProperty("spinUp", out v) && v.ValueKind == JsonValueKind.Number)
		{
			fs.SpinUp = Math.Clamp(v.GetDouble(), 0.0, 100.0);
		}
		if (e.TryGetProperty("spinDown", out v) && v.ValueKind == JsonValueKind.Number)
		{
			fs.SpinDown = Math.Clamp(v.GetDouble(), 0.0, 100.0);
		}
		if (e.TryGetProperty("response", out v) && v.ValueKind == JsonValueKind.Number)
		{
			fs.ResponseSeconds = Math.Clamp(v.GetDouble(), 0.0, 5.0);
		}
		if (e.TryGetProperty("hysteresis", out v) && v.ValueKind == JsonValueKind.Number)
		{
			fs.HysteresisC = Math.Clamp(v.GetDouble(), 0.0, 10.0);
		}
		if (e.TryGetProperty("rateCps", out v) && v.ValueKind == JsonValueKind.Number)
		{
			// legacy migration: the old model stored a °C/s responsiveness scalar
			// and mapped it to SpinUp = p*12 / SpinDown = p*6 as %/s rates. Under
			// duration semantics those numbers become seconds, so the old scalar is
			// migrated with the inverse mapping (higher old responsiveness = shorter
			// duration): p=1 keeps the shipped defaults (12 s up / 6 s down).
			double legacy = Math.Clamp(v.GetDouble(), 0.0, 20.0);
			if (legacy > 0.0)
			{
				fs.SpinUp = Math.Clamp(12.0 / legacy, 0.5, 100.0);
				fs.SpinDown = Math.Clamp(6.0 / legacy, 0.5, 100.0);
			}
		}
		if (e.TryGetProperty("curve", out v) && v.ValueKind == JsonValueKind.Array)
		{
			fs.Curve = ParsePoints(v);
		}
		if (e.TryGetProperty("customCurve", out v) && v.ValueKind == JsonValueKind.Array)
		{
			fs.CustomCurve = ParsePoints(v);
		}
		// Migration: before "customCurve" existed the custom points lived in
		// "curve" alone, so the next preset selection overwrote them. An entry
		// that carries the custom preset but no custom curve therefore keeps
		// its current curve as the custom curve: the first Custom selection
		// after upgrading restores exactly what was saved instead of the
		// preset curve that happens to be loaded.
		if (fs.CustomCurve.Count == 0 && fs.Curve.Count > 0 &&
		    string.Equals(fs.Preset, "custom", StringComparison.OrdinalIgnoreCase))
		{
			fs.CustomCurve = CloneCurve(fs.Curve);
		}
		return fs;
	}

	private static List<double[]> ParsePoints(JsonElement arr)
	{
		return arr.EnumerateArray()
			.Select(p => p.EnumerateArray().Select(x => x.GetDouble()).ToArray())
			.Where(a => a.Length == 2)
			.ToList();
	}

	/// <summary>Every profile's fans, as stored under "working" and "profiles[].fans".</summary>
	internal static object FansJson(IReadOnlyDictionary<string, FanSettings> fans)
	{
		return fans.ToDictionary(kv => kv.Key, kv => (object)SettingsDict(kv.Value));
	}

	internal static object WorkingJson(Profile working) => FansJson(working.Fans);

	internal static Profile ParseWorking(string active, JsonElement wv)
	{
		Profile wp = new Profile { Name = active };
		if (wv.ValueKind != JsonValueKind.Object)
		{
			return wp;
		}
		foreach (JsonProperty fpw in wv.EnumerateObject())
		{
			wp.Fans[fpw.Name] = ParseSettings(fpw.Value);
		}
		return wp;
	}

	/// <summary>
	/// The full profile list, built-ins included, each carrying its
	/// <c>builtin</c> flag so a reloaded built-in is never mistaken for a
	/// user profile (which would rename or duplicate it on the next scan).
	/// </summary>
	internal static object ProfilesJson(IReadOnlyList<Profile> profiles)
	{
		return profiles.Select(p => (object)new Dictionary<string, object>
		{
			["name"] = p.Name,
			["builtin"] = p.Builtin,
			["fans"] = FansJson(p.Fans)
		}).ToList();
	}

	/// <summary>
	/// Reads the "profiles" array. Files written before built-in profiles
	/// were persisted have no "builtin" key and contain no built-in entries;
	/// both read as <c>false</c>/absent, which reproduces the old behaviour.
	/// </summary>
	internal static List<Profile> ParseProfiles(JsonElement arr)
	{
		List<Profile> list = new List<Profile>();
		if (arr.ValueKind != JsonValueKind.Array)
		{
			return list;
		}
		foreach (JsonElement pe in arr.EnumerateArray())
		{
			Profile p = new Profile();
			if (pe.TryGetProperty("name", out JsonElement nv) && nv.ValueKind == JsonValueKind.String)
			{
				p.Name = nv.GetString() ?? "";
			}
			if (string.IsNullOrWhiteSpace(p.Name))
			{
				continue;
			}
			if (pe.TryGetProperty("builtin", out JsonElement bv))
			{
				p.Builtin = bv.ValueKind == JsonValueKind.True;
			}
			if (pe.TryGetProperty("fans", out JsonElement fv) && fv.ValueKind == JsonValueKind.Object)
			{
				foreach (JsonProperty fp in fv.EnumerateObject())
				{
					p.Fans[fp.Name] = ParseSettings(fp.Value);
				}
			}
			list.Add(p);
		}
		return list;
	}

	/// <summary>
	/// Legacy migration rule. Stores written before built-in profiles were
	/// persisted hold no entry for the active profile, so the scan rebuilt it
	/// from defaults; the persisted "working" copy is then the only record of
	/// the state the user actually applied and must be adopted into it.
	/// Staged (un-applied) edits are deliberately NOT adopted: they would
	/// otherwise reach the hardware without the user pressing Apply.
	/// </summary>
	internal static bool ShouldAdoptWorking(bool dirty, int workingFanCount, bool activeProfileInStore)
	{
		return !dirty && workingFanCount > 0 && !activeProfileInStore;
	}
}
