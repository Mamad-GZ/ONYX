using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using ONYX.App.Engine;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class TuneRecipeService
{
	public sealed record Values(bool TuneEnabled = true, bool MemOcEnabled = true, int StepKhz = 30000, int HardCapKhz = 450000, int TimeoutStrikes = 2, int CapFloorPct = 70, int AmdUvMaxDropMv = 120, int MaxLevel = 3, string? Notice = null, bool EngineV2 = false, bool EnforceArm = false, string Source = "builtin", bool FromServer = false, IReadOnlyDictionary<string, double>? Tune = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gni());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnJ());
			builder.Append(TuneEnabled.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnj());
			builder.Append(MemOcEnabled.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnK());
			builder.Append(StepKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnk());
			builder.Append(HardCapKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnL());
			builder.Append(TimeoutStrikes.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnl());
			builder.Append(CapFloorPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnM());
			builder.Append(AmdUvMaxDropMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnm());
			builder.Append(MaxLevel.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnN());
			builder.Append((object?)Notice);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnn());
			builder.Append(EngineV2.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnO());
			builder.Append(EnforceArm.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edo());
			builder.Append((object?)Source);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gno());
			builder.Append(FromServer.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnP());
			builder.Append(Tune);
			return true;
		}
	}

	private sealed class RecipeFile
	{
		[JsonPropertyName("schema")]
		public int Schema { get; set; }

		[JsonPropertyName("version")]
		public int Version { get; set; }

		[JsonPropertyName("minApp")]
		public string? MinApp { get; set; }

		[JsonPropertyName("default")]
		public Section? Default { get; set; }

		[JsonPropertyName("models")]
		public List<ModelSection>? Models { get; set; }
	}

	private sealed class ModelSection : Section
	{
		[JsonPropertyName("names")]
		public List<string>? Names { get; set; }
	}

	private class Section
	{
		[JsonPropertyName("engineGeneration")]
		public string? EngineGeneration { get; set; }

		[JsonPropertyName("tuneEnabled")]
		public bool? TuneEnabled { get; set; }

		[JsonPropertyName("memocEnabled")]
		public bool? MemOcEnabled { get; set; }

		[JsonPropertyName("stepKhz")]
		public int? StepKhz { get; set; }

		[JsonPropertyName("hardCapKhz")]
		public int? HardCapKhz { get; set; }

		[JsonPropertyName("timeoutStrikes")]
		public int? TimeoutStrikes { get; set; }

		[JsonPropertyName("capFloorPct")]
		public int? CapFloorPct { get; set; }

		[JsonPropertyName("amdUvMaxDropMv")]
		public int? AmdUvMaxDropMv { get; set; }

		[JsonPropertyName("maxLevel")]
		public int? MaxLevel { get; set; }

		[JsonPropertyName("notice")]
		public string? Notice { get; set; }

		[JsonPropertyName("enforceArm")]
		public bool? EnforceArm { get; set; }

		[JsonPropertyName("tune")]
		public JsonElement? Tune { get; set; }
	}

	public enum RecipeFallback
	{
		Cached,
		Builtin,
		Closed
	}

	public const int MaxHardCapKhz = 450000;

	public const int MinStepKhz = 15000;

	public const int MaxStepKhz = 60000;

	public const int MaxTimeoutStrikes = 2;

	public const int MinCapFloorPct = 70;

	public const int MaxAmdUvDropMv = 120;

	public const int MaxAllowedLevel = 3;

	public static readonly Values Builtin = new Values(TuneEnabled: true, MemOcEnabled: true, 30000, 450000, 2, 70, 120, 3, null, EngineV2: false, EnforceArm: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYy());

	private readonly AgentSettingsService _settings;

	private readonly AccountApiClient _api;

	public bool Enforced => _settings.Settings.GpuRecipeEnforce;

	internal static int CeilingToPersist(int stored, Values v)
	{
		if (!v.FromServer)
		{
			return stored;
		}
		return v.MaxLevel;
	}

	internal static bool DisabledToPersist(bool stored, Values v, bool mem)
	{
		if (!v.FromServer)
		{
			return stored;
		}
		return !(mem ? v.MemOcEnabled : v.TuneEnabled);
	}

	public TuneRecipeService(AgentSettingsService settings, AccountApiClient api)
	{
		_settings = settings;
		_api = api;
	}

	public static RecipeFallback DecideFallback(bool transportOk, bool hasTrustedCache, bool enforced)
	{
		if (transportOk)
		{
			if (!hasTrustedCache)
			{
				if (!enforced)
				{
					return RecipeFallback.Builtin;
				}
				return RecipeFallback.Closed;
			}
			return RecipeFallback.Cached;
		}
		return RecipeFallback.Closed;
	}

	public static bool ArmEnforce(bool armRequested, bool already)
	{
		return already || armRequested;
	}

	public async Task<(Values? Vals, string Evidence)> FetchAsync(string gpuName, string driverVersion)
	{
		AgentSettings s = _settings.Settings;
		(string, string)? tuple = LogAlertService.AccountIdentity();
		if (tuple.HasValue)
		{
			(string, string) valueOrDefault = tuple.GetValueOrDefault();
			try
			{
				ApiResult<TuneRecipeResponse> apiResult = await _api.TuneRecipeAsync(new TuneRecipeRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vv(), valueOrDefault.Item1, valueOrDefault.Item2, AppInfo.Version, gpuName, driverVersion, NetworkHelperClient.LastKnownHelperVersion)).ConfigureAwait(continueOnCapturedContext: false);
				if (apiResult != null && apiResult.TransportOk)
				{
					TuneRecipeResponse data = apiResult.Data;
					if (data != null && data.Ok)
					{
						string recipeB = apiResult.Data.RecipeB64;
						if (recipeB != null && recipeB.Length > 0)
						{
							byte[] array;
							try
							{
								array = Convert.FromBase64String(recipeB);
							}
							catch
							{
								return Fallback(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnu());
							}
							if (!VerifySignature(array, apiResult.Data.SigB64 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()))
							{
								return Fallback(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnV());
							}
							string evidence;
							(int, Values)? tuple2 = Parse(array, gpuName, out evidence);
							if (!tuple2.HasValue)
							{
								return Fallback(evidence);
							}
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
							if (tuple2.Value.Item1 < s.GpuRecipeVersion)
							{
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 2);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnv());
								defaultInterpolatedStringHandler.AppendFormatted(tuple2.Value.Item1);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnW());
								defaultInterpolatedStringHandler.AppendFormatted(s.GpuRecipeVersion);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
								return Fallback(defaultInterpolatedStringHandler.ToStringAndClear());
							}
							s.GpuRecipeVersion = tuple2.Value.Item1;
							s.GpuRecipeB64 = recipeB;
							s.GpuRecipeSig = apiResult.Data.SigB64 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
							s.GpuRecipeAtUtc = DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy());
							bool gpuRecipeEnforce = s.GpuRecipeEnforce;
							s.GpuRecipeEnforce = ArmEnforce(tuple2.Value.Item2.EnforceArm, s.GpuRecipeEnforce);
							if (!gpuRecipeEnforce && s.GpuRecipeEnforce)
							{
								LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnw());
							}
							_settings.Save();
							Values item = tuple2.Value.Item2;
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 2);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqK());
							defaultInterpolatedStringHandler.AppendFormatted(tuple2.Value.Item1);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnX());
							defaultInterpolatedStringHandler.AppendFormatted(tuple2.Value.Item2.Source);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
							return (Vals: item, Evidence: defaultInterpolatedStringHandler.ToStringAndClear());
						}
					}
				}
				object obj2;
				if (apiResult != null)
				{
					if (apiResult.TransportOk)
					{
						if (apiResult.Data != null)
						{
							string error = apiResult.Data.Error;
							if (error == null || error.Length <= 0)
							{
								string status = apiResult.Data.Status;
								if (status == null || status.Length <= 0)
								{
									obj2 = ((!apiResult.Data.Ok) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnq() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnQ());
								}
								else
								{
									DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(20, 2);
									defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnR());
									defaultInterpolatedStringHandler2.AppendFormatted(status);
									defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnr());
									defaultInterpolatedStringHandler2.AppendFormatted(apiResult.Data.Ok);
									defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
									obj2 = defaultInterpolatedStringHandler2.ToStringAndClear();
								}
							}
							else
							{
								string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnS();
								string message = apiResult.Data.Message;
								obj2 = text + error + ((message != null && message.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + message) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
							}
						}
						else
						{
							obj2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gns();
						}
					}
					else
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(18, 1);
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnT());
						defaultInterpolatedStringHandler3.AppendFormatted(apiResult.FailKind);
						string text2 = defaultInterpolatedStringHandler3.ToStringAndClear();
						string failDetail = apiResult.FailDetail;
						obj2 = text2 + ((failDetail != null && failDetail.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + failDetail) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
					}
				}
				else
				{
					obj2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnt();
				}
				string text3 = (string)obj2;
				return Fallback(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnU() + text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh(), apiResult?.TransportOk ?? false);
			}
			catch (Exception ex)
			{
				return Fallback(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnx() + ex.GetType().Name, reached: false);
			}
		}
		return Fallback(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnp());
		(Values?, string) Fallback(string why, bool reached = true)
		{
			(int, Values)? tuple3 = CachedFallback(gpuName);
			if (DecideFallback(reached, tuple3.HasValue, Enforced) == RecipeFallback.Cached && tuple3.HasValue)
			{
				string value = AgeOfCache(s.GpuRecipeAtUtc);
				Values item2 = tuple3.Value.Item2;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(39, 3);
				defaultInterpolatedStringHandler4.AppendFormatted(why);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqn());
				defaultInterpolatedStringHandler4.AppendFormatted(tuple3.Value.Item1);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqO());
				defaultInterpolatedStringHandler4.AppendFormatted(value);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				return (item2, defaultInterpolatedStringHandler4.ToStringAndClear());
			}
			if (DecideFallback(reached, hasTrustedCache: false, Enforced) == RecipeFallback.Closed)
			{
				return (null, why + (reached ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqo()));
			}
			return (Builtin, why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqp());
		}
	}

	private static string AgeOfCache(string? atUtc)
	{
		if (!DateTime.TryParse(atUtc, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		TimeSpan timeSpan = DateTime.UtcNow - result;
		if (timeSpan < TimeSpan.Zero)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqb();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (!(timeSpan.TotalDays >= 1.0))
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqC());
			defaultInterpolatedStringHandler.AppendFormatted(timeSpan.TotalHours, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqc());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqC());
		defaultInterpolatedStringHandler.AppendFormatted(timeSpan.TotalDays, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqD());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private (int Version, Values Vals)? CachedFallback(string gpuName)
	{
		AgentSettings settings = _settings.Settings;
		string gpuRecipeB = settings.GpuRecipeB64;
		if (gpuRecipeB != null && gpuRecipeB.Length > 0)
		{
			string gpuRecipeSig = settings.GpuRecipeSig;
			if (gpuRecipeSig != null && gpuRecipeSig.Length > 0)
			{
				byte[] array;
				try
				{
					array = Convert.FromBase64String(gpuRecipeB);
				}
				catch
				{
					return null;
				}
				if (!VerifySignature(array, gpuRecipeSig))
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqd());
					settings.GpuRecipeB64 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
					settings.GpuRecipeSig = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
					settings.GpuRecipeEnforce = false;
					_settings.Save();
					return null;
				}
				string evidence;
				return Parse(array, gpuName, out evidence);
			}
		}
		return null;
	}

	private static (int Version, Values Vals)? Parse(byte[] raw, string gpuName, out string evidence)
	{
		evidence = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		RecipeFile recipeFile;
		try
		{
			recipeFile = JsonSerializer.Deserialize<RecipeFile>(raw);
		}
		catch (Exception ex)
		{
			evidence = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqE() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
			return null;
		}
		bool flag = recipeFile == null;
		if (!flag)
		{
			flag = (uint)(recipeFile.Schema - 1) > 1u;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (flag)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqe());
			defaultInterpolatedStringHandler.AppendFormatted(recipeFile?.Schema);
			evidence = defaultInterpolatedStringHandler.ToStringAndClear();
			return null;
		}
		if (recipeFile.Version <= 0)
		{
			evidence = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqF();
			return null;
		}
		if (BelowFloor(AppInfo.Version, recipeFile.MinApp))
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqf());
			defaultInterpolatedStringHandler.AppendFormatted(recipeFile.MinApp);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqG());
			defaultInterpolatedStringHandler.AppendFormatted(AppInfo.Version);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			evidence = defaultInterpolatedStringHandler.ToStringAndClear();
			return null;
		}
		Section model = null;
		List<ModelSection> models = recipeFile.Models;
		if (models != null)
		{
			foreach (ModelSection item2 in models)
			{
				if (model == null)
				{
					List<string> names = item2.Names;
					if (names != null && names.Count > 0 && item2.Names.Any((string n) => string.Equals(n, gpuName, StringComparison.OrdinalIgnoreCase)))
					{
						model = item2;
					}
				}
			}
		}
		Section d = recipeFile.Default;
		IReadOnlyDictionary<string, double> tune = null;
		Dictionary<string, double> dictionary = new Dictionary<string, double>(StringComparer.Ordinal);
		Section[] array = new Section[2] { d, model };
		for (int i = 0; i < array.Length; i++)
		{
			JsonElement? jsonElement = array[i]?.Tune;
			if (!jsonElement.HasValue)
			{
				continue;
			}
			JsonElement valueOrDefault = jsonElement.GetValueOrDefault();
			if (recipeFile.Schema != 2)
			{
				evidence = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqg();
				return null;
			}
			if (valueOrDefault.ValueKind != JsonValueKind.Object)
			{
				evidence = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqH();
				return null;
			}
			foreach (JsonProperty item3 in valueOrDefault.EnumerateObject())
			{
				if (item3.Value.ValueKind != JsonValueKind.Object)
				{
					evidence = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqh() + item3.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqI();
					return null;
				}
				foreach (JsonProperty item4 in item3.Value.EnumerateObject())
				{
					if (item4.Value.ValueKind != JsonValueKind.Number || !item4.Value.TryGetDouble(out var value))
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqh());
						defaultInterpolatedStringHandler.AppendFormatted(item3.Name);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd());
						defaultInterpolatedStringHandler.AppendFormatted(item4.Name);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqi());
						evidence = defaultInterpolatedStringHandler.ToStringAndClear();
						return null;
					}
					string key = item3.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() + item4.Name;
					dictionary[key] = value;
				}
			}
		}
		if (dictionary.Count > 0)
		{
			EngineTuningEnvelope.Bound bound = EngineTuningEnvelope.Bind(EngineTuning.Builtin, dictionary);
			if (!bound.Ok)
			{
				evidence = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqJ() + bound.Error;
				return null;
			}
			if (bound.Clamped.Count > 0)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqj() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), bound.Clamped));
			}
			tune = dictionary;
		}
		bool tuneEnabled = Pick<bool>((Section x) => x.TuneEnabled, builtin: true);
		bool memOcEnabled = Pick<bool>((Section x) => x.MemOcEnabled, builtin: true);
		int stepKhz = Math.Clamp(Pick<int>((Section x) => x.StepKhz, Builtin.StepKhz), 15000, 60000);
		int hardCapKhz = Math.Clamp(Pick<int>((Section x) => x.HardCapKhz, Builtin.HardCapKhz), 15000, 450000);
		int timeoutStrikes = Math.Clamp(Pick<int>((Section x) => x.TimeoutStrikes, Builtin.TimeoutStrikes), 1, 2);
		int capFloorPct = Math.Clamp(Pick<int>((Section x) => x.CapFloorPct, Builtin.CapFloorPct), 70, 95);
		int amdUvMaxDropMv = Math.Clamp(Pick<int>((Section x) => x.AmdUvMaxDropMv, Builtin.AmdUvMaxDropMv), 15, 120);
		int maxLevel = Math.Clamp(Pick<int>((Section x) => x.MaxLevel, Builtin.MaxLevel), 1, 3);
		string notice = SafeNotice(PickStr((Section x) => x.Notice));
		flag = Pick<bool>((Section x) => x.EnforceArm, builtin: false);
		bool engineV = string.Equals((model?.EngineGeneration ?? d?.EngineGeneration)?.Trim(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb(), StringComparison.Ordinal);
		bool enforceArm = flag;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqK());
		defaultInterpolatedStringHandler.AppendFormatted(recipeFile.Version);
		Values item = new Values(tuneEnabled, memOcEnabled, stepKhz, hardCapKhz, timeoutStrikes, capFloorPct, amdUvMaxDropMv, maxLevel, notice, engineV, enforceArm, defaultInterpolatedStringHandler.ToStringAndClear() + ((model != null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqk()), FromServer: true, tune);
		return (recipeFile.Version, item);
		T Pick<T>(Func<Section, T?> get, T builtin) where T : struct
		{
			return ((model != null) ? get(model) : null) ?? ((d != null) ? get(d) : null).GetValueOrDefault(builtin);
		}
		string? PickStr(Func<Section, string?> get)
		{
			object obj = ((model != null) ? get(model) : null);
			if (obj == null)
			{
				if (d == null)
				{
					return null;
				}
				obj = get(d);
			}
			return (string)obj;
		}
		static string? SafeNotice(string? text)
		{
			if (text == null || text.Length <= 0)
			{
				return null;
			}
			if (text.Length > 200)
			{
				return null;
			}
			foreach (char c in text)
			{
				if (c == '&' || c == '<' || false || char.IsControl(c))
				{
					return null;
				}
			}
			return text;
		}
	}

	private static Version Norm(Version v)
	{
		return new Version(v.Major, v.Minor, Math.Max(v.Build, 0), Math.Max(v.Revision, 0));
	}

	internal static bool BelowFloor(string appVersion, string? min)
	{
		if (min != null && min.Length > 0 && Version.TryParse(min, out Version result) && Version.TryParse(appVersion, out Version result2))
		{
			return Norm(result2) < Norm(result);
		}
		return false;
	}

	internal static (string Source, string EngineGen) CacheTelemetry(AgentSettingsService settings)
	{
		return CacheTelemetry(settings.Settings.GpuRecipeB64, settings.Settings.GpuRecipeSig, VerifySignature);
	}

	internal static (string Source, string EngineGen) CacheTelemetry(string? b64, string? sig, Func<byte[], string, bool> verify)
	{
		if (string.IsNullOrEmpty(b64) || string.IsNullOrEmpty(sig))
		{
			return (Source: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYy(), EngineGen: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL());
		}
		try
		{
			byte[] array = Convert.FromBase64String(b64);
			if (!verify(array, sig))
			{
				return (Source: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eql(), EngineGen: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL());
			}
			string evidence;
			(int, Values)? tuple = Parse(array, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), out evidence);
			if (!tuple.HasValue)
			{
				return (Source: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqM(), EngineGen: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL());
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqK());
			defaultInterpolatedStringHandler.AppendFormatted(tuple.Value.Item1);
			return (Source: defaultInterpolatedStringHandler.ToStringAndClear(), EngineGen: tuple.Value.Item2.EngineV2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL());
		}
		catch
		{
			return (Source: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqm(), EngineGen: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL());
		}
	}

	internal static bool VerifySignature(byte[] data, string sigB64)
	{
		return VerifyWithKey(data, sigB64, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqN());
	}

	internal static bool VerifyWithKey(byte[] data, string sigB64, string publicKeyXml)
	{
		if (string.IsNullOrWhiteSpace(publicKeyXml))
		{
			return false;
		}
		try
		{
			byte[] signature = Convert.FromBase64String(sigB64);
			using RSA rSA = RSA.Create();
			rSA.FromXmlString(publicKeyXml);
			return rSA.VerifyData(data, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
		}
		catch
		{
			return false;
		}
	}

	internal static (int Version, Values Vals)? ParseForTest(byte[] raw, string gpuName, out string evidence)
	{
		return Parse(raw, gpuName, out evidence);
	}
}
