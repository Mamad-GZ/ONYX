using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class BannerCacheService
{
	private enum DlOutcome
	{
		Ok,
		Transient,
		Fatal
	}

	private sealed class PoolFile
	{
		[JsonPropertyName("entries")]
		public List<BannerEntry> Entries { get; set; } = new List<BannerEntry>();

	}

	private readonly record struct Wanted(int Id, string Slot, Uri Uri, string Sha, string Ext, string? Href, int W, int H, int Weight)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTr());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQ());
			builder.Append(Id.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTS());
			builder.Append((object?)Slot);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTs());
			builder.Append(Uri);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTT());
			builder.Append((object?)Sha);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTt());
			builder.Append((object?)Ext);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTU());
			builder.Append((object?)Href);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjA());
			builder.Append(W.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eja());
			builder.Append(H.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTu());
			builder.Append(Weight.ToString());
			return true;
		}
	}

	private static readonly Lazy<BannerCacheService> Holder = new Lazy<BannerCacheService>(() => new BannerCacheService());

	private const string PoolFileName = "pool.json";

	private const int MaxCreatives = 48;

	private const int MaxPerSlot = 8;

	private const long MaxBytes = 4194304L;

	private static readonly TimeSpan DownloadTimeout = TimeSpan.FromSeconds(60.0);

	private static readonly string[] AllowedExt = new string[5]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSO(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSo(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uy(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSP(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSp()
	};

	private const int MaxTransportAttempts = 3;

	private static readonly Dictionary<string, IReadOnlyList<BannerEntry>> EmptyPool = new Dictionary<string, IReadOnlyList<BannerEntry>>(StringComparer.Ordinal);

	private readonly string _dir;

	private readonly object _lock = new object();

	private readonly Dictionary<string, int> _attempts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<string> _dead = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private volatile Dictionary<string, IReadOnlyList<BannerEntry>> _pool = EmptyPool;

	private volatile Dictionary<int, string?> _hrefs = new Dictionary<int, string>();

	private string _signature = string.Empty;

	private int _syncing;

	private bool _poolSaveFailLogged;

	private bool _unknownStatLogged;

	public static string FolderPath { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSn());


	public static BannerCacheService Instance => Holder.Value;

	public string Folder => _dir;

	public BannerCacheService()
	{
		_dir = FolderPath;
		try
		{
			Directory.CreateDirectory(_dir);
			LoadPool();
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSg() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}

	public static string FileKey(int id, string ext)
	{
		return id.ToString(CultureInfo.InvariantCulture) + ext;
	}

	public IReadOnlyCollection<string> AvailableKeys()
	{
		return (from e in _pool.Values.SelectMany((IReadOnlyList<BannerEntry> v) => v)
			select e.FileName).ToList();
	}

	public IReadOnlyDictionary<string, IReadOnlyList<BannerEntry>> ReadySlots()
	{
		return _pool;
	}

	public bool TryGetHref(int id, out string? href)
	{
		return _hrefs.TryGetValue(id, out href);
	}

	public void RecordImpression(int id)
	{
		if (Known(id))
		{
			BannerStore.NoteImpression(id);
		}
	}

	public void RecordClick(int id)
	{
		if (Known(id))
		{
			BannerStore.NoteClick(id);
		}
	}

	public void RecordSlotView(string slot)
	{
		BannerStore.NoteSlotView(slot);
	}

	private bool Known(int id)
	{
		if (id > 0 && _hrefs.ContainsKey(id))
		{
			return true;
		}
		if (!_unknownStatLogged)
		{
			_unknownStatLogged = true;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSH());
			defaultInterpolatedStringHandler.AppendFormatted(id);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return false;
	}

	public void Sync(BannerBundleDto? bundle)
	{
		if (bundle?.Slots == null || Interlocked.Exchange(ref _syncing, 1) == 1)
		{
			return;
		}
		Dictionary<string, List<BannerCreativeDto>> slots = bundle.Slots;
		Task.Run(async delegate
		{
			try
			{
				await SyncCoreAsync(slots).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gia() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
			finally
			{
				Interlocked.Exchange(ref _syncing, 0);
			}
		});
	}

	private async Task SyncCoreAsync(Dictionary<string, List<BannerCreativeDto>> slots)
	{
		List<Wanted> wanted = Flatten(slots);
		string signature = SignatureOf(wanted);
		if (string.Equals(signature, _signature, StringComparison.Ordinal) && AllPublished(wanted))
		{
			return;
		}
		Directory.CreateDirectory(_dir);
		List<BannerEntry> ready = new List<BannerEntry>(wanted.Count);
		foreach (Wanted item in wanted)
		{
			BannerEntry bannerEntry = await EnsureFileAsync(item).ConfigureAwait(continueOnCapturedContext: false);
			if (bannerEntry != null)
			{
				ready.Add(bannerEntry);
			}
		}
		Publish(ready, signature);
		Prune(ready);
		SavePool(ready);
		if (ready.Count != wanted.Count)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftA());
			defaultInterpolatedStringHandler.AppendFormatted(ready.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aez());
			defaultInterpolatedStringHandler.AppendFormatted(wanted.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fta());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private static List<Wanted> Flatten(Dictionary<string, List<BannerCreativeDto>> slots)
	{
		List<Wanted> list = new List<Wanted>();
		foreach (string item in slots.Keys.OrderBy<string, string>((string k) => k, StringComparer.Ordinal))
		{
			if (string.IsNullOrWhiteSpace(item) || !slots.TryGetValue(item, out var value) || value == null)
			{
				continue;
			}
			int num = 0;
			foreach (BannerCreativeDto item2 in value)
			{
				if (num >= 8)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(62, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSI());
					defaultInterpolatedStringHandler.AppendFormatted(item);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSi());
					defaultInterpolatedStringHandler.AppendFormatted(8);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSJ());
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
					break;
				}
				if (list.Count >= 48)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(68, 2);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSj());
					defaultInterpolatedStringHandler2.AppendFormatted(48);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSK());
					defaultInterpolatedStringHandler2.AppendFormatted(item);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSk());
					LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
					break;
				}
				if (item2 == null || item2.Id <= 0 || !IsSha256(item2.Sha256) || !Uri.TryCreate(item2.Img, UriKind.Absolute, out Uri result) || !string.Equals(result.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				string text = Path.GetExtension(result.AbsolutePath).ToLowerInvariant();
				if (Array.IndexOf(AllowedExt, text) >= 0)
				{
					string text2 = item2.Href;
					if (!string.IsNullOrWhiteSpace(text2) && (!Uri.TryCreate(text2, UriKind.Absolute, out Uri result2) || (result2.Scheme != Uri.UriSchemeHttp && result2.Scheme != Uri.UriSchemeHttps)))
					{
						text2 = null;
					}
					list.Add(new Wanted(item2.Id, item, result, item2.Sha256.Trim().ToLowerInvariant(), text, string.IsNullOrWhiteSpace(text2) ? null : text2, Math.Max(0, item2.W), Math.Max(0, item2.H), Math.Clamp(item2.Weight, 0, 1000)));
					num++;
				}
			}
		}
		return list;
	}

	private static bool IsSha256(string? s)
	{
		if (s == null)
		{
			return false;
		}
		string text = s.Trim();
		if (text.Length != 64)
		{
			return false;
		}
		string text2 = text;
		foreach (char c in text2)
		{
			if ((c < '0' || c > '9') && (c < 'a' || c > 'f') && (c < 'A' || c > 'F'))
			{
				return false;
			}
		}
		return true;
	}

	private static string SignatureOf(List<Wanted> wanted)
	{
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc(), wanted.Select(delegate(Wanted w)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 7);
			defaultInterpolatedStringHandler.AppendFormatted(w.Slot);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler.AppendFormatted(w.Id);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler.AppendFormatted(w.Sha);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler.AppendFormatted(w.W);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			defaultInterpolatedStringHandler.AppendFormatted(w.H);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler.AppendFormatted(w.Weight);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler.AppendFormatted(w.Href);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}));
	}

	private bool AllPublished(List<Wanted> wanted)
	{
		Dictionary<string, IReadOnlyList<BannerEntry>> pool = _pool;
		foreach (Wanted w in wanted)
		{
			if (!pool.TryGetValue(w.Slot, out var value))
			{
				return false;
			}
			BannerEntry bannerEntry = value.FirstOrDefault((BannerEntry e) => e.Id == w.Id && string.Equals(e.Sha, w.Sha, StringComparison.OrdinalIgnoreCase));
			if (bannerEntry == null)
			{
				return false;
			}
			if (!File.Exists(Path.Combine(_dir, bannerEntry.FileName)))
			{
				return false;
			}
		}
		return _pool.Values.Sum((IReadOnlyList<BannerEntry> v) => v.Count) == wanted.Count;
	}

	private async Task<BannerEntry?> EnsureFileAsync(Wanted w)
	{
		string key = w.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + w.Sha;
		string file = FileKey(w.Id, w.Ext);
		string text = Path.Combine(_dir, file);
		try
		{
			if (File.Exists(text) && string.Equals(Sha256Of(text), w.Sha, StringComparison.OrdinalIgnoreCase))
			{
				return new BannerEntry
				{
					Id = w.Id,
					Slot = w.Slot,
					FileName = file,
					Sha = w.Sha,
					Href = w.Href,
					W = w.W,
					H = w.H,
					Weight = w.Weight
				};
			}
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTz());
			defaultInterpolatedStringHandler.AppendFormatted(file);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNp());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		lock (_lock)
		{
			if (_dead.Contains(key))
			{
				return null;
			}
			_attempts.TryGetValue(key, out var value);
			if (value >= 3)
			{
				_dead.Add(key);
				return null;
			}
			_attempts[key] = value + 1;
		}
		DlOutcome dlOutcome = await DownloadAsync(w, text).ConfigureAwait(continueOnCapturedContext: false);
		if (dlOutcome == DlOutcome.Fatal)
		{
			lock (_lock)
			{
				_dead.Add(key);
			}
		}
		if (dlOutcome != 0)
		{
			return null;
		}
		return new BannerEntry
		{
			Id = w.Id,
			Slot = w.Slot,
			FileName = file,
			Sha = w.Sha,
			Href = w.Href,
			W = w.W,
			H = w.H,
			Weight = w.Weight
		};
	}

	private async Task<DlOutcome> DownloadAsync(Wanted w, string dest)
	{
		string tmp = Path.Combine(_dir, w.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTV());
		using CancellationTokenSource cts = new CancellationTokenSource(DownloadTimeout);
		CancellationToken ct = cts.Token;
		try
		{
			using (HttpResponseMessage resp = await ServerRouteService.DownloadClientFor(ServerRouteService.CurrentFor(w.Uri)).GetAsync(w.Uri, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(continueOnCapturedContext: false))
			{
				if (!resp.IsSuccessStatusCode)
				{
					int statusCode = (int)resp.StatusCode;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTv());
					defaultInterpolatedStringHandler.AppendFormatted(statusCode);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTW());
					defaultInterpolatedStringHandler.AppendFormatted(w.Id);
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
					return (statusCode < 400 || statusCode >= 500) ? DlOutcome.Transient : DlOutcome.Fatal;
				}
				long valueOrDefault = resp.Content.Headers.ContentLength.GetValueOrDefault(-1L);
				if (valueOrDefault > 4194304)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(48, 2);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTw());
					defaultInterpolatedStringHandler2.AppendFormatted(w.Id);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTC());
					defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTX());
					LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
					return DlOutcome.Fatal;
				}
				Stream input = await resp.Content.ReadAsStreamAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
				DlOutcome result2;
				try
				{
					FileStream output = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None);
					DlOutcome result;
					try
					{
						byte[] buffer = new byte[81920];
						long read = 0L;
						int num;
						while ((num = await input.ReadAsync(buffer, ct).ConfigureAwait(continueOnCapturedContext: false)) > 0)
						{
							read += num;
							if (read <= 4194304)
							{
								await output.WriteAsync(buffer.AsMemory(0, num), ct).ConfigureAwait(continueOnCapturedContext: false);
								continue;
							}
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(54, 1);
							defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTw());
							defaultInterpolatedStringHandler3.AppendFormatted(w.Id);
							defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTx());
							LogService.Info(defaultInterpolatedStringHandler3.ToStringAndClear());
							result = DlOutcome.Fatal;
							goto end_IL_02fe;
						}
						goto end_IL_0128;
						end_IL_02fe:;
					}
					finally
					{
						if (output != null)
						{
							await output.DisposeAsync();
						}
					}
					result2 = result;
				}
				finally
				{
					if (input != null)
					{
						await input.DisposeAsync();
					}
				}
				return result2;
				end_IL_0128:;
			}
			if (!string.Equals(Sha256Of(tmp), w.Sha, StringComparison.OrdinalIgnoreCase))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(55, 1);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTY());
				defaultInterpolatedStringHandler4.AppendFormatted(w.Id);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTy());
				LogService.Warn(defaultInterpolatedStringHandler4.ToStringAndClear());
				return DlOutcome.Fatal;
			}
			File.Move(tmp, dest, overwrite: true);
			return DlOutcome.Ok;
		}
		catch (OperationCanceledException)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(32, 2);
			defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTw());
			defaultInterpolatedStringHandler5.AppendFormatted(w.Id);
			defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTZ());
			defaultInterpolatedStringHandler5.AppendFormatted(DownloadTimeout.TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
			LogService.Info(defaultInterpolatedStringHandler5.ToStringAndClear());
			return DlOutcome.Transient;
		}
		catch (Exception ex2)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(24, 2);
			defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTw());
			defaultInterpolatedStringHandler6.AppendFormatted(w.Id);
			defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNp());
			defaultInterpolatedStringHandler6.AppendFormatted(ex2.GetType().Name);
			defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler6.ToStringAndClear());
			return DlOutcome.Transient;
		}
		finally
		{
			try
			{
				if (File.Exists(tmp))
				{
					File.Delete(tmp);
				}
			}
			catch
			{
			}
		}
	}

	private static string Sha256Of(string path)
	{
		using FileStream inputStream = File.OpenRead(path);
		using SHA256 sHA = SHA256.Create();
		return Convert.ToHexString(sHA.ComputeHash(inputStream));
	}

	private void Publish(List<BannerEntry> ready, string signature)
	{
		Dictionary<string, IReadOnlyList<BannerEntry>> dictionary = new Dictionary<string, IReadOnlyList<BannerEntry>>(StringComparer.Ordinal);
		Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
		foreach (BannerEntry item in ready)
		{
			if (!dictionary.TryGetValue(item.Slot, out var value))
			{
				value = new List<BannerEntry>();
				dictionary[item.Slot] = value;
			}
			((List<BannerEntry>)value).Add(item);
			dictionary2[item.Id] = item.Href;
		}
		_pool = dictionary;
		_hrefs = dictionary2;
		_signature = signature;
	}

	private void Prune(List<BannerEntry> ready)
	{
		try
		{
			HashSet<string> hashSet = new HashSet<string>(ready.Select((BannerEntry e) => e.FileName), StringComparer.OrdinalIgnoreCase) { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSL() };
			foreach (string item in Directory.EnumerateFiles(_dir))
			{
				string fileName = Path.GetFileName(item);
				if (!hashSet.Contains(fileName))
				{
					try
					{
						File.Delete(item);
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSl() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}

	private void LoadPool()
	{
		string path = Path.Combine(_dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSL());
		if (File.Exists(path))
		{
			List<BannerEntry> source;
			try
			{
				source = JsonSerializer.Deserialize<PoolFile>(File.ReadAllText(path))?.Entries ?? new List<BannerEntry>();
			}
			catch (Exception ex)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSM() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSm());
				return;
			}
			List<BannerEntry> list = source.Where((BannerEntry e) => e != null && e.Id > 0 && !string.IsNullOrWhiteSpace(e.Slot) && !string.IsNullOrWhiteSpace(e.FileName) && File.Exists(Path.Combine(_dir, e.FileName))).ToList();
			Publish(list, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc(), list.OrderBy<BannerEntry, string>((BannerEntry e) => e.Slot, StringComparer.Ordinal).ThenBy((BannerEntry e) => e.Id).Select(delegate(BannerEntry e)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 7);
				defaultInterpolatedStringHandler.AppendFormatted(e.Slot);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
				defaultInterpolatedStringHandler.AppendFormatted(e.Id);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
				defaultInterpolatedStringHandler.AppendFormatted(e.Sha);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
				defaultInterpolatedStringHandler.AppendFormatted(e.W);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				defaultInterpolatedStringHandler.AppendFormatted(e.H);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
				defaultInterpolatedStringHandler.AppendFormatted(e.Weight);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
				defaultInterpolatedStringHandler.AppendFormatted(e.Href);
				return defaultInterpolatedStringHandler.ToStringAndClear();
			})));
		}
	}

	private void SavePool(List<BannerEntry> ready)
	{
		try
		{
			File.WriteAllText(Path.Combine(_dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSL()), JsonSerializer.Serialize(new PoolFile
			{
				Entries = ready
			}));
		}
		catch (Exception ex)
		{
			if (!_poolSaveFailLogged)
			{
				_poolSaveFailLogged = true;
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSN() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
		}
	}
}
