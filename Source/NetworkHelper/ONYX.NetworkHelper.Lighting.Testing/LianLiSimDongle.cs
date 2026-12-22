using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Transports;

namespace ONYX.NetworkHelper.Lighting.Testing;

internal sealed class LianLiSimDongle : ILianLiDongleSource
{
	public sealed class Group
	{
		public byte[] Mac = new byte[6];

		public byte Rx;

		public byte Type;

		public byte FanRaw;

		public byte FanType;

		public byte[] Effect = new byte[4];

		public byte[]? PendingEffect;

		public int EchoAfter;

		public int Uploads;

		public byte[]? LastRaw;

		public int LastFrames;

		public int LastInterval;

		public int LastCompressed;

		public int AcceptedIntervalHundredths;

		public int IgnoredSameEffect;

		public bool Reject;
	}

	private sealed class Pipe : IUsbPipe, IDisposable
	{
		private readonly LianLiSimDongle _d;

		private readonly bool _tx;

		private readonly Queue<byte[]> _in = new Queue<byte[]>();

		private readonly byte[][] _chunks = new byte[4][];

		private bool _disposed;

		private bool _connected;

		public Pipe(LianLiSimDongle d, bool tx)
		{
			_d = d;
			_tx = tx;
		}

		public bool Write(byte[] f)
		{
			_d.BeforeWrite?.Invoke();
			if (_d._heartbeatFailed)
			{
				_d.WritesAfterHeartbeatFailure++;
			}
			if (_disposed)
			{
				_d.WritesAfterDispose++;
				return false;
			}
			if (f.Length != 64)
			{
				return false;
			}
			if (_tx && _connected && f.AsSpan().SequenceEqual(LianLiProtocol.VideoStart()))
			{
				_d.BeforeVideoWrite?.Invoke();
				if (_d.FailVideoWrite)
				{
					return false;
				}
				_d.VideoStarts.Add((byte[])f.Clone());
				return true;
			}
			if (_tx && _d.VideoStarts.Count > 0 && f[0] == 16 && f[2] == _d.Channel && f[3] == byte.MaxValue && f.Skip(4).All((byte b) => b == 0))
			{
				_d.BeforeVideoWrite?.Invoke();
				if (_d.FailVideoWrite)
				{
					return false;
				}
				_d.VideoFrames.Add((byte[])f.Clone());
				return true;
			}
			if (_tx && f[0] == 17)
			{
				_d.TxControl.Add((byte[])f.Clone());
				if (!_d.Mute && f[1] == _d.Channel)
				{
					_connected = true;
					byte[] array = new byte[64];
					array[0] = 17;
					Array.Copy(_d.Master, 0, array, 1, 6);
					array[10] = 5;
					array[11] = 0;
					array[12] = 16;
					_in.Enqueue(array);
				}
				return true;
			}
			if (!_tx && f[0] == 16)
			{
				_d.RxControl.Add((byte[])f.Clone());
				byte[] array2 = new byte[512];
				array2[0] = 16;
				array2[1] = (byte)_d.Groups.Count;
				for (int num = 0; num < _d.Groups.Count; num++)
				{
					Group obj = _d.Groups[num];
					if (obj.PendingEffect != null && --obj.EchoAfter <= 0)
					{
						obj.Effect = obj.PendingEffect;
						obj.PendingEffect = null;
					}
					int num2 = 4 + num * 42;
					Array.Copy(obj.Mac, 0, array2, num2, 6);
					Array.Copy(_d.Master, 0, array2, num2 + 6, 6);
					array2[num2 + 12] = _d.Channel;
					array2[num2 + 13] = obj.Rx;
					array2[num2 + 18] = obj.Type;
					array2[num2 + 19] = obj.FanRaw;
					Array.Copy(obj.Effect, 0, array2, num2 + 20, 4);
					for (int num3 = 0; num3 < 3; num3++)
					{
						array2[num2 + 24 + num3] = (byte)((num3 < obj.FanRaw % 10) ? obj.FanType : 0);
					}
					array2[num2 + 41] = 28;
				}
				for (int num4 = 0; num4 < array2.Length; num4 += 64)
				{
					_in.Enqueue(array2.AsSpan(num4, 64).ToArray());
				}
				return true;
			}
			if (_tx && f[0] == 16 && f[1] < 4)
			{
				_chunks[f[1]] = f.AsSpan(4, 60).ToArray();
				if (f[1] == 3 && _chunks.All((byte[] c) => c != null))
				{
					byte[] array3 = new byte[240];
					for (int num5 = 0; num5 < 4; num5++)
					{
						Array.Copy(_chunks[num5], 0, array3, num5 * 60, 60);
					}
					Array.Clear(_chunks);
					_d.OnEnvelope(array3);
				}
				return true;
			}
			return false;
		}

		public int Read(byte[] buffer, int timeoutMs)
		{
			if (_in.Count == 0)
			{
				return 0;
			}
			byte[] array = _in.Dequeue();
			int num = Math.Min(array.Length, buffer.Length);
			Array.Copy(array, buffer, num);
			return num;
		}

