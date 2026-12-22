using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Win32;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class UiLang
{
	private sealed class Pat
	{
		public Regex Rx;

		public string En = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		public string? One;

		public int N;

		public int[] Data = Array.Empty<int>();
	}

	private sealed class Dict
	{
		public Dictionary<string, string> Exact = new Dictionary<string, string>();

		public List<Pat> Pats = new List<Pat>();

		public Dictionary<string, string> Frag = new Dictionary<string, string>();

		public Dictionary<(string Fa, string Ctx), string> Ctx = new Dictionary<(string, string), string>();

		public Regex? FragRx;
	}

	private static volatile bool _isEn;

	private static Dict? _dict;

	private static readonly object Gate = new object();

	private static readonly ConcurrentDictionary<string, string> Cache = new ConcurrentDictionary<string, string>();

	private static readonly ConcurrentDictionary<string, byte> Missed = new ConcurrentDictionary<string, byte>();

	private static readonly Dictionary<string, string> Unit = new Dictionary<string, string>
	{
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DfD()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMO(),
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERt()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV(),
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERU()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bT(),
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERu()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bT(),
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERV()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMO(),
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERv()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV(),
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERW()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERw(),
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERX()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUd(),
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERx()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqT(),
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERY()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERy(),
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERZ()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERz(),
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErA()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl(),
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Era()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC()
	};

	private static readonly Regex Proper = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErB());

	private static readonly Regex NumUnit = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erb());

	private static readonly Regex Sing = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErC());

	private static readonly Regex Plur = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erc());

	private static readonly string[] JMon = new string[12]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErD(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erd(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErE(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ere(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErF(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erf(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErG(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erg(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErH(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erh(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErI(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eri()
	};

	private static readonly Regex JalRx = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErJ() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc(), JMon) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erj());

	private static readonly Regex Spaces2 = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErK());

	private static readonly Regex LeadMark = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erk());

	private static readonly Regex TailMark = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErL());

	private static readonly Regex Ws = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwd());

	public static bool IsEn => _isEn;

	public static string Code
	{
		get
		{
			if (!_isEn)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rm();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN();
		}
	}

	public static RightToLeft Rtl
	{
		get
		{
			if (!_isEn)
			{
				return RightToLeft.Yes;
			}
			return RightToLeft.No;
		}
	}

	private static string RegKey => InstallationIdentity.Current.UserRegistryKey;

	public static Func<Stream?>? DictionarySource { get; set; }

	public static event Action? Changed;

	public static bool Set(string? lang)
	{
		lang = InstallationIdentity.Current.ResolveLanguage(lang?.ToLowerInvariant());
		bool flag = lang == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN() && Load();
		if (InstallationIdentity.Current.IsGlobal && !flag)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERc());
		}
		bool flag2 = flag;
		if (flag2 == _isEn)
		{
			return false;
		}
		_isEn = flag2;
		Cache.Clear();
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERD() + Code);
		try
		{
			UiLang.Changed?.Invoke();
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERd(), ex);
		}
		return true;
	}

	public static string T(string? s)
	{
		if (s == null)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		if (!_isEn || s.Length == 0)
		{
			return s;
		}
		if (!HasPersian(s) && !HasPersianDigit(s))
		{
			return s;
		}
		if (Cache.TryGetValue(s, out var value))
		{
			return value;
		}
		Dict dict = _dict;
		string text = s;
		if (dict != null)
		{
			int length = s.Length - s.TrimStart().Length;
			int num = s.Length - s.TrimEnd().Length;
			string text2 = Norm(s);
			string text3 = (HasPersian(text2) ? Tn(dict, text2, 0) : Punct(text2));
			if (text3 == null)
			{
				NoteMiss(text2);
			}
			if (text3 != null)
			{
				text3 = Number(text3);
				if (text3.Length > 0 && _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERE().IndexOf(text3[0]) >= 0)
				{
					length = 0;
				}
				string text4 = s.Substring(0, length);
				string text5 = text3;
				int num2 = s.Length - num;
				text = text4 + text5 + s.Substring(num2, s.Length - num2);
			}
		}
		if (Cache.Count > 4000)
		{
			Cache.Clear();
		}
		Cache[s] = text;
		return text;
	}

	public static string T(string? s, string ctx)
	{
		if (s == null)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		if (_isEn)
		{
			Dict dict = _dict;
			if (dict != null)
			{
				if (!dict.Ctx.TryGetValue((Norm(s), ctx), out var value))
				{
					return T(s);
				}
				return value;
			}
		}
		return s;
	}

	public static string TLines(string? s)
	{
		if (s != null)
		{
			if (_isEn)
			{
				return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ(), s.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ()).Split('\n').Select(T));
			}
			return s;
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	public static void Remember(string lang)
	{
		lang = InstallationIdentity.Current.ResolveLanguage(lang);
		try
		{
			if (lang == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN())
			{
				using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(RegKey))
				{
					registryKey.SetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN());
					return;
				}
			}
			using RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey(RegKey, writable: true);
			registryKey2?.DeleteValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERe(), throwOnMissingValue: false);
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERF() + ex.Message);
		}
	}

	public static string? Remembered()
	{
		if (InstallationIdentity.Current.IsGlobal)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN();
		}
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(RegKey);
			return (registryKey?.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERe()) as string == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN() : null;
		}
		catch
		{
			return null;
		}
	}

	public static string DetectDefault()
	{
		if (InstallationIdentity.Current.Edition != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kq())
		{
			return InstallationIdentity.Current.DefaultLanguage;
		}
		try
		{
			if (Fa(CultureInfo.CurrentUICulture) || Fa(CultureInfo.InstalledUICulture) || Fa(CultureInfo.CurrentCulture))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rm();
			}
			if (TimeZoneInfo.Local.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAJ())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rm();
			}
			foreach (InputLanguage installedInputLanguage in InputLanguage.InstalledInputLanguages)
			{
				if (Fa(installedInputLanguage.Culture))
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rm();
				}
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERf() + ex.Message + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERG());
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rm();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN();
		static bool Fa(CultureInfo? c)
		{
			bool flag = c != null;
			if (flag)
			{
				bool flag2 = c.TwoLetterISOLanguageName == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rm();
				if (!flag2)
				{
					string threeLetterISOLanguageName = c.ThreeLetterISOLanguageName;
					flag2 = ((threeLetterISOLanguageName == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erl() || threeLetterISOLanguageName == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErM() || threeLetterISOLanguageName == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erm()) ? true : false);
				}
				flag = flag2;
			}
			return flag;
		}
	}

	public static void NoteMiss(string? s)
	{
		if (_isEn && !string.IsNullOrWhiteSpace(s) && Missed.Count < 400)
		{
			string text = ((s.Length > 160) ? (s.Substring(0, 160) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDv()) : s);
			if (Missed.TryAdd(text, 0))
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERg() + text);
			}
		}
	}

	public static string Filter(string? f)
	{
		if (f == null)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		if (!_isEn)
		{
			return f;
		}
		string[] array = f.Split('|');
		for (int i = 0; i < array.Length; i += 2)
		{
			int num = i;
			string text = array[i];
			string text2 = ((!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERH())) ? ((!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERh())) ? ((!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERI())) ? T(text) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERj()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERJ()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERi());
			array[num] = text2;
		}
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc(), array);
	}

	private static string Number(string s)
	{
		return Plur.Replace(Sing.Replace(s, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERK()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERk());
	}

	private static string? Jalali(Match m)
	{
		try
		{
			PersianCalendar persianCalendar = new PersianCalendar();
			int day = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
			int month = Array.IndexOf(JMon, m.Groups[2].Value) + 1;
			DateTime now = DateTime.Now;
			int num = (m.Groups[3].Success ? int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture) : persianCalendar.GetYear(now));
			DateTime dateTime = persianCalendar.ToDateTime(num, month, day, 0, 0, 0, 0);
			if (!m.Groups[3].Success && dateTime > now)
			{
				dateTime = persianCalendar.ToDateTime(num - 1, month, day, 0, 0, 0, 0);
			}
			string text = dateTime.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERL(), CultureInfo.InvariantCulture);
			if (m.Groups[3].Success && dateTime.Year != now.Year)
			{
				text = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW() + dateTime.Year.ToString(CultureInfo.InvariantCulture);
			}
			return m.Groups[4].Success ? (text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW() + m.Groups[4].Value) : text;
		}
		catch (ArgumentOutOfRangeException)
		{
			return null;
		}
	}

	private static bool Load()
	{
		if (_dict != null)
		{
			return true;
		}
		lock (Gate)
		{
			if (_dict != null)
			{
				return true;
			}
			try
			{
				Func<Stream> dictionarySource = DictionarySource;
				byte[] array;
				if (dictionarySource != null)
				{
					using Stream stream = dictionarySource();
					if (stream == null)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERl());
						return false;
					}
					using MemoryStream memoryStream = new MemoryStream();
					stream.CopyTo(memoryStream);
					array = memoryStream.ToArray();
				}
				else
				{
					string text = Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERN());
					if (!File.Exists(text))
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERn() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERO());
						return false;
					}
					array = File.ReadAllBytes(text);
				}
				using JsonDocument jsonDocument = JsonDocument.Parse(array);
				JsonElement rootElement = jsonDocument.RootElement;
				Dict dict = new Dict();
				foreach (JsonProperty item in rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckv()).EnumerateObject())
				{
					dict.Exact[item.Name] = item.Value.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				foreach (JsonElement item2 in rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERo()).EnumerateArray())
				{
					JsonElement[] array2 = item2.EnumerateArray().ToArray();
					dict.Pats.Add(new Pat
					{
						Rx = new Regex(array2[0].GetString(), RegexOptions.CultureInvariant),
						En = (array2[1].GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
						One = ((array2.Length > 2 && array2[2].ValueKind == JsonValueKind.String) ? array2[2].GetString() : null),
						N = ((array2.Length > 3 && array2[3].ValueKind == JsonValueKind.Number) ? array2[3].GetInt32() : 0),
						Data = ((array2.Length > 4 && array2[4].ValueKind == JsonValueKind.Array) ? array2[4].EnumerateArray().Select(delegate(JsonElement x)
						{
							JsonElement jsonElement = x;
							return jsonElement.GetInt32();
						}).ToArray() : Array.Empty<int>())
					});
				}
				List<string> list = new List<string>();
				foreach (JsonElement item3 in rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERP()).EnumerateArray())
				{
					JsonElement[] array3 = item3.EnumerateArray().ToArray();
					string @string = array3[0].GetString();
					dict.Frag[@string] = array3[1].GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
					list.Add(Regex.Escape(@string));
				}
				if (list.Count > 0)
				{
					dict.FragRx = new Regex(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc(), list), RegexOptions.CultureInvariant);
				}
				if (rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERp(), out var value))
				{
					foreach (JsonElement item4 in value.EnumerateArray())
					{
						JsonElement[] array4 = item4.EnumerateArray().ToArray();
						if (array4.Length >= 3)
						{
							dict.Ctx[(array4[0].GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), array4[1].GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())] = array4[2].GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
						}
					}
				}
				_dict = dict;
				return true;
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERQ() + ex.Message);
				return false;
			}
		}
	}

	private static string? Tn(Dict d, string k, int depth)
	{
		if (!HasPersian(k))
		{
			return Punct(k);
		}
		if (d.Exact.TryGetValue(k, out var value))
		{
			return value;
		}
		Match match = JalRx.Match(k);
		if (match.Success)
		{
			string text = Jalali(match);
			if (text != null)
			{
				return text;
			}
		}
		Match match2 = LeadMark.Match(k);
		if (depth < 3 && match2.Success)
		{
			string text2 = Tn(d, match2.Groups[2].Value, depth + 1);
			if (text2 != null)
			{
				return match2.Groups[1].Value + text2;
			}
		}
		Match match3 = TailMark.Match(k);
		if (depth < 3 && match3.Success)
		{
			string text3 = Tn(d, match3.Groups[1].Value, depth + 1);
			if (text3 != null)
			{
				return text3 + match3.Groups[2].Value;
			}
		}
		if (depth < 3 && k.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), StringComparison.Ordinal) > 0)
		{
			string[] array = k.Split(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			List<string> list = new List<string>();
			string[] array2 = array;
			foreach (string k2 in array2)
			{
				string text4 = Tn(d, k2, depth + 1);
				if (text4 == null)
				{
					list = null;
					break;
				}
				list.Add(text4);
			}
			if (list != null)
			{
				return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list);
			}
		}
		foreach (Pat pat in d.Pats)
		{
			Match match4 = pat.Rx.Match(k);
			if (!match4.Success)
			{
				continue;
			}
			string text5 = ((pat.One != null && pat.N > 0 && match4.Groups[pat.N].Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk()) ? pat.One : pat.En);
			bool flag = true;
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (Match item in Regex.Matches(text5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERq()))
			{
				stringBuilder.Append(text5, num, item.Index - num);
				int num2 = int.Parse(item.Groups[1].Value, CultureInfo.InvariantCulture);
				string text6 = ((num2 < match4.Groups.Count) ? match4.Groups[num2].Value : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				string value2;
				if (!HasPersian(text6))
				{
					value2 = Punct(text6);
				}
				else
				{
					string text7 = ((depth < 3) ? Tn(d, text6.Trim(), depth + 1) : null);
					if (text7 == null && pat.Data.Contains(num2))
					{
						value2 = text6;
					}
					else if (text7 == null)
					{
						flag = false;
						value2 = text6;
					}
					else
					{
						string text8 = text6.Substring(0, text6.Length - text6.TrimStart().Length);
						string text9 = text6;
						int length = text6.TrimEnd().Length;
						string text10 = text9.Substring(length, text9.Length - length);
						bool flag2 = item.Index > 0 && _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERR().IndexOf(text5[item.Index - 1]) >= 0;
						value2 = text8 + ((item.Index > 0 && !flag2) ? MidCase(text7) : text7) + text10;
					}
				}
				stringBuilder.Append(value2);
				num = item.Index + item.Length;
			}
			stringBuilder.Append(text5, num, text5.Length - num);
			if (flag)
			{
				return Spaces2.Replace(stringBuilder.ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			}
		}
		Match match6 = NumUnit.Match(k);
		if (match6.Success && HasPersian(match6.Groups[2].Value) && (Unit.ContainsKey(match6.Groups[2].Value) || match6.Groups[2].Value.Split(' ').Length <= 2))
		{
			string value3 = match6.Groups[2].Value;
			string value4;
			string text11 = ((!Unit.TryGetValue(value3, out value4)) ? ((depth < 3) ? Tn(d, value3, depth + 1) : null) : value4);
			if (text11 != null)
			{
				if (text11.Length != 0)
				{
					return match6.Groups[1].Value + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + (Unit.ContainsKey(value3) ? text11 : MidCase(text11));
				}
				return match6.Groups[1].Value;
			}
		}
		if (depth < 3 && k.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFR(), StringComparison.Ordinal) > 0)
		{
			List<string> list2 = new List<string>();
			string[] array2 = k.Split(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFR());
			foreach (string k3 in array2)
			{
				string text12 = Tn(d, k3, depth + 1);
				if (string.IsNullOrEmpty(text12))
				{
					list2 = null;
					break;
				}
				list2.Add((list2.Count > 0) ? MidCase(text12) : text12);
			}
			if (list2 != null)
			{
				if (list2.Count != 2)
				{
					string text13 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list2.Take(list2.Count - 1));
					string text14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERr();
					List<string> list3 = list2;
					return text13 + text14 + list3[list3.Count - 1];
				}
				return list2[0] + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERr() + list2[1];
			}
		}
		if (d.FragRx != null)
		{
			string value5;
			string s = d.FragRx.Replace(k, (Match mm) => d.Frag.TryGetValue(mm.Value, out value5) ? value5 : mm.Value);
			if (!HasPersian(s))
			{
				return Spaces2.Replace(Punct(s), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET()).Trim();
			}
		}
		return null;
	}

	private static string MidCase(string t)
	{
		if (t.Length < 2 || !char.IsUpper(t[0]) || !char.IsLower(t[1]) || Proper.IsMatch(t))
		{
			return t;
		}
		if (Regex.IsMatch(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERS()))
		{
			return t;
		}
		char reference = char.ToLowerInvariant(t[0]);
		return string.Concat(new ReadOnlySpan<char>(ref reference), t.Substring(1, t.Length - 1));
	}

	private static bool HasPersian(string s)
	{
		foreach (char c in s)
		{
			if (c >= '\u0600' && c <= 'ۿ' && (c < '۰' || c > '۹') && (c < '٠' || c > '٬'))
			{
				return true;
			}
		}
		return false;
	}

	private static bool HasPersianDigit(string s)
	{
		foreach (char c in s)
		{
			if ((c >= '۰' && c <= '۹') || (c >= '٠' && c <= '٬'))
			{
				return true;
			}
		}
		return false;
	}

	private static string Digits(string s)
	{
		StringBuilder stringBuilder = new StringBuilder(s.Length);
		foreach (char c in s)
		{
			if (c >= '۰' && c <= '۹')
			{
				stringBuilder.Append((char)(48 + (c - 1776)));
				continue;
			}
			if (c >= '٠' && c <= '٩')
			{
				stringBuilder.Append((char)(48 + (c - 1632)));
				continue;
			}
			switch (c)
			{
			case '٪':
				stringBuilder.Append('%');
				break;
			case '٫':
				stringBuilder.Append('.');
				break;
			case '٬':
				stringBuilder.Append(',');
				break;
			default:
				stringBuilder.Append(c);
				break;
			}
		}
		return stringBuilder.ToString();
	}

	private static string Norm(string s)
	{
		return Ws.Replace(Digits(s).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Replace('\u00a0', ' ')
			.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET()).Trim();
	}

	private static string Punct(string s)
	{
		return s.Replace('،', ',').Replace('؛', ';').Replace('؟', '?')
			.Replace('«', '“')
			.Replace('»', '”');
	}
}
