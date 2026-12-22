using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class S40GIdentitySuite : IRgbSelftestSuite
{
	private sealed class Source : IS40GIdentitySource
	{
		internal readonly FakeClock Clock = new FakeClock(1000000L);

		internal readonly List<Io> Ios = new List<Io>();

		internal int Count = 1;

		internal int Enumerations;

		internal int Opens;

		private readonly string _mode;

		internal Source(string mode = "good")
		{
			_mode = mode;
		}

		public IReadOnlyList<string> Candidates(out string result)
		{
			Enumerations++;
			result = "enumerated";
			return (from i in Enumerable.Range(0, Count)
				select "SCSI#Disk&Ven_NVMe&Prod_XPG_SPECTRIX_S40#private-device#{53f56307}" + i).ToArray();
		}

		public IS40GIdentityIo? Open(string candidate, out string result)
		{
			Opens++;
			result = "opened";
			Io io = new Io(_mode, Clock);
			Ios.Add(io);
			return io;
		}
	}

	private sealed class Io : IS40GIdentityIo, IDisposable
	{
		internal readonly List<S40GRequest> Calls = new List<S40GRequest>();

		internal int VendorReads;

		internal bool Disposed;

		private readonly string _mode;

		private readonly FakeClock _clock;

		private readonly Dictionary<int, int> _registerReads = new Dictionary<int, int>();

		internal Io(string mode, FakeClock clock)
		{
			_mode = mode;
			_clock = clock;
		}

		public S40GReply Execute(S40GRequest request)
		{
			Calls.Add(request);
			if (!S40GIdentityProtocol.Allowed(request))
			{
				throw new InvalidOperationException("Fixture received a forbidden command");
			}
			byte[] array = request.Buffer.ToArray();
			int returned = array.Length;
			if (request.Ioctl == 2954240 && S40GIdentityProtocol.U32(array, 0) == 0)
			{
				S40GIdentityProtocol.Put(array, 0, 36u);
				S40GIdentityProtocol.Put(array, 4, (_mode == "descriptor_size") ? uint.MaxValue : 256u);
				S40GIdentityProtocol.Put(array, 16, (_mode == "descriptor_offset") ? uint.MaxValue : 40u);
				S40GIdentityProtocol.Put(array, 20, 80u);
				S40GIdentityProtocol.Put(array, 28, (_mode == "bus") ? 11u : 17u);
				Encoding.ASCII.GetBytes((_mode == "model") ? "XPG SPECTRIX S20G" : "XPG SPECTRIX S40G").CopyTo(array, 40);
				Encoding.ASCII.GetBytes("VB411D4B").CopyTo(array, 80);
			}
			else if (request.Ioctl == 2954240)
			{
				S40GIdentityProtocol.Put(array, 0, 48u);
				S40GIdentityProtocol.Put(array, 4, 48u);
				S40GIdentityProtocol.Put(array, 24, (_mode == "effects_offset") ? uint.MaxValue : 40u);
				byte[] b = array;
				S40GIdentityProtocol.Put(b, 1048, _mode switch
				{
					"effects_unsupported" => 0u, 
					"effects_mutating" => 3u, 
					"effects_restrictive" => 65537u, 
					_ => 1u, 
				});
				if (_mode == "effects_short")
				{
					returned = 100;
				}
			}
			else
			{
				VendorReads++;
				if (_mode == "timeout")
				{
					return new S40GReply(Ok: false, Array.Empty<byte>(), 0, "timeout_cancel_pending");
				}
				if (_mode == "budget" && VendorReads == 3)
				{
					_clock.Advance(12000L);
				}
				S40GIdentityProtocol.Put(array, 16, (!(_mode == "status")) ? 1u : 2u);
				if (_mode == "error")
				{
					S40GIdentityProtocol.Put(array, 20, 1u);
				}
				if (_mode == "reply_offset")
				{
					S40GIdentityProtocol.Put(array, 52, 212u);
				}
				if (_mode == "nvme_error")
				{
					array[156] = 2;
				}
				if (_mode == "short")
				{
					returned = 208;
				}
				uint num = S40GIdentityProtocol.U32(array, 128) >> 16;
				int num2 = (int)((num >> 8) | ((num & 0xFF) << 8));
				_registerReads.TryGetValue(num2, out var value);
				_registerReads[num2] = value + 1;
				array[208] = ((num2 >= 7168) ? ((byte)(num2 - 7168 + 1)) : Encoding.ASCII.GetBytes("AUDA0-E6K5-0101\0\0")[num2 - 4096]);
				if (value == 1 && ((_mode == "unstable_name" && num2 == 4096) || (_mode == "unstable_config" && num2 == 7168)))
				{
					array[208] ^= 1;
				}
			}
			return new S40GReply(Ok: true, array, returned, "ok");
		}

		public void Dispose()
		{
			Disposed = true;
		}
	}

	private const string Alias = "SCSI#Disk&Ven_NVMe&Prod_XPG_SPECTRIX_S40#private-device#{53f56307}";

	public string Name => "s40g-identity";

	public int Order => 73;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Requests(t);
		Admission(t);
		Capture(t);
		Deadline(t);
		int constructed = RgbHardwareGuard.Constructed;
		int blockedAttempts = RgbHardwareGuard.BlockedAttempts;
		string text = S40GIdentityDiagnostic.Run(() => true, new FakeClock(1000000L), (string _) =>
		{
			throw new InvalidOperationException();
		});
		t.Check("isolation/default-production-factory-inert", text.Contains("selftest_inert") && RgbHardwareGuard.Constructed == constructed && RgbHardwareGuard.BlockedAttempts == blockedAttempts);
	}

	private static void Requests(RgbTest t)
	{
		S40GRequest s40GRequest = S40GIdentityProtocol.Read(7231);
		t.Check("protocol/upstream-fa-byte-layout", s40GRequest.Ioctl == 3003328 && s40GRequest.InputLength == 216 && S40GIdentityProtocol.U32(s40GRequest.Buffer, 4) == 84 && s40GRequest.Buffer[80] == 250 && S40GIdentityProtocol.U32(s40GRequest.Buffer, 128) == 1058799822 && S40GIdentityProtocol.U32(s40GRequest.Buffer, 132) == 2165309441u && S40GIdentityProtocol.U32(s40GRequest.Buffer, 32) == 0 && S40GIdentityProtocol.U32(s40GRequest.Buffer, 36) == 1 && S40GIdentityProtocol.Allowed(s40GRequest));
		ushort[] array = new ushort[4] { 4096, 4111, 7168, 7231 };
		for (int i = 0; i < array.Length; i++)
		{
			ushort reg = array[i];
			t.Check("protocol/identity-window/" + reg.ToString("X4"), S40GIdentityProtocol.Allowed(S40GIdentityProtocol.Read(reg)));
		}
		array = new ushort[8] { 0, 4112, 7232, 32768, 32800, 32928, 33017, 33024 };
		for (int i = 0; i < array.Length; i++)
		{
			ushort reg2 = array[i];
			bool ok = false;
			try
			{
				S40GIdentityProtocol.Read(reg2);
			}
			catch (ArgumentOutOfRangeException)
			{
				ok = true;
			}
			t.Check("protocol/control-and-foreign-refused/" + reg2.ToString("X4"), ok);
		}
		int[] array2 = new int[12]
		{
			12, 32, 36, 48, 52, 56, 80, 84, 120, 128,
			132, 208
		};
		for (int i = 0; i < array2.Length; i++)
		{
			int num = array2[i];
			byte[] array3 = s40GRequest.Buffer.ToArray();
			array3[num] ^= 1;
			t.Check("protocol/any-unexpected-command-field-refused/" + num, !S40GIdentityProtocol.Allowed(new S40GRequest(s40GRequest.Ioctl, array3, array3.Length)));
		}
		S40GRequest s40GRequest2 = S40GIdentityProtocol.Effects();
		t.Check("protocol/capability-is-standard-property-log05", s40GRequest2.Ioctl == 2954240 && S40GIdentityProtocol.U32(s40GRequest2.Buffer, 0) == 49 && S40GIdentityProtocol.U32(s40GRequest2.Buffer, 16) == 5 && S40GIdentityProtocol.U32(s40GRequest2.Buffer, 28) == 4096 && S40GIdentityProtocol.Allowed(s40GRequest2));
		t.Check("protocol/other-ioctl-refused", !S40GIdentityProtocol.Allowed(new S40GRequest(1u, s40GRequest.Buffer, s40GRequest.InputLength)));
	}

	private static void Admission(RgbTest t)
	{
		t.Check("candidate/exact-positive", S40GIdentityProtocol.Candidate("SCSI#Disk&Ven_NVMe&Prod_XPG_SPECTRIX_S40#private-device#{53f56307}"));
		string[] array = new string[6]
		{
			"\\\\.\\PhysicalDrive0",
			"SCSI#Disk&Ven_NVMe&Prod_XPG_SPECTRIX_S40#private-device#{53f56307}".Replace("S40#", "S40G2#"),
			"SCSI#Disk&Ven_NVMe&Prod_XPG_SPECTRIX_S40#private-device#{53f56307}".Replace("NVMe", "SATA"),
			"SCSI#Disk&Ven_NVMe&Prod_XPG_SPECTRIX_S40#private-device#{53f56307}\\file",
			"SCSI#Disk&Ven_NVMe&Prod_XPG_SPECTRIX_S40#private-device#{53f56307}".Replace("private-device", "..\\private"),
			"SCSI#Disk&Ven_NVMe&Prod_XPG_SPECTRIX_S40#private-device#{53f56307}".Replace("Prod_XPG", "Prod_OTHER")
		};
		for (int i = 0; i < array.Length; i++)
		{
			t.Check("candidate/refuse/" + i, !S40GIdentityProtocol.Candidate(array[i]));
		}
		string[] array2 = new string[9] { "model", "bus", "descriptor_offset", "descriptor_size", "effects_short", "effects_offset", "effects_unsupported", "effects_mutating", "effects_restrictive" };
		foreach (string text in array2)
		{
			Source source = new Source(text);
			List<string> list = new List<string>();
			S40GIdentityDiagnostic.Run(source, () => true, source.Clock, list.Add);
			t.Check("admission/" + text + "/zero-vendor-read", source.Ios.Single().VendorReads == 0 && source.Ios.Single().Disposed && list.All((string l) => !l.Contains("private-device")));
		}
		Source source2 = new Source();
		string text2 = S40GIdentityDiagnostic.Run(source2, () => false, source2.Clock, (string _) =>
		{
		});
		t.Check("admission/no-owner-gate-no-enumeration", source2.Enumerations == 0 && source2.Opens == 0 && text2.Contains("held"));
	}

	private static void Capture(RgbTest t)
	{
		Source source = new Source();
		List<string> list = new List<string>();
		string text = S40GIdentityDiagnostic.Run(source, () => true, source.Clock, list.Add);
		t.Check("capture/name-and-full-config-repeated", source.Ios.Single().VendorReads == 160 && source.Ios.Single().Calls.Count == 162 && Enumerable.Count(list, (string l) => l.Contains("consistent=true")) == 2 && list.Any((string l) => l.Contains("range=1C00-1C3F bytes_first=64 bytes_second=64")) && list.Any((string l) => l.Contains("range=1000-100F bytes_first=16 bytes_second=16")) && text.Contains("vendor_reads=160"));
		t.Check("capture/every-command-policy-checked-and-no-secret", source.Ios.Single().Calls.All(S40GIdentityProtocol.Allowed) && list.All((string l) => l.Length < 1024 && !l.Contains("private-device") && !l.Contains("serial") && l.Contains("data_writes=0 control_supported=false")));
		string[] array = new string[10] { "status", "error", "short", "reply_offset", "nvme_error", "timeout", "unstable_name", "unstable_config", "held", "budget" };
		foreach (string mode in array)
		{
			Source s = new Source(mode);
			List<string> list2 = new List<string>();
			S40GIdentityDiagnostic.Run(s, () => mode != "held" || s.Ios.Count == 0 || s.Ios[0].VendorReads < 3, s.Clock, list2.Add);
			int num2;
			if (mode == "unstable_config")
			{
				num2 = 160;
			}
			else
			{
				int num3;
				if (mode == "unstable_name")
				{
					num3 = 32;
				}
				else
				{
					string text2 = mode;
					bool flag = ((text2 == "held" || text2 == "budget") ? true : false);
					num3 = ((!flag) ? 1 : 3);
				}
				num2 = num3;
			}
			int num4 = num2;
			t.Check("capture/" + mode + "/stop-on-first-evidence-failure", s.Ios.Single().VendorReads == num4 && s.Ios.Single().Disposed && list2.Any((string l) => l.Contains("consistent=false")) && !list2.Any((string l) => l.Contains("result=complete")));
		}
		Source source2 = new Source
		{
			Count = 4
		};
		List<string> list3 = new List<string>();
		S40GIdentityDiagnostic.Run(source2, () => true, source2.Clock, list3.Add);
		t.Check("capture/two-candidate-cap", source2.Opens == 2 && source2.Ios.Sum((Io x) => x.VendorReads) == 320);
	}

	private static void Deadline(RgbTest t)
	{
		string[] array = new string[4] { "immediate", "completion", "cancelled", "pending" };
		foreach (string mode in array)
		{
			List<string> steps = new List<string>();
			int waits = 0;
			RgbNativeIoState rgbNativeIoState = new RgbNativeIoState();
			S40GCompletion s40GCompletion = S40GDeadline.Complete(mode == "immediate", (int ms) =>
			{
				steps.Add("wait" + ms);
				waits++;
				return mode == "completion" || (mode == "cancelled" && waits == 2);
			}, () =>
			{
				steps.Add("cancel");
			}, rgbNativeIoState);
			string text = mode;
			string text2;
			if (text == "immediate")
			{
				text2 = "";
			}
			else
			{
				text2 = ((!(text == "completion")) ? "wait1500,cancel,wait100" : "wait1500");
			}
			string text3 = text2;
			t.Check("deadline/" + mode + "/bounded-lifetime-decision", string.Join(",", steps) == text3 && s40GCompletion == (S40GCompletion)((mode == "pending") ? 2 : ((mode == "cancelled") ? 1 : 0)));
			t.Check("deadline/" + mode + "/only-unconfirmed-native-request-prevents-quiescence", rgbNativeIoState.Unsettled == (mode == "pending"));
		}
	}
}
