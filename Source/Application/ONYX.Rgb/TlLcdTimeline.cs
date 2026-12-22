using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class TlLcdTimeline
{
	private readonly long[] _ends;

	private long _epoch;

	private double _anchor;

	public double Speed { get; private set; }

	public bool Loop { get; private set; }

	public bool Paused { get; private set; }

	public long DurationMs => _ends[^1];

	public int FrameCount => _ends.Length;

	public TlLcdTimeline(IReadOnlyList<int> delays, long epoch, double speed = 1.0, bool loop = true)
	{
		int count = delays.Count;
		if (count < 1 || count > 18000 || false || !ValidSpeed(speed))
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qm());
		}
		_ends = new long[delays.Count];
		long num = 0L;
		for (int i = 0; i < delays.Count; i++)
		{
			count = delays[i];
			if (count < 1 || count > 10000)
			{
				throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qm());
			}
			num = (_ends[i] = num + delays[i]);
		}
		_epoch = epoch;
		Speed = speed;
		Loop = loop;
	}

	public static bool ValidSpeed(double speed)
	{
		if (double.IsFinite(speed))
		{
			if (speed >= 0.25)
			{
				return speed <= 4.0;
			}
			return false;
		}
		return false;
	}

	private double Raw(long now)
	{
		return _anchor + (Paused ? 0.0 : ((double)Math.Max(0L, now - _epoch) * Speed));
	}

	public long PositionMs(long now)
	{
		double num = Raw(now);
		if (!Loop)
		{
			return (long)Math.Min(DurationMs, num);
		}
		return (long)(num % (double)DurationMs);
	}

	public bool Ended(long now)
	{
		if (!Loop)
		{
			return Raw(now) >= (double)DurationMs;
		}
		return false;
	}

	public int FrameAt(long now)
	{
		long num = Math.Min(DurationMs - 1, PositionMs(now));
		int num2 = Array.BinarySearch(_ends, num + 1);
		if (num2 < 0)
		{
			return ~num2;
		}
		return num2;
	}

	public long NextDue(long now)
	{
		if (now < _epoch && !Paused)
		{
			return _epoch;
		}
		if (Paused || Ended(now))
		{
			return now + 1000;
		}
		long num = PositionMs(now);
		return now + Math.Clamp((long)Math.Ceiling((double)(_ends[FrameAt(now)] - num) / Speed), 1L, 1000L);
	}

	public string State(long now)
	{
		if (!Paused)
		{
			if (!Ended(now))
			{
				if (now >= _epoch)
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pp();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qe();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QN();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qn();
	}

	private void Anchor(long now)
	{
		_anchor = PositionMs(now);
		_epoch = now;
	}

	public void Pause(long now)
	{
		Anchor(now);
		Paused = true;
	}

	public void Resume(long now)
	{
		Anchor(now);
		Paused = false;
	}

	public void Restart(long now)
	{
		_anchor = 0.0;
		_epoch = now;
		Paused = false;
	}

	public void Seek(long position, long now)
	{
		_anchor = Math.Clamp(position, 0L, DurationMs - 1);
		_epoch = now;
	}

	public void SetSpeed(double speed, long now)
	{
		if (!ValidSpeed(speed))
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.px());
		}
		Anchor(now);
		Speed = speed;
	}

	public void SetLoop(bool loop, long now)
	{
		Anchor(now);
		Loop = loop;
	}
}
