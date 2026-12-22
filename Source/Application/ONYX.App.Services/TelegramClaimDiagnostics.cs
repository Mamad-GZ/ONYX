using System;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class TelegramClaimDiagnostics
{
	internal static string FailureTitle(string phase, bool english)
	{
		if (!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqr()))
		{
			if (!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZX()))
			{
				if (!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqS()))
				{
					if (!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoI()))
					{
						if (phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xm())
						{
							return Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eom(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoN(), english);
						}
						return Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eon(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoO(), english);
					}
					return Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eol(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoM(), english);
				}
				return Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eok(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoL(), english);
			}
			return Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eoj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoK(), english);
		}
		return Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eoi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoJ(), english);
	}

	internal static string Phase(string phase, bool english)
	{
		if (!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqr()))
		{
			if (!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZX()))
			{
				if (!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqS()))
				{
					if (!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoI()))
					{
						if (!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xm()))
						{
							if (phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eoo())
							{
								if (!english)
								{
									return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoU();
								}
								return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eou();
							}
							if (!english)
							{
								return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoV();
							}
							return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eov();
						}
						if (!english)
						{
							return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoT();
						}
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eot();
					}
					if (!english)
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoS();
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eos();
				}
				if (!english)
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoR();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eor();
			}
			if (!english)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoQ();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eoq();
		}
		if (!english)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoP();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eop();
	}

	internal static string Transport<T>(string phase, ApiResult<T> result, bool english) where T : class
	{
		string text;
		switch (result.FailKind)
		{
		case ApiFailKind.NotConfigured:
			text = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eow(), english);
			break;
		case ApiFailKind.NoRoute:
			text = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eox(), english);
			break;
		case ApiFailKind.Dns:
			text = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eoy(), english);
			break;
		case ApiFailKind.Proxy:
			text = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eoz(), english);
			break;
		case ApiFailKind.Tls:
			text = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPa(), english);
			break;
		case ApiFailKind.TlsBlocked:
			text = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPb(), english);
			break;
		case ApiFailKind.Network:
			text = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPc(), english);
			break;
		case ApiFailKind.Timeout:
			text = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPd(), english);
			break;
		case ApiFailKind.BadResponse:
		{
			string responseIssue = result.ResponseIssue;
			string text2 = ((responseIssue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPE()) ? Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPG(), english) : ((!(responseIssue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPe())) ? ((!(responseIssue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPF())) ? Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPJ(), english) : Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPI(), english)) : Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPH(), english)));
			text = text2;
			break;
		}
		default:
			text = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPK(), english);
			break;
		}
		string text3 = text;
		int? http = result.HttpStatusCode ?? HttpStatus(result.FailDetail);
		text = result.ResponseIssue;
		string text4 = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPE() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPe() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPF()) ? true : false)) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPk() + result.ResponseIssue) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		return Phase(phase, english) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + text3 + Suffix(phase, result.FailKind.ToString() + text4, http);
	}

	internal static string Server(string phase, string? error, string? status, int? http, bool english)
	{
		string text = SafeCode(error);
		string text2 = SafeStatus(status);
		string text3 = text;
		string text4;
		char c;
		if (text3 != null)
		{
			switch (text3.Length)
			{
			case 11:
				break;
			case 29:
				goto IL_00fa;
			case 20:
				goto IL_010f;
			case 17:
				goto IL_017b;
			case 14:
				goto IL_01cd;
			case 13:
				goto IL_0271;
			case 12:
				goto IL_030b;
			case 19:
				goto IL_03d9;
			case 30:
				goto IL_042b;
			case 15:
				goto IL_0450;
			default:
				goto IL_04cd;
			case 21:
				goto IL_04e2;
			}
			c = text3[0];
			if (c != 's')
			{
				if (c == 'u' && text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km())
				{
					text4 = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPV(), english);
					goto IL_04ab;
				}
			}
			else if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xv())
			{
				text4 = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpC(), english);
				goto IL_04ab;
			}
		}
		goto IL_04cd;
		IL_00e2:
		text4 = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eph(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpI(), english);
		goto IL_04ab;
		IL_0450:
		c = text3[0];
		if (c != 'i')
		{
			if (c != 'p')
			{
				if (c == 'r' && text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPO())
				{
					goto IL_0259;
				}
			}
			else if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPo())
			{
				goto IL_00e2;
			}
		}
		else if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ENs())
		{
			text4 = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpH(), english);
			goto IL_04ab;
		}
		goto IL_04cd;
		IL_0259:
		text4 = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPX(), english);
		goto IL_04ab;
		IL_04ab:
		string text5 = text4;
		return Phase(phase, english) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + text5 + Suffix(phase, text, http, text2);
		IL_042b:
		if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPR())
		{
			text4 = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPZ(), english);
			goto IL_04ab;
		}
		goto IL_04cd;
		IL_010f:
		c = text3[0];
		if (c != 'c')
		{
			if (c != 'i')
			{
				if (c == 'l' && text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPL())
				{
					text4 = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPW(), english);
					goto IL_04ab;
				}
			}
			else if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPl())
			{
				goto IL_04ef;
			}
		}
		else if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPM())
		{
			goto IL_04ef;
		}
		goto IL_04cd;
		IL_0271:
		c = text3[0];
		if (c != 'i')
		{
			if (c == 'm' && text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPS())
			{
				if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duj())
				{
					text4 = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpM(), english);
				}
				else
				{
					if (!(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ENR()))
					{
						goto IL_04cd;
					}
					text4 = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpN(), english);
				}
				goto IL_04ab;
			}
		}
		else if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPr())
		{
			text4 = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpE(), english);
			goto IL_04ab;
		}
		goto IL_04cd;
		IL_030b:
		c = text3[2];
		if ((uint)c <= 107u)
		{
			if (c != 'a')
			{
				if (c == 'k' && text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPN())
				{
					text4 = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpF(), english);
					goto IL_04ab;
				}
			}
			else if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tP())
			{
				text4 = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpG(), english);
				goto IL_04ab;
			}
		}
		else if (c != 'p')
		{
			if (c != 't')
			{
				if (c == 'v' && text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yq())
				{
					text4 = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpD(), english);
					goto IL_04ab;
				}
			}
			else if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPn())
			{
				goto IL_0504;
			}
		}
		else if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPm())
		{
			goto IL_0259;
		}
		goto IL_04cd;
		IL_00fa:
		if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPP())
		{
			goto IL_0259;
		}
		goto IL_04cd;
		IL_03d9:
		c = text3[0];
		if (c != 'i')
		{
			if (c == 'r' && text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPs())
			{
				goto IL_00e2;
			}
		}
		else if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPT())
		{
			text4 = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpK(), english);
			goto IL_04ab;
		}
		goto IL_04cd;
		IL_017b:
		c = text3[0];
		if (c != 't')
		{
			if (c == 'u' && text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPU())
			{
				text4 = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpL(), english);
				goto IL_04ab;
			}
		}
		else if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPt())
		{
			goto IL_0504;
		}
		goto IL_04cd;
		IL_04cd:
		text4 = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpO(), english);
		goto IL_04ab;
		IL_01cd:
		c = text3[0];
		if (c != 'c')
		{
			if (c != 'd')
			{
				if (c == 'i' && text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPQ())
				{
					goto IL_04ef;
				}
			}
			else if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mg())
			{
				goto IL_00e2;
			}
		}
		else if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPq())
		{
			text4 = ((!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqr())) ? Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpB(), english) : Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpA(), english));
			goto IL_04ab;
		}
		goto IL_04cd;
		IL_0504:
		text4 = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpJ(), english);
		goto IL_04ab;
		IL_04ef:
		text4 = Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPY(), english);
		goto IL_04ab;
		IL_04e2:
		if (!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPp()))
		{
			goto IL_04cd;
		}
		goto IL_04ef;
	}

	internal static string Local(string phase, Exception ex, bool english)
	{
		string text = ((!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoI())) ? ((!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eoo())) ? Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpR(), english) : Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpQ(), english)) : Text(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpP(), english));
		string text2 = text;
		return Phase(phase, english) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + text2 + Suffix(phase, ex.GetType().Name, null);
	}

	internal static bool CanRetryConfirmation<T>(ApiResult<T> result, string? error, bool incomplete = false) where T : class
	{
		if (!result.TransportOk)
		{
			return result.FailKind != ApiFailKind.NotConfigured;
		}
		bool flag = incomplete;
		if (!flag)
		{
			string text = SafeCode(error);
			flag = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epr() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgA() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpS() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nt() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPq() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xv()) ? true : false);
		}
		return flag;
	}

	internal static string SafeCode(string? value)
	{
		if (value != null)
		{
			switch (value.Length)
			{
			case 11:
			{
				char c5 = value[0];
				if (c5 != 's')
				{
					if (c5 != 'u' || !(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km()))
					{
						break;
					}
				}
				else if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xv()))
				{
					break;
				}
				goto IL_032f;
			}
			case 12:
				switch (value[2])
				{
				case 'p':
					break;
				case 'a':
					goto IL_0304;
				case 't':
					goto IL_0313;
				case 'k':
					goto IL_0322;
				case 'r':
					goto IL_0331;
				case 'v':
					goto IL_036d;
				default:
					goto end_IL_0010;
				}
				if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPm()))
				{
					break;
				}
				goto IL_032f;
			case 15:
				switch (value[0])
				{
				case 'r':
					break;
				case 'p':
					goto IL_0340;
				case 'i':
					goto IL_034f;
				case 't':
					goto IL_035e;
				default:
					goto end_IL_0010;
				}
				if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPO()))
				{
					break;
				}
				goto IL_032f;
			case 20:
			{
				char c2 = value[0];
				if (c2 != 'c')
				{
					if (c2 != 'i')
					{
						if (c2 != 'l' || !(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPL()))
						{
							break;
						}
					}
					else if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPl()))
					{
						break;
					}
				}
				else if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPM()))
				{
					break;
				}
				goto IL_032f;
			}
			case 14:
			{
				char c4 = value[4];
				if ((uint)c4 <= 108u)
				{
					if (c4 != 'c')
					{
						if (c4 != 'l' || !(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPQ()))
						{
							break;
						}
					}
					else if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mg()))
					{
						break;
					}
				}
				else if (c4 != 'm')
				{
					if (c4 != 'r' || !(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgA()))
					{
						break;
					}
				}
				else if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPq()))
				{
					break;
				}
				goto IL_032f;
			}
			case 19:
			{
				char c3 = value[0];
				if (c3 != 'i')
				{
					if (c3 != 'r' || !(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPs()))
					{
						break;
					}
				}
				else if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPT()))
				{
					break;
				}
				goto IL_032f;
			}
			case 17:
			{
				char c = value[0];
				if (c != 't')
				{
					if (c != 'u' || !(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPU()))
					{
						break;
					}
				}
				else if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPt()))
				{
					break;
				}
				goto IL_032f;
			}
			case 21:
				if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPp()))
				{
					break;
				}
				goto IL_032f;
			case 13:
				if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPr()))
				{
					break;
				}
				goto IL_032f;
			case 4:
				if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nt()))
				{
					break;
				}
				goto IL_032f;
			case 30:
				if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPR()))
				{
					break;
				}
				goto IL_032f;
			case 29:
				{
					if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPP()))
					{
						break;
					}
					goto IL_032f;
				}
				IL_0331:
				if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epr()))
				{
					break;
				}
				goto IL_032f;
				IL_0313:
				if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPn()))
				{
					break;
				}
				goto IL_032f;
				IL_0304:
				if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tP()))
				{
					break;
				}
				goto IL_032f;
				IL_032f:
				return value;
				IL_0322:
				if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPN()))
				{
					break;
				}
				goto IL_032f;
				IL_035e:
				if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpS()))
				{
					break;
				}
				goto IL_032f;
				IL_0340:
				if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPo()))
				{
					break;
				}
				goto IL_032f;
				IL_034f:
				if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ENs()))
				{
					break;
				}
				goto IL_032f;
				IL_036d:
				if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yq()))
				{
					break;
				}
				goto IL_032f;
				end_IL_0010:
				break;
			}
		}
		if (value == null || value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPS();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eps();
	}

	internal static string SafeStatus(string? value)
	{
		if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY()) && !(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpT()) && !(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRe()) && !(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ept()) && !(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duj()) && !(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ENR()))
		{
			if (value == null || value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpU();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epu();
		}
		return value;
	}

	internal static int? HttpStatus(string? value)
	{
		if (!int.TryParse(value, out var result) || result < 100 || result > 599)
		{
			return null;
		}
		return result;
	}

	private static string Suffix(string phase, string code, int? http, string? status = null)
	{
		string[] obj = new string[7]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzO(),
			phase,
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS(),
			code,
			null,
			null,
			null
		};
		string text2;
		if (http.HasValue)
		{
			int valueOrDefault = http.GetValueOrDefault();
			if (valueOrDefault >= 100 && valueOrDefault <= 599)
			{
				string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpV();
				int? num = http;
				int? num2 = num;
				text2 = text + num2;
				goto IL_0060;
			}
		}
		text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		goto IL_0060;
		IL_0060:
		obj[4] = text2;
		obj[5] = ((status == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Epv() + status));
		obj[6] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY();
		return string.Concat(obj);
	}

	private static string Text(string english, string persian, bool useEnglish)
	{
		if (!useEnglish)
		{
			return persian;
		}
		return english;
	}
}
