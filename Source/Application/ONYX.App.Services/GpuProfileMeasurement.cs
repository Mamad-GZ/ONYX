using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class GpuProfileMeasurement
{
	private const string Version = "core-measurement-v1";

	internal static bool MatchesCurrentHardware(AgentSettings s, string currentSignature)
	{
		if (!string.IsNullOrWhiteSpace(currentSignature))
		{
			return string.Equals(s.GpuTuneHwSignature, currentSignature, StringComparison.Ordinal);
		}
		return false;
	}

	internal static string Stored(AgentSettings s, string key)
	{
		string text = ((key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTD()) ? s.GpuTunePerfMeasurementBinding : ((!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu())) ? ((!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg())) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : s.GpuTuneMaxCoolMeasurementBinding) : s.GpuTuneCoolMeasurementBinding));
		return text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	private static string HardwareToken(AgentSettings s)
	{
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(s.GpuTuneHwSignature ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
	}

	private static string Binding(AgentSettings s, string key)
	{
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		IFormatProvider provider = invariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(11, 11, invariantCulture);
		handler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTP());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		handler.AppendFormatted(key);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		handler.AppendFormatted(HardwareToken(s));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		handler.AppendFormatted(s.GpuTuneValidatedAtUtc);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		handler.AppendFormatted(s.GpuTuneCalibLevel);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		handler.AppendFormatted(s.GpuTuneBaselineMpxs, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		handler.AppendFormatted(s.GpuTunePowerStockW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		handler.AppendFormatted(s.GpuTuneTempStockC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		handler.AppendFormatted(s.GpuTuneStockHotC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		handler.AppendFormatted(s.GpuTuneStockFanPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		handler.AppendFormatted(s.GpuTuneFanPinHeld);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		string text = string.Create(provider, ref handler);
		string text2;
		if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTD()))
		{
			if (!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()))
			{
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg())
				{
					invariantCulture = CultureInfo.InvariantCulture;
					IFormatProvider provider2 = invariantCulture;
					handler = new DefaultInterpolatedStringHandler(11, 12, invariantCulture);
					handler.AppendFormatted(s.GpuTuneMaxCoolOffsetKhz);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
					handler.AppendFormatted(s.GpuTuneMaxCoolLockMhz);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
					handler.AppendFormatted(s.GpuTuneAmdMaxCoolDeltaMhz);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
					handler.AppendFormatted(s.GpuTuneAmdMaxCoolFactoryVolt);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
					handler.AppendFormatted(s.GpuTuneAmdUvDeltaMv);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
					handler.AppendFormatted(s.GpuTuneAmdUvAnchorMv);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
					handler.AppendFormatted(s.GpuTuneMaxCoolPerfPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
					handler.AppendFormatted(s.GpuTuneMaxCoolPowerW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
					handler.AppendFormatted(s.GpuTuneMaxCoolTempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
					handler.AppendFormatted(s.GpuTuneMaxCoolHotC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
					handler.AppendFormatted(s.GpuTuneMaxCoolFanPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
					handler.AppendFormatted(s.GpuTuneMaxCoolUvMv);
					text2 = string.Create(provider2, ref handler);
				}
				else
				{
					text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
			}
			else
			{
				invariantCulture = CultureInfo.InvariantCulture;
				IFormatProvider provider3 = invariantCulture;
				handler = new DefaultInterpolatedStringHandler(14, 15, invariantCulture);
				handler.AppendFormatted(s.GpuTuneEffOffsetKhz);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				handler.AppendFormatted(s.GpuTuneEffLockMhz);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				handler.AppendFormatted(s.GpuTuneEffCapPcm);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				handler.AppendFormatted(s.GpuTuneAmdUvDeltaMv);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				handler.AppendFormatted(s.GpuTuneAmdUvAnchorMv);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				handler.AppendFormatted(s.GpuTuneAmdUvBoughtClock);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				handler.AppendFormatted(s.GpuTuneAmdCoolDeltaMhz);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				handler.AppendFormatted(s.GpuTuneAmdCoolPowerPct);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				handler.AppendFormatted(s.GpuTuneAmdCoolUvMv);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				handler.AppendFormatted(s.GpuTuneAmdUvGainPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				handler.AppendFormatted(s.GpuTunePowerEffW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				handler.AppendFormatted(s.GpuTuneTempEffC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				handler.AppendFormatted(s.GpuTuneEffHotC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				handler.AppendFormatted(s.GpuTuneEffFanPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				handler.AppendFormatted(s.GpuTuneUvDeltaMv);
				text2 = string.Create(provider3, ref handler);
			}
		}
		else
		{
			invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider4 = invariantCulture;
			handler = new DefaultInterpolatedStringHandler(8, 9, invariantCulture);
			handler.AppendFormatted(s.GpuTuneOffsetKhz);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			handler.AppendFormatted(s.GpuTuneAmdUvDeltaMv);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			handler.AppendFormatted(s.GpuTuneAmdUvAnchorMv);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			handler.AppendFormatted(s.GpuTuneAmdPerfWithUv);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			handler.AppendFormatted(s.GpuTunePerfPlPct);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			handler.AppendFormatted(s.GpuTuneTunedMpxs, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			handler.AppendFormatted(s.GpuTunePerfPowerW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			handler.AppendFormatted(s.GpuTunePerfHotC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			handler.AppendFormatted(s.GpuTunePerfFanPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGy());
			text2 = string.Create(provider4, ref handler);
		}
		string text3 = text2;
		if (text3.Length <= 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return text + text3;
	}

	internal static bool TrySource(AgentSettings s, string key, out int level, out DateTimeOffset at)
	{
		level = 0;
		at = default(DateTimeOffset);
		string[] array = Stored(s, key).Split('|');
		if (array.Length > 5 && array[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTP() && array[1] == key && array[2] == HardwareToken(s) && array[2].Length > 0 && int.TryParse(array[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out level))
		{
			int num = level;
			if (num >= 1 && num <= 3)
			{
				return DateTimeOffset.TryParse(array[3], CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out at);
			}
		}
		return false;
	}

	internal static bool IsCurrent(AgentSettings s, string key, int selectedLevel)
	{
		if (TrySource(s, key, out var level, out var _) && level == selectedLevel)
		{
			return string.Equals(Stored(s, key), Binding(s, key), StringComparison.Ordinal);
		}
		return false;
	}

	internal static void BindCoreResult(AgentSettings s, TuneResult r)
	{
		if ((object)r.Ladder == null)
		{
			return;
		}
		s.GpuTunePerfMeasurementBinding = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		s.GpuTuneCoolMeasurementBinding = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		s.GpuTuneMaxCoolMeasurementBinding = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		int calibLevel = r.CalibLevel;
		if (calibLevel < 1 || calibLevel > 3 || false || r.HwSignature.Length == 0 || !DateTimeOffset.TryParse(r.ValidatedAtUtc, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var _))
		{
			return;
		}
		double? baselineMpxs = r.BaselineMpxs;
		if (!baselineMpxs.HasValue || !(baselineMpxs.GetValueOrDefault() > 0.0) || !Fresh<float>(r.PowerStockW, s.GpuTunePowerStockW) || !Fresh<float>(r.TempStockC, s.GpuTuneTempStockC) || !Fresh<float>(r.StockHotC, s.GpuTuneStockHotC) || !Fresh<float>(r.StockFanPct, s.GpuTuneStockFanPct) || !Fresh<bool>(r.FanPinHeld, s.GpuTuneFanPinHeld) || !Fresh<int>(r.AmdUvDeltaMv, s.GpuTuneAmdUvDeltaMv) || !Fresh<int>(r.AmdUvAnchorMv, s.GpuTuneAmdUvAnchorMv))
		{
			return;
		}
		if (r.OffsetKhz.HasValue && r.PerfPlPct.HasValue)
		{
			baselineMpxs = r.TunedMpxs;
			if (baselineMpxs.HasValue && baselineMpxs.GetValueOrDefault() > 0.0 && Fresh<bool>(r.AmdPerfWithUv, s.GpuTuneAmdPerfWithUv) && Fresh<float>(r.PerfPowerW, s.GpuTunePerfPowerW) && Fresh<float>(r.PerfHotC, s.GpuTunePerfHotC) && Fresh<float>(r.PerfFanPct, s.GpuTunePerfFanPct))
			{
				s.GpuTunePerfMeasurementBinding = Binding(s, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bTD());
			}
		}
		int? effLockMhz = r.EffLockMhz;
		if (!effLockMhz.HasValue || effLockMhz.GetValueOrDefault() <= 0)
		{
			effLockMhz = r.EffCapPcm;
			if (!effLockMhz.HasValue || effLockMhz.GetValueOrDefault() <= 0)
			{
				effLockMhz = r.AmdUvDeltaMv;
				if (!effLockMhz.HasValue || effLockMhz.GetValueOrDefault() >= 0)
				{
					effLockMhz = r.AmdCoolDeltaMhz;
					if (!effLockMhz.HasValue || effLockMhz.GetValueOrDefault() >= 0)
					{
						effLockMhz = r.AmdCoolPowerPct;
						if (!effLockMhz.HasValue || effLockMhz.GetValueOrDefault() >= 0)
						{
							goto IL_0363;
						}
					}
				}
			}
		}
		if (r.EffOffsetKhz.HasValue && r.EffLockMhz.HasValue && r.EffCapPcm.HasValue && Fresh<bool>(r.AmdUvBoughtClock, s.GpuTuneAmdUvBoughtClock) && Fresh<int>(r.AmdCoolDeltaMhz, s.GpuTuneAmdCoolDeltaMhz) && Fresh<int>(r.AmdCoolPowerPct, s.GpuTuneAmdCoolPowerPct) && Fresh<int>(r.AmdCoolUvMv, s.GpuTuneAmdCoolUvMv) && Fresh<int>(r.UvDeltaMv, s.GpuTuneUvDeltaMv) && Fresh<float>(r.PowerEffW, s.GpuTunePowerEffW) && Fresh<float>(r.TempEffC, s.GpuTuneTempEffC) && Fresh<float>(r.EffHotC, s.GpuTuneEffHotC) && Fresh<float>(r.EffFanPct, s.GpuTuneEffFanPct) && (r.AmdUvGainPct.HasValue || s.GpuTuneAmdUvGainPct == 0.0))
		{
			s.GpuTuneCoolMeasurementBinding = Binding(s, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu());
		}
		goto IL_0363;
		IL_0363:
		TuneResult.MaxCool maxCooling = r.MaxCooling;
		if ((object)maxCooling != null)
		{
			baselineMpxs = maxCooling.PerfPct;
			if (baselineMpxs.HasValue && baselineMpxs.GetValueOrDefault() > 0.0 && maxCooling.OffsetKhz.HasValue && maxCooling.LockMhz.HasValue && Fresh<int>(r.AmdMaxCoolDeltaMhz, s.GpuTuneAmdMaxCoolDeltaMhz) && Fresh<bool>(r.AmdMaxCoolFactoryVolt, s.GpuTuneAmdMaxCoolFactoryVolt) && Fresh<int>(maxCooling.UvMv, s.GpuTuneMaxCoolUvMv) && Fresh<float>(maxCooling.PowerW, s.GpuTuneMaxCoolPowerW) && Fresh<float>(maxCooling.TempC, s.GpuTuneMaxCoolTempC) && Fresh<float>(maxCooling.HotC, s.GpuTuneMaxCoolHotC) && Fresh<float>(maxCooling.FanPct, s.GpuTuneMaxCoolFanPct))
			{
				s.GpuTuneMaxCoolMeasurementBinding = Binding(s, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg());
			}
		}
		static bool Fresh<T>(T? measured, T stored) where T : struct
		{
			if (!measured.HasValue)
			{
				return EqualityComparer<T>.Default.Equals(stored, default(T));
			}
			return true;
		}
	}
}
