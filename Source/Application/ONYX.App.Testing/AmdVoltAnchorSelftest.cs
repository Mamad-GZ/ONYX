using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using ONYX.App.Engine;
using ONYX.App.Models;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class AmdVoltAnchorSelftest
{
	private sealed record Field(string Machine, int Min, int Def, int Load, int? SeenAfterUv15, string Verdict)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZQ());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZq());
			builder.Append((object?)Machine);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZR());
			builder.Append(Min.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.@if());
			builder.Append(Def.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZr());
			builder.Append(Load.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZS());
			builder.Append(SeenAfterUv15.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZs());
			builder.Append((object?)Verdict);
			return true;
		}
	}

	private static int _pass;

	private static int _fail;

	private static readonly Field[] Broken = new Field[15]
	{
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPG(), 750, 1162, 981, 981, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bop()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPg(), 750, 1131, 975, 975, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bop()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPH(), 750, 1118, 962, 962, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPh()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPI(), 750, 1100, 956, 1087, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPi()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPJ(), 750, 1075, 937, 937, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bop()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPj(), 750, 1100, 962, 1087, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPi()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPK(), 750, 1106, 968, 968, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bop()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPk(), 750, 1150, 1018, 1112, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPi()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPL(), 750, 1068, 950, 1056, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPi()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPl(), 750, 1056, 950, 1043, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPi()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPM(), 750, 1056, 950, 950, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bop()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPm(), 750, 1150, 1050, 1125, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPi()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPN(), 750, 1150, 1068, 1106, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPi()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcH(), 750, 1025, 950, 1012, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPi()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPn(), 750, 1012, 950, 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPi())
	};

	private static readonly Field[] Working = new Field[6]
	{
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPO(), 750, 1150, 1112, 1112, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPo()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPP(), 750, 1150, 1125, 1125, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPo()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPp(), 700, 962, 950, 918, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPo()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPQ(), 750, 1150, 1150, 1156, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPo()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPq(), 750, 1150, 1159, 1118, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPR()),
		new Field(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPr(), 800, 968, 1031, 956, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPo())
	};

	private const int Step = 15;

	private const int Floor = -120;

	private static void C(string name, bool ok, string detail)
	{
		if (ok)
		{
			_pass++;
		}
		else
		{
			_fail++;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -40);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(detail);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public static int Run()
	{
		_pass = (_fail = 0);
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnQ());
		Console.WriteLine();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnq());
		Field[] broken = Broken;
		string name;
		bool ok;
		string text;
		string text2;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		for (int i = 0; i < broken.Length; C(name, ok, text + text2), i++)
		{
			Field field = broken[i];
			AmdGpuService.Range r4 = new AmdGpuService.Range(field.Min, 1200, field.Def);
			int num12 = AmdGpuService.RawFromDelta(r4, -15);
			int num13 = AmdGpuService.RawFromDelta(r4, -120);
			name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnR() + field.Machine;
			ok = num12 > field.Load;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 7);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnr());
			defaultInterpolatedStringHandler.AppendFormatted(field.Def);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnS());
			defaultInterpolatedStringHandler.AppendFormatted(field.Load);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bns());
			defaultInterpolatedStringHandler.AppendFormatted(num12);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnT());
			defaultInterpolatedStringHandler.AppendFormatted(num12 - field.Load);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnt());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnU());
			defaultInterpolatedStringHandler.AppendFormatted(num13);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
			defaultInterpolatedStringHandler.AppendFormatted((num13 >= field.Load) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnu() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnV());
			defaultInterpolatedStringHandler.AppendFormatted(field.Verdict);
			text = defaultInterpolatedStringHandler.ToStringAndClear();
			int? seenAfterUv = field.SeenAfterUv15;
			if (seenAfterUv.HasValue)
			{
				int valueOrDefault = seenAfterUv.GetValueOrDefault();
				if (valueOrDefault > field.Load + 5)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnv());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
					text2 = defaultInterpolatedStringHandler.ToStringAndClear();
					continue;
				}
			}
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		Console.WriteLine();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnW());
		broken = Broken;
		Field[] array = broken;
		foreach (Field field2 in array)
		{
			AmdGpuService.Range r5 = new AmdGpuService.Range(field2.Min, 1200, field2.Def);
			int num14 = AmdGpuService.PlanVoltageAnchor(r5, field2.Load, 15, overdriveN: true);
			int num15 = AmdGpuService.VoltRawFromDelta(r5, -15, num14);
			int num16 = field2.Load - num15;
			string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnw() + field2.Machine;
			bool ok2 = num14 < 0 && num14 % 15 == 0 && num16 > 0 && num16 <= 15;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnX());
			defaultInterpolatedStringHandler.AppendFormatted(num14);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnx());
			defaultInterpolatedStringHandler.AppendFormatted(num15);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnY());
			defaultInterpolatedStringHandler.AppendFormatted(num16);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bny());
			C(name2, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		Console.WriteLine();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnZ());
		broken = Working;
		array = broken;
		foreach (Field field3 in array)
		{
			AmdGpuService.Range r3 = new AmdGpuService.Range(field3.Min, 1200, field3.Def);
			int a = AmdGpuService.PlanVoltageAnchor(r3, field3.Load, 15, overdriveN: true);
			bool flag = Enumerable.Range(1, 8).All((int k) => AmdGpuService.VoltRawFromDelta(r3, -k * 15, a) == AmdGpuService.RawFromDelta(r3, -k * 15));
			string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnz() + field3.Machine;
			bool ok3 = a == 0 && flag;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOA());
			defaultInterpolatedStringHandler.AppendFormatted(field3.Def - field3.Load);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOa());
			defaultInterpolatedStringHandler.AppendFormatted(a);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOB());
			defaultInterpolatedStringHandler.AppendFormatted(field3.Verdict);
			C(name3, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		Console.WriteLine();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOb());
		AmdGpuService.Range t76 = new AmdGpuService.Range(750, 1200, 1056);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOC(), AmdGpuService.PlanVoltageAnchor(t76, 1012f, 15, overdriveN: true) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOc());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOD(), AmdGpuService.PlanVoltageAnchor(t76, 1011f, 15, overdriveN: true) == -45, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOd());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOE(), AmdGpuService.PlanVoltageAnchor(t76, null, 15, overdriveN: true) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOe());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOF(), AmdGpuService.PlanVoltageAnchor(t76, 0f, 15, overdriveN: true) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOf());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOG(), Enumerable.Range(1, 8).All((int k) => AmdGpuService.VoltDeltaFromRaw(t76, AmdGpuService.VoltRawFromDelta(t76, -k * 15, -105), -105) == -k * 15), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOg());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOH(), AmdGpuService.VoltDeltaFromRaw(t76, 1056, -105) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOh());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOI(), AmdGpuService.VoltRawFromDelta(t76, -400, -105) == 750, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOi());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOJ(), AmdGpuService.VoltRawFromDelta(t76, 25, -105) == 1081, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOj());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOK(), AmdGpuService.VoltRawFromDelta(t76, 0, -105) == 1056, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOk());
		AmdGpuService.Range r6 = new AmdGpuService.Range(-200, 0, 0);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOL(), AmdGpuService.PlanVoltageAnchor(r6, 900f, 15, overdriveN: false) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOl());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOM(), AmdGpuService.VoltRawFromDelta(r6, -75, -105) == -75, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOm());
		Console.WriteLine();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BON());
		string[] source = (from p in AgentSettingsProjection.RunResultProps(mem: false)
			select p.Name).ToArray();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOn(), source.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOO()) && source.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOo()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOP());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOp(), !(from p in AgentSettingsProjection.RunResultProps(mem: true)
			select p.Name).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOO()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOQ());
		int[] item = GpuTuneService.AmdPreflightLevers(new AgentSettings
		{
			GpuTuneAmdUvDeltaMv = -60,
			GpuTuneAmdUvAnchorMv = -105
		}, isOverdriveN: true, odnPowerStockKnown: true).First(((int Id, string Fa, bool Blocking, int[] Ours, int? Tol) l) => l.Id == 37).Ours;
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOq(), item.Contains(-165), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOR() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), item) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Console.WriteLine();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOr());
		(string, int, int, int, int)[] array2 = new(string, int, int, int, int)[6]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOS(), 1200, 1118, -75, 1200),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOs(), 1200, 1081, -105, 1200),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOT(), 1175, 1056, -105, 1175),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOt(), 1175, 1081, -90, 1175),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOU(), 1175, 1081, -90, 1175),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBH(), 1175, 1125, -45, 1175)
		};
		for (int m = 0; m < array2.Length; m++)
		{
			(string, int, int, int, int) tuple = array2[m];
			AmdGpuService.Range r7 = new AmdGpuService.Range(900, 1200, tuple.Item2);
			int num17 = AmdGpuService.PlanVoltageAnchor(r7, tuple.Item3, 15, overdriveN: true);
			int num18 = AmdGpuService.PlanVoltageAnchor(r7, tuple.Item3, 15, overdriveN: false);
			string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOu() + tuple.Item1;
			bool ok4 = num18 == 0 && num17 == tuple.Item4 && tuple.Item5 == tuple.Item2;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(120, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnr());
			defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnS());
			defaultInterpolatedStringHandler.AppendFormatted(tuple.Item3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOV());
			defaultInterpolatedStringHandler.AppendFormatted(tuple.Item5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOv());
			defaultInterpolatedStringHandler.AppendFormatted(num18);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOW());
			defaultInterpolatedStringHandler.AppendFormatted(num17);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOw());
			C(name4, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		AmdGpuService.Range r8 = new AmdGpuService.Range(900, 1200, 1200);
		int num19 = AmdGpuService.VoltRawFromDelta(r8, -60, -75);
		int num20 = AmdGpuService.VoltRawFromDelta(r8, -60, AmdGpuService.StoredVoltAnchorMv(-75, overdriveN: false));
		string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOX();
		bool ok5 = num19 == 1065 && num20 == 1140;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(85, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOx());
		defaultInterpolatedStringHandler.AppendFormatted(num19);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOY());
		defaultInterpolatedStringHandler.AppendFormatted(num20);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOy());
		C(name5, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOZ(), AmdGpuService.StoredVoltAnchorMv(-105, overdriveN: false) == 0 && AmdGpuService.StoredVoltAnchorMv(0, overdriveN: false) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BOz());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoA(), AmdGpuService.StoredVoltAnchorMv(-105, overdriveN: true) == -105 && AmdGpuService.StoredVoltAnchorMv(15, overdriveN: true) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Boa());
		int[] item2 = GpuTuneService.AmdPreflightLevers(new AgentSettings
		{
			GpuTuneAmdUvDeltaMv = -60,
			GpuTuneAmdUvAnchorMv = -75
		}, isOverdriveN: false, odnPowerStockKnown: false).First(((int Id, string Fa, bool Blocking, int[] Ours, int? Tol) l) => l.Id == 37).Ours;
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoB(), item2.Contains(-60) && item2.Contains(-135), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bob() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), item2) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Console.WriteLine();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoC());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Boc(), AmdMemFloor.Classify(950f, 2100f, 950, 2100, 1000) == AmdMemFloor.Verdict.FloorBound, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoD());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bod(), AmdMemFloor.Classify(850f, 1750f, 850, 1750, 300) == AmdMemFloor.Verdict.FloorBound && AmdMemFloor.Classify(900f, 1750f, 900, 1750, 1000) == AmdMemFloor.Verdict.FloorBound && AmdMemFloor.Classify(850f, 1750f, 950, 1750, 1000) != AmdMemFloor.Verdict.FloorBound, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoE());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Boe(), AmdMemFloor.Classify(1031f, 2000f, 950, 2000, 1000) == AmdMemFloor.Verdict.NotBound && AmdMemFloor.Classify(963f, 2100f, 950, 2100, 1000) == AmdMemFloor.Verdict.NotBound, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoF());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bof(), AmdMemFloor.Classify(956f, 2100f, 950, 2100, 1000) == AmdMemFloor.Verdict.FloorBound && AmdMemFloor.Classify(960f, 2100f, 950, 2100, 1000) == AmdMemFloor.Verdict.Abstain, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoG());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bog(), AmdMemFloor.Classify(937f, 400f, 950, 2100, 1000) == AmdMemFloor.Verdict.Abstain && AmdMemFloor.Classify(956f, 1000f, 950, 2100, 1000) == AmdMemFloor.Verdict.Abstain, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoH());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Boh(), AmdMemFloor.Classify(950f, null, 950, 2100, 1000) == AmdMemFloor.Verdict.Abstain && AmdMemFloor.Classify(null, 2100f, 950, 2100, 1000) == AmdMemFloor.Verdict.Abstain && AmdMemFloor.Classify(950f, 2100f, 0, 0, 0) == AmdMemFloor.Verdict.Abstain, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoI());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Boi(), AmdMemFloor.Classify(937f, 2100f, 950, 2100, 1000) == AmdMemFloor.Verdict.Abstain, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoJ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Boj(), AmdMemFloor.MemAtTop(1560f, 2100, 1000) && !AmdMemFloor.MemAtTop(1540f, 2100, 1000) && AmdMemFloor.MemAtTop(2250f, 2000, 1000) && !AmdMemFloor.MemAtTop(2100f, 0, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoK());
		int num21 = AmdGpuService.VoltRawFromDelta(t76, -45, -105);
		string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bok();
		bool ok6 = num21 == 906 && AmdMemFloor.BelowFloor(num21, 950) && AmdMemFloor.BelowFloor(868, 950) && !AmdMemFloor.BelowFloor(950, 950) && !AmdMemFloor.BelowFloor(null, 950) && !AmdMemFloor.BelowFloor(868, 0);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(72, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoL());
		defaultInterpolatedStringHandler.AppendFormatted(num21);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bol());
		C(name6, ok6, defaultInterpolatedStringHandler.ToStringAndClear());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoM(), AmdMemFloor.JudgeShippedDepth(868, 950, 868f, 400f, 2100, 1000) == AmdMemFloor.Depth.Overstated && AmdMemFloor.JudgeShippedDepth(868, 950, 868f, null, 2100, 1000) == AmdMemFloor.Depth.Overstated && AmdMemFloor.JudgeShippedDepth(868, 950, 950f, 400f, 2100, 1000) == AmdMemFloor.Depth.MeasuredAtFloor, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bom());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoN(), AmdMemFloor.JudgeShippedDepth(911, 950, 950f, 2100f, 2100, 1000) == AmdMemFloor.Depth.MeasuredAtFloor, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bon());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoO(), AmdMemFloor.JudgeShippedDepth(868, 950, 931f, 2100f, 2100, 1000) == AmdMemFloor.Depth.Contradicted && AmdMemFloor.JudgeShippedDepth(868, 950, null, null, 2100, 1000) == AmdMemFloor.Depth.Unknown && AmdMemFloor.JudgeShippedDepth(868, 950, null, 2100f, 2100, 1000) == AmdMemFloor.Depth.Unknown && AmdMemFloor.JudgeShippedDepth(956, 950, 931f, 400f, 2100, 1000) == AmdMemFloor.Depth.NotBelow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Boo());
		AmdMemFloor.Verdict cls2 = AmdMemFloor.Verdict.FloorBound;
		AmdUvPhase.Stop value = AmdUvPhase.Stop.MechanismFloor;
		float?[] curveMeasuredMv2 = new float?[3] { 950f, 950f, 950f };
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoP(), N(cls2, 0, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bop(), curveMeasuredMv2) && !N(cls2, 0, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoQ(), curveMeasuredMv2) && !N(cls2, 0, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Boq(), curveMeasuredMv2) && !N(cls2, 0, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoR(), curveMeasuredMv2) && !N(cls2, 0, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bor(), curveMeasuredMv2) && !N(cls2, 0, AmdUvPhase.Stop.Crash, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bop(), new float?[3] { 956f, 950f, 950f }) && !N(cls2, 0, AmdUvPhase.Stop.Instability, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bop(), curveMeasuredMv2) && !N(cls2, 0, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bop(), new float?[2] { 950f, 931f }) && !N(AmdMemFloor.Verdict.NotBound, 0, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bop(), curveMeasuredMv2) && !N(cls2, -45, value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bop(), curveMeasuredMv2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoS());
		Console.WriteLine();
		AgentSettings agentSettings = new AgentSettings();
		AgentSettingsProjection.Commit(agentSettings, new TuneResult
		{
			AmdMemFloorBound = true
		});
		bool gpuTuneAmdMemFloorBound = agentSettings.GpuTuneAmdMemFloorBound;
		AgentSettingsProjection.ClearTuneResults(agentSettings);
		string[] source2 = (from p in AgentSettingsProjection.RunResultProps(mem: false)
			select p.Name).ToArray();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bos(), gpuTuneAmdMemFloorBound && !agentSettings.GpuTuneAmdMemFloorBound && source2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoT()) && !(from p in AgentSettingsProjection.RunResultProps(mem: true)
			select p.Name).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoT()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bot());
		Console.WriteLine();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoU());
		List<GpuTuneService.GpuLive> all = (from num11 in Enumerable.Range(0, 20)
			select G((num11 < 10) ? 400 : 2100)).ToList();
		List<GpuTuneService.GpuLive> all2 = (from num11 in Enumerable.Range(0, 20)
			select G((num11 == 15) ? 400 : 2100)).ToList();
		List<GpuTuneService.GpuLive> all3 = (from _ in Enumerable.Range(0, 20)
			select G(null)).ToList();
		GpuTuneService.LoadStats loadStats = GpuTuneService.SummarizeForTest(all);
		GpuTuneService.LoadStats loadStats2 = GpuTuneService.SummarizeForTest(all2);
		GpuTuneService.LoadStats loadStats3 = GpuTuneService.SummarizeForTest(all3);
		List<GpuTuneService.GpuLive> all4 = (from num11 in Enumerable.Range(0, 20)
			select (num11 == 19) ? G(1000f, 300f) : G(2100f)).ToList();
		List<GpuTuneService.GpuLive> all5 = (from num11 in Enumerable.Range(0, 20)
			select (num11 == 19) ? G(1000f) : G(2100f)).ToList();
		GpuTuneService.LoadStats loadStats4 = GpuTuneService.SummarizeForTest(all4);
		GpuTuneService.LoadStats loadStats5 = GpuTuneService.SummarizeForTest(all5);
		Regex regex = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bou());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoV(), loadStats.MemMhzMin.GetValueOrDefault() == 2100f && loadStats.Brief().EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bov()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoW() + loadStats.Brief());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bow(), loadStats2.MemMhzMin.GetValueOrDefault() == 400f && loadStats2.MemMhzMax.GetValueOrDefault() == 2100f && loadStats2.Brief().EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoX()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Box() + loadStats2.Brief());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoY(), loadStats4.MemMhzMin.GetValueOrDefault() == 2100f && loadStats4.Brief().EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bov()) && loadStats5.MemMhzMin.GetValueOrDefault() == 1000f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Boy());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BoZ(), !loadStats3.MemMhzMin.HasValue && !loadStats3.Brief().Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Boz()) && regex.IsMatch(loadStats2.Brief()) && regex.IsMatch(loadStats3.Brief()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPA());
		GpuTuneService.LoadStats loadStats6 = ClockWindow(new float[8] { 2500f, 2501f, 2502f, 2503f, 2504f, 2505f, 2506f, 9000f });
		GpuTuneService.LoadStats loadStats7 = ClockWindow(new float[4] { 2500f, 2500f, 2500f, 2500f });
		GpuTuneService.LoadStats loadStats8 = ClockWindow(new float[3] { 2500f, 2501f, 2502f });
		GpuTuneService.LoadStats loadStats9 = ClockWindow(new float[4] { 1000f, 1000f, 2500f, 2500f });
		GpuTuneService.LoadStats loadStats10 = ClockWindow(new float[4]
		{
			float.NaN,
			float.PositiveInfinity,
			0f,
			100f
		});
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPa(), loadStats6.MhzUpper.GetValueOrDefault() == 2506f && loadStats6.MhzStep.GetValueOrDefault() == 1f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPB());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPb(), loadStats7.MhzUpper.GetValueOrDefault() == 2500f && loadStats7.MhzStep == 0f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPC());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPc(), !loadStats8.MhzUpper.HasValue && !loadStats8.MhzStep.HasValue && loadStats9.MhzUpper.GetValueOrDefault() == 2500f && !loadStats9.MhzStep.HasValue && !loadStats10.MhzUpper.HasValue && !loadStats10.MhzStep.HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPD());
		BenchObserved benchObserved = GpuTuneService.ToObserved(1.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), loadStats6, timedOut: false, sampled: true);
		BenchObserved benchObserved2 = GpuTuneService.ToObserved(1.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), GpuTuneService.LoadStats.Empty, timedOut: false, sampled: true, () => 9999f);
		BenchObserved benchObserved3 = GpuTuneService.ToObserved(1.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), loadStats6, timedOut: false, sampled: false);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPd(), benchObserved.InLoadClockUpperMhz.GetValueOrDefault() == 2506f && benchObserved.InLoadClockStepMhz.GetValueOrDefault() == 1f && benchObserved2.Mhz.GetValueOrDefault() == 9999f && !benchObserved2.InLoadClockUpperMhz.HasValue && !benchObserved2.InLoadClockStepMhz.HasValue && !benchObserved3.InLoadClockUpperMhz.HasValue && !benchObserved3.InLoadClockStepMhz.HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPE());
		Console.WriteLine();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPe());
		defaultInterpolatedStringHandler.AppendFormatted(_pass);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPF());
		defaultInterpolatedStringHandler.AppendFormatted(_fail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPf());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return (_fail != 0) ? 1 : 0;
		static GpuTuneService.LoadStats ClockWindow(float[] steady)
		{
			return GpuTuneService.SummarizeForTest(Enumerable.Repeat(G(null, 9000f), steady.Length).Concat(steady.Select((float mhz) => G(null, mhz))).ToList());
		}
		static GpuTuneService.GpuLive G(float? memMhz, float clk = 1125f)
		{
			return new GpuTuneService.GpuLive(950f, 100f, clk, 64f, null, null, 54f, memMhz);
		}
		static bool N(AmdMemFloor.Verdict cls, int shipped, AmdUvPhase.Stop? st, string why, float?[] curveMeasuredMv)
		{
			return AmdMemFloor.NoUvBecauseOfFloor(cls, shipped, st, why, curveMeasuredMv, 950);
		}
	}
}
