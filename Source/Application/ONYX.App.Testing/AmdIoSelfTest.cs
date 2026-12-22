using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibreHardwareMonitor.Hardware;
using ONYX.App.Engine;
using ONYX.App.Models;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class AmdIoSelfTest
{
	private static int _failed;

	private static int _passed;

	private static string _folder = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private static void Check(string name, bool condition)
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHu() + name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + (condition ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY()));
		if (condition)
		{
			_passed++;
		}
		else
		{
			_failed++;
		}
	}

	internal static int Run()
	{
		LogService.DivertToSelftestFile = true;
		AmdIoSession.ForbidNativeBackendForTest = true;
		_folder = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHV() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()));
		Directory.CreateDirectory(_folder);
		try
		{
			HappyAndSerial();
			HardwareSensorsIsolation();
			HangRead();
			MutationFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHv(), debtExpected: false);
			MutationFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHW(), debtExpected: true);
			MutationFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHw(), debtExpected: true);
			RefusedRecovery(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHX());
			RefusedRecovery(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHx());
			MismatchedRecovery();
			InvalidFrame();
			Cancellation();
			UnknownExit();
			QueueControls();
			GenerationControls();
			LeaseControls();
			SettlementControls();
			ShutdownControls();
			DebtAuthorityControls();
			LedgerPersistenceControl();
			PartialSettlementControl();
			RecoveryDeadlineControls();
			FinalCleanupControls();
			LegacyValidationControls();
			NativeIdentityControls();
			PublicFinalizationControls();
		}
		catch (Exception ex)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHY() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
			_failed++;
		}
		finally
		{
			AmdIoSession.IsOwner = false;
			AmdIoSession.RefuseTerminationForTest = false;
			AmdIoSession.ResetForTest();
			AmdRestoreDebt.ResetForTest();
			AmdRestoreDebt.PathOverride = null;
			AmdLeverLedger.PathOverride = null;
			AmdLeverLedger.Reload();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHy());
		defaultInterpolatedStringHandler.AppendFormatted(_passed);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHZ());
		defaultInterpolatedStringHandler.AppendFormatted(_failed);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHz());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return (_failed != 0) ? 1 : 0;
	}

	private static string Start(string scenario, string tag)
	{
		AmdIoSession.ResetForTest();
		string text = Path.Combine(_folder, tag + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRZ());
		AmdIoSession.FakeScenario = scenario;
		AmdIoSession.DebtPathOverride = text;
		AmdIoSession.TimeoutOverrideMs = 5000;
		if (!AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhA(), false, false))
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bha() + AmdIoSession.LastFailure.Detail);
		}
		AmdIoSession.TimeoutOverrideMs = 700;
		return text;
	}

	private static void HardwareSensorsIsolation()
	{
		Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhB());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhb(), AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC(), false, true, 17));
		AmdHardwareSensors.Sample sample = AmdIoSession.Call<AmdHardwareSensors.Sample>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhc(), null, mutation: false, Array.Empty<object>());
		long tickCount = Environment.TickCount64;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhD(), AmdHardwareSensors.Accept(sample, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhE(), tickCount) && sample.Values.Any((AmdHardwareSensors.Reading v) => v.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Doe() && v.Value.GetValueOrDefault() == 90f) && sample.Values.Any((AmdHardwareSensors.Reading v) => v.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoF() && v.Value.GetValueOrDefault() == 4096f));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhe(), AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhF(), -1, false) == 17);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhf(), !AmdHardwareSensors.Accept(sample, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhE(), tickCount + 2000 + 1));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhG(), !AmdHardwareSensors.Accept(sample, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhE(), tickCount));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhH(), !AmdHardwareSensors.Accept(sample, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhh(), tickCount));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhI(), !AmdHardwareSensors.Accept(sample, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhE(), sample.CapturedMs - 1));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhi(), !AmdHardwareSensors.Accept(sample with
		{
			CapturedMs = long.MinValue
		}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhE(), tickCount));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhJ(), !AmdHardwareSensors.Accept(sample with
		{
			Values = Enumerable.Repeat(sample.Values[0], 513).ToArray()
		}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhE(), tickCount));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhj(), !AmdHardwareSensors.Accept(sample with
		{
			Values = new AmdHardwareSensors.Reading[1]
			{
				new AmdHardwareSensors.Reading(SensorType.Temperature, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhK(), float.NaN)
			}
		}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhE(), tickCount));
		AmdHardwareSensors.Candidate candidate = new AmdHardwareSensors.Candidate(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhk());
		AmdHardwareSensors.Candidate candidate2 = new AmdHardwareSensors.Candidate(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhL());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhl(), AmdHardwareSensors.PciOf(candidate.DeviceId) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhd());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhM(), AmdHardwareSensors.Pick(new AmdHardwareSensors.Candidate[2] { candidate, candidate }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhd(), 1) == -1);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhm(), AmdHardwareSensors.Pick(new AmdHardwareSensors.Candidate[2] { candidate2, candidate }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhd(), 1) == 1);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhN(), AmdHardwareSensors.Pick(new AmdHardwareSensors.Candidate[1] { candidate2 }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhd(), 1) == -1);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhn(), AmdHardwareSensors.Pick(new AmdHardwareSensors.Candidate[1] { candidate with
		{
			Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhO()
		} }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhd(), 1) == 0);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bho(), AmdHardwareSensors.Pick(new AmdHardwareSensors.Candidate[1] { candidate2 with
		{
			Name = candidate.Name
		} }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhd(), 1) == -1);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhP(), AmdHardwareSensors.Pick(new AmdHardwareSensors.Candidate[1] { candidate with
		{
			DeviceId = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()
		} }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhd(), 1) == -1);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhp(), AmdHardwareSensors.PciOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhQ()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuInfo.AdapterCandidate adapterCandidate = new GpuInfo.AdapterCandidate(candidate.Name, 4098u, 17179869184uL, 0uL, IsSoftware: false, 30032u, 3834650018u, 0L);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhq(), GpuInfo.PrimaryPciMatchesOf(new GpuInfo.AdapterCandidate[1] { adapterCandidate }) == 1);
		int num = GpuInfo.PrimaryPciMatchesOf(new GpuInfo.AdapterCandidate[2] { adapterCandidate, adapterCandidate });
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhR(), num == 2 && AmdHardwareSensors.Pick(new AmdHardwareSensors.Candidate[1] { candidate }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhd(), num) == -1);
		GpuInfo.AdapterCandidate adapterCandidate2 = adapterCandidate with
		{
			Luid = 42L
		};
		num = GpuInfo.PrimaryPciMatchesOf(new GpuInfo.AdapterCandidate[2] { adapterCandidate2, adapterCandidate2 });
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhr(), num == 1 && AmdHardwareSensors.Pick(new AmdHardwareSensors.Candidate[1] { candidate }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhd(), num) == 0);
		num = GpuInfo.PrimaryPciMatchesOf(new GpuInfo.AdapterCandidate[2]
		{
			adapterCandidate2,
			adapterCandidate2 with
			{
				Luid = 43L
			}
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhS(), num == 2 && AmdHardwareSensors.Pick(new AmdHardwareSensors.Candidate[1] { candidate }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhd(), num) == -1);
		string[] array = new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhs(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhT()
		};
		foreach (string text in array)
		{
			string path = Start(text, text);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bht() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhU(), AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC(), false, true, 23));
			Stopwatch stopwatch = Stopwatch.StartNew();
			AmdHardwareSensors.Sample sample2 = AmdIoSession.Call<AmdHardwareSensors.Sample>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhc(), null, mutation: false, Array.Empty<object>());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bht() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhu(), (object)sample2 == null && AmdIoSession.IsQuarantined && stopwatch.ElapsedMilliseconds < 5000);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bht() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhV(), AmdIoSession.LastFailure.Kind == MeasurementFailureKind.BackendUnavailable);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bht() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhv(), File.Exists(path) && JsonSerializer.Deserialize<AmdRestoreDebt.Document>(File.ReadAllText(path)).Domains.Count > 0);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bht() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhW(), !AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC(), false, true, 99));
		}
	}

	private static void HappyAndSerial()
	{
		string path = Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhw());
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhX();
		AmdGpuService.Sensors sensors = AmdGpuService.ReadSensors();
		Check(name, (object)sensors != null && sensors.CoreMhz == 1370 && sensors.MemMhz == 2127);
		Task<bool>[] array = (from value in Enumerable.Range(1, 8)
			select Task.Run(() => AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC(), false, true, value))).ToArray();
		Task[] tasks = array;
		Task.WaitAll(tasks);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhx(), array.All((Task<bool> t) => t.Result) && !AmdIoSession.IsQuarantined);
		int num = AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhF(), -1, false);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhY(), num > 0 && File.Exists(path));
		AmdIoSession.TimeoutOverrideMs = 5000;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhy(), AmdIoSession.TryRestorePending() && AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhF(), -1, false) == 0);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhZ(), JsonSerializer.Deserialize<AmdRestoreDebt.Document>(File.ReadAllText(path)).Domains.Count == 0);
	}

	private static void HangRead()
	{
		Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhz());
		Stopwatch stopwatch = Stopwatch.StartNew();
		AmdGpuService.Sensors sensors = AmdGpuService.ReadSensors();
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIA(), (object)sensors == null && AmdIoSession.IsQuarantined && stopwatch.ElapsedMilliseconds < 5000);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIa(), AmdIoSession.LastFailure.Kind == MeasurementFailureKind.BackendUnavailable);
		SynchronizationContext? current = SynchronizationContext.Current;
		SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
		stopwatch.Restart();
		sensors = AmdGpuService.ReadSensors();
		SynchronizationContext.SetSynchronizationContext(current);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIB(), stopwatch.ElapsedMilliseconds < 250 && (object)sensors == null);
		AmdIoSession.FakeScenario = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		AmdIoSession.TimeoutOverrideMs = 5000;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIb(), AmdIoSession.TryRestorePending());
	}

	private static void MutationFailure(string scenario, bool debtExpected)
	{
		string path = Start(scenario, scenario);
		bool flag = AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC(), false, true, 25);
		bool flag2 = File.Exists(path) && JsonSerializer.Deserialize<AmdRestoreDebt.Document>(File.ReadAllText(path)).Domains.Count > 0;
		Check(scenario + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIC(), !flag && AmdIoSession.IsQuarantined);
		Check(scenario + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIc(), flag2 == debtExpected);
		AmdIoSession.FakeScenario = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		AmdIoSession.TimeoutOverrideMs = 5000;
		Check(scenario + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BID(), AmdIoSession.TryRestorePending() && AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhF(), -1, false) == 0);
	}

	private static void RefusedRecovery(string scenario)
	{
		string path = Start(scenario, scenario);
		AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC(), false, true, 25);
		Check(scenario + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BId(), !AmdIoSession.TryRestorePending() && AmdIoSession.IsQuarantined && JsonSerializer.Deserialize<AmdRestoreDebt.Document>(File.ReadAllText(path)).Domains.Count == 1);
		AmdIoSession.FakeScenario = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		AmdIoSession.TimeoutOverrideMs = 5000;
		Check(scenario + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIE(), AmdIoSession.TryRestorePending());
	}

	private static void MismatchedRecovery()
	{
		string text = Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIe());
		AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC(), false, true, 25);
		AmdIoSession.FakeScenario = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIF();
		AmdIoSession.TimeoutOverrideMs = 5000;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIf(), !AmdIoSession.TryRestorePending() && File.ReadAllText(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIG()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIg());
		AmdIoSession.FakeScenario = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIH(), AmdIoSession.TryRestorePending() && AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhF(), -1, false) == 0);
	}

	private static void InvalidFrame()
	{
		Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BII());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIi(), (object)AmdGpuService.ReadSensors() == null && AmdIoSession.IsQuarantined);
	}

	private static void Cancellation()
	{
		Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIJ());
		using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(100);
		using (AmdIoSession.PushCancellation(cancellationTokenSource.Token))
		{
			AmdGpuService.ReadSensors();
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIj(), AmdIoSession.IsQuarantined && AmdIoSession.LastFailure.IsCancelled);
		AmdIoSession.FakeScenario = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		AmdIoSession.TimeoutOverrideMs = 5000;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIK(), AmdIoSession.TryRestorePending());
	}

	private static void UnknownExit()
	{
		Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIk());
		AmdIoSession.RefuseTerminationForTest = true;
		AmdGpuService.ReadSensors();
		AmdIoSession.FakeScenario = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIL(), !AmdIoSession.TryRestorePending() && !AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC(), false, true, 10));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIl(), File.ReadAllLines(AmdIoSession.DebtPathOverride + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIM()).Length == 1);
		AmdIoSession.RefuseTerminationForTest = false;
		AmdIoSession.TimeoutOverrideMs = 5000;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIm(), AmdIoSession.TryRestorePending() && File.ReadAllLines(AmdIoSession.DebtPathOverride + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIM()).Length == 2);
		AmdIoSession.ResetForTest();
	}

	private static void QueueControls()
	{
		string path = Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIn());
		AmdIoSession.TimeoutOverrideMs = 5000;
		Task<AmdGpuService.Sensors> task = Task.Run((Func<AmdGpuService.Sensors>)AmdGpuService.ReadSensors);
		if (!SpinWait.SpinUntil(() => File.Exists(path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIQ()), 3000))
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIO());
		}
		SynchronizationContext? current = SynchronizationContext.Current;
		SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
		Stopwatch stopwatch = Stopwatch.StartNew();
		AmdGpuService.ReadSensors();
		SynchronizationContext.SetSynchronizationContext(current);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIo(), stopwatch.ElapsedMilliseconds < 250 && !task.IsCompleted);
		AmdIoSession.TimeoutOverrideMs = 50;
		int? num = AmdGpuService.CurrentOf(0);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIP(), !num.HasValue && AmdIoSession.LastFailure.Kind == MeasurementFailureKind.BackendUnavailable && !AmdIoSession.IsQuarantined);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIp(), (object)task.GetAwaiter().GetResult() != null && !AmdIoSession.IsQuarantined);
		File.Delete(path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIQ());
		AmdIoSession.TimeoutOverrideMs = 5000;
		task = Task.Run((Func<AmdGpuService.Sensors>)AmdGpuService.ReadSensors);
		if (!SpinWait.SpinUntil(() => File.Exists(path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIQ()), 3000))
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIq());
		}
		using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(50);
		using (AmdIoSession.PushCancellation(cancellationTokenSource.Token))
		{
			num = AmdGpuService.CurrentOf(0);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIR(), !num.HasValue && AmdIoSession.LastFailure.IsCancelled && !AmdIoSession.IsQuarantined);
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIr(), (object)task.GetAwaiter().GetResult() != null);
	}

	private static void GenerationControls()
	{
		Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIS());
		AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIs(), Array.Empty<string>(), false);
		AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC(), false, true, 10);
		int overdriveWritesThisRun = AmdGpuService.OverdriveWritesThisRun;
		AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIT(), false, false);
		AmdIoSession.FakeScenario = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km();
		AmdIoSession.TimeoutOverrideMs = 5000;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIt(), AmdIoSession.TryRestorePending());
		SynchronizationContext? current = SynchronizationContext.Current;
		SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIU(), !AmdGpuService.CanWrite() && (object)AmdGpuService.RangeOf(0) == null && AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIs(), Array.Empty<string>(), false).Length == 0);
		SynchronizationContext.SetSynchronizationContext(current);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIu(), AmdGpuService.WasEverReady && !AmdGpuService.Available);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIV(), AmdGpuService.OverdriveWritesThisRun >= overdriveWritesThisRun);
	}

	private static void LeaseControls()
	{
		string text = Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIv());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIW(), AmdIoHost.LeaseName(null) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIw() && AmdIoHost.LeaseName(text) != AmdIoHost.LeaseName(null));
		ProcessStartInfo processStartInfo = new ProcessStartInfo(Environment.ProcessPath)
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardInput = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true
		};
		string[] array = new string[11]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uq(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIX(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIx(),
			text,
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIY(),
			Environment.ProcessId.ToString(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIy(),
			Process.GetCurrentProcess().StartTime.ToUniversalTime().Ticks.ToString(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIZ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIz()
		};
		foreach (string item in array)
		{
			processStartInfo.ArgumentList.Add(item);
		}
		using Process process = Process.Start(processStartInfo) ?? throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiA());
		nint job = WorkerRunner.CreateJob(8192u);
		try
		{
			if (!WorkerRunner.AssignToJob(job, process))
			{
				throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bia());
			}
			process.StandardError.ReadToEndAsync();
			process.StandardInput.WriteLine(JsonSerializer.Serialize(new AmdIoHost.Request(1L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiB(), JsonSerializer.SerializeToElement(Array.Empty<object>())), AmdIoSession.Json));
			process.StandardInput.Flush();
			AmdIoHost.Response response = JsonSerializer.Deserialize<AmdIoHost.Response>(process.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(4.0)).GetAwaiter()
				.GetResult(), AmdIoSession.Json);
			string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bib();
			int condition;
			if ((object)response != null)
			{
				string? error = response.Error;
				if (error != null && error.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiC()))
				{
					condition = ((File.ReadAllLines(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIM()).Length == 1) ? 1 : 0);
					goto IL_0209;
				}
			}
			condition = 0;
			goto IL_0209;
			IL_0209:
			Check(name, (byte)condition != 0);
		}
		finally
		{
			WorkerRunner.CloseJob(job);
			if (!process.HasExited)
			{
				process.Kill();
			}
			process.WaitForExit(2000);
		}
	}

	private static void SettlementControls()
	{
		(string, string, int)[] array = new(string, string, int)[2]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bic(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiD(), 0),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bid(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiE(), 5)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, string, int) tuple = array[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			int item3 = tuple.Item3;
			string text = Path.Combine(_folder, item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRZ());
			File.WriteAllText(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIg());
			File.WriteAllText(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bie(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiF());
			Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), item);
			Check(item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bif(), AmdIoSession.Call(item2, false, true) && JsonSerializer.Deserialize<AmdRestoreDebt.Document>(File.ReadAllText(text)).Domains.Count == 0);
			AmdIoSession.ResetForTest();
			Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), item);
			Check(item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiG(), AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhF(), -1, false) == item3);
		}
		File.WriteAllText(Path.Combine(_folder, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Big()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIg());
		Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiH());
		AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bih(), false, true);
		AmdIoSession.FakeScenario = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		AmdIoSession.TimeoutOverrideMs = 5000;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiI(), AmdIoSession.TryRestorePending() && AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhF(), -1, false) == 25);
		string text2 = Path.Combine(_folder, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bii());
		File.WriteAllText(text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIg());
		Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiJ());
		using (AmdIoSession.PushCancellation(CancellationToken.None))
		{
			AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiD(), false, true);
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bij(), JsonSerializer.Deserialize<AmdRestoreDebt.Document>(File.ReadAllText(text2)).Domains.Count == 1);
		AmdIoSession.ResetForTest();
		Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiJ());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiK(), AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhF(), -1, false) == 25);
	}

	private static void ShutdownControls()
	{
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bik(), HardwareOptimizationService.ExitRestoreBudget(TimeSpan.FromSeconds(18.0), windowsFallback: false) == TimeSpan.FromSeconds(18.0));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiL(), HardwareOptimizationService.ExitRestoreBudget(null, windowsFallback: true) == TimeSpan.FromSeconds(4.0));
		DateTime deadlineUtc = new DateTime(2026, 10, 12, 0, 0, 0, DateTimeKind.Utc);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bil(), HardwareOptimizationService.ExitBudgetRemaining(deadlineUtc.AddSeconds(18.0), deadlineUtc.AddSeconds(7.0)) == TimeSpan.FromSeconds(11.0));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiM(), HardwareOptimizationService.ExitBudgetRemaining(deadlineUtc, deadlineUtc.AddSeconds(1.0)) == TimeSpan.Zero);
		string text = Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bim());
		AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC(), false, true, 20);
		AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiD(), false, true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiN(), Task.Run((Func<bool>)AmdIoSession.CloseForShutdown).GetAwaiter().GetResult());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bin(), !AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC(), false, true, 30) && File.ReadAllText(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIG()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs() && File.ReadAllLines(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIM()).Length == 1);
		text = Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiO());
		AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC(), false, true, 20);
		AmdIoSession.TryRestorePending();
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bio(), Task.Run((Func<bool>)AmdIoSession.CloseForShutdown).GetAwaiter().GetResult() && JsonSerializer.Deserialize<AmdRestoreDebt.Document>(File.ReadAllText(text)).Domains.Count == 1);
	}

	private static void RecoveryDeadlineControls()
	{
		string text = Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiP());
		AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC(), false, true, 25);
		AmdIoSession.TimeoutOverrideMs = 8000;
		Stopwatch stopwatch = Stopwatch.StartNew();
		using (NetworkHelperClient.ThreadDeadline.Begin(TimeSpan.FromMilliseconds(1000.0)))
		{
			using (AmdIoSession.PushCancellation(CancellationToken.None))
			{
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bip(), !AmdIoSession.TryRestorePending() && stopwatch.ElapsedMilliseconds < 1500);
			}
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiQ(), File.Exists(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biq()) && File.ReadAllLines(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIM()).Length == 2 && JsonSerializer.Deserialize<AmdRestoreDebt.Document>(File.ReadAllText(text)).Domains.Count == 1);
		AmdIoSession.FakeScenario = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		AmdIoSession.TimeoutOverrideMs = 5000;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiR(), AmdIoSession.TryRestorePending() && AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhF(), -1, false) == 0);
		text = Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bir());
		AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC(), false, true, 25);
		AmdIoSession.FakeScenario = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		int num = File.ReadAllLines(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIM()).Length;
		using (NetworkHelperClient.ThreadDeadline.Begin(TimeSpan.Zero))
		{
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiS(), !AmdIoSession.TryRestorePending() && File.ReadAllLines(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIM()).Length == num && File.ReadAllText(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIG()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIg());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bis(), !AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC(), false, true, 50) && File.ReadAllLines(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIM()).Length == num && File.ReadAllText(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIG()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIg());
		}
		using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		cancellationTokenSource.Cancel();
		using (AmdIoSession.PushCancellation(cancellationTokenSource.Token))
		{
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiT(), !AmdIoSession.TryRestorePending() && AmdIoSession.LastFailure.Present && File.ReadAllLines(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIM()).Length == num && File.ReadAllText(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIG()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIg());
		}
		using (AmdIoSession.PushCancellation(CancellationToken.None))
		{
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bit(), AmdIoSession.TryRestorePending());
		}
	}

	private static void FinalCleanupControls()
	{
		bool[] array = new bool[2] { true, false };
		for (int i = 0; i < array.Length; i++)
		{
			bool failCleanup = array[i];
			string text = Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiU() + failCleanup);
			AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC(), false, true, 25);
			(TuneOutcome, TuneCtx, int) tuple = MeasurementFailureSuite.RunSuccessfulMemCleanupFixture(delegate
			{
				AmdIoSession.Call(failCleanup ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoH() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiD(), false, true);
				AmdIoSession.ThrowIfUnavailable();
			});
			TuneOutcome tuneOutcome = GpuTuneService.WithNativeCleanupFailure(tuple.Item1, AmdIoSession.LastFailure);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biu() + failCleanup, tuple.Item1.Finished && tuple.Item3 == 1 && tuple.Item2.Vram.HasValue && tuple.Item2.BenchTimeouts == 0 && GpuTuneService.HasUsableMemOutcome(tuple.Item2, tuneOutcome) == !failCleanup);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiV() + failCleanup, failCleanup ? (File.Exists(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biq()) && AmdIoSession.IsQuarantined && tuneOutcome.Failure.Kind == MeasurementFailureKind.BackendUnavailable && JsonSerializer.Deserialize<AmdRestoreDebt.Document>(File.ReadAllText(text)).Domains.Count == 1) : (!tuneOutcome.Failure.Present && File.ReadAllText(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIG()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()));
		}
	}

	private static void PublicFinalizationControls()
	{
		string[] array = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biv(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayl(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiW()
		};
		foreach (string stage in array)
		{
			Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biw() + stage);
			AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC(), false, true, 25);
			int releaseCalls = 0;
			int resetCalls = 0;
			MeasurementFailure result = GpuTuneService.FinalizeNativeRunAsync(isAmd: true, () => Task.Run(delegate
			{
				releaseCalls++;
				if (stage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biv())
				{
					AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoH(), false, true);
					AmdIoSession.ThrowIfUnavailable();
				}
			}), () => Task.Run(delegate
			{
				resetCalls++;
				AmdIoSession.Call((stage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayl()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoH() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiD(), false, true);
				AmdIoSession.ThrowIfUnavailable();
			})).GetAwaiter().GetResult();
			bool flag = stage != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiW();
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiX() + stage, result.Present == flag && !AmdIoSession.IsQuarantined && AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhF(), -1, false) == 0);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bix() + stage, releaseCalls == 1 && resetCalls == ((!(stage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biv())) ? 1 : 0));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiY() + stage, GpuTuneService.PublicRunProducedResult(measuredResult: true, result) == !flag && GpuTuneService.PublicRunResult((int?)127000, result) == (flag ? null : new int?(127000)));
		}
	}

	private static void LegacyValidationControls()
	{
		bool[] array = new bool[2] { true, false };
		for (int i = 0; i < array.Length; i++)
		{
			bool flag = array[i];
			Start(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhz() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biy() + flag);
			AgentSettings agentSettings = new AgentSettings
			{
				GpuTuneMemOffsetKhz = 127000,
				GpuTuneMemValidatedMin = 45
			};
			bool flag2 = false;
			int saveCalls = 0;
			int beforeReads = 0;
			try
			{
				GpuTuneService.ReadMemValidateSensors(delegate
				{
					beforeReads++;
					return AmdGpuService.ReadSensors();
				});
			}
			catch (AmdIoUnavailableException)
			{
				flag2 = true;
			}
			try
			{
				GpuTuneService.CommitMemValidatedMinutes(agentSettings, 1, isAmd: true, delegate
				{
					saveCalls++;
				});
			}
			catch (AmdIoUnavailableException)
			{
			}
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiZ() + flag, flag2 == flag && beforeReads == 1);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biz() + flag, agentSettings.GpuTuneMemValidatedMin == (flag ? 45 : 46) && saveCalls == ((!flag) ? 1 : 0) && agentSettings.GpuTuneMemOffsetKhz == 127000);
		}
	}

	private static void NativeIdentityControls()
	{
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJA(), AmdGpuService.NativeDebtIdentityKnown(0, nativeIdentifyingFieldKnown: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCI()));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJB(), !AmdGpuService.NativeDebtIdentityKnown(0, nativeIdentifyingFieldKnown: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCI()));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJb(), !AmdGpuService.NativeDebtIdentityKnown(0, nativeIdentifyingFieldKnown: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCI()));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJC(), !AmdGpuService.NativeDebtIdentityKnown(0, nativeIdentifyingFieldKnown: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPL()));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJc(), !AmdGpuService.NativeDebtIdentityKnown(0, nativeIdentifyingFieldKnown: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCI()) && !AmdGpuService.NativeDebtIdentityKnown(0, nativeIdentifyingFieldKnown: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCI()));
	}

	private static void LedgerPersistenceControl()
	{
		AmdIoSession.ResetForTest();
		AmdIoSession.IsOwner = true;
		AmdRestoreDebt.ResetForTest();
		string text = Path.Combine(_folder, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJE());
		int value = 0;
		AmdRestoreDebt.PathOverride = text;
		AmdLeverLedger.PathOverride = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bie();
		AmdLeverLedger.Reload();
		AmdRestoreDebt.Identity = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJe();
		AmdRestoreDebt.Capabilities = (string _) => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etB();
		AmdRestoreDebt.Read = (string _) => new int[1] { value };
		AmdRestoreDebt.Write = delegate(string _, int[] raw)
		{
			value = raw[0];
			return true;
		};
		AmdRestoreDebt.LedgerIds = (string _) => new int[1];
		AmdRestoreDebt.Before(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt(), new int[1] { value }, new int[1] { 10 });
		value = 10;
		AmdRestoreDebt.After(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt());
		string text2 = Path.Combine(_folder, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJF());
		Directory.CreateDirectory(text2);
		AmdLeverLedger.PathOverride = text2;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJf(), !AmdRestoreDebt.Recover() && value == 0 && JsonSerializer.Deserialize<AmdRestoreDebt.Document>(File.ReadAllText(text)).Domains.Count == 1);
		AmdLeverLedger.PathOverride = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bie();
		AmdLeverLedger.Reload();
		AmdRestoreDebt.Fault = null;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJG(), AmdRestoreDebt.Recover() && JsonSerializer.Deserialize<AmdRestoreDebt.Document>(File.ReadAllText(text)).Domains.Count == 0);
		AmdIoSession.IsOwner = false;
	}

	private static void PartialSettlementControl()
	{
		AmdIoSession.ResetForTest();
		AmdIoSession.IsOwner = true;
		AmdRestoreDebt.ResetForTest();
		string text = Path.Combine(_folder, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJg());
		int[] state = new int[2];
		AmdRestoreDebt.PathOverride = text;
		AmdLeverLedger.PathOverride = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bie();
		AmdLeverLedger.Reload();
		AmdRestoreDebt.Identity = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJe();
		AmdRestoreDebt.Capabilities = (string _) => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etB();
		AmdRestoreDebt.Read = (string _) => (int[])state.Clone();
		AmdRestoreDebt.Write = delegate(string _, int[] raw)
		{
			state = (int[])raw.Clone();
			return true;
		};
		AmdRestoreDebt.Before(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJH(), state, new int[2] { 30, -100 });
		state = new int[2] { 30, -100 };
		AmdRestoreDebt.After(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJH());
		AmdRestoreDebt.Before(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJH(), state, new int[2] { 0, -100 });
		state = new int[2] { 0, -100 };
		AmdRestoreDebt.After(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJH());
		AmdRestoreDebt.SettleReset((AmdRestoreDebt.Domain domain, int[] now) => (now[1] == domain.BeforeCurrent[1]) ? new AmdRestoreDebt.ResetSettlement(new int[2]
		{
			now[0],
			domain.Original[1]
		}, Array.Empty<int>()) : null);
		AmdRestoreDebt.Document document = JsonSerializer.Deserialize<AmdRestoreDebt.Document>(File.ReadAllText(text));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJh(), document.Domains.Count == 1 && document.Domains[0].Original.SequenceEqual(new int[2]));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJI(), AmdRestoreDebt.Recover() && state.SequenceEqual(new int[2]));
		AmdIoSession.IsOwner = false;
	}

	private static void DebtAuthorityControls()
	{
		AmdIoSession.ResetForTest();
		AmdIoSession.IsOwner = true;
		string text = Path.Combine(_folder, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJi());
		AmdRestoreDebt.ResetForTest();
		AmdRestoreDebt.PathOverride = text;
		AmdLeverLedger.PathOverride = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bie();
		AmdLeverLedger.Reload();
		Dictionary<string, int[]> states = new Dictionary<string, int[]>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt()] = new int[2] { 1370, 1150 },
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa()] = new int[1] { 2127 },
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()] = new int[1] { -20 }
		};
		int nativeWrites = 0;
		AmdRestoreDebt.Identity = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJJ();
		AmdRestoreDebt.Read = (string name) => (int[])states[name].Clone();
		AmdRestoreDebt.Write = delegate(string name, int[] value)
		{
			nativeWrites++;
			states[name] = (int[])value.Clone();
			return true;
		};
		AmdRestoreDebt.Capabilities = (string _) => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fys();
		AmdRestoreDebt.LedgerIds = (string name) => (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa()) ? new int[1] { 8 } : Array.Empty<int>();
		AmdLeverLedger.Note(8, 2127);
		AmdRestoreDebt.Before(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt(), states[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt()], new int[2] { 1370, 1020 });
		states[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt()] = new int[2] { 1370, 1020 };
		AmdRestoreDebt.After(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt());
		AmdRestoreDebt.Before(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), states[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa()], new int[1] { 2000 });
		states[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa()] = new int[1] { 2000 };
		AmdRestoreDebt.After(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa());
		AmdRestoreDebt.Before(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), states[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()], new int[1]);
		states[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()] = new int[1];
		AmdRestoreDebt.After(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM());
		AmdRestoreDebt.Identity = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJj();
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJK(), !AmdRestoreDebt.Recover() && nativeWrites == 0);
		AmdRestoreDebt.Identity = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJJ();
		AmdRestoreDebt.Fault = null;
		AmdRestoreDebt.Capabilities = (string _) => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyT();
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJk(), !AmdRestoreDebt.Recover() && nativeWrites == 0);
		AmdRestoreDebt.Capabilities = (string _) => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fys();
		AmdRestoreDebt.Fault = null;
		states[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()] = new int[1] { 7 };
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJL(), !AmdRestoreDebt.Recover() && nativeWrites == 0);
		states[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()] = new int[1];
		AmdRestoreDebt.Fault = null;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJl(), AmdRestoreDebt.Recover() && nativeWrites == 3);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJM(), states[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa()][0] == 2127 && states[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()][0] == -20 && AmdLeverLedger.Noted(8).GetValueOrDefault() == 2127);
		int[] array = states[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt()];
		bool flag = false;
		try
		{
			AmdRestoreDebt.Before(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt(), null, new int[2] { 1, 1 });
		}
		catch (IOException)
		{
			flag = true;
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJm(), flag && states[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt()] == array && nativeWrites == 3);
		AmdRestoreDebt.ResetForTest();
		AmdRestoreDebt.PathOverride = Path.Combine(_folder, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJN());
		File.WriteAllText(AmdRestoreDebt.PathOverride, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJn());
		AmdRestoreDebt.Identity = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJJ();
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJO(), !AmdRestoreDebt.Recover() && File.ReadAllText(AmdRestoreDebt.PathOverride) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJn());
		AmdIoSession.IsOwner = false;
	}
}
