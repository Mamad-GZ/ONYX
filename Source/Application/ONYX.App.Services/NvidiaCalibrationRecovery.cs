using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using ONYX.App.Engine;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class NvidiaCalibrationRecovery
{
	private sealed class State
	{
		public int Version { get; set; } = 1;


		public GpuRecoveryState Evidence { get; set; } = new GpuRecoveryState();


		public bool CoreApplied { get; set; }

		public bool NvLocked { get; set; }

		public int PrevPowerPcm { get; set; }

		public bool MemoryApplied { get; set; }

		public bool LegacyUnbound { get; set; }

		public bool SessionOpen { get; set; }
	}

	private static readonly Lazy<NvidiaCalibrationRecovery> Shared = new Lazy<NvidiaCalibrationRecovery>(() => new NvidiaCalibrationRecovery(new NetworkHelperClient(), Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECx())));

	private readonly object _gate = new object();

	private readonly NetworkHelperClient _helper;

	private readonly string _path;

	private State _state = new State();

	private bool _active;

	private bool _memoryOnly;

	private bool _unreadable;

	private MeasurementFailure _firstFailure;

	internal static NvidiaCalibrationRecovery Current => Shared.Value;

	private bool HasLevers
	{
		get
		{
			if (!_state.CoreApplied && !_state.NvLocked && _state.PrevPowerPcm <= 0)
			{
				return _state.MemoryApplied;
			}
			return true;
		}
	}

	internal bool HasPending
	{
		get
		{
			lock (_gate)
			{
				return Pending;
			}
		}
	}

	internal bool BlocksMutations
	{
		get
		{
			lock (_gate)
			{
				return _active || Pending;
			}
		}
	}

	internal MeasurementFailure LastFailure
	{
		get
		{
			lock (_gate)
			{
				return _firstFailure;
			}
		}
	}

	private bool Pending
	{
		get
		{
			if (!_unreadable && !_state.LegacyUnbound && !HasLevers)
			{
				return _state.Evidence.Pending;
			}
			return true;
		}
	}

	internal NvidiaCalibrationRecovery(NetworkHelperClient helper, string path)
	{
		_helper = helper;
		_path = path;
		try
		{
			if (!File.Exists(path))
			{
				return;
			}
			if (new FileInfo(path).Length > 65536)
			{
				_unreadable = true;
				return;
			}
			string json = File.ReadAllText(path);
			using JsonDocument jsonDocument = JsonDocument.Parse(json);
			JsonElement root = jsonDocument.RootElement;
			if (root.ValueKind != JsonValueKind.Object || new string[8]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQW(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECH(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECh(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECI(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECi(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECJ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECj(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECK()
			}.Any((string name) => !root.TryGetProperty(name, out var _)))
			{
				_unreadable = true;
				return;
			}
			State state = JsonSerializer.Deserialize<State>(json);
			if (state == null || state.Version != 1 || state.Evidence == null || state.PrevPowerPcm < 0)
			{
				_unreadable = true;
				return;
			}
			_state = state;
			if (HasLevers)
			{
				_state.Evidence.Begin();
			}
		}
		catch
		{
			_unreadable = true;
		}
	}

	internal bool OpenSessionMarker()
	{
		lock (_gate)
		{
			if (_active || Pending)
			{
				return false;
			}
			_state.SessionOpen = true;
			return Save();
		}
	}

	internal bool TryBegin(bool memoryOnly)
	{
		lock (_gate)
		{
			if (_active)
			{
				return false;
			}
			if (Pending)
			{
				TryRestorePending();
			}
			if (Pending)
			{
				return false;
			}
			string cardKey = GpuInfo.FreshPrimaryPciIdForRecovery();
			GpuRecoveryState gpuRecoveryState = new GpuRecoveryState
			{
				CardKey = cardKey,
				Vendor = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfO()
			};
			if (!gpuRecoveryState.Matches(cardKey, GpuTuneService.TunedVendorNow(), GpuInfo.CurrentIdentity.Known))
			{
				return false;
			}
			GpuRecoveryClockResult gpuRecoveryClockResult = LeverIo.ReadCoreOffsetForRecovery(_helper);
			if (!gpuRecoveryClockResult.HasResponse || !gpuRecoveryClockResult.Ok || gpuRecoveryClockResult.PhysicalGpuCount.GetValueOrDefault() != 1 || Math.Abs((long)gpuRecoveryClockResult.DeltaKhz) > 1000)
			{
				return false;
			}
			_state = new State
			{
				Evidence = gpuRecoveryState,
				SessionOpen = true
			};
			if (!Save())
			{
				_state = new State();
				return false;
			}
			_memoryOnly = memoryOnly;
			_active = true;
			_firstFailure = default(MeasurementFailure);
			return true;
		}
	}

	internal bool NoteLegacyRun()
	{
		lock (_gate)
		{
			if (_active)
			{
				return false;
			}
			if (_unreadable)
			{
				return false;
			}
			if (HasLevers || _state.Evidence.Pending || _state.SessionOpen)
			{
				return true;
			}
			_state.LegacyUnbound = true;
			return Save();
		}
	}

	private bool TargetReady()
	{
		if (!_active || _unreadable || _state.LegacyUnbound || _firstFailure.Present)
		{
			return false;
		}
		GpuRecoveryClockResult gpuRecoveryClockResult = LeverIo.ReadCoreOffsetForRecovery(_helper);
		if (_state.Evidence.Matches(GpuInfo.FreshPrimaryPciIdForRecovery(), GpuTuneService.TunedVendorNow(), GpuInfo.CurrentIdentity.Known) && gpuRecoveryClockResult.HasResponse && gpuRecoveryClockResult.Ok && gpuRecoveryClockResult.PhysicalGpuCount.GetValueOrDefault() == 1)
		{
			if (_memoryOnly)
			{
				return Math.Abs((long)gpuRecoveryClockResult.DeltaKhz) <= 1000;
			}
			return true;
		}
		return false;
	}

	private static GpuRecoveryMutationResult Rejected(string why)
	{
		return new GpuRecoveryMutationResult(HasResponse: true, Ok: false, null, why, null, null);
	}

	private GpuRecoveryMutationResult Unknown(string why)
	{
		Fail(why);
		_state.Evidence.OutcomeUnknown = true;
		_state.Evidence.Begin();
		Save();
		return new GpuRecoveryMutationResult(HasResponse: false, Ok: false, null, why, null, null);
	}

	private void Fail(string why)
	{
		if (!_firstFailure.Present)
		{
			_firstFailure = new MeasurementFailure(MeasurementFailureKind.BackendUnavailable, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECk() + why);
		}
	}

	private GpuRecoveryMutationResult Mutate(Action prepare, Func<GpuRecoveryMutationResult> write, Action confirm)
	{
		string json = JsonSerializer.Serialize(_state);
		prepare();
		_state.Evidence.Begin();
		if (!Save())
		{
			_state = JsonSerializer.Deserialize<State>(json);
			return Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECL());
		}
		GpuRecoveryMutationResult result;
		try
		{
			result = write();
		}
		catch
		{
			return Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECl());
		}
		if (result.Rejected)
		{
			_state = JsonSerializer.Deserialize<State>(json);
		}
		else if (result.OutcomeUnknown)
		{
			Fail(result.Evidence);
			_state.Evidence.OutcomeUnknown = true;
		}
		else if (result.Ok)
		{
			confirm();
		}
		if (!Save())
		{
			return Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECM());
		}
		return result;
	}

	internal GpuRecoveryMutationResult SetCore(int khz)
	{
		lock (_gate)
		{
			if (_memoryOnly || !TargetReady())
			{
				return Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECm());
			}
			GpuRecoveryClockResult gpuRecoveryClockResult = LeverIo.ReadCoreOffsetForRecovery(_helper);
			if (!gpuRecoveryClockResult.HasResponse || !gpuRecoveryClockResult.Ok || gpuRecoveryClockResult.PhysicalGpuCount.GetValueOrDefault() != 1 || (Math.Abs((long)gpuRecoveryClockResult.DeltaKhz) > 1000 && !_state.Evidence.OwnsOffset(gpuRecoveryClockResult.DeltaKhz)))
			{
				return Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECN());
			}
			if (khz == 0 && Math.Abs((long)gpuRecoveryClockResult.DeltaKhz) <= 1000)
			{
				return new GpuRecoveryMutationResult(HasResponse: true, Ok: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctb(), null, null, 0);
			}
			int deltaKhz = gpuRecoveryClockResult.DeltaKhz;
			GpuRecoveryMutationResult result = Mutate(delegate
			{
				_state.CoreApplied = true;
				_state.Evidence.AttemptedCoreOffsetKhz = khz;
			}, () => LeverIo.SetCoreOffsetForRecovery(_helper, khz), delegate
			{
			});
			if (result.Ok)
			{
				gpuRecoveryClockResult = LeverIo.ReadCoreOffsetForRecovery(_helper);
				if (!gpuRecoveryClockResult.HasResponse || !gpuRecoveryClockResult.Ok || gpuRecoveryClockResult.PhysicalGpuCount.GetValueOrDefault() != 1)
				{
					return Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECn());
				}
				if (Math.Abs((long)gpuRecoveryClockResult.DeltaKhz - (long)khz) > 1000)
				{
					if (khz > deltaKhz && deltaKhz > 0 && gpuRecoveryClockResult.DeltaKhz == deltaKhz && _state.Evidence.CoreOffsetKhz == deltaKhz)
					{
						return new GpuRecoveryMutationResult(HasResponse: true, Ok: false, result.Via, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECO(), null, deltaKhz);
					}
					return Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECn());
				}
				_state.Evidence.CoreOffsetKhz = gpuRecoveryClockResult.DeltaKhz;
				if (!Save())
				{
					return Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECo());
				}
			}
			return result;
		}
	}

	internal GpuRecoveryMutationResult Lock(int mhz)
	{
		lock (_gate)
		{
			if (_memoryOnly || !TargetReady() || mhz <= 0)
			{
				return Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECP());
			}
			GpuRecoveryClockResult gpuRecoveryClockResult = LeverIo.ReadCoreOffsetForRecovery(_helper);
			if (!gpuRecoveryClockResult.HasResponse || !gpuRecoveryClockResult.Ok || gpuRecoveryClockResult.PhysicalGpuCount.GetValueOrDefault() != 1 || (Math.Abs((long)gpuRecoveryClockResult.DeltaKhz) > 1000 && !_state.Evidence.OwnsOffset(gpuRecoveryClockResult.DeltaKhz)))
			{
				return Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECp());
			}
			return Mutate(delegate
			{
				_state.NvLocked = true;
			}, () => LeverIo.LockCoreClockForRecovery(_helper, mhz), delegate
			{
			});
		}
	}

	internal GpuRecoveryMutationResult Unlock()
	{
		lock (_gate)
		{
			if (_memoryOnly || !TargetReady())
			{
				return Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECQ());
			}
			if (!_state.NvLocked)
			{
				return new GpuRecoveryMutationResult(HasResponse: true, Ok: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECq(), null, null, null);
			}
			GpuRecoveryClockResult gpuRecoveryClockResult = LeverIo.ReadCoreOffsetForRecovery(_helper);
			if (!gpuRecoveryClockResult.HasResponse || !gpuRecoveryClockResult.Ok || gpuRecoveryClockResult.PhysicalGpuCount.GetValueOrDefault() != 1 || Math.Abs((long)gpuRecoveryClockResult.DeltaKhz) > 1000)
			{
				return Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECR());
			}
			return Mutate(delegate
			{
			}, () => LeverIo.UnlockCoreClockForRecovery(_helper), delegate
			{
				_state.NvLocked = false;
			});
		}
	}

	internal bool SetPowerVerified(int pcm, out string? via, out string? fail)
	{
		lock (_gate)
		{
			via = null;
			fail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECr();
			if (_memoryOnly || !TargetReady())
			{
				Unknown(fail);
				return false;
			}
			(bool Ok, int CurPcm, int MinPcm, int DefPcm, int MaxPcm) before = _helper.GpuPowerGetAsync().GetAwaiter().GetResult();
			if (!before.Ok || before.CurPcm <= 0)
			{
				Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECS());
				return false;
			}
			if (_state.PrevPowerPcm > 0 && Math.Abs((long)before.CurPcm - (long)_state.PrevPowerPcm) > 1000 && !_state.Evidence.OwnsPower(before.CurPcm))
			{
				Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECs());
				return false;
			}
			GpuRecoveryMutationResult gpuRecoveryMutationResult = Mutate(delegate
			{
				if (_state.PrevPowerPcm == 0)
				{
					_state.PrevPowerPcm = before.CurPcm;
				}
				_state.Evidence.AttemptedPowerCapPcm = pcm;
			}, () => LeverIo.RestorePowerCapForRecovery(_helper, pcm), delegate
			{
			});
			via = gpuRecoveryMutationResult.Via;
			fail = (gpuRecoveryMutationResult.Ok ? null : gpuRecoveryMutationResult.Evidence);
			if (!gpuRecoveryMutationResult.Ok)
			{
				return false;
			}
			(bool, int, int, int, int) result = _helper.GpuPowerGetAsync().GetAwaiter().GetResult();
			if (!result.Item1 || Math.Abs((long)result.Item2 - (long)pcm) > 1000)
			{
				fail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECT();
				Unknown(fail);
				return false;
			}
			_state.Evidence.PowerCapPcm = result.Item2;
			if (!Save())
			{
				fail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECt();
				Unknown(fail);
				return false;
			}
			return true;
		}
	}

	internal bool SetMemory(int khz)
	{
		lock (_gate)
		{
			if (!TargetReady())
			{
				Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECU());
				return false;
			}
			GpuRecoveryClockResult result = _helper.GpuMemClockGetForRecoveryAsync().GetAwaiter().GetResult();
			if (!result.HasResponse || !result.Ok || result.PhysicalGpuCount.GetValueOrDefault() != 1 || (Math.Abs((long)result.DeltaKhz) > 2000 && !_state.Evidence.OwnsMemory(result.DeltaKhz)))
			{
				Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECu());
				return false;
			}
			if (khz == 0 && Math.Abs((long)result.DeltaKhz) <= 2000)
			{
				return true;
			}
			if (!Mutate(delegate
			{
				_state.MemoryApplied = true;
				_state.Evidence.AttemptedMemoryOffsetKhz = khz;
			}, () => _helper.GpuMemClockSetForRecoveryAsync(khz).GetAwaiter().GetResult(), delegate
			{
			}).Ok)
			{
				return false;
			}
			result = _helper.GpuMemClockGetForRecoveryAsync().GetAwaiter().GetResult();
			if (!result.HasResponse || !result.Ok || result.PhysicalGpuCount.GetValueOrDefault() != 1 || Math.Abs((long)result.DeltaKhz - (long)khz) > 2000)
			{
				Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECV());
				return false;
			}
			_state.Evidence.MemoryOffsetKhz = result.DeltaKhz;
			if (!Save())
			{
				Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECv());
				return false;
			}
			return true;
		}
	}

	internal bool ResetMemoryAfterConsent(int expectedKhz)
	{
		lock (_gate)
		{
			if (!_memoryOnly || !TargetReady())
			{
				return false;
			}
			GpuRecoveryClockResult result = _helper.GpuMemClockGetForRecoveryAsync().GetAwaiter().GetResult();
			if (!result.HasResponse || !result.Ok || result.PhysicalGpuCount.GetValueOrDefault() != 1 || result.DeltaKhz != expectedKhz)
			{
				return false;
			}
			if (!Mutate(delegate
			{
				_state.MemoryApplied = true;
				_state.Evidence.MemoryOffsetKhz = expectedKhz;
				_state.Evidence.AttemptedMemoryOffsetKhz = 0;
			}, () => _helper.GpuMemClockSetForRecoveryAsync(0).GetAwaiter().GetResult(), delegate
			{
				_state.Evidence.MemoryOffsetKhz = 0;
			}).Ok)
			{
				return false;
			}
			return Restore();
		}
	}

	internal bool Restore()
	{
		lock (_gate)
		{
			if (_unreadable || _state.LegacyUnbound)
			{
				Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECW());
				return false;
			}
			NvidiaRecoveryLevers nvidiaRecoveryLevers = NvidiaOwnedGpuRecovery.Restore(_helper, _state.Evidence, new NvidiaRecoveryLevers(_state.CoreApplied, _state.NvLocked, _state.PrevPowerPcm, _state.MemoryApplied));
			_state.CoreApplied = nvidiaRecoveryLevers.CoreApplied;
			_state.NvLocked = nvidiaRecoveryLevers.NvLocked;
			_state.PrevPowerPcm = nvidiaRecoveryLevers.PrevPowerPcm;
			_state.MemoryApplied = nvidiaRecoveryLevers.MemoryApplied;
			if (HasLevers)
			{
				_state.Evidence.Failed(DateTime.UtcNow);
				Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECw());
			}
			else
			{
				string cardKey = _state.Evidence.CardKey;
				_state.Evidence.Settled();
				if (_active)
				{
					_state.Evidence.CardKey = cardKey;
					_state.Evidence.Vendor = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfO();
				}
			}
			if (!Save())
			{
				_state.Evidence.Begin();
				Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECX());
				return false;
			}
			return !HasLevers;
		}
	}

	internal bool TryRestorePending()
	{
		lock (_gate)
		{
			if (_active)
			{
				return false;
			}
			if (!Pending)
			{
				return true;
			}
			if (_unreadable || _state.LegacyUnbound || !_state.Evidence.Due(DateTime.UtcNow))
			{
				return false;
			}
			return Restore();
		}
	}

	internal bool TryRestorePendingWithBackup(string backupDirectory)
	{
		lock (_gate)
		{
			if (_active)
			{
				return false;
			}
			if (!Pending)
			{
				return true;
			}
			BackupEvidence(backupDirectory);
			return TryRestorePending();
		}
	}

	private byte[] BackupEvidence(string backupDirectory)
	{
		Directory.CreateDirectory(backupDirectory);
		byte[] array = File.ReadAllBytes(_path);
		string path = Path.Combine(backupDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECx());
		using (FileStream fileStream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
		{
			fileStream.Write(array);
			fileStream.Flush(flushToDisk: true);
		}
		if (!File.ReadAllBytes(path).SequenceEqual(array))
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECY());
		}
		return array;
	}

	internal bool RecoverCoreAfterConsent(string backupDirectory)
	{
		lock (_gate)
		{
			if (_active || _unreadable || _state.LegacyUnbound || !_state.CoreApplied || _state.NvLocked || _state.MemoryApplied || _state.PrevPowerPcm != 0)
			{
				return false;
			}
			if (!IdentityMatches())
			{
				return false;
			}
			GpuRecoveryClockResult gpuRecoveryClockResult = LeverIo.ReadCoreOffsetForRecovery(_helper);
			if (!gpuRecoveryClockResult.HasResponse || !gpuRecoveryClockResult.Ok || gpuRecoveryClockResult.PhysicalGpuCount.GetValueOrDefault() != 1)
			{
				return false;
			}
			byte[] second = BackupEvidence(backupDirectory);
			GpuRecoveryClockResult gpuRecoveryClockResult2 = LeverIo.ReadCoreOffsetForRecovery(_helper);
			if (!IdentityMatches() || !gpuRecoveryClockResult2.HasResponse || !gpuRecoveryClockResult2.Ok || gpuRecoveryClockResult2.PhysicalGpuCount.GetValueOrDefault() != 1 || gpuRecoveryClockResult2.DeltaKhz != gpuRecoveryClockResult.DeltaKhz || !File.ReadAllBytes(_path).SequenceEqual(second))
			{
				return false;
			}
			string json = JsonSerializer.Serialize(_state);
			_state.Evidence.CoreOffsetKhz = gpuRecoveryClockResult2.DeltaKhz;
			_state.Evidence.AttemptedCoreOffsetKhz = 0;
			_state.Evidence.Begin();
			if (!Save())
			{
				_state = JsonSerializer.Deserialize<State>(json);
				return false;
			}
			bool num = Restore();
			if (num)
			{
				_firstFailure = default(MeasurementFailure);
				End();
			}
			return num && !Pending;
		}
		bool IdentityMatches()
		{
			return _state.Evidence.Matches(GpuInfo.FreshPrimaryPciIdForRecovery(), GpuTuneService.TunedVendorNow(), GpuInfo.CurrentIdentity.Known);
		}
	}

	internal void End(bool markerCleared = true)
	{
		lock (_gate)
		{
			_active = false;
			if (markerCleared)
			{
				_state.SessionOpen = false;
			}
			Save();
		}
	}

	internal void ThrowIfUnconfirmed()
	{
		lock (_gate)
		{
			if (_firstFailure.Present)
			{
				throw new GpuTuneService.MeasurementUnavailableException(_firstFailure);
			}
		}
	}

	internal void AssertWorkloadReady()
	{
		lock (_gate)
		{
			if (!TargetReady())
			{
				Unknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECy());
			}
			ThrowIfUnconfirmed();
		}
	}

	internal void AssertActiveMemoryWorkloadReady()
	{
		lock (_gate)
		{
			if (_active && _memoryOnly)
			{
				AssertWorkloadReady();
			}
		}
	}

	private bool Save()
	{
		if (_unreadable)
		{
			return false;
		}
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(_path));
			string text = _path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU();
			using (FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.None))
			{
				byte[] bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(_state));
				fileStream.Write(bytes);
				fileStream.Flush(flushToDisk: true);
			}
			if (!MoveFileEx(text, _path, 9u))
			{
				throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECZ());
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool MoveFileEx(string source, string destination, uint flags);
}
