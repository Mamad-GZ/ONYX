using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class EnergySelftest
{
	private sealed class Rig : IDisposable
	{
		public DateTime Clock;

		public double? Gpu = 150.0;

		public double? Cpu = 45.0;

		public bool Game;

		public int? Idle = 0;

		public readonly string Dir;

		public EnergyMeterService Meter;

		public Rig(string dir, DateTime start)
		{
			Dir = dir;
			Directory.CreateDirectory(dir);
			Clock = start;
			Meter = NewMeter();
		}

		public EnergyMeterService NewMeter()
		{
			return new EnergyMeterService(new PowerInputs
			{
				GpuW = () => Gpu,
				CpuW = () => Cpu,
				GameActive = () => Game,
				IdleSeconds = () => Idle
			}, Dir, () => Clock);
		}

		public void Step(int n)
		{
			for (int i = 0; i < n; i++)
			{
				Meter.Tick(60.0);
				Clock = Clock.AddSeconds(60.0);
			}
		}

		public void Kill()
		{
			Meter = NewMeter();
		}

		public void Dispose()
		{
			try
			{
				Meter.Dispose();
			}
			catch
			{
			}
		}
	}

	private static int _fails;

	private static void T(string name, bool ok, string detail)
	{
		if (!ok)
		{
			_fails++;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
		defaultInterpolatedStringHandler.AppendFormatted<string>(ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -40);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(detail);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static string HKey(DateTime d)
	{
		return d.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdn());
	}

	private static string MKey(DateTime d)
	{
		return d.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdO());
	}

	private static List<EnergyHour> ReadFile(string dir, string month)
	{
		string path = Path.Combine(dir, month + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRZ());
		if (!File.Exists(path))
		{
			return new List<EnergyHour>();
		}
		return JsonSerializer.Deserialize<List<EnergyHour>>(File.ReadAllText(path), new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true
		}) ?? new List<EnergyHour>();
	}

	public static int Run(string[] args)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (args.Length >= 1 && Directory.Exists(args[0]))
		{
			string tempPath = Path.GetTempPath();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdo());
			defaultInterpolatedStringHandler.AppendFormatted(Environment.ProcessId);
			string text = Path.Combine(tempPath, defaultInterpolatedStringHandler.ToStringAndClear());
			try
			{
				if (Directory.Exists(text))
				{
					Directory.Delete(text, recursive: true);
				}
			}
			catch
			{
			}
			Directory.CreateDirectory(text);
			string[] files = Directory.GetFiles(args[0], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdP());
			foreach (string text2 in files)
			{
				File.Copy(text2, Path.Combine(text, Path.GetFileName(text2)), overwrite: true);
			}
			int result;
			int num = ((args.Length >= 2 && int.TryParse(args[1], out result)) ? result : 0);
			using EnergyMeterService energyMeterService = new EnergyMeterService(new PowerInputs(), text);
			Console.WriteLine(JsonSerializer.Serialize(EnergyWire.Build(energyMeterService.BuildReport(num), 50, 26), new JsonSerializerOptions
			{
				WriteIndented = false
			}));
			return 0;
		}
		_fails = 0;
		string tempPath2 = Path.GetTempPath();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdp());
		defaultInterpolatedStringHandler.AppendFormatted(Environment.ProcessId);
		string text3 = Path.Combine(tempPath2, defaultInterpolatedStringHandler.ToStringAndClear());
		try
		{
			if (Directory.Exists(text3))
			{
				Directory.Delete(text3, recursive: true);
			}
		}
		catch
		{
		}
		Directory.CreateDirectory(text3);
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		try
		{
			CultureInfo[] array = new CultureInfo[2]
			{
				CultureInfo.InvariantCulture,
				new CultureInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOC())
			};
			foreach (CultureInfo cultureInfo in array)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
				string text4 = Path.Combine(text3, (cultureInfo.Name.Length == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdQ() : cultureInfo.Name);
				Directory.CreateDirectory(text4);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdq());
				defaultInterpolatedStringHandler.AppendFormatted((cultureInfo.Name.Length == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdQ() : cultureInfo.Name);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdR());
				defaultInterpolatedStringHandler.AppendFormatted(cultureInfo.Calendar.GetType().Name);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdr());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				try
				{
					HourCheckpointSurvivesKill(text4);
					UnreadableMonthIsNotOverwritten(text4);
					ThirtySlotBackboneAndStates(text4);
					AllBlindIsNotAllEmpty(text4);
					FutureBucketsAreClipped(text4);
					MiddleMonthIsNotSkipped(text4);
					PruneKeepsForeignCalendarFile(text4);
					PruneSurvivesAForwardClockJump(text4);
					StartIsIdempotent(text4);
				}
				catch (Exception ex)
				{
					_fails++;
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdS() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
				}
			}
		}
		finally
		{
			Thread.CurrentThread.CurrentCulture = currentCulture;
			try
			{
				Directory.Delete(text3, recursive: true);
			}
			catch
			{
			}
		}
		string value;
		if (_fails != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bds());
			defaultInterpolatedStringHandler.AppendFormatted(_fails);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdT();
		}
		Console.WriteLine(value);
		return (_fails != 0) ? 1 : 0;
	}

	private static void HourCheckpointSurvivesKill(string root)
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdt());
		string text = Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdU());
		using Rig rig = new Rig(text, new DateTime(2026, 9, 5, 9, 30, 0));
		string month = MKey(new DateTime(2026, 9, 5));
		string key9 = HKey(new DateTime(2026, 9, 5, 9, 0, 0));
		string key10 = HKey(new DateTime(2026, 9, 5, 10, 0, 0));
		rig.Step(4);
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdu();
		bool ok = ReadFile(text, month).Count == 0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
		defaultInterpolatedStringHandler.AppendFormatted(ReadFile(text, month).Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdV());
		T(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		rig.Step(2);
		EnergyHour energyHour = ReadFile(text, month).FirstOrDefault((EnergyHour h) => h.Hour == key9);
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdv();
		bool ok2 = energyHour != null && Math.Abs(energyHour.CoveredSec - 360.0) < 0.5;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 1);
		defaultInterpolatedStringHandler.AppendFormatted(energyHour?.CoveredSec ?? (-1.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdW());
		T(name2, ok2, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdw());
		rig.Step(25);
		rig.Kill();
		List<EnergyHour> source = ReadFile(text, month);
		EnergyHour energyHour2 = source.FirstOrDefault((EnergyHour h) => h.Hour == key9);
		T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdX(), energyHour2 != null, (energyHour2 == null) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdY() + key9 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdy()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdx());
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdZ();
		bool ok3 = energyHour2 != null && Math.Abs(energyHour2.CoveredSec - 1800.0) < 0.5;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 1);
		defaultInterpolatedStringHandler.AppendFormatted(energyHour2?.CoveredSec ?? (-1.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdz());
		T(name3, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
		string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEA();
		bool ok4 = Directory.GetFiles(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEa()).Length == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 1);
		defaultInterpolatedStringHandler.AppendFormatted(Directory.GetFiles(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEa()).Length);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEB());
		T(name4, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
		EnergyHour energyHour3 = source.FirstOrDefault((EnergyHour h) => h.Hour == key10);
		string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEb();
		bool ok5 = energyHour3 != null && energyHour3.CoveredSec <= 60.5;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEC());
		defaultInterpolatedStringHandler.AppendFormatted(energyHour3?.CoveredSec ?? (-1.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEc());
		T(name5, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static void UnreadableMonthIsNotOverwritten(string root)
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bED());
		DateTime dateTime = new DateTime(2026, 9, 5, 9, 30, 0);
		string text = MKey(dateTime);
		string text2 = Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEd());
		Directory.CreateDirectory(text2);
		string text3 = Path.Combine(text2, text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRZ());
		File.WriteAllText(text3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEE());
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		using (Rig rig = new Rig(text2, dateTime))
		{
			rig.Step(5);
			rig.Meter.Flush();
			string[] array = DurableFile.SetAsideCopies(text3);
			string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEe();
			bool ok = array.Length == 1 && File.ReadAllText(array[0]) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEE() && SafeCount(text2, text) == 1;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 2);
			defaultInterpolatedStringHandler.AppendFormatted(array.Length);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEF());
			defaultInterpolatedStringHandler.AppendFormatted(SafeCount(text2, text));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEf());
			T(name, ok, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEG());
			EnergyReport energyReport = rig.Meter.BuildReport(0.0);
			T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEg(), energyReport.Days.Any((EnergyDay d) => d.CoveredSec > 0.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEH());
		}
		string text4 = Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEh());
		Directory.CreateDirectory(text4);
		string text5 = Path.Combine(text4, text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRZ());
		byte[] array2 = new byte[4096];
		File.WriteAllBytes(text5, array2);
		using (Rig rig2 = new Rig(text4, dateTime))
		{
			rig2.Step(5);
			rig2.Meter.Flush();
		}
		string[] array3 = DurableFile.SetAsideCopies(text5);
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEI();
		bool ok2 = array3.Length == 1 && File.ReadAllBytes(array3[0]).SequenceEqual(array2) && SafeCount(text4, text) == 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(79, 2);
		defaultInterpolatedStringHandler.AppendFormatted(array3.Length);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEF());
		defaultInterpolatedStringHandler.AppendFormatted(SafeCount(text4, text));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEi());
		T(name2, ok2, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEJ());
		using (Rig rig3 = new Rig(text4, dateTime.AddMinutes(10.0)))
		{
			EnergyReport energyReport2 = rig3.Meter.BuildReport(0.0);
			string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEj();
			bool ok3 = energyReport2.Days.Any((EnergyDay d) => d.CoveredSec >= 300.0) && DurableFile.SetAsideCopies(text5).Length == 1;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEK());
			List<EnergyDay> days = energyReport2.Days;
			defaultInterpolatedStringHandler.AppendFormatted(days[days.Count - 1].CoveredSec, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEk());
			defaultInterpolatedStringHandler.AppendFormatted(DurableFile.SetAsideCopies(text5).Length);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			T(name3, ok3, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEL());
		}
		string text6 = Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEl());
		Directory.CreateDirectory(text6);
		string text7 = Path.Combine(text6, text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRZ());
		File.WriteAllBytes(text7, Array.Empty<byte>());
		using (Rig rig4 = new Rig(text6, dateTime))
		{
			rig4.Step(5);
			rig4.Meter.Flush();
		}
		string[] array4 = DurableFile.SetAsideCopies(text7);
		string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEM();
		bool ok4 = array4.Length == 1 && new FileInfo(array4[0]).Length == 0L && SafeCount(text6, text) == 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(91, 2);
		defaultInterpolatedStringHandler.AppendFormatted(array4.Length);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEF());
		defaultInterpolatedStringHandler.AppendFormatted(SafeCount(text6, text));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEm());
		T(name4, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
		string text8 = Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEN());
		Directory.CreateDirectory(text8);
		string text9 = Path.Combine(text8, text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRZ());
		string text10 = JsonSerializer.Serialize(new EnergyHour[1]
		{
			new EnergyHour
			{
				Hour = HKey(new DateTime(2026, 9, 4, 10, 0, 0)),
				Wh = 500.0,
				CoveredSec = 3600.0
			}
		});
		File.WriteAllText(text9, text10);
		using Rig rig5 = new Rig(text8, dateTime);
		EnergyReport energyReport3;
		using (new FileStream(text9, FileMode.Open, FileAccess.Read, FileShare.None))
		{
			energyReport3 = rig5.Meter.BuildReport(0.0);
		}
		string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEn();
		bool ok5 = energyReport3.Days.All((EnergyDay d) => d.CoveredSec == 0.0) && DurableFile.SetAsideCopies(text9).Length == 0 && File.ReadAllText(text9) == text10;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(83, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEO());
		defaultInterpolatedStringHandler.AppendFormatted(DurableFile.SetAsideCopies(text9).Length);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEo());
		T(name5, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
		EnergyReport energyReport4 = rig5.Meter.BuildReport(0.0);
		T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEP(), energyReport4.Days.Any((EnergyDay d) => d.CoveredSec >= 3600.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEp());
		string text11 = Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEQ());
		Directory.CreateDirectory(text11);
		string text12 = Path.Combine(text11, text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRZ());
		File.WriteAllText(text12, text10);
		using Rig rig6 = new Rig(text11, dateTime);
		using (new FileStream(text12, FileMode.Open, FileAccess.Read, FileShare.Delete))
		{
			rig6.Meter.BuildReport(0.0);
		}
		string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEq();
		bool ok6 = File.Exists(text12) && File.ReadAllText(text12) == text10 && DurableFile.SetAsideCopies(text12).Length == 0 && rig6.Meter.BuildReport(0.0).Days.Any((EnergyDay d) => d.CoveredSec >= 3600.0);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bER());
		defaultInterpolatedStringHandler.AppendFormatted(File.Exists(text12));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEr());
		defaultInterpolatedStringHandler.AppendFormatted(DurableFile.SetAsideCopies(text12).Length);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bES());
		T(name6, ok6, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEs());
		string text13 = Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bET());
		Directory.CreateDirectory(text13);
		string text14 = Path.Combine(text13, text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRZ());
		File.WriteAllText(text14, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEt());
		using (Rig rig7 = new Rig(text13, dateTime))
		{
			rig7.Step(5);
			rig7.Meter.Flush();
		}
		string text15 = ((!File.Exists(text14)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEU() : ((File.ReadAllText(text14) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEt()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEV() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEu()));
		string name7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEv();
		bool ok7 = text15 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEV() && DurableFile.SetAsideCopies(text14).Length == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(77, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bER());
		defaultInterpolatedStringHandler.AppendFormatted(text15);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEr());
		defaultInterpolatedStringHandler.AppendFormatted(DurableFile.SetAsideCopies(text14).Length);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEW());
		T(name7, ok7, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEw());
		string text16 = Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEX());
		Directory.CreateDirectory(text16);
		string text17 = Path.Combine(text16, text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRZ());
		File.WriteAllText(text17, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEx());
		using (Rig rig8 = new Rig(text16, dateTime))
		{
			rig8.Step(5);
			rig8.Meter.Flush();
		}
		string[] array5 = DurableFile.SetAsideCopies(text17);
		string name8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEY();
		bool ok8 = array5.Length == 1 && File.ReadAllText(array5[0]) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEx() && SafeCount(text16, text) == 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(102, 2);
		defaultInterpolatedStringHandler.AppendFormatted(array5.Length);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEF());
		defaultInterpolatedStringHandler.AppendFormatted(SafeCount(text16, text));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEy());
		T(name8, ok8, defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static int SafeCount(string dir, string month)
	{
		try
		{
			return ReadFile(dir, month).Count;
		}
		catch
		{
			return -1;
		}
	}

	private static void ThirtySlotBackboneAndStates(string root)
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEZ());
		using Rig rig = new Rig(Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bEz()), new DateTime(2026, 9, 2, 8, 0, 0));
		rig.Step(60);
		rig.Clock = new DateTime(2026, 9, 3, 8, 0, 0);
		rig.Gpu = null;
		rig.Step(60);
		rig.Gpu = 150.0;
		rig.Clock = new DateTime(2026, 9, 5, 12, 0, 0);
		rig.Step(60);
		EnergyReport energyReport = rig.Meter.BuildReport(1000.0);
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beA();
		bool ok = energyReport.Days.Count == 30;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 2);
		defaultInterpolatedStringHandler.AppendFormatted(energyReport.Days.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bea());
		defaultInterpolatedStringHandler.AppendFormatted(30);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beB());
		T(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beb(), energyReport.Days[0].Day == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bec() + energyReport.Days[0].Day + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beD());
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bed();
		List<EnergyDay> days = energyReport.Days;
		int num;
		if (days[days.Count - 1].Day == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beE())
		{
			List<EnergyDay> days2 = energyReport.Days;
			num = (days2[days2.Count - 1].Today ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bee());
		List<EnergyDay> days3 = energyReport.Days;
		defaultInterpolatedStringHandler.AppendFormatted(days3[days3.Count - 1].Day);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beF());
		List<EnergyDay> days4 = energyReport.Days;
		defaultInterpolatedStringHandler.AppendFormatted(days4[days4.Count - 1].Today);
		T(name2, (byte)num != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bef(), energyReport.Days.All((EnergyDay d) => d.Day.Length == 10 && d.Day[4] == '-' && int.TryParse(d.Day.AsSpan(0, 4), out var result) && result == 2026), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beG());
		EnergyDay energyDay = energyReport.Days.First((EnergyDay d) => d.Day == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAT());
		EnergyDay energyDay2 = energyReport.Days.First((EnergyDay d) => d.Day == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAt());
		EnergyDay energyDay3 = energyReport.Days.First((EnergyDay d) => d.Day == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAU());
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beg();
		bool ok2 = energyDay.CoveredSec == 3600.0 && energyDay.Kwh > 0.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beH());
		defaultInterpolatedStringHandler.AppendFormatted(energyDay.CoveredSec, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beh());
		defaultInterpolatedStringHandler.AppendFormatted(energyDay.Kwh, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
		T(name3, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
		string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beI();
		bool ok3 = energyDay2.CoveredSec == 0.0 && energyDay2.BlindSec == 3600.0 && energyDay2.Kwh == 0.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bei());
		defaultInterpolatedStringHandler.AppendFormatted(energyDay2.CoveredSec, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beJ());
		defaultInterpolatedStringHandler.AppendFormatted(energyDay2.BlindSec, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beh());
		defaultInterpolatedStringHandler.AppendFormatted(energyDay2.Kwh, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bej());
		T(name4, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
		T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beK(), energyDay3.CoveredSec == 0.0 && energyDay3.BlindSec == 0.0 && energyDay3.Kwh == 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bek());
		double num2 = energyReport.Days.Sum((EnergyDay d) => d.Kwh);
		string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beL();
		bool ok4 = Math.Abs(num2 - energyReport.Kwh30d) <= 0.05;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bel());
		defaultInterpolatedStringHandler.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beM());
		defaultInterpolatedStringHandler.AppendFormatted(energyReport.Kwh30d, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bem());
		T(name5, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
		double num3 = energyReport.GamingKwh + energyReport.IdleKwh + energyReport.ActiveKwh;
		string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beN();
		bool ok5 = Math.Abs(num3 - energyReport.Kwh30d) <= 0.05;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ben());
		defaultInterpolatedStringHandler.AppendFormatted(num3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beO());
		defaultInterpolatedStringHandler.AppendFormatted(energyReport.Kwh30d, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		T(name6, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
		string name7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beo();
		bool ok6 = Math.Abs(energyReport.Cost30dToman - num2 * 1000.0) <= 5.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 2);
		defaultInterpolatedStringHandler.AppendFormatted(energyReport.Cost30dToman);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beP());
		defaultInterpolatedStringHandler.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bem());
		T(name7, ok6, defaultInterpolatedStringHandler.ToStringAndClear());
		string name8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bep();
		int coverPct = energyReport.CoverPct;
		bool ok7 = coverPct >= 0 && coverPct <= 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(99, 1);
		defaultInterpolatedStringHandler.AppendFormatted(energyReport.CoverPct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beQ());
		T(name8, ok7, defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static void AllBlindIsNotAllEmpty(string root)
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beq());
		using Rig rig = new Rig(Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beR()), new DateTime(2026, 9, 3, 8, 0, 0));
		rig.Cpu = null;
		rig.Step(60);
		rig.Clock = new DateTime(2026, 9, 5, 8, 0, 0);
		rig.Step(60);
		EnergyReport energyReport = rig.Meter.BuildReport(0.0);
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ber();
		bool ok = energyReport.Days.All((EnergyDay d) => d.CoveredSec == 0.0) && energyReport.Kwh30d == 0.0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beS());
		defaultInterpolatedStringHandler.AppendFormatted(energyReport.Kwh30d, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bes());
		T(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beT();
		bool ok2 = energyReport.Days.Count((EnergyDay d) => d.BlindSec > 0.0) == 2;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 1);
		defaultInterpolatedStringHandler.AppendFormatted(energyReport.Days.Count((EnergyDay d) => d.BlindSec > 0.0));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bet());
		T(name2, ok2, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beU());
	}

	private static void FutureBucketsAreClipped(string root)
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beu());
		using Rig rig = new Rig(Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beV()), new DateTime(2026, 9, 20, 10, 0, 0));
		rig.Step(30);
		rig.Clock = new DateTime(2026, 9, 6, 12, 0, 0);
		rig.Step(30);
		EnergyReport energyReport = rig.Meter.BuildReport(1000.0);
		double num = energyReport.Days.Sum((EnergyDay d) => d.Kwh);
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bev();
		List<EnergyDay> days = energyReport.Days;
		bool ok = days[days.Count - 1].Day == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beW() && energyReport.Days.All((EnergyDay d) => string.CompareOrdinal(d.Day, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beW()) <= 0);
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bee();
		List<EnergyDay> days2 = energyReport.Days;
		T(name, ok, text + days2[days2.Count - 1].Day + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bew();
		bool ok2 = Math.Abs(num - energyReport.Kwh30d) <= 0.05;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beX());
		defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beM());
		defaultInterpolatedStringHandler.AppendFormatted(energyReport.Kwh30d, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bex());
		T(name2, ok2, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beY());
	}

	private static void MiddleMonthIsNotSkipped(string root)
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bey());
		using Rig rig = new Rig(Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beZ()), new DateTime(2026, 1, 31, 10, 0, 0));
		rig.Step(5);
		rig.Clock = new DateTime(2026, 2, 15, 10, 0, 0);
		rig.Step(5);
		rig.Clock = new DateTime(2026, 3, 1, 10, 0, 0);
		rig.Step(5);
		EnergyReport energyReport = rig.Meter.BuildReport(0.0);
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bez();
		int num;
		if (energyReport.Days[0].Day == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFA())
		{
			List<EnergyDay> days = energyReport.Days;
			num = ((days[days.Count - 1].Day == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFa()) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
		defaultInterpolatedStringHandler.AppendFormatted(energyReport.Days[0].Day);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFB());
		List<EnergyDay> days2 = energyReport.Days;
		defaultInterpolatedStringHandler.AppendFormatted(days2[days2.Count - 1].Day);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
		T(name, (byte)num != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		EnergyDay energyDay = energyReport.Days.First((EnergyDay d) => d.Day == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAu());
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFb();
		bool ok = energyDay.CoveredSec == 300.0 && energyDay.Kwh > 0.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFC());
		defaultInterpolatedStringHandler.AppendFormatted(energyDay.CoveredSec, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beh());
		defaultInterpolatedStringHandler.AppendFormatted(energyDay.Kwh, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFc());
		T(name2, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		EnergyDay energyDay2 = energyReport.Days.First((EnergyDay d) => d.Day == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFA());
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFD();
		bool ok2 = energyDay2.CoveredSec == 300.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFd());
		defaultInterpolatedStringHandler.AppendFormatted(energyDay2.CoveredSec, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		T(name3, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static void PruneKeepsForeignCalendarFile(string root)
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFE());
		string text = Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFe());
		Directory.CreateDirectory(text);
		string text2 = (MKey(new DateTime(2026, 10, 1)).StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFF(), StringComparison.Ordinal) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFG() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFf());
		string path = Path.Combine(text, text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRZ());
		File.WriteAllText(path, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFg());
		File.SetLastWriteTime(path, new DateTime(2026, 9, 20));
		string path2 = Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFH());
		File.WriteAllText(path2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFg());
		File.SetLastWriteTime(path2, new DateTime(2026, 5, 20));
		using Rig rig = new Rig(text, new DateTime(2026, 9, 30, 23, 0, 0));
		rig.Step(2);
		rig.Clock = new DateTime(2026, 10, 1, 0, 0, 0);
		rig.Step(2);
		T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFh(), File.Exists(path), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFI() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFi());
		T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFJ(), !File.Exists(path2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFj());
		T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFK(), File.Exists(Path.Combine(text, MKey(new DateTime(2026, 9, 30)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRZ())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFk());
	}

	private static void PruneSurvivesAForwardClockJump(string root)
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFL());
		string text = Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFl());
		Directory.CreateDirectory(text);
		string path = Path.Combine(text, MKey(new DateTime(2026, 7, 15)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRZ());
		string path2 = Path.Combine(text, MKey(new DateTime(2026, 8, 15)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRZ());
		File.WriteAllText(path, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFg());
		File.SetLastWriteTime(path, new DateTime(2026, 7, 31));
		File.WriteAllText(path2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFg());
		File.SetLastWriteTime(path2, new DateTime(2026, 8, 31));
		using Rig rig = new Rig(text, new DateTime(2027, 1, 15, 10, 0, 0));
		rig.Step(6);
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFM();
		bool ok = File.Exists(path) && File.Exists(path2);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(53, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFm());
		defaultInterpolatedStringHandler.AppendFormatted(File.Exists(path));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFN());
		defaultInterpolatedStringHandler.AppendFormatted(File.Exists(path2));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFn());
		T(name, ok, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFO());
	}

	private static void StartIsIdempotent(string root)
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFo());
		using Rig rig = new Rig(Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN()), new DateTime(2026, 9, 5, 9, 0, 0));
		rig.Meter.Start();
		rig.Step(5);
		List<EnergyDay> days = rig.Meter.BuildReport(0.0).Days;
		double coveredSec = days[days.Count - 1].CoveredSec;
		rig.Meter.Start();
		List<EnergyDay> days2 = rig.Meter.BuildReport(0.0).Days;
		double coveredSec2 = days2[days2.Count - 1].CoveredSec;
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFP();
		bool ok = coveredSec > 0.0 && Math.Abs(coveredSec2 - coveredSec) < 0.5;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 2);
		defaultInterpolatedStringHandler.AppendFormatted(coveredSec, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFp());
		defaultInterpolatedStringHandler.AppendFormatted(coveredSec2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bFQ());
		T(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
	}
}
