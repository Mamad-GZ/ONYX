using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public sealed class RgbConflictBlocker
{
	public const string FileRel = "rgb\\conflict_block.json";

	public const int TickMs = 5000;

	public const int StartAuto = 2;

	public const int StartManual = 3;

	public const int StartDisabled = 4;

	public const int CloseBurstWindowMs = 60000;

	public const int CloseBurstLimit = 2;

	private readonly IRgbFileOps _files;

	private readonly IRgbServiceStartControl _svc;

	private readonly Func<int, RgbCloseResultDto?> _close;

	private readonly Func<RgbConflictSnapshot?> _snapshot;

	private readonly object _sync = new object();

	private RgbBlockJournal _journal = RgbBlockJournal.Empty;

	private bool _want;

	private bool _loaded;

	private readonly Func<long> _now;

	private readonly Func<int, bool> _dependency;

	private readonly Func<int, bool> _restoreDependency;

	private readonly Dictionary<int, Queue<long>> _closeAttempts = new Dictionary<int, Queue<long>>();

	private readonly HashSet<int> _pausedSources = new HashSet<int>();

	public bool On
	{
		get
		{
			lock (_sync)
			{
				return _want;
			}
		}
	}

	public RgbBlockJournal Journal
	{
		get
		{
			lock (_sync)
			{
				return _journal;
			}
		}
	}

	public RgbConflictBlocker(IRgbFileOps files, IRgbServiceStartControl svc, Func<int, RgbCloseResultDto?> close, Func<RgbConflictSnapshot?> snapshot, Func<long>? nowMs = null, Func<int, bool>? dependency = null, Func<int, bool>? restoreDependency = null)
	{
		_files = files;
		_svc = svc;
		_close = close;
		_snapshot = snapshot;
		_now = nowMs ?? ((Func<long>)(() => Environment.TickCount64));
		_dependency = dependency ?? ((Func<int, bool>)((int _) => false));
		_restoreDependency = restoreDependency ?? ((Func<int, bool>)((int _) => true));
	}

	public void Load()
	{
		RgbBlockJournal rgbBlockJournal = ReadJournal(_files);
		lock (_sync)
		{
			_journal = rgbBlockJournal;
			_want = rgbBlockJournal.On;
			_loaded = true;
		}
	}

	public void SetOn(bool on)
	{
		lock (_sync)
		{
			if (!_loaded)
			{
				_journal = ReadJournal(_files);
				_loaded = true;
			}
			_want = on;
		}
	}

	public void Work()
	{
		bool want;
		bool flag;
		lock (_sync)
		{
			want = _want;
			flag = _journal.On;
		}
		if (want && !flag)
		{
			_closeAttempts.Clear();
			_pausedSources.Clear();
			Save(new RgbBlockJournal(On: true, Journal.Services));
			RgbLog.Info("conflict block on");
		}
		else if (!want & flag)
		{
			Restore("off");
			return;
		}
		if (want)
		{
			RestoreOwnedDependencies();
			DisableServices();
			CloseRunning();
		}
	}

	public int Restore(string why)
	{
		RgbBlockJournal journal = Journal;
		int num = 0;
		int num2 = 0;
		foreach (RgbBlockedService service in journal.Services)
		{
			try
			{
				(string, int)? tuple = _svc.Query(service.Key);
				if (tuple.HasValue)
				{
					if (_svc.SetStart(tuple.Value.Item1, service.Start))
					{
						num++;
					}
					if (service.Start == 2 && _svc.Start(tuple.Value.Item1))
					{
						num2++;
					}
				}
			}
			catch (Exception ex)
			{
				RgbLog.Once("block-restore:" + service.Key + ":" + ex.GetType().Name, "conflict block: restore of " + service.Key + " failed " + ex.GetType().Name);
			}
		}
		lock (_sync)
		{
			_want = false;
		}
		Save(RgbBlockJournal.Empty);
		RgbLog.Info("conflict block off (" + why + ") restored=" + num + "/" + journal.Services.Count + " started=" + num2);
		return num;
	}

	private void RestoreOwnedDependencies()
	{
		foreach (RgbCloseDef def in RgbConflictTable.CloseTable.Where((RgbCloseDef d) => _dependency(d.Id)))
		{
			RgbBlockedService[] array = Journal.Services.Where((RgbBlockedService s) => def.Services.Contains(s.Key, StringComparer.OrdinalIgnoreCase)).ToArray();
			foreach (RgbBlockedService saved in array)
			{
				if (!_restoreDependency(def.Id) || saved.Start == 4)
				{
					continue;
				}
				try
				{
					(string, int)? tuple = _svc.Query(saved.Key);
					if (tuple.HasValue && _svc.ImageAllowed(saved.Key, def) && (tuple.Value.Item2 != 4 || _svc.SetStart(saved.Key, saved.Start)) && _svc.Start(saved.Key))
					{
						RgbBlockJournal journal = Journal;
						Save(new RgbBlockJournal(journal.On, journal.Services.Where((RgbBlockedService s) => s.Key != saved.Key).ToArray()));
						RgbLog.Info("conflict block: restored owned SDK dependency " + saved.Key);
					}
				}
				catch (Exception ex)
				{
					RgbLog.Once("block-sdk-restore:" + saved.Key, "SDK dependency restore failed " + ex.GetType().Name);
				}
			}
		}
	}

	private void DisableServices()
	{
		foreach (RgbCloseDef item in RgbConflictTable.CloseTable)
		{
			if (_dependency(item.Id) || _pausedSources.Contains(item.Id))
			{
				continue;
			}
			foreach (string service in item.Services)
			{
				try
				{
					(string, int)? tuple = _svc.Query(service);
					if (!tuple.HasValue || !_svc.ImageAllowed(tuple.Value.Item1, item))
					{
						continue;
					}
					var (key, num) = tuple.Value;
					if (!TableService(key))
					{
						RgbLog.Once("block-key:" + item.Id, "conflict block: source " + item.SourceId + " service alias resolved outside journal allowlist; automatic disabling skipped");
						continue;
					}
					RgbBlockJournal journal = Journal;
					if (journal.Services.Any((RgbBlockedService s) => string.Equals(s.Key, key, StringComparison.OrdinalIgnoreCase)))
					{
						goto IL_0165;
					}
					if ((uint)(num - 2) > 2u)
					{
						continue;
					}
					Save(new RgbBlockJournal(On: true, journal.Services.Append(new RgbBlockedService(key, num)).ToList()));
					goto IL_0165;
					IL_0165:
					if (num != 4)
					{
						bool flag = _svc.SetStart(key, 4);
						RgbLog.Once("block-disable:" + key + ":" + num + ":" + flag, "conflict block: service " + key + " start " + num + " -> disabled " + (flag ? "ok" : "failed"));
					}
				}
				catch (Exception ex)
				{
					RgbLog.Once("block-svc:" + service + ":" + ex.GetType().Name, "conflict block: service " + service + " failed " + ex.GetType().Name);
				}
			}
		}
	}

	private void CloseRunning()
	{
		RgbConflictSnapshot rgbConflictSnapshot;
		try
		{
			rgbConflictSnapshot = _snapshot();
		}
		catch (Exception ex)
		{
			RgbLog.Once("block-snap:" + ex.GetType().Name, "conflict block: snapshot failed " + ex.GetType().Name);
			return;
		}
		if ((object)rgbConflictSnapshot == null)
		{
			return;
		}
		foreach (string item in RgbConflictTable.PresentFrom(rgbConflictSnapshot.Processes, rgbConflictSnapshot.RunningServices, rgbConflictSnapshot.OpenRgbPort))
		{
			RgbConflictSourceDef rgbConflictSourceDef = RgbConflictTable.ById(item);
			if (((object)rgbConflictSourceDef == null || !_dependency(rgbConflictSourceDef.CloseId)) && (object)rgbConflictSourceDef != null && rgbConflictSourceDef.CloseId > 0 && RgbConflictTable.IsValidCloseId(rgbConflictSourceDef.CloseId) && AllowAutomaticClose(rgbConflictSourceDef))
			{
				try
				{
					_close(rgbConflictSourceDef.CloseId);
				}
				catch (Exception ex2)
				{
					RgbLog.Once("block-close:" + item + ":" + ex2.GetType().Name, "conflict block: close " + item + " failed " + ex2.GetType().Name);
				}
			}
		}
	}

	private bool AllowAutomaticClose(RgbConflictSourceDef src)
	{
		if (_pausedSources.Contains(src.CloseId))
		{
			return false;
		}
		long num = _now();
		if (!_closeAttempts.TryGetValue(src.CloseId, out Queue<long> value))
		{
			value = (_closeAttempts[src.CloseId] = new Queue<long>());
		}
		while (value.Count > 0 && num - value.Peek() >= 60000)
		{
			value.Dequeue();
		}
		if (value.Count >= 2)
		{
			_pausedSources.Add(src.CloseId);
			RgbLog.Info("conflict block: " + src.Id + " automatic closing paused after repeated reappearance; manual intervention required");
			return false;
		}
		value.Enqueue(num);
		return true;
	}

	private void Save(RgbBlockJournal j)
	{
		lock (_sync)
		{
			_journal = j;
		}
		try
		{
			_files.EnsureSecureFolder("rgb");
			_files.WriteAtomic("rgb\\conflict_block.json", Serialize(j));
		}
		catch (Exception ex)
		{
			RgbLog.Once("block-save:" + ex.GetType().Name, "conflict block: journal write failed " + ex.GetType().Name);
		}
	}

	public static string Serialize(RgbBlockJournal j)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(memoryStream))
		{
			utf8JsonWriter.WriteStartObject();
			utf8JsonWriter.WriteNumber("v", 1);
			utf8JsonWriter.WriteBoolean("on", j.On);
			utf8JsonWriter.WriteStartArray("services");
			foreach (RgbBlockedService service in j.Services)
			{
				utf8JsonWriter.WriteStartObject();
				utf8JsonWriter.WriteString("key", service.Key);
				utf8JsonWriter.WriteNumber("start", service.Start);
				utf8JsonWriter.WriteEndObject();
			}
			utf8JsonWriter.WriteEndArray();
			utf8JsonWriter.WriteEndObject();
		}
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}

	public static bool TryParse(string? text, out RgbBlockJournal j)
	{
		j = RgbBlockJournal.Empty;
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		bool flag;
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(text, new JsonDocumentOptions
			{
				MaxDepth = 8
			});
			JsonElement rootElement = jsonDocument.RootElement;
			JsonElement value2 = default;
			flag = rootElement.ValueKind != JsonValueKind.Object || !rootElement.TryGetProperty("v", out var value) || value.ValueKind != JsonValueKind.Number || value.GetInt32() != 1 || !rootElement.TryGetProperty("on", out value2);
			if (!flag)
			{
				JsonValueKind valueKind = value2.ValueKind;
				bool flag2 = valueKind - 5 <= JsonValueKind.Object;
				flag = !flag2;
			}
			if (flag || !rootElement.TryGetProperty("services", out var value3) || value3.ValueKind != JsonValueKind.Array || value3.GetArrayLength() > 32)
			{
				flag = false;
			}
			else
			{
				List<RgbBlockedService> list = new List<RgbBlockedService>();
				foreach (JsonElement item in value3.EnumerateArray())
				{
					if (item.ValueKind != JsonValueKind.Object || !item.TryGetProperty("key", out var value4) || value4.ValueKind != JsonValueKind.String || !item.TryGetProperty("start", out var value5) || value5.ValueKind != JsonValueKind.Number || !value5.TryGetInt32(out var value6))
					{
						flag = false;
					}
					else
					{
						string key = value4.GetString() ?? "";
						bool flag2 = !TableService(key);
						if (!flag2)
						{
							bool flag3 = (uint)(value6 - 2) <= 2u;
							flag2 = !flag3;
						}
						if (!flag2 && !list.Any((RgbBlockedService x) => string.Equals(x.Key, key, StringComparison.OrdinalIgnoreCase)))
						{
							list.Add(new RgbBlockedService(key, value6));
							continue;
						}
						flag = false;
					}
					goto end_IL_002b;
				}
				j = new RgbBlockJournal(value2.GetBoolean(), list);
				flag = true;
			}
			end_IL_002b:;
		}
		catch (Exception)
		{
			flag = false;
		}
		return flag;
	}

	public static bool TableService(string key)
	{
		int length = key.Length;
		bool flag = ((length > 64 || length == 0) ? true : false);
		if (flag || key.Trim() != key)
		{
			return false;
		}
		foreach (RgbCloseDef item in RgbConflictTable.CloseTable)
		{
			foreach (string service in item.Services)
			{
				if (string.Equals(service, key, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static RgbBlockJournal ReadJournal(IRgbFileOps files)
	{
		try
		{
			string text = files.ReadText("rgb\\conflict_block.json");
			if (text == null)
			{
				return RgbBlockJournal.Empty;
			}
			if (TryParse(text, out RgbBlockJournal j))
			{
				return j;
			}
			RgbLog.Once("block-journal-bad", "conflict block: journal unreadable, ignored");
		}
		catch (Exception ex)
		{
			RgbLog.Once("block-journal-read:" + ex.GetType().Name, "conflict block: journal read failed " + ex.GetType().Name);
		}
		return RgbBlockJournal.Empty;
	}
}
