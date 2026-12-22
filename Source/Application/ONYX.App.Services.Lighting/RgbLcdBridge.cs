using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class RgbLcdBridge
{
	private sealed class PowerRecord
	{
		[JsonPropertyName("off")]
		public bool Off { get; set; }

		[JsonPropertyName("restore")]
		public int Restore { get; set; } = 100;


		[JsonPropertyName("standbyOff")]
		public bool? StandbyOff { get; set; }

		[JsonPropertyName("standbyRestore")]
		public int StandbyRestore { get; set; } = 100;

	}

	private sealed record Pending(int Id, string Act, string? Type, int Slot, RgbLcdFileDto? File, byte[]? Data = null, int Value = -1, bool Automatic = false, string? PowerKey = null, bool PowerOn = false, bool RestoreScene = false, string? StandbyKey = null, string? ExpectedFamily = null, string? ExpectedTarget = null, long? ExpectedControlEpoch = null, string? ExpectedControlInstance = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqW());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQ());
			builder.Append(Id.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUR());
			builder.Append((object?)Act);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyU());
			builder.Append((object?)Type);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTS());
			builder.Append(Slot.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqw());
			builder.Append(File);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fC());
			builder.Append(Data);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cl());
			builder.Append(Value.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqX());
			builder.Append(Automatic.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqx());
			builder.Append((object?)PowerKey);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqY());
			builder.Append(PowerOn.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqy());
			builder.Append(RestoreScene.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqZ());
			builder.Append((object?)StandbyKey);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqz());
			builder.Append((object?)ExpectedFamily);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRA());
			builder.Append((object?)ExpectedTarget);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRa());
			builder.Append(ExpectedControlEpoch.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRB());
			builder.Append((object?)ExpectedControlInstance);
			return true;
		}
	}

	private sealed class Store
	{
		[JsonPropertyName("power")]
		public Dictionary<string, PowerRecord>? Power { get; set; }

		[JsonPropertyName("files")]
		public List<RgbLcdFileDto>? Files { get; set; }

		[JsonPropertyName("shown")]
		public RgbLcdSlotDto? Shown { get; set; }

		[JsonPropertyName("lc3File")]
		public RgbLcdFileDto? Lc3File { get; set; }

		[JsonPropertyName("lc3Shown")]
		public bool Lc3Shown { get; set; }

		[JsonPropertyName("lc3Animation")]
		public RgbLcdFileDto? Lc3Animation { get; set; }

		[JsonPropertyName("lc3ShownType")]
		public string? Lc3ShownType { get; set; }
	}

	public const int ThumbMaxChars = 16384;

	public const int NameMax = 64;

	public const int BusyTries = 12;

	private const int StoredSlots = 10;

	internal static int BusyWaitMs = 300;

	internal static readonly SemaphoreSlim StageLock = new SemaphoreSlim(1, 1);

	private readonly Func<RgbLcdRequestDto, Task<NetworkHelperClient.RgbLcdReply>> _send;

	private readonly Func<byte[], Task<byte[]>> _normalizeLc3;

	private readonly string? _store;

	private readonly LcdStreamStore? _stream;

	private readonly Action _changed;

	private readonly SemaphoreSlim _io = new SemaphoreSlim(1, 1);

	private readonly object _gate = new object();

	private RgbLcdDto _dev = new RgbLcdDto();

	private bool _old;

	private List<RgbLcdFileDto> _files = new List<RgbLcdFileDto>();

	private RgbLcdSlotDto? _shown;

	private RgbLcdFileDto? _lc3File;

	private RgbLcdFileDto? _lc3Animation;

	private string? _lc3ShownType;

	private int? _sendPct;

	private Pending? _pending;

	private readonly RgbLcdResultDto _result = new RgbLcdResultDto();

	internal const int RestoreDelayMs = 30000;

	internal const int RestoreRetryMs = 15000;

	private long? _restoreDue;

	private volatile bool _restoreDone;

	private Dictionary<string, PowerRecord> _power = new Dictionary<string, PowerRecord>(StringComparer.Ordinal);

	private bool _powerPending;

	private bool _powerHold;

	private bool _powerOnRequested;

	private bool _powerRestoreReady;

	private bool _powerSystemInfo;

	private string? _powerErr;

	private string? _powerConfirmedKey;

	private string? _powerTransitionKey;

	private bool _powerConfirmedOff;

	private long _powerDue;

	private long _standbyDue;

	private bool _standbyPending;

	private bool _standbyKnown;

	private string? _standbyErr;

	private string? _standbyKey;

	internal const int PowerRetryMs = 15000;

	private static readonly JsonSerializerOptions Json = new JsonSerializerOptions
	{
		WriteIndented = false
	};

	private RgbLcdFileDto? _now;

	private RgbLcdFileDto? _hydroShift2Now;

	private byte[]? _hydroShift2Media;

	private string? _hydroShift2MediaTarget;

	private string? _hydroShift2PowerTarget;

	private bool _hydroShift2PowerActive;

	private int _hydroShift2StopGeneration;

	private int _hydroShift2Closing;

	public bool PowerSuspended
	{
		get
		{
			lock (_gate)
			{
				return PowerSuspendedLocked();
			}
		}
	}

	public string? Family
	{
		get
		{
			lock (_gate)
			{
				return _dev.Family;
			}
		}
	}

	private bool StandbyCapableLocked()
	{
		if (_standbyKnown)
		{
			RgbLcdDto dev = _dev;
			if (dev != null && dev.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op())
			{
				return dev.Gen == 2;
			}
			return false;
		}
		return false;
	}

	private static bool StandbySupported(RgbLcdDto d)
	{
		if (d != null && d.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op() && d.Gen == 2)
		{
			int standbyBacklight = d.StandbyBacklight;
			if (standbyBacklight >= 0)
			{
				return standbyBacklight <= 100;
			}
		}
		return false;
	}

	private static string? PowerKey(RgbLcdDto d)
	{
		string family = d.Family;
		if (!(family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op()))
		{
			if (family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm();
			}
			if (family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb();
			}
			if (family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE() && d.NativePower && d.ControlEpoch.HasValue && !string.IsNullOrEmpty(d.ControlInstance))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE();
			}
		}
		else if ((uint)(d.Gen - 2) <= 1u)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op() + d.Gen;
		}
		return null;
	}

	private bool PowerSuspendedLocked()
	{
		string text = PowerKey(_dev);
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE() && _hydroShift2PowerTarget != _dev.TargetKey)
		{
			return false;
		}
		if (!_powerHold || (!(text == _powerTransitionKey) && (text != null || _dev.Family != null)))
		{
			if (text != null)
			{
				if (_power.TryGetValue(text, out var value))
				{
					return value.Off;
				}
				return false;
			}
			if (_dev.Family == null)
			{
				return _power.Values.Any((PowerRecord p) => p.Off);
			}
			return false;
		}
		return true;
	}

	public RgbLcdBridge(Func<RgbLcdRequestDto, Task<NetworkHelperClient.RgbLcdReply>> send, string? storePath, Action changed, LcdStreamStore? stream = null, Func<byte[], Task<byte[]>>? normalizeLc3 = null)
	{
		_send = send;
		_normalizeLc3 = normalizeLc3 ?? new Func<byte[], Task<byte[]>>(Lc3AviNormalizer.NormalizeAsync);
		_store = storePath;
		_changed = changed;
		_stream = stream;
		Load();
		LcdStreamStore.Meta meta = _stream?.ReadMeta();
		_now = ((meta != null && meta.Has) ? new RgbLcdFileDto
		{
			Type = meta.Type,
			Name = meta.Name,
			Thumb = meta.Thumb,
			Kb = meta.Kb,
			Slot = -1
		} : null);
	}

	internal void CancelStartupRestore()
	{
		_restoreDone = true;
	}

	internal async Task KeepSavedAsync(long now, Func<bool> eligible)
	{
		if (!(await _io.WaitAsync(0).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return;
		}
		bool changed = false;
		try
		{
			bool flag;
			lock (_gate)
			{
				flag = (object)_pending != null;
			}
			if (flag)
			{
				changed = true;
				await CallAsync(new RgbLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
				}, null).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				if (_restoreDone || PowerSuspended || !eligible())
				{
					return;
				}
				lock (_gate)
				{
					if (_shown == null)
					{
						return;
					}
				}
				_restoreDue.GetValueOrDefault();
				if (!_restoreDue.HasValue)
				{
					long value = now + 30000;
					_restoreDue = value;
				}
				if (now < _restoreDue.Value)
				{
					return;
				}
				_restoreDue = now + 15000;
				changed = true;
				NetworkHelperClient.RgbLcdReply rgbLcdReply = await _send(new RgbLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
				}).ConfigureAwait(continueOnCapturedContext: false);
				Absorb(rgbLcdReply);
				if (_restoreDone || PowerSuspended || !eligible() || !rgbLcdReply.Reached || !rgbLcdReply.Ok || rgbLcdReply.OldHelper)
				{
					return;
				}
				RgbLcdDto lcd = rgbLcdReply.Lcd;
				if (lcd == null || !(lcd.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()) || !(lcd.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op()))
				{
					return;
				}
				RgbLcdJobDto job = lcd.Job;
				if (job == null || !job.Running)
				{
					RgbLcdSlotDto shown;
					lock (_gate)
					{
						shown = _shown;
					}
					if (shown != null)
					{
						await CallAsync(new RgbLcdRequestDto
						{
							Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(),
							Type = shown.Type,
							Slot = shown.Slot
						}, new Pending(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(), shown.Type, shown.Slot, null, null, -1, Automatic: true)).ConfigureAwait(continueOnCapturedContext: false);
					}
				}
			}
		}
		finally
		{
			_io.Release();
			if (changed)
			{
				_changed();
			}
		}
	}

	public RgbLcdWebDto View()
	{
		lock (_gate)
		{
			RgbLcdJobDto job = _dev.Job;
			bool flag = _dev.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm();
			RgbLcdFileDto rgbLcdFileDto = ((_dev.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE()) ? _hydroShift2Now : _now);
			List<RgbLcdFileDto> source = ((!(_dev.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE())) ? (flag ? new RgbLcdFileDto[2] { _lc3File, _lc3Animation }.OfType<RgbLcdFileDto>().ToList() : _files) : new List<RgbLcdFileDto>());
			object obj;
			if (!flag)
			{
				obj = _shown;
			}
			else
			{
				string lc3ShownType = _lc3ShownType;
				obj = ((lc3ShownType != null) ? new RgbLcdSlotDto
				{
					Type = lc3ShownType,
					Slot = ((lc3ShownType == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl()) ? 5 : 9)
				} : null);
			}
			RgbLcdSlotDto rgbLcdSlotDto = (RgbLcdSlotDto)obj;
			RgbLcdWebDto obj2 = new RgbLcdWebDto
			{
				State = _dev.State,
				Why = _dev.Why,
				TotalKb = _dev.TotalKb,
				FreeKb = _dev.FreeKb,
				Jpg = _dev.Jpg,
				Gif = _dev.Gif,
				Standby = new RgbLcdStandbyWebDto
				{
					Supported = (!_old && StandbyCapableLocked()),
					Off = (!_old && StandbySupported(_dev) && _dev.StandbyBacklight == 0),
					Value = ((!_old && StandbySupported(_dev)) ? _dev.StandbyBacklight : (-1)),
					Pending = (_standbyPending && _standbyKey == PowerKey(_dev)),
					Err = ((_standbyKey == PowerKey(_dev)) ? _standbyErr : null)
				},
				Power = new RgbLcdPowerWebDto
				{
					Supported = (!_old && PowerKey(_dev) != null),
					Off = (_powerConfirmedOff && _powerConfirmedKey == PowerKey(_dev)),
					Pending = (_powerPending && _powerTransitionKey == PowerKey(_dev)),
					Err = ((_powerTransitionKey == PowerKey(_dev) && (_dev.Family != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE() || _hydroShift2PowerTarget == _dev.TargetKey)) ? _powerErr : null),
					Suspended = PowerSuspendedLocked()
				},
				Backlight = _dev.Backlight,
				Old = _old,
				Model = _dev.Model,
				Gen = _dev.Gen,
				SysMax = _dev.SysMax,
				Width = _dev.Width,
				Height = _dev.Height,
				Rotation = _dev.Rotation,
				StorageMapKnown = _dev.StorageMapKnown,
				Family = _dev.Family,
				Fw = _dev.Fw,
				Kind = _dev.Kind,
				Content = _dev.Content,
				Foreign = _dev.Foreign,
				Coolant = _dev.Coolant,
				PumpRpm = _dev.PumpRpm,
				ServiceState = _dev.ServiceState,
				RecoveryError = _dev.RecoveryError,
				PendingRecovery = _dev.PendingRecovery,
				Streaming = _dev.Streaming,
				Media = _dev.Media,
				Now = ((rgbLcdFileDto == null) ? null : new RgbLcdFileDto
				{
					Type = rgbLcdFileDto.Type,
					Name = rgbLcdFileDto.Name,
					Thumb = rgbLcdFileDto.Thumb,
					Kb = rgbLcdFileDto.Kb,
					Slot = -1
				}),
				Files = source.Select((RgbLcdFileDto f) => new RgbLcdFileDto
				{
					Type = f.Type,
					Slot = f.Slot,
					Name = f.Name,
					Thumb = f.Thumb,
					Kb = f.Kb
				}).ToList(),
				Shown = ((rgbLcdSlotDto == null || _dev.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE()) ? null : new RgbLcdSlotDto
				{
					Type = rgbLcdSlotDto.Type,
					Slot = rgbLcdSlotDto.Slot
				})
			};
			int? sendPct = _sendPct;
			object obj3;
			if (sendPct.HasValue)
			{
				int valueOrDefault = sendPct.GetValueOrDefault();
				obj3 = new RgbLcdPctDto
				{
					Pct = valueOrDefault
				};
			}
			else
			{
				obj3 = null;
			}
			obj2.Send = (RgbLcdPctDto)obj3;
			obj2.Job = ((job == null) ? null : new RgbLcdJobWebDto
			{
				Act = job.Act,
				Running = job.Running,
				Pct = job.Pct
			});
			obj2.Result = new RgbLcdResultDto
			{
				Seq = _result.Seq,
				Act = _result.Act,
				Ok = _result.Ok,
				Err = _result.Err
			};
			return obj2;
		}
	}

	public async Task InfoAsync()
	{
		if (await _io.WaitAsync(0).ConfigureAwait(continueOnCapturedContext: false))
		{
			try
			{
				await CallAsync(new RgbLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
				}, null).ConfigureAwait(continueOnCapturedContext: false);
				await AdvancePowerAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			finally
			{
				_io.Release();
			}
			_changed();
		}
	}

	public async Task KeepHydroShift2Async(bool allowed)
	{
		bool flag = Family != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE();
		if (!flag)
		{
			flag = !(await _io.WaitAsync(0).ConfigureAwait(continueOnCapturedContext: false));
		}
		if (flag)
		{
			return;
		}
		try
		{
			bool flag2;
			lock (_gate)
			{
				int num;
				if (!_dev.Streaming)
				{
					RgbLcdJobDto job = _dev.Job;
					num = ((job != null && job.Running && job.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk()) ? 1 : 0);
				}
				else
				{
					num = 1;
				}
				flag2 = (byte)num != 0;
			}
			if (!flag2)
			{
				return;
			}
			await CallAsync(new RgbLcdRequestDto
			{
				Act = ((allowed && !PowerSuspended) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mH() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq()),
				ExpectedFamily = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE()
			}, null).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			_io.Release();
		}
		_changed();
	}

	public async Task StopHydroShift2OnExitAsync()
	{
		if (!(Family != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE()))
		{
			Volatile.Write(ref _hydroShift2Closing, 1);
			await CancelHydroShift2Async().ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task<(int Generation, long? Epoch, string? Instance)> CancelHydroShift2Async(bool cancelPower = true, string? expectedTarget = null, long? expectedEpoch = null, string? expectedInstance = null)
	{
		int generation = Interlocked.Increment(ref _hydroShift2StopGeneration);
		lock (_gate)
		{
			if (cancelPower)
			{
				if (expectedTarget == null)
				{
					expectedTarget = _dev.TargetKey;
				}
				if (expectedInstance == null)
				{
					expectedInstance = _dev.ControlInstance;
				}
				long? num = expectedEpoch;
				if (!num.HasValue)
				{
					expectedEpoch = _dev.ControlEpoch;
				}
				if (_powerPending && _powerTransitionKey == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE())
				{
					PowerFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(), automatic: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG());
				}
			}
		}
		NetworkHelperClient.RgbLcdReply rgbLcdReply = await _send(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq(),
			ExpectedFamily = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(),
			ExpectedTarget = expectedTarget,
			ExpectedControlEpoch = expectedEpoch,
			ExpectedControlInstance = expectedInstance
		}).ConfigureAwait(continueOnCapturedContext: false);
		Absorb(rgbLcdReply);
		_changed();
		return (Generation: generation, Epoch: (!rgbLcdReply.Reached || !rgbLcdReply.Ok) ? null : rgbLcdReply.Lcd?.ControlEpoch, Instance: rgbLcdReply.Lcd?.ControlInstance);
	}

	public async Task PowerAsync(bool on, bool systemInfo = false, bool temporaryServiceConsent = false, Func<bool>? resumeAllowed = null)
	{
		if (Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE())
		{
			await PowerHydroShift2Async(on, temporaryServiceConsent, resumeAllowed).ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		string text = null;
		string key;
		lock (_gate)
		{
			key = PowerKey(_dev);
			if (key == null || _old)
			{
				text = (_old ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExC() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mm());
			}
			else if (_powerPending || _standbyPending || _hydroShift2PowerActive)
			{
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
			}
			if (text != null)
			{
				FinishLocked(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), ok: false, text);
			}
			else
			{
				_powerHold = (_powerPending = true);
				_powerOnRequested = on;
				_powerSystemInfo = systemInfo;
				_powerTransitionKey = key;
				_powerRestoreReady = false;
				PowerRecord powerRecord = PowerRecordLocked(key);
				int backlight = _dev.Backlight;
				if (backlight >= 1 && backlight <= 100)
				{
					powerRecord.Restore = _dev.Backlight;
				}
				if (!on)
				{
					powerRecord.Off = true;
				}
				_powerErr = null;
			}
		}
		if (text != null)
		{
			_changed();
			return;
		}
		_changed();
		await _io.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		bool stageLocked = false;
		try
		{
			Save();
			await StageLock.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
			stageLocked = true;
			NetworkHelperClient.RgbLcdReply rgbLcdReply = await _send(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
			}).ConfigureAwait(continueOnCapturedContext: false);
			Absorb(rgbLcdReply);
			if (rgbLcdReply.Reached && rgbLcdReply.Ok && !rgbLcdReply.OldHelper)
			{
				RgbLcdDto lcd = rgbLcdReply.Lcd;
				if (lcd != null && lcd.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && !(PowerKey(lcd) != key))
				{
					int value;
					lock (_gate)
					{
						value = (on ? PowerRecordLocked(key).Restore : 0);
					}
					await CallAsync(new RgbLcdRequestDto
					{
						Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
						Value = value
					}, new Pending(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), null, -1, null, null, value, Automatic: false, key, on)).ConfigureAwait(continueOnCapturedContext: false);
					await AdvancePowerAsync(stageHeld: true).ConfigureAwait(continueOnCapturedContext: false);
					return;
				}
			}
			PowerFailed(key, automatic: false, rgbLcdReply.OldHelper ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExC() : (rgbLcdReply.Error ?? ((PowerKey(rgbLcdReply.Lcd ?? new RgbLcdDto()) != key) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mg() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MX())));
		}
		catch (Exception ex)
		{
			PowerFailed(key, automatic: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NO());
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRd() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
		finally
		{
			if (stageLocked)
			{
				StageLock.Release();
			}
			_io.Release();
			_changed();
		}
	}

	private async Task PowerHydroShift2Async(bool on, bool consent, Func<bool>? resumeAllowed)
	{
		string target;
		string instance;
		RgbLcdFileDto media;
		byte[] bytes;
		lock (_gate)
		{
			string text = ((!consent) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mj() : ((_dev.NativePower && !_old) ? ((_dev.ControlEpoch.HasValue && !string.IsNullOrEmpty(_dev.ControlInstance)) ? ((Volatile.Read(ref _hydroShift2Closing) != 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG() : ((!(_dev.Family != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE()) && !string.IsNullOrEmpty(_dev.TargetKey)) ? ((_powerPending || _hydroShift2PowerActive) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi() : null) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mg())) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExC()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mm()));
			if (text != null)
			{
				FinishLocked(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), ok: false, text);
				_changed();
				return;
			}
			_hydroShift2PowerActive = true;
			target = _dev.TargetKey;
			instance = _dev.ControlInstance;
			_hydroShift2PowerTarget = target;
			media = ((_hydroShift2MediaTarget == target) ? _hydroShift2Now : null);
			bytes = ((media == null) ? null : _hydroShift2Media);
			_powerPending = (_powerHold = true);
			_powerOnRequested = on;
			_powerTransitionKey = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE();
			_powerErr = null;
			_powerSystemInfo = false;
			int backlight = _dev.Backlight;
			if (backlight >= 1 && backlight <= 100)
			{
				PowerRecordLocked(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE()).Restore = _dev.Backlight;
			}
			if (!on)
			{
				PowerRecordLocked(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE()).Off = true;
			}
		}
		_changed();
		bool ioHeld = false;
		bool stageHeld = false;
		bool resume = false;
		int generation = -1;
		long? epoch = null;
		try
		{
			RgbLcdBridge rgbLcdBridge = this;
			string expectedTarget = target;
			string expectedInstance = instance;
			(int, long?, string) obj = await rgbLcdBridge.CancelHydroShift2Async(cancelPower: false, expectedTarget, null, expectedInstance).ConfigureAwait(continueOnCapturedContext: false);
			(generation, epoch, _) = obj;
			if (obj.Item3 != instance)
			{
				PowerFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(), automatic: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG());
				return;
			}
			if (!epoch.HasValue)
			{
				PowerFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(), automatic: false, SameTarget() ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExC() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mg());
				return;
			}
			await _io.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
			ioHeld = true;
			await StageLock.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
			stageHeld = true;
			long deadline = Environment.TickCount64 + 30000;
			while (true)
			{
				if (Cancelled())
				{
					PowerFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(), automatic: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG());
					return;
				}
				NetworkHelperClient.RgbLcdReply rgbLcdReply = await _send(new RgbLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp(),
					ExpectedFamily = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE()
				}).ConfigureAwait(continueOnCapturedContext: false);
				Absorb(rgbLcdReply);
				if (Cancelled())
				{
					PowerFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(), automatic: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG());
					return;
				}
				if (!SameTarget())
				{
					PowerFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(), automatic: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mg());
					return;
				}
				if (!SameEpoch())
				{
					PowerFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(), automatic: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG());
					return;
				}
				if (rgbLcdReply.Reached && rgbLcdReply.Ok)
				{
					RgbLcdDto lcd = rgbLcdReply.Lcd;
					if (lcd != null && lcd.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE() && lcd.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && !lcd.PendingRecovery)
					{
						if (!lcd.Streaming)
						{
							RgbLcdJobDto job = lcd.Job;
							if (job == null || !job.Running)
							{
								break;
							}
						}
						if (Environment.TickCount64 >= deadline)
						{
							await Abort(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi()).ConfigureAwait(continueOnCapturedContext: false);
							return;
						}
						await Task.Delay(100).ConfigureAwait(continueOnCapturedContext: false);
						continue;
					}
				}
				PowerFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(), automatic: false, rgbLcdReply.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mJ());
				return;
			}
			int value;
			lock (_gate)
			{
				value = (on ? PowerRecordLocked(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE()).Restore : 0);
			}
			await CallAsync(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
				Value = value,
				ExpectedFamily = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(),
				ExpectedTarget = target,
				ExpectedControlEpoch = epoch,
				ExpectedControlInstance = instance,
				TemporaryServiceConsent = true
			}, new Pending(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), null, -1, null, null, value, Automatic: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(), on, RestoreScene: false, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(), target, epoch, instance), () => !Cancelled() && SameTarget() && SameEpoch()).ConfigureAwait(continueOnCapturedContext: false);
			string text2;
			lock (_gate)
			{
				text2 = ((!_powerPending) ? _powerErr : null);
			}
			if (text2 != null)
			{
				await Abort(text2).ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
			while (Environment.TickCount64 < deadline)
			{
				if (Cancelled())
				{
					PowerFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(), automatic: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG());
					return;
				}
				if (!SameTarget())
				{
					PowerFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(), automatic: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mg());
					return;
				}
				if (!SameEpoch())
				{
					PowerFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(), automatic: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG());
					return;
				}
				lock (_gate)
				{
					if (!_powerPending)
					{
						break;
					}
				}
				await Task.Delay(100).ConfigureAwait(continueOnCapturedContext: false);
				await CallAsync(new RgbLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp(),
					ExpectedFamily = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE()
				}, null).ConfigureAwait(continueOnCapturedContext: false);
			}
			bool powerPending;
			lock (_gate)
			{
				powerPending = _powerPending;
			}
			if (powerPending)
			{
				await Abort(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwX()).ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
			lock (_gate)
			{
				resume = on && !_powerHold && _powerErr == null && !Cancelled() && SameTarget() && SameEpoch();
			}
		}
		catch (Exception ex)
		{
			PowerFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(), automatic: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NO());
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRE() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
		finally
		{
			if (stageHeld)
			{
				StageLock.Release();
			}
			if (ioHeld)
			{
				_io.Release();
			}
			lock (_gate)
			{
				_hydroShift2PowerActive = false;
			}
			_changed();
		}
		if (resume && media != null && bytes != null && (resumeAllowed?.Invoke() ?? false))
		{
			await SendAsyncCore(media.Type, media.Name, bytes, media.Thumb, temporaryServiceConsent: true, target, generation, resumeAllowed, epoch, instance).ConfigureAwait(continueOnCapturedContext: false);
		}
		async Task Abort(string error)
		{
			try
			{
				if (SameTarget())
				{
					await CancelHydroShift2Async(cancelPower: false, target, epoch, instance).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch (Exception ex2)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJU() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
			PowerFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(), automatic: false, error);
		}
		bool Cancelled()
		{
			if (Volatile.Read(ref _hydroShift2Closing) == 0)
			{
				return generation != Volatile.Read(ref _hydroShift2StopGeneration);
			}
			return true;
		}
		bool SameEpoch()
		{
			lock (_gate)
			{
				return epoch.HasValue && _dev.ControlEpoch == epoch && _dev.ControlInstance == instance;
			}
		}
		bool SameTarget()
		{
			lock (_gate)
			{
				return _dev.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE() && _dev.NativePower && _dev.TargetKey == target;
			}
		}
	}

	internal async Task KeepPowerAsync(long now)
	{
		if (Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE())
		{
			return;
		}
		await KeepStandbyAsync(now).ConfigureAwait(continueOnCapturedContext: false);
		lock (_gate)
		{
			string text = PowerKey(_dev);
			if (!_powerPending && (_standbyPending || _powerOnRequested || !_power.Values.Any((PowerRecord p) => p.Off) || now < _powerDue || (text != null && (!_power.TryGetValue(text, out var value) || !value.Off))))
			{
				return;
			}
		}
		if (!(await _io.WaitAsync(0).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return;
		}
		bool changed = false;
		bool stageLocked = false;
		try
		{
			bool pending;
			lock (_gate)
			{
				pending = _powerPending;
			}
			changed = true;
			await CallAsync(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
			}, null).ConfigureAwait(continueOnCapturedContext: false);
			if (pending)
			{
				await AdvancePowerAsync().ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
			string key;
			lock (_gate)
			{
				key = PowerKey(_dev);
				_powerDue = now + 15000;
				if (_standbyPending || _old || key == null || !_power.TryGetValue(key, out var value2) || !value2.Off || _dev.State != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT())
				{
					return;
				}
				RgbLcdJobDto job = _dev.Job;
				if ((job != null && job.Running) || _dev.Staged != 0 || (_powerConfirmedOff && _powerConfirmedKey == key))
				{
					return;
				}
			}
			if (!(await StageLock.WaitAsync(0).ConfigureAwait(continueOnCapturedContext: false)))
			{
				return;
			}
			stageLocked = true;
			lock (_gate)
			{
				if (_standbyPending || _powerOnRequested || PowerKey(_dev) != key)
				{
					return;
				}
				_powerPending = (_powerHold = true);
				_powerTransitionKey = key;
				_powerRestoreReady = false;
			}
			await CallAsync(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
				Value = 0
			}, new Pending(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), null, -1, null, null, 0, Automatic: true, key)).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			string text2;
			bool automatic;
			lock (_gate)
			{
				text2 = _pending?.PowerKey ?? _powerTransitionKey ?? PowerKey(_dev);
				automatic = _pending?.PowerKey == null || _pending.Automatic;
				if (_pending?.PowerKey != null)
				{
					_pending = null;
				}
				_powerDue = now + 15000;
			}
			if (text2 != null)
			{
				PowerFailed(text2, automatic, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NO());
			}
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRc() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
		finally
		{
			if (stageLocked)
			{
				StageLock.Release();
			}
			_io.Release();
			if (changed)
			{
				_changed();
			}
		}
	}

	public async Task StandbyAsync(bool on)
	{
		string text = null;
		lock (_gate)
		{
			if (_old || !StandbyCapableLocked())
			{
				text = (_old ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExC() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mm());
			}
			else if (_standbyPending || _powerPending)
			{
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi();
			}
			if (text != null)
			{
				FinishLocked(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS(), ok: false, text);
			}
			else
			{
				PowerRecord powerRecord = PowerRecordLocked(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRb());
				int standbyBacklight = _dev.StandbyBacklight;
				if (standbyBacklight >= 1 && standbyBacklight <= 100)
				{
					powerRecord.StandbyRestore = _dev.StandbyBacklight;
				}
				powerRecord.StandbyOff = !on;
				_standbyPending = true;
				_standbyKey = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRb();
				_standbyErr = null;
			}
		}
		_changed();
		if (text != null)
		{
			return;
		}
		await _io.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		bool stageLocked = false;
		try
		{
			Save();
			await StageLock.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
			stageLocked = true;
			NetworkHelperClient.RgbLcdReply rgbLcdReply = await _send(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
			}).ConfigureAwait(continueOnCapturedContext: false);
			Absorb(rgbLcdReply);
			if (rgbLcdReply.Reached && rgbLcdReply.Ok && !rgbLcdReply.OldHelper)
			{
				RgbLcdDto lcd = rgbLcdReply.Lcd;
				if (lcd != null && lcd.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && lcd != null && lcd.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op() && lcd.Gen == 2)
				{
					int value;
					lock (_gate)
					{
						value = (on ? PowerRecordLocked(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRb()).StandbyRestore : 0);
					}
					await CallAsync(new RgbLcdRequestDto
					{
						Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS(),
						Value = value
					}, new Pending(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS(), null, -1, null, null, value, Automatic: false, null, PowerOn: false, RestoreScene: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRb())).ConfigureAwait(continueOnCapturedContext: false);
					return;
				}
			}
			StandbyFailed(automatic: false, rgbLcdReply.OldHelper ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExC() : (rgbLcdReply.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mm()), rgbLcdReply.Lcd == null);
		}
		catch (Exception ex)
		{
			StandbyFailed(automatic: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NO(), unknown: true);
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRf() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
		finally
		{
			if (stageLocked)
			{
				StageLock.Release();
			}
			_io.Release();
			_changed();
		}
	}

	private async Task KeepStandbyAsync(long now)
	{
		lock (_gate)
		{
			if (!_standbyPending && (_powerPending || now < _standbyDue || !_power.Values.Any((PowerRecord p) => p.StandbyOff.HasValue) || (_dev.Family != null && (_dev.Family != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op() || _dev.Gen != 2))))
			{
				return;
			}
		}
		if (!(await _io.WaitAsync(0).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return;
		}
		bool stageLocked = false;
		try
		{
			bool pending;
			lock (_gate)
			{
				pending = _standbyPending;
			}
			await CallAsync(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
			}, null).ConfigureAwait(continueOnCapturedContext: false);
			if (pending)
			{
				return;
			}
			int value2;
			lock (_gate)
			{
				_standbyDue = now + 15000;
				if (_powerPending || _old || !StandbyCapableLocked() || _dev.State != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT())
				{
					return;
				}
				RgbLcdJobDto job = _dev.Job;
				if ((job != null && job.Running) || _dev.Staged != 0 || !_power.TryGetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRb(), out var value3) || !value3.StandbyOff.HasValue)
				{
					return;
				}
				value2 = ((!value3.StandbyOff.Value) ? value3.StandbyRestore : 0);
				if (_dev.StandbyBacklight == value2)
				{
					return;
				}
			}
			if (!(await StageLock.WaitAsync(0).ConfigureAwait(continueOnCapturedContext: false)))
			{
				return;
			}
			stageLocked = true;
			lock (_gate)
			{
				if (_powerPending || !StandbyCapableLocked())
				{
					return;
				}
				_standbyPending = true;
				_standbyKey = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRb();
			}
			await CallAsync(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS(),
				Value = value2
			}, new Pending(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS(), null, -1, null, null, value2, Automatic: true, null, PowerOn: false, RestoreScene: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRb())).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			bool automatic;
			lock (_gate)
			{
				automatic = _pending?.StandbyKey == null || _pending.Automatic;
				if (_pending?.StandbyKey != null)
				{
					_pending = null;
				}
				_standbyDue = now + 15000;
			}
			StandbyFailed(automatic, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NO(), unknown: true);
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRD() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
		finally
		{
			if (stageLocked)
			{
				StageLock.Release();
			}
			_io.Release();
			_changed();
		}
	}

	private void StandbyFailed(bool automatic, string err, bool unknown = false)
	{
		lock (_gate)
		{
			_standbyPending = false;
			_standbyErr = err;
			if (unknown)
			{
				_dev.StandbyBacklight = -1;
			}
			if (!automatic)
			{
				FinishLocked(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS(), ok: false, err);
			}
		}
	}

	private PowerRecord PowerRecordLocked(string key)
	{
		if (!_power.TryGetValue(key, out var value))
		{
			return _power[key] = new PowerRecord();
		}
		return value;
	}

	private void PowerFailed(string key, bool automatic, string err)
	{
		lock (_gate)
		{
			_powerPending = (_powerRestoreReady = false);
			if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE() && (_dev.Family != key || _hydroShift2PowerTarget != _dev.TargetKey))
			{
				if (_pending?.PowerKey == key)
				{
					_pending = null;
				}
				_powerHold = false;
				_powerTransitionKey = null;
				_powerErr = err;
				if (!automatic)
				{
					FinishLocked(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), ok: false, err);
				}
				return;
			}
			if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE() && _pending?.PowerKey == key)
			{
				_pending = null;
			}
			_powerHold = true;
			if (_powerOnRequested)
			{
				_powerConfirmedOff = false;
			}
			_powerErr = err;
			if (!automatic)
			{
				FinishLocked(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), ok: false, err);
			}
		}
	}

	private async Task AdvancePowerAsync(bool stageHeld = false)
	{
		Pending next;
		lock (_gate)
		{
			if (!_powerRestoreReady || (object)_pending != null || _powerTransitionKey != PowerKey(_dev))
			{
				return;
			}
			_powerRestoreReady = false;
			string lc3ShownType = _lc3ShownType;
			next = ((lc3ShownType != null) ? new Pending(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), lc3ShownType, (lc3ShownType == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl()) ? 5 : 9, null, null, -1, Automatic: false, _powerTransitionKey, PowerOn: true, RestoreScene: true) : null);
			if ((object)next == null)
			{
				return;
			}
		}
		if (!stageHeld)
		{
			await StageLock.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		try
		{
			await CallAsync(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(),
				Type = next.Type,
				Slot = next.Slot
			}, next).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			if (!stageHeld)
			{
				StageLock.Release();
			}
		}
	}

	public async Task ActAsync(string act, string? type, int slot, int value)
	{
		bool flag = Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE();
		string text;
		if (flag)
		{
			text = act;
			flag = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mh()) ? true : false);
		}
		if (flag)
		{
			if (!(act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq()))
			{
				await _io.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
				try
				{
					await CallAsync(new RgbLcdRequestDto
					{
						Act = act,
						ExpectedFamily = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE()
					}, (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq()) ? null : new Pending(0, act, null, -1, null, null, -1, Automatic: false, null, PowerOn: false, RestoreScene: false, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE())).ConfigureAwait(continueOnCapturedContext: false);
					return;
				}
				finally
				{
					_io.Release();
				}
			}
			await CancelHydroShift2Async().ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		text = act;
		if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg()))
		{
			return;
		}
		if (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg() && value == 0)
		{
			await PowerAsync(on: false).ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		if (PowerSuspended)
		{
			Finish(act, ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNi());
			_changed();
			return;
		}
		flag = Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm();
		if (flag)
		{
			text = act;
			flag = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk()) ? true : false);
		}
		if (flag && !Lc3Slot(type, slot))
		{
			Finish(act, ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NM());
			_changed();
			return;
		}
		if (act != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg())
		{
			CancelStartupRestore();
		}
		await _io.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (PowerSuspended)
			{
				Finish(act, ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNi());
				return;
			}
			await CallAsync(new RgbLcdRequestDto
			{
				Act = act,
				Type = type,
				Slot = slot,
				Value = value
			}, new Pending(0, act, type, slot, null, null, value)).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			_io.Release();
		}
		_changed();
	}

	public async Task SendAsync(string type, string? name, byte[] data, string? thumb, bool temporaryServiceConsent = false)
	{
		await SendAsyncCore(type, name, data, thumb, temporaryServiceConsent).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task SendAsyncCore(string type, string? name, byte[] data, string? thumb, bool temporaryServiceConsent, string? requiredTarget = null, int? requiredGeneration = null, Func<bool>? resumeAllowed = null, long? requiredEpoch = null, string? requiredInstance = null)
	{
		Func<bool> resumeAllowed2 = resumeAllowed;
		if (PowerSuspended)
		{
			Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNi());
			_changed();
			return;
		}
		CancelStartupRestore();
		bool lc3 = requiredTarget == null && Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm();
		bool h2 = requiredTarget != null || Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE();
		string target;
		long? epoch;
		string instance;
		lock (_gate)
		{
			target = requiredTarget ?? (h2 ? _dev.TargetKey : null);
			epoch = requiredEpoch ?? (h2 ? _dev.ControlEpoch : null);
			instance = requiredInstance ?? (h2 ? _dev.ControlInstance : null);
		}
		if (h2 && !SameTarget())
		{
			Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mg());
			_changed();
			return;
		}
		int stopGeneration = requiredGeneration ?? Volatile.Read(ref _hydroShift2StopGeneration);
		if (Cancelled())
		{
			Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG());
			_changed();
			return;
		}
		bool flag = h2;
		string text;
		if (flag)
		{
			bool flag2 = !temporaryServiceConsent;
			if (!flag2)
			{
				text = type;
				flag2 = (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk())) || 1 == 0;
			}
			flag = flag2;
		}
		if (flag)
		{
			Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, (!temporaryServiceConsent) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mj() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL());
			_changed();
			return;
		}
		if (h2 && type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk())
		{
			string[] media = _dev.Media;
			if (media == null || !media.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk()))
			{
				Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExC());
				_changed();
				return;
			}
		}
		flag = lc3;
		if (flag)
		{
			text = type;
			flag = (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl())) || 1 == 0;
		}
		if (flag)
		{
			Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL());
			_changed();
			return;
		}
		int num = (h2 ? ((type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk()) ? 25165824 : 153600) : ((!lc3) ? ((type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk()) ? 25165824 : 16777216) : ((type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl()) ? 16777216 : 60000)));
		text = type;
		if ((!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl())) || 1 == 0 || (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && !lc3) || data.Length < 32 || data.Length > num)
		{
			Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml());
			_changed();
			return;
		}
		RgbLcdFileDto rec = new RgbLcdFileDto
		{
			Type = type,
			Name = CleanName(name),
			Thumb = CleanThumb(thumb),
			Kb = (data.Length + 1023) / 1024
		};
		int slot = (lc3 ? ((type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl()) ? 5 : 9) : 0);
		await _io.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		bool stageLocked = false;
		try
		{
			SetPct(0);
			if (Cancelled())
			{
				Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG());
				return;
			}
			if (lc3 && type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl())
			{
				try
				{
					data = await _normalizeLc3(data).ConfigureAwait(continueOnCapturedContext: false);
					if (!Lc3Avi.Validate(data, out Lc3Avi.Info _, out text))
					{
						throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMc());
					}
					rec.Kb = (data.Length + 1023) / 1024;
				}
				catch (Exception ex)
				{
					string message = ex.Message;
					text = ((message == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flz()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.flz() : ((message == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMa() || message == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMA()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMa() : ((!(message == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMb()) && !(message == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMB())) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMc() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fMb())));
					string text2 = text;
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRe() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRF() + ex.GetType().Name);
					Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, text2);
					return;
				}
			}
			if (PowerSuspended)
			{
				Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNi());
				return;
			}
			if (Cancelled())
			{
				Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG());
				return;
			}
			if (h2 && _dev.Streaming)
			{
				if (requiredTarget != null)
				{
					Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG());
					return;
				}
				NetworkHelperClient.RgbLcdReply rgbLcdReply = await _send(new RgbLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq(),
					ExpectedFamily = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE(),
					ExpectedTarget = target,
					ExpectedControlInstance = instance
				}).ConfigureAwait(continueOnCapturedContext: false);
				Absorb(rgbLcdReply);
				if (rgbLcdReply.Lcd?.ControlInstance != instance)
				{
					Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG());
					return;
				}
				epoch = rgbLcdReply.Lcd?.ControlEpoch;
				long deadline = Environment.TickCount64 + 30000;
				while ((object)rgbLcdReply != null && rgbLcdReply.Reached && rgbLcdReply.Ok)
				{
					RgbLcdDto lcd = rgbLcdReply.Lcd;
					if (lcd == null || (!lcd.Streaming && !(lcd.Job?.Running ?? false)) || Environment.TickCount64 >= deadline)
					{
						break;
					}
					await Task.Delay(100).ConfigureAwait(continueOnCapturedContext: false);
					rgbLcdReply = await _send(new RgbLcdRequestDto
					{
						Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp(),
						ExpectedFamily = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE()
					}).ConfigureAwait(continueOnCapturedContext: false);
					Absorb(rgbLcdReply);
				}
				if (rgbLcdReply.Reached && rgbLcdReply.Ok)
				{
					RgbLcdDto lcd2 = rgbLcdReply.Lcd;
					if (lcd2 != null && !lcd2.Streaming && !lcd2.PendingRecovery && !(lcd2.Job?.Running ?? false))
					{
						goto IL_0a91;
					}
				}
				Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, rgbLcdReply.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mJ());
				return;
			}
			goto IL_0a91;
			IL_0a91:
			await StageLock.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
			stageLocked = true;
			if (PowerSuspended)
			{
				Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fNi());
			}
			else if (Cancelled())
			{
				Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG());
			}
			else
			{
				if (!(await StepAsync(new RgbLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
					Type = type,
					Size = data.Length,
					Slot = slot,
					TemporaryServiceConsent = (h2 && temporaryServiceConsent),
					ExpectedFamily = (h2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE() : null),
					ExpectedTarget = target,
					ExpectedControlEpoch = epoch,
					ExpectedControlInstance = instance
				}).ConfigureAwait(continueOnCapturedContext: false)))
				{
					return;
				}
				int parts = (data.Length + 196608 - 1) / 196608;
				for (int i = 0; i < parts; i++)
				{
					if (Cancelled())
					{
						Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG());
						return;
					}
					int num2 = Math.Min(196608, data.Length - i * 196608);
					byte[] array = new byte[num2];
					Buffer.BlockCopy(data, i * 196608, array, 0, num2);
					if (!(await StepAsync(new RgbLcdRequestDto
					{
						Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
						Seq = i,
						Data = array,
						ExpectedFamily = (h2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE() : null),
						ExpectedTarget = target,
						ExpectedControlEpoch = epoch,
						ExpectedControlInstance = instance
					}).ConfigureAwait(continueOnCapturedContext: false)))
					{
						if (Cancelled())
						{
							Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG());
						}
						return;
					}
					SetPct(lc3 ? Math.Min(99, (i + 1) * 100 / parts) : ((i + 1) * 100 / parts));
				}
				if (Cancelled())
				{
					Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG());
					return;
				}
				await CallAsync(new RgbLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf(),
					Type = (lc3 ? type : null),
					Slot = slot,
					ExpectedFamily = (h2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE() : null),
					ExpectedTarget = target,
					ExpectedControlEpoch = epoch,
					ExpectedControlInstance = instance
				}, new Pending(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), type, -1, rec, data, -1, Automatic: false, null, PowerOn: false, RestoreScene: false, null, h2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE() : null, target, epoch, instance)).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		finally
		{
			lock (_gate)
			{
				_sendPct = null;
			}
			if (stageLocked)
			{
				StageLock.Release();
			}
			_io.Release();
			_changed();
		}
		bool Cancelled()
		{
			if (h2)
			{
				if (Volatile.Read(ref _hydroShift2Closing) == 0 && stopGeneration == Volatile.Read(ref _hydroShift2StopGeneration) && SameTarget() && (!epoch.HasValue || _dev.ControlEpoch == epoch) && (instance == null || !(_dev.ControlInstance != instance)))
				{
					if (resumeAllowed2 != null)
					{
						return !resumeAllowed2();
					}
					return false;
				}
				return true;
			}
			return false;
		}
		bool SameTarget()
		{
			lock (_gate)
			{
				return _dev.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE() && target != null && _dev.TargetKey == target;
			}
		}
	}

	internal static async Task<NetworkHelperClient.RgbLcdReply?> PushAsync(Func<RgbLcdRequestDto, Task<NetworkHelperClient.RgbLcdReply>> send, string type, byte[] data, Func<bool>? eligible = null)
	{
		await StageLock.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (eligible != null && !eligible())
			{
				return null;
			}
			NetworkHelperClient.RgbLcdReply rgbLcdReply = await send(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
				Type = type,
				Size = data.Length
			}).ConfigureAwait(continueOnCapturedContext: false);
			if (!rgbLcdReply.Reached || !rgbLcdReply.Ok)
			{
				return null;
			}
			int i = 0;
			for (int at = 0; at < data.Length; at += 196608)
			{
				byte[] array = new byte[Math.Min(196608, data.Length - at)];
				Buffer.BlockCopy(data, at, array, 0, array.Length);
				rgbLcdReply = await send(new RgbLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
					Seq = i,
					Data = array
				}).ConfigureAwait(continueOnCapturedContext: false);
				if (!rgbLcdReply.Reached || !rgbLcdReply.Ok)
				{
					return null;
				}
				i++;
			}
			return await send(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf()
			}).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			StageLock.Release();
		}
	}

	private void SetPct(int p)
	{
		lock (_gate)
		{
			_sendPct = p;
		}
		_changed();
	}

	private async Task<NetworkHelperClient.RgbLcdReply> SendRetryAsync(RgbLcdRequestDto req, bool retry, Func<bool>? eligible = null)
	{
		Func<bool> eligible2 = eligible;
		Func<bool> func = eligible2;
		if (func != null && !func())
		{
			return new NetworkHelperClient.RgbLcdReply(Reached: false, Ok: false, OldHelper: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG(), null);
		}
		NetworkHelperClient.RgbLcdReply rgbLcdReply = GuardReply(await _send(req).ConfigureAwait(continueOnCapturedContext: false));
		int i = 1;
		while (retry && i < 12 && (object)rgbLcdReply != null && rgbLcdReply.Reached && !rgbLcdReply.Ok && rgbLcdReply.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi())
		{
			await Task.Delay(BusyWaitMs).ConfigureAwait(continueOnCapturedContext: false);
			Func<bool> func2 = eligible2;
			if (func2 != null && !func2())
			{
				return new NetworkHelperClient.RgbLcdReply(Reached: false, Ok: false, OldHelper: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG(), null);
			}
			rgbLcdReply = GuardReply(await _send(req).ConfigureAwait(continueOnCapturedContext: false));
			i++;
		}
		return rgbLcdReply;
		NetworkHelperClient.RgbLcdReply GuardReply(NetworkHelperClient.RgbLcdReply reply)
		{
			if (eligible2 != null)
			{
				RgbLcdDto lcd = reply.Lcd;
				if (lcd != null)
				{
					if ((req.ExpectedFamily != null && req.ExpectedFamily != lcd.Family) || (req.ExpectedTarget != null && req.ExpectedTarget != lcd.TargetKey))
					{
						return reply with
						{
							Ok = false,
							Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mg()
						};
					}
					if ((req.ExpectedControlInstance != null && req.ExpectedControlInstance != lcd.ControlInstance) || (req.ExpectedControlEpoch.HasValue && req.ExpectedControlEpoch != lcd.ControlEpoch))
					{
						return reply with
						{
							Ok = false,
							Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG()
						};
					}
					return reply;
				}
			}
			return reply;
		}
	}

	private async Task<bool> StepAsync(RgbLcdRequestDto req)
	{
		NetworkHelperClient.RgbLcdReply rgbLcdReply = await _send(req).ConfigureAwait(continueOnCapturedContext: false);
		Absorb(rgbLcdReply);
		if (rgbLcdReply.Reached && rgbLcdReply.Ok)
		{
			return true;
		}
		Finish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, rgbLcdReply.OldHelper ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExC() : (rgbLcdReply.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMC()));
		return false;
	}

	private async Task CallAsync(RgbLcdRequestDto req, Pending? pending, Func<bool>? eligible = null)
	{
		NetworkHelperClient.RgbLcdReply rgbLcdReply = await SendRetryAsync(req, (object)pending != null && !pending.Automatic, eligible).ConfigureAwait(continueOnCapturedContext: false);
		Absorb(rgbLcdReply);
		if ((object)pending == null)
		{
			return;
		}
		if (!rgbLcdReply.Reached || !rgbLcdReply.Ok || rgbLcdReply.Lcd?.Job == null)
		{
			string err = (rgbLcdReply.OldHelper ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExC() : (rgbLcdReply.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMC()));
			string powerKey = pending.PowerKey;
			if (powerKey != null)
			{
				PowerFailed(powerKey, pending.Automatic, err);
			}
			else if (pending.StandbyKey != null)
			{
				StandbyFailed(pending.Automatic, err, rgbLcdReply.Lcd == null);
			}
			else if (!pending.Automatic)
			{
				Finish(pending.Act, ok: false, err);
			}
		}
		else
		{
			lock (_gate)
			{
				_pending = pending with
				{
					Id = rgbLcdReply.Lcd.Job.Id
				};
			}
			Absorb(rgbLcdReply);
		}
	}

	private void Absorb(NetworkHelperClient.RgbLcdReply r)
	{
		bool flag = false;
		lock (_gate)
		{
			if (r.OldHelper)
			{
				_old = true;
				_standbyKnown = false;
			}
			RgbLcdDto d = r.Lcd;
			if (d == null)
			{
				return;
			}
			if (_dev.Streaming && !d.Streaming)
			{
				RgbLcdJobDto job = d.Job;
				if (job != null && !job.Running && !job.Ok && job.Err != null && (object)_pending == null)
				{
					FinishLocked(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), ok: false, job.Err);
				}
			}
			if (_hydroShift2MediaTarget != null && (d.Family != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE() || d.TargetKey != _hydroShift2MediaTarget))
			{
				_hydroShift2Now = null;
				_hydroShift2Media = null;
				_hydroShift2MediaTarget = null;
			}
			if (_dev.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE() && (d.Family != _dev.Family || d.TargetKey != _dev.TargetKey))
			{
				_powerConfirmedOff = false;
				_power.Remove(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE());
			}
			_dev = d;
			Pending pending = _pending;
			if ((object)pending != null && pending.ExpectedFamily != null && (pending.ExpectedFamily != d.Family || d.Job?.Id != pending.Id || (pending.ExpectedTarget != null && d.TargetKey != pending.ExpectedTarget) || (pending.ExpectedControlEpoch.HasValue && d.ControlEpoch != pending.ExpectedControlEpoch) || (pending.ExpectedControlInstance != null && d.ControlInstance != pending.ExpectedControlInstance)))
			{
				_pending = null;
				string err = ((!(pending.ExpectedFamily != d.Family) && (pending.ExpectedTarget == null || !(d.TargetKey != pending.ExpectedTarget))) ? (((pending.ExpectedControlEpoch.HasValue && d.ControlEpoch != pending.ExpectedControlEpoch) || (pending.ExpectedControlInstance != null && d.ControlInstance != pending.ExpectedControlInstance)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwW()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mg());
				string powerKey = pending.PowerKey;
				if (powerKey != null)
				{
					PowerFailed(powerKey, pending.Automatic, err);
				}
				else
				{
					FinishLocked(pending.Act, ok: false, err);
				}
			}
			if (d == null || !(d.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op()) || d.Gen != 2)
			{
				_standbyKnown = false;
			}
			else if (!_old && StandbySupported(d))
			{
				_standbyKnown = true;
			}
			if (PowerKey(d) != _powerConfirmedKey || d.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() || d.Backlight != 0)
			{
				_powerConfirmedOff = false;
			}
			Pending pending2 = _pending;
			if ((object)pending2 != null && pending2.PowerKey != null && (PowerKey(d) != pending2.PowerKey || d.Job?.Id != pending2.Id || d.Job.Act != (pending2.RestoreScene ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM())))
			{
				_pending = null;
				PowerFailed(pending2.PowerKey, pending2.Automatic, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwW());
			}
			if (d.Family != null && _powerTransitionKey != null && PowerKey(d) != _powerTransitionKey)
			{
				if (_powerTransitionKey == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE())
				{
					if (_powerErr != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mg())
					{
						PowerFailed(_powerTransitionKey, automatic: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mg());
					}
				}
				else
				{
					_powerPending = (_powerHold = (_powerOnRequested = (_powerRestoreReady = false)));
					_powerTransitionKey = null;
					_powerErr = null;
				}
			}
			Pending pending3 = _pending;
			if ((object)pending3 != null && pending3.StandbyKey != null && (d == null || !(d.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op()) || d.Gen != 2 || d.Job?.Id != pending3.Id || d.Job.Act != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS()))
			{
				_pending = null;
				StandbyFailed(pending3.Automatic, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwW(), unknown: true);
			}
			if (d.Family != null && _standbyKey != null && PowerKey(d) != _standbyKey)
			{
				_standbyPending = false;
				_standbyKey = null;
				_standbyErr = null;
			}
			Pending pending4 = _pending;
			if ((object)pending4 != null && pending4.Automatic && pending4.PowerKey == null && pending4.StandbyKey == null && d.Job?.Id != pending4.Id)
			{
				_pending = null;
			}
			Pending pending5 = _pending;
			if ((object)pending5 != null)
			{
				RgbLcdJobDto job2 = d.Job;
				if (job2 != null && job2.Id == pending5.Id && !job2.Running)
				{
					_pending = null;
					if (pending5.StandbyKey != null)
					{
						if (!job2.Ok || d.State != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() || !StandbySupported(d) || d.StandbyBacklight != pending5.Value)
						{
							StandbyFailed(pending5.Automatic, job2.Err ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eww());
						}
						else
						{
							_standbyPending = false;
							_standbyErr = null;
							flag = true;
							if (!pending5.Automatic)
							{
								FinishLocked(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS(), ok: true, null);
							}
						}
					}
					else
					{
						string powerKey2 = pending5.PowerKey;
						if (powerKey2 != null)
						{
							if (!job2.Ok || d.State != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() || (pending5.PowerOn ? (d.Backlight <= 0) : ((byte)d.Backlight != 0)))
							{
								PowerFailed(powerKey2, pending5.Automatic, job2.Err ?? ((d.State != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()) ? (d.Why ?? d.State) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwX()));
							}
							else
							{
								_powerConfirmedKey = powerKey2;
								_powerConfirmedOff = !pending5.PowerOn;
								if (pending5.PowerOn && !_powerSystemInfo && !pending5.RestoreScene && d.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm() && _lc3ShownType != null)
								{
									_powerRestoreReady = true;
								}
								else
								{
									PowerRecordLocked(powerKey2).Off = !pending5.PowerOn;
									_powerPending = (_powerHold = (_powerOnRequested = false));
									_powerErr = null;
									flag = true;
									if (!pending5.Automatic)
									{
										FinishLocked(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), ok: true, null);
									}
								}
							}
						}
						else if (pending5.Automatic)
						{
							if (job2.Ok)
							{
								_restoreDone = true;
								LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewx() + pending5.Type + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oz() + pending5.Slot + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwY());
							}
						}
						else
						{
							if (job2.Ok)
							{
								flag = Apply(pending5, job2);
							}
							FinishLocked(pending5.Act, job2.Ok, job2.Err);
						}
					}
				}
			}
			bool flag2 = d.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && d.StorageMapKnown;
			if (flag2)
			{
				string family = d.Family;
				flag2 = (!(family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb()) && !(family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA()) && !(family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm()) && !(family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE())) || 1 == 0;
			}
			if (flag2)
			{
				int count = _files.Count;
				_files.RemoveAll((RgbLcdFileDto f) => (((f.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA()) ? d.Gif : d.Jpg) & (1 << f.Slot)) == 0);
				RgbLcdSlotDto shown = _shown;
				if (shown != null && (((shown.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA()) ? d.Gif : d.Jpg) & (1 << shown.Slot)) == 0)
				{
					_shown = null;
					flag = true;
				}
				flag |= count != _files.Count;
			}
		}
		if (flag)
		{
			Save();
		}
	}

	private static bool Lc3Slot(string? type, int slot)
	{
		if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK()) || slot != 9)
		{
			if (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl())
			{
				return slot == 5;
			}
			return false;
		}
		return true;
	}

	private bool Apply(Pending p, RgbLcdJobDto j)
	{
		int num;
		if (p.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg())
		{
			int value = p.Value;
			if (value >= 1 && value <= 100)
			{
				num = ((PowerKey(_dev) != null) ? 1 : 0);
				goto IL_0056;
			}
		}
		num = 0;
		goto IL_0056;
		IL_0056:
		bool flag = (byte)num != 0;
		if (flag)
		{
			PowerRecordLocked(PowerKey(_dev)).Restore = p.Value;
		}
		if (_dev.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm())
		{
			if (p.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() && p.File != null && Lc3Slot(p.Type, j.Slot))
			{
				p.File.Slot = j.Slot;
				if (p.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl())
				{
					_lc3Animation = p.File;
				}
				else
				{
					_lc3File = p.File;
				}
				_lc3ShownType = p.Type;
				return true;
			}
			if (p.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK() && Lc3Slot(p.Type, p.Slot))
			{
				_lc3ShownType = p.Type;
				return true;
			}
			if (p.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk() && Lc3Slot(p.Type, p.Slot))
			{
				if (p.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl())
				{
					_lc3Animation = null;
				}
				else
				{
					_lc3File = null;
				}
				if (_lc3ShownType == p.Type)
				{
					_lc3ShownType = null;
				}
				return true;
			}
			if (p.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL())
			{
				_lc3ShownType = null;
				return true;
			}
			return flag;
		}
		string type;
		if (_dev.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE())
		{
			bool flag2 = p.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() && p.File != null;
			if (flag2)
			{
				type = p.Type;
				flag2 = ((type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() || type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk()) ? true : false);
			}
			if (flag2)
			{
				_hydroShift2Now = new RgbLcdFileDto
				{
					Type = p.Type,
					Name = p.File.Name,
					Thumb = p.File.Thumb,
					Kb = p.File.Kb,
					Slot = -1
				};
				_hydroShift2Media = p.Data;
				_hydroShift2MediaTarget = p.ExpectedTarget;
			}
			return false;
		}
		if (_dev.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb())
		{
			bool flag3 = p.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() && p.File != null && p.Data != null;
			if (flag3)
			{
				type = p.Type;
				flag3 = ((type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() || type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk()) ? true : false);
			}
			if (flag3)
			{
				_stream?.SaveContent(p.Type, p.Data, p.File.Name, p.File.Thumb);
				_now = new RgbLcdFileDto
				{
					Type = p.Type,
					Name = p.File.Name,
					Thumb = p.File.Thumb,
					Kb = p.File.Kb,
					Slot = -1
				};
			}
			else if (p.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg())
			{
				int value2 = p.Value;
				if (value2 >= 0 && value2 <= 100)
				{
					_stream?.SaveBright(p.Value);
				}
			}
			return flag;
		}
		type = p.Act;
		if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO()))
		{
			if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK()))
			{
				if (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk())
				{
					_files.RemoveAll((RgbLcdFileDto f) => f.Type == p.Type && f.Slot == p.Slot);
					RgbLcdSlotDto shown = _shown;
					if (shown != null && shown.Type == p.Type && shown.Slot == p.Slot)
					{
						_shown = null;
					}
					return true;
				}
				if (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL())
				{
					_shown = null;
					return true;
				}
			}
			else if (p.Type != null)
			{
				_shown = new RgbLcdSlotDto
				{
					Type = p.Type,
					Slot = p.Slot
				};
				return true;
			}
		}
		else if (p.File != null && j.Slot >= 0 && j.Slot < ((_dev.Gen == 3) ? 10 : 8))
		{
			_files.RemoveAll((RgbLcdFileDto f) => f.Type == p.File.Type && f.Slot == j.Slot);
			p.File.Slot = j.Slot;
			_files.Add(p.File);
			_shown = new RgbLcdSlotDto
			{
				Type = p.File.Type,
				Slot = j.Slot
			};
			return true;
		}
		return flag;
	}

	private void Finish(string act, bool ok, string? err)
	{
		lock (_gate)
		{
			FinishLocked(act, ok, err);
		}
	}

	private void FinishLocked(string act, bool ok, string? err)
	{
		_result.Seq++;
		_result.Act = act;
		_result.Ok = ok;
		_result.Err = (ok ? null : err);
	}

	internal static string CleanName(string? n)
	{
		string text = new string((n ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Where(delegate(char c)
		{
			bool flag = !char.IsControl(c);
			if (flag)
			{
				bool flag2;
				switch (c)
				{
				case '\u202a':
				case '\u202b':
				case '\u202c':
				case '\u202d':
				case '\u202e':
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = !flag2;
			}
			return flag;
		}).ToArray()).Trim();
		if (text.Length <= 64)
		{
			return text;
		}
		return text.Substring(0, 64);
	}

	internal static string? CleanThumb(string? t)
	{
		if (t == null || t.Length > 16384 || !t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewy(), StringComparison.Ordinal))
		{
			return null;
		}
		for (int i = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewy().Length; i < t.Length; i++)
		{
			bool flag;
			switch (t[i])
			{
			case '+':
			case '/':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
			case '=':
			case 'A':
			case 'B':
			case 'C':
			case 'D':
			case 'E':
			case 'F':
			case 'G':
			case 'H':
			case 'I':
			case 'J':
			case 'K':
			case 'L':
			case 'M':
			case 'N':
			case 'O':
			case 'P':
			case 'Q':
			case 'R':
			case 'S':
			case 'T':
			case 'U':
			case 'V':
			case 'W':
			case 'X':
			case 'Y':
			case 'Z':
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
			case 'g':
			case 'h':
			case 'i':
			case 'j':
			case 'k':
			case 'l':
			case 'm':
			case 'n':
			case 'o':
			case 'p':
			case 'q':
			case 'r':
			case 's':
			case 't':
			case 'u':
			case 'v':
			case 'w':
			case 'x':
			case 'y':
			case 'z':
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (!flag)
			{
				return null;
			}
		}
		return t;
	}

	private void Load()
	{
		if (_store == null || !File.Exists(_store))
		{
			return;
		}
		try
		{
			Store store = JsonSerializer.Deserialize<Store>(File.ReadAllText(_store), Json);
			_files = (store?.Files ?? new List<RgbLcdFileDto>()).Where(delegate(RgbLcdFileDto f)
			{
				string type2 = f.Type;
				if (type2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() || ((type2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA()) ? true : false))
				{
					int slot2 = f.Slot;
					if (slot2 >= 0)
					{
						return slot2 < 10;
					}
					return false;
				}
				return false;
			}).Select(delegate(RgbLcdFileDto f)
			{
				f.Thumb = CleanThumb(f.Thumb);
				f.Name = CleanName(f.Name);
				return f;
			}).Take(20)
				.ToList();
			RgbLcdSlotDto rgbLcdSlotDto = store?.Shown;
			string type;
			bool flag;
			if (rgbLcdSlotDto != null)
			{
				type = rgbLcdSlotDto.Type;
				if (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() || type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA())
				{
					int slot = rgbLcdSlotDto.Slot;
					if (slot >= 0 && slot < 10)
					{
						flag = true;
						goto IL_00e6;
					}
				}
			}
			flag = false;
			goto IL_00e6;
			IL_00e6:
			_shown = (flag ? rgbLcdSlotDto : null);
			RgbLcdFileDto rgbLcdFileDto = store?.Lc3File;
			if (rgbLcdFileDto != null && rgbLcdFileDto.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() && rgbLcdFileDto.Slot == 9)
			{
				rgbLcdFileDto.Thumb = CleanThumb(rgbLcdFileDto.Thumb);
				rgbLcdFileDto.Name = CleanName(rgbLcdFileDto.Name);
				_lc3File = rgbLcdFileDto;
			}
			RgbLcdFileDto rgbLcdFileDto2 = store?.Lc3Animation;
			if (rgbLcdFileDto2 != null && rgbLcdFileDto2.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl() && rgbLcdFileDto2.Slot == 5)
			{
				rgbLcdFileDto2.Thumb = CleanThumb(rgbLcdFileDto2.Thumb);
				rgbLcdFileDto2.Name = CleanName(rgbLcdFileDto2.Name);
				_lc3Animation = rgbLcdFileDto2;
			}
			_power = (store?.Power ?? new Dictionary<string, PowerRecord>()).Where(delegate(KeyValuePair<string, PowerRecord> p)
			{
				string key = p.Key;
				return (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRb() || key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRC() || key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm() || ((key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb()) ? true : false)) && p.Value != null;
			}).ToDictionary<KeyValuePair<string, PowerRecord>, string, PowerRecord>((KeyValuePair<string, PowerRecord> p) => p.Key, delegate(KeyValuePair<string, PowerRecord> p)
			{
				PowerRecord obj = new PowerRecord
				{
					Off = p.Value.Off
				};
				int restore = p.Value.Restore;
				obj.Restore = ((restore >= 1 && restore <= 100) ? p.Value.Restore : 100);
				obj.StandbyOff = ((p.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRb()) ? p.Value.StandbyOff : null);
				restore = p.Value.StandbyRestore;
				obj.StandbyRestore = ((restore >= 1 && restore <= 100) ? p.Value.StandbyRestore : 100);
				return obj;
			}, StringComparer.Ordinal);
			type = store?.Lc3ShownType;
			flag = ((type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() || type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nl()) ? true : false);
			ref string? lc3ShownType = ref _lc3ShownType;
			string text = ((!flag) ? ((store != null && store.Lc3Shown) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() : null) : store.Lc3ShownType);
			lc3ShownType = text;
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is JsonException) ? 1 : 0) != 0)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwZ() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewz());
		}
	}

	private void Save()
	{
		if (_store == null)
		{
			return;
		}
		string contents;
		lock (_gate)
		{
			contents = JsonSerializer.Serialize(new Store
			{
				Power = _power,
				Files = _files,
				Shown = _shown,
				Lc3File = _lc3File,
				Lc3Animation = _lc3Animation,
				Lc3ShownType = _lc3ShownType,
				Lc3Shown = (_lc3ShownType == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK())
			}, Json);
		}
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(_store));
			string text = _store + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU();
			File.WriteAllText(text, contents);
			File.Move(text, _store, overwrite: true);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXA() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}
}
