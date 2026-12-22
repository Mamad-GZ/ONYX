using System;
using System.Collections.Generic;
using System.Threading;

namespace ONYX.Rgb;

public sealed class HydroShift2LcdService
{
	public const string Family = "hydroshift2";

	public const int MaxJpegBytes = 153600;

	public const int PlaybackLeaseMs = 30000;

	private readonly Func<RgbLcdDto> _inventory;

	private readonly Func<string, byte[], CancellationToken, HydroShift2Result> _upload;

	private readonly Func<string, byte[], CancellationToken, Action, HydroShift2Result>? _play;

	private readonly Func<string, int, CancellationToken, HydroShift2Result>? _power;

	private int _backlight = -1;

	private readonly Func<HydroShift2Result> _restore;

	private readonly Action<Action> _run;

	private readonly Func<long> _now;

	private readonly object _gate = new object();

	private RgbLcdDto _snap = new RgbLcdDto
	{
		State = "unknown",
		Family = "hydroshift2"
	};

	private RgbLcdJobDto? _job;

	private byte[]? _stage;

	private string? _selector;

	private int _length;

	private int _sequence;

	private int _jobId;

	private long _controlEpoch = 1L;

	private readonly string _controlInstance = Guid.NewGuid().ToString("N");

	private long _stageAt;

	private long _scannedAt = -4611686018427387904L;

	private bool _refreshing;

	private CancellationTokenSource? _cancel;

	private string? _type;

	private bool _streaming;

	private long _leaseAt;

	private Timer? _watchdog;

	public bool OwnsRequest
	{
		get
		{
			lock (_gate)
			{
				Expire();
				int result;
				if (_stage == null && _cancel == null)
				{
					RgbLcdJobDto? job = _job;
					if (job == null || !job.Running)
					{
						result = (_snap.PendingRecovery ? 1 : 0);
						goto IL_0049;
					}
				}
				result = 1;
				goto IL_0049;
				IL_0049:
				return (byte)result != 0;
			}
		}
	}

	public HydroShift2LcdService(Func<RgbLcdDto> inventory, Func<string, byte[], CancellationToken, HydroShift2Result> upload, Func<HydroShift2Result> restore, Action<Action> run, Func<long> now, Func<string, byte[], CancellationToken, Action, HydroShift2Result>? play = null, Func<string, int, CancellationToken, HydroShift2Result>? power = null)
	{
		_inventory = inventory;
		_upload = upload;
		_restore = restore;
		_run = run;
		_now = now;
		_play = play;
		_power = power;
	}

	public void CheckPlaybackLease()
	{
		lock (_gate)
		{
			if (_streaming && _now() - _leaseAt >= 30000)
			{
				StopPlayback();
			}
		}
	}

