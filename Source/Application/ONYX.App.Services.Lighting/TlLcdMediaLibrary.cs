using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class TlLcdMediaLibrary
{
	public const long MaxSourceBytes = 500000000L;

	public const long MaxDiskBytes = 2147483648L;

	public const string MediaHost = "onyx-tl.media";

	private readonly string _directory;

	private readonly string _sources;

	private readonly object _gate = new object();

	private readonly SemaphoreSlim _writer = new SemaphoreSlim(1, 1);

	private readonly List<TlLcdLibraryItem> _items = new List<TlLcdLibraryItem>();

	private readonly Dictionary<string, TlLcdLibraryItem> _removed = new Dictionary<string, TlLcdLibraryItem>(StringComparer.Ordinal);

	private readonly HashSet<string> _thumbs = new HashSet<string>(StringComparer.Ordinal);

	private bool _referencesKnown;

	private static readonly JsonSerializerOptions Json = new JsonSerializerOptions
	{
		WriteIndented = true
	};

	public static string DefaultDirectory => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ta());

	public static string DefaultSourceDirectory => Path.Combine(DefaultDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZI());

	public string? Error { get; private set; }

	public TlLcdMediaLibrary(string directory)
	{
		_directory = directory;
		_sources = Path.Combine(directory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZI());
		string text = Path.Combine(directory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZi());
		try
		{
			if (!File.Exists(text))
			{
				_referencesKnown = !Directory.Exists(_sources) || !new DirectoryInfo(_sources).EnumerateFiles(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZJ()).Any((FileInfo f) => SafeTrash(f.Name));
				if (!_referencesKnown)
				{
					Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZj();
				}
				return;
			}
			if (new FileInfo(text).Length > 33554432)
			{
				Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZj();
				return;
			}
			List<TlLcdLibraryItem> list = JsonSerializer.Deserialize<List<TlLcdLibraryItem>>(File.ReadAllText(text), Json) ?? throw new JsonException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZK());
			_referencesKnown = list.All(delegate(TlLcdLibraryItem i)
			{
				bool flag2 = i != null && SafeId(i.Id) && SafeFile(i.File);
				if (flag2)
				{
					string kind2 = i.Kind;
					flag2 = ((kind2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc() || kind2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA() || kind2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtN()) ? true : false);
				}
				return flag2;
			}) && list.Select((TlLcdLibraryItem i) => i.Id).Distinct<string>(StringComparer.Ordinal).Count() == list.Count;
			if (!_referencesKnown)
			{
				Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZj();
			}
			if (_referencesKnown)
			{
				CleanupTrash(list);
			}
			foreach (TlLcdLibraryItem item in list)
			{
				bool flag = item != null && SafeId(item.Id) && SafeFile(item.File);
				if (flag)
				{
					string kind = item.Kind;
					flag = ((kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc() || kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA() || kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtN()) ? true : false);
				}
				if (flag && !_items.Any((TlLcdLibraryItem i) => i.Id == item.Id))
				{
					string text2 = ThumbnailName(item.File);
					if (File.Exists(Path.Combine(_sources, text2)))
					{
						_thumbs.Add(text2);
					}
					_items.Add(Copy(item));
				}
			}
		}
		catch (Exception ex) when (((ex is JsonException || ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			_referencesKnown = false;
			Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZj();
		}
	}

	public List<TlLcdLibraryItem> View()
	{
		lock (_gate)
		{
			return _items.Select(Copy).ToList();
		}
	}

	public TlLcdLibraryItem Snapshot(TlLcdLibraryItem item)
	{
		lock (_gate)
		{
			if (!SafeFile(item.File) || !SafeId(item.Id))
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYN());
			}
			return Copy(item);
		}
	}

	public void PruneSources(IEnumerable<TlLcdLibraryItem> savedSources)
	{
		lock (_gate)
		{
			if (!_referencesKnown || !Directory.Exists(_sources))
			{
				return;
			}
			TlLcdLibraryItem[] source = (from i in _items.Concat(_removed.Values).Concat(savedSources)
				where SafeFile(i.File)
				select i).ToArray();
			HashSet<string> hashSet = source.Select((TlLcdLibraryItem i) => i.File).Concat(source.Select((TlLcdLibraryItem i) => ThumbnailName(i.File))).Concat<string>(from i in source
				where SafePreview(i.PreviewFile)
				select i.PreviewFile)
				.ToHashSet<string>(StringComparer.Ordinal);
			foreach (FileInfo item in new DirectoryInfo(_sources).EnumerateFiles())
			{
				if ((SafeFile(item.Name) || SafePreview(item.Name) || SafeThumbnail(item.Name)) && !hashSet.Contains(item.Name))
				{
					try
					{
						item.Delete();
					}
					catch (IOException)
					{
					}
					catch (UnauthorizedAccessException)
					{
					}
				}
			}
		}
	}

	public TlLcdLibraryItem Get(string id)
	{
		lock (_gate)
		{
			return Copy(_items.FirstOrDefault((TlLcdLibraryItem i) => i.Id == id) ?? _removed.GetValueOrDefault(id) ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYN()));
		}
	}

	public string Resolve(string id)
	{
		TlLcdLibraryItem item = Get(id);
		return ResolveItem(item);
	}

	public string ResolveItem(TlLcdLibraryItem item)
	{
		if (!SafeFile(item.File))
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYN());
		}
		string text = Path.Combine(_sources, item.File);
		bool flag = !File.Exists(text);
		if (!flag)
		{
			long length = new FileInfo(text).Length;
			flag = ((length <= 0 || length > 500000000) ? true : false);
		}
		if (flag)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYN());
		}
		return text;
	}

	public Task<TlLcdLibraryItem> ImportAsync(string selectedPath, CancellationToken token = default(CancellationToken))
	{
		return ImportAsync(selectedPath, token, null);
	}

	internal async Task<TlLcdLibraryItem> ImportAsync(string selectedPath, CancellationToken token, Func<string, string, Task<(TlLcdMediaInfo Info, string Thumbnail, string? Preview)>>? prepare)
	{
		await _writer.WaitAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		string temp = null;
		try
		{
			if (!_referencesKnown)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZj());
			}
			FileInfo info = new FileInfo(selectedPath);
			bool flag = !info.Exists;
			if (!flag)
			{
				long length = info.Length;
				flag = ((length <= 0 || length > 500000000) ? true : false);
			}
			if (flag)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grg());
			}
			Directory.CreateDirectory(_sources);
			if (DiskBytes() + info.Length > 2147483648u)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZM());
			}
			temp = Path.Combine(_sources, Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrH());
			using IncrementalHash hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
			byte[] buffer = new byte[65536];
			long copied = 0L;
			FileStream input = new FileStream(selectedPath, FileMode.Open, FileAccess.Read, FileShare.Read, buffer.Length, FileOptions.Asynchronous | FileOptions.SequentialScan);
			try
			{
				FileStream output = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None, buffer.Length, FileOptions.Asynchronous);
				try
				{
					int num;
					while ((num = await input.ReadAsync(buffer, token).ConfigureAwait(continueOnCapturedContext: false)) > 0)
					{
						copied += num;
						if (copied > 500000000)
						{
							throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grg());
						}
						hash.AppendData(buffer, 0, num);
						await output.WriteAsync(buffer.AsMemory(0, num), token).ConfigureAwait(continueOnCapturedContext: false);
					}
					await output.FlushAsync(token).ConfigureAwait(continueOnCapturedContext: false);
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
			if (copied != info.Length)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grh());
			}
			byte[] array = new byte[32];
			using (FileStream fileStream = File.OpenRead(temp))
			{
				fileStream.Read(array);
			}
			(string, string) tuple = Detect(array);
			string item = tuple.Item1;
			string kind = tuple.Item2;
			string id = Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
			string file = id + item;
			string destination = Path.Combine(_sources, file);
			(TlLcdMediaInfo, string, string)? tuple2 = null;
			if (prepare != null)
			{
				tuple2 = await prepare(temp, kind).ConfigureAwait(continueOnCapturedContext: false);
			}
			token.ThrowIfCancellationRequested();
			lock (_gate)
			{
				TlLcdLibraryItem tlLcdLibraryItem = _items.FirstOrDefault((TlLcdLibraryItem i) => i.File == file);
				if (!tuple2.HasValue && tlLcdLibraryItem != null && File.Exists(destination))
				{
					return Copy(tlLcdLibraryItem);
				}
				TlLcdLibraryItem tlLcdLibraryItem2 = ((tlLcdLibraryItem == null) ? new TlLcdLibraryItem
				{
					Id = id,
					File = file,
					Kind = kind,
					Name = Name(Path.GetFileName(selectedPath))
				} : Copy(tlLcdLibraryItem));
				List<string> owned = new List<string>(3);
				string text = ThumbnailName(file);
				try
				{
					long num2 = (File.Exists(destination) ? 0 : copied);
					if (tuple2.HasValue)
					{
						(TlLcdMediaInfo, string, string) valueOrDefault = tuple2.GetValueOrDefault();
						if (!File.Exists(Path.Combine(_sources, text)))
						{
							num2 += new FileInfo(valueOrDefault.Item2).Length;
						}
						if (valueOrDefault.Item3 != null)
						{
							tlLcdLibraryItem2.PreviewFile = id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZN();
							if (!File.Exists(Path.Combine(_sources, tlLcdLibraryItem2.PreviewFile)))
							{
								num2 += new FileInfo(valueOrDefault.Item3).Length;
							}
						}
					}
					if (DiskBytes() + num2 > 2147483648u)
					{
						throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZM());
					}
					MoveOwned(temp, destination);
					if (tuple2.HasValue)
					{
						(TlLcdMediaInfo, string, string) valueOrDefault2 = tuple2.GetValueOrDefault();
						MoveOwned(valueOrDefault2.Item2, Path.Combine(_sources, text));
						if (valueOrDefault2.Item3 != null)
						{
							MoveOwned(valueOrDefault2.Item3, Path.Combine(_sources, tlLcdLibraryItem2.PreviewFile));
						}
						tlLcdLibraryItem2.Width = valueOrDefault2.Item1.Width;
						tlLcdLibraryItem2.Height = valueOrDefault2.Item1.Height;
						tlLcdLibraryItem2.Duration = valueOrDefault2.Item1.Duration;
						tlLcdLibraryItem2.Thumb = null;
					}
					if (tlLcdLibraryItem == null)
					{
						_items.Add(tlLcdLibraryItem2);
					}
					else
					{
						_items[_items.IndexOf(tlLcdLibraryItem)] = tlLcdLibraryItem2;
					}
					SaveLocked();
				}
				catch (Exception item2)
				{
					int num3 = _items.IndexOf(tlLcdLibraryItem2);
					if (num3 >= 0)
					{
						if (tlLcdLibraryItem == null)
						{
							_items.RemoveAt(num3);
						}
						else
						{
							_items[num3] = tlLcdLibraryItem;
						}
					}
					List<Exception> list = new List<Exception> { item2 };
					foreach (string item3 in owned)
					{
						try
						{
							File.Delete(item3);
						}
						catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
						{
							list.Add(ex);
						}
					}
					if (list.Count > 1)
					{
						Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZl();
						throw new AggregateException(Error, list);
					}
					throw;
				}
				if (tuple2.HasValue)
				{
					_thumbs.Add(text);
				}
				return Copy(tlLcdLibraryItem2);
				void MoveOwned(string source, string target)
				{
					if (!File.Exists(target))
					{
						File.Move(source, target);
						owned.Add(target);
					}
				}
			}
		}
		finally
		{
			try
			{
				if (temp != null && File.Exists(temp))
				{
					File.Delete(temp);
				}
			}
			finally
			{
				_writer.Release();
			}
		}
	}

	public void Rename(string id, string name)
	{
		lock (_gate)
		{
			TlLcdLibraryItem tlLcdLibraryItem = _items.FirstOrDefault((TlLcdLibraryItem i) => i.Id == id) ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYN());
			string name2 = tlLcdLibraryItem.Name;
			tlLcdLibraryItem.Name = Name(name);
			try
			{
				SaveLocked();
			}
			catch
			{
				tlLcdLibraryItem.Name = name2;
				throw;
			}
		}
	}

	public TlLcdLibraryItem Duplicate(string id)
	{
		lock (_gate)
		{
			TlLcdLibraryItem tlLcdLibraryItem = Copy(_items.FirstOrDefault((TlLcdLibraryItem i) => i.Id == id) ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYN()));
			tlLcdLibraryItem.Id = Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co());
			tlLcdLibraryItem.Name = Name(tlLcdLibraryItem.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZk());
			_items.Add(tlLcdLibraryItem);
			try
			{
				SaveLocked();
			}
			catch
			{
				_items.Remove(tlLcdLibraryItem);
				throw;
			}
			return Copy(tlLcdLibraryItem);
		}
	}

	public void Delete(string id, bool retainSource = false)
	{
		_writer.Wait();
		try
		{
			lock (_gate)
			{
				if (!_referencesKnown)
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZj());
				}
				int at = _items.FindIndex((TlLcdLibraryItem i) => i.Id == id);
				if (at < 0)
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYN());
				}
				TlLcdLibraryItem item = _items[at];
				bool flag = !_items.Where((TlLcdLibraryItem _, int i) => i != at).Any((TlLcdLibraryItem i) => i.File == item.File);
				List<string> list = new List<string>();
				if (flag && !retainSource)
				{
					list.Add(item.File);
					list.Add(ThumbnailName(item.File));
				}
				if (!retainSource && SafePreview(item.PreviewFile) && !_items.Where((TlLcdLibraryItem _, int i) => i != at).Any((TlLcdLibraryItem i) => i.PreviewFile == item.PreviewFile))
				{
					list.Add(item.PreviewFile);
				}
				List<(string, string)> list2 = new List<(string, string)>();
				bool flag2 = false;
				try
				{
					foreach (string item3 in list.Distinct<string>(StringComparer.Ordinal))
					{
						string text = Path.Combine(_sources, item3);
						if (File.Exists(text))
						{
							string text2 = Path.Combine(_sources, Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() + item3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZL());
							File.Move(text, text2);
							list2.Add((text, text2));
						}
					}
					_items.RemoveAt(at);
					flag2 = true;
					SaveLocked();
				}
				catch (Exception item2)
				{
					if (flag2)
					{
						_items.Insert(at, item);
					}
					List<Exception> list3 = new List<Exception> { item2 };
					foreach (var item4 in list2.AsEnumerable().Reverse())
					{
						try
						{
							File.Move(item4.Item2, item4.Item1);
						}
						catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
						{
							list3.Add(ex);
						}
					}
					if (list3.Count > 1)
					{
						Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZl();
						throw new AggregateException(Error, list3);
					}
					throw;
				}
				if (retainSource)
				{
					_removed[id] = item;
				}
				else if (flag)
				{
					_thumbs.Remove(ThumbnailName(item.File));
				}
				CleanupTrash();
			}
		}
		finally
		{
			_writer.Release();
		}
	}

	public void Metadata(string id, string? thumb, int? width = null, int? height = null, double? duration = null, string? previewFile = null)
	{
		string previewFile2 = previewFile;
		lock (_gate)
		{
			if (!_referencesKnown)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZj());
			}
			TlLcdLibraryItem tlLcdLibraryItem = _items.FirstOrDefault((TlLcdLibraryItem i) => i.Id == id);
			if (tlLcdLibraryItem == null)
			{
				return;
			}
			long num = DiskBytes();
			if (num > 2147483648u)
			{
				if (SafePreview(previewFile2) && !_items.Any((TlLcdLibraryItem i) => i.PreviewFile == previewFile2))
				{
					File.Delete(Path.Combine(_sources, previewFile2));
				}
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZM());
			}
			if (thumb != null && thumb.Length < 100000 && thumb.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewy(), StringComparison.Ordinal))
			{
				byte[] array = Convert.FromBase64String(thumb.Substring(23, thumb.Length - 23));
				if (num + array.Length > 2147483648u)
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZM());
				}
				string text = ThumbnailName(tlLcdLibraryItem.File);
				string text2 = Path.Combine(_sources, text);
				File.WriteAllBytes(text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU(), array);
				File.Move(text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU(), text2, overwrite: true);
				_thumbs.Add(text);
				tlLcdLibraryItem.Thumb = null;
			}
			if (width.HasValue)
			{
				int valueOrDefault = width.GetValueOrDefault();
				if (valueOrDefault > 0 && valueOrDefault <= 16384)
				{
					tlLcdLibraryItem.Width = width;
				}
			}
			if (height.HasValue)
			{
				int valueOrDefault2 = height.GetValueOrDefault();
				if (valueOrDefault2 > 0 && valueOrDefault2 <= 16384)
				{
					tlLcdLibraryItem.Height = height;
				}
			}
			if (duration.HasValue && duration.GetValueOrDefault() > 0.0 && double.IsFinite(duration.Value))
			{
				tlLcdLibraryItem.Duration = duration;
			}
			if (SafePreview(previewFile2))
			{
				tlLcdLibraryItem.PreviewFile = previewFile2;
			}
			SaveLocked();
		}
	}

	private void SaveLocked()
	{
		if (!_referencesKnown)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZj());
		}
		Directory.CreateDirectory(_directory);
		string text = Path.Combine(_directory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZi());
		byte[] array = JsonSerializer.SerializeToUtf8Bytes(_items, Json);
		if (array.Length > 33554432)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZM());
		}
		File.WriteAllBytes(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU(), array);
		int num = 0;
		bool flag = false;
		Exception ex = default(Exception);
		while (true)
		{
			try
			{
				File.Move(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU(), text, overwrite: true);
			}
			catch (Exception ex2) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				ex = ex2;
				return ((Func<bool>)delegate
				{
					flag = num < 3;
					if (flag)
					{
						flag = ((ex is IOException || ex is UnauthorizedAccessException) ? true : false);
					}
					return flag;
				})();
			}).Invoke())
			{
				Thread.Sleep(20 << num);
				goto IL_00e2;
			}
			break;
			IL_00e2:
			num++;
		}
		Error = null;
	}

	private static (string Extension, string Kind) Detect(byte[] b)
	{
		if (b[0] == byte.MaxValue && b[1] == 216)
		{
			return (Extension: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSP(), Kind: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc());
		}
		if (b.AsSpan(0, 8).SequenceEqual(new byte[8] { 137, 80, 78, 71, 13, 10, 26, 10 }))
		{
			return (Extension: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uy(), Kind: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc());
		}
		if (b.AsSpan(0, 6).SequenceEqual("GIF87a"u8) || b.AsSpan(0, 6).SequenceEqual("GIF89a"u8))
		{
			return (Extension: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYq(), Kind: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA());
		}
		if (b.AsSpan(4, 4).SequenceEqual("ftyp"u8))
		{
			return (Extension: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV(), Kind: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtN());
		}
		throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZm());
	}

	private static bool SafeId(string? id)
	{
		bool flag;
		if (id != null)
		{
			int length = id.Length;
			if (length == 32 || length == 64)
			{
				flag = true;
				goto IL_001a;
			}
		}
		flag = false;
		goto IL_001a;
		IL_001a:
		if (flag)
		{
			return id.AsSpan().IndexOfAnyExcept(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PT()) < 0;
		}
		return false;
	}

	private static bool SafeFile(string? file)
	{
		bool flag = file != null && file.Length == 68 && file.AsSpan(0, 64).IndexOfAnyExcept(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PT()) < 0;
		if (flag)
		{
			string extension = Path.GetExtension(file);
			flag = ((extension == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSP() || extension == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uy() || extension == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYq() || extension == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV()) ? true : false);
		}
		return flag;
	}

	private static bool SafePreview(string? file)
	{
		if (file != null && file.Length == 76 && file.AsSpan(0, 64).IndexOfAnyExcept(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PT()) < 0)
		{
			return file.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZN(), StringComparison.Ordinal);
		}
		return false;
	}

	private static string Name(string? name)
	{
		if (!string.IsNullOrWhiteSpace(name))
		{
			return new string((from c in name.Trim()
				where !char.IsControl(c)
				select c).Take(100).ToArray());
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZn();
	}

	private static string ThumbnailName(string sourceFile)
	{
		return sourceFile.Substring(0, 64) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZO();
	}

	private static bool SafeThumbnail(string name)
	{
		if (name.Length == 74 && name.AsSpan(0, 64).IndexOfAnyExcept(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PT()) < 0)
		{
			return name.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZO(), StringComparison.Ordinal);
		}
		return false;
	}

	private static bool SafeTrash(string name)
	{
		string source;
		return TryTrashSource(name, out source);
	}

	private static bool TryTrashSource(string name, out string source)
	{
		source = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (name.Length < 40 || name[32] != '.' || name.AsSpan(0, 32).IndexOfAnyExcept(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PT()) >= 0 || !name.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZL(), StringComparison.Ordinal))
		{
			return false;
		}
		source = name.Substring(33, name.Length - 7 - 33);
		if (!SafeFile(source) && !SafePreview(source))
		{
			return SafeThumbnail(source);
		}
		return true;
	}

	private void CleanupTrash(IReadOnlyList<TlLcdLibraryItem>? references = null)
	{
		IReadOnlyList<TlLcdLibraryItem> references2 = references;
		if (!_referencesKnown || !Directory.Exists(_sources))
		{
			return;
		}
		if (references2 == null)
		{
			references2 = _items;
		}
		try
		{
			foreach (var item in (from b in (from f in new DirectoryInfo(_sources).EnumerateFiles(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZJ())
					where SafeTrash(f.Name)
					select f).Select(delegate(FileInfo file)
				{
					TryTrashSource(file.Name, out var source);
					return (File: file, Source: source, Referenced: references2.Any((TlLcdLibraryItem i) => i.File == source || ThumbnailName(i.File) == source || i.PreviewFile == source));
				})
				where !b.Referenced || !File.Exists(Path.Combine(_sources, b.Source))
				select b).Take(8))
			{
				try
				{
					if (item.Referenced)
					{
						string text = Path.Combine(_sources, item.Source);
						if (!File.Exists(text))
						{
							File.Move(item.File.FullName, text);
						}
					}
					else
					{
						item.File.Delete();
					}
				}
				catch (IOException)
				{
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
	}

	private long DiskBytes()
	{
		lock (_gate)
		{
			CleanupTrash();
			return (from f in new DirectoryInfo(_sources).EnumerateFiles()
				where SafeFile(f.Name) || SafePreview(f.Name) || SafeTrash(f.Name) || SafeThumbnail(f.Name)
				select f).Sum((FileInfo f) => f.Length);
		}
	}

	private TlLcdLibraryItem Copy(TlLcdLibraryItem i)
	{
		return new TlLcdLibraryItem
		{
			Id = i.Id,
			Name = i.Name,
			Kind = i.Kind,
			File = i.File,
			Thumb = (_thumbs.Contains(ThumbnailName(i.File)) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZo() + ThumbnailName(i.File)) : i.Thumb),
			Width = i.Width,
			Height = i.Height,
			Duration = i.Duration,
			Url = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZo() + i.File,
			PreviewFile = (SafePreview(i.PreviewFile) ? i.PreviewFile : null),
			PreviewUrl = (SafePreview(i.PreviewFile) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZo() + i.PreviewFile) : null)
		};
	}
}
