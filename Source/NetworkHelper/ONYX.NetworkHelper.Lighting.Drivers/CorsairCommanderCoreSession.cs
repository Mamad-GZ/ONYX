using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class CorsairCommanderCoreSession
{
	internal const int MonitorMs = 1000;

	internal const int MaxSampleAgeMs = 5000;

	internal const int OperationMs = 5000;

	private readonly ICorsairCoreJournal _journal;

	private readonly string _key;

	private readonly string _id;

	private readonly CorsairCommanderCorePolicy _policy;

	private readonly IRgbClock _clock;

	private readonly Func<byte[], string, byte[]> _raw;

	private readonly Func<bool, bool> _allowed;

	private readonly Action<int> _wait;

	private CorsairCoreReceipt? _receipt;

	private CorsairCoreSample? _reference;

	private long _sampleAt = long.MinValue;

	private long _deadline = long.MaxValue;

	private long _lastSampleLogAt = long.MinValue;

	private bool _uncertain;

	private bool _endpointOwned;

	internal bool Ready { get; private set; }

	internal bool Pending => _receipt?.Pending ?? false;

	internal string State
	{
		get
		{
			if (!Pending)
			{
				return "hardware";
			}
			if (!_uncertain && Ready)
			{
				return "owned";
			}
			return "restore_pending";
		}
	}

	internal CorsairCommanderCoreSession(string key, string id, ICorsairCoreJournal journal, CorsairCoreReceipt? receipt, CorsairCommanderCorePolicy policy, IRgbClock clock, Func<byte[], string, byte[]> raw, Func<bool, bool> allowed, Action<int> wait)
	{
		_key = key;
		_id = id;
		_journal = journal;
		_receipt = receipt;
		_policy = policy;
		_clock = clock;
		_raw = raw;
		_allowed = allowed;
		_wait = wait;
	}

	internal void BeginOperation()
	{
		_deadline = _clock.NowMs + 5000;
	}

	internal void EndOperation()
	{
		_deadline = long.MaxValue;
	}

	internal void Invalidate()
	{
		Ready = false;
	}

	internal byte[] Exchange(byte[] packet, string stage)
	{
		if (_uncertain)
		{
			throw new IOException("commander_core_protocol_uncertain");
		}
		if (!_allowed(arg: false))
		{
			_uncertain = true;
			throw new IOException("commander_core_owner_changed");
		}
		if (_clock.NowMs > _deadline)
		{
			throw new InvalidOperationException("commander_core_operation_deadline");
		}
		byte[] result;
		try
		{
			result = _raw(packet, stage);
		}
		catch
		{
			_uncertain = true;
			throw;
		}
		if (packet[2] == 13)
		{
			_endpointOwned = true;
		}
		else if (packet[2] == 5)
		{
			_endpointOwned = false;
		}
		if (_clock.NowMs > _deadline)
		{
			throw new InvalidOperationException("commander_core_operation_deadline");
		}
		return result;
	}

	private void Save(CorsairCoreReceipt receipt)
	{
		_journal.Save(_key, receipt);
		_receipt = receipt;
	}

	private byte[] Read(byte endpoint, byte type, int length)
	{
		Exchange(CorsairCommanderCoreProtocol.Open(endpoint), "session_read_open");
		byte[] array = Exchange(CorsairCommanderCoreProtocol.ReadLeds(), "session_read");
		Exchange(CorsairCommanderCoreProtocol.CloseEndpoint(), "session_read_close");
		if (array.Length < length + 2 || array[0] != type || array[1] != 0)
		{
			throw new InvalidOperationException("commander_core_read_shape_" + endpoint.ToString("X2"));
		}
		return array.AsSpan(2, length).ToArray();
	}

	private byte[] ReadTopology()
	{
		byte[] array = Read(30, 13, 15);
		if (!CorsairCommanderCoreProtocol.ValidOriginalTopology(array))
		{
			throw new InvalidOperationException("commander_core_topology_shape");
		}
		return array;
	}

	private void WriteTopology(byte[] topology)
	{
		Exchange(CorsairCommanderCoreProtocol.Mode(software: true), "session_topology_wake");
		Exchange(CorsairCommanderCoreProtocol.Open(30), "session_topology_open");
		Exchange(CorsairCommanderCoreProtocol.Topology(topology), "session_topology_write");
		Exchange(CorsairCommanderCoreProtocol.CloseEndpoint(), "session_topology_close");
		Exchange(CorsairCommanderCoreProtocol.Mode(software: true), "session_topology_rewake");
	}

	internal static void CheckCooling(CorsairCoreSample sample, CorsairCoreSample? reference)
	{
		int pump = sample.Pump;
		bool flag = ((pump < 500 || pump > 10000) ? true : false);
		bool flag2 = flag;
		if (!flag2)
		{
			int fan = sample.Fan1;
			bool flag3 = ((fan < 150 || fan > 10000) ? true : false);
			flag2 = flag3;
		}
		bool flag4 = flag2;
		if (!flag4)
		{
			int fan = sample.Fan2;
			bool flag3 = ((fan < 150 || fan > 10000) ? true : false);
			flag4 = flag3;
		}
		bool flag5 = flag4;
		if (!flag5)
		{
			double coolant = sample.Coolant;
			bool flag3 = ((coolant < 5.0 || coolant > 45.0) ? true : false);
			flag5 = flag3;
		}
		if (flag5 || ((object)reference != null && ((double)sample.Pump < (double)reference.Pump * 0.75 || (double)sample.Fan1 < (double)reference.Fan1 * 0.65 || (double)sample.Fan2 < (double)reference.Fan2 * 0.65 || sample.Coolant - reference.Coolant > 2.0)))
		{
			throw new InvalidOperationException("commander_core_cooling_guard");
		}
	}

	private CorsairCoreSample Sample()
	{
		byte[] array = Read(26, 9, 8);
		byte[] array2 = Read(23, 6, 15);
		byte[] array3 = Read(33, 16, 7);
		bool flag = array[0] != 7 || array.Skip(1).Any((byte x) =>
		{
			bool flag3 = ((x == 1 || x == 7) ? true : false);
			return !flag3;
		}) || array[1] != 7 || array[2] != 7 || array[3] != 7 || array2[0] != 7;
		if (!flag)
		{
			byte b = array3[0];
			bool flag2 = ((b < 1 || b > 2) ? true : false);
			flag = flag2;
		}
		if (flag || array3[1] != 0)
		{
			throw new InvalidOperationException("commander_core_sensor_missing");
		}
		CorsairCoreSample corsairCoreSample = new CorsairCoreSample(BitConverter.ToUInt16(array2, 1), BitConverter.ToUInt16(array2, 3), BitConverter.ToUInt16(array2, 5), (double)(int)BitConverter.ToUInt16(array3, 2) / 10.0);
		CheckCooling(corsairCoreSample, _reference);
		_sampleAt = _clock.NowMs;
		if (_lastSampleLogAt == long.MinValue || _clock.NowMs - _lastSampleLogAt >= 30000)
		{
			_lastSampleLogAt = _clock.NowMs;
			RgbLog.Info("commander_core cooling id=" + _id + " pump=" + corsairCoreSample.Pump + " fan1=" + corsairCoreSample.Fan1 + " fan2=" + corsairCoreSample.Fan2 + " coolant_tenths=" + (int)Math.Round(corsairCoreSample.Coolant * 10.0) + " reference=first_software_sample cooling_writes=0");
		}
		return corsairCoreSample;
	}

	internal bool EnsureReady()
	{
		if (Ready)
		{
			return true;
		}
		if (!_allowed(arg: true))
		{
			throw new InvalidOperationException("commander_core_owner_unknown");
		}
		if (Pending)
		{
			if (!Restore())
			{
				throw new InvalidOperationException("commander_core_restore_pending");
			}
			return false;
		}
		BeginOperation();
		using Process process = Process.GetCurrentProcess();
		Save(new CorsairCoreReceipt(1, _key, "2.11.221", Guid.NewGuid().ToString("N"), process.Id, process.StartTime.ToUniversalTime().Ticks, null, ModePending: true, TopologyPending: false));
		Exchange(CorsairCommanderCoreProtocol.Mode(software: true), "session_wake");
		for (int i = 0; i < 3; i++)
		{
			CorsairCoreSample reference = Sample();
			if ((object)_reference == null)
			{
				_reference = reference;
			}
			if (i < 2)
			{
				_wait(400);
			}
		}
		byte[] array = ReadTopology();
		if (!array.SequenceEqual(ReadTopology()))
		{
			throw new InvalidOperationException("commander_core_snapshot_unstable");
		}
		Save(_receipt with
		{
			Original = array
		});
		_policy.AuthorizeOriginal(array);
		Save(_receipt with
		{
			TopologyPending = true
		});
		WriteTopology(CorsairCommanderCoreProtocol.Topology().AsSpan(10, 15).ToArray());
		if (!ReadTopology().SequenceEqual(CorsairCommanderCoreProtocol.Topology().AsSpan(10, 15).ToArray()))
		{
			throw new InvalidOperationException("commander_core_test_readback");
		}
		Ready = true;
		return true;
	}

	internal void Monitor()
	{
		if (_sampleAt == long.MinValue || _clock.NowMs - _sampleAt > 5000)
		{
			throw new InvalidOperationException("commander_core_cooling_sample_stale");
		}
		if (_clock.NowMs - _sampleAt >= 1000)
		{
			byte[] array = Exchange(CorsairCommanderCoreProtocol.ReadMode(), "session_mode_check");
			if (array.Length < 1 || array[0] != 2)
			{
				throw new InvalidOperationException("commander_core_software_mode_lost");
			}
			Sample();
		}
	}

	internal bool Restore()
	{
		if (!Pending)
		{
			Ready = false;
			return true;
		}
		if (_uncertain || !_allowed(arg: true))
		{
			return false;
		}
		BeginOperation();
		bool flag = false;
		bool flag2 = false;
		try
		{
			byte[] array = Exchange(CorsairCommanderCoreProtocol.Firmware(), "restore_firmware");
			if (array.Length < 3 || !array.AsSpan(0, 3).SequenceEqual(new byte[3] { 2, 11, 221 }))
			{
				throw new InvalidOperationException("commander_core_restore_firmware_changed");
			}
			Exchange(CorsairCommanderCoreProtocol.Mode(software: true), "restore_wake");
			flag = true;
			if (_receipt.TopologyPending)
			{
				byte[] original = _receipt.Original;
				byte[] first = ReadTopology();
				if (!first.SequenceEqual(ReadTopology()))
				{
					throw new InvalidOperationException("commander_core_restore_unstable");
				}
				byte[] second = CorsairCommanderCoreProtocol.Topology().AsSpan(10, 15).ToArray();
				if (!first.SequenceEqual(original) && !first.SequenceEqual(second))
				{
					throw new InvalidOperationException("commander_core_configuration_changed_by_other_owner");
				}
				_policy.AuthorizeOriginal(original);
				if (!first.SequenceEqual(original))
				{
					WriteTopology(original);
				}
				if (!ReadTopology().SequenceEqual(original) || !ReadTopology().SequenceEqual(original))
				{
					throw new InvalidOperationException("commander_core_restore_readback");
				}
			}
			flag2 = true;
			Exchange(CorsairCommanderCoreProtocol.Mode(software: false), "restore_hardware_mode");
			byte[] array2 = Exchange(CorsairCommanderCoreProtocol.ReadMode(), "restore_mode_readback");
			if (array2.Length < 1 || array2[0] != 1)
			{
				throw new InvalidOperationException("commander_core_restore_mode");
			}
			bool topologyPending = _receipt.TopologyPending;
			Save(_receipt with
			{
				ModePending = false,
				TopologyPending = false
			});
			Ready = false;
			_reference = null;
			_sampleAt = long.MinValue;
			RgbLog.Info("commander_core restored id=" + _id + " topology_readback=" + topologyPending + " hardware_mode=1 cooling_writes=0 previous_pixels_readback=false");
			return true;
		}
		catch (Exception ex)
		{
			if (flag && !flag2 && !_uncertain && !_endpointOwned && _allowed(arg: true) && _clock.NowMs <= _deadline)
			{
				try
				{
					Exchange(CorsairCommanderCoreProtocol.Mode(software: false), "restore_pending_hardware_mode");
					byte[] array3 = Exchange(CorsairCommanderCoreProtocol.ReadMode(), "restore_pending_mode_readback");
					RgbLog.Info("commander_core pending mode exit id=" + _id + " hardware_mode_verified=" + (array3.Length != 0 && array3[0] == 1) + " topology_written=false journal=retained");
				}
				catch
				{
				}
			}
			RgbLog.Once("commander-core:restore-pending:" + _id + ":" + ex.Message, "commander_core restore pending id=" + _id + " reason=" + ex.Message + " journal=retained");
			return false;
		}
		finally
		{
			EndOperation();
		}
	}
}