	public bool Handle(RgbLcdRequestDto? request, out RgbLcdDto dto, out string? error)
	{
		bool flag;
		lock (_gate)
		{
			Expire();
			error = null;
			switch (request?.Act)
			{
			case "begin":
			case "part":
			case "commit":
			case "stop":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag && request.ExpectedControlInstance != null && request.ExpectedControlInstance != _controlInstance)
			{
				dto = Snapshot();
				error = "cancelled";
				flag = false;
			}
			else
			{
				bool flag2;
				switch (request?.Act)
				{
				case "begin":
				case "part":
				case "commit":
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				if (flag2 && (request.ExpectedControlEpoch.HasValue || request.ExpectedControlInstance != null) && (request.ExpectedControlEpoch != _controlEpoch || request.ExpectedControlInstance != _controlInstance))
				{
					dto = Snapshot();
					error = "cancelled";
					flag = false;
				}
				else if (request?.Act == "stop" && request.ExpectedControlEpoch.HasValue && request.ExpectedControlEpoch != _controlEpoch)
				{
					dto = Snapshot();
					error = "cancelled";
					flag = false;
				}
				else
				{
					switch (request?.Act)
					{
					case "begin":
					case "part":
					case "commit":
					case "stop":
						flag2 = true;
						break;
					default:
						flag2 = false;
						break;
					}
					if (flag2 && request.ExpectedTarget != null && request.ExpectedTarget != (_selector ?? _snap.TargetKey))
					{
						dto = Snapshot();
						error = "device_changed";
						flag = false;
					}
					else
					{
						switch (request?.Act)
						{
						case "info":
						{
							if (_refreshing || _stage != null || _cancel != null)
							{
								break;
							}
							RgbLcdJobDto? job2 = _job;
							if ((job2 != null && job2.Running) || _now() - _scannedAt < 5000)
							{
								break;
							}
							_refreshing = true;
							int refreshJobId = _jobId;
							try
							{
								_run(() =>
								{
									try
									{
										RgbLcdDto scan = _inventory();
										lock (_gate)
										{
											if (CanApplyInventory(refreshJobId))
											{
												ApplyInventory(scan);
											}
										}
									}
									catch
									{
										lock (_gate)
										{
											if (CanApplyInventory(refreshJobId))
											{
												_snap.State = "error";
												_snap.Why = "inventory_failed";
											}
										}
									}
									finally
									{
										lock (_gate)
										{
											_refreshing = false;
										}
									}
								});
							}
							catch
							{
								_refreshing = false;
								error = "worker_start_failed";
							}
							break;
						}
						case "begin":
							if (_cancel == null)
							{
								RgbLcdJobDto? job3 = _job;
								if (job3 == null || !job3.Running)
								{
									if (_snap.PendingRecovery)
									{
										error = "service_recovery_pending";
										break;
									}
									if (!request.TemporaryServiceConsent)
									{
										error = "consent_required";
										break;
									}
									if (request.Type != "jpg" && (request.Type != "pack" || _play == null))
									{
										error = "bad_format";
										break;
									}
									if (request.Size < 32 || request.Size > ((request.Type == "pack") ? 25165824 : 153600))
									{
										error = "bad_size";
										break;
									}
									if (_snap.TargetKey == null || _snap.State != "ok")
									{
										error = _snap.Why ?? "device_not_ready";
										break;
									}
									_stage = new byte[request.Size];
									_selector = _snap.TargetKey;
									_type = request.Type;
									_length = (_sequence = 0);
									_stageAt = _now();
									break;
								}
							}
							error = "job_busy";
							break;
						case "power":
						{
							if (_power == null)
							{
								error = "not_supported";
								break;
							}
							if (!request.TemporaryServiceConsent)
							{
								error = "consent_required";
								break;
							}
							int num = request.Value;
							if ((num < 0 || num > 100) ? true : false)
							{
								error = "bad_value";
								break;
							}
							if (request.ExpectedTarget == null || request.ExpectedTarget != _snap.TargetKey)
							{
								error = "device_changed";
								break;
							}
							if (!request.ExpectedControlEpoch.HasValue || request.ExpectedControlEpoch != _controlEpoch)
							{
								error = "cancelled";
								break;
							}
							if (request.ExpectedControlInstance != _controlInstance)
							{
								error = "cancelled";
								break;
							}
							if (_stage == null && _cancel == null)
							{
								RgbLcdJobDto? job4 = _job;
								if (job4 == null || !job4.Running)
								{
									if (_snap.PendingRecovery)
									{
										error = "service_recovery_pending";
										break;
									}
									if (_snap.State != "ok" || _snap.TargetKey == null)
									{
										error = _snap.Why ?? "device_not_ready";
										break;
									}
									string target = _snap.TargetKey;
									int value = request.Value;
									Start("power", (CancellationToken token) => _power(target, value, token));
									break;
								}
							}
							error = "job_busy";
							break;
						}
						case "part":
						{
							if (_stage == null)
							{
								error = "no_stage";
								break;
							}
							if (request.Seq != _sequence)
							{
								error = "bad_seq";
								break;
							}
							byte[] data = request.Data;
							if (data != null)
							{
								int num = data.Length;
								if (num > 0 && num <= 196608 && data.Length <= _stage.Length - _length)
								{
									data.CopyTo(_stage, _length);
									_length += data.Length;
									_sequence++;
									_stageAt = _now();
									break;
								}
							}
							error = "bad_size";
							break;
						}
						case "commit":
						{
							RgbLcdJobDto? job = _job;
							if (job != null && job.Running)
							{
								error = "job_busy";
								break;
							}
							if (_stage == null)
							{
								error = "no_stage";
								break;
							}
							if (_length != _stage.Length)
							{
								error = "bad_size";
								break;
							}
							byte[] image = _stage;
							string selector = _selector;
							string type = _type;
							Drop();
							if (type == "pack" && !LianLiLcdProtocol.ParsePack(image, out List<byte[]> _, out List<int> _, out string reason))
							{
								error = reason;
								break;
							}
							Start("upload", (CancellationToken token) => (!(type == "pack")) ? _upload(selector, image, token) : _play(selector, image, token, Ready), type);
							break;
						}
						case "stop":
							_controlEpoch++;
							Drop();
							StopPlayback();
							break;
						case "keepalive":
							if (_streaming)
							{
								CancellationTokenSource? cancel = _cancel;
								if (cancel != null && !cancel.IsCancellationRequested)
								{
									_leaseAt = _now();
								}
							}
							break;
						case "restore_services":
							if (_cancel == null)
							{
								RgbLcdJobDto? job5 = _job;
								if (job5 == null || !job5.Running)
								{
									Drop();
									Start("restore_services", (CancellationToken _) => _restore());
									break;
								}
							}
							error = "job_busy";
							break;
						default:
							error = ((request?.Act == "sys") ? "system_info_unsupported" : "bad_request");
							break;
						}
						dto = Snapshot();
						flag = error == null;
					}
				}
			}
		}
		return flag;
	}

	private void StopPlayback()
	{
		if (_cancel != null && !_cancel.IsCancellationRequested)
		{
			if (_streaming)
			{
				_job = new RgbLcdJobDto
				{
					Id = ++_jobId,
					Act = "stop",
					Type = "pack",
					Running = true
				};
			}
			_cancel.Cancel();
		}
	}

	private bool CanApplyInventory(int jobId)
	{
		if (_stage == null && _cancel == null)
		{
			return _jobId == jobId;
		}
		return false;
	}

	private void ApplyInventory(RgbLcdDto scan)
	{
		if (_snap.TargetKey != scan.TargetKey)
		{
			_backlight = -1;
			_job = null;
			_jobId++;
			_controlEpoch++;
		}
		_snap = scan;
		_scannedAt = _now();
	}

	private void Ready()
	{
		lock (_gate)
		{
			if (_cancel != null && !_cancel.IsCancellationRequested && !_streaming)
			{
				_streaming = true;
				_leaseAt = _now();
				_snap.Content = "anim";
				_snap.ServiceState = "TemporarilyStopped";
				_job.Running = false;
				_job.Ok = true;
				_job.Pct = 100;
				_watchdog = new Timer((object? _) =>
				{
					CheckPlaybackLease();
				}, null, 1000, 1000);
			}
		}
	}

	private void Start(string action, Func<CancellationToken, HydroShift2Result> work, string type = "jpg")
	{
		CancellationTokenSource cancel = (_cancel = new CancellationTokenSource());
		RgbLcdJobDto rgbLcdJobDto = new RgbLcdJobDto
		{
			Id = ++_jobId,
			Act = action,
			Type = type,
			Running = true
		};
		RgbLcdJobDto rgbLcdJobDto2 = rgbLcdJobDto;
		_job = rgbLcdJobDto;
		RgbLcdJobDto job = rgbLcdJobDto2;
		try
		{
			_run(() =>
			{
				HydroShift2Result hydroShift2Result;
				try
				{
					hydroShift2Result = work(cancel.Token);
				}
				catch
				{
					hydroShift2Result = new HydroShift2Result("unexpected_error", null, "Unknown", "recovery_state_unverified", PendingRecovery: true);
				}
				lock (_gate)
				{
					_snap.Fw = hydroShift2Result.Firmware ?? _snap.Fw;
					_snap.ServiceState = hydroShift2Result.ServiceState;
					_snap.RecoveryError = hydroShift2Result.RecoveryError;
					_snap.PendingRecovery = hydroShift2Result.PendingRecovery;
					if (action == "power")
					{
						_backlight = ((hydroShift2Result.Error == null && hydroShift2Result.RecoveryError == null && !hydroShift2Result.PendingRecovery) ? hydroShift2Result.Backlight : (-1));
					}
					bool flag = _job?.Act == "stop";
					if (flag)
					{
						job = _job;
					}
					job.Err = ((flag && hydroShift2Result.Error == "cancelled") ? null : hydroShift2Result.Error) ?? hydroShift2Result.RecoveryError;
					job.Ok = job.Err == null;
					job.Pct = (job.Ok ? 100 : 0);
					job.Running = false;
					if (action == "upload")
					{
						RgbLcdDto snap = _snap;
						string? content = ((type == "pack") ? "none" : ((hydroShift2Result.Error == null) ? "image" : _snap.Content));
						snap.Content = content;
					}
					_streaming = false;
					_watchdog?.Dispose();
					_watchdog = null;
					_cancel = null;
					_scannedAt = -4611686018427387904L;
				}
				cancel.Dispose();
			});
		}
		catch
		{
			job.Running = false;
			job.Err = "worker_start_failed";
			_cancel = null;
			cancel.Dispose();
		}
	}

	private void Expire()
	{
		if (_stage != null && _now() - _stageAt >= 120000)
		{
			Drop();
		}
	}

	private void Drop()
	{
		_stage = null;
		_selector = null;
		_type = null;
		_length = (_sequence = 0);
	}

	private RgbLcdDto Snapshot()
	{
		RgbLcdDto rgbLcdDto = new RgbLcdDto();
		rgbLcdDto.Family = "hydroshift2";
		rgbLcdDto.Model = "LIAN LI HydroShift II LCD-C 360CL";
		rgbLcdDto.Width = 480;
		rgbLcdDto.Height = 480;
		rgbLcdDto.StorageMapKnown = false;
		rgbLcdDto.State = _snap.State;
		rgbLcdDto.Why = _snap.Why;
		rgbLcdDto.Fw = _snap.Fw;
		rgbLcdDto.NativePower = _power != null;
		rgbLcdDto.Backlight = _backlight;
		rgbLcdDto.ControlEpoch = _controlEpoch;
		rgbLcdDto.ControlInstance = _controlInstance;
		rgbLcdDto.TargetKey = _snap.TargetKey;
		rgbLcdDto.ServiceState = _snap.ServiceState;
		rgbLcdDto.RecoveryError = _snap.RecoveryError;
		rgbLcdDto.PendingRecovery = _snap.PendingRecovery;
		rgbLcdDto.Content = _snap.Content;
		rgbLcdDto.Streaming = _streaming;
		rgbLcdDto.Staged = _length;
		rgbLcdDto.Media = ((_play != null) ? new string[2] { "jpg", "pack" } : new string[1] { "jpg" });
		rgbLcdDto.Job = ((_job == null) ? null : new RgbLcdJobDto
		{
			Id = _job.Id,
			Act = _job.Act,
			Type = _job.Type,
			Running = _job.Running,
			Ok = _job.Ok,
			Err = _job.Err,
			Pct = _job.Pct
		});
		return rgbLcdDto;
	}
}
