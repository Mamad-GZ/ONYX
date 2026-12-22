using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class PawnIoSuite : IRgbSelftestSuite
{
	private const string XferName = "69 6F 63 74 6C 5F 73 6D 62 75 73 5F 78 66 65 72 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ";

	private const string PortSelName = "69 6F 63 74 6C 5F 70 69 69 78 34 5F 70 6F 72 74 5F 73 65 6C 00 00 00 00 00 00 00 00 00 00 00 00 ";

	public string Name => "pawnio";

	public int Order => 20;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		IoctlCodes(t);
		OpenSequence(t);
		OpenFailures(t);
		PositiveControl(t);
		SleepMode(t);
		ShaPins(t);
		TransferVectors(t);
		BlockVectors(t);
		Residue(t);
		StatusTable(t);
		DenyRecheck(t);
		Shapes(t);
		Piix4Ports(t);
		ThroughGuardedSmbus(t);
		MutexClass(t);
		TimerScope(t);
	}

	private static string Z(int n)
	{
		return string.Join(" ", Enumerable.Repeat("00", n));
	}

	private static string Sha(byte[] b)
	{
		return Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
	}

	private static byte[]? Image(SimPawnIoDevice sim, string name)
	{
		if (!(name == "SmbusI801.bin"))
		{
			if (!(name == "SmbusPIIX4.bin"))
			{
				return null;
			}
			return sim.Piix4Image;
		}
		return sim.I801Image;
	}

	private static Dictionary<string, string> Pins(SimPawnIoDevice sim)
	{
		return new Dictionary<string, string>
		{
			["SmbusI801.bin"] = Sha(sim.I801Image),
			["SmbusPIIX4.bin"] = Sha(sim.Piix4Image)
		};
	}

	private static PawnIoSmbusBackend Backend(SimPawnIoDevice sim)
	{
		return new PawnIoSmbusBackend(sim, (string n) => Image(sim, n), Pins(sim));
	}

	private static (SimPawnIoDevice Sim, PawnIoSmbusBackend Be, SmbusOpenResult Open) Opened(SimChipset chip, RgbTrace? trace = null)
	{
		SimPawnIoDevice simPawnIoDevice = new SimPawnIoDevice(trace, chip);
		simPawnIoDevice.AddDevice(88).Regs[67] = 26;
		PawnIoSmbusBackend pawnIoSmbusBackend = Backend(simPawnIoDevice);
		SmbusOpenResult item = pawnIoSmbusBackend.Open();
		return (Sim: simPawnIoDevice, Be: pawnIoSmbusBackend, Open: item);
	}

	private static SimPawnCall? PositiveControlCall(SimPawnIoDevice sim)
	{
		return sim.Calls.FirstOrDefault((SimPawnCall c) => c.Kind == "exec" && c.Input.Length == 56);
	}

	private static void IoctlCodes(RgbTest t)
	{
		t.Eq("v1/ioctl-load-code", 2712805508u, PawnIoCells.CtlCode(41394u, 2081u, 0u, 0u));
		t.Eq("v1/ioctl-exec-code", 2712805636u, PawnIoCells.CtlCode(41394u, 2113u, 0u, 0u));
		t.Eq("v1/load-const-matches", PawnIoCells.CtlCode(41394u, 2081u, 0u, 0u), 2712805508u);
		t.Eq("v1/exec-const-matches", PawnIoCells.CtlCode(41394u, 2113u, 0u, 0u), 2712805636u);
		(SimPawnIoDevice Sim, PawnIoSmbusBackend Be, SmbusOpenResult Open) tuple = Opened(SimChipset.Intel);
		SimPawnIoDevice item = tuple.Sim;
		SmbusOpenResult item2 = tuple.Open;
		SimPawnCall simPawnCall = item.Calls.First((SimPawnCall c) => c.Kind == "load");
		t.Check("v1/intel-open-ok", item2.Status == SmbusOpenStatus.Ok, item2.Detail);
		t.Check("v1/load-input-is-module-bytes", simPawnCall.Input.AsSpan().SequenceEqual(item.I801Image) && simPawnCall.Status == 0);
		(SimPawnIoDevice Sim, PawnIoSmbusBackend Be, SmbusOpenResult Open) tuple2 = Opened(SimChipset.Amd);
		SimPawnIoDevice item3 = tuple2.Sim;
		PawnIoSmbusBackend item4 = tuple2.Be;
		SmbusOpenResult item5 = tuple2.Open;
		SimPawnCall[] array = item3.Calls.Where((SimPawnCall c) => c.Kind == "load").ToArray();
		t.Check("v1/amd-i801-load-not-supported", array.Length == 2 && array[0].Status == -1073741637, string.Join(",", array.Select((SimPawnCall l) => PawnIoCells.Describe(l.Status))));
		t.Check("v1/amd-then-piix4-loaded", item5.Status == SmbusOpenStatus.Ok && item4.IsPiix4 && array[1].Input.AsSpan().SequenceEqual(item3.Piix4Image), item5.Detail);
		t.Eq("v1/not-supported-means-no-controller", PawnIoLoadOutcome.NoController, PawnIoCells.ClassifyLoad(-1073741637));
		t.Eq("v1/not-implemented-means-no-controller", PawnIoLoadOutcome.NoController, PawnIoCells.ClassifyLoad(-1073741822));
		t.Eq("v1/unsigned-module-is-failure", PawnIoLoadOutcome.Failed, PawnIoCells.ClassifyLoad(-1073740760));
		t.Eq("v1/load-success", PawnIoLoadOutcome.Loaded, PawnIoCells.ClassifyLoad(0));
	}

	private static void OpenSequence(RgbTest t)
	{
		RgbLog.ResetLatchesForTest();
		RgbSelftestRunner.Capture.Clear();
		var (simPawnIoDevice, pawnIoSmbusBackend, smbusOpenResult) = Opened(SimChipset.Intel);
		t.Eq("open/intel-sequence", "open,load,exec ioctl_identity,exec ioctl_smbus_xfer,exec ioctl_set_sleep_mode,exec ioctl_write_protection", string.Join(",", simPawnIoDevice.Labels()));
		t.Eq("open/log-one-line", 1, RgbSelftestRunner.Capture.Count("smbus: pawnio open"));
		t.Check("open/intel-detail", smbusOpenResult.Detail.Contains("module i801", StringComparison.Ordinal) && smbusOpenResult.Detail.Contains("controller 8086:7F23", StringComparison.Ordinal), smbusOpenResult.Detail);
		t.Eq("open/no-port-sel-no-clock", 0, simPawnIoDevice.PortSelArgs.Count + simPawnIoDevice.ClockChangeAttempts);
		t.Eq("open/write-protection-logged", 1, pawnIoSmbusBackend.WriteProtection);
		t.Eq("open/installed-version", "2.2.0.0", pawnIoSmbusBackend.InstalledVersion);
		int count = simPawnIoDevice.Calls.Count;
		SmbusOpenResult smbusOpenResult2 = pawnIoSmbusBackend.Open();
		t.Check("open/cached-never-retried", smbusOpenResult2 == smbusOpenResult && simPawnIoDevice.Calls.Count == count);
		SimPawnCall simPawnCall = simPawnIoDevice.LastExec("ioctl_identity");
		t.Hex("v2/identity-input", "69 6F 63 74 6C 5F 69 64 65 6E 74 69 74 79 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00", simPawnCall.Input);
		t.Eq("v2/identity-out-cells", 24, simPawnCall.OutBytes);
		(ushort, ushort, ushort, ushort) tuple2 = PawnIoCells.DecodePciIds(9867123190673932422uL);
		t.Eq("v2/vendor", (ushort)32902, tuple2.Item1);
		t.Eq("v2/device", (ushort)32547, tuple2.Item2);
		t.Eq("v2/subvendor", (ushort)4163, tuple2.Item3);
		t.Eq("v2/subdevice", (ushort)35055, tuple2.Item4);
		t.Eq("v2/ascii-i801", "i801", PawnIoCells.DecodeAscii(825243753uL));
		t.Eq("v2/ascii-piix4", "PIIX4", PawnIoCells.DecodeAscii(224819497296uL));
		t.Eq("v2/pack-ascii-roundtrip", 224819497296uL, PawnIoCells.PackAscii("PIIX4"));
		t.Eq("v2/controller-id", "8086:7F23", pawnIoSmbusBackend.ControllerId);
		t.Eq("v2/allowlist-size", 12, PawnIoCells.DramControllerCount);
		t.Check("v2/allowlist-edges", PawnIoCells.IsDramController(32902, 32547) && PawnIoCells.IsDramController(4130, 30987) && !PawnIoCells.IsDramController(32902, 32548) && !PawnIoCells.IsDramController(4130, 30988));
		SimPawnCall simPawnCall2 = simPawnIoDevice.LastExec("ioctl_set_sleep_mode");
		t.Hex("v3/sleep-input", "69 6F 63 74 6C 5F 73 65 74 5F 73 6C 65 65 70 5F 6D 6F 64 65 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 00", simPawnCall2.Input);
		t.Check("v3/no-output-buffer", simPawnCall2.OutBytes == 0 && simPawnCall2.Status == 0);
		t.Check("v3/mode-2-set", simPawnIoDevice.SleepMode == 2 && pawnIoSmbusBackend.SleepMode == 2);
		var (simPawnIoDevice2, pawnIoSmbusBackend2, smbusOpenResult3) = Opened(SimChipset.Amd);
		t.Eq("open/amd-sequence", "open,load,close,open,load,exec ioctl_identity,exec ioctl_smbus_xfer,exec ioctl_set_sleep_mode", string.Join(",", simPawnIoDevice2.Labels()));
		t.Check("open/amd-detail", smbusOpenResult3.Status == SmbusOpenStatus.Ok && pawnIoSmbusBackend2.ControllerId == "1022:790B" && pawnIoSmbusBackend2.WriteProtection == -1, smbusOpenResult3.Detail);
		t.Eq("open/amd-no-port-sel", 0, simPawnIoDevice2.PortSelArgs.Count);
	}

	private static void OpenFailures(RgbTest t)
	{
		SimPawnIoDevice simPawnIoDevice = new SimPawnIoDevice
		{
			Installed = null
		};
		SmbusOpenResult smbusOpenResult = Backend(simPawnIoDevice).Open();
		t.Check("open/not-installed", smbusOpenResult.Status == SmbusOpenStatus.Unavailable && simPawnIoDevice.OpenCount == 0, smbusOpenResult.Detail);
		SimPawnIoDevice simPawnIoDevice2 = new SimPawnIoDevice
		{
			Installed = "   "
		};
		t.Check("open/blank-version-not-installed", Backend(simPawnIoDevice2).Open().Status == SmbusOpenStatus.Unavailable && simPawnIoDevice2.OpenCount == 0);
		SimPawnIoDevice simPawnIoDevice3 = new SimPawnIoDevice
		{
			OpenResult = PawnIoOpenResult.AccessDenied
		};
		SmbusOpenResult smbusOpenResult2 = Backend(simPawnIoDevice3).Open();
		t.Check("open/device-denied", smbusOpenResult2.Status == SmbusOpenStatus.Unavailable && simPawnIoDevice3.LoadCount == 0 && smbusOpenResult2.Detail.Contains("AccessDenied", StringComparison.Ordinal), smbusOpenResult2.Detail);
		SimPawnIoDevice simPawnIoDevice4 = new SimPawnIoDevice
		{
			LoadStatusOverride = -1073740760
		};
		SmbusOpenResult smbusOpenResult3 = Backend(simPawnIoDevice4).Open();
		t.Check("open/unsigned-module-no-second-try", smbusOpenResult3.Status == SmbusOpenStatus.Unavailable && simPawnIoDevice4.LoadCount == 1 && !simPawnIoDevice4.IsOpen, smbusOpenResult3.Detail);
		SimPawnIoDevice simPawnIoDevice5 = new SimPawnIoDevice(null, SimChipset.None);
		SmbusOpenResult smbusOpenResult4 = Backend(simPawnIoDevice5).Open();
		t.Check("open/no-controller", smbusOpenResult4.Status == SmbusOpenStatus.Unavailable && simPawnIoDevice5.LoadCount == 2 && !simPawnIoDevice5.IsOpen && smbusOpenResult4.Detail.Contains("no supported smbus controller", StringComparison.Ordinal), smbusOpenResult4.Detail);
		SimPawnIoDevice simPawnIoDevice6 = new SimPawnIoDevice
		{
			IdentityPci = 305430662uL
		};
		SmbusOpenResult smbusOpenResult5 = Backend(simPawnIoDevice6).Open();
		t.Check("open/controller-not-allowlisted", smbusOpenResult5.Status == SmbusOpenStatus.Unavailable && !simPawnIoDevice6.IsOpen && smbusOpenResult5.Detail.Contains("8086:1234", StringComparison.Ordinal), smbusOpenResult5.Detail);
		t.Check("open/not-allowlisted-stops-before-control", (object)PositiveControlCall(simPawnIoDevice6) == null && simPawnIoDevice6.SleepMode == 0);
		SimPawnIoDevice simPawnIoDevice7 = new SimPawnIoDevice
		{
			IdentityAscii = "PIIX4"
		};
		SmbusOpenResult smbusOpenResult6 = Backend(simPawnIoDevice7).Open();
		t.Check("open/identity-wrong-module", smbusOpenResult6.Status == SmbusOpenStatus.ProgrammingError && !simPawnIoDevice7.IsOpen, smbusOpenResult6.Detail);
		SimPawnIoDevice simPawnIoDevice8 = new SimPawnIoDevice();
		simPawnIoDevice8.ForceStatus["ioctl_identity"] = -1073741772;
		t.Eq("open/identity-missing-is-programming", SmbusOpenStatus.ProgrammingError, Backend(simPawnIoDevice8).Open().Status);
		SimPawnIoDevice simPawnIoDevice9 = new SimPawnIoDevice();
		simPawnIoDevice9.ForceStatus["ioctl_identity"] = -1073741435;
		t.Eq("open/identity-device-error-unavailable", SmbusOpenStatus.Unavailable, Backend(simPawnIoDevice9).Open().Status);
		SimPawnIoDevice simPawnIoDevice10 = new SimPawnIoDevice(null, SimChipset.Amd)
		{
			IdentityBase = 2848uL
		};
		SmbusOpenResult smbusOpenResult7 = Backend(simPawnIoDevice10).Open();
		t.Check("open/piix4-aux-base-refused", smbusOpenResult7.Status == SmbusOpenStatus.Unavailable && !simPawnIoDevice10.IsOpen, smbusOpenResult7.Detail);
		SimPawnIoDevice simPawnIoDevice11 = new SimPawnIoDevice
		{
			OpenResult = PawnIoOpenResult.NotFound
		};
		PawnIoSmbusBackend pawnIoSmbusBackend = Backend(simPawnIoDevice11);
		pawnIoSmbusBackend.Open();
		int openCount = simPawnIoDevice11.OpenCount;
		pawnIoSmbusBackend.Open();
		pawnIoSmbusBackend.Open();
		t.Check("open/failure-never-retried", simPawnIoDevice11.OpenCount == openCount && openCount == 1);
	}

	private static void PositiveControl(RgbTest t)
	{
		(SimPawnIoDevice Sim, PawnIoSmbusBackend Be, SmbusOpenResult Open) tuple = Opened(SimChipset.Intel);
		SimPawnIoDevice item = tuple.Sim;
		SmbusOpenResult item2 = tuple.Open;
		SimPawnCall simPawnCall = PositiveControlCall(item);
		t.Check("v13/control-issued", (object)simPawnCall != null && simPawnCall.Function == "ioctl_smbus_xfer");
		if ((object)simPawnCall != null)
		{
			t.Hex("v13/control-input", "69 6F 63 74 6C 5F 73 6D 62 75 73 5F 78 66 65 72 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00  00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00", simPawnCall.Input);
			t.Check("v13/control-buffer-too-small-passes", simPawnCall.Status == -1073741789 && simPawnCall.OutBytes == 40 && item2.Status == SmbusOpenStatus.Ok);
		}
		SimPawnIoDevice simPawnIoDevice = new SimPawnIoDevice();
		simPawnIoDevice.AddDevice(88).Regs[67] = 26;
		PawnIoSmbusBackend pawnIoSmbusBackend = Backend(simPawnIoDevice);
		pawnIoSmbusBackend.XferFunctionName = "ioctl_smbus_xfr";
		SmbusOpenResult smbusOpenResult = pawnIoSmbusBackend.Open();
		SimPawnCall simPawnCall2 = simPawnIoDevice.LastExec("ioctl_smbus_xfr");
		t.Check("v13/misspelled-name-not-found", (object)simPawnCall2 != null && simPawnCall2.Status == -1073741772);
		t.Check("v13/misspelled-is-programming-error", smbusOpenResult.Status == SmbusOpenStatus.ProgrammingError && !simPawnIoDevice.IsOpen && simPawnIoDevice.SleepMode == 0, smbusOpenResult.Detail);
		int nativeCalls = simPawnIoDevice.NativeCalls;
		byte[] array = new byte[1];
		t.Check("v13/closed-after-failure", pawnIoSmbusBackend.Xfer(88, SmbusOp.ReadByteData(67), array, out var readLen) == TxResult.TransportClosed && simPawnIoDevice.NativeCalls == nativeCalls);
		SimPawnIoDevice simPawnIoDevice2 = new SimPawnIoDevice();
		simPawnIoDevice2.ForceStatus["ioctl_smbus_xfer"] = 0;
		t.Eq("v13/success-is-programming-error", SmbusOpenStatus.ProgrammingError, Backend(simPawnIoDevice2).Open().Status);
		SimPawnIoDevice simPawnIoDevice3 = new SimPawnIoDevice();
		simPawnIoDevice3.ForceStatus["ioctl_smbus_xfer"] = -1073741811;
		t.Eq("v13/invalid-parameter-is-programming-error", SmbusOpenStatus.ProgrammingError, Backend(simPawnIoDevice3).Open().Status);
		byte[] array2 = new byte[40];
		Array.Fill(array2, (byte)97, 0, 32);
		t.Eq("v13/driver-name-without-nul", -1073741811, item.DispatchRaw(array2, new byte[8], out readLen));
		byte[] array3 = new byte[40];
		Encoding.ASCII.GetBytes("smbus_xfer", array3);
		t.Eq("v13/driver-name-without-prefix", -1073741811, item.DispatchRaw(array3, new byte[8], out readLen));
		t.Check("v13/encoder-refuses-bad-names", !PawnIoCells.TryBuildExecuteInput("smbus_xfer", ReadOnlySpan<ulong>.Empty, out byte[] buffer) && !PawnIoCells.TryBuildExecuteInput("ioctl_" + new string('x', 26), ReadOnlySpan<ulong>.Empty, out buffer) && !PawnIoCells.TryBuildExecuteInput("ioctl_bad name", ReadOnlySpan<ulong>.Empty, out buffer) && PawnIoCells.TryBuildExecuteInput("ioctl_" + new string('x', 25), ReadOnlySpan<ulong>.Empty, out buffer));
		SimPawnIoDevice simPawnIoDevice4 = new SimPawnIoDevice();
		simPawnIoDevice4.Open();
		t.Eq("v13/driver-no-module", -1073741811, simPawnIoDevice4.Execute("ioctl_identity", ReadOnlySpan<ulong>.Empty, new ulong[3], out readLen));
	}

	private static void SleepMode(RgbTest t)
	{
		SimPawnIoDevice simPawnIoDevice = new SimPawnIoDevice();
		simPawnIoDevice.AddDevice(88).Regs[67] = 26;
		simPawnIoDevice.ForceStatus["ioctl_set_sleep_mode"] = -1073741435;
		PawnIoSmbusBackend pawnIoSmbusBackend = Backend(simPawnIoDevice);
		SmbusOpenResult smbusOpenResult = pawnIoSmbusBackend.Open();
		t.Check("sleep/failure-fatal", smbusOpenResult.Status == SmbusOpenStatus.Unavailable && !simPawnIoDevice.IsOpen && smbusOpenResult.Detail.Contains("sleep mode 2 refused", StringComparison.Ordinal), smbusOpenResult.Detail);
		int nativeCalls = simPawnIoDevice.NativeCalls;
		int openCount = simPawnIoDevice.OpenCount;
		byte[] array = new byte[1];
		t.Check("sleep/no-traffic-after", pawnIoSmbusBackend.Xfer(88, SmbusOp.ReadByteData(67), array, out var _) == TxResult.TransportClosed && simPawnIoDevice.NativeCalls == nativeCalls);
		t.Check("sleep/never-reopened", pawnIoSmbusBackend.Open().Status == SmbusOpenStatus.Unavailable && simPawnIoDevice.OpenCount == openCount);
		SimPawnIoDevice simPawnIoDevice2 = new SimPawnIoDevice();
		simPawnIoDevice2.ForceStatus["ioctl_set_sleep_mode"] = -1073741772;
		t.Eq("sleep/missing-function-fatal", SmbusOpenStatus.Unavailable, Backend(simPawnIoDevice2).Open().Status);
	}

	private static void ShaPins(RgbTest t)
	{
		t.Eq("sha/pin-i801", "a0f7d066e7efda28c0e754c1f52dbd8dc280d388ba8575b514a80cb67490530c", "a0f7d066e7efda28c0e754c1f52dbd8dc280d388ba8575b514a80cb67490530c");
		t.Eq("sha/pin-piix4", "91f9b4b1c39e3d399ce48477a89d8f6bd3e58a2241064a4daec3a1513dff56e5", "91f9b4b1c39e3d399ce48477a89d8f6bd3e58a2241064a4daec3a1513dff56e5");
		RgbLog.ResetLatchesForTest();
		RgbSelftestRunner.Capture.Clear();
		SimPawnIoDevice sim = new SimPawnIoDevice();
		Dictionary<string, string> dictionary = Pins(sim);
		dictionary["SmbusI801.bin"] = "a0f7d066e7efda28c0e754c1f52dbd8dc280d388ba8575b514a80cb67490530c";
		PawnIoSmbusBackend pawnIoSmbusBackend = new PawnIoSmbusBackend(sim, (string n) => Image(sim, n), dictionary);
		SmbusOpenResult smbusOpenResult = pawnIoSmbusBackend.Open();
		t.Check("sha/mismatch-refused", smbusOpenResult.Status == SmbusOpenStatus.Unavailable && smbusOpenResult.Detail.Contains("module hash mismatch SmbusI801.bin", StringComparison.Ordinal), smbusOpenResult.Detail);
		t.Check("sha/mismatch-zero-device-calls", sim.OpenCount == 0 && sim.NativeCalls == 0);
		pawnIoSmbusBackend.Open();
		t.Check("sha/mismatch-logged-once", RgbSelftestRunner.Capture.Count("module hash mismatch") == 1 && sim.OpenCount == 0);
		SimPawnIoDevice miss = new SimPawnIoDevice(null, SimChipset.Amd);
		SmbusOpenResult smbusOpenResult2 = new PawnIoSmbusBackend(miss, (string n) => (!(n == "SmbusPIIX4.bin")) ? Image(miss, n) : null, Pins(miss)).Open();
		t.Check("sha/missing-refused", smbusOpenResult2.Status == SmbusOpenStatus.Unavailable && miss.OpenCount == 0 && smbusOpenResult2.Detail.Contains("module resource missing SmbusPIIX4.bin", StringComparison.Ordinal), smbusOpenResult2.Detail);
		SimPawnIoDevice prod = new SimPawnIoDevice();
		SmbusOpenResult smbusOpenResult3 = new PawnIoSmbusBackend(prod, (string n) => Image(prod, n), SmbusDimmGen.Ddr4).Open();
		t.Check("sha/production-ctor-pins-real-hashes", smbusOpenResult3.Status == SmbusOpenStatus.Unavailable && prod.OpenCount == 0, smbusOpenResult3.Detail);
		SimPawnIoDevice sim2 = new SimPawnIoDevice();
		t.Eq("sha/matching-pin-opens", SmbusOpenStatus.Ok, Backend(sim2).Open().Status);
		t.Check("sha/embedded-unknown-names-null", PawnIoSmbusBackend.EmbeddedModule("SmbusNCT6793.bin") == null && PawnIoSmbusBackend.EmbeddedModule("../SmbusI801.bin") == null && PawnIoSmbusBackend.EmbeddedModule("") == null);
		byte[] array = PawnIoSmbusBackend.EmbeddedModule("SmbusI801.bin");
		byte[] array2 = PawnIoSmbusBackend.EmbeddedModule("SmbusPIIX4.bin");
		t.Check("sha/embedded-absent-or-pinned", (array == null || Sha(array) == "a0f7d066e7efda28c0e754c1f52dbd8dc280d388ba8575b514a80cb67490530c") && (array2 == null || Sha(array2) == "91f9b4b1c39e3d399ce48477a89d8f6bd3e58a2241064a4daec3a1513dff56e5"));
	}

	private static void TransferVectors(RgbTest t)
	{
		(SimPawnIoDevice Sim, PawnIoSmbusBackend Be, SmbusOpenResult Open) tuple = Opened(SimChipset.Intel);
		SimPawnIoDevice item = tuple.Sim;
		PawnIoSmbusBackend item2 = tuple.Be;
		SimPawnSmbusDevice simPawnSmbusDevice = item.Devices[88];
		byte[] array = new byte[1];
		TxResult txResult = item2.Xfer(88, SmbusOp.ReadByteData(67), array, out var readLen);
		t.Check("v5/read-ok", txResult == TxResult.Ok && array[0] == 26 && readLen == 1, txResult.ToString() + " " + array[0].ToString("X2"));
		SimPawnCall simPawnCall = item.LastExec("ioctl_smbus_xfer");
		t.Hex("v5/read-input", "69 6F 63 74 6C 5F 73 6D 62 75 73 5F 78 66 65 72 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 58 00 00 00 00 00 00 00  01 00 00 00 00 00 00 00 43 00 00 00 00 00 00 00  02 00 00 00 00 00 00 00 " + Z(40), simPawnCall.Input);
		t.Eq("v5/out-cells-5", 40, simPawnCall.OutBytes);
		TxResult txResult2 = item2.Xfer(89, SmbusOp.ReadByteData(67), array, out var readLen2);
		t.Check("v5/empty-address-nack", txResult2 == TxResult.Nack && readLen2 == 0 && item.LastExec("ioctl_smbus_xfer").Status == -1073741810 && item2.LastNtStatus == -1073741810);
		TxResult txResult3 = item2.Xfer(88, SmbusOp.WriteByteData(16, 1), Span<byte>.Empty, out var readLen3);
		t.Check("v6/write-ok", txResult3 == TxResult.Ok && readLen3 == 0);
		t.Hex("v6/write-byte-input", "69 6F 63 74 6C 5F 73 6D 62 75 73 5F 78 66 65 72 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 58 00 00 00 00 00 00 00  00 00 00 00 00 00 00 00 10 00 00 00 00 00 00 00  02 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 " + Z(32), item.LastExec("ioctl_smbus_xfer").Input);
		item2.Xfer(88, SmbusOp.WriteWordData(16, 48879), Span<byte>.Empty, out var readLen4);
		t.Hex("v7/write-word-input", "69 6F 63 74 6C 5F 73 6D 62 75 73 5F 78 66 65 72 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 58 00 00 00 00 00 00 00  00 00 00 00 00 00 00 00 10 00 00 00 00 00 00 00  03 00 00 00 00 00 00 00 EF BE 00 00 00 00 00 00 " + Z(32), item.LastExec("ioctl_smbus_xfer").Input);
		item2.Xfer(88, SmbusOp.WriteBlockData(49, new byte[3] { 170, 187, 204 }), Span<byte>.Empty, out readLen4);
		SimPawnCall simPawnCall2 = item.LastExec("ioctl_smbus_xfer");
		t.Hex("v8/block-write-input", "69 6F 63 74 6C 5F 73 6D 62 75 73 5F 78 66 65 72 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 58 00 00 00 00 00 00 00  00 00 00 00 00 00 00 00 31 00 00 00 00 00 00 00  05 00 00 00 00 00 00 00 03 AA BB CC 00 00 00 00  00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00  00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00", simPawnCall2.Input);
		t.Eq("v8/nine-in-cells", 104, simPawnCall2.Input.Length);
		t.Eq("v6-v8/device-saw-writes", "b 10 01|w 10 BEEF|k 31 AA BB CC", string.Join("|", simPawnSmbusDevice.Writes));
	}

	private static void BlockVectors(RgbTest t)
	{
		SmbusOp op = new SmbusOp(Write: false, SmbusProtocol.BlockData, 0, null, 4);
		ulong[] array = new ulong[5] { 292915646724uL, 0uL, 0uL, 0uL, 0uL };
		ulong[] array2 = new ulong[5] { 4uL, 1144201745uL, 0uL, 0uL, 0uL };
		byte[] array3 = new byte[4];
		TxResult txResult = PawnIoCells.DecodeRead(in op, piix4: true, array, array3, out var readLen);
		t.Check("v9/piix4-decode", txResult == TxResult.Ok && readLen == 4, txResult.ToString());
		t.Hex("v9/piix4-bytes", "11 22 33 44", array3);
		array3 = new byte[4];
		TxResult txResult2 = PawnIoCells.DecodeRead(in op, piix4: false, array2, array3, out var readLen2);
		t.Check("v9/i801-decode", txResult2 == TxResult.Ok && readLen2 == 4, txResult2.ToString());
		t.Hex("v9/i801-bytes", "11 22 33 44", array3);
		array3 = new byte[4];
		PawnIoCells.DecodeRead(in op, piix4: true, array2, array3, out var readLen3);
		t.Hex("v9/i801-read-as-piix4-is-the-openrgb-bug", "00 00 00 00", array3);
		t.Eq("v9/length-over-request-bus-error", TxResult.BusError, PawnIoCells.DecodeRead(in op, piix4: true, array, new byte[2], out readLen3));
		t.Eq("v9/i801-length-cell-over-32", TxResult.BusError, PawnIoCells.DecodeBlock(piix4: false, new ulong[5] { 4294967300uL, 0uL, 0uL, 0uL, 0uL }, new byte[32], out readLen3));
		(SimChipset, string, string)[] array4 = new (SimChipset, string, string)[2]
		{
			(SimChipset.Amd, "piix4", "04 11 22 33 44 00 00 00 " + Z(32)),
			(SimChipset.Intel, "i801", "04 00 00 00 00 00 00 00 11 22 33 44 00 00 00 00 " + Z(24))
		};
		for (readLen3 = 0; readLen3 < array4.Length; readLen3++)
		{
			var (chip, text, expectedHex) = array4[readLen3];
			var (simPawnIoDevice, pawnIoSmbusBackend, _) = Opened(chip);
			simPawnIoDevice.Devices[88].BlockReply = new byte[4] { 17, 34, 51, 68 };
			byte[] array5 = new byte[4];
			TxResult txResult3 = pawnIoSmbusBackend.Xfer(88, in op, array5, out var readLen4);
			t.Check("v9/" + text + "-through-backend", txResult3 == TxResult.Ok && readLen4 == 4 && RgbTest.ToHex(array5) == "11 22 33 44", txResult3.ToString() + " " + RgbTest.ToHex(array5));
			t.Hex("v9/" + text + "-raw-output", expectedHex, simPawnIoDevice.LastExec("ioctl_smbus_xfer").Output);
			simPawnIoDevice.Devices[88].BlockReply = Array.Empty<byte>();
			t.Eq("v9/" + text + "-bad-device-length", TxResult.BusError, pawnIoSmbusBackend.Xfer(88, in op, array5, out var _));
		}
		SmbusOp op2 = new SmbusOp(Write: false, SmbusProtocol.I2cBlockData, 0, null, 4);
		ulong[] array6 = new ulong[9];
		bool ok = PawnIoCells.TryPackXfer(88, in op2, array6);
		PawnIoCells.TryBuildExecuteInput("ioctl_smbus_xfer", array6, out byte[] buffer);
		t.Check("v10/packs", ok);
		t.Hex("v10/i2c-block-read-input", "69 6F 63 74 6C 5F 73 6D 62 75 73 5F 78 66 65 72 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 58 00 00 00 00 00 00 00  01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00  08 00 00 00 00 00 00 00 04 00 00 00 00 00 00 00 " + Z(32), buffer);
		(SimPawnIoDevice Sim, PawnIoSmbusBackend Be, SmbusOpenResult Open) tuple3 = Opened(SimChipset.Intel);
		SimPawnIoDevice item = tuple3.Sim;
		PawnIoSmbusBackend item2 = tuple3.Be;
		int nativeCalls = item.NativeCalls;
		t.Check("v10/backend-denies-protocol-8", item2.Xfer(88, in op2, new byte[4], out readLen3) == TxResult.Denied && item.NativeCalls == nativeCalls);
		t.Eq("v10/i2c-decode-on-piix4-refused", TxResult.ProgrammingError, PawnIoCells.DecodeRead(in op2, piix4: true, array2, new byte[4], out readLen3));
	}

	private static void Residue(RgbTest t)
	{
		(SimPawnIoDevice Sim, PawnIoSmbusBackend Be, SmbusOpenResult Open) tuple = Opened(SimChipset.Intel);
		SimPawnIoDevice item = tuple.Sim;
		PawnIoSmbusBackend item2 = tuple.Be;
		byte[] array = new byte[1];
		item2.Xfer(88, SmbusOp.ReadByteData(67), array, out var readLen);
		byte[] output = item.LastExec("ioctl_smbus_xfer").Output;
		t.Hex("v14/residue-output", "1A 00 00 00 00 00 00 00 62 75 73 5F 78 66 65 72 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 58 00 00 00 00 00 00 00", output);
		t.Eq("v14/out1-is-name-bytes", 8243107360155071842uL, BinaryPrimitives.ReadUInt64LittleEndian(output.AsSpan(8, 8)));
		t.Eq("v14/out4-is-address", 88uL, BinaryPrimitives.ReadUInt64LittleEndian(output.AsSpan(32, 8)));
		item.DirtyValueCell = true;
		item.Devices[88].Regs[68] = 18;
		array[0] = 0;
		t.Check("v14/byte-read-masked", item2.Xfer(88, SmbusOp.ReadByteData(67), array, out readLen) == TxResult.Ok && array[0] == 26, array[0].ToString("X2"));
		byte[] array2 = new byte[2];
		t.Check("v14/word-read-masked", item2.Xfer(88, SmbusOp.ReadWordData(67), array2, out var readLen2) == TxResult.Ok && readLen2 == 2 && array2[0] == 26 && array2[1] == 18, RgbTest.ToHex(array2));
	}

	private static void StatusTable(RgbTest t)
	{
		(int, TxResult, string)[] array = new (int, TxResult, string)[14]
		{
			(0, TxResult.Ok, "success"),
			(-1073741810, TxResult.Nack, "no-such-device-nack"),
			(-1073741643, TxResult.Timeout, "io-timeout"),
			(-2147483631, TxResult.Busy, "device-busy-not-success"),
			(-1073741435, TxResult.BusError, "io-device-error"),
			(-1073741267, TxResult.BusError, "lost-arbitration"),
			(-1073741434, TxResult.BusError, "device-protocol-error"),
			(-1073741772, TxResult.ProgrammingError, "function-not-found"),
			(-1073741811, TxResult.ProgrammingError, "bad-name-or-no-module"),
			(-1073741789, TxResult.ProgrammingError, "buffer-too-small"),
			(-1073741637, TxResult.ProgrammingError, "not-supported"),
			(-1073741816, TxResult.ProgrammingError, "invalid-handle"),
			(-1073741823, TxResult.BusError, "unlisted-is-bus-error"),
			(-1073741822, TxResult.BusError, "not-implemented-on-xfer")
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (status, expected, text) = array[i];
			t.Eq("ntstatus/" + text, expected, PawnIoCells.ClassifyXfer(status));
		}
		t.Check("ntstatus/busy-fails-nt-success", !PawnIoCells.NtSuccess(-2147483631) && PawnIoCells.NtSuccess(0));
		t.Eq("ntstatus/describe-nack", "0xC000000E NO_SUCH_DEVICE (win32 2)", PawnIoCells.Describe(-1073741810));
		t.Eq("ntstatus/describe-not-found-collides-win32-2", "0xC0000034 OBJECT_NAME_NOT_FOUND (win32 2)", PawnIoCells.Describe(-1073741772));
		(SimPawnIoDevice Sim, PawnIoSmbusBackend Be, SmbusOpenResult Open) tuple2 = Opened(SimChipset.Intel);
		SimPawnIoDevice item = tuple2.Sim;
		PawnIoSmbusBackend item2 = tuple2.Be;
		(int, TxResult, string)[] array2 = new (int, TxResult, string)[3]
		{
			(-1073741643, TxResult.Timeout, "timeout"),
			(-2147483631, TxResult.Busy, "busy"),
			(-1073741435, TxResult.BusError, "bus-error")
		};
		for (int i = 0; i < array2.Length; i++)
		{
			var (item3, txResult, text2) = array2[i];
			item.XferStatus.Enqueue(item3);
			byte[] array3 = new byte[1] { 238 };
			TxResult txResult2 = item2.Xfer(88, SmbusOp.ReadByteData(67), array3, out var readLen);
			t.Check("xfer/" + text2 + "-output-ignored", txResult2 == txResult && readLen == 0 && array3[0] == 238, txResult2.ToString() + " " + array3[0].ToString("X2"));
		}
	}

	private static void DenyRecheck(RgbTest t)
	{
		(SimPawnIoDevice Sim, PawnIoSmbusBackend Be, SmbusOpenResult Open) tuple = Opened(SimChipset.Intel);
		SimPawnIoDevice item = tuple.Sim;
		PawnIoSmbusBackend item2 = tuple.Be;
		byte[] array = new byte[9] { 80, 54, 24, 72, 87, 48, 31, 79, 64 };
		int i;
		for (i = 0; i < array.Length; i++)
		{
			byte addr = array[i];
			item.AddDevice(addr);
		}
		int nativeCalls = item.NativeCalls;
		byte[] array2 = new byte[1];
		t.Check("deny/control-58-reaches-module", item2.Xfer(88, SmbusOp.ReadByteData(67), array2, out i) == TxResult.Ok && item.NativeCalls == nativeCalls + 1);
		array = new byte[4] { 80, 54, 24, 72 };
		for (i = 0; i < array.Length; i++)
		{
			byte addr2 = array[i];
			Denied(t, item, item2, "deny/" + addr2.ToString("X2") + "-read", addr2, SmbusOp.ReadByteData(0));
			Denied(t, item, item2, "deny/" + addr2.ToString("X2") + "-write", addr2, SmbusOp.WriteByteData(0, byte.MaxValue));
			Denied(t, item, item2, "deny/" + addr2.ToString("X2") + "-word-write", addr2, SmbusOp.WriteWordData(0, 0));
		}
		Denied(t, item, item2, "deny/57-block-write", 87, SmbusOp.WriteBlockData(0, new byte[1] { 1 }));
		Denied(t, item, item2, "deny/30-read", 48, SmbusOp.ReadByteData(0));
		Denied(t, item, item2, "deny/1F-read", 31, SmbusOp.ReadByteData(67));
		Denied(t, item, item2, "deny/4F-read", 79, SmbusOp.ReadWordData(0));
		Denied(t, item, item2, "deny/40-not-allowlisted", 64, SmbusOp.ReadByteData(0));
		Denied(t, item, item2, "deny/80-beyond-7-bit", 128, SmbusOp.ReadByteData(0));
		Denied(t, item, item2, "deny/B0-shifted-58", 176, SmbusOp.ReadByteData(67));
		Denied(t, item, item2, "deny/proto-0-quick-write", 88, new SmbusOp(Write: true, SmbusProtocol.Quick, 0, null, 0));
		Denied(t, item, item2, "deny/proto-0-quick-read", 88, new SmbusOp(Write: false, SmbusProtocol.Quick, 0, null, 0));
		Denied(t, item, item2, "deny/proto-1-byte", 88, new SmbusOp(Write: false, SmbusProtocol.Byte, 0, null, 1));
		Denied(t, item, item2, "deny/proto-4-proc-call", 88, new SmbusOp(Write: true, SmbusProtocol.ProcCall, 0, new byte[2] { 1, 2 }, 2));
		Denied(t, item, item2, "deny/proto-6-i2c-broken", 88, new SmbusOp(Write: false, SmbusProtocol.I2cBlockBroken, 0, null, 4));
		Denied(t, item, item2, "deny/proto-7-block-proc-call", 88, new SmbusOp(Write: true, SmbusProtocol.BlockProcCall, 0, new byte[1] { 1 }, 1));
		Denied(t, item, item2, "deny/proto-8-i2c-block", 88, new SmbusOp(Write: false, SmbusProtocol.I2cBlockData, 0, null, 4));
		Denied(t, item, item2, "deny/proto-9-unknown", 88, new SmbusOp(Write: false, (SmbusProtocol)9, 0, null, 1));
		t.Eq("deny/nothing-forbidden-reached-module", 0, item.DeniedReached);
		array = new byte[4] { 80, 54, 24, 72 };
		for (i = 0; i < array.Length; i++)
		{
			byte key = array[i];
			SimPawnSmbusDevice simPawnSmbusDevice = item.Devices[key];
			t.Check("deny/device-" + key.ToString("X2") + "-untouched", simPawnSmbusDevice.Reads == 0 && simPawnSmbusDevice.Writes.Count == 0, "reads " + simPawnSmbusDevice.Reads + " writes " + simPawnSmbusDevice.Writes.Count);
		}
		SimPawnIoDevice simPawnIoDevice = new SimPawnIoDevice();
		PawnIoSmbusBackend pawnIoSmbusBackend = Backend(simPawnIoDevice);
		t.Check("deny/before-open-still-denied", pawnIoSmbusBackend.Xfer(80, SmbusOp.WriteByteData(0, byte.MaxValue), Span<byte>.Empty, out i) == TxResult.Denied && simPawnIoDevice.NativeCalls == 0 && simPawnIoDevice.OpenCount == 0);
	}

	private static void Denied(RgbTest t, SimPawnIoDevice sim, PawnIoSmbusBackend be, string row, byte addr, SmbusOp op)
	{
		int nativeCalls = sim.NativeCalls;
		byte[] array = new byte[Math.Max(op.ReadLen, 1)];
		TxResult txResult = be.Xfer(addr, in op, array, out var readLen);
		t.Check(row, txResult == TxResult.Denied && sim.NativeCalls == nativeCalls && readLen == 0, txResult.ToString() + " calls+" + (sim.NativeCalls - nativeCalls));
	}

	private static void Shapes(RgbTest t)
	{
		var (sim, be, _) = Opened(SimChipset.Intel);
		Refused("shape/block-write-33", SmbusOp.WriteBlockData(49, new byte[33]), 0, TxResult.ProgrammingError);
		Refused("shape/block-write-empty", SmbusOp.WriteBlockData(49, Array.Empty<byte>()), 0, TxResult.ProgrammingError);
		Refused("shape/byte-write-two-bytes", new SmbusOp(Write: true, SmbusProtocol.ByteData, 16, new byte[2] { 1, 2 }, 0), 0, TxResult.ProgrammingError);
		Refused("shape/word-read-one-byte-buffer", SmbusOp.ReadWordData(67), 1, TxResult.ProgrammingError);
		Refused("shape/block-read-33", new SmbusOp(Write: false, SmbusProtocol.BlockData, 0, null, 33), 33, TxResult.ProgrammingError);
		SimPawnIoDevice simPawnIoDevice = new SimPawnIoDevice();
		PawnIoSmbusBackend pawnIoSmbusBackend = Backend(simPawnIoDevice);
		t.Check("shape/xfer-before-open-closed", pawnIoSmbusBackend.Xfer(88, SmbusOp.ReadByteData(67), new byte[1], out var readLen) == TxResult.TransportClosed && simPawnIoDevice.NativeCalls == 0);
		be.Dispose();
		int nativeCalls = sim.NativeCalls;
		t.Check("shape/xfer-after-dispose-closed", be.Xfer(88, SmbusOp.ReadByteData(67), new byte[1], out readLen) == TxResult.TransportClosed && sim.NativeCalls == nativeCalls && !sim.IsOpen);
		void Refused(string row, SmbusOp op, int num, TxResult want)
		{
			int nativeCalls2 = sim.NativeCalls;
			TxResult txResult = be.Xfer(88, in op, new byte[num], out var _);
			t.Check(row, txResult == want && sim.NativeCalls == nativeCalls2, txResult.ToString() + " calls+" + (sim.NativeCalls - nativeCalls2));
		}
	}

	private static void Piix4Ports(RgbTest t)
	{
		(SimPawnIoDevice Sim, PawnIoSmbusBackend Be, SmbusOpenResult Open) tuple = Opened(SimChipset.Amd);
		SimPawnIoDevice item = tuple.Sim;
		PawnIoSmbusBackend item2 = tuple.Be;
		TxResult txResult = item2.PortQuery(out var port);
		t.Check("v4/query-ok-port-0", txResult == TxResult.Ok && port == 0);
		t.Hex("v4/port-query-input", "69 6F 63 74 6C 5F 70 69 69 78 34 5F 70 6F 72 74 5F 73 65 6C 00 00 00 00 00 00 00 00 00 00 00 00 FF FF FF FF FF FF FF FF", item.LastExec("ioctl_piix4_port_sel").Input);
		item.Port = 3;
		t.Check("piix4/query-reads-foreign-port", item2.PortQuery(out port) == TxResult.Ok && port == 3);
		t.Check("piix4/select-0", item2.PortSelect(0) == TxResult.Ok && item.Port == 0);
		t.Hex("piix4/select-0-input", "69 6F 63 74 6C 5F 70 69 69 78 34 5F 70 6F 72 74 5F 73 65 6C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00", item.LastExec("ioctl_piix4_port_sel").Input);
		t.Check("piix4/restore-3", item2.PortSelect(3) == TxResult.Ok && item.Port == 3);
		t.Hex("piix4/restore-3-input", "69 6F 63 74 6C 5F 70 69 69 78 34 5F 70 6F 72 74 5F 73 65 6C 00 00 00 00 00 00 00 00 00 00 00 00 03 00 00 00 00 00 00 00", item.LastExec("ioctl_piix4_port_sel").Input);
		int nativeCalls = item.NativeCalls;
		t.Check("piix4/port-1-refused", item2.PortSelect(1) == TxResult.ProgrammingError && !item.AuxSelected);
		t.Check("piix4/minus-1-select-refused", item2.PortSelect(-1) == TxResult.ProgrammingError);
		t.Check("piix4/port-5-refused", item2.PortSelect(5) == TxResult.ProgrammingError);
		t.Eq("piix4/refusals-zero-calls", nativeCalls, item.NativeCalls);
		(SimPawnIoDevice Sim, PawnIoSmbusBackend Be, SmbusOpenResult Open) tuple2 = Opened(SimChipset.Intel);
		SimPawnIoDevice item3 = tuple2.Sim;
		PawnIoSmbusBackend item4 = tuple2.Be;
		int nativeCalls2 = item3.NativeCalls;
		t.Check("piix4/intel-has-no-port", item4.PortQuery(out var _) == TxResult.ProgrammingError && item4.PortSelect(0) == TxResult.ProgrammingError && item3.NativeCalls == nativeCalls2);
	}

	private static void ThroughGuardedSmbus(RgbTest t)
	{
		RgbTrace rgbTrace = new RgbTrace();
		(SimPawnIoDevice Sim, PawnIoSmbusBackend Be, SmbusOpenResult Open) tuple = Opened(SimChipset.Amd, rgbTrace);
		SimPawnIoDevice item = tuple.Sim;
		PawnIoSmbusBackend item2 = tuple.Be;
		item.Port = 2;
		rgbTrace.Clear();
		RgbSelftestRunner.Capture.Trace = rgbTrace;
		try
		{
			FakeSmbusMutex fakeSmbusMutex = new FakeSmbusMutex(rgbTrace);
			GuardedSmbus guardedSmbus = new GuardedSmbus(item2, fakeSmbusMutex, new HoldGate(), new FakeClock(1000000L), SmbusDimmGen.Ddr4);
			TxResult txResult = guardedSmbus.Probe.ReadByteData(88, 67, out var value);
			t.Check("guarded/piix4-probe-value", txResult == TxResult.Ok && value == 26, txResult.ToString() + " " + value.ToString("X2"));
			t.Eq("guarded/piix4-hold-order", "mutex+,pawnio ioctl_piix4_port_sel,pawnio ioctl_piix4_port_sel,pawnio ioctl_smbus_xfer,pawnio ioctl_piix4_port_sel,mutex-", string.Join(",", rgbTrace.Events.Where((string e) => e.StartsWith("mutex", StringComparison.Ordinal) || e.StartsWith("pawnio", StringComparison.Ordinal))));
			t.Eq("guarded/piix4-port-args", "FFFFFFFFFFFFFFFF,0,2", string.Join(",", item.PortSelArgs.Select((ulong x) => x.ToString("X"))));
			t.Eq("guarded/piix4-port-restored", 2, item.Port);
			t.Check("guarded/no-log-inside-hold", !rgbTrace.LogInsideHold());
			int nativeCalls = item.NativeCalls;
			TxResult txResult2 = guardedSmbus.Probe.ReadByteData(80, 0, out var value2);
			t.Check("guarded/spd-denied-no-mutex-no-call", txResult2 == TxResult.Denied && fakeSmbusMutex.AcquireCalls == 1 && item.NativeCalls == nativeCalls);
			RgbTrace rgbTrace2 = new RgbTrace();
			var (simPawnIoDevice, backend, _) = Opened(SimChipset.Intel, rgbTrace2);
			rgbTrace2.Clear();
			new GuardedSmbus(backend, new FakeSmbusMutex(rgbTrace2), new HoldGate(), new FakeClock(1000000L), SmbusDimmGen.Ddr4).Probe.ReadByteData(88, 67, out value2);
			t.Eq("guarded/i801-hold-order", "mutex+,pawnio ioctl_smbus_xfer,mutex-", string.Join(",", rgbTrace2.Events.Where((string e) => e.StartsWith("mutex", StringComparison.Ordinal) || e.StartsWith("pawnio", StringComparison.Ordinal))));
			t.Eq("guarded/i801-no-port-sel", 0, simPawnIoDevice.PortSelArgs.Count);
		}
		finally
		{
			RgbSelftestRunner.Capture.Trace = null;
		}
	}

	private static void MutexClass(RgbTest t)
	{
		t.Eq("mutex/name", "Global\\Access_SMBUS.HTP.Method", "Global\\Access_SMBUS.HTP.Method");
		t.Eq("mutex/create-sddl", "D:(A;;0x001F0001;;;SY)(A;;0x001F0001;;;BA)", "D:(A;;0x001F0001;;;SY)(A;;0x001F0001;;;BA)");
		t.Eq("mutex/open-access-sync-modify", 1048577u, 1048577u);
		t.Eq("mutex/wait-object-0", SmbusMutexWait.Acquired, SmbusMutexWin32.MapWait(0u));
		t.Eq("mutex/wait-abandoned", SmbusMutexWait.Abandoned, SmbusMutexWin32.MapWait(128u));
		t.Eq("mutex/wait-timeout", SmbusMutexWait.Timeout, SmbusMutexWin32.MapWait(258u));
		t.Eq("mutex/wait-failed-unavailable", SmbusMutexWait.Unavailable, SmbusMutexWin32.MapWait(uint.MaxValue));
		t.Eq("mutex/wait-unknown-unavailable", SmbusMutexWait.Unavailable, SmbusMutexWin32.MapWait(5u));
		t.Check("mutex/wait-bounded", ok: true);
	}

	private static void TimerScope(RgbTest t)
	{
		int begins = 0;
		int ends = 0;
		bool beginOk = true;
		TimerRequestLedger timerRequestLedger = new TimerRequestLedger(() =>
		{
			begins++;
			return beginOk;
		}, () =>
		{
			ends++;
		});
		TimerScopeCore timerScopeCore = new TimerScopeCore(timerRequestLedger);
		t.Eq("timer/construct-no-request", 0, begins + ends);
		timerScopeCore.Want(on: false);
		t.Eq("timer/off-when-off-no-call", 0, begins + ends);
		timerScopeCore.Want(on: true);
		timerScopeCore.Want(on: true);
		timerScopeCore.Want(on: true);
		t.Check("timer/edge-once", begins == 1 && timerScopeCore.On);
		TimerScopeCore timerScopeCore2 = new TimerScopeCore(timerRequestLedger);
		timerScopeCore2.Want(on: true);
		t.Check("timer/refcount-shared", begins == 1 && timerRequestLedger.Refs == 2);
		timerScopeCore.Want(on: false);
		t.Check("timer/still-held-by-other", ends == 0 && timerRequestLedger.Refs == 1);
		timerScopeCore2.Want(on: false);
		t.Check("timer/last-release-ends", ends == 1 && timerRequestLedger.Refs == 0);
		timerScopeCore2.Want(on: false);
		t.Eq("timer/extra-release-no-end", 1, ends);
		beginOk = false;
		timerScopeCore.Want(on: true);
		t.Check("timer/begin-failure-not-counted", !timerScopeCore.On && timerRequestLedger.Refs == 0 && begins == 2);
		timerScopeCore.Want(on: false);
		t.Eq("timer/no-unpaired-end", 1, ends);
	}
}
