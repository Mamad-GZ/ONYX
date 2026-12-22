using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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

	private string _family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();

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
					goto IL_0130;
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
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oo() + ex.GetType().Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oP() + ex.GetType().Name);
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();
			}
			if ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb() || false || (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA() && _deepcool != null) || (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm() && _lc3 != null) || (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE() && _hydroshift2 != null)) && text != _family)
			{
				RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oQ() + text);
				_family = text;
			}
			goto IL_0130;
			IL_0130:
			text2 = _family;
			HydroShift2LcdService hydroshift = _hydroshift2;
			if (hydroshift != null && hydroshift.OwnsRequest)
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE();
			}
		}
		string text3 = req?.Act;
		string text4 = req?.ExpectedFamily;
		if (text4 != null && text4 != text2)
		{
			dto = new RgbLcdDto
			{
				Family = text2,
				State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(),
				Why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mg()
			};
			err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mg();
			return false;
		}
		if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE() && _hydroshift2 != null)
		{
			return _hydroshift2.Handle(req, out dto, out err);
		}
		if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm() && _lc3 != null)
		{
			return _lc3.Handle(req, out dto, out err);
		}
		string err2;
		if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA() && _deepcool != null)
		{
			if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp() || text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MQ() || ((text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq()) ? true : false))
			{
				return _deepcool.Handle(req, out dto, out err);
			}
			_deepcool.Handle(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
			}, out dto, out err2);
			err = ((text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oq() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mr());
			return false;
		}
		if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MQ())
		{
			_ryujin.Handle(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
			}, out dto, out err2);
			dto.Family = ((text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op() : null);
			err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mr();
			return false;
		}
		if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb())
		{
			if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo() || text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK() || text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk() || ((text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()) ? true : false))
			{
				_lianli.Handle(new RgbLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
				}, out dto, out err2);
				err = ((text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mr());
				return false;
			}
			return _lianli.Handle(req, out dto, out err);
		}
		if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC() || ((text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq()) ? true : false))
		{
			_ryujin.Handle(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
			}, out dto, out err2);
			dto.Family = ((text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op() : null);
			err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mr();
			return false;
		}
		bool result = _ryujin.Handle(req, out dto, out err);
		dto.Family = ((text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op() : null);
		return result;
	}
}
