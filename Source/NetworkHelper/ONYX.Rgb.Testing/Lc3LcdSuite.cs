using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ONYX.Rgb.Testing;

public sealed class Lc3LcdSuite : IRgbSelftestSuite
{
	private sealed class Rig : IRyujinLink, IDisposable
	{
		public readonly List<byte[]> Sent = new List<byte[]>();

		public readonly List<byte[]> BulkBytes = new List<byte[]>();

		public readonly Queue<byte[]> Input = new Queue<byte[]>();

		public byte[] Config = new byte[14]
		{
			0, 0, 30, 0, 0, 0, 30, 20, 0, 0,
			0, 0, 30, 20
		};

		public int FreeKb = 32488;

		public int Reads;

		public bool EarlyNotification;

		public bool BadChunkAck;

		public bool IgnoreConfig;

		public bool FailSend;

		public bool ConfigAckOnly;

		public bool WrongOperation;

		public bool WrongCommitOperation;

		public bool ShortLengthReply;

		public bool ThrowDiagnosticSend;

		public byte[]? DiagnosticD0;

		public byte[]? DiagnosticDd;

		public byte RejectCommand;

		public byte OmitCommand;

		public byte AckOnlyCommand;

		public byte ChunkAckStatus;

		public int ChunkDelayMs;

		public int CommitDelayMs;

		private byte[]? _delayed;

		private long _delayedAt;

		private long _now;

		public Lc3LcdSession Session()
		{
			return new Lc3LcdSession(this, () => _now);
		}

		public byte[]? Read(int timeoutMs)
		{
			Reads++;
			if (Input.Count > 0)
			{
				_now++;
				return Input.Dequeue();
			}
			if (_delayed != null && _delayedAt <= _now + timeoutMs)
			{
				_now = Math.Max(_now + 1, _delayedAt);
				byte[]? delayed = _delayed;
				_delayed = null;
				return delayed;
			}
			_now += timeoutMs;
			return null;
		}

		public bool Send(byte[] request)
		{
			Sent.Add((byte[])request.Clone());
			if (FailSend)
			{
				return false;
			}
			byte b = request[1];
			bool flag = ThrowDiagnosticSend;
			if (flag)
			{
				bool flag2 = ((b == 208 || b == 221) ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				throw new IOException();
			}
			if (b == OmitCommand)
			{
				return true;
			}
			byte[] array = Frame(236, (byte)(b & 0x7F), (b == RejectCommand) ? ((byte)2) : ((b == AckOnlyCommand) ? ((byte)1) : ((byte)0)));
			if (b == RejectCommand)
			{
				Input.Enqueue(array);
				return true;
			}
			byte[] array2 = null;
			switch (b)
			{
			case 129:
				WriteText(array, "ABLD4-S5F9-0101");
				break;
			case 130:
				WriteText(array, "AXLC2-S5F9-0104");
				break;
			case 133:
				WriteText(array, "AsusTek Computer Inc.");
				break;
			case 134:
				WriteText(array, "ROG STRIX LC III LCD");
				break;
			case 220:
				if (ConfigAckOnly)
				{
					array[2] = 1;
				}
				else
				{
					Array.Copy(Config, 0, array, 3, Config.Length);
				}
				break;
			case 208:
				if (DiagnosticD0 != null)
				{
					Array.Copy(DiagnosticD0, 0, array, 3, DiagnosticD0.Length);
				}
				break;
			case 221:
				if (DiagnosticDd != null)
				{
					Array.Copy(DiagnosticDd, 0, array, 3, DiagnosticDd.Length);
				}
				break;
			case 92:
				if (!IgnoreConfig)
				{
					Config = request.Skip(3).Take(14).ToArray();
				}
				break;
			case 241:
				array[3] = 1;
				array[4] = 232;
				array[5] = 126;
				array[8] = (byte)FreeKb;
				array[9] = (byte)(FreeKb >> 8);
				break;
			case 113:
				array2 = Frame(238, 18, 0);
				break;
			case 115:
				array2 = Frame(238, 19, 0, (byte)((WrongOperation || (WrongCommitOperation && request[2] == 255)) ? 1 : request[2]));
				break;
			case 127:
				if (ShortLengthReply)
				{
					array = new byte[3] { 236, 127, 0 };
				}
				else
				{
					array[3] = 0;
					array[4] = 16;
				}
				break;
			}
			if (array2 != null && b == 115 && request[2] == byte.MaxValue && CommitDelayMs > 0)
			{
				_delayed = array2;
				_delayedAt = _now + CommitDelayMs;
				array2 = null;
			}
			if (array2 != null && EarlyNotification)
			{
				Input.Enqueue(array2);
			}
			Input.Enqueue(array);
			if (array2 != null && !EarlyNotification)
			{
				Input.Enqueue(array2);
			}
			return true;
		}

		private static void WriteText(byte[] response, string value)
		{
			Array.Copy(Encoding.ASCII.GetBytes(value), 0, response, 3, value.Length);
		}

		public bool Bulk(byte[] bytes)
		{
			BulkBytes.Add((byte[])bytes.Clone());
			int num = (BadChunkAck ? (bytes.Length - 1) : bytes.Length);
			byte[] array = Frame(238, 20, ChunkAckStatus, (byte)num, (byte)(num >> 8));
			if (ChunkDelayMs > 0)
			{
				_delayed = array;
				_delayedAt = _now + ChunkDelayMs;
			}
			else
			{
				Input.Enqueue(array);
			}
			return true;
		}

		public void Dispose()
		{
		}
	}

