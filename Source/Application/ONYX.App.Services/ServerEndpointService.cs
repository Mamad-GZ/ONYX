using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class ServerEndpointService
{
	private sealed class Leg
	{
		public required ApiRole Role;

		public List<string> Urls = new List<string>();

		public int Index;

		public string PreferredUrl = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		public DateTime SwitchedUtc = DateTime.MinValue;

		public int NotOursStreak;
	}

	private sealed class SignedHostList
	{
		public long issued_at { get; set; }

		public List<string>? agent { get; set; }

		public List<string>? account { get; set; }
	}

	private static readonly TimeSpan PrimaryRetryEvery = TimeSpan.FromHours(6.0);

	private const int NotOursStreakToSwitch = 3;

	private static readonly object Gate = new object();

	private static readonly Dictionary<ApiRole, Leg> Legs = new Dictionary<ApiRole, Leg>();

	private static readonly HashSet<ApiRole> _warnedMissing = new HashSet<ApiRole>();

	private static bool _signedChecked;

	private static string StateFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZV());

	private static string SignedListFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElX());

	private static string SignedSigFile => SignedListFile + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Elx();

	public static event Action<ApiRole>? Switched;

	public static void Initialize(AppConfig cfg)
	{
		lock (Gate)
		{
			Legs[ApiRole.Agent] = BuildLeg(ApiRole.Agent, cfg.EffectiveAgentApiUrl, BuildConfig.DefaultAgentApiUrls);
			Legs[ApiRole.Account] = BuildLeg(ApiRole.Account, cfg.EffectiveAccountApiUrl, BuildConfig.DefaultAccountApiUrls);
		}
		ApiRole[] array = new ApiRole[2]
		{
			ApiRole.Agent,
			ApiRole.Account
		};
		foreach (ApiRole apiRole in array)
		{
			Leg leg = Legs[apiRole];
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eln());
			defaultInterpolatedStringHandler.AppendFormatted(apiRole);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxn());
			defaultInterpolatedStringHandler.AppendFormatted(leg.Urls.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElO());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			defaultInterpolatedStringHandler.AppendFormatted(HostOf(leg.Urls[0]));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + ((leg.PreferredUrl.Length > 0 && !SameUrl(leg.PreferredUrl, leg.Urls[0])) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Elo() + HostOf(leg.PreferredUrl) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caa()) : string.Empty));
			if (leg.Urls.Count == 1)
			{
				string text = (string.IsNullOrWhiteSpace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Elp() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElP());
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eln());
				defaultInterpolatedStringHandler.AppendFormatted(apiRole);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElQ());
				defaultInterpolatedStringHandler.AppendFormatted(HostOf(leg.Urls[0]));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drt());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Elq() + text);
			}
		}
	}

	private static Leg BuildLeg(ApiRole role, string effectiveUrl, IReadOnlyList<string> shipped)
	{
		Leg leg = new Leg
		{
			Role = role
		};
		if (ReleaseIdentity.Current.IsRegional)
		{
			leg.Urls.Add((role == ApiRole.Account) ? ReleaseIdentity.Current.AccountEndpoint : ReleaseIdentity.Current.AgentEndpoint);
			return leg;
		}
		if (AppConfig.IsUsableEndpoint(effectiveUrl, out string normalized, out string _))
		{
			leg.Urls.Add(normalized);
		}
		foreach (string item in shipped)
		{
			if (!AppConfig.IsUsableEndpoint(item, out string norm, out string why2))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eln());
				defaultInterpolatedStringHandler.AppendFormatted(role);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElR());
				defaultInterpolatedStringHandler.AppendFormatted(why2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			else if (!leg.Urls.Any((string x) => SameUrl(x, norm)))
			{
				leg.Urls.Add(norm);
			}
		}
		foreach (string u in SignedFor(role))
		{
			if (!leg.Urls.Any((string x) => SameUrl(x, u)))
			{
				leg.Urls.Add(u);
			}
		}
		if (leg.Urls.Count == 0)
		{
			leg.Urls.Add(effectiveUrl ?? string.Empty);
		}
		leg.PreferredUrl = LoadPreferred(role);
		return leg;
	}

	public static string CurrentUrl(ApiRole role)
	{
		lock (Gate)
		{
			if (!Legs.TryGetValue(role, out var value) || value.Urls.Count == 0)
			{
				if (_warnedMissing.Add(role))
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(61, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eln());
					defaultInterpolatedStringHandler.AppendFormatted(role);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Elr());
					LogService.Error(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElS());
				}
				return string.Empty;
			}
			if (value.Index != 0 && DateTime.UtcNow - value.SwitchedUtc >= PrimaryRetryEvery)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(62, 3);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eln());
				defaultInterpolatedStringHandler2.AppendFormatted(role);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxn());
				defaultInterpolatedStringHandler2.AppendFormatted(PrimaryRetryEvery.TotalHours, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Els());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElT());
				defaultInterpolatedStringHandler2.AppendFormatted(HostOf(value.Urls[0]));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Elt());
				LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
				value.Index = 0;
				value.SwitchedUtc = DateTime.UtcNow;
				value.NotOursStreak = 0;
				RaiseSwitched(role);
			}
			return value.Urls[Math.Clamp(value.Index, 0, value.Urls.Count - 1)];
		}
	}

	public static void SeedLegForTest(ApiRole role, IReadOnlyList<string> urls, string preferred = "")
	{
		lock (Gate)
		{
			Legs[role] = new Leg
			{
				Role = role,
				Urls = urls.ToList(),
				PreferredUrl = preferred
			};
		}
	}

	public static IReadOnlyList<string> Endpoints(ApiRole role)
	{
		lock (Gate)
		{
			Leg value;
			return Legs.TryGetValue(role, out value) ? value.Urls.ToList() : new List<string>();
		}
	}

	public static void NoteReachedOurServer(ApiRole role)
	{
		lock (Gate)
		{
			if (Legs.TryGetValue(role, out var value))
			{
				value.NotOursStreak = 0;
				string text = value.Urls[Math.Clamp(value.Index, 0, value.Urls.Count - 1)];
				if (!SameUrl(value.PreferredUrl, text))
				{
					value.PreferredUrl = text;
					SavePreferred(role, text);
				}
			}
		}
	}

	public static void NoteNotOurServer(ApiRole role, string host)
	{
		int num;
		lock (Gate)
		{
			if (!Legs.TryGetValue(role, out var value) || !SameHost(host, CurrentHostLocked(value)))
			{
				return;
			}
			num = ++value.NotOursStreak;
		}
		if (ShouldAdvanceOnNotOurs(num))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 1);
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElU());
			Advance(role, defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	public static bool ShouldAdvanceOnNotOurs(int streak)
	{
		return streak >= 3;
	}

	public static bool ShouldAdvanceOnTransport(ApiFailKind kind, bool searchExhausted, bool isCurrentHost)
	{
		return ((kind != ApiFailKind.NotConfigured && kind != ApiFailKind.Timeout) || 1 == 0) && searchExhausted && isCurrentHost;
	}

	public static void NoteTransportFailure(ApiRole role, string host, ApiFailKind kind)
	{
		bool isCurrentHost;
		lock (Gate)
		{
			if (!Legs.TryGetValue(role, out var value))
			{
				return;
			}
			isCurrentHost = SameHost(host, CurrentHostLocked(value));
		}
		if (ShouldAdvanceOnTransport(kind, ServerRouteService.WasSearchExhausted(host), isCurrentHost))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Elu());
			defaultInterpolatedStringHandler.AppendFormatted(kind);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			Advance(role, defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private static void Advance(ApiRole role, string why)
	{
		string url;
		string url2;
		lock (Gate)
		{
			if (!Legs.TryGetValue(role, out var leg) || leg.Urls.Count <= 1)
			{
				return;
			}
			int index = leg.Index;
			int num = (leg.Index + 1) % leg.Urls.Count;
			if (leg.Index == 0 && leg.PreferredUrl.Length > 0)
			{
				int num2 = leg.Urls.FindIndex((string u) => SameUrl(u, leg.PreferredUrl));
				if (num2 > 0)
				{
					num = num2;
				}
			}
			if (num == index)
			{
				return;
			}
			url = leg.Urls[index];
			url2 = leg.Urls[num];
			leg.Index = num;
			leg.SwitchedUtc = DateTime.UtcNow;
			leg.NotOursStreak = 0;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eln());
		defaultInterpolatedStringHandler.AppendFormatted(role);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElV());
		defaultInterpolatedStringHandler.AppendFormatted(HostOf(url));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Elv());
		defaultInterpolatedStringHandler.AppendFormatted(HostOf(url2));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TL());
		defaultInterpolatedStringHandler.AppendFormatted(why);
		LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		RaiseSwitched(role);
	}

	private static void RaiseSwitched(ApiRole role)
	{
		try
		{
			ServerEndpointService.Switched?.Invoke(role);
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElW() + ex.Message);
		}
	}

	private static string CurrentHostLocked(Leg leg)
	{
		return HostOf(leg.Urls[Math.Clamp(leg.Index, 0, leg.Urls.Count - 1)]);
	}

	public static string HostOf(string url)
	{
		if (!Uri.TryCreate(url, UriKind.Absolute, out Uri result))
		{
			return url;
		}
		return result.IdnHost.TrimEnd('.');
	}

	private static bool SameHost(string a, string b)
	{
		return string.Equals(a?.TrimEnd('.'), b?.TrimEnd('.'), StringComparison.OrdinalIgnoreCase);
	}

	private static bool SameUrl(string a, string b)
	{
		return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
	}

	private static string LoadPreferred(ApiRole role)
	{
		try
		{
			if (!File.Exists(StateFile))
			{
				return string.Empty;
			}
			string text = role.ToString().ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz();
			string[] array = File.ReadAllLines(StateFile);
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = array[i].Trim();
				if (text2.StartsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					string text3 = text2;
					int length = text.Length;
					return text3.Substring(length, text3.Length - length).Trim();
				}
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	private static void SavePreferred(ApiRole role, string url)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(StateFile);
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			List<string> list = new List<string>();
			if (File.Exists(StateFile))
			{
				string skip = role.ToString().ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz();
				list.AddRange(from l in File.ReadAllLines(StateFile)
					where !l.Trim().StartsWith(skip, StringComparison.OrdinalIgnoreCase)
					select l);
			}
			list.Add(role.ToString().ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz() + url);
			File.WriteAllLines(StateFile, list.Where((string l) => l.Trim().Length > 0).OrderBy<string, string>((string l) => l, StringComparer.Ordinal));
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Elw(), ex);
		}
	}

	public static bool TryInstallSignedList(byte[] json, string signatureB64)
	{
		if (string.IsNullOrWhiteSpace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()))
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElY());
			return false;
		}
		if (!VerifySignature(json, signatureB64))
		{
			return false;
		}
		try
		{
			SignedHostList signedHostList = JsonSerializer.Deserialize<SignedHostList>(json);
			if (signedHostList == null || signedHostList.issued_at <= 0)
			{
				return false;
			}
			SignedHostList signedHostList2 = ReadSignedFromDisk();
			if (signedHostList2 != null && signedHostList.issued_at <= signedHostList2.issued_at)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ely());
				return false;
			}
			string directoryName = Path.GetDirectoryName(SignedListFile);
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			File.WriteAllBytes(SignedListFile, json);
			File.WriteAllText(SignedSigFile, signatureB64);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElZ());
			defaultInterpolatedStringHandler.AppendFormatted(signedHostList.issued_at);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			return true;
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Elz(), ex);
			return false;
		}
	}

	private static List<string> SignedFor(ApiRole role)
	{
		List<string> list = new List<string>();
		SignedHostList signedHostList = ReadSignedFromDisk();
		if (signedHostList == null)
		{
			return list;
		}
		List<string> list2 = ((role == ApiRole.Agent) ? signedHostList.agent : signedHostList.account);
		if (list2 == null)
		{
			return list;
		}
		foreach (string item in list2)
		{
			if (AppConfig.IsUsableEndpoint(item, out string normalized, out string why))
			{
				list.Add(normalized);
				continue;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eln());
			defaultInterpolatedStringHandler.AppendFormatted(role);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMA());
			defaultInterpolatedStringHandler.AppendFormatted(why);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return list;
	}

	private static SignedHostList? ReadSignedFromDisk()
	{
		if (string.IsNullOrWhiteSpace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()))
		{
			if (!_signedChecked)
			{
				_signedChecked = true;
				if (File.Exists(SignedListFile))
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMa());
				}
			}
			return null;
		}
		try
		{
			if (!File.Exists(SignedListFile) || !File.Exists(SignedSigFile))
			{
				return null;
			}
			byte[] array = File.ReadAllBytes(SignedListFile);
			string sigB = File.ReadAllText(SignedSigFile).Trim();
			if (!VerifySignature(array, sigB))
			{
				return null;
			}
			return JsonSerializer.Deserialize<SignedHostList>(array);
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMB(), ex);
			return null;
		}
	}

	private static bool VerifySignature(byte[] data, string sigB64)
	{
		try
		{
			byte[] signature = Convert.FromBase64String(sigB64);
			using RSA rSA = RSA.Create();
			rSA.FromXmlString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			bool num = rSA.VerifyData(data, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
			if (!num)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMb());
			}
			return num;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMC() + ex.GetType().Name);
			return false;
		}
	}
}
