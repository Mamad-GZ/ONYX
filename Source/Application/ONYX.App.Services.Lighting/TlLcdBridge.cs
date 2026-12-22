using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class TlLcdBridge : IDisposable
{
	public sealed class Options
	{
		public required string Directory { get; init; }

		public required Func<TlLcdRequestDto, Task<NetworkHelperClient.TlLcdReply>> Send { get; init; }

		public required Func<LcdSensors> Sensors { get; init; }

		public required Func<bool> Allowed { get; init; }

		public Action Changed { get; init; } = delegate
		{
		};

	}

	private readonly HashSet<string> _calibrating = new HashSet<string>(StringComparer.Ordinal);

	private readonly Dictionary<string, string> _restoredBindings = new Dictionary<string, string>(StringComparer.Ordinal);

	private long _calibrationUntil;

	private long _calibrationRenew;

	private static readonly JsonSerializerOptions Json = new JsonSerializerOptions
	{
		WriteIndented = true
	};

	private readonly Options _o;

	private readonly object _stateGate = new object();

	private readonly SemaphoreSlim _operation = new SemaphoreSlim(1, 1);

	private readonly Dictionary<string, TlLcdSavedTarget> _saved = new Dictionary<string, TlLcdSavedTarget>(StringComparer.Ordinal);

	private readonly Dictionary<string, string> _preview = new Dictionary<string, string>(StringComparer.Ordinal);

	private readonly Dictionary<string, TlLcdSettings> _previewSettings = new Dictionary<string, TlLcdSettings>(StringComparer.Ordinal);

	private readonly Dictionary<string, long> _previewVersions = new Dictionary<string, long>(StringComparer.Ordinal);

	private long _previewVersion;

	private readonly HashSet<string> _engaged = new HashSet<string>(StringComparer.Ordinal);

	private readonly Dictionary<string, long> _retryAfter = new Dictionary<string, long>(StringComparer.Ordinal);

	private readonly List<string> _order = new List<string>();

	private readonly Dictionary<string, int> _numbers = new Dictionary<string, int>(StringComparer.Ordinal);

	private TlLcdDto _native = new TlLcdDto();

	private TlLcdWebResult _result = new TlLcdWebResult();

	private Timer? _timer;

	private byte[]? _blank;

	private int _busy;

	private int _disposed;

	private long _generation;

	private long _lastInfo;

	private long _viewUntil;

	private long _lastRenew;

	private long _lastPlaybackSave;

	private string? _waitingTarget;

	private string? _error;

	private readonly TlLcdMediaLibrary _library;

	private readonly Dictionary<string, TlLcdSavedGroup> _groups = new Dictionary<string, TlLcdSavedGroup>(StringComparer.Ordinal);

	private readonly HashSet<string> _transactionTargets = new HashSet<string>(StringComparer.Ordinal);

	private readonly HashSet<string> _pendingFiles = new HashSet<string>(StringComparer.Ordinal);

	private CancellationTokenSource? _mediaCancellation;

	private CancellationTokenSource? _previewCancellation;

	private TlLcdMediaPreview? _mediaPreview;

	private TlLcdProgress? _progress;

	private readonly Dictionary<string, TlLcdLibraryItem> _presetMetadata = new Dictionary<string, TlLcdLibraryItem>(StringComparer.Ordinal);

	private readonly Dictionary<string, Task<TlLcdLibraryItem>> _presetJobs = new Dictionary<string, Task<TlLcdLibraryItem>>(StringComparer.Ordinal);

	private readonly CancellationTokenSource _presetLifetime = new CancellationTokenSource();

	private readonly Dictionary<string, TlLcdSystemBackground> _backgrounds = new Dictionary<string, TlLcdSystemBackground>(StringComparer.Ordinal);

	private readonly Dictionary<string, long> _systemEpoch = new Dictionary<string, long>(StringComparer.Ordinal);

	private readonly Dictionary<string, (string File, int Frame, long Sample)> _systemSent = new Dictionary<string, (string, int, long)>(StringComparer.Ordinal);

	private Timer? _systemTimer;

	private int _systemNext;

	private LcdSensors? _systemSensors;

	private long _systemSensorAt;

	public static TlLcdBridge? Shared { get; private set; }

	public Task PreviewAnimationAsync(TlLcdNativeMediaRequest request)
	{
		if (Volatile.Read(ref _disposed) != 0)
		{
			return Task.CompletedTask;
		}
		TlLcdComposition composition = TlLcdComposition.Clean(request.Composition, (request.Ids.Count > 0) ? request.Ids : request.Composition.Ids);
		TlLcdAnimation animation = TlLcdAnimation.Clean(request.Animation);
		long version;
		lock (_stateGate)
		{
			version = ++_previewVersion;
			foreach (string id in composition.Ids)
			{
				_previewVersions[id] = version;
				_previewSettings.Remove(id);
			}
		}
		return Task.Run(delegate
		{
			int frameIndex = (int)((double)Math.Max(0L, request.PositionMs) * (request.PositionIsPlayback ? 1.0 : animation.Speed) % 8000.0 / 8000.0 * 120.0);
			Dictionary<string, byte[]> dictionary = TlLcdAnimationRenderer.AnimationFrame(animation, composition, frameIndex, 120);
			lock (_stateGate)
			{
				foreach (KeyValuePair<string, byte[]> tile in dictionary)
				{
					if (_previewVersions.GetValueOrDefault(tile.Key) == version && !_previewSettings.ContainsKey(tile.Key) && Volatile.Read(ref _disposed) == 0 && _native.Fans.Any((TlLcdFanDto f) => f.Id == tile.Key))
					{
						_preview[tile.Key] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewy() + Convert.ToBase64String(tile.Value);
					}
				}
			}
			Notify();
		});
	}

	public Task SendAnimationAsync(TlLcdNativeMediaRequest request)
	{
		return PerformAsync(async delegate(long generation)
		{
			DemandAllowed();
			request.Animation = TlLcdAnimation.Clean(request.Animation);
			TlLcdComposition composition = TlLcdComposition.Clean(request.Composition, request.Ids);
			foreach (string id in composition.Ids)
			{
				Target(id);
			}
			string directory = NewWorkDirectory();
			using CancellationTokenSource cancellation = BeginMediaOperation();
			Dictionary<string, FileStream> outputs = new Dictionary<string, FileStream>(StringComparer.Ordinal);
			try
			{
				Dictionary<string, string> thumbs = new Dictionary<string, string>(StringComparer.Ordinal);
				foreach (string id2 in composition.Ids)
				{
					FileStream fileStream2 = (outputs[id2] = new FileStream(Path.Combine(directory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJV() + outputs.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrB()), FileMode.CreateNew, FileAccess.Write, FileShare.None));
					fileStream2.Write(new byte[6] { 80, 71, 70, 49, 120, 0 });
				}
				for (int frame = 0; frame < 120; frame++)
				{
					CheckCurrent(generation);
					cancellation.Token.ThrowIfCancellationRequested();
					foreach (KeyValuePair<string, byte[]> item in TlLcdAnimationRenderer.AnimationFrame(request.Animation, composition, frame, 120))
					{
						if (!TlLcdProtocol.ValidateJpeg(item.Value, out var reason))
						{
							throw new InvalidOperationException(reason);
						}
						if (!thumbs.ContainsKey(item.Key))
						{
							thumbs[item.Key] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewy() + Convert.ToBase64String(item.Value);
						}
						int num = (int)(Math.Round((double)(frame + 1) * 1000.0 / 15.0) - Math.Round((double)frame * 1000.0 / 15.0));
						int num2 = item.Value.Length;
						outputs[item.Key].Write(new byte[6]
						{
							(byte)num,
							(byte)(num >> 8),
							(byte)num2,
							(byte)(num2 >> 8),
							(byte)(num2 >> 16),
							(byte)(num2 >> 24)
						});
						outputs[item.Key].Write(item.Value);
					}
					if (frame % 10 == 0)
					{
						SetProgress(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRP(), (double)frame / 120.0);
						await RenewEngagedAsync(null).ConfigureAwait(continueOnCapturedContext: false);
					}
				}
				List<TlLcdEncodedTile> encoded = outputs.Select((KeyValuePair<string, FileStream> p) => new TlLcdEncodedTile(p.Key, p.Value.Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk(), thumbs[p.Key], 120)).ToList();
				foreach (FileStream value in outputs.Values)
				{
					await value.DisposeAsync().ConfigureAwait(continueOnCapturedContext: false);
				}
				outputs.Clear();
				await ApplyTilesAsync(encoded, request, composition, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nP(), request.Animation.Style, generation).ConfigureAwait(continueOnCapturedContext: false);
				if (composition.Ids.Count == 1 && request.Animation.Speed != 1.0)
				{
					await RequestAsync(new TlLcdRequestDto
					{
						Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kp(),
						Target = composition.Ids[0],
						Speed = request.Animation.Speed
					}).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			finally
			{
				foreach (FileStream value2 in outputs.Values)
				{
					value2.Dispose();
				}
				ClearWorkDirectory(directory);
				EndMediaOperation(cancellation);
			}
		}, report: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nP(), request.Ids);
	}

	public Task IdentifyAsync(IReadOnlyList<string> ids, string? color)
	{
		string color2 = color;
		return PerformAsync(async delegate(long generation)
		{
			DemandAllowed();
			if (_calibrating.Count > 0)
			{
				await EndCalibrationAsync(generation).ConfigureAwait(continueOnCapturedContext: false);
			}
			string[] array = ids.Distinct<string>(StringComparer.Ordinal).Take(36).ToArray();
			if (array.Length == 0)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYB());
			}
			string[] array2 = array;
			foreach (string id3 in array2)
			{
				Target(id3);
			}
			lock (_stateGate)
			{
				SnapshotGroupClocksLocked();
				array2 = array;
				foreach (string item in array2)
				{
					_calibrating.Add(item);
					_engaged.Remove(item);
				}
				_calibrationUntil = Environment.TickCount64 + 6000;
			}
			try
			{
				string[] array3 = array;
				string[] array4 = array3;
				foreach (string text in array4)
				{
					byte[] data = TlLcdFrameRenderer.Solid(color2 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJW());
					string id2 = text;
					TlLcdDto dto = await RequestAsync(new TlLcdRequestDto
					{
						Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(),
						Target = text,
						Data = data,
						ClearData = TlLcdFrameRenderer.Blank(),
						Brightness = 100,
						Rotation = 0
					});
					await AwaitJobAsync(id2, dto, generation).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch
			{
				try
				{
					await EndCalibrationAsync(generation).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (Exception)
				{
				}
				throw;
			}
		}, report: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYc(), ids);
	}

	private float? Rpm(string id)
	{
		lock (_stateGate)
		{
			return _native.Fans.FirstOrDefault((TlLcdFanDto f) => f.Id == id)?.Rpm;
		}
	}

	public Task RenameAsync(string id, string? name)
	{
		string name2 = name;
		return PerformAsync(delegate
		{
			TlLcdSavedTarget tlLcdSavedTarget = Target(id);
			tlLcdSavedTarget.Name = (string.IsNullOrWhiteSpace(name2) ? null : new string((from c in name2.Trim()
				where !char.IsControl(c)
				select c).Take(64).ToArray()));
			CommitTarget(tlLcdSavedTarget);
			return Task.CompletedTask;
		}, report: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYD(), new string[1] { id });
	}

	public Task CalibrateAsync(IReadOnlyList<TlLcdCalibration> assignments)
	{
		return PerformAsync(async delegate(long generation)
		{
			if (assignments.Count == 0 || assignments.Count > 36 || assignments.Select((TlLcdCalibration a) => a.Id).Distinct<string>(StringComparer.Ordinal).Count() != assignments.Count)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pQ());
			}
			List<TlLcdSavedTarget> entries = new List<TlLcdSavedTarget>();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			lock (_stateGate)
			{
				foreach (TlLcdSavedTarget item2 in _saved.Values.Where((TlLcdSavedTarget s) => !assignments.Any((TlLcdCalibration a) => a.Id == s.Id) && (s.Calibration?.Port).HasValue))
				{
					TlLcdCalibration calibration = item2.Calibration;
					hashSet.Add((calibration.ControllerId ?? calibration.ControllerLabel ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + calibration.Port + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + calibration.Position);
				}
			}
			foreach (TlLcdCalibration assignment in assignments)
			{
				TlLcdSavedTarget tlLcdSavedTarget = Target(assignment.Id);
				int? port = assignment.Port;
				bool flag = ((!port.HasValue || (uint)(port.GetValueOrDefault() - 2) <= 2u) ? true : false);
				bool flag2 = !flag;
				if (!flag2)
				{
					int? position = assignment.Position;
					bool flag3 = ((!position.HasValue || (uint)(position.GetValueOrDefault() - 1) <= 2u) ? true : false);
					flag2 = !flag3;
				}
				if (flag2 || assignment.Port.HasValue != assignment.Position.HasValue)
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pQ());
				}
				if (!string.IsNullOrEmpty(assignment.ControllerId) && !assignment.Port.HasValue)
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pQ());
				}
				string text = (string.IsNullOrWhiteSpace(assignment.ControllerLabel) ? null : new string((from c in assignment.ControllerLabel.Trim()
					where !char.IsControl(c)
					select c).Take(64).ToArray()));
				if (assignment.Port.HasValue)
				{
					string item = (assignment.ControllerId ?? text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + assignment.Port + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + assignment.Position;
					if (!hashSet.Add(item))
					{
						throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJx());
					}
				}
				tlLcdSavedTarget.Calibration = new TlLcdCalibration
				{
					Id = tlLcdSavedTarget.Id,
					ControllerId = assignment.ControllerId,
					ControllerLabel = text,
					Port = assignment.Port,
					Position = assignment.Position
				};
				entries.Add(tlLcdSavedTarget);
			}
			List<TlLcdSavedTarget> previous = entries.Select((TlLcdSavedTarget e) => Target(e.Id)).ToList();
			try
			{
				foreach (TlLcdSavedTarget item3 in entries)
				{
					CheckCurrent(generation);
					await BindAsync(item3).ConfigureAwait(continueOnCapturedContext: false);
				}
				lock (_stateGate)
				{
					foreach (TlLcdSavedTarget item4 in entries)
					{
						_saved[item4.Id] = item4;
					}
					try
					{
						SaveLocked();
					}
					catch
					{
						foreach (TlLcdSavedTarget item5 in previous)
						{
							_saved[item5.Id] = item5;
						}
						throw;
					}
				}
			}
			catch
			{
				foreach (TlLcdSavedTarget entry in previous)
				{
					try
					{
						await BindAsync(entry).ConfigureAwait(continueOnCapturedContext: false);
					}
					catch (Exception)
					{
						_restoredBindings.Remove(entry.Id);
					}
				}
				throw;
			}
		}, report: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYd(), assignments.Select((TlLcdCalibration a) => a.Id).ToArray());
	}

	private async Task BindAsync(TlLcdSavedTarget entry)
	{
		TlLcdCalibration calibration = entry.Calibration;
		TlLcdBridge tlLcdBridge = this;
		TlLcdRequestDto tlLcdRequestDto = new TlLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pE(),
			Target = entry.Id,
			ControllerId = calibration?.ControllerId
		};
		tlLcdRequestDto.Port = ((calibration == null) ? null : (calibration.Port - 1));
		tlLcdRequestDto.Position = ((calibration == null) ? null : (calibration.Position - 1));
		await tlLcdBridge.RequestAsync(tlLcdRequestDto).ConfigureAwait(continueOnCapturedContext: false);
		_restoredBindings[entry.Id] = BindingKey(calibration);
	}

	private static string BindingKey(TlLcdCalibration? calibration)
	{
		return calibration?.ControllerId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + calibration?.Port + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + calibration?.Position;
	}

	private async Task RestoreBindingsAsync(long generation)
	{
		TlLcdSavedTarget[] array;
		lock (_stateGate)
		{
			array = _saved.Values.Where(delegate(TlLcdSavedTarget e)
			{
				string text2 = e.Calibration?.ControllerId;
				return text2 != null && text2.Length > 0;
			}).Select(Copy).ToArray();
		}
		TlLcdSavedTarget[] array2 = array;
		TlLcdSavedTarget[] array3 = array2;
		foreach (TlLcdSavedTarget entry in array3)
		{
			CheckCurrent(generation);
			TlLcdFanDto tlLcdFanDto = _native.Fans.FirstOrDefault(delegate(TlLcdFanDto f)
			{
				bool flag = f.Id == entry.Id;
				if (flag)
				{
					string state = f.State;
					flag = ((state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() || state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk()) ? true : false);
				}
				return flag;
			});
			if (tlLcdFanDto == null || !_native.Controllers.Any((TlLcdControllerDto c) => c.Id == entry.Calibration.ControllerId && c.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()))
			{
				continue;
			}
			string text = BindingKey(entry.Calibration);
			if (_restoredBindings.GetValueOrDefault(entry.Id) == text && tlLcdFanDto.ControllerId == entry.Calibration.ControllerId)
			{
				continue;
			}
			try
			{
				await BindAsync(entry).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (InvalidOperationException ex)
			{
				lock (_stateGate)
				{
					_error = ex.Message;
				}
			}
		}
	}

	public Task CalibrationPreviewAsync(IReadOnlyList<string> ids, bool showNumbers)
	{
		return PerformAsync(async delegate(long generation)
		{
			if (!showNumbers)
			{
				await EndCalibrationAsync(generation).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				DemandAllowed();
				string[] array = ids.Distinct<string>(StringComparer.Ordinal).Take(36).ToArray();
				string[] array2 = array;
				foreach (string id3 in array2)
				{
					Target(id3);
				}
				lock (_stateGate)
				{
					SnapshotGroupClocksLocked();
					array2 = array;
					foreach (string item in array2)
					{
						_calibrating.Add(item);
						_engaged.Remove(item);
					}
					_calibrationUntil = Environment.TickCount64 + 180000;
				}
				try
				{
					string[] array3 = array;
					string[] array4 = array3;
					foreach (string text in array4)
					{
						CheckCurrent(generation);
						int valueOrDefault;
						lock (_stateGate)
						{
							valueOrDefault = _numbers.GetValueOrDefault(text, 1);
						}
						byte[] data = TlLcdFrameRenderer.Number(valueOrDefault);
						string id2 = text;
						TlLcdDto dto = await RequestAsync(new TlLcdRequestDto
						{
							Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(),
							Target = text,
							Data = data,
							ClearData = TlLcdFrameRenderer.Blank(),
							Brightness = 80,
							Rotation = 0
						});
						await AwaitJobAsync(id2, dto, generation).ConfigureAwait(continueOnCapturedContext: false);
					}
				}
				catch
				{
					try
					{
						await EndCalibrationAsync(generation).ConfigureAwait(continueOnCapturedContext: false);
					}
					catch (Exception)
					{
					}
					throw;
				}
			}
		}, report: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYE(), ids);
	}

	private async Task TickCalibrationAsync(long generation)
	{
		if (_calibrating.Count == 0)
		{
			return;
		}
		if (_calibrationUntil < Environment.TickCount64 || !_o.Allowed())
		{
			await EndCalibrationAsync(generation).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (Environment.TickCount64 - _calibrationRenew >= 2000)
		{
			_calibrationRenew = Environment.TickCount64;
			string[] array = _calibrating.ToArray();
			string[] array2 = array;
			foreach (string target in array2)
			{
				await RequestAsync(new TlLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mH(),
					Target = target
				}).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	private async Task EndCalibrationAsync(long generation)
	{
		string[] ids;
		lock (_stateGate)
		{
			ids = _calibrating.ToArray();
			_calibrating.Clear();
		}
		List<string> errors = new List<string>();
		string[] array = ids;
		foreach (string id3 in array)
		{
			try
			{
				await StopTargetAsync(id3, generation).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex) when (!(ex is OperationCanceledException))
			{
				errors.Add(ex.Message);
			}
		}
		if (_o.Allowed())
		{
			await RestoreGroupsAsync(generation, Environment.TickCount64).ConfigureAwait(continueOnCapturedContext: false);
			array = ids;
			foreach (string id2 in array)
			{
				TlLcdSavedTarget entry;
				lock (_stateGate)
				{
					entry = (_saved.TryGetValue(id2, out var value) ? Copy(value) : null);
				}
				if (entry == null || !entry.Enabled || entry.GroupId != null)
				{
					continue;
				}
				try
				{
					await ConfigureAsync(id2, entry.Settings, generation).ConfigureAwait(continueOnCapturedContext: false);
					if (entry.Settings.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu())
					{
						await LiveAsync(id2, entry.Settings, generation).ConfigureAwait(continueOnCapturedContext: false);
					}
					else if (entry.MediaFile != null)
					{
						await UploadFileAsync(entry, generation).ConfigureAwait(continueOnCapturedContext: false);
						await RestorePlaybackAsync(entry, generation).ConfigureAwait(continueOnCapturedContext: false);
					}
				}
				catch (Exception ex2) when (!(ex2 is OperationCanceledException))
				{
					errors.Add(ex2.Message);
				}
				entry = null;
			}
		}
		if (errors.Count > 0)
		{
			throw new InvalidOperationException(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS(), errors.Distinct<string>(StringComparer.Ordinal)));
		}
	}

	public TlLcdBridge(Options options)
	{
		_o = options;
		_library = new TlLcdMediaLibrary(options.Directory);
		Load();
		if (_error != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYe())
		{
			_library.PruneSources(from e in _saved.Values
				where e.Source != null
				select e.Source);
		}
	}

	public void Start()
	{
		Shared = this;
		_timer = new Timer(delegate(object? _)
		{
			_ = TickAsync();
		}, null, 2000, 2000);
		_systemTimer = new Timer(delegate(object? _)
		{
			_ = TickSystemAsync();
		}, null, 2000, 67);
	}

	public TlLcdWebState View()
	{
		LcdSensors sensors;
		try
		{
			sensors = _o.Sensors();
		}
		catch (Exception)
		{
			sensors = new LcdSensors(null, null, null, null, null, null, null, null, null, null, null, 0f);
		}
		lock (_stateGate)
		{
			foreach (TlLcdFanDto fan in _native.Fans)
			{
				if (!_numbers.ContainsKey(fan.Id))
				{
					_numbers[fan.Id] = ((_numbers.Count == 0) ? 1 : (_numbers.Values.Max() + 1));
				}
			}
			TlLcdWebState tlLcdWebState = new TlLcdWebState
			{
				State = _native.State,
				Error = (_error ?? _library.Error ?? _native.Error),
				Busy = (Volatile.Read(ref _busy) > 0),
				Result = new TlLcdWebResult
				{
					Seq = _result.Seq,
					Ok = _result.Ok,
					Error = _result.Error,
					Act = _result.Act,
					Ids = _result.Ids.ToList()
				},
				Order = _order.ToList(),
				Metrics = RgbLcdSysCatalog.Frames.Select((RgbLcdSysCatalog.FrameSpec f) => new TlLcdWebMetric
				{
					Key = f.Key,
					Label = f.Label,
					Unit = f.Unit
				}).Append(new TlLcdWebMetric
				{
					Key = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYF(),
					Label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYf(),
					Unit = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXV()
				}).ToList(),
				Library = _library.View(),
				Presets = _presetMetadata.Values.ToList(),
				Groups = _native.Groups.ToList(),
				Controllers = _native.Controllers.ToList(),
				MediaPreview = _mediaPreview,
				Progress = _progress
			};
			foreach (TlLcdFanDto item in _native.Fans.OrderBy(delegate(TlLcdFanDto f)
			{
				int num = _order.IndexOf(f.Id);
				return (num < 0) ? int.MaxValue : num;
			}))
			{
				_saved.TryGetValue(item.Id, out var value);
				TlLcdSettings tlLcdSettings = TlLcdSettings.Clean(value?.Settings);
				TlLcdSettings tlLcdSettings2 = _previewSettings.GetValueOrDefault(item.Id) ?? tlLcdSettings;
				List<TlLcdWebDevice> devices = tlLcdWebState.Devices;
				TlLcdWebDevice tlLcdWebDevice = new TlLcdWebDevice
				{
					Id = item.Id,
					Transport = item.Transport,
					Number = _numbers[item.Id],
					Name = (value?.Name ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
					Port = item.Port
				};
				int? position = item.Position;
				int? position2;
				if (position.HasValue)
				{
					int valueOrDefault = position.GetValueOrDefault();
					position2 = valueOrDefault + 1;
				}
				else
				{
					position2 = null;
				}
				tlLcdWebDevice.Position = position2;
				tlLcdWebDevice.State = item.State;
				tlLcdWebDevice.Error = item.Error;
				tlLcdWebDevice.Settings = TlLcdSettings.Clean(value?.Settings);
				tlLcdWebDevice.Preview = _preview.GetValueOrDefault(item.Id) ?? value?.Thumb;
				tlLcdWebDevice.ContentName = value?.MediaName;
				tlLcdWebDevice.ContentKind = value?.MediaKind ?? ((value?.MediaType == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtN() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc());
				tlLcdWebDevice.Streaming = _engaged.Contains(item.Id) && item.Content != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();
				tlLcdWebDevice.SourceId = value?.SourceId;
				tlLcdWebDevice.Source = value?.Source;
				tlLcdWebDevice.PresetId = value?.PresetId;
				tlLcdWebDevice.Framing = TlLcdFraming.Clean(value?.Framing);
				tlLcdWebDevice.Composition = value?.Composition ?? new TlLcdComposition();
				tlLcdWebDevice.Animation = value?.Animation;
				tlLcdWebDevice.GroupId = item.GroupId;
				tlLcdWebDevice.Playback = item.Playback;
				tlLcdWebDevice.Calibration = value?.Calibration;
				tlLcdWebDevice.Rpm = item.Rpm;
				tlLcdWebDevice.SensorJson = ((tlLcdSettings.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu()) ? TlLcdFrameRenderer.Describe(sensors, tlLcdSettings, item.Rpm) : null);
				tlLcdWebDevice.PreviewSensorJson = ((tlLcdSettings2.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu()) ? TlLcdFrameRenderer.Describe(sensors, tlLcdSettings2, item.Rpm) : null);
				devices.Add(tlLcdWebDevice);
			}
			return tlLcdWebState;
		}
	}

	public Task InfoAsync(bool rescan = false)
	{
		return PerformAsync(async delegate
		{
			_viewUntil = Environment.TickCount64 + 60000;
			await RequestAsync(new TlLcdRequestDto
			{
				Act = (rescan ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp())
			});
			_lastInfo = Environment.TickCount64;
		}, report: false);
	}

	public Task PreviewAsync(string id, TlLcdSettings settings)
	{
		return Task.Run(delegate
		{
			if (Volatile.Read(ref _disposed) == 0)
			{
				TlLcdSettings tlLcdSettings = TlLcdSettings.Clean(settings);
				lock (_stateGate)
				{
					if (!_native.Fans.Any((TlLcdFanDto f) => f.Id == id))
					{
						return;
					}
					_previewVersions[id] = ++_previewVersion;
					_previewSettings[id] = tlLcdSettings;
				}
				if (tlLcdSettings.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu())
				{
					PublishPreview(id, SystemFrame(id, tlLcdSettings, _o.Sensors()), tlLcdSettings);
				}
				else
				{
					lock (_stateGate)
					{
						_preview.Remove(id);
					}
				}
				Notify();
			}
		});
	}

	public Task ReorderAsync(IReadOnlyList<string> ids)
	{
		return PerformAsync(delegate
		{
			lock (_stateGate)
			{
				HashSet<string> known = _native.Fans.Select((TlLcdFanDto f) => f.Id).ToHashSet<string>(StringComparer.Ordinal);
				if (ids.Count != known.Count || ids.Distinct<string>(StringComparer.Ordinal).Count() != ids.Count || ids.Any((string id) => !known.Contains(id)))
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZp());
				}
				_order.Clear();
				_order.AddRange(ids);
				SaveLocked();
			}
			return Task.CompletedTask;
		}, report: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYG(), ids);
	}

	public Task SettingsAsync(IReadOnlyList<string> ids, TlLcdSettings settings, string? sourceId = null)
	{
		string sourceId2 = sourceId;
		string[] targets = ids.Distinct<string>(StringComparer.Ordinal).Take(36).ToArray();
		TlLcdSettings cfg = TlLcdSettings.Clean(settings);
		return PerformAsync(async delegate(long generation)
		{
			DemandAllowed();
			List<string> failures = new List<string>();
			TlLcdSavedTarget source = null;
			lock (_stateGate)
			{
				if (sourceId2 != null && _saved.TryGetValue(sourceId2, out var value))
				{
					source = Copy(value);
				}
			}
			string[] array = targets;
			string[] array2 = array;
			foreach (string id in array2)
			{
				CheckCurrent(generation);
				try
				{
					TlLcdSavedTarget saved = Target(id);
					await ConfigureAsync(id, cfg, generation);
					if (cfg.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu())
					{
						if (source?.MediaFile != null && id != source.Id)
						{
							saved.MediaFile = source.MediaFile;
							saved.MediaName = source.MediaName;
							saved.MediaType = source.MediaType;
							saved.MediaKind = source.MediaKind;
							saved.SourceId = source.SourceId;
							saved.Source = source.Source;
							saved.PresetId = source.PresetId;
							saved.Framing = TlLcdFraming.Clean(source.Framing);
							saved.Thumb = source.Thumb;
						}
						await LiveAsync(id, cfg, generation, saved);
						saved.Enabled = true;
					}
					else if (source?.MediaFile != null && id != source.Id)
					{
						TlLcdSavedTarget tlLcdSavedTarget = Copy(source);
						tlLcdSavedTarget.Id = id;
						await UploadFileAsync(tlLcdSavedTarget, generation);
						saved.MediaFile = source.MediaFile;
						saved.MediaName = source.MediaName;
						saved.MediaType = source.MediaType;
						saved.MediaKind = source.MediaKind;
						saved.Thumb = source.Thumb;
						saved.SourceId = source.SourceId;
						saved.Source = source.Source;
						saved.PresetId = source.PresetId;
						saved.Framing = TlLcdFraming.Clean(source.Framing);
						saved.Composition = new TlLcdComposition
						{
							Ids = new List<string> { id }
						};
						saved.Animation = source.Animation;
						saved.Enabled = true;
					}
					else if (saved.Settings.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu() && saved.MediaFile != null)
					{
						await UploadFileAsync(saved, generation);
						saved.Enabled = true;
					}
					else if (saved.Settings.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu())
					{
						await StopTargetAsync(id, generation);
						saved.Enabled = false;
					}
					saved.Settings = TlLcdSettings.Clean(cfg);
					if (cfg.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu() || source != null)
					{
						lock (_stateGate)
						{
							DetachSavedGroupLocked(id);
							saved.GroupId = null;
						}
					}
					CheckCurrent(generation);
					CommitTarget(saved);
					lock (_stateGate)
					{
						_previewSettings.Remove(id);
						if (cfg.Mode != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu())
						{
							_preview.Remove(id);
						}
					}
				}
				catch (Exception ex) when (!(ex is OperationCanceledException))
				{
					failures.Add(id.Substring(0, Math.Min(8, id.Length)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + ex.Message);
				}
			}
			if (targets.Length == 0)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYB());
			}
			if (failures.Count > 0)
			{
				throw new InvalidOperationException(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS(), failures));
			}
		}, report: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pF(), targets);
	}

	public Task SendAsync(IReadOnlyList<string> ids, TlLcdSettings settings, string type, string? name, byte[] data, string? thumb, string? kind = null)
	{
		string kind2 = kind;
		string name2 = name;
		string thumb2 = thumb;
		string[] targets = ids.Distinct<string>(StringComparer.Ordinal).Take(36).ToArray();
		TlLcdSettings cfg = TlLcdSettings.Clean(settings);
		cfg.Mode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYg();
		return PerformAsync(async delegate(long generation)
		{
			DemandAllowed();
			string text = type;
			if ((!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk())) || 1 == 0 || data.Length == 0 || data.Length > 8388608)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYr());
			}
			string file = Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVB();
			List<string> failures = new List<string>();
			string[] array = targets;
			string[] array2 = array;
			foreach (string id in array2)
			{
				CheckCurrent(generation);
				try
				{
					TlLcdSavedTarget saved = Target(id);
					await ConfigureAsync(id, cfg, generation);
					await UploadAsync(id, type, data, generation);
					CheckCurrent(generation);
					StoreMedia(file, data);
					saved.Settings = TlLcdSettings.Clean(cfg);
					saved.Enabled = true;
					saved.MediaFile = file;
					saved.MediaType = type;
					string mediaKind = ((type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc() : ((kind2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtN()));
					saved.MediaKind = mediaKind;
					saved.MediaName = Path.GetFileName(name2 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZn()).Substring(0, Math.Min(Path.GetFileName(name2 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZn()).Length, 128));
					saved.Thumb = SafeThumb(thumb2);
					lock (_stateGate)
					{
						DetachSavedGroupLocked(id);
					}
					saved.GroupId = null;
					saved.SourceId = null;
					saved.PresetId = null;
					saved.Animation = null;
					saved.Playback = null;
					CommitTarget(saved);
					lock (_stateGate)
					{
						_previewSettings.Remove(id);
						_preview.Remove(id);
					}
				}
				catch (Exception ex) when (!(ex is OperationCanceledException))
				{
					failures.Add(id.Substring(0, Math.Min(8, id.Length)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + ex.Message);
				}
			}
			if (targets.Length == 0)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYB());
			}
			if (failures.Count > 0)
			{
				throw new InvalidOperationException(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS(), failures));
			}
		}, report: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYH(), targets);
	}

	public Task StopAsync(IReadOnlyList<string> ids)
	{
		Interlocked.Increment(ref _generation);
		lock (_stateGate)
		{
			_mediaCancellation?.Cancel();
		}
		string[] targets = ids.Distinct<string>(StringComparer.Ordinal).Take(36).ToArray();
		return PerformAsync(async delegate(long generation)
		{
			List<string> failures = new List<string>();
			lock (_stateGate)
			{
				string[] array = targets;
				foreach (string text in array)
				{
					if (_saved.TryGetValue(text, out var value))
					{
						value.Enabled = false;
					}
					_engaged.Remove(text);
					DetachSavedGroupLocked(text);
				}
				try
				{
					SaveLocked();
				}
				catch (Exception ex)
				{
					failures.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJv() + ex.GetType().Name);
				}
			}
			string[] array2 = targets;
			string[] array3 = array2;
			foreach (string id in array3)
			{
				try
				{
					await StopTargetAsync(id, generation);
				}
				catch (Exception ex2) when (!(ex2 is OperationCanceledException))
				{
					failures.Add(id.Substring(0, Math.Min(8, id.Length)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + ex2.Message);
				}
			}
			if (failures.Count > 0)
			{
				throw new InvalidOperationException(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS(), failures));
			}
		}, report: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq(), targets);
	}

	private async Task PerformCoreAsync(Func<long, Task> work, bool report, string? act, IReadOnlyList<string>? ids)
	{
		if (Volatile.Read(ref _disposed) != 0)
		{
			return;
		}
		Interlocked.Increment(ref _busy);
		Notify();
		await _operation.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (Volatile.Read(ref _disposed) == 0)
			{
				_error = null;
				await work(Interlocked.Read(ref _generation)).ConfigureAwait(continueOnCapturedContext: false);
				if (report)
				{
					SetResult(null, act, ids);
				}
			}
		}
		catch (OperationCanceledException)
		{
			if (report)
			{
				SetResult(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG(), act, ids);
			}
		}
		catch (Exception ex2)
		{
			lock (_stateGate)
			{
				_error = ex2.Message;
			}
			if (report)
			{
				SetResult(ex2.Message, act, ids);
			}
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRs() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + ex2.Message, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRT() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex2.Message);
		}
		finally
		{
			_operation.Release();
			Interlocked.Decrement(ref _busy);
			Notify();
		}
	}

	private Task PerformAsync(Func<long, Task> work, bool report = true, string? act = null, IReadOnlyList<string>? ids = null)
	{
		string act2 = act;
		IReadOnlyList<string> ids2 = ids;
		return Task.Run(() => PerformCoreAsync(work, report, act2, ids2));
	}

	private async Task<TlLcdDto> RequestAsync(TlLcdRequestDto request)
	{
		await RenewEngagedAsync(request.Target ?? _waitingTarget).ConfigureAwait(continueOnCapturedContext: false);
		NetworkHelperClient.TlLcdReply tlLcdReply = await _o.Send(request).ConfigureAwait(continueOnCapturedContext: false);
		lock (_stateGate)
		{
			TlLcdDto lcd = tlLcdReply.Lcd;
			if (lcd != null)
			{
				_native = lcd;
				foreach (TlLcdFanDto fan in lcd.Fans)
				{
					if (!_numbers.ContainsKey(fan.Id))
					{
						_numbers[fan.Id] = ((_numbers.Count == 0) ? 1 : (_numbers.Values.Max() + 1));
					}
				}
			}
			else
			{
				_native = new TlLcdDto
				{
					State = (tlLcdReply.OldHelper ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfp()),
					Error = tlLcdReply.Error
				};
			}
		}
		if (!tlLcdReply.Reached || !tlLcdReply.Ok || tlLcdReply.Lcd == null)
		{
			throw new InvalidOperationException(tlLcdReply.OldHelper ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExC() : (tlLcdReply.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRu()));
		}
		return tlLcdReply.Lcd;
	}

	private async Task RenewEngagedAsync(string? excluded)
	{
		string excluded2 = excluded;
		long tickCount = Environment.TickCount64;
		if (tickCount - _lastRenew < 8000 || Volatile.Read(ref _disposed) != 0)
		{
			return;
		}
		_lastRenew = tickCount;
		TlLcdSavedTarget[] array;
		lock (_stateGate)
		{
			array = _saved.Values.Where((TlLcdSavedTarget s) => s.Enabled && s.Id != excluded2 && !_transactionTargets.Contains(s.Id) && !_calibrating.Contains(s.Id) && _engaged.Contains(s.Id)).Select(Copy).ToArray();
		}
		bool allowed = _o.Allowed();
		LcdSensors sensors = ((array.Any((TlLcdSavedTarget t) => t.Settings.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu()) && allowed) ? _o.Sensors() : null);
		TlLcdSavedTarget[] array2 = array;
		TlLcdSavedTarget[] array3 = array2;
		foreach (TlLcdSavedTarget target in array3)
		{
			TlLcdRequestDto arg;
			if (!allowed)
			{
				if (_blank == null)
				{
					_blank = TlLcdFrameRenderer.Blank();
				}
				arg = new TlLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq(),
					Target = target.Id,
					Data = _blank
				};
				lock (_stateGate)
				{
					_engaged.Remove(target.Id);
				}
			}
			else if (target.Settings.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu())
			{
				if (_blank == null)
				{
					_blank = TlLcdFrameRenderer.Blank();
				}
				arg = new TlLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(),
					Target = target.Id,
					Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oe(),
					ClearData = _blank,
					Data = SystemFrame(target.Id, target.Settings, sensors, target)
				};
			}
			else
			{
				arg = new TlLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mH(),
					Target = target.Id
				};
			}
			try
			{
				NetworkHelperClient.TlLcdReply tlLcdReply = await _o.Send(arg).ConfigureAwait(continueOnCapturedContext: false);
				if (tlLcdReply.Lcd != null)
				{
					lock (_stateGate)
					{
						_native = tlLcdReply.Lcd;
					}
				}
				if (!tlLcdReply.Ok)
				{
					lock (_stateGate)
					{
						_engaged.Remove(target.Id);
						_error = tlLcdReply.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRu();
					}
				}
			}
			catch (Exception ex)
			{
				lock (_stateGate)
				{
					_error = ex.Message;
				}
			}
		}
	}

	private async Task AwaitJobAsync(string id, TlLcdDto dto, long generation, bool prepare = false)
	{
		TlLcdFanDto tlLcdFanDto = dto.Fans.FirstOrDefault((TlLcdFanDto f) => f.Id == id);
		TlLcdJobDto tlLcdJobDto = (prepare ? tlLcdFanDto?.PrepareJob : tlLcdFanDto?.Job) ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRp());
		long expected = tlLcdJobDto.Id;
		long deadline = Environment.TickCount64 + (prepare ? 120000 : 25000);
		_waitingTarget = id;
		try
		{
			while (tlLcdJobDto.Running)
			{
				CheckCurrent(generation);
				if (Environment.TickCount64 > deadline)
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRr());
				}
				await Task.Delay(75).ConfigureAwait(continueOnCapturedContext: false);
				dto = await RequestAsync(new TlLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
				}).ConfigureAwait(continueOnCapturedContext: false);
				tlLcdFanDto = dto.Fans.FirstOrDefault((TlLcdFanDto f) => f.Id == id);
				tlLcdJobDto = (prepare ? tlLcdFanDto?.PrepareJob : tlLcdFanDto?.Job) ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRS());
				if (tlLcdJobDto.Id != expected)
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRq());
				}
			}
		}
		finally
		{
			_waitingTarget = null;
		}
		if (!tlLcdJobDto.Ok)
		{
			throw new InvalidOperationException(tlLcdJobDto.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRR());
		}
	}

	private async Task ConfigureAsync(string id, TlLcdSettings cfg, long generation)
	{
		CheckCurrent(generation);
		DemandAllowed();
		await AwaitJobAsync(id, await RequestAsync(new TlLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pF(),
			Target = id,
			Brightness = cfg.Brightness,
			Rotation = cfg.Rotation
		}), generation);
	}

	private async Task LiveAsync(string id, TlLcdSettings cfg, long generation, TlLcdSavedTarget? background = null)
	{
		CheckCurrent(generation);
		DemandAllowed();
		byte[] jpeg = SystemFrame(id, cfg, _o.Sensors(), background);
		if (_blank == null)
		{
			_blank = TlLcdFrameRenderer.Blank();
		}
		await AwaitJobAsync(id, await RequestAsync(new TlLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(),
			Target = id,
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oe(),
			Data = jpeg,
			ClearData = _blank
		}), generation);
		PublishPreview(id, jpeg);
		lock (_stateGate)
		{
			_engaged.Add(id);
		}
	}

	private async Task UploadAsync(string id, string type, byte[] data, long generation)
	{
		CheckCurrent(generation);
		DemandAllowed();
		string token = (await RequestAsync(new TlLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Target = id,
			Type = type,
			Size = data.Length
		})).Fans.FirstOrDefault((TlLcdFanDto f) => f.Id == id)?.StageToken ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRt());
		int at = 0;
		int seq = 0;
		while (at < data.Length)
		{
			CheckCurrent(generation);
			DemandAllowed();
			await RequestAsync(new TlLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
				Target = id,
				Token = token,
				Seq = seq,
				Data = data.AsSpan(at, Math.Min(49152, data.Length - at)).ToArray()
			});
			at += 49152;
			seq++;
		}
		CheckCurrent(generation);
		DemandAllowed();
		string text = id;
		string id2 = text;
		await AwaitJobAsync(id2, await RequestAsync(new TlLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf(),
			Target = id,
			Token = token
		}), generation);
		lock (_stateGate)
		{
			_engaged.Add(id);
		}
	}

	private async Task StopTargetAsync(string id, long generation)
	{
		if (_blank == null)
		{
			_blank = TlLcdFrameRenderer.Blank();
		}
		await AwaitJobAsync(id, await RequestAsync(new TlLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq(),
			Target = id,
			Data = _blank
		}), generation);
	}

	private async Task TickAsync()
	{
		bool flag = Volatile.Read(ref _disposed) != 0;
		if (!flag)
		{
			flag = !(await _operation.WaitAsync(0).ConfigureAwait(continueOnCapturedContext: false));
		}
		if (flag)
		{
			return;
		}
		try
		{
			long generation = Interlocked.Read(ref _generation);
			long now = Environment.TickCount64;
			TlLcdSavedTarget[] saved;
			lock (_stateGate)
			{
				saved = _saved.Values.Select(Copy).ToArray();
			}
			if (saved.Length == 0 && _viewUntil < now)
			{
				return;
			}
			if (now - _lastInfo >= 2000)
			{
				await RequestAsync(new TlLcdRequestDto
				{
					Act = ((_native.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp())
				});
				_lastInfo = now;
			}
			await TickCalibrationAsync(generation).ConfigureAwait(continueOnCapturedContext: false);
			if (!_o.Allowed())
			{
				string[] array;
				lock (_stateGate)
				{
					array = _engaged.ToArray();
					_engaged.Clear();
				}
				string[] array2 = array;
				string[] array3 = array2;
				foreach (string id in array3)
				{
					try
					{
						await StopTargetAsync(id, generation);
					}
					catch (Exception ex) when (!(ex is OperationCanceledException))
					{
						lock (_stateGate)
						{
							_error = ex.Message;
						}
					}
				}
				return;
			}
			await RestoreBindingsAsync(generation).ConfigureAwait(continueOnCapturedContext: false);
			await RestoreGroupsAsync(generation, now).ConfigureAwait(continueOnCapturedContext: false);
			TlLcdSavedTarget[] array4 = saved;
			foreach (TlLcdSavedTarget entry in array4)
			{
				if (!entry.Enabled || entry.GroupId != null || _calibrating.Contains(entry.Id) || _retryAfter.GetValueOrDefault(entry.Id) > now)
				{
					continue;
				}
				TlLcdFanDto tlLcdFanDto = _native.Fans.FirstOrDefault((TlLcdFanDto f) => f.Id == entry.Id);
				flag = tlLcdFanDto == null;
				if (!flag)
				{
					string state = tlLcdFanDto.State;
					flag = (!(state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()) && !(state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk())) || 1 == 0;
				}
				if (flag || entry.Port != tlLcdFanDto.Port || entry.Position != tlLcdFanDto.Position || entry.Serial != (tlLcdFanDto.Serial ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()))
				{
					continue;
				}
				try
				{
					CheckCurrent(generation);
					bool engaged;
					lock (_stateGate)
					{
						engaged = _engaged.Contains(entry.Id);
					}
					if (!engaged || tlLcdFanDto.Content == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw())
					{
						await ConfigureAsync(entry.Id, entry.Settings, generation);
						string mode = entry.Settings.Mode;
						if (((mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYg() || mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nP()) ? true : false) && entry.MediaFile != null)
						{
							await UploadFileAsync(entry, generation);
							await RestorePlaybackAsync(entry, generation).ConfigureAwait(continueOnCapturedContext: false);
						}
					}
					if (entry.Settings.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu())
					{
						await LiveAsync(entry.Id, entry.Settings, generation);
					}
					else if (engaged)
					{
						await RequestAsync(new TlLcdRequestDto
						{
							Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mH(),
							Target = entry.Id
						});
					}
				}
				catch (Exception ex2) when (!(ex2 is OperationCanceledException))
				{
					_retryAfter[entry.Id] = now + 15000;
					lock (_stateGate)
					{
						_engaged.Remove(entry.Id);
						_error = ex2.Message;
					}
				}
			}
			KeyValuePair<string, TlLcdSettings>[] array5;
			lock (_stateGate)
			{
				array5 = _previewSettings.Where((KeyValuePair<string, TlLcdSettings> p) => p.Value.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu()).ToArray();
			}
			if (array5.Length != 0)
			{
				LcdSensors sensors = _o.Sensors();
				KeyValuePair<string, TlLcdSettings>[] array6 = array5;
				for (int j = 0; j < array6.Length; j++)
				{
					KeyValuePair<string, TlLcdSettings> keyValuePair = array6[j];
					PublishPreview(keyValuePair.Key, SystemFrame(keyValuePair.Key, keyValuePair.Value, sensors), keyValuePair.Value);
				}
			}
			if (now - _lastPlaybackSave >= 15000)
			{
				lock (_stateGate)
				{
					SnapshotGroupClocksLocked();
					SaveLocked();
				}
				_lastPlaybackSave = now;
			}
		}
		catch (Exception ex3)
		{
			lock (_stateGate)
			{
				_error = ((ex3 is OperationCanceledException) ? null : ex3.Message);
			}
		}
		finally
		{
			_operation.Release();
			Notify();
		}
	}

	private TlLcdSavedTarget Target(string id)
	{
		lock (_stateGate)
		{
			TlLcdFanDto tlLcdFanDto = _native.Fans.FirstOrDefault(delegate(TlLcdFanDto f)
			{
				bool flag = f.Id == id;
				if (flag)
				{
					string state = f.State;
					flag = ((state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() || state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk() || state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My()) ? true : false);
				}
				return flag;
			}) ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QC());
			TlLcdSavedTarget value;
			TlLcdSavedTarget obj = (_saved.TryGetValue(id, out value) ? Copy(value) : new TlLcdSavedTarget
			{
				Id = id
			});
			obj.Serial = tlLcdFanDto.Serial ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			obj.Port = tlLcdFanDto.Port;
			obj.Position = tlLcdFanDto.Position;
			return obj;
		}
	}

	private void CommitTarget(TlLcdSavedTarget entry)
	{
		lock (_stateGate)
		{
			TlLcdSavedTarget valueOrDefault = _saved.GetValueOrDefault(entry.Id);
			bool flag = !_order.Contains<string>(entry.Id, StringComparer.Ordinal);
			_saved[entry.Id] = entry;
			if (flag)
			{
				_order.Add(entry.Id);
			}
			try
			{
				SaveLocked();
			}
			catch
			{
				if (valueOrDefault == null)
				{
					_saved.Remove(entry.Id);
				}
				else
				{
					_saved[entry.Id] = valueOrDefault;
				}
				if (flag)
				{
					_order.Remove(entry.Id);
				}
				throw;
			}
			PruneMediaLocked();
		}
	}

	private void SaveLocked()
	{
		Directory.CreateDirectory(_o.Directory);
		string text = Path.Combine(_o.Directory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwJ());
		string text2 = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU();
		File.WriteAllText(text2, JsonSerializer.Serialize(new TlLcdSavedState
		{
			Targets = _saved.Values.ToList(),
			Order = _order.ToList(),
			Labels = new Dictionary<string, int>(_numbers, StringComparer.Ordinal),
			Groups = _groups.Values.ToList()
		}, Json));
		File.Move(text2, text, overwrite: true);
	}

	private void Load()
	{
		try
		{
			string text = Path.Combine(_o.Directory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwJ());
			if (!File.Exists(text))
			{
				return;
			}
			if (new FileInfo(text).Length > 16777216)
			{
				throw new JsonException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYh());
			}
			TlLcdSavedState tlLcdSavedState = JsonSerializer.Deserialize<TlLcdSavedState>(File.ReadAllText(text), Json);
			if (tlLcdSavedState == null || tlLcdSavedState.Targets.Count > 64)
			{
				throw new JsonException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYI());
			}
			foreach (TlLcdSavedTarget item in tlLcdSavedState.Targets.Take(64))
			{
				if (string.IsNullOrEmpty(item.Id) || item.Id.Length > 128)
				{
					continue;
				}
				item.Settings = TlLcdSettings.Clean(item.Settings);
				if (item.Source != null)
				{
					try
					{
						item.Source = _library.Snapshot(item.Source);
					}
					catch (InvalidOperationException)
					{
						throw new JsonException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYi());
					}
				}
				bool flag = !ValidMediaName(item.MediaFile);
				if (!flag)
				{
					string mediaType = item.MediaType;
					flag = (!(mediaType == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK()) && !(mediaType == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk())) || 1 == 0;
				}
				if (flag)
				{
					item.MediaFile = null;
					item.MediaType = null;
				}
				item.Thumb = SafeThumb(item.Thumb);
				_saved[item.Id] = item;
			}
			foreach (KeyValuePair<string, int> item2 in tlLcdSavedState.Labels.Take(128))
			{
				if (!string.IsNullOrEmpty(item2.Key) && item2.Key.Length <= 128)
				{
					int value = item2.Value;
					if (value > 0 && value <= 10000)
					{
						_numbers[item2.Key] = item2.Value;
					}
				}
			}
			_order.AddRange(tlLcdSavedState.Order.Where((string id) => _saved.ContainsKey(id) || _numbers.ContainsKey(id)).Distinct<string>(StringComparer.Ordinal).Take(64));
			foreach (TlLcdSavedGroup group in tlLcdSavedState.Groups.Take(32))
			{
				string id2 = group.Id;
				if (id2 != null && id2.Length == 32 && group.Id.AsSpan().IndexOfAnyExcept(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PT()) < 0)
				{
					int count = group.Members.Count;
					if (count >= 2 && count <= 36 && group.Members.Distinct<string>(StringComparer.Ordinal).Count() == group.Members.Count && group.Members.All((string id) => _saved.TryGetValue(id, out var value2) && value2.GroupId == group.Id && value2.MediaFile != null))
					{
						group.Speed = TlLcdFraming.Number(group.Speed, 0.25, 4.0);
						TlLcdSavedGroup tlLcdSavedGroup = group;
						id2 = group.Layout;
						tlLcdSavedGroup.Layout = ((id2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qa() || ((id2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QB()) ? true : false)) ? group.Layout : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PP());
						_groups[group.Id] = group;
					}
				}
			}
			foreach (TlLcdSavedTarget value3 in _saved.Values)
			{
				if (value3.GroupId != null && !_groups.ContainsKey(value3.GroupId))
				{
					value3.GroupId = null;
				}
			}
			PruneMediaLocked();
		}
		catch (Exception ex2)
		{
			_error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYe();
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYj() + ex2.GetType().Name);
		}
	}

	private byte[] ReadMedia(TlLcdSavedTarget saved)
	{
		if (!ValidMediaName(saved.MediaFile))
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYK());
		}
		string text = Path.Combine(_o.Directory, saved.MediaFile);
		bool flag = !File.Exists(text);
		if (!flag)
		{
			long length = new FileInfo(text).Length;
			flag = ((length <= 0 || length > 536870912) ? true : false);
		}
		if (flag)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYK());
		}
		byte[] array = File.ReadAllBytes(text);
		if (!string.Equals(Convert.ToHexString(SHA256.HashData(array)).ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVB(), saved.MediaFile, StringComparison.Ordinal))
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYk());
		}
		return array;
	}

	private void StoreMedia(string file, byte[] data)
	{
		lock (_stateGate)
		{
			Directory.CreateDirectory(_o.Directory);
			PruneMediaLocked();
			string text = Path.Combine(_o.Directory, file);
			if (!File.Exists(text))
			{
				if ((from f in new DirectoryInfo(_o.Directory).EnumerateFiles(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYL())
					where ValidMediaName(f.Name)
					select f).Sum((FileInfo f) => f.Length) + data.Length > 2147483648u)
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYl());
				}
				string text2 = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU();
				File.WriteAllBytes(text2, data);
				File.Move(text2, text, overwrite: true);
			}
		}
	}

	private void PruneMediaLocked()
	{
		if (!Directory.Exists(_o.Directory))
		{
			return;
		}
		HashSet<string> retained = (from s in _saved.Values
			where s.MediaFile != null
			select s.MediaFile).ToHashSet<string>(StringComparer.Ordinal);
		retained.UnionWith(_pendingFiles);
		string[] array = _backgrounds.Keys.Where((string file) => !retained.Contains(file)).ToArray();
		foreach (string key in array)
		{
			_backgrounds[key].Dispose();
			_backgrounds.Remove(key);
		}
		foreach (FileInfo item in new DirectoryInfo(_o.Directory).EnumerateFiles(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYL()))
		{
			if (ValidMediaName(item.Name) && !retained.Contains(item.Name))
			{
				item.Delete();
			}
		}
	}

	private static bool ValidMediaName(string? file)
	{
		if (file != null && file.Length == 68 && file.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVB(), StringComparison.Ordinal))
		{
			return file.AsSpan(0, 64).IndexOfAnyExcept(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PT()) < 0;
		}
		return false;
	}

	private static string? SafeThumb(string? thumb)
	{
		if (thumb == null || thumb.Length >= 100000 || !thumb.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewy(), StringComparison.Ordinal))
		{
			return null;
		}
		return thumb;
	}

	private static TlLcdSavedTarget Copy(TlLcdSavedTarget s)
	{
		return new TlLcdSavedTarget
		{
			Id = s.Id,
			Serial = s.Serial,
			Port = s.Port,
			Position = s.Position,
			Enabled = s.Enabled,
			Settings = TlLcdSettings.Clean(s.Settings),
			MediaFile = s.MediaFile,
			MediaType = s.MediaType,
			MediaKind = s.MediaKind,
			MediaName = s.MediaName,
			Thumb = s.Thumb,
			Name = s.Name,
			SourceId = s.SourceId,
			Source = s.Source,
			PresetId = s.PresetId,
			Framing = TlLcdFraming.Clean(s.Framing),
			Composition = s.Composition,
			Animation = s.Animation,
			GroupId = s.GroupId,
			Calibration = s.Calibration,
			Playback = CopyPlayback(s.Playback)
		};
	}

	private void PublishPreview(string id, byte[] jpeg, TlLcdSettings? expected = null)
	{
		lock (_stateGate)
		{
			if ((expected == null || (_previewSettings.TryGetValue(id, out var value) && value == expected)) && (expected != null || !_previewSettings.ContainsKey(id)))
			{
				_preview[id] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewy() + Convert.ToBase64String(jpeg);
			}
		}
	}

	private void DemandAllowed()
	{
		if (!_o.Allowed())
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYM());
		}
	}

	private void CheckCurrent(long generation)
	{
		if (Volatile.Read(ref _disposed) != 0 || generation != Interlocked.Read(ref _generation))
		{
			throw new OperationCanceledException();
		}
	}

	private void SetResult(string? error, string? act, IReadOnlyList<string>? ids)
	{
		lock (_stateGate)
		{
			_result = new TlLcdWebResult
			{
				Seq = _result.Seq + 1,
				Ok = (error == null),
				Error = error,
				Act = act,
				Ids = (ids?.ToList() ?? new List<string>())
			};
		}
	}

	private void Notify()
	{
		try
		{
			_o.Changed();
		}
		catch (InvalidOperationException)
		{
		}
	}

	public void Dispose()
	{
		if (Interlocked.Exchange(ref _disposed, 1) != 0)
		{
			return;
		}
		Interlocked.Increment(ref _generation);
		_timer?.Dispose();
		_systemTimer?.Dispose();
		lock (_stateGate)
		{
			_mediaCancellation?.Cancel();
			_previewCancellation?.Cancel();
			_presetLifetime.Cancel();
			SnapshotGroupClocksLocked();
			foreach (TlLcdSystemBackground value in _backgrounds.Values)
			{
				value.Dispose();
			}
			_backgrounds.Clear();
			try
			{
				SaveLocked();
			}
			catch (Exception)
			{
			}
		}
		if (Shared == this)
		{
			Shared = null;
		}
		string[] engaged;
		lock (_stateGate)
		{
			engaged = _engaged.Concat(_calibrating).Distinct<string>(StringComparer.Ordinal).ToArray();
			_engaged.Clear();
			_calibrating.Clear();
		}
		Task.Run(async delegate
		{
			string[] array = engaged;
			string[] array2 = array;
			foreach (string target in array2)
			{
				try
				{
					await _o.Send(new TlLcdRequestDto
					{
						Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq(),
						Target = target,
						Data = TlLcdFrameRenderer.Blank()
					}).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (Exception ex2)
				{
					RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJX() + ex2.GetType().Name);
				}
			}
		});
	}

	public Task ImportLibraryAsync(string path, bool copy = true)
	{
		return ImportLibrariesAsync(new string[1] { path });
	}

	public Task ImportLibrariesAsync(IReadOnlyList<string> paths)
	{
		List<string> imported = new List<string>(1);
		return PerformAsync(async delegate(long generation)
		{
			if (paths.Count == 0)
			{
				throw new OperationCanceledException();
			}
			using CancellationTokenSource cancellation = BeginMediaOperation();
			string firstError = null;
			try
			{
				foreach (string path in paths)
				{
					try
					{
						CheckCurrent(generation);
						cancellation.Token.ThrowIfCancellationRequested();
						string item = await ImportOneAsync(path, cancellation.Token).ConfigureAwait(continueOnCapturedContext: false);
						if (imported.Count == 0)
						{
							imported.Add(item);
						}
					}
					catch (OperationCanceledException) when (imported.Count != 0)
					{
						break;
					}
					catch (Exception ex2) when (!(ex2 is OperationCanceledException))
					{
						if (firstError == null)
						{
							firstError = ex2.Message;
						}
					}
				}
				if (imported.Count == 0)
				{
					throw new InvalidOperationException(firstError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYN());
				}
			}
			finally
			{
				EndMediaOperation(cancellation);
			}
		}, report: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYm(), imported);
	}

	private async Task<string> ImportOneAsync(string path, CancellationToken cancellation)
	{
		string directory = NewWorkDirectory();
		try
		{
			SetProgress(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elg(), 0.0);
			return (await WithLeaseMaintenanceAsync(() => _library.ImportAsync(path, cancellation, async delegate(string source, string kind)
			{
				TlLcdMediaInfo info = await TlLcdMediaEncoder.ProbeAsync(source, cancellation).ConfigureAwait(continueOnCapturedContext: false);
				IReadOnlyList<TlLcdEncodedTile> tiles = await TlLcdMediaEncoder.EncodeAsync(source, kind, new TlLcdFraming(), new TlLcdComposition
				{
					Ids = new List<string> { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNO() }
				}, directory, cancellation, null, 0L).ConfigureAwait(continueOnCapturedContext: false);
				string item = null;
				if (kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA())
				{
					string path2 = await TlLcdMediaEncoder.GifPreviewAsync(source, directory, cancellation).ConfigureAwait(continueOnCapturedContext: false);
					item = Path.Combine(directory, path2);
				}
				return (Info: info, Thumbnail: tiles[0].Path, Preview: item);
			})).ConfigureAwait(continueOnCapturedContext: false)).Id;
		}
		finally
		{
			ClearWorkDirectory(directory);
		}
	}

	public Task LibraryActionAsync(string act, string id, string? name = null)
	{
		string name2 = name;
		return PerformAsync(delegate
		{
			if (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNJ())
			{
				_library.Rename(id, name2 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			else if (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNj())
			{
				_library.Duplicate(id);
			}
			else
			{
				if (!(act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNK()))
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRo());
				}
				TlLcdLibraryItem source = _library.Get(id);
				lock (_stateGate)
				{
					foreach (TlLcdSavedTarget item in _saved.Values.Where((TlLcdSavedTarget s) => s.SourceId == id))
					{
						item.Source = source;
					}
					SaveLocked();
				}
				_library.Delete(id, retainSource: true);
			}
			return Task.CompletedTask;
		}, report: true, act);
	}

	public Task SendSourceAsync(TlLcdNativeMediaRequest request)
	{
		return PerformAsync(async delegate(long generation)
		{
			DemandAllowed();
			TlLcdComposition composition = TlLcdComposition.Clean(request.Composition, request.Ids);
			foreach (string id in composition.Ids)
			{
				Target(id);
			}
			(string, string, string) tuple = ResolveSource(request);
			string source = tuple.Item1;
			string kind = tuple.Item2;
			string name = tuple.Item3;
			CancellationTokenSource cancellation = BeginMediaOperation();
			try
			{
				string directory = NewWorkDirectory();
				try
				{
					SetProgress(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRP(), 0.0);
					IReadOnlyList<TlLcdEncodedTile> tiles = await WithLeaseMaintenanceAsync(() => TlLcdMediaEncoder.EncodeAsync(source, kind, request.Framing, composition, directory, cancellation.Token, delegate(double value)
					{
						SetProgress(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRP(), value);
					})).ConfigureAwait(continueOnCapturedContext: false);
					if (request.Settings.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu())
					{
						await ApplySystemTilesAsync(tiles, request, composition, kind, name, generation).ConfigureAwait(continueOnCapturedContext: false);
					}
					else
					{
						await ApplyTilesAsync(tiles, request, composition, kind, name, generation).ConfigureAwait(continueOnCapturedContext: false);
					}
				}
				finally
				{
					ClearWorkDirectory(directory);
					EndMediaOperation(cancellation);
				}
			}
			finally
			{
				if (cancellation != null)
				{
					((IDisposable)cancellation).Dispose();
				}
			}
		}, report: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYH(), request.Ids);
	}

	private (string Path, string Kind, string Name) ResolveSource(TlLcdNativeMediaRequest request)
	{
		if (!string.IsNullOrEmpty(request.SourceId))
		{
			TlLcdLibraryItem tlLcdLibraryItem;
			try
			{
				tlLcdLibraryItem = _library.Get(request.SourceId);
			}
			catch (InvalidOperationException)
			{
				lock (_stateGate)
				{
					tlLcdLibraryItem = _saved.Values.FirstOrDefault((TlLcdSavedTarget e) => e.SourceId == request.SourceId && e.Source != null)?.Source ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYN());
				}
			}
			return (Path: _library.ResolveItem(tlLcdLibraryItem), Kind: tlLcdLibraryItem.Kind, Name: tlLcdLibraryItem.Name);
		}
		string presetId = request.PresetId;
		string text;
		if (!(presetId == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYn()))
		{
			if (!(presetId == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYC()))
			{
				if (!(presetId == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYO()))
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYN());
				}
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYp();
			}
			else
			{
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYP();
			}
		}
		else
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYo();
		}
		string text2 = text;
		string text3 = Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYQ(), text2);
		if (!File.Exists(text3))
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYN());
		}
		return (Path: text3, Kind: text2.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYq(), StringComparison.Ordinal) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc(), Name: text2);
	}

	public Task MediaPreviewAsync(TlLcdNativeMediaRequest request)
	{
		CancellationTokenSource cancellation;
		lock (_stateGate)
		{
			_previewCancellation?.Cancel();
			cancellation = (_previewCancellation = new CancellationTokenSource());
		}
		return Task.Run(async delegate
		{
			string directory = NewWorkDirectory();
			try
			{
				TlLcdComposition composition = TlLcdComposition.Clean(request.Composition, (request.Ids.Count > 0) ? request.Ids : request.Composition.Ids);
				(string, string, string) tuple = ResolveSource(request);
				string source = tuple.Item1;
				string kind = tuple.Item2;
				string presetId = request.PresetId;
				if ((presetId == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYn() || presetId == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYC()) ? true : false)
				{
					await EnsurePresetMetadataAsync(request.PresetId).WaitAsync(cancellation.Token).ConfigureAwait(continueOnCapturedContext: false);
				}
				IReadOnlyList<TlLcdEncodedTile> source2 = await TlLcdMediaEncoder.EncodeAsync(source, kind, request.Framing, composition, directory, cancellation.Token, null, Math.Max(0L, request.PositionMs)).ConfigureAwait(continueOnCapturedContext: false);
				lock (_stateGate)
				{
					if (_previewCancellation != cancellation || cancellation.IsCancellationRequested || Volatile.Read(ref _disposed) != 0)
					{
						return;
					}
					_mediaPreview = new TlLcdMediaPreview
					{
						Key = (request.Key ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
						PositionMs = request.PositionMs,
						Tiles = source2.Select((TlLcdEncodedTile t) => new TlLcdPreviewTile
						{
							Id = t.Id,
							Jpeg = t.Thumb
						}).ToList()
					};
				}
				Notify();
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception ex2)
			{
				lock (_stateGate)
				{
					if (_previewCancellation == cancellation)
					{
						_error = ex2.Message;
					}
				}
				Notify();
			}
			finally
			{
				ClearWorkDirectory(directory);
				lock (_stateGate)
				{
					if (_previewCancellation == cancellation)
					{
						_previewCancellation = null;
					}
				}
				cancellation.Dispose();
			}
		});
	}

	private Task<TlLcdLibraryItem> EnsurePresetMetadataAsync(string id)
	{
		lock (_stateGate)
		{
			if (_presetMetadata.TryGetValue(id, out var value))
			{
				return Task.FromResult(value);
			}
			if (_presetJobs.TryGetValue(id, out var value2))
			{
				return value2;
			}
			Task<TlLcdLibraryItem> task = Task.Run(async delegate
			{
				(string, string, string) tuple = ResolveSource(new TlLcdNativeMediaRequest
				{
					PresetId = id
				});
				string source = tuple.Item1;
				string name = tuple.Item3;
				CancellationToken token = _presetLifetime.Token;
				FileStream input = File.OpenRead(source);
				TlLcdLibraryItem result;
				try
				{
					string text = Convert.ToHexString(await SHA256.HashDataAsync(input, token).ConfigureAwait(continueOnCapturedContext: false)).ToLowerInvariant();
					string key = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJu() + id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + text))).ToLowerInvariant();
					string directory = Path.Combine(_o.Directory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZI());
					Directory.CreateDirectory(directory);
					TlLcdMediaInfo info = await TlLcdMediaEncoder.ProbeAsync(source, token).ConfigureAwait(continueOnCapturedContext: false);
					bool existed = File.Exists(Path.Combine(directory, key + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZN()));
					string text2 = await TlLcdMediaEncoder.GifPreviewAsync(source, directory, token, key).ConfigureAwait(continueOnCapturedContext: false);
					if (new DirectoryInfo(directory).EnumerateFiles().Sum((FileInfo f) => f.Length) > 2147483648u)
					{
						if (!existed)
						{
							File.Delete(Path.Combine(directory, text2));
						}
						throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZM());
					}
					TlLcdLibraryItem tlLcdLibraryItem = new TlLcdLibraryItem
					{
						Id = id,
						Name = name,
						Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(),
						Width = info.Width,
						Height = info.Height,
						Duration = info.Duration,
						PreviewFile = text2,
						PreviewUrl = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZo() + text2
					};
					lock (_stateGate)
					{
						_presetMetadata[id] = tlLcdLibraryItem;
					}
					Notify();
					result = tlLcdLibraryItem;
				}
				finally
				{
					if (input != null)
					{
						await input.DisposeAsync();
					}
				}
				return result;
			});
			_presetJobs[id] = task;
			task.ContinueWith(delegate(Task<TlLcdLibraryItem> completed)
			{
				if (completed.IsFaulted)
				{
					_ = completed.Exception;
				}
				lock (_stateGate)
				{
					_presetJobs.Remove(id);
				}
			}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
			return task;
		}
	}

	private async Task ApplyTilesAsync(IReadOnlyList<TlLcdEncodedTile> tiles, TlLcdNativeMediaRequest request, TlLcdComposition composition, string kind, string name, long generation)
	{
		if (tiles.Count == 0 || tiles.Count != composition.Ids.Count)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYB());
		}
		TlLcdSettings settings = TlLcdSettings.Clean(request.Settings);
		settings.Mode = ((request.Animation == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYg() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nP());
		List<TlLcdSavedTarget> entries = tiles.Select((TlLcdEncodedTile t) => Target(t.Id)).ToList();
		Dictionary<string, string> files = new Dictionary<string, string>(StringComparer.Ordinal);
		Dictionary<string, TlLcdSavedTarget> previous;
		List<TlLcdSavedGroup> previousGroups;
		lock (_stateGate)
		{
			previous = _saved.ToDictionary<KeyValuePair<string, TlLcdSavedTarget>, string, TlLcdSavedTarget>((KeyValuePair<string, TlLcdSavedTarget> p) => p.Key, (KeyValuePair<string, TlLcdSavedTarget> p) => Copy(p.Value), StringComparer.Ordinal);
			previousGroups = _groups.Values.Select((TlLcdSavedGroup g) => new TlLcdSavedGroup
			{
				Id = g.Id,
				Members = g.Members.ToList(),
				Layout = g.Layout,
				Speed = g.Speed,
				Loop = g.Loop,
				Paused = g.Paused,
				PositionMs = g.PositionMs
			}).ToList();
		}
		string group = null;
		HashSet<string> activated = new HashSet<string>(StringComparer.Ordinal);
		try
		{
			foreach (TlLcdEncodedTile tile in tiles)
			{
				CheckCurrent(generation);
				DemandAllowed();
				if (!files.ContainsKey(tile.Path))
				{
					Dictionary<string, string> dictionary = files;
					string path = tile.Path;
					Dictionary<string, string> dictionary2 = dictionary;
					string key = path;
					dictionary2[key] = await WithLeaseMaintenanceAsync(() => StoreMediaFileAsync(tile.Path, _mediaCancellation?.Token ?? CancellationToken.None)).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			List<TlLcdGroupMemberDto> members = new List<TlLcdGroupMemberDto>();
			foreach (TlLcdEncodedTile tile2 in tiles)
			{
				SetProgress(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO(), (double)members.Count / (double)tiles.Count);
				string token = await PrepareFileAsync(tile2.Id, tile2.Type, Path.Combine(_o.Directory, files[tile2.Path]), generation).ConfigureAwait(continueOnCapturedContext: false);
				members.Add(new TlLcdGroupMemberDto
				{
					Target = tile2.Id,
					Token = token,
					Slot = members.Count,
					Brightness = settings.Brightness,
					Rotation = settings.Rotation
				});
			}
			lock (_stateGate)
			{
				foreach (string id in composition.Ids)
				{
					_transactionTargets.Add(id);
				}
			}
			bool flag = members.Count > 1;
			if (flag)
			{
				string mode = composition.Mode;
				flag = ((mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYb() || mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PP()) ? true : false);
			}
			if (flag)
			{
				group = Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co());
				string key = group;
				await AwaitGroupJobAsync(key, await RequestAsync(new TlLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ps(),
					Group = group,
					Members = members,
					Layout = ((composition.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYb()) ? composition.Axis : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PP()),
					Speed = (request.Animation?.Speed ?? 1.0),
					Loop = true
				}).ConfigureAwait(continueOnCapturedContext: false), generation).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				foreach (TlLcdGroupMemberDto member in members)
				{
					activated.Add(member.Target);
					await ConfigureAsync(member.Target, settings, generation).ConfigureAwait(continueOnCapturedContext: false);
					string target = member.Target;
					string key = target;
					await AwaitJobAsync(key, await RequestAsync(new TlLcdRequestDto
					{
						Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf(),
						Target = member.Target,
						Token = member.Token
					}), generation).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			CheckCurrent(generation);
			lock (_stateGate)
			{
				for (int i = 0; i < entries.Count; i++)
				{
					TlLcdSavedTarget tlLcdSavedTarget = entries[i];
					TlLcdEncodedTile tlLcdEncodedTile = tiles[i];
					DetachSavedGroupLocked(tlLcdSavedTarget.Id);
					tlLcdSavedTarget.Settings = TlLcdSettings.Clean(settings);
					tlLcdSavedTarget.Enabled = true;
					tlLcdSavedTarget.MediaFile = files[tlLcdEncodedTile.Path];
					tlLcdSavedTarget.MediaType = tlLcdEncodedTile.Type;
					tlLcdSavedTarget.MediaKind = kind;
					tlLcdSavedTarget.MediaName = name;
					tlLcdSavedTarget.Thumb = tlLcdEncodedTile.Thumb;
					tlLcdSavedTarget.SourceId = request.SourceId;
					string presetId = request.PresetId;
					tlLcdSavedTarget.PresetId = (((presetId == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYn() || presetId == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYC() || presetId == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYO()) ? true : false) ? request.PresetId : null);
					tlLcdSavedTarget.Framing = TlLcdFraming.Clean(request.Framing);
					tlLcdSavedTarget.Source = ((request.SourceId == null) ? null : SourceSnapshot(request.SourceId));
					tlLcdSavedTarget.Composition = composition;
					tlLcdSavedTarget.Animation = ((request.Animation == null) ? null : TlLcdAnimation.Clean(request.Animation));
					tlLcdSavedTarget.GroupId = group;
					tlLcdSavedTarget.Playback = null;
					_saved[tlLcdSavedTarget.Id] = tlLcdSavedTarget;
					_engaged.Add(tlLcdSavedTarget.Id);
					_previewSettings.Remove(tlLcdSavedTarget.Id);
					_preview.Remove(tlLcdSavedTarget.Id);
					if (!_order.Contains<string>(tlLcdSavedTarget.Id, StringComparer.Ordinal))
					{
						_order.Add(tlLcdSavedTarget.Id);
					}
				}
				if (group != null)
				{
					_groups[group] = new TlLcdSavedGroup
					{
						Id = group,
						Members = composition.Ids.ToList(),
						Layout = ((composition.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYb()) ? composition.Axis : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PP()),
						Speed = (request.Animation?.Speed ?? 1.0)
					};
				}
				try
				{
					SaveLocked();
				}
				catch
				{
					_saved.Clear();
					foreach (KeyValuePair<string, TlLcdSavedTarget> item in previous)
					{
						_saved[item.Key] = item.Value;
					}
					_groups.Clear();
					foreach (TlLcdSavedGroup item2 in previousGroups)
					{
						_groups[item2.Id] = item2;
					}
					foreach (string id2 in composition.Ids)
					{
						_engaged.Remove(id2);
					}
					throw;
				}
			}
		}
		catch
		{
			if (group != null)
			{
				try
				{
					string key = group;
					await AwaitGroupJobAsync(key, await RequestAsync(new TlLcdRequestDto
					{
						Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pT(),
						Group = group,
						Data = TlLcdFrameRenderer.Blank()
					}), generation).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (Exception)
				{
				}
			}
			else
			{
				foreach (string item3 in activated)
				{
					try
					{
						await StopTargetAsync(item3, generation).ConfigureAwait(continueOnCapturedContext: false);
					}
					catch (Exception)
					{
					}
					lock (_stateGate)
					{
						_engaged.Remove(item3);
					}
				}
			}
			foreach (TlLcdEncodedTile tile3 in tiles)
			{
				try
				{
					await _o.Send(new TlLcdRequestDto
					{
						Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pe(),
						Target = tile3.Id
					}).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (Exception)
				{
				}
			}
			throw;
		}
		finally
		{
			lock (_stateGate)
			{
				foreach (string id3 in composition.Ids)
				{
					_transactionTargets.Remove(id3);
				}
				foreach (string value in files.Values)
				{
					_pendingFiles.Remove(value);
				}
				PruneMediaLocked();
				_progress = null;
			}
		}
	}

	private async Task<string> StoreMediaFileAsync(string source, CancellationToken cancellation)
	{
		FileStream stream = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, FileOptions.Asynchronous);
		string result;
		try
		{
			long length = stream.Length;
			if ((length <= 0 || length > 536870912) ? true : false)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYr());
			}
			string file = Convert.ToHexString(await SHA256.HashDataAsync(stream, cancellation).ConfigureAwait(continueOnCapturedContext: false)).ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVB();
			string path;
			lock (_stateGate)
			{
				Directory.CreateDirectory(_o.Directory);
				PruneMediaLocked();
				path = Path.Combine(_o.Directory, file);
				if (!File.Exists(path) && (from f in new DirectoryInfo(_o.Directory).EnumerateFiles(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYL())
					where ValidMediaName(f.Name)
					select f).Sum((FileInfo f) => f.Length) + stream.Length > 2147483648u)
				{
					throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYl());
				}
				_pendingFiles.Add(file);
			}
			try
			{
				if (!File.Exists(path))
				{
					stream.Position = 0L;
					FileStream output = new FileStream(path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU(), FileMode.Create, FileAccess.Write, FileShare.None, 65536, FileOptions.Asynchronous);
					try
					{
						await stream.CopyToAsync(output, cancellation).ConfigureAwait(continueOnCapturedContext: false);
					}
					finally
					{
						if (output != null)
						{
							await output.DisposeAsync();
						}
					}
					File.Move(path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU(), path, overwrite: true);
				}
			}
			catch
			{
				lock (_stateGate)
				{
					_pendingFiles.Remove(file);
				}
				try
				{
					File.Delete(path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU());
				}
				catch (IOException)
				{
				}
				catch (UnauthorizedAccessException)
				{
				}
				throw;
			}
			result = file;
		}
		finally
		{
			if (stream != null)
			{
				await stream.DisposeAsync();
			}
		}
		return result;
	}

	private async Task<string> PrepareFileAsync(string id, string type, string file, long generation)
	{
		FileStream input = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read, 49152, FileOptions.Asynchronous | FileOptions.SequentialScan);
		string result;
		try
		{
			long length = input.Length;
			if ((length <= 0 || length > 536870912) ? true : false)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYK());
			}
			CheckCurrent(generation);
			DemandAllowed();
			string token = (await RequestAsync(new TlLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
				Target = id,
				Type = type,
				Size = checked((int)input.Length)
			}).ConfigureAwait(continueOnCapturedContext: false)).Fans.FirstOrDefault((TlLcdFanDto f) => f.Id == id)?.StageToken ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRt());
			byte[] buffer = new byte[49152];
			int seq = 0;
			int length2;
			while ((length2 = await input.ReadAsync(buffer).ConfigureAwait(continueOnCapturedContext: false)) != 0)
			{
				CheckCurrent(generation);
				DemandAllowed();
				await RequestAsync(new TlLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
					Target = id,
					Token = token,
					Seq = seq++,
					Data = buffer.AsSpan(0, length2).ToArray()
				}).ConfigureAwait(continueOnCapturedContext: false);
			}
			TlLcdDto dto = await RequestAsync(new TlLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pf(),
				Target = id,
				Token = token
			}).ConfigureAwait(continueOnCapturedContext: false);
			await AwaitJobAsync(id, dto, generation, prepare: true).ConfigureAwait(continueOnCapturedContext: false);
			lock (_stateGate)
			{
				result = _native.Fans.FirstOrDefault((TlLcdFanDto f) => f.Id == id)?.PreparedToken ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRU());
			}
		}
		finally
		{
			if (input != null)
			{
				await input.DisposeAsync();
			}
		}
		return result;
	}

	private async Task UploadFileAsync(TlLcdSavedTarget entry, long generation)
	{
		string file = MediaPath(entry);
		string token = await PrepareFileAsync(entry.Id, entry.MediaType, file, generation).ConfigureAwait(continueOnCapturedContext: false);
		string id = entry.Id;
		string id2 = id;
		await AwaitJobAsync(id2, await RequestAsync(new TlLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf(),
			Target = entry.Id,
			Token = token
		}), generation).ConfigureAwait(continueOnCapturedContext: false);
		lock (_stateGate)
		{
			_engaged.Add(entry.Id);
		}
	}

	private string MediaPath(TlLcdSavedTarget saved)
	{
		if (!ValidMediaName(saved.MediaFile))
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYK());
		}
		string text = Path.Combine(_o.Directory, saved.MediaFile);
		using FileStream fileStream = File.OpenRead(text);
		long length = fileStream.Length;
		if (length <= 0 || length > 536870912 || false || Convert.ToHexString(SHA256.HashData(fileStream)).ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVB() != saved.MediaFile)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYk());
		}
		return text;
	}

	private async Task AwaitGroupJobAsync(string id, TlLcdDto dto, long generation)
	{
		long expected = dto.Groups.FirstOrDefault((TlLcdGroupDto g) => g.Id == id)?.Job?.Id ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRp());
		long deadline = Environment.TickCount64 + 90000;
		while (true)
		{
			CheckCurrent(generation);
			TlLcdGroupDto tlLcdGroupDto = dto.Groups.FirstOrDefault((TlLcdGroupDto g) => g.Id == id) ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRQ());
			TlLcdJobDto job = tlLcdGroupDto.Job;
			if (job == null || job.Id != expected)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRq());
			}
			if (!job.Running)
			{
				if (!job.Ok)
				{
					throw new InvalidOperationException(job.Error ?? tlLcdGroupDto.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRR());
				}
				return;
			}
			if (Environment.TickCount64 > deadline)
			{
				break;
			}
			await Task.Delay(75).ConfigureAwait(continueOnCapturedContext: false);
			dto = await RequestAsync(new TlLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
			}).ConfigureAwait(continueOnCapturedContext: false);
		}
		throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRr());
	}

	public Task PlaybackAsync(string act, IReadOnlyList<string> ids, string? groupId = null, long? positionMs = null, double? speed = null, bool? loop = null)
	{
		string groupId2 = groupId;
		return PerformAsync(async delegate(long generation)
		{
			DemandAllowed();
			string text = act;
			if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pt()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pU()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pu()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pV()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kp()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pv()))
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRo());
			}
			if (groupId2 != null)
			{
				lock (_stateGate)
				{
					if (!_native.Groups.Any((TlLcdGroupDto g) => g.Id == groupId2))
					{
						throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRQ());
					}
				}
				string id = groupId2;
				TlLcdDto dto = await RequestAsync(new TlLcdRequestDto
				{
					Act = act,
					Group = groupId2,
					PositionMs = positionMs,
					Speed = speed,
					Loop = loop
				});
				await AwaitGroupJobAsync(id, dto, generation).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				foreach (string item in ids.Distinct<string>(StringComparer.Ordinal).Take(36))
				{
					Target(item);
					string id = item;
					TlLcdDto dto2 = await RequestAsync(new TlLcdRequestDto
					{
						Act = act,
						Target = item,
						PositionMs = positionMs,
						Speed = speed,
						Loop = loop
					});
					await AwaitJobAsync(id, dto2, generation).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			lock (_stateGate)
			{
				SnapshotGroupClocksLocked();
				SaveLocked();
			}
		}, report: true, act, ids);
	}

	private void SnapshotGroupClocksLocked()
	{
		foreach (TlLcdGroupDto group in _native.Groups)
		{
			if (!_groups.TryGetValue(group.Id, out var value))
			{
				continue;
			}
			value.PositionMs = group.PositionMs;
			value.Paused = group.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qn() || group.Members.Any((string id) => _native.Fans.Any((TlLcdFanDto f) => f.Id == id && f.Playback?.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qn()));
			value.Speed = group.Speed;
			value.Loop = group.Loop;
		}
		foreach (TlLcdFanDto fan in _native.Fans)
		{
			if (_saved.TryGetValue(fan.Id, out var value2) && value2.Enabled && value2.GroupId == null && !_calibrating.Contains(value2.Id) && _engaged.Contains(value2.Id))
			{
				value2.Playback = CopyPlayback(fan.Playback);
			}
		}
	}

	private static TlLcdPlaybackDto? CopyPlayback(TlLcdPlaybackDto? p)
	{
		if (p != null)
		{
			return new TlLcdPlaybackDto
			{
				State = p.State,
				PositionMs = Math.Max(0L, p.PositionMs),
				DurationMs = p.DurationMs,
				FrameIndex = p.FrameIndex,
				FrameCount = p.FrameCount,
				Speed = TlLcdFraming.Number(p.Speed, 0.25, 4.0),
				Loop = p.Loop
			};
		}
		return null;
	}

	private async Task RestorePlaybackAsync(TlLcdSavedTarget entry, long generation)
	{
		TlLcdPlaybackDto p = entry.Playback;
		if (p != null)
		{
			string id = entry.Id;
			string id2 = id;
			await AwaitJobAsync(id2, await RequestAsync(new TlLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kp(),
				Target = entry.Id,
				Speed = p.Speed
			}), generation).ConfigureAwait(continueOnCapturedContext: false);
			id = entry.Id;
			id2 = id;
			await AwaitJobAsync(id2, await RequestAsync(new TlLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pv(),
				Target = entry.Id,
				Loop = p.Loop
			}), generation).ConfigureAwait(continueOnCapturedContext: false);
			if (p.PositionMs > 0)
			{
				id = entry.Id;
				id2 = id;
				await AwaitJobAsync(id2, await RequestAsync(new TlLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pV(),
					Target = entry.Id,
					PositionMs = p.PositionMs
				}), generation).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (p.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qn())
			{
				id = entry.Id;
				id2 = id;
				await AwaitJobAsync(id2, await RequestAsync(new TlLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pt(),
					Target = entry.Id
				}), generation).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	private void DetachSavedGroupLocked(string id)
	{
		if (!_saved.TryGetValue(id, out var value))
		{
			return;
		}
		string groupId = value.GroupId;
		if (groupId == null)
		{
			return;
		}
		value.GroupId = null;
		if (!_groups.TryGetValue(groupId, out var value2))
		{
			return;
		}
		value2.Members.Remove(id);
		if (value2.Members.Count >= 2)
		{
			return;
		}
		foreach (string member in value2.Members)
		{
			if (_saved.TryGetValue(member, out var value3))
			{
				value3.GroupId = null;
			}
		}
		_groups.Remove(groupId);
	}

	private async Task RestoreGroupsAsync(long generation, long now)
	{
		TlLcdSavedGroup[] array;
		lock (_stateGate)
		{
			array = _groups.Values.ToArray();
		}
		TlLcdSavedGroup[] array2 = array;
		TlLcdSavedGroup[] array3 = array2;
		foreach (TlLcdSavedGroup group in array3)
		{
			List<TlLcdSavedTarget> entries;
			lock (_stateGate)
			{
				entries = (from key in @group.Members.Where(_saved.ContainsKey)
					select Copy(_saved[key])).ToList();
			}
			if (entries.Count < 2 || entries.Any((TlLcdSavedTarget e) => !e.Enabled || _calibrating.Contains(e.Id) || _retryAfter.GetValueOrDefault(e.Id) > now))
			{
				continue;
			}
			TlLcdFanDto[] source = entries.Select((TlLcdSavedTarget e) => _native.Fans.FirstOrDefault(delegate(TlLcdFanDto f)
			{
				bool flag2 = f.Id == e.Id;
				if (flag2)
				{
					string state2 = f.State;
					flag2 = ((state2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk() || state2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()) ? true : false);
				}
				return flag2 && e.Port == f.Port && e.Position == f.Position && e.Serial == (f.Serial ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			})).ToArray();
			if (source.Any((TlLcdFanDto f) => f == null))
			{
				continue;
			}
			if (_native.Groups.Any(delegate(TlLcdGroupDto g)
			{
				bool flag = g.Id == group.Id;
				if (flag)
				{
					string state = g.State;
					flag = ((state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pp() || state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qn() || state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QN() || state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pn()) ? true : false);
				}
				return flag && g.Members.SequenceEqual<string>(group.Members, StringComparer.Ordinal);
			}) && source.All((TlLcdFanDto f) => f.GroupId == group.Id))
			{
				foreach (TlLcdSavedTarget item in entries)
				{
					lock (_stateGate)
					{
						_engaged.Add(item.Id);
					}
					await RequestAsync(new TlLcdRequestDto
					{
						Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mH(),
						Target = item.Id
					}).ConfigureAwait(continueOnCapturedContext: false);
				}
				continue;
			}
			try
			{
				List<TlLcdGroupMemberDto> members = new List<TlLcdGroupMemberDto>();
				foreach (TlLcdSavedTarget entry in entries)
				{
					List<TlLcdGroupMemberDto> list = members;
					TlLcdGroupMemberDto tlLcdGroupMemberDto = new TlLcdGroupMemberDto
					{
						Target = entry.Id
					};
					TlLcdGroupMemberDto tlLcdGroupMemberDto2 = tlLcdGroupMemberDto;
					tlLcdGroupMemberDto2.Token = await PrepareFileAsync(entry.Id, entry.MediaType, MediaPath(entry), generation).ConfigureAwait(continueOnCapturedContext: false);
					tlLcdGroupMemberDto.Slot = members.Count;
					tlLcdGroupMemberDto.Brightness = entry.Settings.Brightness;
					tlLcdGroupMemberDto.Rotation = entry.Settings.Rotation;
					list.Add(tlLcdGroupMemberDto);
				}
				lock (_stateGate)
				{
					foreach (TlLcdSavedTarget item2 in entries)
					{
						_transactionTargets.Add(item2.Id);
					}
				}
				string id = group.Id;
				string id2 = id;
				await AwaitGroupJobAsync(id2, await RequestAsync(new TlLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ps(),
					Group = group.Id,
					Layout = group.Layout,
					Members = members,
					Speed = group.Speed,
					Loop = group.Loop
				}), generation).ConfigureAwait(continueOnCapturedContext: false);
				if (group.PositionMs > 0)
				{
					id = group.Id;
					id2 = id;
					await AwaitGroupJobAsync(id2, await RequestAsync(new TlLcdRequestDto
					{
						Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pV(),
						Group = group.Id,
						PositionMs = group.PositionMs
					}), generation).ConfigureAwait(continueOnCapturedContext: false);
				}
				if (group.Paused)
				{
					id = group.Id;
					id2 = id;
					await AwaitGroupJobAsync(id2, await RequestAsync(new TlLcdRequestDto
					{
						Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pt(),
						Group = group.Id
					}), generation).ConfigureAwait(continueOnCapturedContext: false);
				}
				lock (_stateGate)
				{
					foreach (TlLcdSavedTarget item3 in entries)
					{
						_engaged.Add(item3.Id);
					}
				}
			}
			catch (Exception ex) when (!(ex is OperationCanceledException))
			{
				lock (_stateGate)
				{
					foreach (TlLcdSavedTarget item4 in entries)
					{
						_retryAfter[item4.Id] = now + 15000;
						_engaged.Remove(item4.Id);
					}
				}
				_error = ex.Message;
			}
			finally
			{
				lock (_stateGate)
				{
					foreach (TlLcdSavedTarget item5 in entries)
					{
						_transactionTargets.Remove(item5.Id);
					}
				}
			}
			entries = null;
		}
	}

	private CancellationTokenSource BeginMediaOperation()
	{
		lock (_stateGate)
		{
			return _mediaCancellation = new CancellationTokenSource();
		}
	}

	private async Task<T> WithLeaseMaintenanceAsync<T>(Func<Task<T>> work)
	{
		Task<T> operation = work();
		while (true)
		{
			bool flag = !operation.IsCompleted;
			if (flag)
			{
				flag = await Task.WhenAny(operation, Task.Delay(5000)).ConfigureAwait(continueOnCapturedContext: false) != operation;
			}
			if (!flag)
			{
				break;
			}
			try
			{
				await RenewEngagedAsync(null).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				lock (_stateGate)
				{
					_error = ex.Message;
				}
			}
		}
		return await operation.ConfigureAwait(continueOnCapturedContext: false);
	}

	private void EndMediaOperation(CancellationTokenSource cancellation)
	{
		lock (_stateGate)
		{
			if (_mediaCancellation == cancellation)
			{
				_mediaCancellation = null;
			}
			_progress = null;
		}
	}

	private void SetProgress(string stage, double value)
	{
		lock (_stateGate)
		{
			_progress = new TlLcdProgress
			{
				Stage = stage,
				Value = Math.Clamp(value, 0.0, 1.0)
			};
		}
		Notify();
	}

	private string NewWorkDirectory()
	{
		string text = Path.Combine(_o.Directory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYR(), Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()));
		Directory.CreateDirectory(text);
		return text;
	}

	private void ClearWorkDirectory(string path)
	{
		ReadOnlySpan<char> readOnlySpan = Path.GetFullPath(Path.Combine(_o.Directory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYR()));
		char reference = Path.DirectorySeparatorChar;
		string value = string.Concat(readOnlySpan, new ReadOnlySpan<char>(ref reference));
		string fullPath = Path.GetFullPath(path);
		if (!fullPath.StartsWith(value, StringComparison.OrdinalIgnoreCase) || Path.GetFileName(fullPath).Length != 32)
		{
			return;
		}
		try
		{
			foreach (string item in Directory.EnumerateFiles(fullPath))
			{
				File.Delete(item);
			}
			Directory.Delete(fullPath, recursive: false);
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
	}

	private TlLcdLibraryItem? SourceSnapshot(string? id)
	{
		string id2 = id;
		if (id2 == null)
		{
			return null;
		}
		try
		{
			return _library.Get(id2);
		}
		catch (InvalidOperationException)
		{
			lock (_stateGate)
			{
				return _saved.Values.FirstOrDefault((TlLcdSavedTarget e) => e.SourceId == id2 && e.Source != null)?.Source;
			}
		}
	}

	private byte[] SystemFrame(string id, TlLcdSettings cfg, LcdSensors sensors, TlLcdSavedTarget? entry = null)
	{
		lock (_stateGate)
		{
			if (Volatile.Read(ref _disposed) != 0)
			{
				throw new OperationCanceledException();
			}
			if (entry == null)
			{
				entry = _saved.GetValueOrDefault(id);
			}
			byte[] background = null;
			if (entry != null && entry.MediaFile != null)
			{
				if (!_backgrounds.TryGetValue(entry.MediaFile, out var value))
				{
					TlLcdSystemBackground tlLcdSystemBackground2 = (_backgrounds[entry.MediaFile] = new TlLcdSystemBackground(MediaPath(entry), entry.MediaType));
					value = tlLcdSystemBackground2;
				}
				if (!_systemEpoch.TryGetValue(id, out var value2))
				{
					long num = (_systemEpoch[id] = Environment.TickCount64);
					value2 = num;
				}
				background = value.Read(Environment.TickCount64 - value2);
			}
			return TlLcdFrameRenderer.RenderComposite(sensors, cfg, background, Rpm(id));
		}
	}

	private async Task TickSystemAsync()
	{
		bool flag = Volatile.Read(ref _disposed) != 0;
		if (!flag)
		{
			flag = !(await _operation.WaitAsync(0).ConfigureAwait(continueOnCapturedContext: false));
		}
		if (flag)
		{
			return;
		}
		try
		{
			long generation = Interlocked.Read(ref _generation);
			if (_calibrating.Count > 0)
			{
				await TickCalibrationAsync(generation).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (!_o.Allowed())
			{
				return;
			}
			TlLcdSavedTarget[] entries;
			lock (_stateGate)
			{
				entries = _saved.Values.Where((TlLcdSavedTarget e) => e.Enabled && e.Settings.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu() && !_calibrating.Contains(e.Id) && !_transactionTargets.Contains(e.Id) && _engaged.Contains(e.Id) && _retryAfter.GetValueOrDefault(e.Id) <= Environment.TickCount64).Select(Copy).ToArray();
			}
			if (entries.Length == 0)
			{
				return;
			}
			if ((object)_systemSensors == null || Environment.TickCount64 - _systemSensorAt >= 1000)
			{
				_systemSensors = _o.Sensors();
				_systemSensorAt = Environment.TickCount64;
			}
			LcdSensors sensors = _systemSensors;
			int first = _systemNext++ % entries.Length;
			for (int offset = 0; offset < entries.Length; offset++)
			{
				TlLcdSavedTarget entry = entries[(first + offset) % entries.Length];
				TlLcdFanDto tlLcdFanDto = _native.Fans.FirstOrDefault(delegate(TlLcdFanDto f)
				{
					bool flag2 = f.Id == entry.Id;
					if (flag2)
					{
						string state = f.State;
						flag2 = ((state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() || state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk()) ? true : false);
					}
					return flag2;
				});
				if (tlLcdFanDto == null || entry.Port != tlLcdFanDto.Port || entry.Position != tlLcdFanDto.Position || entry.Serial != (tlLcdFanDto.Serial ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()))
				{
					continue;
				}
				long now = Environment.TickCount64;
				int item = 0;
				lock (_stateGate)
				{
					if (Volatile.Read(ref _disposed) != 0)
					{
						break;
					}
				}
				lock (_stateGate)
				{
					if (entry.MediaFile != null)
					{
						if (!_backgrounds.TryGetValue(entry.MediaFile, out var value))
						{
							TlLcdSystemBackground tlLcdSystemBackground2 = (_backgrounds[entry.MediaFile] = new TlLcdSystemBackground(MediaPath(entry), entry.MediaType));
							value = tlLcdSystemBackground2;
						}
						if (!_systemEpoch.TryGetValue(entry.Id, out var value2))
						{
							long num2 = (_systemEpoch[entry.Id] = now);
							value2 = num2;
						}
						item = value.Index(now - value2);
					}
				}
				(string, int frame, long) stamp = (entry.MediaFile ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), frame: item, now / 1000);
				lock (_stateGate)
				{
					(string, int, long) valueOrDefault = _systemSent.GetValueOrDefault(entry.Id);
					(string, int, long) tuple = stamp;
					if (valueOrDefault.Item1 == tuple.Item1 && valueOrDefault.Item2 == tuple.Item2 && valueOrDefault.Item3 == tuple.Item3)
					{
						continue;
					}
				}
				try
				{
					CheckCurrent(generation);
					DemandAllowed();
					byte[] data = SystemFrame(entry.Id, entry.Settings, sensors, entry);
					if (_blank == null)
					{
						_blank = TlLcdFrameRenderer.Blank();
					}
					string id = entry.Id;
					string id2 = id;
					await AwaitJobAsync(id2, await RequestAsync(new TlLcdRequestDto
					{
						Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(),
						Target = entry.Id,
						Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oe(),
						Data = data,
						ClearData = _blank
					}), generation).ConfigureAwait(continueOnCapturedContext: false);
					lock (_stateGate)
					{
						_systemSent[entry.Id] = stamp;
					}
				}
				catch (Exception ex) when (!(ex is OperationCanceledException))
				{
					lock (_stateGate)
					{
						_error = ex.Message;
						_retryAfter[entry.Id] = now + 15000;
						_engaged.Remove(entry.Id);
					}
				}
			}
		}
		catch (Exception ex2)
		{
			if (!(ex2 is OperationCanceledException))
			{
				lock (_stateGate)
				{
					_error = ex2.Message;
					return;
				}
			}
		}
		finally
		{
			_operation.Release();
		}
	}

	private async Task ApplySystemTilesAsync(IReadOnlyList<TlLcdEncodedTile> tiles, TlLcdNativeMediaRequest request, TlLcdComposition composition, string kind, string name, long generation)
	{
		if (tiles.Count == 0 || tiles.Count != composition.Ids.Count)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYB());
		}
		TlLcdSettings cfg = TlLcdSettings.Clean(request.Settings);
		cfg.Mode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu();
		List<TlLcdSavedTarget> source = composition.Ids.Select(Target).ToList();
		List<TlLcdSavedTarget> entries = source.Select(Copy).ToList();
		Dictionary<string, string> files = new Dictionary<string, string>(StringComparer.Ordinal);
		List<string> activated = new List<string>();
		try
		{
			foreach (TlLcdEncodedTile tile in tiles)
			{
				CheckCurrent(generation);
				DemandAllowed();
				if (!files.ContainsKey(tile.Path))
				{
					Dictionary<string, string> dictionary = files;
					string path = tile.Path;
					Dictionary<string, string> dictionary2 = dictionary;
					string key = path;
					dictionary2[key] = await WithLeaseMaintenanceAsync(() => StoreMediaFileAsync(tile.Path, _mediaCancellation?.Token ?? CancellationToken.None)).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			lock (_stateGate)
			{
				foreach (string id in composition.Ids)
				{
					_transactionTargets.Add(id);
				}
			}
			for (int i = 0; i < entries.Count; i++)
			{
				TlLcdSavedTarget entry = entries[i];
				TlLcdEncodedTile tlLcdEncodedTile = tiles[i];
				entry.Settings = TlLcdSettings.Clean(cfg);
				entry.Enabled = true;
				entry.MediaFile = files[tlLcdEncodedTile.Path];
				entry.MediaType = tlLcdEncodedTile.Type;
				entry.MediaKind = kind;
				entry.MediaName = name;
				entry.Thumb = tlLcdEncodedTile.Thumb;
				entry.SourceId = request.SourceId;
				entry.Source = SourceSnapshot(request.SourceId);
				string presetId = request.PresetId;
				entry.PresetId = (((presetId == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYn() || presetId == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYC() || presetId == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYO()) ? true : false) ? request.PresetId : null);
				entry.Framing = TlLcdFraming.Clean(request.Framing);
				entry.Composition = composition;
				entry.GroupId = null;
				entry.Animation = null;
				entry.Playback = null;
				await ConfigureAsync(entry.Id, cfg, generation).ConfigureAwait(continueOnCapturedContext: false);
				lock (_stateGate)
				{
					_systemEpoch[entry.Id] = Environment.TickCount64;
					_systemSent.Remove(entry.Id);
				}
				activated.Add(entry.Id);
				await LiveAsync(entry.Id, cfg, generation, entry).ConfigureAwait(continueOnCapturedContext: false);
			}
			CheckCurrent(generation);
			lock (_stateGate)
			{
				Dictionary<string, TlLcdSavedTarget> dictionary3 = _saved.ToDictionary<KeyValuePair<string, TlLcdSavedTarget>, string, TlLcdSavedTarget>((KeyValuePair<string, TlLcdSavedTarget> p) => p.Key, (KeyValuePair<string, TlLcdSavedTarget> p) => Copy(p.Value), StringComparer.Ordinal);
				Dictionary<string, TlLcdSavedGroup> dictionary4 = _groups.ToDictionary<KeyValuePair<string, TlLcdSavedGroup>, string, TlLcdSavedGroup>((KeyValuePair<string, TlLcdSavedGroup> p) => p.Key, (KeyValuePair<string, TlLcdSavedGroup> p) => new TlLcdSavedGroup
				{
					Id = p.Value.Id,
					Members = p.Value.Members.ToList(),
					Layout = p.Value.Layout,
					Speed = p.Value.Speed,
					Loop = p.Value.Loop,
					Paused = p.Value.Paused,
					PositionMs = p.Value.PositionMs
				}, StringComparer.Ordinal);
				string[] collection = _order.ToArray();
				try
				{
					foreach (TlLcdSavedTarget item in entries)
					{
						DetachSavedGroupLocked(item.Id);
						_saved[item.Id] = item;
						if (!_order.Contains(item.Id))
						{
							_order.Add(item.Id);
						}
					}
					SaveLocked();
				}
				catch
				{
					_saved.Clear();
					foreach (KeyValuePair<string, TlLcdSavedTarget> item2 in dictionary3)
					{
						_saved[item2.Key] = item2.Value;
					}
					_groups.Clear();
					foreach (KeyValuePair<string, TlLcdSavedGroup> item3 in dictionary4)
					{
						_groups[item3.Key] = item3.Value;
					}
					_order.Clear();
					_order.AddRange(collection);
					throw;
				}
				foreach (TlLcdSavedTarget item4 in entries)
				{
					_previewSettings.Remove(item4.Id);
					_preview.Remove(item4.Id);
				}
			}
		}
		catch
		{
			foreach (string item5 in activated)
			{
				try
				{
					await StopTargetAsync(item5, generation).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (Exception)
				{
				}
				lock (_stateGate)
				{
					_engaged.Remove(item5);
				}
			}
			throw;
		}
		finally
		{
			lock (_stateGate)
			{
				foreach (string id2 in composition.Ids)
				{
					_transactionTargets.Remove(id2);
				}
				foreach (string value in files.Values)
				{
					_pendingFiles.Remove(value);
				}
				PruneMediaLocked();
				_progress = null;
			}
		}
	}
}