	public string Name => "lc3-lcd";

	public int Order => 64;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Packets(t);
		ReadsAndSettings(t);
		Power(t);
		Monitoring(t);
		Upload(t);
		Animation(t);
		AnimationReadback(t);
		Failures(t);
	}

	private static string Hex(byte[] r, int count)
	{
		return BitConverter.ToString(r, 0, count).Replace('-', ' ');
	}

	private static byte[] Frame(params byte[] bytes)
	{
		byte[] array = new byte[65];
		Array.Copy(bytes, array, bytes.Length);
		return array;
	}

	private static void Packets(RgbTest t)
	{
		t.Check("exact-device-and-endpoint", (object)RyujinModel.ByPid(6991) == null);
		t.Check("jpeg-packets-as-documented", Hex(Lc3LcdProtocol.SelectJpeg(9), 6) == "EC 72 01 01 09 00" && Hex(Lc3LcdProtocol.StageJpeg(9), 11) == "EC 5D 00 01 11 01 09 00 00 05 00" && Hex(Lc3LcdProtocol.PlayJpeg(9), 6) == "EC 51 11 01 09 00" && Hex(Lc3LcdProtocol.JpegLength(13572), 7) == "EC 7F 02 04 35 00 00" && Lc3LcdProtocol.BeginUpload().Length == 65);
		byte[] array = new byte[14]
		{
			15, 66, 30, 67, 68, 69, 30, 20, 72, 73,
			74, 75, 30, 20
		};
		byte[] array2 = Lc3LcdProtocol.WriteBacklight(array, 60);
		t.Check("three-brightness-fields-and-unknown-bytes-preserved", Hex(array2, 17) == "EC 5C 01 0F 42 3C 43 44 45 3C 14 48 49 4A 4B 3C 14" && array[2] == 30 && array[6] == 30 && array[12] == 30 && array2.Skip(17).All((byte b) => b == 0));
		t.Check("lcd-only-command-allowlist", Lc3LcdProtocol.Allowed(array2) && Lc3LcdProtocol.Allowed(Lc3LcdProtocol.SelectJpeg(0)) && Lc3LcdProtocol.Allowed(Lc3LcdProtocol.SelectJpeg(9)) && !Lc3LcdProtocol.Allowed(Frame(236, 114, 1, 1, 10)) && !Lc3LcdProtocol.Allowed(Frame(236, 114, 1, 0, 6)) && !Lc3LcdProtocol.Allowed(Frame(236, 16, 170)) && !Lc3LcdProtocol.Allowed(Frame(236, 32)) && !Lc3LcdProtocol.Allowed(Frame(236, 127, 1, 16)) && !Lc3LcdProtocol.Allowed(Frame(236, 26)) && !Lc3LcdProtocol.Allowed(Frame(236, 92)) && !Lc3LcdProtocol.Allowed(Frame(236, 129, 1)) && !Lc3LcdProtocol.Allowed(new byte[64]));
		Lc3LcdProtocol.Disk disk = Lc3LcdProtocol.ParseDisk(Frame(236, 113, 0, 1, 232, 126, 0, 0, 144, 126, 0, 0, 32));
		t.Check("quota-as-documented-no-invented-slot-map", (object)disk != null && disk.TotalKb == 32488 && disk.FreeKb == 32400 && (object)Lc3LcdProtocol.ParseDisk(Frame(236, 113, 0, 1, 1, 0, 0, 0, 2)) == null && (object)Lc3LcdProtocol.ParseDisk(Frame(236, 113, 2, 1, 232, 126)) == null);
		byte[][] array3 = Lc3LcdProtocol.Chunks(new byte[4101]).ToArray();
		t.Check("final-bulk-chunk-unpadded", array3.Length == 2 && array3[0].Length == 4096 && array3[1].Length == 5);
		byte[] array4 = Jpeg();
		byte[] array5 = (byte[])array4.Clone();
		array5[9] = 1;
		array5[10] = 64;
		byte[] array6 = (byte[])array4.Clone();
		array6[3] = 194;
		byte[] f = array4.Take(array4.Length - 2).ToArray();
		t.Check("jpeg-only-exact-dimensions-baseline-and-size", Lc3LcdProtocol.ValidateJpeg(array4, out string reason) && !Lc3LcdProtocol.ValidateJpeg(array5, out string reason2) && reason2 == "bad_dims" && !Lc3LcdProtocol.ValidateJpeg(array6, out reason) && !Lc3LcdProtocol.ValidateJpeg(f, out reason) && !Lc3LcdProtocol.ValidateJpeg(new byte[60001], out reason) && !Lc3LcdProtocol.ValidateJpeg(Encoding.ASCII.GetBytes("GIF89a" + new string('x', 40)), out reason));
	}

