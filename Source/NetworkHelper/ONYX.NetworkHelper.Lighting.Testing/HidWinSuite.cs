using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class HidWinSuite : IRgbSelftestSuite
{
	internal sealed class BoundedFeatureIo : IHidOverlappedIo, IHidOverlappedFeatureIo
	{
		internal readonly FakeHidIo Inner = new FakeHidIo();

		internal int Error;

		internal Action? OnWait;

		public int LastWin32Error { get; private set; }

		public bool LastNativeCalled { get; private set; }

		public HidIoStart Begin(HidIoKind kind, nint buffer, int length)
		{
			LastNativeCalled = true;
			HidIoStart hidIoStart = Inner.Begin(kind, buffer, length);
			LastWin32Error = hidIoStart switch
			{
				HidIoStart.Failed => Error, 
				HidIoStart.Pending => 997, 
				_ => 0, 
			};
			return hidIoStart;
		}

		public bool Wait(int timeoutMs)
		{
			OnWait?.Invoke();
			return Inner.Wait(timeoutMs);
		}

		public void Cancel()
		{
			Inner.Cancel();
		}

		public bool Result(out int transferred)
		{
			bool flag = Inner.Result(out transferred);
			LastWin32Error = ((!flag) ? Error : 0);
			return flag;
		}

		public bool SetFeature(nint buffer, int length, out int win32Error)
		{
			return Inner.SetFeature(buffer, length, out win32Error);
		}

		public void Close(bool freeMemory)
		{
			Inner.Close(freeMemory);
		}
	}

	private sealed class MetadataBackend : IHidBackend, IDisposable, IHidIdentityMetadataBackend
	{
		public string Product;

		public int Calls;

		public HidCandidate Info { get; set; } = new HidCandidate("selftest-only", 3314, 41216, 1, 65394, 161, 0, 353, 0, "", "");

		public MetadataBackend(string product)
		{
			Product = product;
		}

		public bool TryGetProductString(out string product)
		{
			Calls++;
			product = Product;
			return true;
		}

		public bool Write(ReadOnlySpan<byte> report)
		{
			return false;
		}

		public bool SetFeature(ReadOnlySpan<byte> report)
		{
			return false;
		}

		public int GetFeature(Span<byte> buffer)
		{
			return -1;
		}

		public int Read(Span<byte> buffer, int timeoutMs)
		{
			return -1;
		}

		public void Dispose()
		{
		}
	}

	private sealed class MetadataPolicy(bool allow = true) : HidReportPolicy, IHidIdentityMetadataPolicy
	{
		public override int MaxReportLength => 353;

		public bool AcceptsProductString(in HidCandidate c, string product)
		{
			if (c.Vid == 3314 && c.Pid == 41216 && c.Interface == 1 && c.UsagePage == 65394 && c.Usage == 161 && c.OutputLen == 353)
			{
				return product == "LianLi-UNI FAN-SL-v1.8";
			}
			return false;
		}

		public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> report, out HidRateClass rate, out string reason)
		{
			rate = HidRateClass.Identity;
			reason = "metadata-test";
			if (allow)
			{
				return kind == HidReportKind.InputRead;
			}
			return false;
		}

		bool IHidIdentityMetadataPolicy.AcceptsProductString(in HidCandidate candidate, string product)
		{
			return AcceptsProductString(in candidate, product);
		}
	}

	private sealed class ReadIdentityPolicy : HidReportPolicy
	{
		public override int MaxReportLength => 65;

		public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> report, out HidRateClass rate, out string reason)
		{
			rate = HidRateClass.Identity;
			reason = ((kind == HidReportKind.InputRead) ? "" : "identity-read-only");
			return kind == HidReportKind.InputRead;
		}
	}

	private sealed class CoreBackend : IHidBackend, IDisposable
	{
		private readonly HidTransferCore _core;

		public HidCandidate Info { get; }

		public CoreBackend(HidCandidate info, HidTransferCore core)
		{
			Info = info;
			_core = core;
		}

		public bool Write(ReadOnlySpan<byte> report)
		{
			return _core.Write(report);
		}

		public bool SetFeature(ReadOnlySpan<byte> report)
		{
			return _core.SetFeature(report);
		}

		public int GetFeature(Span<byte> buffer)
		{
			return _core.GetFeature(buffer);
		}

		public int Read(Span<byte> buffer, int timeoutMs)
		{
			return _core.Read(buffer, timeoutMs);
		}

		public void Dispose()
		{
			_core.Dispose();
		}
	}

	private const string HidGuid = "{4d1e55b2-f16f-11cf-88cb-001111000030}";

	private const string AuraPath = "\\\\?\\HID#VID_0B05&PID_19AF&MI_02&Col01#8&2d1c5b3a&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}";

	private const string ContainerA = "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}";

	private const string ContainerB = "{1a2b3c4d-5e6f-4a0b-9c1d-2e3f4a5b6c7d}";

	private const string ComputerContainer = "{00000000-0000-0000-ffff-ffffffffffff}";

	private const string MysticV3a = "52 01 00 00 00 08 00 00 00 80 00 01 00 00 00 2A 00 00 00 80 00 01 00 00 00 2A 00 00 00 80 00 01 00 00 00 29 00 00 00 80 00 28 01 00 00 00 29 00 00 00 80 00 28 01 00 00 00 29 00 00 00 82 00 78 01 00 00 00 28 00 00 00 80 00 25 00 00 00 A9 00 00 00 BF 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 2A 00 00 00 80 00 00";

	private const string MysticV3aSha256 = "fc634418e7f468339f3242eb67d2743c563b9e9be248e54dc44ae6fb8524fb36";

	private const string AuraV1In = "EC 02 41 55 4C 41 33 2D 41 52 33 32 2D 30 32 30 37 20";

	public string Name => "hid-win";

	public int Order => 23;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Parsing(t);
		Prefilter(t);
		MultiSz(t);
		Containers(t);
		Grouping(t);
		LampArray(t);
		OpenGate(t);
		CapsAndPadding(t);
		Ioctl(t);
		TransferCore(t);
		PortOverCore(t);
		ProductMetadata(t);
		BoundedFeature(t);
	}

	private static void ProductMetadata(RgbTest t)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("LianLi-UNI FAN-SL-v1.8\0");
		FakeHidIo fakeHidIo = new FakeHidIo();
		fakeHidIo.Results.Enqueue((true, bytes.Length, bytes));
		string product2;
		using (HidTransferCore hidTransferCore = new HidTransferCore(fakeHidIo, 0, 353, 0, "metadata:literal"))
		{
			t.Check("metadata/read-only-product-ioctl-and-bounded-buffer", hidTransferCore.TryGetProductString(out string product) && product == "LianLi-UNI FAN-SL-v1.8" && fakeHidIo.Begins.Count == 1 && fakeHidIo.Begins[0].Kind == HidIoKind.GetProductString && fakeHidIo.Begins[0].Length == 252 && fakeHidIo.SetFeatures.Count == 0 && fakeHidIo.Begins.All(((HidIoKind Kind, int Length, byte[] Bytes) b) => b.Kind != HidIoKind.Write));
			hidTransferCore.Dispose();
			t.Check("metadata/closed-core-no-native-read", !hidTransferCore.TryGetProductString(out product2) && fakeHidIo.Begins.Count == 1);
		}
		t.Eq("metadata/winsdk-product-ioctl", HidPathParse.CtlCode(11u, 111u, 2u, 0u), 721342u);
		t.Check("metadata/utf16-rejects-odd-missing-nul-surrogate-control-empty-overflow", !HidTransferCore.TryDecodeProductString(bytes, bytes.Length - 1, out product2) && !HidTransferCore.TryDecodeProductString(new byte[4] { 65, 0, 66, 0 }, 4, out product2) && !HidTransferCore.TryDecodeProductString(new byte[4] { 0, 216, 0, 0 }, 4, out product2) && !HidTransferCore.TryDecodeProductString(new byte[4] { 10, 0, 0, 0 }, 4, out product2) && !HidTransferCore.TryDecodeProductString(new byte[4] { 0, 0, 0, 0 }, 4, out product2) && !HidTransferCore.TryDecodeProductString(new byte[254], 254, out product2));
		FakeHidIo fakeHidIo2 = new FakeHidIo();
		fakeHidIo2.Starts.Enqueue(HidIoStart.Pending);
		fakeHidIo2.Waits.Enqueue(item: false);
		fakeHidIo2.Waits.Enqueue(item: false);
		using (HidTransferCore hidTransferCore2 = new HidTransferCore(fakeHidIo2, 0, 353, 0, "metadata:stuck"))
		{
			t.Check("metadata/timeout-cancel-stuck-no-retry", !hidTransferCore2.TryGetProductString(out product2) && hidTransferCore2.Stuck && !hidTransferCore2.TryGetProductString(out product2) && fakeHidIo2.Begins.Count == 1 && fakeHidIo2.Cancels == 1 && fakeHidIo2.WaitArgs.SequenceEqual(new int[2] { 500, 1000 }));
		}
		HoldGate holdGate = new HoldGate();
		holdGate.SetPolicy(RgbPolicy.Animate);
		FakeClock clock = new FakeClock(1000000L);
		MetadataBackend metadataBackend = new MetadataBackend("LianLi-UNI FAN-SL-v1.8");
		MetadataPolicy policy = new MetadataPolicy();
		HidPort port = new HidPort(metadataBackend, policy, holdGate, clock, "metadata:port");
		t.Throws<InvalidOperationException>("metadata/no-unverified-promotion", () =>
		{
			port.Promote(policy, new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.None, 15, HwSpeed: false, HwBrightness: false, PreferHwForFree: false));
		});
		holdGate.SetPolicy(RgbPolicy.HoldNoLease);
		MetadataBackend metadataBackend2 = new MetadataBackend(metadataBackend.Product);
		HidPort hidPort = new HidPort(metadataBackend2, policy, holdGate, clock, "metadata:hold");
		t.Check("metadata/respects-current-hold-detection-policy", hidPort.TryReadProductString(out product2) == (TxResult)((!holdGate.DetectionAllowed) ? 10 : 0) && metadataBackend2.Calls == (holdGate.DetectionAllowed ? 1 : 0));
		holdGate.SetPolicy(RgbPolicy.Animate);
		metadataBackend.Product = "LianLi-UNI FAN-SL-v1.7";
		t.Check("metadata/exact-version-mismatch-no-identity-proof", port.TryReadProductString(out product2) == TxResult.ShapeRefused && port.IdentityExchanges == 0 && metadataBackend.Calls == 1);
		metadataBackend.Product = "LianLi-UNI FAN-SL-v1.8";
		t.Check("metadata/same-collection-exact-version-proof", port.TryReadProductString(out string product3) == TxResult.Ok && product3 == metadataBackend.Product && port.IdentityExchanges == 1 && metadataBackend.Calls == 2);
		port.Promote(policy, new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.None, 15, HwSpeed: false, HwBrightness: false, PreferHwForFree: false));
		t.Check("metadata/after-promotion-no-descriptor-call", port.TryReadProductString(out product2) == TxResult.NotPermitted && metadataBackend.Calls == 2);
		port.Close();
		t.Check("metadata/after-close-no-descriptor-call", port.TryReadProductString(out product2) == TxResult.DeviceDisabled && metadataBackend.Calls == 2);
		SimHidBackend simHidBackend = new SimHidBackend(new RgbTrace(), metadataBackend.Info);
		HidPort hidPort2 = new HidPort(simHidBackend, policy, holdGate, clock, "metadata:unsupported");
		t.Check("metadata/older-backend-no-proof-or-guessed-report", hidPort2.TryReadProductString(out product2) == TxResult.NotPermitted && hidPort2.IdentityExchanges == 0 && simHidBackend.CallCount == 0);
		HidPort hidPort3 = new HidPort(new MetadataBackend(metadataBackend.Product), new MetadataPolicy(allow: false), holdGate, clock, "metadata:deny");
		t.Check("metadata/policy-denies-before-read", hidPort3.TryReadProductString(out product2) == TxResult.NotPermitted && hidPort3.IdentityExchanges == 0);
		HidPort hidPort4 = new HidPort(new MetadataBackend(metadataBackend.Product)
		{
			Info = metadataBackend.Info with
			{
				Interface = 0
			}
		}, policy, holdGate, clock, "metadata:wrong-collection");
		t.Check("metadata/product-alone-not-collection-proof", hidPort4.TryReadProductString(out product2) == TxResult.ShapeRefused && hidPort4.IdentityExchanges == 0);
	}

	private static void BoundedFeature(RgbTest t)
	{
		t.Check("native/admission-product-feature-and-exact-known-kinds", Enum.GetValues<HidIoKind>().All(WinHidOverlappedIo.SupportsKind) && WinHidOverlappedIo.SupportsKind(HidIoKind.GetProductString) && WinHidOverlappedIo.SupportsKind(HidIoKind.SetFeature) && !WinHidOverlappedIo.SupportsKind((HidIoKind)(-1)) && !WinHidOverlappedIo.SupportsKind((HidIoKind)99));
		t.Check("native/production-feature-opt-in", typeof(IHidOverlappedFeatureIo).IsAssignableFrom(typeof(WinHidOverlappedIo)));
		t.Eq("native/winsdk-set-feature-input-direct-ioctl", HidPathParse.CtlCode(11u, 100u, 1u, 0u), 721297u);
		byte[] array = FromHex("52 01 00 00 00 08 00 00 00 80 00 01 00 00 00 2A 00 00 00 80 00 01 00 00 00 2A 00 00 00 80 00 01 00 00 00 29 00 00 00 80 00 28 01 00 00 00 29 00 00 00 80 00 28 01 00 00 00 29 00 00 00 82 00 78 01 00 00 00 28 00 00 00 80 00 25 00 00 00 A9 00 00 00 BF 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 2A 00 00 00 80 00 00");
		BoundedFeatureIo boundedFeatureIo = new BoundedFeatureIo();
		boundedFeatureIo.Inner.Results.Enqueue((true, 0, null));
		using (HidTransferCore hidTransferCore = new HidTransferCore(boundedFeatureIo, 0, 0, 725, "bounded:zero"))
		{
			t.Check("bounded-feature/zero-returned-bytes-is-success-and-padding-preserved", hidTransferCore.SetFeature(array) && hidTransferCore.IoCalls == 1 && boundedFeatureIo.Inner.Begins.Count == 1 && boundedFeatureIo.Inner.SetFeatures.Count == 0 && boundedFeatureIo.Inner.Begins[0].Kind == HidIoKind.SetFeature && boundedFeatureIo.Inner.Begins[0].Length == 725 && boundedFeatureIo.Inner.Begins[0].Bytes.AsSpan(0, array.Length).SequenceEqual(array) && boundedFeatureIo.Inner.Begins[0].Bytes.Skip(array.Length).All((byte b) => b == 0));
		}
		BoundedFeatureIo boundedFeatureIo2 = new BoundedFeatureIo();
		boundedFeatureIo2.Inner.Starts.Enqueue(HidIoStart.Pending);
		boundedFeatureIo2.Inner.Waits.Enqueue(item: true);
		boundedFeatureIo2.Inner.Results.Enqueue((true, 0, null));
		using (HidTransferCore hidTransferCore2 = new HidTransferCore(boundedFeatureIo2, 0, 0, 725, "bounded:pending"))
		{
			t.Check("bounded-feature/pending-completion-has-bounded-wait", hidTransferCore2.SetFeature(array) && boundedFeatureIo2.Inner.WaitArgs.SequenceEqual(new int[1] { 500 }) && boundedFeatureIo2.Inner.Cancels == 0);
		}
		BoundedFeatureIo boundedFeatureIo3 = new BoundedFeatureIo();
		boundedFeatureIo3.Inner.Starts.Enqueue(HidIoStart.Pending);
		boundedFeatureIo3.Inner.Waits.Enqueue(item: false);
		boundedFeatureIo3.Inner.Waits.Enqueue(item: true);
		boundedFeatureIo3.Inner.Results.Enqueue((true, 0, null));
		using (HidTransferCore hidTransferCore3 = new HidTransferCore(boundedFeatureIo3, 0, 0, 725, "bounded:race"))
		{
			t.Check("bounded-feature/cancel-race-success-zero-is-valid-no-second-write", hidTransferCore3.SetFeature(array) && boundedFeatureIo3.Inner.Cancels == 1 && boundedFeatureIo3.Inner.Begins.Count == 1 && boundedFeatureIo3.Inner.WaitArgs.SequenceEqual(new int[2] { 500, 1000 }));
		}
		BoundedFeatureIo boundedFeatureIo4 = new BoundedFeatureIo
		{
			Error = 995
		};
		boundedFeatureIo4.Inner.Starts.Enqueue(HidIoStart.Pending);
		boundedFeatureIo4.Inner.Waits.Enqueue(item: false);
		boundedFeatureIo4.Inner.Waits.Enqueue(item: true);
		boundedFeatureIo4.Inner.Results.Enqueue((false, 0, null));
		using (HidTransferCore hidTransferCore4 = new HidTransferCore(boundedFeatureIo4, 0, 0, 725, "bounded:cancelled"))
		{
			t.Check("bounded-feature/cancelled-failure-no-sync-fallback", !hidTransferCore4.SetFeature(array) && !hidTransferCore4.Stuck && boundedFeatureIo4.Inner.Begins.Count == 1 && boundedFeatureIo4.Inner.SetFeatures.Count == 0 && boundedFeatureIo4.LastWin32Error == 995);
		}
		BoundedFeatureIo boundedFeatureIo5 = new BoundedFeatureIo
		{
			Error = 31
		};
		boundedFeatureIo5.Inner.Starts.Enqueue(HidIoStart.Failed);
		using (HidTransferCore hidTransferCore5 = new HidTransferCore(boundedFeatureIo5, 0, 0, 725, "bounded:failed"))
		{
			t.Check("bounded-feature/start-failed-no-wait-retry-fallback", !hidTransferCore5.SetFeature(array) && boundedFeatureIo5.Inner.Begins.Count == 1 && boundedFeatureIo5.Inner.WaitArgs.Count == 0 && boundedFeatureIo5.Inner.SetFeatures.Count == 0);
		}
		BoundedFeatureIo boundedFeatureIo6 = new BoundedFeatureIo();
		boundedFeatureIo6.Inner.Starts.Enqueue(HidIoStart.Pending);
		boundedFeatureIo6.Inner.Waits.Enqueue(item: false);
		boundedFeatureIo6.Inner.Waits.Enqueue(item: false);
		using (HidTransferCore hidTransferCore6 = new HidTransferCore(boundedFeatureIo6, 0, 0, 725, "bounded:stuck"))
		{
			bool flag = hidTransferCore6.SetFeature(array);
			hidTransferCore6.Dispose();
			t.Check("bounded-feature/stuck-retains-buffer-and-overlapped-no-more-io", !flag && hidTransferCore6.Stuck && !hidTransferCore6.SetFeature(array) && boundedFeatureIo6.Inner.Begins.Count == 1 && boundedFeatureIo6.Inner.Cancels == 1 && boundedFeatureIo6.Inner.ClosedFreeMemory == false && boundedFeatureIo6.Inner.SetFeatures.Count == 0);
		}
		using HidTransferCore hidTransferCore7 = new HidTransferCore(new BoundedFeatureIo(), 0, 0, 0, "bounded:shape");
		t.Check("bounded-feature/no-feature-caps-no-native-call", !hidTransferCore7.SetFeature(array) && hidTransferCore7.IoCalls == 0);
	}

	private static void Parsing(RgbTest t)
	{
		ParseRow(t, "parse/aura-upper-mi02", "\\\\?\\HID#VID_0B05&PID_19AF&MI_02&Col01#8&2d1c5b3a&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}", 2821, 6575, 2);
		ParseRow(t, "parse/aura-lower-mi02", "\\\\?\\HID#VID_0B05&PID_19AF&MI_02&Col01#8&2d1c5b3a&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}".ToLowerInvariant(), 2821, 6575, 2);
		ParseRow(t, "parse/mixed-case", "\\\\?\\hid#Vid_0b05&Pid_19aF&Mi_02#8&2d1c5b3a&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}", 2821, 6575, 2);
		ParseRow(t, "parse/fusion2-no-mi", "\\\\?\\hid#vid_048d&pid_5702#6&1f2e3d4c&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}", 1165, 22274, -1);
		ParseRow(t, "parse/fusion2-mi00", "\\\\?\\HID#VID_048D&PID_5711&MI_00#7&aa11bb22&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}", 1165, 22289, 0);
		ParseRow(t, "parse/mystic-no-mi", "\\\\?\\HID#VID_1462&PID_7C56#6&3a4b5c6d&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}", 5218, 31830, -1);
		ParseRow(t, "parse/mystic-common-pid", "\\\\?\\HID#VID_0DB0&PID_0076&MI_00#7&0bad0f00&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}", 3504, 118, 0);
		ParseRow(t, "parse/mi-hex-digit", "\\\\?\\HID#VID_0B05&PID_18F3&MI_0A#7&12345678&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}", 2821, 6387, 10);
		NoParse(t, "parse/neg-mi-one-digit", "\\\\?\\HID#VID_0B05&PID_19AF&MI_2#8&2d1c5b3a&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}");
		NoParse(t, "parse/neg-mi-three-digits", "\\\\?\\HID#VID_0B05&PID_19AF&MI_002#8&2d1c5b3a&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}");
		NoParse(t, "parse/neg-mi-non-hex", "\\\\?\\HID#VID_0B05&PID_19AF&MI_XY#8&2d1c5b3a&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}");
		NoParse(t, "parse/neg-mi-twice", "\\\\?\\HID#VID_0B05&PID_19AF&MI_02&MI_00#8&2d1c5b3a&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}");
		NoParse(t, "parse/neg-vid-three-digits", "\\\\?\\HID#VID_B05&PID_19AF#8&2d1c5b3a&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}");
		NoParse(t, "parse/neg-vid-twice", "\\\\?\\HID#VID_0B05&VID_1462&PID_19AF#8&2d1c5b3a&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}");
		NoParse(t, "parse/neg-no-pid", "\\\\?\\HID#VID_0B05&MI_02#8&2d1c5b3a&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}");
		NoParse(t, "parse/neg-bluetooth-shape", "\\\\?\\HID#{00001124-0000-1000-8000-00805f9b34fb}_VID&0002046d_PID&b01a#9&11aa22bb&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}");
		NoParse(t, "parse/neg-usb-namespace", "\\\\?\\USB#VID_0B05&PID_19AF#123456#{a5dcbf10-6530-11d2-901f-00c04fb951ed}");
		NoParse(t, "parse/neg-physical-drive", "\\\\.\\PhysicalDrive0");
		NoParse(t, "parse/neg-file-path", "C:\\ProgramData\\ONYX\\rgb_off");
		NoParse(t, "parse/neg-escape-after-prefix", "\\\\?\\HID#VID_0B05&PID_19AF#..\\..\\Windows\\x");
		NoParse(t, "parse/neg-space", "\\\\?\\HID#VID_0B05&PID_19AF#8&2d1c 5b3a#{4d1e55b2-f16f-11cf-88cb-001111000030}");
		NoParse(t, "parse/neg-null", null);
		NoParse(t, "parse/neg-empty", "");
		NoParse(t, "parse/neg-too-long", "\\\\?\\HID#VID_0B05&PID_19AF#" + new string('a', 512) + "#{4d1e55b2-f16f-11cf-88cb-001111000030}");
	}

	private static void ParseRow(RgbTest t, string row, string path, ushort vid, ushort pid, int mi)
	{
		bool flag = HidPathParse.TryParse(path, out var ids);
		t.Check(row, flag && ids.Vid == vid && ids.Pid == pid && ids.Interface == mi && ids.Path == path, flag ? ("got " + ids.Vid.ToString("X4") + ":" + ids.Pid.ToString("X4") + " mi " + ids.Interface) : "not parsed");
	}

	private static void NoParse(RgbTest t, string row, string? path)
	{
		t.Check(row, !HidPathParse.TryParse(path, out var _), "parsed a path that must be refused");
	}

	private static void Prefilter(RgbTest t)
	{
		t.Check("prefilter/asus-0b05", HidPathParse.PassesVidPrefilter("\\\\?\\HID#VID_0B05&PID_19AF&MI_02&Col01#8&2d1c5b3a&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}"));
		t.Check("prefilter/ite-048d", HidPathParse.PassesVidPrefilter(P(1165, 22274, -1)));
		t.Check("prefilter/msi-1462", HidPathParse.PassesVidPrefilter(P(5218, 31830, -1)));
		t.Check("prefilter/msi-0db0", HidPathParse.PassesVidPrefilter(P(3504, 118, -1)));
		t.Check("prefilter/logitech-refused", !HidPathParse.PassesVidPrefilter(P(1133, 50475, 2)));
		t.Check("prefilter/corsair-hid-refused", !HidPathParse.PassesVidPrefilter(P(6940, 6957, 0)));
		IHidFamily commander = RgbFamilyRegistry.Hid.SingleOrDefault((IHidFamily f) => f.Family == RgbFamily.CorsairCommanderCore);
		IHidFamily wired = RgbFamilyRegistry.Hid.SingleOrDefault((IHidFamily f) => f.Family == RgbFamily.LianLiWired);
		t.Check("prefilter/commander-exact-profiles-discoverable", commander != null && new ushort[6] { 3100, 3122, 3101, 3132, 3133, 3134 }.All((ushort pid) => HidPathParse.SelectPaths(new string[1] { P(6940, pid, 0) }).Count == 1 && commander.MatchesIds(6940, pid)));
		t.Check("prefilter/commander-xt-and-unknown-still-refused", HidPathParse.SelectPaths(new string[2]
		{
			P(6940, 3114, 0),
			P(6940, 3123, 0)
		}).Count == 0);
		t.Check("prefilter/lianli-wired-exact-profiles-discoverable", wired != null && new ushort[5] { 41216, 41219, 41220, 41221, 41472 }.All((ushort pid) => HidPathParse.SelectPaths(new string[1] { P(3314, pid, 1) }).Count == 1 && wired.MatchesIds(3314, pid)));
		t.Check("prefilter/lianli-other-generations-still-refused", new ushort[3] { 41217, 41218, 30544 }.All((ushort pid) => HidPathParse.SelectPaths(new string[1] { P(3314, pid, 1) }).Count == 0) && !HidPathParse.IsAllowedVid(3314));
		t.Check("prefilter/gc-usb-0414-refused", !HidPathParse.PassesVidPrefilter(P(1044, 41216, -1)));
		t.Check("prefilter/unparsable-refused", !HidPathParse.PassesVidPrefilter("\\\\?\\HID#garbage#x#{4d1e55b2-f16f-11cf-88cb-001111000030}"));
		IReadOnlyList<HidPathIds> source = HidPathParse.SelectPaths(new string[4]
		{
			P(1046, 29585, -1),
			P(1046, 29589, 0),
			P(1046, 20512, -1),
			P(1046, 41208, 1)
		});
		IReadOnlyList<HidPathIds> source2 = HidPathParse.SelectPaths(new string[8]
		{
			P(1276, 29587, -1),
			P(1046, 29554, 0),
			P(1276, 29586, -1),
			P(1276, 29588, -1),
			P(1276, 29554, 0),
			P(1046, 29553, 0),
			P(1046, 29555, 0),
			P(1046, 29587, -1)
		});
		t.Check("prefilter/lianli-lcd-pairs-only", string.Join(",", source.Select((HidPathIds s) => HidPathParse.IdKey(s.Vid, s.Pid))) == "0416:7391,0416:7395" && !HidPathParse.IsAllowedVid(1046) && !HidPathParse.IsAllowedVid(1276) && HidPathParse.IsAllowedDevice(1046, 29594) && string.Join(",", source2.Select((HidPathIds s) => HidPathParse.IdKey(s.Vid, s.Pid))) == "04fc:7393,0416:7372" && source2.All((HidPathIds s) => !RgbFamilyRegistry.Hid.Any((IHidFamily f) => f.MatchesIds(s.Vid, s.Pid))), string.Join(",", source.Select((HidPathIds s) => HidPathParse.IdKey(s.Vid, s.Pid))));
		string[] array = new string[9]
		{
			P(1133, 50475, 0),
			"\\\\?\\HID#VID_0B05&PID_19AF&MI_02&Col01#8&2d1c5b3a&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}",
			P(6940, 6957, 0),
			P(1165, 22274, -1),
			"\\\\?\\HID#VID_0B05&PID_19AF&MI_02&Col01#8&2d1c5b3a&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}".ToUpperInvariant(),
			P(1118, 2834, -1),
			P(5218, 31830, -1),
			P(3504, 118, 0),
			"\\\\?\\HID#{00001124-0000-1000-8000-00805f9b34fb}_VID&0002046d_PID&b01a#9&1#{4d1e55b2-f16f-11cf-88cb-001111000030}"
		};
		IReadOnlyList<HidPathIds> source3 = HidPathParse.SelectPaths(array);
		t.Eq("prefilter/select-keeps-four-in-order", "0b05:19af,048d:5702,1462:7c56,0db0:0076", string.Join(",", source3.Select((HidPathIds s) => HidPathParse.IdKey(s.Vid, s.Pid))));
		int actual = array.Distinct(StringComparer.OrdinalIgnoreCase).Count((string p) => HidPathParse.TryParse(p, out var _));
		t.Eq("prefilter/control-parsable-without-filter", 7, actual);
		t.Check("prefilter/select-drops-duplicate-case", Enumerable.Count(source3, (HidPathIds s) => s.Pid == 6575) == 1);
		List<string> paths = (from i in Enumerable.Range(0, 300)
			select P(2821, (ushort)(4096 + i), -1)).ToList();
		t.Eq("prefilter/select-capped", 256, HidPathParse.SelectPaths(paths).Count);
	}

	private static void MultiSz(RgbTest t)
	{
		t.Eq("multisz/two-strings", "a|bc", string.Join("|", HidPathParse.SplitMultiSz("a\0bc\0\0".AsSpan())));
		t.Eq("multisz/empty-list", 0, HidPathParse.SplitMultiSz("\0".AsSpan()).Count);
		t.Eq("multisz/no-terminator", "abc", string.Join("|", HidPathParse.SplitMultiSz("abc".AsSpan())));
		t.Eq("multisz/stops-at-double-nul", "a", string.Join("|", HidPathParse.SplitMultiSz("a\0\0zz\0".AsSpan())));
	}

	private static void Containers(RgbTest t)
	{
		t.Eq("container/upper-to-lower", "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}", HidPathParse.NormalizeContainer("{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}".ToUpperInvariant()));
		t.Eq("container/adds-braces", "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}", HidPathParse.NormalizeContainer("{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}".Trim('{', '}')));
		t.Eq("container/zero-guid-empty", "", HidPathParse.NormalizeContainer("{00000000-0000-0000-0000-000000000000}"));
		t.Eq("container/garbage-empty", "", HidPathParse.NormalizeContainer("not-a-guid"));
		t.Eq("container/null-empty", "", HidPathParse.NormalizeContainer(null));
	}

	private static void Grouping(RgbTest t)
	{
		HidCandidate hidCandidate = C(2821, 6575, 2, 65394, 161, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}");
		HidCandidate hidCandidate2 = C(2821, 6575, 0, 65280, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}");
		HidGrouping hidGrouping = HidPathParse.Group(new HidCandidate[2] { hidCandidate, hidCandidate2 });
		t.Check("group/one-device-two-collections", hidGrouping.Groups.Count == 1 && hidGrouping.Groups[0].Collections.Count == 2 && hidGrouping.Ambiguous.Count == 0 && hidGrouping.Groups[0].ContainerId == "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}" && hidGrouping.Groups[0].Collections[0].Interface == 0);
		HidGrouping hidGrouping2 = HidPathParse.Group(new HidCandidate[2]
		{
			hidCandidate,
			C(2821, 6575, 2, 65394, 161, "{1a2b3c4d-5e6f-4a0b-9c1d-2e3f4a5b6c7d}")
		});
		t.Check("group/two-containers-two-devices", hidGrouping2.Groups.Count == 2 && hidGrouping2.Ambiguous.Count == 0);
		HidGrouping hidGrouping3 = HidPathParse.Group(new HidCandidate[2]
		{
			hidCandidate,
			C(2821, 6575, 2, 65394, 161, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}", "", "1")
		});
		t.Check("group/duplicate-collection-ambiguous", hidGrouping3.Groups.Count == 0 && hidGrouping3.Ambiguous.Count == 1 && hidGrouping3.Ambiguous[0] == "0b05:19af:duplicate-collection:{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}", string.Join(",", hidGrouping3.Ambiguous));
		HidCandidate hidCandidate3 = C(1165, 22274, -1, 65417, 204, "{00000000-0000-0000-ffff-ffffffffffff}");
		HidCandidate hidCandidate4 = C(1165, 22274, -1, 65417, 204, "{00000000-0000-0000-ffff-ffffffffffff}", "", "1");
		HidGrouping hidGrouping4 = HidPathParse.Group(new HidCandidate[2] { hidCandidate3, hidCandidate4 });
		t.Check("group/fusion2-dual-mcu-per-path", hidGrouping4.Groups.Count == 2 && hidGrouping4.Groups.All((HidDeviceGroup x) => x.Collections.Count == 1) && !string.Equals(hidGrouping4.Groups[0].Collections[0].Path, hidGrouping4.Groups[1].Collections[0].Path, StringComparison.OrdinalIgnoreCase) && hidGrouping4.Ambiguous.Count == 0, string.Join(",", hidGrouping4.Ambiguous));
		HidCandidate hidCandidate5 = C(1165, 22274, -1, 65417, 204, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}");
		HidGrouping hidGrouping5 = HidPathParse.Group(new HidCandidate[2] { hidCandidate5, hidCandidate5 });
		t.Check("group/fusion2-duplicate-path-ambiguous", hidGrouping5.Groups.Count == 0 && hidGrouping5.Ambiguous.SequenceEqual(new string[1] { "048d:5702:duplicate-path:{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}" }), string.Join(",", hidGrouping5.Ambiguous));
		HidGrouping hidGrouping6 = HidPathParse.Group(new HidCandidate[2]
		{
			hidCandidate5,
			C(1165, 22274, -1, 89, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}", "", "2")
		});
		t.Check("group/fusion2-non-control-collection-not-grouped", hidGrouping6.Groups.Count == 1 && hidGrouping6.Groups[0].Collections.Count == 1 && hidGrouping6.Groups[0].Collections[0].UsagePage == 65417 && hidGrouping6.Ambiguous.Count == 0);
		HidGrouping hidGrouping7 = HidPathParse.Group(new HidCandidate[2]
		{
			C(1165, 22274, -1, 65417, 204, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}", "A1"),
			C(1165, 22274, -1, 65417, 204, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}", "B2", "1")
		});
		t.Check("group/fusion2-different-serials-ok", hidGrouping7.Groups.Count == 2 && hidGrouping7.Ambiguous.Count == 0);
		HidGrouping hidGrouping8 = HidPathParse.Group(new HidCandidate[2]
		{
			hidCandidate,
			C(2821, 6575, 0, 65280, 1, "")
		});
		t.Check("group/empty-container-mixed-ambiguous", hidGrouping8.Groups.Count == 1 && hidGrouping8.Groups[0].ContainerId == "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}" && hidGrouping8.Ambiguous.SequenceEqual(new string[1] { "0b05:19af:no-container" }), string.Join(",", hidGrouping8.Ambiguous));
		HidGrouping hidGrouping9 = HidPathParse.Group(new HidCandidate[1] { C(5218, 31830, -1, 1, 0, "") });
		t.Check("group/empty-container-alone-ok", hidGrouping9.Groups.Count == 1 && hidGrouping9.Groups[0].ContainerId == "" && hidGrouping9.Ambiguous.Count == 0);
		HidGrouping hidGrouping10 = HidPathParse.Group(new HidCandidate[2]
		{
			C(3504, 118, 0, 1, 0, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}", "7E12AB"),
			C(3504, 118, 1, 65280, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}", "7E16CD")
		});
		t.Check("group/serial-mismatch-ambiguous", hidGrouping10.Groups.Count == 0 && hidGrouping10.Ambiguous.Count == 1 && hidGrouping10.Ambiguous[0].StartsWith("0db0:0076:serial-mismatch", StringComparison.Ordinal));
		HidGrouping hidGrouping11 = HidPathParse.Group(new HidCandidate[2]
		{
			C(3504, 118, 0, 1, 0, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}", "7E12AB"),
			C(3504, 118, 1, 65280, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}")
		});
		t.Check("group/same-serial-or-empty-ok", hidGrouping11.Groups.Count == 1 && hidGrouping11.Groups[0].Collections.Count == 2);
		HidCandidate[] array = new HidCandidate[7]
		{
			C(5218, 31830, -1, 1, 0, "{1a2b3c4d-5e6f-4a0b-9c1d-2e3f4a5b6c7d}"),
			hidCandidate,
			C(1165, 22274, -1, 65417, 204, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}"),
			C(1165, 22274, -1, 65417, 204, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}", "", "1"),
			hidCandidate2,
			C(2821, 6575, 2, 65394, 161, "{1a2b3c4d-5e6f-4a0b-9c1d-2e3f4a5b6c7d}"),
			C(2821, 6575, 2, 65394, 161, "{1a2b3c4d-5e6f-4a0b-9c1d-2e3f4a5b6c7d}", "", "1")
		};
		HidGrouping hidGrouping12 = HidPathParse.Group(array);
		HidGrouping g = HidPathParse.Group(array.Reverse().ToArray());
		t.Eq("group/order-stable", Describe(hidGrouping12), Describe(g));
		t.Eq("group/ambiguous-key-isolated", "048d:5702[-1]|048d:5702[-1]|0b05:19af[0,2]|1462:7c56[-1]", Describe(hidGrouping12));
		t.Check("group/ambiguous-key-isolated-reason", hidGrouping12.Ambiguous.SequenceEqual(new string[1] { "0b05:19af:duplicate-collection:{1a2b3c4d-5e6f-4a0b-9c1d-2e3f4a5b6c7d}" }), string.Join(",", hidGrouping12.Ambiguous));
	}

	private static string Describe(HidGrouping g)
	{
		return string.Join("|", g.Groups.Select((HidDeviceGroup x) => HidPathParse.IdKey(x.Vid, x.Pid) + "[" + string.Join(",", x.Collections.Select((HidCandidate c) => c.Interface)) + "]"));
	}

	private static void LampArray(RgbTest t)
	{
		HidCandidate c = C(2821, 6575, 2, 65394, 161, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}");
		HidCandidate c2 = C(2821, 6575, 3, 89, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}");
		HidCandidate[] all = new HidCandidate[2] { c, c2 };
		t.Check("lamparray/usage-pair", HidPathParse.IsLampArray(in c2) && !HidPathParse.IsLampArray(in c) && !HidPathParse.IsLampArray(C(2821, 6575, 3, 89, 2, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}")));
		t.Eq("lamparray/gv10-aura-field", "0B05:19AF", string.Join(",", HidPathParse.LampArrayField(all, new HidCandidate[1] { c })));
		t.Check("lamparray/other-container-no", !HidPathParse.HasLampArraySibling(new HidCandidate[2]
		{
			c,
			C(2821, 6575, 3, 89, 1, "{1a2b3c4d-5e6f-4a0b-9c1d-2e3f4a5b6c7d}")
		}, in c));
		t.Check("lamparray/other-pid-no", !HidPathParse.HasLampArraySibling(new HidCandidate[2]
		{
			c,
			C(2821, 6387, 3, 89, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}")
		}, in c));
		t.Check("lamparray/missing-container-falls-back-to-ids", HidPathParse.HasLampArraySibling(new HidCandidate[2]
		{
			c,
			C(2821, 6575, 3, 89, 1, "")
		}, in c));
		t.Check("lamparray/self-is-not-sibling", !HidPathParse.HasLampArraySibling(new HidCandidate[1] { c2 }, in c2));
		t.Eq("lamparray/none-empty-field", 0, HidPathParse.LampArrayField(new HidCandidate[1] { c }, new HidCandidate[1] { c }).Count);
		HidCandidate hidCandidate = C(1165, 22289, 0, 65417, 204, "{1a2b3c4d-5e6f-4a0b-9c1d-2e3f4a5b6c7d}");
		HidCandidate hidCandidate2 = C(1165, 22289, 1, 89, 1, "{1a2b3c4d-5e6f-4a0b-9c1d-2e3f4a5b6c7d}");
		HidCandidate hidCandidate3 = C(5218, 31830, -1, 1, 0, "{00000000-0000-0000-ffff-ffffffffffff}");
		HidCandidate hidCandidate4 = C(5218, 31830, 1, 89, 1, "{00000000-0000-0000-ffff-ffffffffffff}");
		HidCandidate[] all2 = new HidCandidate[6] { hidCandidate4, hidCandidate, c, hidCandidate2, c2, hidCandidate3 };
		t.Eq("lamparray/field-sorted-unique", "048D:5711,0B05:19AF,1462:7C56", string.Join(",", HidPathParse.LampArrayField(all2, new HidCandidate[4] { hidCandidate3, c, hidCandidate, c })));
		t.Check("lamparray/never-openable", !HidPathParse.OpenAllowed(c2 with
		{
			Path = P(2821, 6575, 3)
		}, out string reason) && reason == "usage");
	}

	private static void OpenGate(RgbTest t)
	{
		(string, HidCandidate)[] array = new (string, HidCandidate)[4]
		{
			("open/aura-ff72-a1", C(2821, 6575, 2, 65394, 161, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}")),
			("open/fusion2-ff89-cc", C(1165, 22274, -1, 65417, 204, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}")),
			("open/mystic-0001-0000", C(5218, 31830, -1, 1, 0, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}")),
			("open/mystic761-ff00-0001", C(3504, 118, -1, 65280, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}"))
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (row, c) = array[i];
			t.Check(row, HidPathParse.OpenAllowed(in c, out string reason), reason);
		}
		(string, HidCandidate)[] array2 = new (string, HidCandidate)[6]
		{
			("open/keyboard-refused", C(2821, 6575, 0, 1, 6, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}")),
			("open/mouse-refused", C(2821, 6575, 1, 1, 2, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}")),
			("open/keypad-refused", C(2821, 6575, 1, 1, 7, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}")),
			("open/system-control-refused", C(2821, 6575, 1, 1, 128, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}")),
			("open/consumer-refused", C(2821, 6575, 1, 12, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}")),
			("open/digitizer-refused", C(2821, 6575, 1, 13, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}"))
		};
		int num = 0;
		array = array2;
		for (int i = 0; i < array.Length; i++)
		{
			(string, HidCandidate) tuple2 = array[i];
			string item = tuple2.Item1;
			HidCandidate c2 = tuple2.Item2;
			bool flag = !HidPathParse.OpenAllowed(in c2, out string reason2) && reason2 == "usage";
			num += (flag ? 1 : 0);
			t.Check(item, flag, "reason <" + reason2 + ">");
		}
		t.Eq("open/control-all-input-collections-refused", array2.Length, num);
		t.Check("open/foreign-vid-refused", !HidPathParse.OpenAllowed(C(1133, 50475, 2, 65280, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}"), out string reason3) && reason3 == "vid", reason3);
		bool flag2 = HidPathParse.OpenAllowed(C(1046, 29585, -1, 65280, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}"), out string reason4);
		bool flag3 = HidPathParse.OpenAllowed(C(1046, 20512, -1, 65280, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}"), out string reason5);
		t.Check("open/lianli-lcd-pair", flag2 && !flag3 && reason5 == "vid", reason4 + "/" + reason5);
		HidCandidate c3 = C(13875, 15, -1, 255, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}") with
		{
			InputLen = 64,
			OutputLen = 64
		};
		HidCandidate c4 = C(13875, 31, -1, 255, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}") with
		{
			InputLen = 64,
			OutputLen = 64
		};
		t.Check("open/deepcool-vision-field-layout", HidPathParse.OpenAllowed(in c3, out string reason6) && HidPathParse.OpenAllowed(in c4, out reason6));
		int ok;
		if (!HidPathParse.OpenAllowed(c3 with
		{
			Usage = 2
		}, out reason6))
		{
			HidCandidate c5 = c3 with
			{
				OutputLen = 63
			};
			if (!HidPathParse.OpenAllowed(in c5, out reason6))
			{
				HidCandidate c6 = c3 with
				{
					InputLen = 65
				};
				if (!HidPathParse.OpenAllowed(in c6, out reason6))
				{
					HidCandidate c7 = C(13875, 1, -1, 255, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}") with
					{
						InputLen = 64,
						OutputLen = 64
					};
					if (!HidPathParse.OpenAllowed(in c7, out reason6))
					{
						ok = ((!HidPathParse.OpenAllowed(C(2821, 6575, -1, 255, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}") with
						{
							InputLen = 64,
							OutputLen = 64
						}, out reason6)) ? 1 : 0);
						goto IL_052e;
					}
				}
			}
		}
		ok = 0;
		goto IL_052e;
		IL_052e:
		t.Check("open/deepcool-vision-exception-is-narrow", (byte)ok != 0);
		HidCandidate c8 = C(13875, 8, -1, 255, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}") with
		{
			InputLen = 64,
			OutputLen = 64
		};
		t.Check("open/deepcool-ag-field-layout", HidPathParse.OpenAllowed(in c8, out reason6));
		HidCandidate c9 = c8 with
		{
			Usage = 2
		};
		int ok2;
		if (!HidPathParse.OpenAllowed(in c9, out reason6))
		{
			HidCandidate c5 = c8 with
			{
				InputLen = 63
			};
			if (!HidPathParse.OpenAllowed(in c5, out reason6))
			{
				HidCandidate c6 = c8 with
				{
					OutputLen = 65
				};
				if (!HidPathParse.OpenAllowed(in c6, out reason6))
				{
					HidCandidate c7 = C(13875, 8, 0, 255, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}") with
					{
						InputLen = 64,
						OutputLen = 64
					};
					if (!HidPathParse.OpenAllowed(in c7, out reason6))
					{
						HidCandidate c10 = C(13875, 10, -1, 255, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}") with
						{
							InputLen = 64,
							OutputLen = 64
						};
						if (!HidPathParse.OpenAllowed(in c10, out reason6))
						{
							ok2 = ((!HidPathParse.OpenAllowed(C(2821, 8, -1, 255, 1, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}") with
							{
								InputLen = 64,
								OutputLen = 64
							}, out reason6)) ? 1 : 0);
							goto IL_06a8;
						}
					}
				}
			}
		}
		ok2 = 0;
		goto IL_06a8;
		IL_06a8:
		t.Check("open/deepcool-ag-exception-is-narrow", (byte)ok2 != 0);
		c9 = c8 with
		{
			UsagePage = 1,
			Usage = 6
		};
		int ok3;
		if (!HidPathParse.OpenAllowed(in c9, out reason6))
		{
			HidCandidate c5 = c8 with
			{
				UsagePage = 1,
				Usage = 2
			};
			if (!HidPathParse.OpenAllowed(in c5, out reason6))
			{
				ok3 = ((!HidPathParse.OpenAllowed(c8 with
				{
					UsagePage = 89,
					Usage = 1
				}, out reason6)) ? 1 : 0);
				goto IL_071a;
			}
		}
		ok3 = 0;
		goto IL_071a;
		IL_071a:
		t.Check("open/deepcool-ag-input-and-lamparray-refused", (byte)ok3 != 0);
		HidCandidate c11 = C(2821, 6575, 2, 65394, 161, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}");
		c9 = c11 with
		{
			Pid = 6387
		};
		t.Check("open/pid-not-from-path-refused", !HidPathParse.OpenAllowed(in c9, out string reason7) && reason7 == "ids", reason7);
		t.Check("open/interface-not-from-path-refused", !HidPathParse.OpenAllowed(c11 with
		{
			Interface = 0
		}, out string reason8) && reason8 == "ids", reason8);
		t.Check("open/client-path-refused", !HidPathParse.OpenAllowed(c11 with
		{
			Path = "C:\\ProgramData\\x.bin"
		}, out string reason9) && reason9 == "path", reason9);
		t.Check("open/device-namespace-refused", !HidPathParse.OpenAllowed(c11 with
		{
			Path = "\\\\.\\PhysicalDrive0"
		}, out string reason10) && reason10 == "path", reason10);
		t.Check("identity/same-after-open", HidPathParse.SameIdentity(in c11, 2821, 6575, 65394, 161, 65, 65, 0));
		t.Check("identity/pid-changed", !HidPathParse.SameIdentity(in c11, 2821, 6387, 65394, 161, 65, 65, 0));
		t.Check("identity/usage-changed", !HidPathParse.SameIdentity(in c11, 2821, 6575, 1, 6, 65, 65, 0));
		t.Check("identity/caps-changed", !HidPathParse.SameIdentity(in c11, 2821, 6575, 65394, 161, 65, 64, 0));
	}

	private static void CapsAndPadding(RgbTest t)
	{
		t.Check("caps/aura-65-accepted", HidPathParse.LengthWithin(65, 65));
		t.Check("caps/aura-64-refused", !HidPathParse.LengthWithin(64, 65));
		t.Check("caps/1024-accepted", HidPathParse.LengthWithin(1024, 65));
		t.Check("caps/1025-refused", !HidPathParse.LengthWithin(1025, 65));
		t.Check("caps/fusion2-64-accepted", HidPathParse.LengthWithin(64, 64) && !HidPathParse.LengthWithin(63, 64));
		t.Check("caps/mystic761-727-accepted", HidPathParse.LengthWithin(727, 727) && !HidPathParse.LengthWithin(726, 727));
		t.Check("caps/usable-bounds", !HidPathParse.CapsLenUsable(0) && HidPathParse.CapsLenUsable(1) && HidPathParse.CapsLenUsable(1024) && !HidPathParse.CapsLenUsable(1025) && !HidPathParse.CapsLenUsable(-1));
		byte[] array = new byte[1024];
		t.Check("pad/aura-ec82-ok", HidPathParse.PadReport(new byte[2] { 236, 130 }, 65, array));
		t.Hex("pad/aura-ec82-65", "EC 82" + Zeros(63), array.AsSpan(0, 65));
		Array.Fill(array, (byte)170);
		t.Check("pad/fusion2-cc60-ok", HidPathParse.PadReport(new byte[4] { 204, 96, 0, 0 }, 64, array));
		t.Hex("pad/fusion2-cc60-64", "CC 60 00 00" + Zeros(60), array.AsSpan(0, 64));
		t.Eq("pad/beyond-caps-untouched", (byte)170, array[64]);
		byte[] array2 = FromHex("52 01 00 00 00 08 00 00 00 80 00 01 00 00 00 2A 00 00 00 80 00 01 00 00 00 2A 00 00 00 80 00 01 00 00 00 29 00 00 00 80 00 28 01 00 00 00 29 00 00 00 80 00 28 01 00 00 00 29 00 00 00 82 00 78 01 00 00 00 28 00 00 00 80 00 25 00 00 00 A9 00 00 00 BF 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 2A 00 00 00 80 00 00");
		t.Eq("pad/mystic-v3a-spec-sha", "fc634418e7f468339f3242eb67d2743c563b9e9be248e54dc44ae6fb8524fb36", Convert.ToHexString(SHA256.HashData(array2)).ToLowerInvariant());
		Array.Fill(array, (byte)85);
		bool flag = HidPathParse.PadReport(array2, 725, array);
		t.Check("pad/mystic-v3a-to-725", flag && array.AsSpan(0, 185).SequenceEqual(array2) && array.AsSpan(185, 540).IndexOfAnyExcept<byte>(0) < 0 && array[725] == 85);
		byte[] array3 = new byte[1024];
		Array.Fill(array3, (byte)119);
		t.Check("pad/refuse-longer-than-caps", !HidPathParse.PadReport(new byte[66], 65, array3) && array3[0] == 119);
		t.Check("pad/refuse-empty", !HidPathParse.PadReport(ReadOnlySpan<byte>.Empty, 65, array3) && array3[0] == 119);
		t.Check("pad/refuse-caps-over-1024", !HidPathParse.PadReport(new byte[1] { 1 }, 1025, new byte[2048]));
		t.Check("pad/refuse-caps-zero", !HidPathParse.PadReport(new byte[1] { 1 }, 0, array3) && array3[0] == 119);
		t.Check("pad/refuse-short-destination", !HidPathParse.PadReport(new byte[1] { 1 }, 65, new byte[64]));
	}

	private static void Ioctl(RgbTest t)
	{
		t.Eq("ioctl/get-feature-code", 721298u, 721298u);
		t.Eq("ioctl/ctl-code-derivation", 721298u, HidPathParse.CtlCode(11u, 100u, 2u, 0u));
		t.Check("ioctl/get-input-report-code", 721314 == HidPathParse.CtlCode(11u, 104u, 2u, 0u));
		t.Check("ioctl/set-feature-differs", HidPathParse.CtlCode(11u, 100u, 1u, 0u) == 721297 && HidPathParse.CtlCode(11u, 100u, 1u, 0u) != 721298);
	}

	private static void TransferCore(RgbTest t)
	{
		FakeHidIo fakeHidIo = new FakeHidIo();
		HidTransferCore hidTransferCore = new HidTransferCore(fakeHidIo, 65, 65, 0, "t-write");
		t.Check("core/write-ok", hidTransferCore.Write(new byte[2] { 236, 176 }));
		t.Check("core/write-one-begin-caps-length", fakeHidIo.Begins.Count == 1 && fakeHidIo.Begins[0].Kind == HidIoKind.Write && fakeHidIo.Begins[0].Length == 65);
		t.Hex("core/write-bytes-padded", "EC B0" + Zeros(63), fakeHidIo.Begins[0].Bytes);
		t.Eq("core/write-waits-none-when-sync", 0, fakeHidIo.WaitArgs.Count);
		FakeHidIo fakeHidIo2 = new FakeHidIo();
		fakeHidIo2.Results.Enqueue((true, 64, null));
		HidTransferCore hidTransferCore2 = new HidTransferCore(fakeHidIo2, 65, 65, 0, "t-short");
		t.Check("core/write-short-is-false", !hidTransferCore2.Write(new byte[2] { 236, 130 }) && fakeHidIo2.Begins.Count == 1);
		FakeHidIo fakeHidIo3 = new FakeHidIo();
		fakeHidIo3.Starts.Enqueue(HidIoStart.Pending);
		fakeHidIo3.Waits.Enqueue(item: false);
		fakeHidIo3.Waits.Enqueue(item: true);
		fakeHidIo3.Results.Enqueue((false, 0, null));
		HidTransferCore hidTransferCore3 = new HidTransferCore(fakeHidIo3, 65, 65, 0, "t-wto");
		bool flag = hidTransferCore3.Write(new byte[2] { 236, 64 });
		t.Check("core/write-timeout-false", !flag);
		t.Check("core/write-timeout-cancel-once-no-retry", fakeHidIo3.Cancels == 1 && fakeHidIo3.Begins.Count == 1 && hidTransferCore3.IoCalls == 1);
		t.Eq("core/write-timeout-is-500ms", 500 + "," + 1000, string.Join(",", fakeHidIo3.WaitArgs));
		t.Check("core/write-timeout-not-stuck", !hidTransferCore3.Stuck);
		FakeHidIo fakeHidIo4 = new FakeHidIo();
		fakeHidIo4.Starts.Enqueue(HidIoStart.Pending);
		fakeHidIo4.Waits.Enqueue(item: false);
		fakeHidIo4.Waits.Enqueue(item: true);
		fakeHidIo4.Results.Enqueue((true, 65, null));
		HidTransferCore hidTransferCore4 = new HidTransferCore(fakeHidIo4, 65, 65, 0, "t-late");
		t.Check("core/write-completed-during-cancel-ok", hidTransferCore4.Write(new byte[2] { 236, 64 }) && fakeHidIo4.Cancels == 1);
		FakeHidIo fakeHidIo5 = new FakeHidIo();
		fakeHidIo5.Starts.Enqueue(HidIoStart.Failed);
		HidTransferCore hidTransferCore5 = new HidTransferCore(fakeHidIo5, 65, 65, 0, "t-fail");
		t.Check("core/write-start-failed", !hidTransferCore5.Write(new byte[2] { 236, 64 }) && fakeHidIo5.Cancels == 0 && fakeHidIo5.WaitArgs.Count == 0);
		HidTransferCore hidTransferCore6 = new HidTransferCore(new FakeHidIo(), 65, 65, 0, "t-long");
		t.Check("core/write-longer-than-caps-no-io", !hidTransferCore6.Write(new byte[66]) && hidTransferCore6.IoCalls == 0);
		RgbSelftestRunner.Capture.Clear();
		FakeHidIo fakeHidIo6 = new FakeHidIo();
		fakeHidIo6.Starts.Enqueue(HidIoStart.Pending);
		fakeHidIo6.Waits.Enqueue(item: false);
		fakeHidIo6.Waits.Enqueue(item: false);
		HidTransferCore hidTransferCore7 = new HidTransferCore(fakeHidIo6, 65, 65, 0, "t-stuck");
		t.Check("core/stuck-write-false", !hidTransferCore7.Write(new byte[2] { 236, 64 }) && hidTransferCore7.Stuck);
		byte[] array = new byte[65];
		t.Check("core/stuck-no-further-io", hidTransferCore7.Read(array, 100) == -1 && !hidTransferCore7.Write(new byte[1] { 236 }) && hidTransferCore7.GetFeature(array) == -1 && !hidTransferCore7.SetFeature(new byte[1] { 1 }) && fakeHidIo6.Begins.Count == 1 && fakeHidIo6.SetFeatures.Count == 0);
		t.Eq("core/stuck-logged-once", 1, RgbSelftestRunner.Capture.Count("did not complete after cancel"));
		hidTransferCore7.Dispose();
		t.Check("core/stuck-memory-kept-on-dispose", fakeHidIo6.Closes == 1 && fakeHidIo6.ClosedFreeMemory == false);
		FakeHidIo fakeHidIo7 = new FakeHidIo();
		fakeHidIo7.Results.Enqueue((true, 65, FromHex("EC 02 41 55 4C 41 33 2D 41 52 33 32 2D 30 32 30 37 20" + Zeros(47))));
		HidTransferCore hidTransferCore8 = new HidTransferCore(fakeHidIo7, 65, 65, 0, "t-read");
		byte[] array2 = new byte[65];
		int actual = hidTransferCore8.Read(array2, 250);
		t.Eq("core/read-aura-v1-count", 65, actual);
		t.Hex("core/read-aura-v1-bytes", "EC 02 41 55 4C 41 33 2D 41 52 33 32 2D 30 32 30 37 20", array2.AsSpan(0, 18));
		t.Check("core/read-caps-length", fakeHidIo7.Begins.Count == 1 && fakeHidIo7.Begins[0].Kind == HidIoKind.Read && fakeHidIo7.Begins[0].Length == 65);
		FakeHidIo fakeHidIo8 = new FakeHidIo();
		fakeHidIo8.Starts.Enqueue(HidIoStart.Pending);
		fakeHidIo8.Waits.Enqueue(item: false);
		fakeHidIo8.Waits.Enqueue(item: true);
		fakeHidIo8.Results.Enqueue((false, 0, null));
		HidTransferCore hidTransferCore9 = new HidTransferCore(fakeHidIo8, 65, 65, 0, "t-rto");
		t.Eq("core/read-timeout-minus-one", -1, hidTransferCore9.Read(new byte[65], 250));
		t.Check("core/read-timeout-one-begin-one-cancel", fakeHidIo8.Begins.Count == 1 && fakeHidIo8.Cancels == 1 && fakeHidIo8.WaitArgs[0] == 250);
		FakeHidIo fakeHidIo9 = new FakeHidIo();
		fakeHidIo9.Starts.Enqueue(HidIoStart.Pending);
		fakeHidIo9.Waits.Enqueue(item: true);
		HidTransferCore hidTransferCore10 = new HidTransferCore(fakeHidIo9, 65, 65, 0, "t-clamp");
		hidTransferCore10.Read(new byte[65], 99999);
		hidTransferCore10.Read(new byte[65], -5);
		t.Eq("core/read-timeout-clamped", 5000, fakeHidIo9.WaitArgs[0]);
		HidTransferCore hidTransferCore11 = new HidTransferCore(new FakeHidIo(), 65, 65, 0, "t-over");
		byte[] array3 = new byte[64];
		t.Eq("core/read-longer-than-buffer-honest-count", 65, hidTransferCore11.Read(array3, 100));
		HidTransferCore hidTransferCore12 = new HidTransferCore(new FakeHidIo(), 2000, 2000, 2000, "t-caps");
		t.Check("core/caps-over-1024-no-io", hidTransferCore12.Read(new byte[65], 10) == -1 && !hidTransferCore12.Write(new byte[1] { 1 }) && !hidTransferCore12.SetFeature(new byte[1] { 1 }) && hidTransferCore12.IoCalls == 0);
		FakeHidIo fakeHidIo10 = new FakeHidIo();
		fakeHidIo10.Results.Enqueue((true, 185, new byte[3] { 82, 1, 255 }));
		fakeHidIo10.Results.Enqueue((true, 186, null));
		HidTransferCore hidTransferCore13 = new HidTransferCore(fakeHidIo10, 0, 0, 725, "t-getf");
		byte[] array4 = new byte[200];
		array4[0] = 82;
		t.Eq("core/getfeature-185", 185, hidTransferCore13.GetFeature(array4));
		t.Check("core/getfeature-ioctl-caller-length", fakeHidIo10.Begins[0].Kind == HidIoKind.GetFeature && fakeHidIo10.Begins[0].Length == 200 && fakeHidIo10.Begins[0].Bytes[0] == 82 && fakeHidIo10.Begins[0].Bytes.Skip(1).All((byte b) => b == 0));
		t.Hex("core/getfeature-reply-copied", "52 01 FF", array4.AsSpan(0, 3));
		t.Eq("core/getfeature-186-raw", 186, hidTransferCore13.GetFeature(array4));
		FakeHidIo fakeHidIo11 = new FakeHidIo();
		fakeHidIo11.Results.Enqueue((false, 0, null));
		HidTransferCore hidTransferCore14 = new HidTransferCore(fakeHidIo11, 0, 0, 64, "t-getf-fail");
		t.Check("core/getfeature-fail-minus-one", hidTransferCore14.GetFeature(new byte[64]) == -1 && fakeHidIo11.Begins.Count == 1);
		t.Check("core/getfeature-over-1024-no-io", hidTransferCore14.GetFeature(new byte[1025]) == -1 && fakeHidIo11.Begins.Count == 1);
		HidTransferCore hidTransferCore15 = new HidTransferCore(new FakeHidIo(), 65, 65, 0, "t-nofeat");
		t.Check("core/getfeature-no-feature-caps", hidTransferCore15.GetFeature(new byte[64]) == -1 && hidTransferCore15.IoCalls == 0);
		FakeHidIo fakeHidIo12 = new FakeHidIo();
		fakeHidIo12.Results.Enqueue((true, 2, new byte[2] { 9, 241 }));
		fakeHidIo12.Results.Enqueue((false, 0, null));
		HidTransferCore hidTransferCore16 = new HidTransferCore(fakeHidIo12, 65, 353, 32, "t-geti");
		byte[] array5 = new byte[65];
		array5[0] = 9;
		t.Eq("core/getinput-ez120", 2, hidTransferCore16.GetInputReport(array5));
		t.Check("core/getinput-own-ioctl-caller-length", fakeHidIo12.Begins[0].Kind == HidIoKind.GetInputReport && fakeHidIo12.Begins[0].Length == 65 && fakeHidIo12.Begins[0].Bytes[0] == 9 && fakeHidIo12.Begins[0].Bytes.Skip(1).All((byte b) => b == 0));
		t.Hex("core/getinput-reply-copied", "09 F1", array5.AsSpan(0, 2));
		t.Check("core/getinput-fail-minus-one", hidTransferCore16.GetInputReport(array5) == -1 && fakeHidIo12.Begins.Count == 2);
		HidTransferCore hidTransferCore17 = new HidTransferCore(new FakeHidIo(), 0, 0, 32, "t-noin");
		t.Check("core/getinput-no-input-caps", hidTransferCore17.GetInputReport(new byte[65]) == -1 && hidTransferCore17.IoCalls == 0);
		FakeHidIo fakeHidIo13 = new FakeHidIo();
		HidTransferCore hidTransferCore18 = new HidTransferCore(fakeHidIo13, 0, 0, 725, "t-setf");
		byte[] array6 = FromHex("52 01 00 00 00 08 00 00 00 80 00 01 00 00 00 2A 00 00 00 80 00 01 00 00 00 2A 00 00 00 80 00 01 00 00 00 29 00 00 00 80 00 28 01 00 00 00 29 00 00 00 80 00 28 01 00 00 00 29 00 00 00 82 00 78 01 00 00 00 28 00 00 00 80 00 25 00 00 00 A9 00 00 00 BF 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 28 00 00 00 80 00 01 00 00 00 2A 00 00 00 80 00 00");
		t.Check("core/setfeature-mystic-ok", hidTransferCore18.SetFeature(array6));
		t.Check("core/setfeature-mystic-padded-725", fakeHidIo13.SetFeatures.Count == 1 && fakeHidIo13.SetFeatures[0].Length == 725 && fakeHidIo13.SetFeatures[0].Bytes.AsSpan(0, 185).SequenceEqual(array6) && fakeHidIo13.SetFeatures[0].Bytes.Skip(185).All((byte b) => b == 0));
		fakeHidIo13.SetFeatureOk = false;
		fakeHidIo13.SetFeatureError = 31;
		t.Check("core/setfeature-failure-false-once", !hidTransferCore18.SetFeature(array6) && fakeHidIo13.SetFeatures.Count == 2);
		t.Check("core/setfeature-error-details", RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("device=t-setf report=0x52 logical_len=185 hid_len=725 win32=31", StringComparison.Ordinal)));
		hidTransferCore18.SetFeature(array6);
		t.Eq("core/setfeature-error-logged-once", 1, RgbSelftestRunner.Capture.Count("device=t-setf report=0x52"));
		FakeHidIo fakeHidIo14 = new FakeHidIo();
		new HidTransferCore(fakeHidIo14, 0, 0, 64, "t-fusion").SetFeature(new byte[4] { 204, 96, 0, 0 });
		t.Hex("core/setfeature-fusion2-cc60", "CC 60 00 00" + Zeros(60), fakeHidIo14.SetFeatures[0].Bytes);
		FakeHidIo fakeHidIo15 = new FakeHidIo();
		HidTransferCore hidTransferCore19 = new HidTransferCore(fakeHidIo15, 65, 65, 64, "t-dispose");
		hidTransferCore19.Dispose();
		hidTransferCore19.Dispose();
		t.Check("core/dispose-frees-once", fakeHidIo15.Closes == 1 && fakeHidIo15.ClosedFreeMemory == true);
		t.Check("core/after-dispose-no-io", !hidTransferCore19.Write(new byte[1] { 236 }) && hidTransferCore19.Read(new byte[65], 1) == -1 && fakeHidIo15.Begins.Count == 0);
	}

	private static void PortOverCore(RgbTest t)
	{
		HidCandidate info = C(2821, 6575, 2, 65394, 161, "{6f1e2d3c-4b5a-4978-8a9b-0c1d2e3f4a5b}") with
		{
			InputLen = 65,
			OutputLen = 65
		};
		FakeHidIo fakeHidIo = new FakeHidIo();
		fakeHidIo.Starts.Enqueue(HidIoStart.Pending);
		fakeHidIo.Waits.Enqueue(item: false);
		fakeHidIo.Waits.Enqueue(item: true);
		fakeHidIo.Results.Enqueue((false, 0, null));
		HidPort hidPort = new HidPort(new CoreBackend(info, new HidTransferCore(fakeHidIo, 65, 65, 0, "p-to")), new ReadIdentityPolicy(), new HoldGate(), new FakeClock(1000000L), "aura:19af:0");
		TxResult actual = hidPort.ReadMatching(new byte[65], (ReadOnlySpan<byte> rep) => rep.Length > 1 && rep[1] == 48, 500, 8, out var _);
		t.Eq("port/timeout-result", TxResult.Timeout, actual);
		t.Check("port/timeout-not-a-failure", hidPort.Health == DeviceHealthState.Unknown && fakeHidIo.Begins.Count == 1 && fakeHidIo.Cancels == 1, hidPort.Health.ToString() + " begins " + fakeHidIo.Begins.Count);
		FakeHidIo fakeHidIo2 = new FakeHidIo();
		fakeHidIo2.Results.Enqueue((true, 65, FromHex("EC 02 41 55 4C 41 33 2D 41 52 33 32 2D 30 32 30 37 20" + Zeros(47))));
		fakeHidIo2.Results.Enqueue((true, 65, FromHex("EC 30 00 00 1E 9F 01 01 00 00 78 3C" + Zeros(53))));
		HidPort hidPort2 = new HidPort(new CoreBackend(info, new HidTransferCore(fakeHidIo2, 65, 65, 0, "p-gv4")), new ReadIdentityPolicy(), new HoldGate(), new FakeClock(1000000L), "aura:19af:0");
		byte[] array = new byte[65];
		TxResult txResult = hidPort2.ReadMatching(array, (ReadOnlySpan<byte> rep) => rep.Length > 1 && rep[0] == 236 && rep[1] == 48, 500, 8, out var count2);
		t.Check("port/gv4-discard-then-accept", txResult == TxResult.Ok && count2 == 65 && fakeHidIo2.Begins.Count == 2 && hidPort2.IdentityExchanges == 1, txResult.ToString() + " count " + count2 + " begins " + fakeHidIo2.Begins.Count);
		t.Hex("port/gv4-config-table-start", "1E 9F 01 01 00 00 78 3C", array.AsSpan(4, 8));
	}

	private static string P(ushort vid, ushort pid, int mi, string suffix = "")
	{
		return "\\\\?\\HID#VID_" + vid.ToString("X4") + "&PID_" + pid.ToString("X4") + ((mi >= 0) ? ("&MI_" + mi.ToString("X2")) : "") + "#7&1a2b3c4d&0&000" + ((suffix.Length > 0) ? suffix : "0") + "#{4d1e55b2-f16f-11cf-88cb-001111000030}";
	}

	private static HidCandidate C(ushort vid, ushort pid, int mi, ushort usagePage, ushort usage, string container, string serial = "", string suffix = "")
	{
		return new HidCandidate(P(vid, pid, mi, suffix + (usagePage & 0xF).ToString("X")), vid, pid, mi, usagePage, usage, 65, 65, 0, container, serial);
	}

	private static string Zeros(int n)
	{
		if (n > 0)
		{
			return string.Concat(Enumerable.Repeat(" 00", n));
		}
		return "";
	}

	private static byte[] FromHex(string hex)
	{
		return (from h in hex.Split(' ', StringSplitOptions.RemoveEmptyEntries)
			select Convert.ToByte(h, 16)).ToArray();
	}
}
