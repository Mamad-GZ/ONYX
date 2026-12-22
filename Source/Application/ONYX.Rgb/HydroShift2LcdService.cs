using System;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
		State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP(),
		Family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE()
	};

	private RgbLcdJobDto? _job;

	private byte[]? _stage;

	private string? _selector;

	private int _length;

	private int _sequence;

	private int _jobId;

	private long _controlEpoch = 1L;

	private readonly string _controlInstance = Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co());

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
				int num;
				if (_stage == null && _cancel == null)
				{
					RgbLcdJobDto job = _job;
					if (job == null || !job.Running)
					{
						num = (_snap.PendingRecovery ? 1 : 0);
						goto IL_004c;
					}
				}
				num = 1;
				goto IL_004c;
				IL_004c:
				return (byte)num != 0;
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
			string text = request?.Act;
			flag = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq()) ? true : false);
			char c;
			if (flag && request.ExpectedControlInstance != null && request.ExpectedControlInstance != _controlInstance)
			{
				dto = Snapshot();
				error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG();
				flag = false;
			}
			else
			{
				text = request?.Act;
				if ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf()) ? true : false)) && (request.ExpectedControlEpoch.HasValue || request.ExpectedControlInstance != null) && (request.ExpectedControlEpoch != _controlEpoch || request.ExpectedControlInstance != _controlInstance))
				{
					dto = Snapshot();
					error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG();
					flag = false;
				}
				else if (request?.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq() && request.ExpectedControlEpoch.HasValue && request.ExpectedControlEpoch != _controlEpoch)
				{
					dto = Snapshot();
					error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG();
					flag = false;
				}
				else
				{
					text = request?.Act;
					if ((!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf()) && (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq()) || 1 == 0)) || request.ExpectedTarget == null || !(request.ExpectedTarget != (_selector ?? _snap.TargetKey)))
					{
						text = request?.Act;
						if (text != null)
						{
							switch (text.Length)
							{
							case 4:
								break;
							case 6:
								goto IL_043f;
							case 16:
								goto IL_053b;
							default:
								goto IL_0592;
							case 9:
								goto IL_05bd;
							case 5:
								goto IL_0606;
							}
							c = text[0];
							if (c != 'i')
							{
								if (c != 'p')
								{
									if (c == 's' && text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq())
									{
										_controlEpoch++;
										Drop();
										StopPlayback();
										goto IL_0528;
									}
								}
								else if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF())
								{
									if (_stage == null)
									{
										error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mN();
									}
									else if (request.Seq != _sequence)
									{
										error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mn();
									}
									else
									{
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
												goto IL_0528;
											}
										}
										error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
									}
									goto IL_0528;
								}
							}
							else if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp())
							{
								if (!_refreshing && _stage == null && _cancel == null)
								{
									RgbLcdJobDto job = _job;
									if ((job == null || !job.Running) && _now() - _scannedAt >= 5000)
									{
										_refreshing = true;
										int refreshJobId = _jobId;
										try
										{
											_run(delegate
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
															_snap.State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My();
															_snap.Why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etX();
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
											error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mI();
										}
									}
								}
								goto IL_0528;
							}
						}
						goto IL_0592;
					}
					dto = Snapshot();
					error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mg();
					flag = false;
				}
			}
			goto end_IL_0009;
			IL_0592:
			error = ((request?.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mr());
			goto IL_0528;
			IL_043f:
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf())
			{
				RgbLcdJobDto job2 = _job;
				if (job2 != null && job2.Running)
				{
					error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
				}
				else if (_stage == null)
				{
					error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mN();
				}
				else if (_length != _stage.Length)
				{
					error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
				}
				else
				{
					byte[] image = _stage;
					string selector = _selector;
					string type = _type;
					Drop();
					if (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk() && !LianLiLcdProtocol.ParsePack(image, out var _, out var _, out var reason))
					{
						error = reason;
					}
					else
					{
						Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), (CancellationToken token) => (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk()) ? _play(selector, image, token, Ready) : _upload(selector, image, token), type);
					}
				}
				goto IL_0528;
			}
			goto IL_0592;
			IL_053b:
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mh())
			{
				if (_cancel == null)
				{
					RgbLcdJobDto job3 = _job;
					if (job3 == null || !job3.Running)
					{
						Drop();
						Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mh(), (CancellationToken _) => _restore(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK());
						goto IL_0528;
					}
				}
				error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
				goto IL_0528;
			}
			goto IL_0592;
			IL_0606:
			c = text[0];
			if (c != 'b')
			{
				if (c == 'p' && text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM())
				{
					if (_power == null)
					{
						error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mm();
					}
					else if (!request.TemporaryServiceConsent)
					{
						error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mj();
					}
					else
					{
						int value2 = request.Value;
						if (value2 < 0 || value2 > 100)
						{
							error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR();
						}
						else if (request.ExpectedTarget == null || request.ExpectedTarget != _snap.TargetKey)
						{
							error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mg();
						}
						else if (!request.ExpectedControlEpoch.HasValue || request.ExpectedControlEpoch != _controlEpoch)
						{
							error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG();
						}
						else if (request.ExpectedControlInstance != _controlInstance)
						{
							error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG();
						}
						else
						{
							if (_stage == null && _cancel == null)
							{
								RgbLcdJobDto job4 = _job;
								if (job4 == null || !job4.Running)
								{
									if (_snap.PendingRecovery)
									{
										error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mJ();
									}
									else if (_snap.State != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() || _snap.TargetKey == null)
									{
										error = _snap.Why ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mM();
									}
									else
									{
										string target = _snap.TargetKey;
										int value = request.Value;
										Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), (CancellationToken token) => _power(target, value, token), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK());
									}
									goto IL_0528;
								}
							}
							error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
						}
					}
					goto IL_0528;
				}
			}
			else if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me())
			{
				if (_cancel == null)
				{
					RgbLcdJobDto job5 = _job;
					if (job5 == null || !job5.Running)
					{
						if (_snap.PendingRecovery)
						{
							error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mJ();
						}
						else if (!request.TemporaryServiceConsent)
						{
							error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mj();
						}
						else if (request.Type != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() && (request.Type != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk() || _play == null))
						{
							error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL();
						}
						else if (request.Size < 32 || request.Size > ((request.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk()) ? 25165824 : 153600))
						{
							error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
						}
						else if (_snap.TargetKey == null || _snap.State != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT())
						{
							error = _snap.Why ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mM();
						}
						else
						{
							_stage = new byte[request.Size];
							_selector = _snap.TargetKey;
							_type = request.Type;
							_length = (_sequence = 0);
							_stageAt = _now();
						}
						goto IL_0528;
					}
				}
				error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
				goto IL_0528;
			}
			goto IL_0592;
			IL_05bd:
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mH())
			{
				if (_streaming)
				{
					CancellationTokenSource cancel = _cancel;
					if (cancel != null && !cancel.IsCancellationRequested)
					{
						_leaseAt = _now();
					}
				}
				goto IL_0528;
			}
			goto IL_0592;
			IL_0528:
			dto = Snapshot();
			flag = error == null;
			end_IL_0009:;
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
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq(),
					Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk(),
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
				_snap.Content = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mp();
				_snap.ServiceState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mQ();
				_job.Running = false;
				_job.Ok = true;
				_job.Pct = 100;
				_watchdog = new Timer(delegate
				{
					CheckPlaybackLease();
				}, null, 1000, 1000);
			}
		}
	}

	private void Start(string action, Func<CancellationToken, HydroShift2Result> work, string type = "jpg")
	{
		CancellationTokenSource cancel = (_cancel = new CancellationTokenSource());
		RgbLcdJobDto job = (_job = new RgbLcdJobDto
		{
			Id = ++_jobId,
			Act = action,
			Type = type,
			Running = true
		});
		try
		{
			_run(delegate
			{
				HydroShift2Result hydroShift2Result;
				try
				{
					hydroShift2Result = work(cancel.Token);
				}
				catch
				{
					hydroShift2Result = new HydroShift2Result(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etx(), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etY(), PendingRecovery: true);
				}
				lock (_gate)
				{
					_snap.Fw = hydroShift2Result.Firmware ?? _snap.Fw;
					_snap.ServiceState = hydroShift2Result.ServiceState;
					_snap.RecoveryError = hydroShift2Result.RecoveryError;
					_snap.PendingRecovery = hydroShift2Result.PendingRecovery;
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM())
					{
						_backlight = ((hydroShift2Result.Error == null && hydroShift2Result.RecoveryError == null && !hydroShift2Result.PendingRecovery) ? hydroShift2Result.Backlight : (-1));
					}
					bool flag = _job?.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq();
					if (flag)
					{
						job = _job;
					}
					job.Err = ((flag && hydroShift2Result.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG()) ? null : hydroShift2Result.Error) ?? hydroShift2Result.RecoveryError;
					job.Ok = job.Err == null;
					job.Pct = (job.Ok ? 100 : 0);
					job.Running = false;
					if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO())
					{
						RgbLcdDto snap = _snap;
						string content = ((type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() : ((hydroShift2Result.Error == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc() : _snap.Content));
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
			job.Err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mI();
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
		rgbLcdDto.Family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE();
		rgbLcdDto.Model = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mq();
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
		rgbLcdDto.Media = ((_play == null) ? new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() } : new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk()
		});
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
