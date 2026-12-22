using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
				flag = ((b == 208 || b == 221) ? true : false);
			}
			if (flag)
			{
				throw new IOException();
			}
			if (b == OmitCommand)
			{
				return true;
			}
			byte[] array = Frame(236, (byte)(b & 0x7Fu), (b == RejectCommand) ? ((byte)2) : ((b == AckOnlyCommand) ? ((byte)1) : ((byte)0)));
			if (b == RejectCommand)
			{
				Input.Enqueue(array);
				return true;
			}
			byte[] array2 = null;
			switch (b)
			{
			case 129:
				WriteText(array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGZ());
				break;
			case 130:
				WriteText(array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMP());
				break;
			case 133:
				WriteText(array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGz());
				break;
			case 134:
				WriteText(array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nN());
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

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMh();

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
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMI(), (object)RyujinModel.ByPid(6991) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMi(), Hex(Lc3LcdProtocol.SelectJpeg(9), 6) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMJ() && Hex(Lc3LcdProtocol.StageJpeg(9), 11) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMj() && Hex(Lc3LcdProtocol.PlayJpeg(9), 6) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMK() && Hex(Lc3LcdProtocol.JpegLength(13572), 7) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMk() && Lc3LcdProtocol.BeginUpload().Length == 65, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array = new byte[14]
		{
			15, 66, 30, 67, 68, 69, 30, 20, 72, 73,
			74, 75, 30, 20
		};
		byte[] array2 = Lc3LcdProtocol.WriteBacklight(array, 60);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FML(), Hex(array2, 17) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMl() && array[2] == 30 && array[6] == 30 && array[12] == 30 && array2.Skip(17).All((byte b) => b == 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMM(), Lc3LcdProtocol.Allowed(array2) && Lc3LcdProtocol.Allowed(Lc3LcdProtocol.SelectJpeg(0)) && Lc3LcdProtocol.Allowed(Lc3LcdProtocol.SelectJpeg(9)) && !Lc3LcdProtocol.Allowed(Frame(236, 114, 1, 1, 10)) && !Lc3LcdProtocol.Allowed(Frame(236, 114, 1, 0, 6)) && !Lc3LcdProtocol.Allowed(Frame(236, 16, 170)) && !Lc3LcdProtocol.Allowed(Frame(236, 32)) && !Lc3LcdProtocol.Allowed(Frame(236, 127, 1, 16)) && !Lc3LcdProtocol.Allowed(Frame(236, 26)) && !Lc3LcdProtocol.Allowed(Frame(236, 92)) && !Lc3LcdProtocol.Allowed(Frame(236, 129, 1)) && !Lc3LcdProtocol.Allowed(new byte[64]), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Lc3LcdProtocol.Disk disk = Lc3LcdProtocol.ParseDisk(Frame(236, 113, 0, 1, 232, 126, 0, 0, 144, 126, 0, 0, 32));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMm(), (object)disk != null && disk.TotalKb == 32488 && disk.FreeKb == 32400 && (object)Lc3LcdProtocol.ParseDisk(Frame(236, 113, 0, 1, 1, 0, 0, 0, 2)) == null && (object)Lc3LcdProtocol.ParseDisk(Frame(236, 113, 2, 1, 232, 126)) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[][] array3 = Lc3LcdProtocol.Chunks(new byte[4101]).ToArray();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMN(), array3.Length == 2 && array3[0].Length == 4096 && array3[1].Length == 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array4 = Jpeg();
		byte[] array5 = (byte[])array4.Clone();
		array5[9] = 1;
		array5[10] = 64;
		byte[] array6 = (byte[])array4.Clone();
		array6[3] = 194;
		byte[] f = array4.Take(array4.Length - 2).ToArray();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMn(), Lc3LcdProtocol.ValidateJpeg(array4, out var reason) && !Lc3LcdProtocol.ValidateJpeg(array5, out var reason2) && reason2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mw() && !Lc3LcdProtocol.ValidateJpeg(array6, out reason) && !Lc3LcdProtocol.ValidateJpeg(f, out reason) && !Lc3LcdProtocol.ValidateJpeg(new byte[60001], out reason) && !Lc3LcdProtocol.ValidateJpeg(Encoding.ASCII.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMO() + new string('x', 40)), out reason), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void ReadsAndSettings(RgbTest t)
	{
		Rig rig = new Rig();
		Lc3LcdSession lc3LcdSession = rig.Session();
		Lc3LcdProtocol.Identity identity = lc3LcdSession.ReadIdentity();
		byte[] array = lc3LcdSession.ReadConfig();
		Lc3LcdProtocol.Disk disk = lc3LcdSession.ReadDisk();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMo(), (object)identity != null && identity.Compatible && identity.MainFirmware == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMP() && array != null && array.Length == 14 && (object)disk != null && disk.TotalKb == 32488 && rig.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMp(), !new Lc3LcdProtocol.Identity(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Compatible && !new Lc3LcdProtocol.Identity(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Compatible, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Sent.Clear();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMR(), lc3LcdSession.SetBacklight(60) && rig.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[3] { 220, 92, 220 }) && rig.Config[2] == 60 && rig.Config[6] == 60 && rig.Config[12] == 60 && rig.Config[7] == 20 && rig.Config[13] == 20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Sent.Clear();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMr(), !lc3LcdSession.SetRotation(90) && !lc3LcdSession.SetBacklight(101) && rig.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMS(), lc3LcdSession.SetRotation(15) && rig.Config[0] == 15 && rig.Config[2] == 60 && rig.Config[12] == 60, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.IgnoreConfig = true;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMs(), !lc3LcdSession.SetBacklight(20) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Od(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Monitoring(RgbTest t)
	{
		byte[] array = Lc3LcdProtocol.SysConfig();
		byte[] array2 = Lc3LcdProtocol.SysValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMU(), Hex(array, 31) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMu() && array.Skip(31).All((byte b2) => b2 == 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMV(), Hex(Lc3LcdProtocol.StageSys(), 11) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMv() && Hex(Lc3LcdProtocol.CommitSys(), 4) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMw(), Hex(array2, 29) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMX() && array2.Skip(26).All((byte b2) => b2 == 0) && Lc3LcdProtocol.Allowed(array2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMx(), Lc3LcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMY()) && Lc3LcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMZ()) && Lc3LcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf()) && !Lc3LcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmA()) && !Lc3LcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fma()) && !Lc3LcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmB()) && !Lc3LcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmb()) && !Lc3LcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmC()) && !Lc3LcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) && !Lc3LcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmc()) && !Lc3LcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmD()) && !Lc3LcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmd()) && !Lc3LcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmd()) && !Lc3LcdProtocol.SysTextOk(new string('A', 18), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmd()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fme(), Lc3LcdProtocol.Allowed(array) && Lc3LcdProtocol.Allowed(Lc3LcdProtocol.StageSys()) && Lc3LcdProtocol.Allowed(Lc3LcdProtocol.CommitSys()) && !Lc3LcdProtocol.Allowed(array3) && !Lc3LcdProtocol.Allowed(array4) && !Lc3LcdProtocol.Allowed(array5) && !Lc3LcdProtocol.Allowed(array6) && !Lc3LcdProtocol.Allowed(array7) && !Lc3LcdProtocol.Allowed(array8) && !Lc3LcdProtocol.Allowed(array9) && !Lc3LcdProtocol.Allowed(Frame(236, 93, 0, 1, 33, 1, 9, 0, 0, 5)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig = new Rig();
		Lc3LcdSession lc3LcdSession = rig.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmF(), lc3LcdSession.Sys(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMt(), enter: true) && rig.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[4] { 94, 93, 81, 95 }) && rig.Sent.All(Lc3LcdProtocol.Allowed) && rig.BulkBytes.Count == 0 && lc3LcdSession.Stage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Of(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Sent.Clear();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmf(), lc3LcdSession.Sys(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf(), enter: false) && rig.Sent.Count == 1 && rig.Sent[0][1] == 95 && rig.BulkBytes.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Sent.Clear();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmG(), !lc3LcdSession.Sys(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmA(), enter: true) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NN() && rig.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array10 = new byte[4] { 94, 93, 81, 95 };
		byte[] array11 = array10;
		for (int i = 0; i < array11.Length; i++)
		{
			byte b3 = array11[i];
			Rig rig2 = new Rig
			{
				RejectCommand = b3
			};
			lc3LcdSession = rig2.Session();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmg() + b3.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmH(), !lc3LcdSession.Sys(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmA(), enter: true) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Oo() + b3.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmh() && rig2.Sent.Select((byte[] r) => r[1]).SequenceEqual(array10.Take(Array.IndexOf(array10, b3) + 1)) && rig2.BulkBytes.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		Rig rig3 = new Rig
		{
			OmitCommand = 95
		};
		lc3LcdSession = rig3.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmI(), !lc3LcdSession.Sys(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmA(), enter: false) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmi() && rig3.Sent.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Power(RgbTest t)
	{
		byte[] array = Lc3LcdProtocol.Blank();
		byte[] array2 = (byte[])array.Clone();
		array2[64] = 1;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmJ(), Hex(array, 4) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmj() && array.Skip(3).All((byte b) => b == 0) && Lc3LcdProtocol.Allowed(array) && !Lc3LcdProtocol.Allowed(array2) && !Lc3LcdProtocol.Allowed(Frame(236, 81, 0, 1)) && !Lc3LcdProtocol.Allowed(Frame(236, 81, 2)) && !Lc3LcdProtocol.Allowed(Frame(236, 114, 1, 242)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig = new Rig();
		Lc3LcdSession lc3LcdSession = rig.Session();
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmK();
		int num;
		if (lc3LcdSession.SetPower(0) && rig.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[4] { 220, 92, 220, 81 }))
		{
			List<byte[]> sent = rig.Sent;
			if (sent[sent.Count - 1].SequenceEqual(array) && rig.Config[2] == 0 && rig.Config[6] == 0 && rig.Config[12] == 0 && rig.Config[7] == 20 && rig.Config[13] == 20)
			{
				num = ((rig.BulkBytes.Count == 0) ? 1 : 0);
				goto IL_019f;
			}
		}
		num = 0;
		goto IL_019f;
		IL_019f:
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Sent.Clear();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmk(), lc3LcdSession.SetPower(47) && rig.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[4] { 81, 220, 92, 220 }) && rig.Sent[0].SequenceEqual(Lc3LcdProtocol.Preset()) && rig.Config[2] == 47 && rig.Config[6] == 47 && rig.Config[12] == 47, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Sent.Clear();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmL(), !lc3LcdSession.SetPower(-1) && !lc3LcdSession.SetPower(101) && rig.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array3 = new byte[2] { 92, 81 };
		for (int i = 0; i < array3.Length; i++)
		{
			byte command = array3[i];
			Rig rig2 = new Rig
			{
				RejectCommand = command
			};
			lc3LcdSession = rig2.Session();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fml() + command.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmM(), !lc3LcdSession.SetPower(0) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Oo() + command.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmh() && rig2.Sent.Count((byte[] r) => r[1] == command) == 1 && rig2.BulkBytes.Count == 0 && (command == 81 || rig2.Sent.All((byte[] r) => r[1] != 81)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		Rig rig3 = new Rig
		{
			IgnoreConfig = true
		};
		lc3LcdSession = rig3.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmm(), !lc3LcdSession.SetPower(0) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Od() && rig3.Sent.All((byte[] r) => r[1] != 81), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig4 = new Rig
		{
			OmitCommand = 81
		};
		lc3LcdSession = rig4.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmN(), !lc3LcdSession.SetPower(0) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmn() && rig4.Sent.Count((byte[] r) => r[1] == 81) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig5 = new Rig
		{
			RejectCommand = 81
		};
		lc3LcdSession = rig5.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmO(), !lc3LcdSession.SetPower(40) && rig5.Sent.Count == 1 && rig5.Sent[0].SequenceEqual(Lc3LcdProtocol.Preset()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
		bool num = lc3LcdSession.UploadJpeg(array, 9, list.Add);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmo();
		int num2 = ((num && rig.BulkBytes.SelectMany((byte[] b) => b).SequenceEqual(array) && rig.BulkBytes.Select((byte[] b) => b.Length).SequenceEqual(new int[2] { 4096, 904 }) && rig.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[6] { 241, 113, 114, 115, 127, 115 }) && list[0] == 0 && list[list.Count - 1] == 100 && list.Take(list.Count - 1).All((int p) => p < 100) && rig.Sent.All(Lc3LcdProtocol.Allowed)) ? 1 : 0);
		t.Check(row, (byte)num2 != 0, lc3LcdSession.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Sent.Clear();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmP(), lc3LcdSession.ShowJpeg(9) && rig.Sent.Count == 2 && Hex(rig.Sent[0], 10) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmp() && Hex(rig.Sent[1], 5) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Sent.Clear();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmq(), lc3LcdSession.DeleteJpeg(9) && rig.Sent.Count == 2 && Hex(rig.Sent[0], 5) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmR() && Hex(rig.Sent[1], 3) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Failures(RgbTest t)
	{
		Rig rig = new Rig
		{
			BadChunkAck = true
		};
		Lc3LcdSession lc3LcdSession = rig.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmS(), !lc3LcdSession.UploadJpeg(Jpeg(5000), 9) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OS() && rig.BulkBytes.Count == 1 && !rig.Sent.Any((byte[] r) => r[1] == 115 && r[2] == byte.MaxValue), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig2 = new Rig
		{
			RejectCommand = 93
		};
		lc3LcdSession = rig2.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fms(), !lc3LcdSession.ShowJpeg(9) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmT() && rig2.Sent.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig3 = new Rig
		{
			OmitCommand = 115
		};
		lc3LcdSession = rig3.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmt(), !lc3LcdSession.UploadJpeg(Jpeg(), 9) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmU() && rig3.Sent.Count((byte[] r) => r[1] == 115) == 1 && rig3.BulkBytes.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig4 = new Rig
		{
			FailSend = true
		};
		lc3LcdSession = rig4.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmu(), !lc3LcdSession.ShowPreset() && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmV() && rig4.Reads == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig5 = new Rig();
		rig5.Input.Enqueue(Frame(236, 81, 0));
		rig5.OmitCommand = 81;
		lc3LcdSession = rig5.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmv(), !lc3LcdSession.ShowPreset() && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig6 = new Rig
		{
			ConfigAckOnly = true
		};
		lc3LcdSession = rig6.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmW(), !lc3LcdSession.SetBacklight(60) && rig6.Sent.Count == 1 && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Oa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		lc3LcdSession = new Rig
		{
			WrongOperation = true
		}.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmw(), !lc3LcdSession.DeleteJpeg(9) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig7 = new Rig
		{
			FreeKb = 0
		};
		lc3LcdSession = rig7.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmx(), !lc3LcdSession.UploadJpeg(Jpeg(), 9) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OJ() && rig7.Sent.Count == 1 && rig7.Sent[0][1] == 241, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig8 = new Rig();
		lc3LcdSession = rig8.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmY(), !lc3LcdSession.UploadJpeg(Jpeg(), 10) && !lc3LcdSession.UploadJpeg(new byte[100], 9) && !lc3LcdSession.DeleteJpeg(-1) && rig8.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Animation(RgbTest t)
	{
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmy(), Hex(Lc3LcdProtocol.SelectAnimation(5), 6) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmZ() && Hex(Lc3LcdProtocol.StageAnimation(5), 11) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmz() && Hex(Lc3LcdProtocol.PlayAnimation(5), 6) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNA() && Lc3LcdProtocol.Allowed(Lc3LcdProtocol.SelectAnimation(5)) && Lc3LcdProtocol.Allowed(Lc3LcdProtocol.StageAnimation(5)) && Lc3LcdProtocol.Allowed(Lc3LcdProtocol.PlayAnimation(5)) && !Lc3LcdProtocol.Allowed(Frame(236, 93, 0, 1, 20, 1, 5, 0, 0, 5)) && !Lc3LcdProtocol.Allowed(Frame(236, 81, 20, 1, 6)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNa(), Hex(Lc3LcdProtocol.AnimationLength(4604798), 8) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNB() && Hex(Lc3LcdProtocol.AnimationLength(16777216), 8) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNb() && Lc3LcdProtocol.Allowed(Lc3LcdProtocol.AnimationLength(16777216)) && !Lc3LcdProtocol.Allowed(Frame(236, 127, 2, 1, 0, 0, 1)) && !Lc3LcdProtocol.Allowed(Frame(236, 127, 2, 0)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array = Lc3AviSuite.Fixture(60);
		Rig rig = new Rig
		{
			EarlyNotification = true
		};
		Lc3LcdSession lc3LcdSession = rig.Session();
		List<int> list = new List<int>();
		bool num = lc3LcdSession.UploadAnimation(array, 5, list.Add);
		byte[] array2 = rig.Sent.FirstOrDefault((byte[] r) => r[1] == 127);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNC();
		int num2;
		if (num && array.Length > 65535 && rig.BulkBytes.SelectMany((byte[] b) => b).SequenceEqual(array))
		{
			List<byte[]> bulkBytes = rig.BulkBytes;
			if (bulkBytes[bulkBytes.Count - 1].Length == array.Length % 4096 && array2 != null && (array2[3] | (array2[4] << 8) | (array2[5] << 16) | (array2[6] << 24)) == array.Length && rig.Sent.Any((byte[] r) => r[1] == 114 && r[3] == 0 && r[4] == 5) && !rig.Sent.Any((byte[] r) => r[1] == 114 && r[3] == 1) && list[0] == 0 && list[list.Count - 1] == 100)
			{
				num2 = (list.Take(list.Count - 1).All((int p) => p < 100) ? 1 : 0);
				goto IL_030b;
			}
		}
		num2 = 0;
		goto IL_030b;
		IL_030b:
		t.Check(row, (byte)num2 != 0, lc3LcdSession.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Sent.Clear();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNc(), lc3LcdSession.ShowAnimation(5) && lc3LcdSession.DeleteAnimation(5) && rig.Sent.Count == 4 && Hex(rig.Sent[0], 10) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FND() && Hex(rig.Sent[1], 5) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNd() && Hex(rig.Sent[2], 5) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNE() && Hex(rig.Sent[3], 3) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fmr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		lc3LcdSession = new Rig
		{
			ChunkDelayMs = 9000,
			CommitDelayMs = 14000
		}.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNe(), lc3LcdSession.UploadAnimation(Lc3AviSuite.Fixture(3), 5) && lc3LcdSession.BytesTransferred > 4096 && lc3LcdSession.Stage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.On(), lc3LcdSession.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		lc3LcdSession = new Rig
		{
			ChunkDelayMs = 9000
		}.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNF(), !lc3LcdSession.UploadJpeg(Jpeg(), 9) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNf() && lc3LcdSession.StageElapsedMs == 5001, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		lc3LcdSession = new Rig
		{
			CommitDelayMs = 14000
		}.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNG(), !lc3LcdSession.UploadJpeg(Jpeg(), 9) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig2 = new Rig
		{
			CommitDelayMs = 16000
		};
		lc3LcdSession = rig2.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNH(), !lc3LcdSession.UploadAnimation(Lc3AviSuite.Fixture(), 5) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNg() && lc3LcdSession.Stage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.On() && rig2.Sent.Count((byte[] r) => r[1] == 115 && r[2] == byte.MaxValue) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig3 = new Rig
		{
			BadChunkAck = true
		};
		lc3LcdSession = rig3.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNh(), !lc3LcdSession.UploadAnimation(array, 5) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OS() && rig3.BulkBytes.Count == 1 && !rig3.Sent.Any((byte[] r) => r[1] == 115 && r[2] == byte.MaxValue), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		lc3LcdSession = new Rig
		{
			ChunkAckStatus = 2
		}.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNI(), !lc3LcdSession.UploadAnimation(array, 5) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNi() && lc3LcdSession.BytesTransferred == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		lc3LcdSession = new Rig
		{
			WrongCommitOperation = true
		}.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNJ(), !lc3LcdSession.UploadAnimation(Lc3AviSuite.Fixture(), 5) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FmX() && lc3LcdSession.Stage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.On(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig4 = new Rig
		{
			AckOnlyCommand = 127
		};
		lc3LcdSession = rig4.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNj(), !lc3LcdSession.UploadAnimation(array, 5) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNK() && rig4.BulkBytes.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig5 = new Rig
		{
			ShortLengthReply = true
		};
		lc3LcdSession = rig5.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNk(), !lc3LcdSession.UploadAnimation(array, 5) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ol() && rig5.BulkBytes.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig6 = new Rig
		{
			RejectCommand = 127
		};
		lc3LcdSession = rig6.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNL(), !lc3LcdSession.UploadAnimation(array, 5) && lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNl() && lc3LcdSession.Stage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OL() && !rig6.Sent.Any((byte[] r) => r[1] == 115 && r[2] == 3) && rig6.BulkBytes.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig7 = new Rig();
		lc3LcdSession = rig7.Session();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNM(), !lc3LcdSession.UploadAnimation(Jpeg(), 5) && !lc3LcdSession.UploadAnimation(array, 9) && !lc3LcdSession.ShowAnimation(9) && !lc3LcdSession.DeleteAnimation(9) && !lc3LcdSession.UploadJpeg(array, 9) && rig7.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNm(), animationReadback.D0 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNN() && animationReadback.Dd == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNn() && animationReadback.ExpectedStageMatch.GetValueOrDefault() && animationReadback.D0Result == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ot() && animationReadback.DdResult == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ot() && lc3LcdSession.Error == null && lc3LcdSession.Stage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Og() && lc3LcdSession.AnimationStageMs >= 0 && lc3LcdSession.AnimationPlayMs >= 0 && rig2.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[2] { 208, 221 }) && rig2.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig2.DiagnosticDd[3] = 2;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNO(), lc3LcdSession.ProbeAnimation(5).ExpectedStageMatch == false && lc3LcdSession.Error == null && lc3LcdSession.ShowAnimation(5), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig3 = new Rig
		{
			OmitCommand = 208
		};
		lc3LcdSession = rig3.Session();
		lc3LcdSession.ShowAnimation(9);
		Lc3LcdSession.AnimationReadback animationReadback2 = lc3LcdSession.ProbeAnimation(5);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNo(), lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NM() && animationReadback2.D0 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km() && animationReadback2.D0Result == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNP() && animationReadback2.ElapsedMs <= 3064 && rig3.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig4 = new Rig
		{
			ThrowDiagnosticSend = true
		};
		lc3LcdSession = rig4.Session();
		lc3LcdSession.ShowAnimation(9);
		Lc3LcdSession.AnimationReadback animationReadback3 = lc3LcdSession.ProbeAnimation(5);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNp(), lc3LcdSession.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NM() && animationReadback3.D0Result == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNQ() && animationReadback3.DdResult == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FNQ() && !animationReadback3.ExpectedStageMatch.HasValue && rig4.Sent.All((byte[] r) => Lc3LcdProtocol.IsReadCommand(r[1])), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}
}
