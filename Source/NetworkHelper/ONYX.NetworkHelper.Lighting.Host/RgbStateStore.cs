using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public sealed class RgbStateStore : IRgbStateStore, IDisposable
{
	public const string Folder = "rgb";

	public const string FileRel = "rgb\\state.json";

	public const int DebounceMs = 1000;

	public const int MaxStateChars = 65536;

	private static readonly string[] Keys = new string[7] { "v", "scene", "configured", "ram_consent", "ram_tripped", "kingmax_control_consent", "ram_route" };

	private const int RequiredKeys = 4;

	private static readonly RgbStoredState Empty = new RgbStoredState(null, Configured: false, RamConsent: false);

	private readonly IRgbFileOps _files;

	private readonly IRgbClock _clock;

	private readonly IRgbDebounceTimer _timer;

	private readonly bool _persistent;

	private readonly object _gate = new object();

	private readonly object _writeGate = new object();

	private RgbStoredState? _pending;

	private bool _armed;

	private string? _lastWritten;

	public bool Persistent => _persistent;

	public RgbStateStore(IRgbFileOps files, IRgbClock clock, IRgbDebounceTimer timer)
	{
		_files = files ?? throw new ArgumentNullException("files");
		_clock = clock ?? throw new ArgumentNullException("clock");
		_timer = timer ?? throw new ArgumentNullException("timer");
		try
		{
			_persistent = _files.EnsureSecureFolder("rgb");
		}
		catch (Exception ex)
		{
			RgbLog.Once("store-secure-fault", "state folder check failed: " + ex.GetType().Name);
			_persistent = false;
		}
		if (!_persistent)
		{
			RgbLog.Once("store-not-persistent", "state store not persistent, boot restore off");
		}
	}

	public RgbStoredState Load()
	{
		if (!_persistent)
		{
			return Empty;
		}
		string text;
		try
		{
			text = _files.ReadText("rgb\\state.json");
		}
		catch (Exception ex)
		{
			Ignored("read_" + ex.GetType().Name);
			return Empty;
		}
		if (text == null)
		{
			return Empty;
		}
		if (text.Length > 65536)
		{
			Ignored("oversized");
			return Empty;
		}
		if (!TryParseState(text, _clock.UtcNow, out RgbStoredState state, out string reason))
		{
			Ignored(reason);
			return Empty;
		}
		lock (_writeGate)
		{
			_lastWritten = Serialize(state);
			return state;
		}
	}

	public void SaveDebounced(RgbStoredState s)
	{
		if ((object)s == null)
		{
			throw new ArgumentNullException("s");
		}
		if (!_persistent)
		{
			return;
		}
		lock (_gate)
		{
			_pending = s;
			if (!_armed)
			{
				_armed = true;
				_timer.Arm(1000, OnTimer);
			}
		}
	}

	public void Flush()
	{
		lock (_gate)
		{
			_timer.Cancel();
			_armed = false;
		}
		WritePending();
	}

	public void Dispose()
	{
		Flush();
		_timer.Dispose();
	}

	private void OnTimer()
	{
		lock (_gate)
		{
			_armed = false;
		}
		WritePending();
	}

	private void WritePending()
	{
		lock (_writeGate)
		{
			RgbStoredState pending;
			lock (_gate)
			{
				pending = _pending;
				_pending = null;
			}
			if ((object)pending == null || !_persistent)
			{
				return;
			}
			string text;
			try
			{
				text = Serialize(pending);
			}
			catch (Exception ex)
			{
				RgbLog.Once("store-serialize-fault", "state serialize failed: " + ex.GetType().Name);
				return;
			}
			if (string.Equals(text, _lastWritten, StringComparison.Ordinal))
			{
				return;
			}
			try
			{
				_files.WriteAtomic("rgb\\state.json", text);
				_lastWritten = text;
			}
			catch (Exception ex2)
			{
				RgbLog.Once("store-write-fault", "state write failed: " + ex2.GetType().Name);
			}
		}
	}

	public static string Serialize(RgbStoredState s)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(memoryStream))
		{
			utf8JsonWriter.WriteStartObject();
			utf8JsonWriter.WriteNumber("v", 1);
			utf8JsonWriter.WritePropertyName("scene");
			if (s.Scene == null)
			{
				utf8JsonWriter.WriteNullValue();
			}
			else
			{
				JsonSerializer.Serialize(utf8JsonWriter, s.Scene, HelperJsonContext.Default.RgbSceneDto);
			}
			utf8JsonWriter.WriteBoolean("configured", s.Configured);
			utf8JsonWriter.WriteBoolean("ram_consent", s.RamConsent);
			utf8JsonWriter.WriteBoolean("ram_tripped", s.RamTripped);
			utf8JsonWriter.WriteBoolean("kingmax_control_consent", s.KingmaxControlConsent);
			utf8JsonWriter.WriteString("ram_route", "direct");
			utf8JsonWriter.WriteEndObject();
		}
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}

	public static bool TryParseState(string text, DateTime utcNow, out RgbStoredState state, out string reason)
	{
		state = Empty;
		reason = "";
		JsonDocument jsonDocument;
		try
		{
			jsonDocument = JsonDocument.Parse(text, new JsonDocumentOptions
			{
				MaxDepth = 16
			});
		}
		catch (JsonException)
		{
			reason = "not_json";
			return false;
		}
		using (jsonDocument)
		{
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.ValueKind != JsonValueKind.Object)
			{
				reason = "not_object";
				return false;
			}
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			foreach (JsonProperty item in rootElement.EnumerateObject())
			{
				if (Array.IndexOf(Keys, item.Name) < 0)
				{
					reason = "bad_key";
					return false;
				}
				if (!hashSet.Add(item.Name))
				{
					reason = "dup_key";
					return false;
				}
			}
			for (int i = 0; i < 4; i++)
			{
				if (!hashSet.Contains(Keys[i]))
				{
					reason = "missing_key";
					return false;
				}
			}
			bool value = false;
			if (hashSet.Contains("ram_tripped") && !TryBool(rootElement.GetProperty("ram_tripped"), out value))
			{
				reason = "bad_type";
				return false;
			}
			bool value2 = false;
			if (hashSet.Contains("kingmax_control_consent") && !TryBool(rootElement.GetProperty("kingmax_control_consent"), out value2))
			{
				reason = "bad_type";
				return false;
			}
			string ramRoute = "direct";
			if (hashSet.Contains("ram_route"))
			{
				JsonElement property = rootElement.GetProperty("ram_route");
				if (property.ValueKind != JsonValueKind.String || !RgbRamRoute.Valid(property.GetString()))
				{
					reason = "bad_route";
					return false;
				}
				ramRoute = "direct";
			}
			JsonElement property2 = rootElement.GetProperty("v");
			if (property2.ValueKind != JsonValueKind.Number || !property2.TryGetInt32(out var value3))
			{
				reason = "bad_type";
				return false;
			}
			if (value3 != 1)
			{
				reason = "version";
				return false;
			}
			if (!TryBool(rootElement.GetProperty("configured"), out var value4) || !TryBool(rootElement.GetProperty("ram_consent"), out var value5))
			{
				reason = "bad_type";
				return false;
			}
			RgbSceneDto rgbSceneDto = null;
			JsonElement property3 = rootElement.GetProperty("scene");
			if (property3.ValueKind == JsonValueKind.Object)
			{
				try
				{
					rgbSceneDto = property3.Deserialize(HelperJsonContext.Default.RgbSceneDto);
				}
				catch (Exception)
				{
					reason = "scene_json";
					return false;
				}
				if (!RgbSceneValidator.TryParse(rgbSceneDto, utcNow, out RgbScene scene, out string reason2))
				{
					reason = reason2;
					return false;
				}
				rgbSceneDto = scene.ToDto();
			}
			else if (property3.ValueKind != JsonValueKind.Null)
			{
				reason = "bad_type";
				return false;
			}
			if (value4 && rgbSceneDto == null)
			{
				reason = "configured_without_scene";
				return false;
			}
			state = new RgbStoredState(rgbSceneDto, value4, value5, value, value2, ramRoute);
			return true;
		}
	}

	private static bool TryBool(JsonElement e, out bool value)
	{
		value = e.ValueKind == JsonValueKind.True;
		JsonValueKind valueKind = e.ValueKind;
		if (valueKind - 5 <= JsonValueKind.Object)
		{
			return true;
		}
		return false;
	}

	private static void Ignored(string reason)
	{
		RgbLog.Once("store-ignored", "state ignored (" + reason + "), using defaults");
	}
}
