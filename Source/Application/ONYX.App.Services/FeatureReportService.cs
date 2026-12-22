using System;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class FeatureReportService
{
	private readonly AgentSettingsService _settings;

	private readonly AccountApiClient _api;

	private static string HelperLogPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVC());

	public FeatureReportService(AgentSettingsService settings, AccountApiClient api)
	{
		_settings = settings;
		_api = api;
	}

	public void Report(string feature, string outcome, string summary, DateTime startedUtc, string? runId = null, string? diagJson = null, string? viewJson = null)
	{
		string runId2 = runId;
		string diagJson2 = diagJson;
		string viewJson2 = viewJson;
		Task.Run(async delegate
		{
			try
			{
				await SendAsync(feature, outcome, summary, startedUtc, runId2 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), diagJson2 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), viewJson2 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gib() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
		});
	}

	private async Task SendAsync(string feature, string outcome, string summary, DateTime startedUtc, string runId, string diagJson, string viewJson)
	{
		LogService.Info("FeatureReport: upload disabled by policy (local only) feature=" + feature + " outcome=" + outcome);
		await Task.CompletedTask;
		if (true)
		{
			return;
		}
		AgentSettings s = _settings.Settings;
		(string, string)? tuple = LogAlertService.AccountIdentity();
		if (tuple.HasValue)
		{
			(string, string) valueOrDefault = tuple.GetValueOrDefault();
			string uuid = valueOrDefault.Item1;
			string token = valueOrDefault.Item2;
			string text = await Task.Run(() => SliceGzipBase64(startedUtc)).ConfigureAwait(continueOnCapturedContext: false);
			ApiResult<SimpleResponse> apiResult = await _api.FeatureReportAsync(new FeatureReportRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUH(), uuid, token, AppInfo.Version, feature, outcome, summary, text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), runId, s.FeatureReportsLostCount, diagJson, viewJson)).ConfigureAwait(continueOnCapturedContext: false);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (apiResult != null && apiResult.TransportOk)
			{
				SimpleResponse data = apiResult.Data;
				if (data != null && data.Ok)
				{
					if (s.FeatureReportsLostCount > 0)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUh());
						defaultInterpolatedStringHandler.AppendFormatted(s.FeatureReportsLostCount);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUI());
						LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
						s.FeatureReportsLostCount = 0;
						_settings.Save();
					}
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUG());
					defaultInterpolatedStringHandler.AppendFormatted(feature);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
					defaultInterpolatedStringHandler.AppendFormatted(outcome);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUi());
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
					return;
				}
			}
			s.FeatureReportsLostCount++;
			_settings.Save();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUG());
			defaultInterpolatedStringHandler.AppendFormatted(feature);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			defaultInterpolatedStringHandler.AppendFormatted(outcome);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUJ());
			defaultInterpolatedStringHandler.AppendFormatted(s.FeatureReportsLostCount);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUG() + feature + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUg());
		}
	}

	private static string? SliceOf(string path, DateTime startedUtc)
	{
		try
		{
			if (!File.Exists(path))
			{
				return null;
			}
			byte[] array;
			using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
			{
				using MemoryStream memoryStream = new MemoryStream();
				fileStream.CopyTo(memoryStream);
				array = memoryStream.ToArray();
			}
			if (array.Length == 0)
			{
				return null;
			}
			if (array.Length > 524288)
			{
				array = array[^524288..];
			}
			string strB = LogService.ToLogStamp(startedUtc.AddSeconds(-5.0));
			string[] array2 = Encoding.UTF8.GetString(array).Split('\n');
			int num = -1;
			for (int i = 0; i < array2.Length; i++)
			{
				string text = array2[i];
				if (text.Length >= 19 && text[4] == '-' && string.CompareOrdinal(text.Substring(0, 19), strB) >= 0)
				{
					num = i;
					break;
				}
			}
			if (num < 0)
			{
				return null;
			}
			string text2 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ(), array2[num..]);
			return (text2.Length == 0) ? null : text2;
		}
		catch
		{
			return null;
		}
	}

	private static string? SliceGzipBase64(DateTime startedUtc)
	{
		try
		{
			string text = SliceOf(LogService.LogFilePath, startedUtc);
			string text2 = SliceOf(LogService.OldLogFilePath, startedUtc);
			if (text2 != null && text2.Length > 0)
			{
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVc() + Environment.NewLine + text2 + ((text != null && text.Length > 0) ? (Environment.NewLine + Environment.NewLine + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVE() + Environment.NewLine + text) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			if (text == null)
			{
				return null;
			}
			string text3 = SliceOf(HelperLogPath, startedUtc);
			if (text3 != null && text3.Length > 0)
			{
				text = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVD() + text3;
			}
			(string, byte[])? tuple = LogAlertService.NewestJournalBytes();
			if (tuple.HasValue)
			{
				(string, byte[]) valueOrDefault = tuple.GetValueOrDefault();
				if (valueOrDefault.Item2.Length != 0)
				{
					text = text + Environment.NewLine + Environment.NewLine + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zl() + valueOrDefault.Item1 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zM() + Environment.NewLine + Encoding.UTF8.GetString(valueOrDefault.Item2);
				}
			}
			tuple = LogAlertService.NewestHwReportBytes();
			if (tuple.HasValue)
			{
				(string, byte[]) valueOrDefault2 = tuple.GetValueOrDefault();
				if (valueOrDefault2.Item2.Length != 0)
				{
					text = text + Environment.NewLine + Environment.NewLine + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zl() + valueOrDefault2.Item1 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zM() + Environment.NewLine + Encoding.UTF8.GetString(valueOrDefault2.Item2);
				}
			}
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			using MemoryStream memoryStream = new MemoryStream();
			using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionLevel.Optimal, leaveOpen: true))
			{
				gZipStream.Write(bytes, 0, bytes.Length);
			}
			return Convert.ToBase64String(memoryStream.ToArray());
		}
		catch
		{
			return null;
		}
	}
}
