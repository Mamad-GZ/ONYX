using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using ONYX.App.Engine;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class PlanSelftest
{
	private static EngineTuning Plan(params (string Key, double Value)[] keys)
	{
		Dictionary<string, double> dictionary = new Dictionary<string, double>(StringComparer.Ordinal);
		for (int i = 0; i < keys.Length; i++)
		{
			(string Key, double Value) tuple = keys[i];
			string item = tuple.Key;
			double item2 = tuple.Value;
			dictionary[item] = item2;
		}
		EngineTuningEnvelope.Bound bound = EngineTuningEnvelope.Bind(EngineTuning.Builtin, dictionary);
		if (!bound.Ok)
		{
			throw new InvalidOperationException(bound.Error);
		}
		return bound.Tuning;
	}

	private static List<string> LeafDiff(EngineTuning a, EngineTuning b)
	{
		List<string> list = new List<string>();
		PropertyInfo[] properties = typeof(EngineTuning).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.PropertyType.DeclaringType != typeof(EngineTuning))
			{
				continue;
			}
			object value = propertyInfo.GetValue(a);
			object value2 = propertyInfo.GetValue(b);
			if (object.Equals(value, value2))
			{
				continue;
			}
			PropertyInfo[] properties2 = propertyInfo.PropertyType.GetProperties();
			foreach (PropertyInfo propertyInfo2 in properties2)
			{
				if (propertyInfo2.GetIndexParameters().Length == 0 && !(propertyInfo2.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVS()) && !object.Equals(propertyInfo2.GetValue(value), propertyInfo2.GetValue(value2)))
				{
					list.Add(propertyInfo.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() + propertyInfo2.Name);
				}
			}
		}
		return list;
	}

	private static List<string> AllLeaves()
	{
		List<string> list = new List<string>();
		PropertyInfo[] properties = typeof(EngineTuning).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.PropertyType.DeclaringType != typeof(EngineTuning))
			{
				continue;
			}
			PropertyInfo[] properties2 = propertyInfo.PropertyType.GetProperties();
			foreach (PropertyInfo propertyInfo2 in properties2)
			{
				if (propertyInfo2.GetIndexParameters().Length == 0 && !(propertyInfo2.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVS()))
				{
					list.Add(propertyInfo.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() + propertyInfo2.Name);
				}
			}
		}
		return list;
	}

	private static List<(string Check, bool Ok, string Detail)> Assert()
	{
		List<(string, bool, string)> r = new List<(string, bool, string)>();
		EngineTuningEnvelope.Bound bound = EngineTuningEnvelope.Bind(EngineTuning.Builtin, new Dictionary<string, double>());
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYX();
		bool item4 = bound.Ok && bound.Tuning == EngineTuning.Builtin && bound.Applied.Count == 0 && bound.Clamped.Count == 0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wu());
		defaultInterpolatedStringHandler.AppendFormatted(bound.Ok);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYx());
		defaultInterpolatedStringHandler.AppendFormatted(bound.Tuning == EngineTuning.Builtin);
		Chk(text2, item4, defaultInterpolatedStringHandler.ToStringAndClear());
		List<string> list = new List<string>();
		HashSet<string> covered = new HashSet<string>(StringComparer.Ordinal);
		List<string> list2 = new List<string>();
		string evidence9;
		foreach (EngineTuningEnvelope.Key key4 in EngineTuningEnvelope.Keys)
		{
			double num = key4.Get(EngineTuning.Builtin);
			double num2 = key4.Dir switch
			{
				EngineTuningEnvelope.Dir.TightenUp => key4.Max, 
				EngineTuningEnvelope.Dir.TightenDown => key4.Min, 
				_ => (Math.Abs(num - key4.Min) > 1E-09) ? key4.Min : key4.Max, 
			};
			EngineTuning builtin = EngineTuning.Builtin;
			Dictionary<string, double> dictionary = new Dictionary<string, double>();
			evidence9 = key4.Name;
			dictionary[evidence9] = num2;
			EngineTuningEnvelope.Bound bound2 = EngineTuningEnvelope.Bind(builtin, dictionary);
			List<string> list3 = (bound2.Ok ? LeafDiff(EngineTuning.Builtin, bound2.Tuning) : new List<string>());
			if (list3.Count != 1)
			{
				list.Add(key4.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYY() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc(), list3) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
				continue;
			}
			covered.Add(list3[0]);
			if (Math.Abs(key4.Get(bound2.Tuning) - num2) > 1E-09)
			{
				list2.Add(key4.Name);
			}
		}
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYy();
		bool item5 = list.Count == 0;
		string item6;
		if (list.Count != 0)
		{
			item6 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list);
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
			defaultInterpolatedStringHandler.AppendFormatted(EngineTuningEnvelope.Keys.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYZ());
			item6 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Chk(text3, item5, item6);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYz(), list2.Count == 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list2));
		List<string> list4 = (from x in AllLeaves()
			where !covered.Contains(x)
			select x).ToList();
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyA();
		bool item7 = list4.Count == 0;
		string item8;
		if (list4.Count != 0)
		{
			item8 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list4);
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
			defaultInterpolatedStringHandler.AppendFormatted(covered.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(AllLeaves().Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cya());
			item8 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Chk(text4, item7, item8);
		EngineTuningEnvelope.Bound bound3 = EngineTuningEnvelope.Bind(EngineTuning.Builtin, new Dictionary<string, double>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVs()] = 60000.0,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyB()] = 1.0
		});
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyb();
		bool item9 = !bound3.Ok && bound3.Tuning == EngineTuning.Builtin && bound3.Applied.Count == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyC());
		defaultInterpolatedStringHandler.AppendFormatted(bound3.Error);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYx());
		defaultInterpolatedStringHandler.AppendFormatted(bound3.Tuning == EngineTuning.Builtin);
		Chk(text5, item9, defaultInterpolatedStringHandler.ToStringAndClear());
		EngineTuningEnvelope.Bound bound4 = EngineTuningEnvelope.Bind(EngineTuning.Builtin, new Dictionary<string, double> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVs()] = 30500.5 });
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyc(), !bound4.Ok && bound4.Tuning == EngineTuning.Builtin, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyC() + bound4.Error);
		EngineTuningEnvelope.Bound bound5 = EngineTuningEnvelope.Bind(EngineTuning.Builtin, new Dictionary<string, double> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyD()] = double.NaN });
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyd(), !bound5.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyC() + bound5.Error);
		EngineTuningEnvelope.Bound bound6 = EngineTuningEnvelope.Bind(EngineTuning.Builtin, new Dictionary<string, double> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVs()] = 900000.0 });
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyE();
		bool item10 = bound6.Ok && bound6.Tuning.Scan.StepKhz == 60000 && bound6.Clamped.Count == 1 && bound6.Clamped[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVs();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLP());
		defaultInterpolatedStringHandler.AppendFormatted(bound6.Tuning.Scan.StepKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cye());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), bound6.Clamped));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text6, item10, defaultInterpolatedStringHandler.ToStringAndClear());
		EngineTuningEnvelope.Bound bound7 = EngineTuningEnvelope.Bind(EngineTuning.Builtin, new Dictionary<string, double>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvL()] = 95.0,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUe()] = 110.0
		});
		string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyF();
		bool item11 = bound7.Ok && bound7.Tuning.Therm.BrakeEdgeC == EngineTuning.Builtin.Therm.BrakeEdgeC && bound7.Tuning.Vram.MemTempCeilingC == EngineTuning.Builtin.Vram.MemTempCeilingC && bound7.Clamped.Count == 2;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYc());
		defaultInterpolatedStringHandler.AppendFormatted(bound7.Tuning.Therm.BrakeEdgeC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwV());
		defaultInterpolatedStringHandler.AppendFormatted(bound7.Tuning.Vram.MemTempCeilingC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyf());
		defaultInterpolatedStringHandler.AppendFormatted(bound7.Clamped.Count);
		Chk(text7, item11, defaultInterpolatedStringHandler.ToStringAndClear());
		int num3 = ClockScanRules.Ceiling(driverAnswered: false, 0, 90000, EngineTuning.Builtin.Scan);
		int num4 = ClockScanRules.Ceiling(driverAnswered: false, 0, 0, EngineTuning.Builtin.Scan);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyG(), GpuTuneService.FanCurveStillOurs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyg(), 70), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyg());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyH(), !GpuTuneService.FanCurveStillOurs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyh(), 70), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyI());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyi(), !GpuTuneService.FanCurveStillOurs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyg(), 85), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyJ());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyj(), !GpuTuneService.FanCurveStillOurs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 70) && !GpuTuneService.FanCurveStillOurs(null, 70), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyK());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyk(), !GpuTuneService.FanCurveStillOurs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyL(), 70), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyl());
		string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyM();
		bool item12 = num3 == 90000 && num4 == EngineTuning.Builtin.Scan.FallbackCeilingKhz;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cym());
		defaultInterpolatedStringHandler.AppendFormatted(num3 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyN());
		defaultInterpolatedStringHandler.AppendFormatted(num4 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
		Chk(text8, item12, defaultInterpolatedStringHandler.ToStringAndClear());
		EngineTuningEnvelope.Bound bound8 = EngineTuningEnvelope.Bind(EngineTuning.Builtin, new Dictionary<string, double>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyn()] = 1.0,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVv()] = 1.0,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyO()] = 1.0
		});
		string text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyo();
		bool item13 = bound8.Ok && bound8.Tuning.Margin == EngineTuning.Builtin.Margin && bound8.Clamped.Count == 3;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyP());
		defaultInterpolatedStringHandler.AppendFormatted(bound8.Tuning.Margin);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyf());
		defaultInterpolatedStringHandler.AppendFormatted(bound8.Clamped.Count);
		Chk(text9, item13, defaultInterpolatedStringHandler.ToStringAndClear());
		EngineTuningEnvelope.Bound bound9 = EngineTuningEnvelope.Bind(EngineTuning.Builtin, new Dictionary<string, double> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyn()] = 4.0 });
		string text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyp();
		bool item14 = bound9.Ok && bound9.Tuning.Margin.BinsBase == 4 && bound9.Clamped.Count == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkh());
		defaultInterpolatedStringHandler.AppendFormatted(bound9.Tuning.Margin.BinsBase);
		Chk(text10, item14, defaultInterpolatedStringHandler.ToStringAndClear());
		EngineTuningEnvelope.Bound bound10 = EngineTuningEnvelope.Bind(EngineTuning.Builtin, new Dictionary<string, double> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvL()] = 80.0 });
		string text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyQ();
		bool item15 = bound10.Ok && bound10.Tuning.Therm.BrakeEdgeC == 80 && bound10.Clamped.Count == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYc());
		defaultInterpolatedStringHandler.AppendFormatted(bound10.Tuning.Therm.BrakeEdgeC);
		Chk(text11, item15, defaultInterpolatedStringHandler.ToStringAndClear());
		EngineTuningEnvelope.Bound bound11 = EngineTuningEnvelope.Bind(EngineTuning.Builtin, new Dictionary<string, double>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUe()] = 110.0,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyq()] = 95.0,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyR()] = 20.0
		});
		string text12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyr();
		int num5;
		if (bound11.Ok)
		{
			EngineTuning.VramT vram = bound11.Tuning.Vram;
			if (vram.MemTempCeilingC == 105 && vram.MemTempFloorC == 90 && vram.MemTempRiseC == 6)
			{
				num5 = ((bound11.Clamped.Count == 3) ? 1 : 0);
				goto IL_0b9b;
			}
		}
		num5 = 0;
		goto IL_0b9b;
		IL_0b9b:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoM());
		defaultInterpolatedStringHandler.AppendFormatted(bound11.Tuning.Vram.MemTempCeilingC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAi());
		defaultInterpolatedStringHandler.AppendFormatted(bound11.Tuning.Vram.MemTempFloorC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVa());
		defaultInterpolatedStringHandler.AppendFormatted(bound11.Tuning.Vram.MemTempRiseC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cye());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), bound11.Clamped));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text12, (byte)num5 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		EngineTuningEnvelope.Bound bound12 = EngineTuningEnvelope.Bind(EngineTuning.Builtin, new Dictionary<string, double>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUe()] = 90.0,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyq()] = 80.0,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyR()] = 0.0
		});
		string text13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyS();
		int num6;
		if (bound12.Ok)
		{
			EngineTuning.VramT vram2 = bound12.Tuning.Vram;
			if (vram2.MemTempCeilingC == 90 && vram2.MemTempFloorC == 80 && vram2.MemTempRiseC == 0)
			{
				num6 = ((bound12.Clamped.Count == 0) ? 1 : 0);
				goto IL_1ae4;
			}
		}
		num6 = 0;
		goto IL_1ae4;
		IL_0d26:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wu());
		(int, TuneRecipeService.Values)? tuple;
		defaultInterpolatedStringHandler.AppendFormatted(tuple?.Item2.Notice);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZd());
		(int, TuneRecipeService.Values)? tuple2;
		defaultInterpolatedStringHandler.AppendFormatted((!tuple2.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZe() : (tuple2.Value.Item2.Notice ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZE()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(tuple2?.Item2.StepKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZF());
		(int, TuneRecipeService.Values)? tuple3;
		defaultInterpolatedStringHandler.AppendFormatted((!tuple3.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZe() : (tuple3.Value.Item2.Notice ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZE()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZf());
		(int, TuneRecipeService.Values)? tuple4;
		defaultInterpolatedStringHandler.AppendFormatted((!tuple4.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZe() : (tuple4.Value.Item2.Notice ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZE()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZG());
		(int, TuneRecipeService.Values)? tuple5;
		defaultInterpolatedStringHandler.AppendFormatted((!tuple5.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZe() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZg());
		string text14;
		int num7;
		Chk(text14, (byte)num7 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string s = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZH();
		(int, TuneRecipeService.Values)? tuple6 = TuneRecipeService.ParseForTest(Encoding.UTF8.GetBytes(s), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axp(), out evidence9);
		EngineTuning engineTuning = ((!tuple6.HasValue) ? EngineTuning.Builtin : EngineTuningFactory.From(tuple6.GetValueOrDefault().Item2));
		string text15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZh();
		bool item16 = tuple6.HasValue && engineTuning.Therm.BrakeEdgeC == EngineTuning.Builtin.Therm.BrakeEdgeC;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyV());
		defaultInterpolatedStringHandler.AppendFormatted(tuple6.HasValue);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZI());
		defaultInterpolatedStringHandler.AppendFormatted(engineTuning.Therm.BrakeEdgeC);
		Chk(text15, item16, defaultInterpolatedStringHandler.ToStringAndClear());
		EngineTuning engineTuning2 = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZi(), 1.0));
		EngineTuning engineTuning3 = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZJ(), 1.0));
		EngineTuning engineTuning4 = Plan((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZi(), 1.0), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZJ(), 1.0));
		string text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZj();
		bool item17 = engineTuning2.Run.EngineDrivesCard == 1 && engineTuning3.Run.AmdEngineDrivesCard == 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZK());
		defaultInterpolatedStringHandler.AppendFormatted(engineTuning2.Run.EngineDrivesCard);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZk());
		defaultInterpolatedStringHandler.AppendFormatted(engineTuning3.Run.AmdEngineDrivesCard);
		Chk(text16, item17, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZL(), engineTuning4 with
		{
			Run = EngineTuning.Builtin.Run
		} == EngineTuning.Builtin, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZl());
		string s2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZM();
		string evidence10;
		(int, TuneRecipeService.Values)? tuple7 = TuneRecipeService.ParseForTest(Encoding.UTF8.GetBytes(s2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoy(), out evidence10);
		string text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZm();
		int num8;
		if (tuple7.HasValue)
		{
			TuneRecipeService.Values item18 = tuple7.GetValueOrDefault().Item2;
			if ((object)item18 != null && item18.EngineV2)
			{
				num8 = (item18.TuneEnabled ? 1 : 0);
				goto IL_22e5;
			}
		}
		num8 = 0;
		goto IL_22e5;
		IL_111f:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQI());
		TuneRecipeService.Values values;
		defaultInterpolatedStringHandler.AppendFormatted(values?.HardCapKhz);
		string text18;
		int num9;
		Chk(text18, (byte)num9 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		Func<string, string, bool> func = TuneRecipeService.BelowFloor;
		string text19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZu();
		bool item19 = !func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZv()) && !func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZV()) && func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZV());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZw());
		defaultInterpolatedStringHandler.AppendFormatted(func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZv()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZX());
		defaultInterpolatedStringHandler.AppendFormatted(func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZV()));
		Chk(text19, item19, defaultInterpolatedStringHandler.ToStringAndClear());
		string evidence11;
		TuneRecipeService.Values values2 = P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZx(), out evidence11);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZY(), (object)values2 == null && evidence11.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZy(), StringComparison.Ordinal), evidence11);
		string text20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZZ();
		bool item20 = func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZV()) && !func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZV()) && !func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZV());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzA());
		defaultInterpolatedStringHandler.AppendFormatted(func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZV()));
		Chk(text20, item20, defaultInterpolatedStringHandler.ToStringAndClear());
		byte[] bytes = Encoding.UTF8.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cza());
		using (RSA rSA = RSA.Create(2048))
		{
			using RSA rSA2 = RSA.Create(2048);
			string sigB = Convert.ToBase64String(rSA.SignData(bytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
			string publicKeyXml = rSA.ToXmlString(includePrivateParameters: false);
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzB(), TuneRecipeService.VerifyWithKey(bytes, sigB, publicKeyXml), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czb());
			byte[] obj = (byte[])bytes.Clone();
			obj[bytes.Length / 2] ^= 1;
			string text21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzC();
			bool item21 = !TuneRecipeService.VerifyWithKey(obj, sigB, publicKeyXml);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czc());
			defaultInterpolatedStringHandler.AppendFormatted(bytes.Length / 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzD());
			Chk(text21, item21, defaultInterpolatedStringHandler.ToStringAndClear());
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czd(), !TuneRecipeService.VerifyWithKey(bytes, sigB, rSA2.ToXmlString(includePrivateParameters: false)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzE());
			Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cze(), !TuneRecipeService.VerifyWithKey(bytes, sigB, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) && !TuneRecipeService.VerifyWithKey(bytes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), publicKeyXml), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzF());
		}
		List<string> list5 = EngineTuningEnvelope.Keys.Where((EngineTuningEnvelope.Key k) => k.Get(EngineTuning.Builtin) < k.Min - 1E-09 || k.Get(EngineTuning.Builtin) > k.Max + 1E-09).Select(delegate(EngineTuningEnvelope.Key k)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(7, 4);
			defaultInterpolatedStringHandler2.AppendFormatted(k.Name);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz());
			defaultInterpolatedStringHandler2.AppendFormatted(k.Get(EngineTuning.Builtin));
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCK());
			defaultInterpolatedStringHandler2.AppendFormatted(k.Min);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
			defaultInterpolatedStringHandler2.AppendFormatted(k.Max);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}).ToList();
		string text22 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czf();
		bool item22 = list5.Count == 0;
		string item23;
		if (list5.Count != 0)
		{
			item23 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list5);
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
			defaultInterpolatedStringHandler.AppendFormatted(EngineTuningEnvelope.Keys.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYZ());
			item23 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Chk(text22, item22, item23);
		List<string> list6 = new List<string>();
		List<string> list7 = new List<string>();
		List<string> list8 = new List<string>();
		List<string> list9 = new List<string>();
		foreach (EngineTuningEnvelope.Key key5 in EngineTuningEnvelope.Keys)
		{
			double num10 = key5.Get(EngineTuning.Builtin);
			double[] array = new double[4]
			{
				key5.Max * 10.0 + 1.0,
				key5.Min - Math.Abs(key5.Min) - 1.0,
				-1000000000.0,
				1000000000.0
			};
			foreach (double num11 in array)
			{
				double num12 = (key5.IsInt ? Math.Round(num11) : num11);
				EngineTuningEnvelope.Bound bound13 = EngineTuningEnvelope.Bind(EngineTuning.Builtin, new Dictionary<string, double> { [key5.Name] = num12 });
				if (!bound13.Ok)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 3);
					defaultInterpolatedStringHandler.AppendFormatted(key5.Name);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
					defaultInterpolatedStringHandler.AppendFormatted(num12, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzG());
					defaultInterpolatedStringHandler.AppendFormatted(bound13.Error);
					list6.Add(defaultInterpolatedStringHandler.ToStringAndClear());
					continue;
				}
				double num13 = key5.Get(bound13.Tuning);
				if (num13 < key5.Min - 1E-09 || num13 > key5.Max + 1E-09)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
					defaultInterpolatedStringHandler.AppendFormatted(key5.Name);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
					defaultInterpolatedStringHandler.AppendFormatted(num12, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
					defaultInterpolatedStringHandler.AppendFormatted(num13);
					list6.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				if (Math.Abs(num13 - num12) > 1E-09 && bound13.Clamped.Count == 0)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
					defaultInterpolatedStringHandler.AppendFormatted(key5.Name);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
					defaultInterpolatedStringHandler.AppendFormatted(num12, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN());
					list7.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				if (key5.Dir == EngineTuningEnvelope.Dir.TightenDown && num13 > num10 + 1E-09)
				{
					list9.Add(key5.Name);
				}
				if (key5.Dir == EngineTuningEnvelope.Dir.TightenUp && num13 < num10 - 1E-09)
				{
					list9.Add(key5.Name);
				}
			}
			array = new double[3]
			{
				double.NaN,
				double.PositiveInfinity,
				double.NegativeInfinity
			};
			foreach (double value in array)
			{
				EngineTuningEnvelope.Bound bound14 = EngineTuningEnvelope.Bind(EngineTuning.Builtin, new Dictionary<string, double> { [key5.Name] = value });
				if (bound14.Ok || bound14.Tuning != EngineTuning.Builtin)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
					defaultInterpolatedStringHandler.AppendFormatted(key5.Name);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
					defaultInterpolatedStringHandler.AppendFormatted(value);
					list8.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
		}
		string text23 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czg();
		bool item24 = list6.Count == 0;
		string item25;
		if (list6.Count != 0)
		{
			item25 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list6.Take(4));
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
			defaultInterpolatedStringHandler.AppendFormatted(EngineTuningEnvelope.Keys.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzH());
			item25 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Chk(text23, item24, item25);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czh(), list7.Count == 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list7.Take(4)));
		string text24 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzI();
		bool item26 = list8.Count == 0;
		string item27;
		if (list8.Count != 0)
		{
			item27 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list8.Take(4));
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
			defaultInterpolatedStringHandler.AppendFormatted(EngineTuningEnvelope.Keys.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czi());
			item27 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Chk(text24, item26, item27);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzJ(), list9.Count == 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list9.Distinct().Take(4)));
		Dictionary<string, double> dictionary2 = new Dictionary<string, double>(StringComparer.Ordinal);
		foreach (EngineTuningEnvelope.Key key6 in EngineTuningEnvelope.Keys)
		{
			dictionary2[key6.Name] = key6.Max * 10.0 + 1.0;
		}
		EngineTuningEnvelope.Bound bound15 = EngineTuningEnvelope.Bind(EngineTuning.Builtin, dictionary2);
		string text25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czj();
		bool item28 = bound15.Ok && bound15.Applied.Count == EngineTuningEnvelope.Keys.Count && bound15.Clamped.Count == bound15.Clamped.Distinct().Count();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wu());
		defaultInterpolatedStringHandler.AppendFormatted(bound15.Ok);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LY());
		defaultInterpolatedStringHandler.AppendFormatted(bound15.Applied.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyf());
		defaultInterpolatedStringHandler.AppendFormatted(bound15.Clamped.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzK());
		defaultInterpolatedStringHandler.AppendFormatted(EngineTuningEnvelope.Keys.Count);
		Chk(text25, item28, defaultInterpolatedStringHandler.ToStringAndClear());
		return r;
		IL_1ae4:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoM());
		defaultInterpolatedStringHandler.AppendFormatted(bound12.Tuning.Vram.MemTempCeilingC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAi());
		defaultInterpolatedStringHandler.AppendFormatted(bound12.Tuning.Vram.MemTempFloorC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVa());
		defaultInterpolatedStringHandler.AppendFormatted(bound12.Tuning.Vram.MemTempRiseC);
		Chk(text13, (byte)num6 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		float?[] array2 = new float?[8] { null, 64f, 88f, 92f, 98f, 100f, 105f, 130f };
		List<string> list10 = new List<string>();
		for (int j = 60; j <= 90; j++)
		{
			EngineTuning.VramT vram3 = EngineTuningEnvelope.Bind(EngineTuning.Builtin, new Dictionary<string, double> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUe()] = j }).Tuning.Vram;
			float?[] array3 = array2;
			for (int l = 0; l < array3.Length; l++)
			{
				float? stockMemC = array3[l];
				if (VramSweepRules.MemCeilingC(stockMemC, vram3) != (float)j || VramSweepRules.StockTooHot(stockMemC, vram3))
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
					defaultInterpolatedStringHandler.AppendFormatted(j);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
					defaultInterpolatedStringHandler.AppendFormatted((!stockMemC.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : stockMemC.GetValueOrDefault().ToString(CultureInfo.InvariantCulture));
					list10.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
		}
		bool flag = VramSweepRules.MemCeilingC(92f, EngineTuning.Builtin.Vram) == 98f && VramSweepRules.StockTooHot(105f, EngineTuning.Builtin.Vram);
		string text26 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cys();
		bool item29 = list10.Count == 0 && flag;
		string item30;
		if (list10.Count != 0)
		{
			item30 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list10.Take(6));
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyT());
			defaultInterpolatedStringHandler.AppendFormatted(array2.Length);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyt());
			defaultInterpolatedStringHandler.AppendFormatted(flag);
			item30 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Chk(text26, item29, item30);
		string s3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyU();
		string evidence12;
		(int, TuneRecipeService.Values)? tuple8 = TuneRecipeService.ParseForTest(Encoding.UTF8.GetBytes(s3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axp(), out evidence12);
		EngineTuning engineTuning5 = ((!tuple8.HasValue) ? EngineTuning.Builtin : EngineTuningFactory.From(tuple8.GetValueOrDefault().Item2));
		string text27 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyu();
		bool item31 = tuple8.HasValue && engineTuning5.Scan.StepKhz == 60000 && Math.Abs(engineTuning5.Gate.PerfFloorRatio - 0.95) < 1E-09 && engineTuning5 == EngineTuning.Builtin with
		{
			Scan = EngineTuning.Builtin.Scan with
			{
				StepKhz = 60000
			},
			Gate = EngineTuning.Builtin.Gate with
			{
				PerfFloorRatio = 0.95
			}
		};
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyV());
		defaultInterpolatedStringHandler.AppendFormatted(tuple8.HasValue);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyv());
		defaultInterpolatedStringHandler.AppendFormatted(evidence12);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyW());
		defaultInterpolatedStringHandler.AppendFormatted(engineTuning5.Scan.StepKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAi());
		defaultInterpolatedStringHandler.AppendFormatted(engineTuning5.Gate.PerfFloorRatio);
		Chk(text27, item31, defaultInterpolatedStringHandler.ToStringAndClear());
		string s4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyw();
		string evidence13;
		(int, TuneRecipeService.Values)? tuple9 = TuneRecipeService.ParseForTest(Encoding.UTF8.GetBytes(s4), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axp(), out evidence13);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyX(), !tuple9.HasValue && evidence13.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyx(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyY() + evidence13);
		string s5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyy();
		string evidence14;
		(int, TuneRecipeService.Values)? tuple10 = TuneRecipeService.ParseForTest(Encoding.UTF8.GetBytes(s5), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axp(), out evidence14);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyZ(), !tuple10.HasValue && evidence14.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyz(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyY() + evidence14);
		string s6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZA();
		string evidence15;
		(int, TuneRecipeService.Values)? tuple11 = TuneRecipeService.ParseForTest(Encoding.UTF8.GetBytes(s6), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axp(), out evidence15);
		EngineTuning engineTuning6 = ((!tuple11.HasValue) ? EngineTuning.Builtin : EngineTuningFactory.From(tuple11.GetValueOrDefault().Item2));
		string text28 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZa();
		bool item32 = tuple11.HasValue && tuple11.Value.Item2.Tune == null && engineTuning6 == EngineTuning.Builtin with
		{
			Scan = EngineTuning.Builtin.Scan with
			{
				StepKhz = 45000
			}
		};
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyV());
		defaultInterpolatedStringHandler.AppendFormatted(tuple11.HasValue);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyv());
		defaultInterpolatedStringHandler.AppendFormatted(evidence15);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aru());
		defaultInterpolatedStringHandler.AppendFormatted((tuple11?.Item2.Tune == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyW());
		defaultInterpolatedStringHandler.AppendFormatted(engineTuning6.Scan.StepKhz);
		Chk(text28, item32, defaultInterpolatedStringHandler.ToStringAndClear());
		tuple = TuneRecipeService.ParseForTest(Encoding.UTF8.GetBytes(WithNotice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZB())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axp(), out evidence9);
		tuple2 = TuneRecipeService.ParseForTest(Encoding.UTF8.GetBytes(WithNotice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZb())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axp(), out evidence9);
		tuple3 = TuneRecipeService.ParseForTest(Encoding.UTF8.GetBytes(WithNotice(new string('x', 201))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axp(), out evidence9);
		tuple5 = TuneRecipeService.ParseForTest(Encoding.UTF8.GetBytes(WithNotice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZC())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axp(), out evidence9);
		tuple4 = TuneRecipeService.ParseForTest(Encoding.UTF8.GetBytes(WithNotice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZc())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axp(), out evidence9);
		text14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZD();
		if (tuple.HasValue)
		{
			TuneRecipeService.Values item33 = tuple.GetValueOrDefault().Item2;
			if ((object)item33 != null && item33.Notice == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZB() && tuple2.HasValue)
			{
				item33 = tuple2.GetValueOrDefault().Item2;
				if ((object)item33 != null && item33.Notice == null && tuple3.HasValue)
				{
					item33 = tuple3.GetValueOrDefault().Item2;
					if ((object)item33 != null && item33.Notice == null && tuple4.HasValue)
					{
						item33 = tuple4.GetValueOrDefault().Item2;
						if ((object)item33 != null && item33.Notice == null && !tuple5.HasValue && tuple2.HasValue && tuple2.GetValueOrDefault().Item2.StepKhz == 45000)
						{
							num7 = ((tuple4.HasValue && tuple4.GetValueOrDefault().Item2.StepKhz == 45000) ? 1 : 0);
							goto IL_0d26;
						}
					}
				}
			}
		}
		num7 = 0;
		goto IL_0d26;
		IL_22e5:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyY());
		defaultInterpolatedStringHandler.AppendFormatted(evidence10);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZN());
		defaultInterpolatedStringHandler.AppendFormatted(tuple7?.Item2.EngineV2);
		Chk(text17, (byte)num8 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string evidence16;
		(int, TuneRecipeService.Values)? tuple12 = TuneRecipeService.ParseForTest(Encoding.UTF8.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZn()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axp(), out evidence16);
		string text29 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZO();
		int num14;
		if (tuple12.HasValue)
		{
			TuneRecipeService.Values item34 = tuple12.GetValueOrDefault().Item2;
			if ((object)item34 != null && !item34.TuneEnabled && !item34.MemOcEnabled)
			{
				num14 = (item34.FromServer ? 1 : 0);
				goto IL_23b8;
			}
		}
		num14 = 0;
		goto IL_23b8;
		IL_23b8:
		Chk(text29, (byte)num14 != 0, evidence16);
		string evidence17;
		TuneRecipeService.Values values3 = P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZo(), out evidence17);
		string text30 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZP();
		bool item35 = (object)values3 != null && !values3.EngineV2;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZp());
		defaultInterpolatedStringHandler.AppendFormatted(values3?.EngineV2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
		defaultInterpolatedStringHandler.AppendFormatted(evidence17);
		Chk(text30, item35, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneRecipeService.Values values4 = P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZQ(), out evidence9);
		string text31 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZq();
		bool item36 = (object)values4 != null && !values4.EngineV2;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZp());
		defaultInterpolatedStringHandler.AppendFormatted(values4?.EngineV2);
		Chk(text31, item36, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneRecipeService.Values values5 = P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZR(), out evidence9);
		string text32 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZr();
		bool item37 = values5?.EngineV2 ?? false;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZp());
		defaultInterpolatedStringHandler.AppendFormatted(values5?.EngineV2);
		Chk(text32, item37, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneRecipeService.Values values6 = PN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZS());
		string text33 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZs();
		bool item38 = (object)values6 != null && values6.HardCapKhz == 200000;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQI());
		defaultInterpolatedStringHandler.AppendFormatted(values6?.HardCapKhz);
		Chk(text33, item38, defaultInterpolatedStringHandler.ToStringAndClear());
		string text34 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZT();
		IReadOnlyDictionary<string, double> readOnlyDictionary = values6?.Tune;
		double value2;
		bool item39 = readOnlyDictionary != null && readOnlyDictionary.TryGetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVs(), out value2) && value2 == 30000.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLP());
		IReadOnlyDictionary<string, double> readOnlyDictionary2 = values6?.Tune;
		defaultInterpolatedStringHandler.AppendFormatted((readOnlyDictionary2 != null && readOnlyDictionary2.TryGetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVs(), out var value3)) ? value3 : (-1.0));
		Chk(text34, item39, defaultInterpolatedStringHandler.ToStringAndClear());
		values = PN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZt());
		text18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZU();
		if ((object)values != null && values.HardCapKhz == 450000)
		{
			IReadOnlyDictionary<string, double> tune = values.Tune;
			if (tune != null && tune.TryGetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVs(), out var value4))
			{
				num9 = ((value4 == 60000.0) ? 1 : 0);
				goto IL_111f;
			}
		}
		num9 = 0;
		goto IL_111f;
		void Chk(string text, bool item2, string item3)
		{
			r.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYt() + text, item2, item3));
		}
		static TuneRecipeService.Values? P(string json, out string evidence8)
		{
			return TuneRecipeService.ParseForTest(Encoding.UTF8.GetBytes(json), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzS(), out evidence8)?.Vals;
		}
		static TuneRecipeService.Values? PN(string name)
		{
			string evidence18;
			return TuneRecipeService.ParseForTest(Encoding.UTF8.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czs()), name, out evidence18)?.Vals;
		}
		static string WithNotice(string text)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzR() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czr();
		}
	}

	private static void PrintTable()
	{
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(24, 1);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czk());
		handler.AppendFormatted(EngineTuningEnvelope.Keys.Count);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzL());
		Console.WriteLine(handler.ToStringAndClear());
		foreach (EngineTuningEnvelope.Key key in EngineTuningEnvelope.Keys)
		{
			string value = key.Dir switch
			{
				EngineTuningEnvelope.Dir.TightenDown => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czl(), 
				EngineTuningEnvelope.Dir.TightenUp => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzM(), 
				_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czm(), 
			};
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			handler = new DefaultInterpolatedStringHandler(20, 6, invariantCulture);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwM());
			handler.AppendFormatted<string>(key.Name, -34);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			handler.AppendFormatted(key.IsInt ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czn() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzN());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzO());
			handler.AppendFormatted(key.Min, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPA());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			handler.AppendFormatted(key.Max, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPA());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFi());
			handler.AppendFormatted<string>(value, -9);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czo());
			handler.AppendFormatted(key.Get(EngineTuning.Builtin), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CPA());
			Console.WriteLine(string.Create(invariantCulture, ref handler));
		}
	}

	internal static int Run()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzP());
		PrintTable();
		int num = 0;
		int num2 = 0;
		foreach (var (text, flag, text2) in Assert())
		{
			if (flag)
			{
				num++;
				continue;
			}
			num2++;
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + text2);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(86, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bfx());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czp());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		string value;
		if (num2 != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzQ());
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNY());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNy());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czq());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJw());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Console.WriteLine(value);
		return (num2 != 0) ? 1 : 0;
	}
}
