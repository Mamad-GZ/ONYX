using System;
using System.Threading;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class GigabyteFusion2UsbActivePolicy : HidReportPolicy
{
	private readonly Fusion2Layout _layout;

	private readonly bool _lampArrayFlag;

	private readonly int _len;

	private int _x1Armed;

	private int _controllerResetStage = -1;

	internal bool ControllerWideResetSupported { get; }

	public override int MaxReportLength => _len;

	public override int ConfigMaxPerSecond => 10;

	public GigabyteFusion2UsbActivePolicy(Fusion2Layout layout, bool lampArrayFlag, int reportLen, Fusion2ConfigTable? table = null)
	{
		_layout = layout;
		_lampArrayFlag = lampArrayFlag;
		_len = Math.Clamp(reportLen, 64, 1024);
		ControllerWideResetSupported = ((layout.Profile == "b850m-force" && layout.Chip == Fusion2Chip.It5711 && layout.DeviceNum == 0) & lampArrayFlag) && table != null && table.DeviceNum == 0 && table.Firmware == "1.0.29.6" && table.ChipId == 1460781056 && table.Flags == 3;
	}

	internal bool ArmControllerReset(RgbReinitReason reason)
	{
		bool flag = ControllerWideResetSupported;
		if (flag)
		{
			bool flag2;
			switch (reason)
			{
			case RgbReinitReason.Takeover:
			case RgbReinitReason.ReOwn:
			case RgbReinitReason.Reenumerated:
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			flag = flag2;
		}
		if (flag)
		{
			return Interlocked.CompareExchange(ref _controllerResetStage, 0, -1) == -1;
		}
		return false;
	}

	internal void DisarmControllerReset()
	{
		Interlocked.Exchange(ref _controllerResetStage, -1);
	}

	public void ArmLampArrayOff()
	{
		Interlocked.Exchange(ref _x1Armed, 1);
	}

	public void DisarmLampArrayOff()
	{
		Interlocked.Exchange(ref _x1Armed, 0);
	}

	public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> report, out HidRateClass rate, out string reason)
	{
		rate = HidRateClass.Config;
		if (kind != HidReportKind.FeatureSet)
		{
			reason = "fusion2: only feature set after identity";
			return false;
		}
		if (report.Length != _len || report[0] != 204 || !Fusion2Commands.TailZero(report, 64))
		{
			reason = "fusion2: shape";
			return false;
		}
		byte b = report[1];
		if ((b == 51 || b == 71 || b == 94) ? true : false)
		{
			reason = "fusion2: save/calibration/persistence 0x" + b.ToString("X2") + " never in phase 1";
			return false;
		}
		if (Fusion2Commands.IsGen2(b))
		{
			reason = "fusion2: gen2 scan never in phase 1";
			return false;
		}
		int num = Volatile.Read(in _controllerResetStage);
		if (num >= 0)
		{
			return AllowsControllerReset(report, num, out reason);
		}
		int num2 = Fusion2Packets.SlotIndex(b);
		if (num2 >= 0)
		{
			return AllowsEffect(report, num2, out reason);
		}
		switch (b)
		{
		case 40:
			if ((Fusion2ConfigTable.U32(report, 2) & ~_layout.FullMask) != 0 || !Fusion2Commands.TailZero(report, 6))
			{
				reason = "fusion2: apply mask";
				return false;
			}
			reason = "";
			return true;
		case 49:
			if (!Fusion2Commands.TailZero(report, 2))
			{
				reason = "fusion2: beat on refused";
				return false;
			}
			reason = "";
			return true;
		case 50:
			if ((report[2] & ~_layout.DirectModeBits) != 0 || !Fusion2Commands.TailZero(report, 3))
			{
				reason = "fusion2: header mode bits";
				return false;
			}
			reason = "";
			return true;
		case 52:
			if (!Fusion2Commands.TailZero(report, 5))
			{
				reason = "fusion2: led counts shape";
				return false;
			}
			reason = "";
			return true;
		case 72:
			if (report[2] != 0 || !Fusion2Commands.TailZero(report, 3))
			{
				reason = "fusion2: lamparray on (X2) never";
				return false;
			}
			if (!_lampArrayFlag || Interlocked.Exchange(ref _x1Armed, 0) != 1)
			{
				reason = "fusion2: X1 not armed";
				return false;
			}
			reason = "";
			return true;
		default:
		{
			Fusion2DirectChannel fusion2DirectChannel = _layout.DirectById(b);
			if ((object)fusion2DirectChannel != null)
			{
				rate = HidRateClass.Stream;
				int num3 = report[2] | (report[3] << 8);
				int num4 = report[4];
				if (num4 < 3 || num4 > 57 || num4 % 3 != 0 || num3 % 3 != 0 || num3 / 3 + num4 / 3 > fusion2DirectChannel.MaxLeds || !Fusion2Commands.TailZero(report, 5 + num4))
				{
					reason = "fusion2: direct shape";
					return false;
				}
				reason = "";
				return true;
			}
			reason = "fusion2: command 0x" + b.ToString("X2");
			return false;
		}
		}
	}

	public override bool IsSaveShaped(HidReportKind kind, ReadOnlySpan<byte> report)
	{
		return Fusion2Commands.IsSaveShaped(report);
	}

	private bool AllowsControllerReset(ReadOnlySpan<byte> report, int stage, out string reason)
	{
		bool num;
		if (stage < 0 || stage > 10)
		{
			if (stage != 11)
			{
				if (stage == 12 && report[1] == 49)
				{
					num = Fusion2Commands.TailZero(report, 2);
					goto IL_006e;
				}
			}
			else if (report[1] == 40 && Fusion2ConfigTable.U32(report, 2) == 2047)
			{
				num = Fusion2Commands.TailZero(report, 6);
				goto IL_006e;
			}
		}
		else if (report[1] == Fusion2Packets.SlotByte(stage))
		{
			num = Fusion2Commands.TailZero(report, 2);
			goto IL_006e;
		}
		goto IL_0082;
		IL_006e:
		if (num && Interlocked.CompareExchange(ref _controllerResetStage, stage + 1, stage) == stage)
		{
			reason = "";
			return true;
		}
		goto IL_0082;
		IL_0082:
		reason = "fusion2: controller reset sequence";
		return false;
	}

	private bool AllowsEffect(ReadOnlySpan<byte> r, int slot, out string reason)
	{
		if (!_layout.HasSlot(slot))
		{
			reason = "fusion2: slot not on this chip";
			return false;
		}
		uint num = Fusion2ConfigTable.U32(r, 2);
		byte b = r[11];
		if (((uint)b > 2u && b != 4) || 1 == 0)
		{
			reason = "fusion2: effect type " + b;
			return false;
		}
		if ((num & ~_layout.FullMask) != 0 || !Fusion2Commands.TailZero(r.Slice(0, 11), 6) || !Fusion2Commands.TailZero(r, 34))
		{
			reason = "fusion2: effect shape";
			return false;
		}
		reason = "";
		return true;
	}
}
