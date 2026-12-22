using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class Lc3LcdSession
{
	public sealed record AnimationReadback(string D0, string Dd, bool? ExpectedStageMatch, string D0Result, string DdResult, long ElapsedMs)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUf());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUG());
			builder.Append((object?)D0);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUg());
			builder.Append((object?)Dd);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUH());
			builder.Append(ExpectedStageMatch.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUh());
			builder.Append((object?)D0Result);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUI());
			builder.Append((object?)DdResult);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUi());
			builder.Append(ElapsedMs.ToString());
			return true;
		}
	}

	public const int CommandWaitMs = 1500;

	public const int NotificationWaitMs = 5000;

	public const int AnimationChunkWaitMs = 10000;

	public const int AnimationCommitWaitMs = 15000;

	private const int MaxFrames = 128;

	private const int MaxPendingNotifications = 16;

	private readonly IRyujinLink _io;

	private readonly Func<long> _now;

	private readonly Queue<byte[]> _pending = new Queue<byte[]>();

	private long _stageBegan;

	public string? Error { get; private set; }

	public int ForeignFrames { get; private set; }

	public string Stage { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();


	public long StageElapsedMs => Math.Max(0L, _now() - _stageBegan);

	public int BytesTransferred { get; private set; }

	public long FlashCommitMs { get; private set; } = -1L;


	public long AnimationStageMs { get; private set; } = -1L;


	public long AnimationPlayMs { get; private set; } = -1L;


	public Lc3LcdSession(IRyujinLink io, Func<long> nowMs)
	{
		_io = io;
		_now = nowMs;
	}

	public AnimationReadback ProbeAnimation(int slot)
	{
		string error = Error;
		long num = _now();
		byte[] array = null;
		byte[] array2 = null;
		string reference2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nZ();
		string reference3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nZ();
		try
		{
			array = Probe(208, 10, out reference2);
			array2 = Probe(221, 7, out reference3);
			bool? expectedStageMatch = ((array2 == null || !ValidAnimationSlot(slot)) ? null : new bool?(array2.SequenceEqual(Lc3LcdProtocol.StageAnimation(slot).Skip(3).Take(7))));
			return new AnimationReadback((array == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km() : Convert.ToHexString(array), (array2 == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km() : Convert.ToHexString(array2), expectedStageMatch, reference2, reference3, Math.Max(0L, _now() - num));
		}
		finally
		{
			Error = error;
		}
		byte[]? Probe(byte command, int length, out string reference)
		{
			try
			{
				Error = null;
				byte[] array3 = Exchange(Lc3LcdProtocol.Read(command), requireDataStatus: true);
				if (array3 == null)
				{
					reference = Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nG();
					return null;
				}
				if (array3.Length < length + 3)
				{
					reference = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OT();
					return null;
				}
				reference = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ot();
				return array3.Skip(3).Take(length).ToArray();
			}
			catch (Exception ex)
			{
				reference = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OU() + ex.GetType().Name;
				return null;
			}
		}
	}

	public Lc3LcdProtocol.Identity? ReadIdentity()
	{
		Error = null;
		string text = ReadString(134);
		if (text == null)
		{
			return null;
		}
		string text2 = ReadString(130);
		if (text2 == null)
		{
			return null;
		}
		string text3 = ReadString(129);
		if (text3 == null)
		{
			return null;
		}
		string text4 = ReadString(133);
		if (text4 != null)
		{
			return new Lc3LcdProtocol.Identity(text, text2, text3, text4);
		}
		return null;
	}

	private string? ReadString(byte command)
	{
		string? text = Lc3LcdProtocol.ParseString(Exchange(Lc3LcdProtocol.Read(command)), command);
		if (text == null && Error == null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nz());
			defaultInterpolatedStringHandler.AppendFormatted(command, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OA());
			string text3 = (Error = defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return text;
	}

	public byte[]? ReadConfig()
	{
		Error = null;
		byte[]? array = Lc3LcdProtocol.ParseConfig(Exchange(Lc3LcdProtocol.Status()));
		if (array == null && Error == null)
		{
			string text2 = (Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Oa());
		}
		return array;
	}

	public Lc3LcdProtocol.Disk? ReadDisk()
	{
		Error = null;
		Lc3LcdProtocol.Disk? disk = Lc3LcdProtocol.ParseDisk(Exchange(Lc3LcdProtocol.DiskInfo()));
		if ((object)disk == null && Error == null)
		{
			string text2 = (Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OB());
		}
		return disk;
	}

	public bool SetBacklight(int percent)
	{
		Error = null;
		if (percent < 0 || percent > 100)
		{
			return Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR());
		}
		byte[] array = ReadConfig();
		if (array != null)
		{
			return ApplyConfig(Lc3LcdProtocol.WriteBacklight(array, percent));
		}
		return false;
	}

	public bool SetRotation(int degrees)
	{
		Error = null;
		if (degrees != 0 && degrees != 15)
		{
			return Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ob());
		}
		byte[] array = ReadConfig();
		if (array != null)
		{
			return ApplyConfig(Lc3LcdProtocol.WriteRotation(array, degrees));
		}
		return false;
	}

	public bool SetPower(int percent)
	{
		Error = null;
		if (percent < 0 || percent > 100)
		{
			return Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR());
		}
		if (percent == 0)
		{
			SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OC());
			if (!SetBacklight(0))
			{
				return false;
			}
			SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Oc());
			return Exchange(Lc3LcdProtocol.Blank()) != null;
		}
		SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OD());
		if (!ShowPreset())
		{
			return false;
		}
		SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OC());
		return SetBacklight(percent);
	}

	private bool ApplyConfig(byte[] report)
	{
		if (Exchange(report) == null)
		{
			return false;
		}
		byte[] array = ReadConfig();
		if (array == null)
		{
			return false;
		}
		if (!array.SequenceEqual(report.Skip(3).Take(14)))
		{
			return Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Od());
		}
		return true;
	}

	public bool ShowPreset()
	{
		Error = null;
		return Exchange(Lc3LcdProtocol.Preset()) != null;
	}

	public bool Sys(string label, string value, bool enter)
	{
		Error = null;
		if (!Lc3LcdProtocol.SysTextOk(label, value))
		{
			return Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NN());
		}
		if (enter)
		{
			SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OE());
			if (Exchange(Lc3LcdProtocol.SysConfig()) == null)
			{
				return false;
			}
			SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Oe());
			if (Exchange(Lc3LcdProtocol.StageSys()) == null)
			{
				return false;
			}
			SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OF());
			if (Exchange(Lc3LcdProtocol.CommitSys()) == null)
			{
				return false;
			}
		}
		SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Of());
		return Exchange(Lc3LcdProtocol.SysValue(label, value)) != null;
	}

	public bool ShowJpeg(int slot)
	{
		Error = null;
		if (!ValidSlot(slot))
		{
			return Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NM());
		}
		if (Exchange(Lc3LcdProtocol.StageJpeg(slot)) != null)
		{
			return Exchange(Lc3LcdProtocol.PlayJpeg(slot)) != null;
		}
		return false;
	}

	public bool ShowAnimation(int slot)
	{
		Error = null;
		long num2 = (AnimationPlayMs = -1L);
		long animationStageMs = num2;
		AnimationStageMs = animationStageMs;
		SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OG());
		if (!ValidAnimationSlot(slot))
		{
			return Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NM());
		}
		long num3 = _now();
		bool num4 = Exchange(Lc3LcdProtocol.StageAnimation(slot)) != null;
		AnimationStageMs = Math.Max(0L, _now() - num3);
		if (!num4)
		{
			return false;
		}
		SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Og());
		long num5 = _now();
		bool result = Exchange(Lc3LcdProtocol.PlayAnimation(slot)) != null;
		AnimationPlayMs = Math.Max(0L, _now() - num5);
		return result;
	}

	public bool DeleteJpeg(int slot)
	{
		Error = null;
		if (!ValidSlot(slot))
		{
			return Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NM());
		}
		if (Exchange(Lc3LcdProtocol.SelectJpeg(slot), requireDataStatus: true) != null && Exchange(Lc3LcdProtocol.DeleteSlot(), requireDataStatus: true) != null)
		{
			return Notification(19, 3);
		}
		return false;
	}

	public bool DeleteAnimation(int slot)
	{
		Error = null;
		SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OH());
		if (!ValidAnimationSlot(slot))
		{
			return Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NM());
		}
		if (Exchange(Lc3LcdProtocol.SelectAnimation(slot), requireDataStatus: true) == null)
		{
			return false;
		}
		SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Oh());
		if (Exchange(Lc3LcdProtocol.DeleteSlot(), requireDataStatus: true) != null)
		{
			return Notification(19, 3);
		}
		return false;
	}

	public bool UploadJpeg(byte[] jpeg, int slot, Action<int>? progress = null)
	{
		Error = null;
		if (!ValidSlot(slot))
		{
			return Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NM());
		}
		if (!Lc3LcdProtocol.ValidateJpeg(jpeg, out var reason))
		{
			return Fail(reason);
		}
		return Upload(jpeg, slot, animation: false, progress);
	}

	public bool UploadAnimation(byte[] avi, int slot, Action<int>? progress = null)
	{
		Error = null;
		SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OI());
		if (!ValidAnimationSlot(slot))
		{
			return Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NM());
		}
		if (!Lc3Avi.Validate(avi, out Lc3Avi.Info _, out string reason))
		{
			return Fail(reason);
		}
		return Upload(avi, slot, animation: true, progress);
	}

	private bool Upload(byte[] file, int slot, bool animation, Action<int>? progress)
	{
		BytesTransferred = 0;
		FlashCommitMs = -1L;
		SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Oi());
		Lc3LcdProtocol.Disk disk = ReadDisk();
		if ((object)disk == null)
		{
			return false;
		}
		if ((long)disk.FreeKb * 1024L < file.Length)
		{
			return Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OJ());
		}
		progress?.Invoke(0);
		SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Oj());
		if (Exchange(Lc3LcdProtocol.BeginUpload()) == null || !Notification(18))
		{
			return false;
		}
		SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OK());
		if (Exchange(animation ? Lc3LcdProtocol.SelectAnimation(slot) : Lc3LcdProtocol.SelectJpeg(slot), requireDataStatus: true) == null)
		{
			return false;
		}
		SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ok());
		if (Exchange(Lc3LcdProtocol.OpenSlot(), requireDataStatus: true) == null || !Notification(19, 1))
		{
			return false;
		}
		SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OL());
		byte[] array = Exchange(animation ? Lc3LcdProtocol.AnimationLength(file.Length) : Lc3LcdProtocol.JpegLength(file.Length), requireDataStatus: true);
		if (array == null)
		{
			return false;
		}
		if (array.Length < 5)
		{
			return Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ol());
		}
		int num = array[3] | (array[4] << 8);
		bool flag = ((num <= 0 || num > 4096) ? true : false);
		if (flag)
		{
			return Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OM());
		}
		int num2 = 0;
		foreach (byte[] item in Lc3LcdProtocol.Chunks(file, num))
		{
			SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Om());
			if (!Drain())
			{
				flag = false;
			}
			else if (!_io.Bulk(item))
			{
				flag = Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ON());
			}
			else
			{
				if (Notification(20, -1, item.Length, animation ? 10000 : 5000))
				{
					int num4 = (BytesTransferred = num2 + item.Length);
					num2 = num4;
					progress?.Invoke((int)((long)num2 * 99L / file.Length));
					continue;
				}
				flag = false;
			}
			goto IL_0274;
		}
		SetStage(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.On());
		long num5 = _now();
		bool num6 = Exchange(Lc3LcdProtocol.CommitUpload(), requireDataStatus: true) != null && Notification(19, 255, -1, animation ? 15000 : 5000);
		FlashCommitMs = Math.Max(0L, _now() - num5);
		if (!num6)
		{
			return false;
		}
		progress?.Invoke(100);
		return true;
		IL_0274:
		return flag;
	}

	private static bool ValidSlot(int slot)
	{
		if (slot >= 0)
		{
			return slot < 10;
		}
		return false;
	}

	private static bool ValidAnimationSlot(int slot)
	{
		if (slot >= 0)
		{
			return slot < 6;
		}
		return false;
	}

	private void SetStage(string stage)
	{
		Stage = stage;
		_stageBegan = _now();
	}

	private bool Fail(string error)
	{
		Error = error;
		return false;
	}

	private byte[]? Exchange(byte[] request, bool requireDataStatus = false)
	{
		if (!Lc3LcdProtocol.Allowed(request))
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OO());
		}
		if (!Drain())
		{
			return null;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (!_io.Send(request))
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Oo());
			defaultInterpolatedStringHandler.AppendFormatted(request[1], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OP());
			Fail(defaultInterpolatedStringHandler.ToStringAndClear());
			return null;
		}
		long num = _now() + 1500;
		for (int i = 0; i < 128; i++)
		{
			long num2 = num - _now();
			if (num2 <= 0)
			{
				break;
			}
			byte[] array = _io.Read((int)Math.Min(num2, 1500L));
			if (array == null)
			{
				continue;
			}
			if (Lc3LcdProtocol.IsResponse(array, request[1]))
			{
				if (array[2] == 0 || (!requireDataStatus && array[2] == 1))
				{
					return array;
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Oo());
				defaultInterpolatedStringHandler.AppendFormatted(request[1], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Op());
				defaultInterpolatedStringHandler.AppendFormatted(array[2], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
				Fail(defaultInterpolatedStringHandler.ToStringAndClear());
				return null;
			}
			int num3 = array.Length;
			if (num3 >= 3 && num3 <= 65 && array[0] == 238)
			{
				if (_pending.Count >= 16)
				{
					Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OQ());
					return null;
				}
				_pending.Enqueue(array);
			}
			else
			{
				ForeignFrames++;
			}
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Oo());
		defaultInterpolatedStringHandler.AppendFormatted(request[1], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Oq());
		Fail(defaultInterpolatedStringHandler.ToStringAndClear());
		return null;
	}

	private bool Notification(byte subcode, int operation = -1, int chunkLength = -1, int timeoutMs = 5000)
	{
		long num = _now() + timeoutMs;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		for (int i = 0; i < 128; i++)
		{
			long num2 = num - _now();
			if (num2 <= 0)
			{
				break;
			}
			byte[] array = ((_pending.Count > 0) ? _pending.Dequeue() : _io.Read((int)Math.Min(num2, timeoutMs)));
			if (array == null)
			{
				continue;
			}
			int num3 = array.Length;
			if (num3 < 3 || num3 > 65 || false || array[0] != 238 || array[1] != subcode)
			{
				ForeignFrames++;
				continue;
			}
			if (array[2] != 0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OR());
				defaultInterpolatedStringHandler.AppendFormatted(subcode, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Op());
				defaultInterpolatedStringHandler.AppendFormatted(array[2], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
				return Fail(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			if (operation >= 0 && (array.Length < 4 || array[3] != operation))
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OR());
				defaultInterpolatedStringHandler.AppendFormatted(subcode, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Or());
				return Fail(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			if (chunkLength >= 0 && (array.Length < 5 || (array[3] | (array[4] << 8)) != chunkLength))
			{
				return Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OS());
			}
			return true;
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OR());
		defaultInterpolatedStringHandler.AppendFormatted(subcode, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Oq());
		return Fail(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private bool Drain()
	{
		_pending.Clear();
		for (int i = 0; i < 16; i++)
		{
			if (_io.Read(1) == null)
			{
				return true;
			}
			ForeignFrames++;
		}
		return Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Os());
	}
}