	private static void ReadsAndSettings(RgbTest t)
	{
		Rig rig = new Rig();
		Lc3LcdSession lc3LcdSession = rig.Session();
		Lc3LcdProtocol.Identity identity = lc3LcdSession.ReadIdentity();
		byte[] array = lc3LcdSession.ReadConfig();
		Lc3LcdProtocol.Disk disk = lc3LcdSession.ReadDisk();
		t.Check("compatibility-probe-is-read-only", (object)identity != null && identity.Compatible && identity.MainFirmware == "AXLC2-S5F9-0104" && array != null && array.Length == 14 && (object)disk != null && disk.TotalKb == 32488 && rig.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])));
		t.Check("other-lc-iii-model-rejected", !new Lc3LcdProtocol.Identity("TX GAMING LC III", "AXLC2-S5F9-0104", "", "").Compatible && !new Lc3LcdProtocol.Identity("ROG STRIX LC III LCD", "RYUJIN-0104", "", "").Compatible);
		rig.Sent.Clear();
		t.Check("brightness-read-modify-write-verified", lc3LcdSession.SetBacklight(60) && rig.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[3] { 220, 92, 220 }) && rig.Config[2] == 60 && rig.Config[6] == 60 && rig.Config[12] == 60 && rig.Config[7] == 20 && rig.Config[13] == 20);
		rig.Sent.Clear();
		t.Check("unverified-rotation-and-invalid-brightness-no-io", !lc3LcdSession.SetRotation(90) && !lc3LcdSession.SetBacklight(101) && rig.Sent.Count == 0);
		t.Check("known-rotation-preserves-brightness", lc3LcdSession.SetRotation(15) && rig.Config[0] == 15 && rig.Config[2] == 60 && rig.Config[12] == 60);
		rig.IgnoreConfig = true;
		t.Check("ack-without-config-change-not-success", !lc3LcdSession.SetBacklight(20) && lc3LcdSession.Error == "config_readback_mismatch");
	}

	private static void Monitoring(RgbTest t)
	{
		byte[] array = Lc3LcdProtocol.SysConfig();
		byte[] array2 = Lc3LcdProtocol.SysValue("CPU TEMP C", "52.4");
		t.Check("sys/reference-one-widget-globe-white-config", Hex(array, 31) == "EC 5E 00 00 00 00 00 01 FF FF FF 01 FF FF FF 00 FF FF FF 00 FF FF FF 00 FF FF FF 00 FF FF FF" && array.Skip(31).All((byte b2) => b2 == 0));
		t.Check("sys/reference-stage-and-commit", Hex(Lc3LcdProtocol.StageSys(), 11) == "EC 5D 00 01 21 00 00 00 00 05 00" && Hex(Lc3LcdProtocol.CommitSys(), 4) == "EC 51 1F 00");
		t.Check("sys/reference-label-nul-and-value-left-space-padding", Hex(array2, 29) == "EC 5F 00 00 43 50 55 20 54 45 4D 50 20 43 00 00 00 00 00 00 00 20 35 32 2E 34 00 00 00" && array2.Skip(26).All((byte b2) => b2 == 0) && Lc3LcdProtocol.Allowed(array2));
		t.Check("sys/finite-ascii-numeric-and-unavailable", Lc3LcdProtocol.SysTextOk("CPU TEMP C", "-2.5") && Lc3LcdProtocol.SysTextOk("GPU FREQ MHz", "99999") && Lc3LcdProtocol.SysTextOk("CPU TEMP C", "--") && !Lc3LcdProtocol.SysTextOk("CPU TEMP °C", "52") && !Lc3LcdProtocol.SysTextOk("CPU", "52 °") && !Lc3LcdProtocol.SysTextOk("CPU", "NaN") && !Lc3LcdProtocol.SysTextOk("CPU", "1e3") && !Lc3LcdProtocol.SysTextOk("CPU", "100000") && !Lc3LcdProtocol.SysTextOk("CPU", "") && !Lc3LcdProtocol.SysTextOk("CPU", "１２") && !Lc3LcdProtocol.SysTextOk("CPU", "1,2") && !Lc3LcdProtocol.SysTextOk(" ", "42") && !Lc3LcdProtocol.SysTextOk("CPU\nTEMP", "42") && !Lc3LcdProtocol.SysTextOk(new string('A', 18), "42"));
		byte[] array3 = (byte[])array.Clone();
		array3[4] = 1;
		byte[] array4 = (byte[])array.Clone();
		array4[6] = 1;
		byte[] array5 = (byte[])array2.Clone();
		array5[3] = 1;
		byte[] array6 = (byte[])array2.Clone();
		array6[4] = byte.MaxValue;
		byte[] array7 = (byte[])array2.Clone();
		array7[26] = 67;
		byte[] array8 = (byte[])array2.Clone();
		array8[64] = 1;
		byte[] array9 = (byte[])array2.Clone();
		array9[5] = 0;
		t.Check("sys/allowlist-limits-layout-slot-unit-and-padding", Lc3LcdProtocol.Allowed(array) && Lc3LcdProtocol.Allowed(Lc3LcdProtocol.StageSys()) && Lc3LcdProtocol.Allowed(Lc3LcdProtocol.CommitSys()) && !Lc3LcdProtocol.Allowed(array3) && !Lc3LcdProtocol.Allowed(array4) && !Lc3LcdProtocol.Allowed(array5) && !Lc3LcdProtocol.Allowed(array6) && !Lc3LcdProtocol.Allowed(array7) && !Lc3LcdProtocol.Allowed(array8) && !Lc3LcdProtocol.Allowed(array9) && !Lc3LcdProtocol.Allowed(Frame(236, 93, 0, 1, 33, 1, 9, 0, 0, 5)));
		Rig rig = new Rig();
		Lc3LcdSession lc3LcdSession = rig.Session();
		t.Check("sys/enter-configures-before-staging-commit-and-value", lc3LcdSession.Sys("CPU TEMP C", "52.4", enter: true) && rig.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[4] { 94, 93, 81, 95 }) && rig.Sent.All(Lc3LcdProtocol.Allowed) && rig.BulkBytes.Count == 0 && lc3LcdSession.Stage == "sys_value");
		rig.Sent.Clear();
		t.Check("sys/update-only-pushes-value", lc3LcdSession.Sys("CPU TEMP C", "--", enter: false) && rig.Sent.Count == 1 && rig.Sent[0][1] == 95 && rig.BulkBytes.Count == 0);
		rig.Sent.Clear();
		t.Check("sys/invalid-text-no-io", !lc3LcdSession.Sys("CPU TEMP °C", "52", enter: true) && lc3LcdSession.Error == "bad_items" && rig.Sent.Count == 0);
		byte[] array10 = new byte[4] { 94, 93, 81, 95 };
		byte[] array11 = array10;
		for (int num = 0; num < array11.Length; num++)
		{
			byte b = array11[num];
			Rig rig2 = new Rig
			{
				RejectCommand = b
			};
			lc3LcdSession = rig2.Session();
			t.Check("sys/rejected-" + b.ToString("X2") + "-stops-sequence", !lc3LcdSession.Sys("CPU TEMP C", "52", enter: true) && lc3LcdSession.Error == "hid_" + b.ToString("X2") + "_status_02" && rig2.Sent.Select((byte[] r) => r[1]).SequenceEqual(array10.Take(Array.IndexOf(array10, b) + 1)) && rig2.BulkBytes.Count == 0);
		}
		Rig rig3 = new Rig
		{
			OmitCommand = 95
		};
		lc3LcdSession = rig3.Session();
		t.Check("sys/value-timeout-never-replays", !lc3LcdSession.Sys("CPU TEMP C", "52", enter: false) && lc3LcdSession.Error == "hid_5F_timeout" && rig3.Sent.Count == 1);
	}

	private static void Power(RgbTest t)
	{
		byte[] array = Lc3LcdProtocol.Blank();
		byte[] array2 = (byte[])array.Clone();
		array2[64] = 1;
		t.Check("power/reference-blank-scene-and-strict-padding", Hex(array, 4) == "EC 51 00 00" && array.Skip(3).All((byte b) => b == 0) && Lc3LcdProtocol.Allowed(array) && !Lc3LcdProtocol.Allowed(array2) && !Lc3LcdProtocol.Allowed(Frame(236, 81, 0, 1)) && !Lc3LcdProtocol.Allowed(Frame(236, 81, 2)) && !Lc3LcdProtocol.Allowed(Frame(236, 114, 1, 242)));
		Rig rig = new Rig();
		Lc3LcdSession lc3LcdSession = rig.Session();
		int ok;
		if (lc3LcdSession.SetPower(0) && rig.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[4] { 220, 92, 220, 81 }))
		{
			List<byte[]> sent = rig.Sent;
			if (sent[sent.Count - 1].SequenceEqual(array) && rig.Config[2] == 0 && rig.Config[6] == 0 && rig.Config[12] == 0 && rig.Config[7] == 20 && rig.Config[13] == 20)
			{
				ok = ((rig.BulkBytes.Count == 0) ? 1 : 0);
				goto IL_019a;
			}
		}
		ok = 0;
		goto IL_019a;
		IL_019a:
		t.Check("power/off-verifies-backlight-before-blank", (byte)ok != 0);
		rig.Sent.Clear();
		t.Check("power/on-selects-real-scene-before-restoring-brightness", lc3LcdSession.SetPower(47) && rig.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[4] { 81, 220, 92, 220 }) && rig.Sent[0].SequenceEqual(Lc3LcdProtocol.Preset()) && rig.Config[2] == 47 && rig.Config[6] == 47 && rig.Config[12] == 47);
		rig.Sent.Clear();
		t.Check("power/invalid-values-do-not-write", !lc3LcdSession.SetPower(-1) && !lc3LcdSession.SetPower(101) && rig.Sent.Count == 0);
		byte[] array3 = new byte[2] { 92, 81 };
		for (int num = 0; num < array3.Length; num++)
		{
			byte command = array3[num];
			Rig rig2 = new Rig
			{
				RejectCommand = command
			};
			lc3LcdSession = rig2.Session();
			t.Check("power/off-rejected-" + command.ToString("X2") + "-never-success", !lc3LcdSession.SetPower(0) && lc3LcdSession.Error == "hid_" + command.ToString("X2") + "_status_02" && Enumerable.Count(rig2.Sent, (byte[] r) => r[1] == command) == 1 && rig2.BulkBytes.Count == 0 && (command == 81 || rig2.Sent.All((byte[] r) => r[1] != 81)));
		}
		Rig rig3 = new Rig
		{
			IgnoreConfig = true
		};
		lc3LcdSession = rig3.Session();
		t.Check("power/off-failed-readback-never-blanks", !lc3LcdSession.SetPower(0) && lc3LcdSession.Error == "config_readback_mismatch" && rig3.Sent.All((byte[] r) => r[1] != 81));
		Rig rig4 = new Rig
		{
			OmitCommand = 81
		};
		lc3LcdSession = rig4.Session();
		t.Check("power/blank-timeout-never-retries", !lc3LcdSession.SetPower(0) && lc3LcdSession.Error == "hid_51_timeout" && Enumerable.Count(rig4.Sent, (byte[] r) => r[1] == 81) == 1);
		Rig rig5 = new Rig
		{
			RejectCommand = 81
		};
		lc3LcdSession = rig5.Session();
		t.Check("power/on-failed-scene-never-wakes-backlight", !lc3LcdSession.SetPower(40) && rig5.Sent.Count == 1 && rig5.Sent[0].SequenceEqual(Lc3LcdProtocol.Preset()));
	}

	private static void Upload(RgbTest t)
	{
		Rig rig = new Rig
		{
			EarlyNotification = true
		};
		Lc3LcdSession lc3LcdSession = rig.Session();
		byte[] array = Jpeg(5000);
		List<int> list = new List<int>();
		bool flag = lc3LcdSession.UploadJpeg(array, 9, list.Add);
		int ok;
		if (flag && rig.BulkBytes.SelectMany((byte[] b) => b).SequenceEqual(array) && rig.BulkBytes.Select((byte[] b) => b.Length).SequenceEqual(new int[2] { 4096, 904 }) && rig.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[6] { 241, 113, 114, 115, 127, 115 }) && list[0] == 0)
		{
			if (list[list.Count - 1] == 100 && list.Take(list.Count - 1).All((int p) => p < 100))
			{
				ok = (rig.Sent.All(Lc3LcdProtocol.Allowed) ? 1 : 0);
				goto IL_0183;
			}
		}
		ok = 0;
		goto IL_0183;
		IL_0183:
		t.Check("jpeg-upload-early-notifications-and-commit", (byte)ok != 0, lc3LcdSession.Error ?? "");
		rig.Sent.Clear();
		t.Check("show-after-stage-only", lc3LcdSession.ShowJpeg(9) && rig.Sent.Count == 2 && Hex(rig.Sent[0], 10) == "EC 5D 00 01 11 01 09 00 00 05" && Hex(rig.Sent[1], 5) == "EC 51 11 01 09");
		rig.Sent.Clear();
		t.Check("delete-specific-slot-and-operation-ack", lc3LcdSession.DeleteJpeg(9) && rig.Sent.Count == 2 && Hex(rig.Sent[0], 5) == "EC 72 01 01 09" && Hex(rig.Sent[1], 3) == "EC 73 03");
	}

	private static void Failures(RgbTest t)
	{
		Rig rig = new Rig
		{
			BadChunkAck = true
		};
		Lc3LcdSession lc3LcdSession = rig.Session();
		t.Check("wrong-chunk-ack-stops-before-commit", !lc3LcdSession.UploadJpeg(Jpeg(5000), 9) && lc3LcdSession.Error == "chunk_ack_length_mismatch" && rig.BulkBytes.Count == 1 && !rig.Sent.Any((byte[] r) => r[1] == 115 && r[2] == byte.MaxValue));
		Rig rig2 = new Rig
		{
			RejectCommand = 93
		};
		lc3LcdSession = rig2.Session();
		t.Check("rejected-stage-never-commits", !lc3LcdSession.ShowJpeg(9) && lc3LcdSession.Error == "hid_5D_status_02" && rig2.Sent.Count == 1);
		Rig rig3 = new Rig
		{
			OmitCommand = 115
		};
		lc3LcdSession = rig3.Session();
		t.Check("timeout-never-replays-write", !lc3LcdSession.UploadJpeg(Jpeg(), 9) && lc3LcdSession.Error == "hid_73_timeout" && Enumerable.Count(rig3.Sent, (byte[] r) => r[1] == 115) == 1 && rig3.BulkBytes.Count == 0);
		Rig rig4 = new Rig
		{
			FailSend = true
		};
		lc3LcdSession = rig4.Session();
		t.Check("native-send-failure-not-acknowledged", !lc3LcdSession.ShowPreset() && lc3LcdSession.Error == "hid_51_write_failed" && rig4.Reads == 1);
		Rig rig5 = new Rig();
		rig5.Input.Enqueue(Frame(236, 81, 0));
		rig5.OmitCommand = 81;
		lc3LcdSession = rig5.Session();
		t.Check("stale-response-cannot-confirm-new-write", !lc3LcdSession.ShowPreset() && lc3LcdSession.Error == "hid_51_timeout");
		Rig rig6 = new Rig
		{
			ConfigAckOnly = true
		};
		lc3LcdSession = rig6.Session();
		t.Check("plain-ack-is-not-config-data", !lc3LcdSession.SetBacklight(60) && rig6.Sent.Count == 1 && lc3LcdSession.Error == "config_malformed");
		lc3LcdSession = new Rig
		{
			WrongOperation = true
		}.Session();
		t.Check("wrong-operation-notification-rejected", !lc3LcdSession.DeleteJpeg(9) && lc3LcdSession.Error == "notification_13_operation_mismatch");
		Rig rig7 = new Rig
		{
			FreeKb = 0
		};
		lc3LcdSession = rig7.Session();
		t.Check("no-storage-space-no-write", !lc3LcdSession.UploadJpeg(Jpeg(), 9) && lc3LcdSession.Error == "no_space" && rig7.Sent.Count == 1 && rig7.Sent[0][1] == 241);
		Rig rig8 = new Rig();
		lc3LcdSession = rig8.Session();
		t.Check("bad-slot-and-media-no-io", !lc3LcdSession.UploadJpeg(Jpeg(), 10) && !lc3LcdSession.UploadJpeg(new byte[100], 9) && !lc3LcdSession.DeleteJpeg(-1) && rig8.Sent.Count == 0);
	}

	private static void Animation(RgbTest t)
	{
		t.Check("animation/separate-pool-and-render-packets", Hex(Lc3LcdProtocol.SelectAnimation(5), 6) == "EC 72 01 00 05 00" && Hex(Lc3LcdProtocol.StageAnimation(5), 11) == "EC 5D 00 01 14 01 05 00 00 01 00" && Hex(Lc3LcdProtocol.PlayAnimation(5), 6) == "EC 51 14 01 05 00" && Lc3LcdProtocol.Allowed(Lc3LcdProtocol.SelectAnimation(5)) && Lc3LcdProtocol.Allowed(Lc3LcdProtocol.StageAnimation(5)) && Lc3LcdProtocol.Allowed(Lc3LcdProtocol.PlayAnimation(5)) && !Lc3LcdProtocol.Allowed(Frame(236, 93, 0, 1, 20, 1, 5, 0, 0, 5)) && !Lc3LcdProtocol.Allowed(Frame(236, 81, 20, 1, 6)));
		t.Check("animation/length-is-32bit-and-bounded", Hex(Lc3LcdProtocol.AnimationLength(4604798), 8) == "EC 7F 02 7E 43 46 00 00" && Hex(Lc3LcdProtocol.AnimationLength(16777216), 8) == "EC 7F 02 00 00 00 01 00" && Lc3LcdProtocol.Allowed(Lc3LcdProtocol.AnimationLength(16777216)) && !Lc3LcdProtocol.Allowed(Frame(236, 127, 2, 1, 0, 0, 1)) && !Lc3LcdProtocol.Allowed(Frame(236, 127, 2, 0)));
		byte[] array = Lc3AviSuite.Fixture(60);
		Rig rig = new Rig
		{
			EarlyNotification = true
		};
		Lc3LcdSession lc3LcdSession = rig.Session();
		List<int> list = new List<int>();
		bool flag = lc3LcdSession.UploadAnimation(array, 5, list.Add);
		byte[] array2 = rig.Sent.FirstOrDefault((byte[] r) => r[1] == 127);
		int ok;
		if (flag && array.Length > 65535 && rig.BulkBytes.SelectMany((byte[] b) => b).SequenceEqual(array))
		{
			List<byte[]> bulkBytes = rig.BulkBytes;
			if (bulkBytes[bulkBytes.Count - 1].Length == array.Length % 4096 && array2 != null && (array2[3] | (array2[4] << 8) | (array2[5] << 16) | (array2[6] << 24)) == array.Length && rig.Sent.Any((byte[] r) => r[1] == 114 && r[3] == 0 && r[4] == 5) && !rig.Sent.Any((byte[] r) => r[1] == 114 && r[3] == 1) && list[0] == 0)
			{
				if (list[list.Count - 1] == 100)
				{
					ok = (list.Take(list.Count - 1).All((int p) => p < 100) ? 1 : 0);
					goto IL_0304;
				}
			}
		}
		ok = 0;
		goto IL_0304;
		IL_0304:
		t.Check("animation/full-avi-32bit-length-short-tail-commit", (byte)ok != 0, lc3LcdSession.Error ?? "");
		rig.Sent.Clear();
		t.Check("animation/show-and-delete-never-jpeg-pool", lc3LcdSession.ShowAnimation(5) && lc3LcdSession.DeleteAnimation(5) && rig.Sent.Count == 4 && Hex(rig.Sent[0], 10) == "EC 5D 00 01 14 01 05 00 00 01" && Hex(rig.Sent[1], 5) == "EC 51 14 01 05" && Hex(rig.Sent[2], 5) == "EC 72 01 00 05" && Hex(rig.Sent[3], 3) == "EC 73 03");
		lc3LcdSession = new Rig
		{
			ChunkDelayMs = 9000,
			CommitDelayMs = 14000
		}.Session();
		t.Check("animation/long-ack-budgets-allow-slow-flash", lc3LcdSession.UploadAnimation(Lc3AviSuite.Fixture(3), 5) && lc3LcdSession.BytesTransferred > 4096 && lc3LcdSession.Stage == "flash_commit", lc3LcdSession.Error ?? "");
		lc3LcdSession = new Rig
		{
			ChunkDelayMs = 9000
		}.Session();
		t.Check("animation/jpeg-keeps-five-second-chunk-budget", !lc3LcdSession.UploadJpeg(Jpeg(), 9) && lc3LcdSession.Error == "notification_14_timeout" && lc3LcdSession.StageElapsedMs == 5001);
		lc3LcdSession = new Rig
		{
			CommitDelayMs = 14000
		}.Session();
		t.Check("animation/jpeg-keeps-five-second-commit-budget", !lc3LcdSession.UploadJpeg(Jpeg(), 9) && lc3LcdSession.Error == "notification_13_timeout");
		Rig rig2 = new Rig
		{
			CommitDelayMs = 16000
		};
		lc3LcdSession = rig2.Session();
		t.Check("animation/commit-timeout-never-complete-or-replay", !lc3LcdSession.UploadAnimation(Lc3AviSuite.Fixture(), 5) && lc3LcdSession.Error == "notification_13_timeout" && lc3LcdSession.Stage == "flash_commit" && Enumerable.Count(rig2.Sent, (byte[] r) => r[1] == 115 && r[2] == byte.MaxValue) == 1);
		Rig rig3 = new Rig
		{
			BadChunkAck = true
		};
		lc3LcdSession = rig3.Session();
		t.Check("animation/wrong-chunk-length-stops-before-commit", !lc3LcdSession.UploadAnimation(array, 5) && lc3LcdSession.Error == "chunk_ack_length_mismatch" && rig3.BulkBytes.Count == 1 && !rig3.Sent.Any((byte[] r) => r[1] == 115 && r[2] == byte.MaxValue));
		lc3LcdSession = new Rig
		{
			ChunkAckStatus = 2
		}.Session();
		t.Check("animation/rejected-chunk-notification-stops", !lc3LcdSession.UploadAnimation(array, 5) && lc3LcdSession.Error == "notification_14_status_02" && lc3LcdSession.BytesTransferred == 0);
		lc3LcdSession = new Rig
		{
			WrongCommitOperation = true
		}.Session();
		t.Check("animation/wrong-final-operation-never-success", !lc3LcdSession.UploadAnimation(Lc3AviSuite.Fixture(), 5) && lc3LcdSession.Error == "notification_13_operation_mismatch" && lc3LcdSession.Stage == "flash_commit");
		Rig rig4 = new Rig
		{
			AckOnlyCommand = 127
		};
		lc3LcdSession = rig4.Session();
		t.Check("animation/plain-ack-is-not-length-negotiation", !lc3LcdSession.UploadAnimation(array, 5) && lc3LcdSession.Error == "hid_7F_status_01" && rig4.BulkBytes.Count == 0);
		Rig rig5 = new Rig
		{
			ShortLengthReply = true
		};
		lc3LcdSession = rig5.Session();
		t.Check("animation/missing-chunk-size-is-not-guessed", !lc3LcdSession.UploadAnimation(array, 5) && lc3LcdSession.Error == "chunk_size_missing" && rig5.BulkBytes.Count == 0);
		Rig rig6 = new Rig
		{
			RejectCommand = 127
		};
		lc3LcdSession = rig6.Session();
		t.Check("animation/occupied-slot-never-auto-deleted", !lc3LcdSession.UploadAnimation(array, 5) && lc3LcdSession.Error == "hid_7F_status_02" && lc3LcdSession.Stage == "length_declare" && !rig6.Sent.Any((byte[] r) => r[1] == 115 && r[2] == 3) && rig6.BulkBytes.Count == 0);
		Rig rig7 = new Rig();
		lc3LcdSession = rig7.Session();
		t.Check("animation/invalid-container-and-cross-pool-slot-no-io", !lc3LcdSession.UploadAnimation(Jpeg(), 5) && !lc3LcdSession.UploadAnimation(array, 9) && !lc3LcdSession.ShowAnimation(9) && !lc3LcdSession.DeleteAnimation(9) && !lc3LcdSession.UploadJpeg(array, 9) && rig7.Sent.Count == 0);
	}

	private static byte[] Jpeg(int size = 64)
	{
		byte[] array = new byte[size];
		byte[] array2 = new byte[25]
		{
			255, 216, 255, 192, 0, 11, 8, 1, 224, 1,
			224, 1, 1, 17, 0, 255, 218, 0, 8, 1,
			1, 0, 0, 63, 0
		};
		Array.Copy(array2, array, array2.Length);
		array[^2] = byte.MaxValue;
		array[^1] = 217;
		return array;
	}

	private static void AnimationReadback(RgbTest t)
	{
		Rig rig = new Rig();
		rig.DiagnosticD0 = new byte[10] { 1, 49, 17, 0, 0, 1, 48, 49, 48, 53 };
		rig.DiagnosticDd = new byte[7] { 1, 20, 1, 5, 0, 0, 1 };
		Rig rig2 = rig;
		Lc3LcdSession lc3LcdSession = rig2.Session();
		lc3LcdSession.ShowAnimation(5);
		rig2.Sent.Clear();
		Lc3LcdSession.AnimationReadback animationReadback = lc3LcdSession.ProbeAnimation(5);
		t.Check("animation/readback-raw-lagging-scene-and-matching-staging", animationReadback.D0 == "01311100000130313035" && animationReadback.Dd == "01140105000001" && animationReadback.ExpectedStageMatch == true && animationReadback.D0Result == "data" && animationReadback.DdResult == "data" && lc3LcdSession.Error == null && lc3LcdSession.Stage == "animation_play" && lc3LcdSession.AnimationStageMs >= 0 && lc3LcdSession.AnimationPlayMs >= 0 && rig2.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[2] { 208, 221 }) && rig2.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])));
		rig2.DiagnosticDd[3] = 2;
		t.Check("animation/readback-staging-mismatch-is-only-diagnostic", lc3LcdSession.ProbeAnimation(5).ExpectedStageMatch == false && lc3LcdSession.Error == null && lc3LcdSession.ShowAnimation(5));
		Rig rig3 = new Rig
		{
			OmitCommand = 208
		};
		lc3LcdSession = rig3.Session();
		lc3LcdSession.ShowAnimation(9);
		Lc3LcdSession.AnimationReadback animationReadback2 = lc3LcdSession.ProbeAnimation(5);
		t.Check("animation/readback-timeout-preserves-primary-error-and-bounded", lc3LcdSession.Error == "bad_slot" && animationReadback2.D0 == "unavailable" && animationReadback2.D0Result == "hid_D0_timeout" && animationReadback2.ElapsedMs <= 3064 && rig3.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])));
		Rig rig4 = new Rig
		{
			ThrowDiagnosticSend = true
		};
		lc3LcdSession = rig4.Session();
		lc3LcdSession.ShowAnimation(9);
		Lc3LcdSession.AnimationReadback animationReadback3 = lc3LcdSession.ProbeAnimation(5);
		t.Check("animation/readback-exception-never-overwrites-operation-result", lc3LcdSession.Error == "bad_slot" && animationReadback3.D0Result == "exception_IOException" && animationReadback3.DdResult == "exception_IOException" && !animationReadback3.ExpectedStageMatch.HasValue && rig4.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])));
	}
}
