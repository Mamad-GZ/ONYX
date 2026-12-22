using System;

namespace ONYX.Rgb;

public sealed class RgbLcdRouter
{
	public const int DetectMs = 5000;

	private readonly RgbLcdService _ryujin;

	private readonly LianLiLcdService _lianli;

	private readonly DeepCoolService? _deepcool;

	private readonly Lc3LcdService? _lc3;

	private readonly HydroShift2LcdService? _hydroshift2;

	private readonly Func<string> _detect;

	private readonly Func<long> _now;

	private readonly object _gate = new object();

	private string _family = "none";

	private long? _at;

	public string Family
	{
		get
		{
			lock (_gate)
			{
				return _family;
			}
		}
	}

	public RgbLcdRouter(RgbLcdService ryujin, LianLiLcdService lianli, Func<string> detect, Func<long> nowMs, DeepCoolService? deepcool = null, Lc3LcdService? lc3 = null, HydroShift2LcdService? hydroshift2 = null)
	{
		_ryujin = ryujin;
		_lianli = lianli;
		_deepcool = deepcool;
		_lc3 = lc3;
		_hydroshift2 = hydroshift2;
		_detect = detect;
		_now = nowMs;
	}

	public bool Handle(RgbLcdRequestDto? req, out RgbLcdDto dto, out string? err)
	{
		string text2;
		lock (_gate)
		{
			long num = _now();
			long? at = _at;
			if (at.HasValue)
			{
				long valueOrDefault = at.GetValueOrDefault();
				if (num - valueOrDefault <= 5000)
				{
					goto IL_0134;
				}
			}
			_at = num;
			string text;
			try
			{
				text = _detect();
			}
			catch (Exception ex)
			{
				RgbLog.Once("lcd:detect:" + ex.GetType().Name, "lcd detect threw " + ex.GetType().Name);
				text = "none";
			}
			bool flag = ((text == "ryujin" || text == "lianli") ? true : false);
			if ((flag || (text == "deepcool" && _deepcool != null) || (text == "lc3" && _lc3 != null) || (text == "hydroshift2" && _hydroshift2 != null)) && text != _family)
			{
				RgbLog.Info("lcd family " + text);
				_family = text;
			}
			goto IL_0134;
			IL_0134:
			text2 = _family;
			HydroShift2LcdService? hydroshift = _hydroshift2;
			if (hydroshift != null && hydroshift.OwnsRequest)
			{
				text2 = "hydroshift2";
			}
		}
		string text3 = req?.Act;
		string text4 = req?.ExpectedFamily;
		if (text4 != null && text4 != text2)
		{
			dto = new RgbLcdDto
			{
				Family = text2,
				State = "error",
				Why = "device_changed"
			};
			err = "device_changed";
			return false;
		}
		if (text2 == "hydroshift2" && _hydroshift2 != null)
		{
			return _hydroshift2.Handle(req, out dto, out err);
		}
		if (text2 == "lc3" && _lc3 != null)
		{
			return _lc3.Handle(req, out dto, out err);
		}
		string err2;
		if (text2 == "deepcool" && _deepcool != null)
		{
			bool flag2;
			switch (text3)
			{
			case "info":
			case "dc":
			case "stop":
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			if (flag2)
			{
				return _deepcool.Handle(req, out dto, out err);
			}
			_deepcool.Handle(new RgbLcdRequestDto
			{
				Act = "info"
			}, out dto, out err2);
			err = ((text3 == "sys") ? "use_dc" : "bad_request");
			return false;
		}
		if (text3 == "dc")
		{
			_ryujin.Handle(new RgbLcdRequestDto
			{
				Act = "info"
			}, out dto, out err2);
			dto.Family = ((text2 == "ryujin") ? "ryujin" : null);
			err = "bad_request";
			return false;
		}
		if (text2 == "lianli")
		{
			bool flag2;
			switch (text3)
			{
			case "sys":
			case "show":
			case "delete":
			case "preset":
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			if (flag2)
			{
				_lianli.Handle(new RgbLcdRequestDto
				{
					Act = "info"
				}, out dto, out err2);
				err = ((text3 == "sys") ? "use_frame" : "bad_request");
				return false;
			}
			return _lianli.Handle(req, out dto, out err);
		}
		if ((text3 == "frame" || text3 == "stop") ? true : false)
		{
			_ryujin.Handle(new RgbLcdRequestDto
			{
				Act = "info"
			}, out dto, out err2);
			dto.Family = ((text2 == "ryujin") ? "ryujin" : null);
			err = "bad_request";
			return false;
		}
		bool result = _ryujin.Handle(req, out dto, out err);
		dto.Family = ((text2 == "ryujin") ? "ryujin" : null);
		return result;
	}
}