		public void Dispose()
		{
			if (!_disposed)
			{
				_disposed = true;
				_d.Disposed++;
			}
		}
	}

	public readonly byte[] Master = new byte[6] { 162, 194, 22, 114, 171, 60 };

	public byte Channel = 8;

	public bool Absent;

	public bool Busy;

	public bool Mute;

	public int RejectAbove = int.MaxValue;

	public int EchoDelayPolls;

	public bool DeduplicateEffect;

	public bool FailHeartbeat;

	public int HeartbeatFailures;

	public int WritesAfterHeartbeatFailure;

	private bool _heartbeatFailed;

	public readonly List<Group> Groups = new List<Group>();

	public readonly List<byte[]> Envelopes = new List<byte[]>();

	public readonly List<byte[]> TxControl = new List<byte[]>();

	public readonly List<byte[]> RxControl = new List<byte[]>();

	public readonly List<byte[]> VideoStarts = new List<byte[]>();

	public readonly List<byte[]> VideoFrames = new List<byte[]>();

	public bool FailVideoWrite;

	internal Action? BeforeVideoWrite;

	public int Opens;

	public int Disposed;

	public int OpenAttempts;

	public int PresenceChecks;

	public int WritesAfterDispose;

	internal Action? BeforeWrite;

	private readonly Dictionary<string, List<byte[]>> _pending = new Dictionary<string, List<byte[]>>(StringComparer.Ordinal);

	public bool IsPresent()
	{
		PresenceChecks++;
		return !Absent;
	}

	public Group Add(byte mac0, byte fans, byte fanType, byte rx, bool right = false)
	{
		Group obj = new Group();
		obj.Mac = new byte[6] { mac0, 104, 127, 114, 171, 60 };
		obj.Rx = rx;
		obj.Type = 0;
		obj.FanRaw = (byte)(fans + (right ? 10 : 0));
		obj.FanType = fanType;
		Group obj2 = obj;
		obj2.Effect = new byte[4] { 2, 79, 198, mac0 };
		Groups.Add(obj2);
		return obj2;
	}

	public bool TryOpen(out IUsbPipe? tx, out IUsbPipe? rx, out string why)
	{
		OpenAttempts++;
		tx = (rx = null);
		if (Absent)
		{
			why = "none";
			return false;
		}
		if (Busy)
		{
			why = "tx open 5";
			return false;
		}
		Opens++;
		tx = new Pipe(this, tx: true);
		rx = new Pipe(this, tx: false);
		why = "";
		return true;
	}

	private void OnEnvelope(byte[] env)
	{
		Envelopes.Add(env);
		if (env[1] == 20 && FailHeartbeat)
		{
			HeartbeatFailures++;
			_heartbeatFailed = true;
			throw new IOException("simulated heartbeat transport failure");
		}
		if (env[1] != 32)
		{
			return;
		}
		string mac = Convert.ToHexString(env, 2, 6);
		Group obj = Groups.FirstOrDefault((Group x) => Convert.ToHexString(x.Mac) == mac);
		if (obj == null)
		{
			return;
		}
		string key = mac + Convert.ToHexString(env, 14, 4);
		if (env[18] == 0)
		{
			_pending[key] = new List<byte[]> { env };
		}
		else
		{
			if (!_pending.TryGetValue(key, out List<byte[]> value))
			{
				return;
			}
			value.Add(env);
			byte b = env[19];
			if (Enumerable.Count(value, (byte[] p) => p[18] != 0) != b - 1)
			{
				return;
			}
			byte[] array = value[0];
			int num = (array[20] << 24) | (array[21] << 16) | (array[22] << 8) | array[23];
			byte[] array2 = new byte[num];
			foreach (byte[] item in value.Where((byte[] p) => p[18] != 0))
			{
				int num2 = (item[18] - 1) * 220;
				Array.Copy(item, 20, array2, num2, Math.Min(220, num - num2));
			}
			_pending.Remove(key);
			obj.Uploads++;
			obj.LastRaw = Tinyuz.Decompress(array2, 1048576);
			obj.LastFrames = (array[25] << 8) | array[26];
			obj.LastInterval = (array[32] << 8) | array[33];
			obj.LastCompressed = num;
			if (num > RejectAbove || obj.Reject)
			{
				return;
			}
			if (DeduplicateEffect && obj.Effect.AsSpan().SequenceEqual(array.AsSpan(14, 4)))
			{
				obj.IgnoredSameEffect++;
				return;
			}
			obj.AcceptedIntervalHundredths = obj.LastInterval * 100 + array[34];
			if (EchoDelayPolls > 0)
			{
				obj.PendingEffect = array.AsSpan(14, 4).ToArray();
				obj.EchoAfter = EchoDelayPolls;
			}
			else
			{
				obj.Effect = array.AsSpan(14, 4).ToArray();
			}
		}
	}
}
