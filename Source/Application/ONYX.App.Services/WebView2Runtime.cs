using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class WebView2Runtime
{
	public enum RuntimeState
	{
		Missing,
		Broken,
		Ok
	}

	public readonly record struct Detection(RuntimeState State, string? Version, string? Location)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoQ());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.re());
			builder.Append(State.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUk());
			builder.Append((object?)Version);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Goq());
			builder.Append((object?)Location);
			return true;
		}
	}

	public readonly record struct DownloadProgress(long DoneBytes, long TotalBytes, double BytesPerSec)
	{
		public double? Fraction
		{
			get
			{
				if (TotalBytes <= 0)
				{
					return null;
				}
				return Math.Clamp((double)DoneBytes / (double)TotalBytes, 0.0, 1.0);
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoR());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gor());
			builder.Append(DoneBytes.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GOD());
			builder.Append(TotalBytes.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoS());
			builder.Append(BytesPerSec.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gos());
			builder.Append(Fraction.ToString());
			return true;
		}
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct WINTRUST_FILE_INFO
	{
		public uint cbStruct;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string pcwszFilePath;

		public nint hFile;

		public nint pgKnownSubject;
	}

	private struct WINTRUST_DATA
	{
		public uint cbStruct;

		public nint pPolicyCallbackData;

		public nint pSIPClientData;

		public uint dwUIChoice;

		public uint fdwRevocationChecks;

		public uint dwUnionChoice;

		public nint pFile;

		public uint dwStateAction;

		public nint hWVTStateData;

		public nint pwszURLReference;

		public uint dwProvFlags;

		public uint dwUIContext;

		public nint pSignatureSettings;
	}

	public enum EnsureOutcome
	{
		AlreadyOk,
		Installed,
		Repaired,
		NoUrl,
		DownloadFailed,
		VerifyFailed,
		InstallFailed,
		StillBroken
	}

	public sealed class EnsureContext
	{
		public string AgentApiUrl { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		public string AccountApiUrl { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		public Action<string>? Status { get; init; }

		public IProgress<DownloadProgress>? Download { get; init; }

		public Action<string>? Log { get; init; }

		public bool AllowRegistryRepair { get; init; } = true;


		public string? TempDir { get; init; }
	}

	private sealed class RuntimeInfoResponse
	{
		[JsonPropertyName("ok")]
		public bool Ok { get; set; }

		[JsonPropertyName("url")]
		public string? Url { get; set; }
	}

	public const string ClientGuid = "{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}";

	public static string? AgentApiUrl;

	public static string? AccountApiUrl;

	private const string ClientsPath = "SOFTWARE\\Microsoft\\EdgeUpdate\\Clients\\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}";

	private const string ClientStatePath = "SOFTWARE\\Microsoft\\EdgeUpdate\\ClientState\\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}";

	private const string BootstrapUserAgent = "ONYX-WebView2Bootstrap";

	private static readonly JsonSerializerOptions JsonOpts = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true
	};

	private static readonly Guid ActionGenericVerifyV2 = new Guid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSG());

	private static Uri OutboundHost => new Uri(ReleaseIdentity.Current.AccountEndpoint ?? BuildConfig.DefaultAgentApiUrl);

	private static string RouteProbeJson => ReleaseIdentity.Current.AccountRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZT(), AppInfo.Version);

	public static Detection Detect()
	{
		var (text, location) = ReadRegistration();
		if (string.IsNullOrWhiteSpace(text))
		{
			return new Detection(RuntimeState.Missing, null, null);
		}
		if (!RuntimeFilesPresent(location, text))
		{
			return new Detection(RuntimeState.Broken, text, location);
		}
		return new Detection(RuntimeState.Ok, text, location);
	}

	private static (string? pv, string? location) ReadRegistration()
	{
		(RegistryHive, RegistryView)[] array = new(RegistryHive, RegistryView)[3]
		{
			(RegistryHive.LocalMachine, RegistryView.Registry32),
			(RegistryHive.LocalMachine, RegistryView.Registry64),
			(RegistryHive.CurrentUser, RegistryView.Default)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (hKey, view) = array[i];
			try
			{
				using RegistryKey registryKey = RegistryKey.OpenBaseKey(hKey, view);
				using RegistryKey registryKey2 = registryKey.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUn());
				if (registryKey2 != null)
				{
					string text = registryKey2.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUO()) as string;
					if (!string.IsNullOrWhiteSpace(text) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUo()))
					{
						string text2 = registryKey2.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUP()) as string;
						return (pv: text.Trim(), location: string.IsNullOrWhiteSpace(text2) ? null : text2.Trim());
					}
				}
			}
			catch
			{
			}
		}
		return (pv: null, location: null);
	}

	private static bool RuntimeFilesPresent(string? location, string pv)
	{
		try
		{
			List<string> list = new List<string>();
			if (!string.IsNullOrWhiteSpace(location))
			{
				list.Add(location);
			}
			string item = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwN());
			list.Add(item);
			foreach (string item2 in list)
			{
				if (File.Exists(Path.Combine(item2, pv, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUQ())))
				{
					return true;
				}
			}
			foreach (string item3 in list.Where((string r) => Directory.Exists(r)).Distinct<string>(StringComparer.OrdinalIgnoreCase))
			{
				foreach (string item4 in Directory.EnumerateDirectories(item3))
				{
					if (File.Exists(Path.Combine(item4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUQ())))
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	public static void RemoveOrphanedRegistration(Action<string>? log = null)
	{
		(RegistryHive, RegistryView)[] array = new(RegistryHive, RegistryView)[3]
		{
			(RegistryHive.LocalMachine, RegistryView.Registry32),
			(RegistryHive.LocalMachine, RegistryView.Registry64),
			(RegistryHive.CurrentUser, RegistryView.Default)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(RegistryHive, RegistryView) tuple = array[i];
			RegistryHive item = tuple.Item1;
			RegistryView item2 = tuple.Item2;
			string[] array2 = new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUn(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUq()
			};
			foreach (string text in array2)
			{
				try
				{
					using RegistryKey registryKey = RegistryKey.OpenBaseKey(item, item2);
					using (RegistryKey registryKey2 = registryKey.OpenSubKey(text))
					{
						if (registryKey2 == null)
						{
							continue;
						}
					}
					registryKey.DeleteSubKeyTree(text, throwOnMissingSubKey: false);
					if (log != null)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 3);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUR());
						defaultInterpolatedStringHandler.AppendFormatted(item);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						defaultInterpolatedStringHandler.AppendFormatted(item2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFi());
						defaultInterpolatedStringHandler.AppendFormatted(text);
						log(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
				catch (Exception ex)
				{
					if (log != null)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(34, 4);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUr());
						defaultInterpolatedStringHandler2.AppendFormatted(item);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						defaultInterpolatedStringHandler2.AppendFormatted(item2);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFi());
						defaultInterpolatedStringHandler2.AppendFormatted(text);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
						defaultInterpolatedStringHandler2.AppendFormatted(ex.GetType().Name);
						log(defaultInterpolatedStringHandler2.ToStringAndClear());
					}
				}
			}
		}
	}

	private static string RouteFor(Uri target)
	{
		return ServerRouteService.CurrentFor(IsOurHost(target.Host) ? target : OutboundHost);
	}

	private static bool IsOurHost(string host)
	{
		return ApiOnSameHost(host) != null;
	}

	private static Uri? ApiOnSameHost(string host)
	{
		foreach (string item in BuildConfig.DefaultAccountApiUrls.Concat(BuildConfig.DefaultAgentApiUrls))
		{
			if (Uri.TryCreate(item, UriKind.Absolute, out Uri result) && string.Equals(result.Host, host, StringComparison.OrdinalIgnoreCase))
			{
				return result;
			}
		}
		return null;
	}

	private static HttpClient InfoHttpFor(Uri target)
	{
		return ServerRouteService.ClientFor(RouteFor(target));
	}

	private static HttpClient DownloadHttpFor(Uri target)
	{
		return ServerRouteService.DownloadClientFor(RouteFor(target));
	}

	public static IReadOnlyList<string> InfoEndpoints(string? accountApiUrl, string? agentApiUrl)
	{
		List<string> list = new List<string>();
		Add(accountApiUrl);
		foreach (string defaultAccountApiUrl in BuildConfig.DefaultAccountApiUrls)
		{
			Add(defaultAccountApiUrl);
		}
		Add(agentApiUrl);
		foreach (string defaultAgentApiUrl in BuildConfig.DefaultAgentApiUrls)
		{
			Add(defaultAgentApiUrl);
		}
		return list;
		void Add(string? candidate)
		{
			string text = (candidate ?? string.Empty).Trim();
			if (text.Length != 0 && Uri.TryCreate(text, UriKind.Absolute, out Uri result) && string.Equals(result.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) && !list.Contains<string>(text, StringComparer.OrdinalIgnoreCase))
			{
				list.Add(text);
			}
		}
	}

	public static async Task<string?> FetchRuntimeUrlAsync(IEnumerable<string> endpoints, Action<string>? log = null, CancellationToken ct = default(CancellationToken))
	{
		foreach (string endpoint in endpoints)
		{
			if (!Uri.TryCreate(endpoint, UriKind.Absolute, out Uri api))
			{
				continue;
			}
			var (flag, text) = await AskEndpointAsync(api, ct).ConfigureAwait(continueOnCapturedContext: false);
			if (!flag)
			{
				log?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPB() + api.Host + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPb());
				try
				{
					await ServerRouteService.SearchAsync(api, RouteProbeJson).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch
				{
				}
				(flag, text) = await AskEndpointAsync(api, ct).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				log?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPC() + api.Host + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
				return text;
			}
			log?.Invoke(flag ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPB() + api.Host + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPD()) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPB() + api.Host + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPc()));
			api = null;
		}
		return null;
	}

	private static async Task<(bool Reached, string? Url)> AskEndpointAsync(Uri api, CancellationToken ct)
	{
		if (!string.Equals(api.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
		{
			return (Reached: false, Url: null);
		}
		try
		{
			using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, api)
			{
				Content = new StringContent(ReleaseIdentity.Current.AccountRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoT(), AppInfo.Version), Encoding.UTF8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GjL())
			};
			req.Headers.UserAgent.ParseAdd(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Got());
			using HttpResponseMessage resp = await InfoHttpFor(api).SendAsync(req, ct).ConfigureAwait(continueOnCapturedContext: false);
			if (!resp.IsSuccessStatusCode)
			{
				return (Reached: true, Url: null);
			}
			string text = JsonSerializer.Deserialize<RuntimeInfoResponse>(await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(continueOnCapturedContext: false), JsonOpts)?.Url?.Trim();
			if (string.IsNullOrWhiteSpace(text))
			{
				return (Reached: true, Url: null);
			}
			if (!Uri.TryCreate(text, UriKind.Absolute, out Uri result) || !string.Equals(result.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
			{
				return (Reached: true, Url: null);
			}
			return (Reached: true, Url: text);
		}
		catch (OperationCanceledException) when (ct.IsCancellationRequested)
		{
			throw;
		}
		catch
		{
			return (Reached: false, Url: null);
		}
	}

	public static async Task<(bool Ok, int Status, long? Length)> ProbeDownloadableAsync(string url, CancellationToken ct = default(CancellationToken))
	{
		if (!Uri.TryCreate(url, UriKind.Absolute, out Uri result))
		{
			return (Ok: false, Status: 0, Length: null);
		}
		try
		{
			using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, result);
			req.Headers.UserAgent.ParseAdd(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Got());
			req.Headers.Range = new RangeHeaderValue(0L, 1023L);
			using HttpResponseMessage httpResponseMessage = await DownloadHttpFor(result).SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(continueOnCapturedContext: false);
			long? item = httpResponseMessage.Content.Headers.ContentRange?.Length ?? httpResponseMessage.Content.Headers.ContentLength;
			return (Ok: httpResponseMessage.IsSuccessStatusCode, Status: (int)httpResponseMessage.StatusCode, Length: item);
		}
		catch (OperationCanceledException) when (ct.IsCancellationRequested)
		{
			throw;
		}
		catch
		{
			return (Ok: false, Status: 0, Length: null);
		}
	}

	public static async Task DownloadAsync(string url, string destPath, IProgress<DownloadProgress>? progress, CancellationToken ct)
	{
		IProgress<DownloadProgress> progress2 = progress;
		Directory.CreateDirectory(Path.GetDirectoryName(destPath));
		string part = destPath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESg();
		long have = (File.Exists(part) ? new FileInfo(part).Length : 0);
		long total;
		long done;
		double speed;
		using (HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, url))
		{
			req.Headers.UserAgent.ParseAdd(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Got());
			if (have > 0)
			{
				req.Headers.Range = new RangeHeaderValue(have, null);
			}
			using HttpResponseMessage resp = await DownloadHttpFor(new Uri(url)).SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(continueOnCapturedContext: false);
			if (have > 0 && resp.StatusCode != HttpStatusCode.PartialContent)
			{
				if (!resp.IsSuccessStatusCode)
				{
					throw new HttpRequestException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gma() + (int)resp.StatusCode);
				}
				TryDelete(part);
				have = 0L;
			}
			else if (!resp.IsSuccessStatusCode)
			{
				throw new HttpRequestException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gma() + (int)resp.StatusCode);
			}
			total = have + resp.Content.Headers.ContentLength.GetValueOrDefault();
			done = have;
			Stopwatch sw = Stopwatch.StartNew();
			long window = 0L;
			speed = 0.0;
			Push();
			Stream input = await resp.Content.ReadAsStreamAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
			try
			{
				FileStream output = new FileStream(part, (have > 0) ? FileMode.Append : FileMode.Create, FileAccess.Write, FileShare.None, 65536);
				try
				{
					byte[] buffer = new byte[65536];
					while (true)
					{
						int num;
						int i = (num = await input.ReadAsync(buffer, ct).ConfigureAwait(continueOnCapturedContext: false));
						if (num <= 0)
						{
							break;
						}
						await output.WriteAsync(buffer.AsMemory(0, i), ct).ConfigureAwait(continueOnCapturedContext: false);
						done += i;
						window += i;
						if (sw.ElapsedMilliseconds >= 200)
						{
							speed = 0.6 * speed + 0.4 * ((double)window * 1000.0 / (double)sw.ElapsedMilliseconds);
							window = 0L;
							sw.Restart();
							Push();
						}
					}
				}
				finally
				{
					if (output != null)
					{
						await output.DisposeAsync();
					}
				}
			}
			finally
			{
				if (input != null)
				{
					await input.DisposeAsync();
				}
			}
			speed = 0.0;
			Push();
			TryDelete(destPath);
			File.Move(part, destPath);
		}
		void Push()
		{
			progress2?.Report(new DownloadProgress(done, total, speed));
		}
	}

	public static bool VerifyMicrosoftSigned(string filePath, out string reason)
	{
		reason = string.Empty;
		try
		{
			uint num = WinVerifyTrustFile(filePath);
			if (num != 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSe());
				defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS());
				reason = defaultInterpolatedStringHandler.ToStringAndClear();
				return false;
			}
			string text;
			using (X509Certificate2 x509Certificate = new X509Certificate2(X509Certificate.CreateFromSignedFile(filePath)))
			{
				text = x509Certificate.Subject ?? string.Empty;
			}
			if (text.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUS(), StringComparison.OrdinalIgnoreCase) < 0)
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUs() + text;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSf() + ex.GetType().Name;
			return false;
		}
	}

	private static uint WinVerifyTrustFile(string filePath)
	{
		WINTRUST_FILE_INFO wINTRUST_FILE_INFO = default(WINTRUST_FILE_INFO);
		wINTRUST_FILE_INFO.cbStruct = (uint)Marshal.SizeOf<WINTRUST_FILE_INFO>();
		wINTRUST_FILE_INFO.pcwszFilePath = filePath;
		WINTRUST_FILE_INFO structure = wINTRUST_FILE_INFO;
		WINTRUST_DATA wINTRUST_DATA = default(WINTRUST_DATA);
		wINTRUST_DATA.cbStruct = (uint)Marshal.SizeOf<WINTRUST_DATA>();
		wINTRUST_DATA.dwUIChoice = 2u;
		wINTRUST_DATA.fdwRevocationChecks = 0u;
		wINTRUST_DATA.dwUnionChoice = 1u;
		wINTRUST_DATA.dwStateAction = 1u;
		WINTRUST_DATA data = wINTRUST_DATA;
		nint num = Marshal.AllocHGlobal(Marshal.SizeOf<WINTRUST_FILE_INFO>());
		try
		{
			Marshal.StructureToPtr(structure, num, fDeleteOld: false);
			data.pFile = num;
			uint result = WinVerifyTrust(IntPtr.Zero, ActionGenericVerifyV2, ref data);
			data.dwStateAction = 2u;
			WinVerifyTrust(IntPtr.Zero, ActionGenericVerifyV2, ref data);
			return result;
		}
		finally
		{
			Marshal.FreeHGlobal(num);
		}
	}

	[DllImport("wintrust.dll", CharSet = CharSet.Unicode)]
	private static extern uint WinVerifyTrust(nint hwnd, [MarshalAs(UnmanagedType.LPStruct)] Guid actionId, ref WINTRUST_DATA data);

	public static int RunInstaller(string installerExe, Action<string>? log = null)
	{
		try
		{
			using Process process = Process.Start(new ProcessStartInfo(installerExe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUT())
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				WindowStyle = ProcessWindowStyle.Hidden
			});
			if (process == null)
			{
				return -1;
			}
			process.WaitForExit();
			if (log != null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUt());
				defaultInterpolatedStringHandler.AppendFormatted(process.ExitCode);
				log(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			return process.ExitCode;
		}
		catch (Exception ex)
		{
			log?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUU() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex.Message);
			return -1;
		}
	}

	public static async Task<EnsureOutcome> EnsureAsync(EnsureContext ctx, CancellationToken ct = default(CancellationToken))
	{
		Action<string> log = ctx.Log;
		Detection detection = Detect();
		if (log != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoU());
			defaultInterpolatedStringHandler.AppendFormatted(detection.State);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.za());
			defaultInterpolatedStringHandler.AppendFormatted(detection.Version ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			log(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (detection.State == RuntimeState.Ok)
		{
			return EnsureOutcome.AlreadyOk;
		}
		bool repairing = detection.State == RuntimeState.Broken;
		ctx.Status?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gou());
		string url = await FetchRuntimeUrlAsync(InfoEndpoints(ctx.AccountApiUrl, ctx.AgentApiUrl), log, ct).ConfigureAwait(continueOnCapturedContext: false);
		if (string.IsNullOrWhiteSpace(url))
		{
			log?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoV());
			return EnsureOutcome.NoUrl;
		}
		if (repairing && ctx.AllowRegistryRepair)
		{
			ctx.Status?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gov());
			RemoveOrphanedRegistration(log);
		}
		string path = ctx.TempDir ?? Path.Combine(Path.GetTempPath(), StoreEdition.DataFolder + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoW());
		string dest = Path.Combine(path, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gow());
		ctx.Status?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoX());
		try
		{
			await DownloadAsync(url, dest, ctx.Download, ct).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			log?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gox() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex2.Message);
			Uri uri = ApiOnSameHost(new Uri(url).Host);
			if (uri == null)
			{
				return EnsureOutcome.DownloadFailed;
			}
			ctx.Status?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoY());
			try
			{
				await ServerRouteService.SearchAsync(uri, RouteProbeJson).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch
			{
			}
			try
			{
				await DownloadAsync(url, dest, ctx.Download, ct).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex5)
			{
				log?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Goy() + ex5.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex5.Message);
				return EnsureOutcome.DownloadFailed;
			}
		}
		ctx.Status?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoZ());
		if (!VerifyMicrosoftSigned(dest, out var reason))
		{
			log?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Goz() + reason);
			TryDelete(dest);
			return EnsureOutcome.VerifyFailed;
		}
		ctx.Status?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPA());
		int num = RunInstaller(dest, log);
		TryDelete(dest);
		Detection detection2 = Detect();
		if (log != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(56, 3);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPa());
			defaultInterpolatedStringHandler2.AppendFormatted(detection2.State);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.za());
			defaultInterpolatedStringHandler2.AppendFormatted(detection2.Version ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUW());
			defaultInterpolatedStringHandler2.AppendFormatted(num);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			log(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		if (detection2.State == RuntimeState.Ok)
		{
			return (!repairing) ? EnsureOutcome.Installed : EnsureOutcome.Repaired;
		}
		return (num != 0) ? EnsureOutcome.InstallFailed : EnsureOutcome.StillBroken;
	}

	public static EnsureOutcome ApplyLocalFile(string installerExe, bool repair, Action<string>? log = null)
	{
		if (!File.Exists(installerExe))
		{
			log?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUu());
			return EnsureOutcome.InstallFailed;
		}
		if (!VerifyMicrosoftSigned(installerExe, out var reason))
		{
			log?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUV() + reason);
			return EnsureOutcome.VerifyFailed;
		}
		if (repair)
		{
			RemoveOrphanedRegistration(log);
		}
		int num = RunInstaller(installerExe, log);
		Detection detection = Detect();
		if (log != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUv());
			defaultInterpolatedStringHandler.AppendFormatted(detection.State);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUW());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			log(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (detection.State == RuntimeState.Ok)
		{
			if (!repair)
			{
				return EnsureOutcome.Installed;
			}
			return EnsureOutcome.Repaired;
		}
		if (num == 0)
		{
			return EnsureOutcome.StillBroken;
		}
		return EnsureOutcome.InstallFailed;
	}

	private static void TryDelete(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
	}
}
