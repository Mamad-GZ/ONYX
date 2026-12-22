using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class WebcamDevices
{
	public sealed record Device(string Name, string Path)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoF());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBa());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyt());
			builder.Append((object?)Path);
			return true;
		}
	}

	public sealed record Mode(int W, int H, double MinFps, double MaxFps, string Codec, string PixFmt)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gof());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoG());
			builder.Append(W.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eja());
			builder.Append(H.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gog());
			builder.Append(MinFps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoH());
			builder.Append(MaxFps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Goh());
			builder.Append((object?)Codec);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoI());
			builder.Append((object?)PixFmt);
			return true;
		}
	}

	public sealed record Choice(int W, int H, int Fps, string FpsArg, bool Mjpeg, bool DeviceDefaults = false)
	{
		public string Id
		{
			get
			{
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(2, 3, invariantCulture);
				handler.AppendFormatted(W);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				handler.AppendFormatted(H);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
				handler.AppendFormatted(Fps);
				return string.Create(invariantCulture, ref handler);
			}
		}

		public string Res
		{
			get
			{
				if (!DeviceDefaults)
				{
					IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
					DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(1, 2, invariantCulture);
					handler.AppendFormatted(W);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKz());
					handler.AppendFormatted(H);
					return string.Create(invariantCulture, ref handler);
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
		}

		public string Label
		{
			get
			{
				if (!DeviceDefaults)
				{
					IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
					DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(8, 3, invariantCulture);
					handler.AppendFormatted(W);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKz());
					handler.AppendFormatted(H);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
					handler.AppendFormatted(Fps);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRV());
					return string.Create(invariantCulture, ref handler);
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKo();
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Goi());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoG());
			builder.Append(W.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eja());
			builder.Append(H.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKO());
			builder.Append(Fps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoJ());
			builder.Append((object?)FpsArg);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Goj());
			builder.Append(Mjpeg.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoK());
			builder.Append(DeviceDefaults.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GME());
			builder.Append((object?)Id);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMB());
			builder.Append((object?)Res);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwm());
			builder.Append((object?)Label);
			return true;
		}
	}

	public enum OpenFailure
	{
		None,
		Busy,
		BadMode,
		Missing,
		Denied,
		Unknown
	}

	public sealed record Layout(string Corner, double X, double Y, double Size, string Shape, bool Mirror, int Rotate = 0)
	{
		public static Layout Default => new Layout(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwC(), 0.0, 0.0, 27.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHX(), Mirror: false);

		public bool Circle => Shape == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKv();

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gok());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoL());
			builder.Append((object?)Corner);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.li());
			builder.Append(X.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LP());
			builder.Append(Y.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gol());
			builder.Append(Size.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoM());
			builder.Append((object?)Shape);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gom());
			builder.Append(Mirror.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoN());
			builder.Append(Rotate.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gon());
			builder.Append(Circle.ToString());
			return true;
		}
	}

	public sealed record Segment(DateTime T0Utc, double Sec)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoO());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Goo());
			builder.Append(T0Utc.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoP());
			builder.Append(Sec.ToString());
			return true;
		}
	}

	private static readonly Regex DevRx = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUJ(), RegexOptions.CultureInvariant);

	private static readonly Regex AltRx = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUj(), RegexOptions.CultureInvariant);

	private static readonly Regex OptRx = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUK(), RegexOptions.CultureInvariant);

	private static readonly Regex ProgRx = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUk(), RegexOptions.CultureInvariant);

	public const double MarginX = 3.0;

	public const double MarginY = 5.0;

	public const double SizeMin = 12.0;

	public const double SizeMax = 45.0;

	public static IReadOnlyList<Device> ParseDeviceList(string stderr)
	{
		List<Device> list = new List<Device>();
		string text = null;
		bool flag = false;
		string[] array = (stderr ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Split('\n');
		foreach (string input in array)
		{
			Match match = DevRx.Match(input);
			if (match.Success)
			{
				if (text != null && flag)
				{
					list.Add(new Device(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
				}
				text = match.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw()].Value;
				flag = match.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq()].Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtN();
				continue;
			}
			Match match2 = AltRx.Match(input);
			if (match2.Success && text != null)
			{
				if (flag)
				{
					list.Add(new Device(text, match2.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etn()].Value));
				}
				text = null;
			}
		}
		if (text != null && flag)
		{
			list.Add(new Device(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		}
		return list;
	}

	public static IReadOnlyList<Mode> ParseOptions(string stderr)
	{
		List<Mode> list = new List<Mode>();
		foreach (Match item in OptRx.Matches(stderr ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()))
		{
			list.Add(new Mode(int.Parse(item.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtO()].Value, CultureInfo.InvariantCulture), int.Parse(item.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eto()].Value, CultureInfo.InvariantCulture), double.Parse(item.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAy()].Value, CultureInfo.InvariantCulture), double.Parse(item.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtP()].Value, CultureInfo.InvariantCulture), item.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bku()].Success ? item.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bku()].Value : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), item.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etp()].Success ? item.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etp()].Value : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		}
		return list;
	}

	internal static int RoundFps(double f)
	{
		int[] array = new int[10] { 120, 60, 50, 30, 25, 24, 20, 15, 10, 5 };
		foreach (int num in array)
		{
			if (Math.Abs(f - (double)num) <= 1.5)
			{
				return num;
			}
		}
		return (int)Math.Round(f);
	}

	public static IReadOnlyList<Choice> Choices(IReadOnlyList<Mode> modes)
	{
		List<Choice> list = new List<Choice>();
		foreach (Mode mode in modes)
		{
			if (mode.W < 320 || mode.H < 240 || mode.W > 4096 || mode.H > 2160)
			{
				continue;
			}
			bool flag = mode.Codec.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVr(), StringComparison.OrdinalIgnoreCase);
			if (mode.Codec.Length <= 0 || flag)
			{
				Add(mode.W, mode.H, mode.MaxFps, flag);
				if (mode.MaxFps >= 58.5 && mode.MinFps <= 30.001)
				{
					Add(mode.W, mode.H, 30.0, flag);
				}
			}
		}
		return (from c in list
			orderby (long)c.W * (long)c.H descending, c.Fps descending
			select c).ToList();
		void Add(int w, int h, double exact, bool mjpeg)
		{
			int fps = RoundFps(exact);
			if (fps >= 15)
			{
				string fpsArg = ((Math.Abs(exact - (double)fps) < 0.001) ? fps.ToString(CultureInfo.InvariantCulture) : exact.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN(), CultureInfo.InvariantCulture));
				int num = list.FindIndex((Choice c) => c.W == w && c.H == h && c.Fps == fps);
				if (num < 0)
				{
					list.Add(new Choice(w, h, fps, fpsArg, mjpeg));
				}
				else if (list[num].Mjpeg && !mjpeg)
				{
					list[num] = new Choice(w, h, fps, fpsArg, Mjpeg: false);
				}
			}
		}
	}

	public static Choice? PickAuto(IReadOnlyList<Choice> choices)
	{
		if (choices.Count == 0)
		{
			return null;
		}
		Choice choice = choices.FirstOrDefault((Choice c) => c.W == 1280 && c.H == 720 && c.Fps == 30);
		if ((object)choice == null)
		{
			choice = (from c in choices
				where c.H <= 1080 && c.Fps >= 24 && c.Fps <= 30
				orderby (long)c.W * (long)c.H descending
				select c).FirstOrDefault();
			if ((object)choice == null)
			{
				choice = (from c in choices
					where c.Fps <= 30
					orderby (long)c.W * (long)c.H descending
					select c).FirstOrDefault();
				if ((object)choice == null)
				{
					choice = choices[choices.Count - 1];
				}
			}
		}
		return choice;
	}

	public static Choice? Resolve(IReadOnlyList<Choice> choices, string? id)
	{
		if (!string.IsNullOrEmpty(id) && id != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh())
		{
			foreach (Choice choice in choices)
			{
				if (choice.Id == id)
				{
					return choice;
				}
			}
		}
		return PickAuto(choices);
	}

	public static bool UsesDeviceDefaults(Device d)
	{
		return d.Name.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dju(), StringComparison.OrdinalIgnoreCase);
	}

	public static Choice? ResolveCaptureMode(Device? device, IReadOnlyList<Choice> choices, string? id)
	{
		if ((object)device != null)
		{
			if (!UsesDeviceDefaults(device))
			{
				return Resolve(choices, id);
			}
			return new Choice(0, 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Mjpeg: false, DeviceDefaults: true);
		}
		return null;
	}

	public static Device? Resolve(IReadOnlyList<Device> devices, string? path, string? name)
	{
		string name2 = name;
		if (!string.IsNullOrEmpty(path))
		{
			foreach (Device device in devices)
			{
				if (string.Equals(device.Path, path, StringComparison.OrdinalIgnoreCase))
				{
					return device;
				}
			}
		}
		string text = name2;
		if (text != null && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dju(), StringComparison.OrdinalIgnoreCase))
		{
			List<Device> list = devices.Where((Device d) => d.Name.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVP(), StringComparison.OrdinalIgnoreCase)).ToList();
			if (list.Count == 1)
			{
				return list[0];
			}
		}
		if (string.IsNullOrEmpty(name2))
		{
			return null;
		}
		List<Device> list2 = devices.Where((Device d) => string.Equals(d.Name, name2, StringComparison.OrdinalIgnoreCase)).ToList();
		if (list2.Count != 1)
		{
			return null;
		}
		return list2[0];
	}

	public static OpenFailure ClassifyOpenError(string stderr)
	{
		if (string.IsNullOrEmpty(stderr))
		{
			return OpenFailure.None;
		}
		if (Has(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtQ()))
		{
			return OpenFailure.Missing;
		}
		if (Has(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etq()))
		{
			return OpenFailure.BadMode;
		}
		if (Has(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtR()) || Has(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etr()))
		{
			return OpenFailure.Busy;
		}
		if (Has(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtS()) || Has(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ets()))
		{
			return OpenFailure.Denied;
		}
		if (!Has(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtT()))
		{
			return OpenFailure.None;
		}
		return OpenFailure.Unknown;
		bool Has(string s)
		{
			return stderr.Contains(s, StringComparison.OrdinalIgnoreCase);
		}
	}

	public static bool PrivacyBlocks(string? machine, string? user, string? userDesktopApps)
	{
		if (!IsDeny(machine) && !IsDeny(user))
		{
			return IsDeny(userDesktopApps);
		}
		return true;
	}

	private static bool IsDeny(string? v)
	{
		return string.Equals(v, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKe(), StringComparison.OrdinalIgnoreCase);
	}

	public static bool PrivacyBlocksNow()
	{
		return PrivacyBlocks(Read(Registry.LocalMachine, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ett()), Read(Registry.CurrentUser, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ett()), Read(Registry.CurrentUser, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtU()));
		static string? Read(RegistryKey root, string sub)
		{
			try
			{
				using RegistryKey registryKey = root.OpenSubKey(sub);
				return registryKey?.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDd()) as string;
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUL() + sub + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH() + ex.GetType().Name);
				return null;
			}
		}
	}

	public static bool TryParseProgress(string chunk, out long frame, out double fps, out double timeSec)
	{
		frame = 0L;
		fps = 0.0;
		timeSec = 0.0;
		MatchCollection matchCollection = ProgRx.Matches(chunk ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (matchCollection.Count == 0)
		{
			return false;
		}
		Match match = matchCollection[matchCollection.Count - 1];
		frame = long.Parse(match.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC()].Value, CultureInfo.InvariantCulture);
		fps = double.Parse(match.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN()].Value, CultureInfo.InvariantCulture);
		timeSec = (double)(int.Parse(match.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bT()].Value, CultureInfo.InvariantCulture) * 3600 + int.Parse(match.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bu()].Value, CultureInfo.InvariantCulture) * 60) + double.Parse(match.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV()].Value, CultureInfo.InvariantCulture);
		if (match.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etu()].Success)
		{
			timeSec = 0.0 - timeSec;
		}
		return true;
	}

	public static string InputArgs(Device d, Choice c)
	{
		string text = ((d.Path.Length > 0) ? d.Path : d.Name);
		string[] obj = new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtV(),
			null,
			null,
			null,
			null
		};
		string text2;
		if (!UsesDeviceDefaults(d))
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(26, 3, invariantCulture);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etv());
			handler.AppendFormatted(c.W);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			handler.AppendFormatted(c.H);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egd());
			handler.AppendFormatted(c.FpsArg);
			text2 = string.Create(invariantCulture, ref handler) + (c.Mjpeg ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtW() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		else
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		obj[1] = text2;
		obj[2] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etw();
		obj[3] = text.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		obj[4] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk();
		return string.Concat(obj);
	}

	public static int NormalizeRotate(double deg)
	{
		if (!double.IsFinite(deg))
		{
			return 0;
		}
		double num = Math.Round(deg / 90.0) % 4.0;
		if (num < 0.0)
		{
			num += 4.0;
		}
		return (int)num * 90;
	}

	public static double MaxLayoutSize(double aspect, bool circle)
	{
		if (!(aspect > 0.2) || !(aspect < 10.0))
		{
			aspect = 1.7777777777777777;
		}
		double num = 1.7777777777777777 / aspect;
		return Math.Min(45.0, Math.Min((100.0 - 6.0 * num) / num, 90.0 / (circle ? 1.7777777777777777 : 1.0)));
	}

	public static (double X, double Y, double W, double H) Box(Layout l, double aspect)
	{
		if (!(aspect > 0.2) || !(aspect < 10.0))
		{
			aspect = 1.7777777777777777;
		}
		double num = Math.Min(Math.Clamp((l.Size > 0.0) ? l.Size : 27.0, 12.0, 45.0), MaxLayoutSize(aspect, l.Circle));
		double num2 = num * 1.7777777777777777 / aspect;
		double num3 = (l.Circle ? (num * 16.0 / 9.0) : num);
		double num4 = 5.333333333333333 / aspect;
		double num5 = 5.0;
		string corner = l.Corner;
		double value;
		double value2;
		if (!(corner == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwa()))
		{
			if (!(corner == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtX()))
			{
				if (!(corner == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etx()))
				{
					if (corner == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwC())
					{
						value = 100.0 - num4 - num2;
						value2 = 100.0 - num5 - num3;
					}
					else
					{
						value = l.X;
						value2 = l.Y;
					}
				}
				else
				{
					value = num4;
					value2 = 100.0 - num5 - num3;
				}
			}
			else
			{
				value = 100.0 - num4 - num2;
				value2 = num5;
			}
		}
		else
		{
			value = num4;
			value2 = num5;
		}
		return (X: Math.Clamp(value, 0.0, Math.Max(0.0, 100.0 - num2)), Y: Math.Clamp(value2, 0.0, Math.Max(0.0, 100.0 - num3)), W: num2, H: num3);
	}

	public static (int X, int Y, int W, int H) BoxPixels(Layout l, int frameW, int frameH)
	{
		(double X, double Y, double W, double H) tuple = Box(l, (double)frameW / (double)Math.Max(1, frameH));
		int num = Math.Min(Even(tuple.W * (double)frameW / 100.0), frameW - frameW % 2);
		int val = (l.Circle ? num : Even((double)num * 9.0 / 16.0));
		val = Math.Min(val, frameH - frameH % 2);
		int item = Math.Clamp((int)Math.Round(tuple.X * (double)frameW / 100.0), 0, Math.Max(0, frameW - num));
		int item2 = Math.Clamp((int)Math.Round(tuple.Y * (double)frameH / 100.0), 0, Math.Max(0, frameH - val));
		return (X: item, Y: item2, W: num, H: val);
	}

	private static int Even(double v)
	{
		return Math.Max(2, (int)Math.Round(v / 2.0) * 2);
	}

	public static string CompositeFilter(Layout l, int frameW, int frameH, string timeline = "")
	{
		(int X, int Y, int W, int H) tuple = BoxPixels(l, frameW, frameH);
		int item = tuple.X;
		int item2 = tuple.Y;
		int item3 = tuple.W;
		int item4 = tuple.H;
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string value = (l.Circle ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ety() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtY());
		StringBuilder stringBuilder = new StringBuilder(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtZ());
		if (timeline.Length > 0)
		{
			stringBuilder.Append(timeline).Append(',');
		}
		string value2 = NormalizeRotate(l.Rotate) switch
		{
			90 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etz(), 
			180 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUA(), 
			270 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUa(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 
		};
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		IFormatProvider formatProvider = invariantCulture;
		IFormatProvider provider = formatProvider;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(31, 4, stringBuilder2, formatProvider);
		handler.AppendFormatted(value2);
		handler.AppendFormatted(value);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUB());
		handler.AppendFormatted(item3);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		handler.AppendFormatted(item4);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUb());
		stringBuilder3.Append(provider, ref handler);
		if (l.Mirror)
		{
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUC());
		}
		if (l.Circle)
		{
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUc());
		}
		else
		{
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUD());
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		formatProvider = invariantCulture;
		IFormatProvider provider2 = formatProvider;
		handler = new StringBuilder.AppendInterpolatedStringHandler(38, 2, stringBuilder2, formatProvider);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUd());
		handler.AppendFormatted(item);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		handler.AppendFormatted(item2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUE());
		stringBuilder4.Append(provider2, ref handler);
		return stringBuilder.ToString();
	}

	public static string CompositeArgs(string gamePath, string camPath, string? maskPath, string filter, string videoArgs, bool hwDecode, string outPath)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etl());
		defaultInterpolatedStringHandler.AppendFormatted(hwDecode ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbJ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VH());
		defaultInterpolatedStringHandler.AppendFormatted(gamePath);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUe());
		defaultInterpolatedStringHandler.AppendFormatted(camPath);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTA());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		string text2 = ((maskPath == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUF() + maskPath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTA()));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(81, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azx());
		defaultInterpolatedStringHandler.AppendFormatted(filter);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUf());
		defaultInterpolatedStringHandler.AppendFormatted(videoArgs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUG());
		defaultInterpolatedStringHandler.AppendFormatted(outPath);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
		return text + text2 + defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static string CaptureVideoArgs(string enc)
	{
		return HwEncoder.VideoCq(enc, enc.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VE()) ? 20 : 23, HwEncoder.Effort.Fast);
	}

	public static void WriteCircleMask(string path, int size)
	{
		using Bitmap bitmap = new Bitmap(size, size, PixelFormat.Format24bppRgb);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			graphics.Clear(Color.Black);
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using SolidBrush brush = new SolidBrush(Color.White);
			graphics.FillEllipse(brush, 0.5f, 0.5f, (float)size - 1f, (float)size - 1f);
		}
		bitmap.Save(path, ImageFormat.Png);
	}

	public static bool HasMediaData(Stream s)
	{
		byte[] array = new byte[16];
		long num = 0L;
		long length = s.Length;
		for (int i = 0; i < 64; i++)
		{
			if (num + 8 > length)
			{
				break;
			}
			s.Position = num;
			if (!ReadFull(s, array, 0, 8))
			{
				return false;
			}
			ulong num2 = ((ulong)array[0] << 24) | ((ulong)array[1] << 16) | ((ulong)array[2] << 8) | array[3];
			int num3 = 8;
			switch (num2)
			{
			case 1uL:
			{
				if (num + 16 > length || !ReadFull(s, array, 8, 8))
				{
					return false;
				}
				num2 = 0uL;
				for (int j = 8; j < 16; j++)
				{
					num2 = (num2 << 8) | array[j];
				}
				num3 = 16;
				break;
			}
			case 0uL:
				num2 = (ulong)(length - num);
				break;
			}
			if (num2 < (ulong)num3)
			{
				return false;
			}
			long num4 = (long)Math.Min(num2, (ulong)(length - num)) - (long)num3;
			if (array[4] == 109 && array[5] == 100 && array[6] == 97 && array[7] == 116 && num4 > 0)
			{
				return true;
			}
			if (num2 > (ulong)(length - num))
			{
				return false;
			}
			num += (long)num2;
		}
		return false;
	}

	public static bool FileHasMediaData(string path)
	{
		try
		{
			using FileStream s = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			return HasMediaData(s);
		}
		catch (IOException)
		{
			return false;
		}
		catch (UnauthorizedAccessException)
		{
			return false;
		}
	}

	private static bool ReadFull(Stream s, byte[] buf, int offset, int count)
	{
		while (count > 0)
		{
			int num = s.Read(buf, offset, count);
			if (num <= 0)
			{
				return false;
			}
			offset += num;
			count -= num;
		}
		return true;
	}

	public static DateTime FirstFrameUtc(DateTime nowUtc, double outSec, DateTime best)
	{
		DateTime dateTime = nowUtc - TimeSpan.FromSeconds(outSec);
		if (!(dateTime < best))
		{
			return best;
		}
		return dateTime;
	}

	public static string TimelineFilter(IReadOnlyList<Segment> segments, DateTime camT0Utc)
	{
		if (segments.Count == 0 || camT0Utc == default(DateTime) || segments.Any((Segment s) => s.T0Utc == default(DateTime) || s.Sec <= 0.0))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		CultureInfo inv = CultureInfo.InvariantCulture;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		double num4 = 0.0;
		foreach (Segment segment in segments)
		{
			double totalSeconds = (segment.T0Utc - camT0Utc).TotalSeconds;
			double num5 = totalSeconds + segment.Sec;
			double num6 = num4 - totalSeconds;
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append('+');
			}
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTJ()).Append(N(totalSeconds)).Append(',')
				.Append(N(num5))
				.Append(')');
			stringBuilder2.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUg()).Append(N(totalSeconds)).Append(',')
				.Append(N(num5))
				.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUH())
				.Append((num6 >= 0.0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw())
				.Append(N(Math.Abs(num6)))
				.Append(',');
			num4 += segment.Sec;
		}
		stringBuilder2.Append('T').Append(')', segments.Count);
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUh() + stringBuilder?.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUI() + stringBuilder2?.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUi();
		string N(double num3)
		{
			return num3.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN(), inv);
		}
	}
}
