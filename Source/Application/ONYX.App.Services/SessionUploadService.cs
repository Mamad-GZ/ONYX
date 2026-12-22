using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class SessionUploadService
{
	private const int BatchSize = 200;

	private static readonly TimeSpan MinGap = TimeSpan.FromMinutes(2.0);

	private readonly AgentSettingsService _settings;

	private readonly AccountApiClient _api;

	private readonly PerfHistoryService _history;

	private DateTime _lastAttemptUtc = DateTime.MinValue;

	private string _lastNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private int _busy;

	private void Note(string key, string detail)
	{
		if (!(_lastNote == key))
		{
			_lastNote = key;
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMo() + key + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + detail);
		}
	}

	public SessionUploadService(AgentSettingsService settings, AccountApiClient api, PerfHistoryService history)
	{
		_settings = settings;
		_api = api;
		_history = history;
	}

	public async Task<int> FlushAsync(bool force = false, CancellationToken ct = default(CancellationToken))
	{
		if (Interlocked.Exchange(ref _busy, 1) == 1)
		{
			return 0;
		}
		try
		{
			if (!force && DateTime.UtcNow - _lastAttemptUtc < MinGap)
			{
				return 0;
			}
			AgentSettings s = _settings.Settings;
			(string, string)? tuple = LogAlertService.AccountIdentity();
			if (tuple.HasValue)
			{
				(string, string) valueOrDefault = tuple.GetValueOrDefault();
				string uuid = valueOrDefault.Item1;
				string token = valueOrDefault.Item2;
				_lastAttemptUtc = DateTime.UtcNow;
				int delivered = 0;
				while (!ct.IsCancellationRequested)
				{
					List<PerfSessionDto> pending = _history.PendingUpload(200);
					if (pending.Count == 0)
					{
						Note(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmJ());
						break;
					}
					string origin = (s.SessionBackfillDone ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oe() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aay());
					ApiResult<SessionReportResponse> apiResult = await _api.SessionReportAsync(new SessionReportRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaw(), uuid, token, AppInfo.Version, origin, pending.Select(ToWire).ToList())).ConfigureAwait(continueOnCapturedContext: false);
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
					if (apiResult != null && apiResult.TransportOk)
					{
						SessionReportResponse data = apiResult.Data;
						if (data != null && data.Ok)
						{
							int num = _history.MarkUploaded(pending);
							delivered += pending.Count;
							_lastNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coZ();
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 6);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMo());
							defaultInterpolatedStringHandler.AppendFormatted(pending.Count);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gmk());
							defaultInterpolatedStringHandler.AppendFormatted(origin);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmL());
							defaultInterpolatedStringHandler.AppendFormatted(apiResult.Data.Accepted);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gml());
							defaultInterpolatedStringHandler.AppendFormatted(apiResult.Data.Duplicates);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drA());
							defaultInterpolatedStringHandler.AppendFormatted(apiResult.Data.Rejected);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmM());
							defaultInterpolatedStringHandler.AppendFormatted(num);
							LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
							if (num == 0 || pending.Count < 200)
							{
								break;
							}
							continue;
						}
					}
					SessionUploadService sessionUploadService = this;
					string key = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gmj();
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
					defaultInterpolatedStringHandler.AppendFormatted(pending.Count);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmK());
					defaultInterpolatedStringHandler.AppendFormatted(apiResult?.FailKind.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmH());
					sessionUploadService.Note(key, defaultInterpolatedStringHandler.ToStringAndClear());
					break;
				}
				if (!s.SessionBackfillDone && !_history.HasPendingUpload())
				{
					s.SessionBackfillDone = true;
					_settings.Save();
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gmm());
				}
				return delivered;
			}
			Note(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gmi());
			return 0;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmN() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return 0;
		}
		finally
		{
			Interlocked.Exchange(ref _busy, 0);
		}
	}

	public async Task<SessionSummaryResponse?> SummaryAsync(string sinceUtc, CancellationToken ct = default(CancellationToken))
	{
		try
		{
			(string, string)? tuple = LogAlertService.AccountIdentity();
			object obj;
			if (tuple.HasValue)
			{
				(string, string) valueOrDefault = tuple.GetValueOrDefault();
				string item = valueOrDefault.Item1;
				string item2 = valueOrDefault.Item2;
				ApiResult<SessionSummaryResponse> apiResult = await _api.SessionSummaryAsync(new SessionSummaryRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gmo(), item, item2, AppInfo.Version, sinceUtc ?? string.Empty)).ConfigureAwait(continueOnCapturedContext: false);
				if (apiResult != null && apiResult.TransportOk)
				{
					SessionSummaryResponse data = apiResult.Data;
					if (data != null && data.Ok)
					{
						obj = apiResult.Data;
						goto IL_0107;
					}
				}
				obj = null;
				goto IL_0107;
			}
			return null;
			IL_0107:
			return (SessionSummaryResponse)obj;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmP() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return null;
		}
	}

	public async Task<SessionListResponse?> ListAsync(string sinceUtc, CancellationToken ct = default(CancellationToken))
	{
		try
		{
			(string, string)? tuple = LogAlertService.AccountIdentity();
			object obj;
			if (tuple.HasValue)
			{
				(string, string) valueOrDefault = tuple.GetValueOrDefault();
				string item = valueOrDefault.Item1;
				string item2 = valueOrDefault.Item2;
				ApiResult<SessionListResponse> apiResult = await _api.SessionListAsync(new SessionListRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gmn(), item, item2, AppInfo.Version, sinceUtc ?? string.Empty)).ConfigureAwait(continueOnCapturedContext: false);
				if (apiResult != null && apiResult.TransportOk)
				{
					SessionListResponse data = apiResult.Data;
					if (data != null && data.Ok)
					{
						obj = apiResult.Data;
						goto IL_0107;
					}
				}
				obj = null;
				goto IL_0107;
			}
			return null;
			IL_0107:
			return (SessionListResponse)obj;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmO() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return null;
		}
	}

	public async Task<bool> DeleteGameAsync(string game, bool allDevices, string deviceId = "", CancellationToken ct = default(CancellationToken))
	{
		try
		{
			if (string.IsNullOrWhiteSpace(game))
			{
				return false;
			}
			(string, string)? tuple = LogAlertService.AccountIdentity();
			if (tuple.HasValue)
			{
				(string, string) valueOrDefault = tuple.GetValueOrDefault();
				string item = valueOrDefault.Item1;
				string item2 = valueOrDefault.Item2;
				ApiResult<SessionDeleteResponse> apiResult = await _api.SessionDeleteAsync(new SessionDeleteRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gme(), item, item2, AppInfo.Version, game, allDevices ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEn() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lB(), allDevices ? string.Empty : (deviceId ?? string.Empty))).ConfigureAwait(continueOnCapturedContext: false);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
				if (apiResult != null && apiResult.TransportOk)
				{
					SessionDeleteResponse data = apiResult.Data;
					if (data != null && data.Ok)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 3);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmF());
						defaultInterpolatedStringHandler.AppendFormatted(game);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gmf());
						defaultInterpolatedStringHandler.AppendFormatted(allDevices ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEn() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lB());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmG());
						defaultInterpolatedStringHandler.AppendFormatted(apiResult.Data.Deleted);
						LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
						return true;
					}
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmF());
				defaultInterpolatedStringHandler.AppendFormatted(game);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gmg());
				defaultInterpolatedStringHandler.AppendFormatted(apiResult?.FailKind.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmH());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				return false;
			}
			return false;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gmh() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return false;
		}
	}

	private static SessionWireDto ToWire(PerfSessionDto s)
	{
		return new SessionWireDto
		{
			Game = s.GameName,
			StartedAt = s.StartedAt,
			DurationSeconds = s.DurationSeconds,
			AvgFps = s.AvgFps,
			Low1Fps = s.Low1Fps,
			Low01Fps = s.Low01Fps,
			AvgFrameMs = s.AvgFrameMs,
			P99FrameMs = s.P99FrameMs,
			StutterCount = s.StutterCount,
			GamingMode = s.GamingMode
		};
	}
}
