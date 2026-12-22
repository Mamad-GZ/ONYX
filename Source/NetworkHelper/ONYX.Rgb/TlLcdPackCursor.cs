using System;
using System.Diagnostics;
using System.IO;

namespace ONYX.Rgb;

internal sealed class TlLcdPackCursor : ITlLcdResource, IDisposable
{
	public long LastStep;

	private FileStream? _reader;

	private readonly byte[] _buffer = new byte[65535];

	private long[]? _offsets;

	private int[]? _lengths;

	private int[]? _delays;

	private int _at;

	private long _duration;

	private bool _transferred;

	public TlLcdStage Stage { get; }

	public long Generation { get; }

	public long Job { get; }

	public bool Prepare { get; }

	public int Brightness { get; }

	public int Rotation { get; }

	public long DiskBytes => 0L;

	public long MemoryBytes => _buffer.Length + (_offsets?.LongLength ?? 0) * 8 + (_lengths?.LongLength ?? 0) * 4 + (_delays?.LongLength ?? 0) * 4;

	public TlLcdPackCursor(TlLcdStage stage, long generation, long job, bool prepare, int brightness, int rotation)
	{
		Stage = stage;
		Generation = generation;
		Job = job;
		Prepare = prepare;
		Brightness = brightness;
		Rotation = rotation;
	}

	public bool Step(Func<bool> cancelled, out TlLcdMedia? media, out string? error)
	{
		media = null;
		error = null;
		try
		{
			if (cancelled())
			{
				error = "cancelled";
				return true;
			}
			if (_reader == null)
			{
				_reader = Stage.OpenRead();
				if (_reader.Length != Stage.Size)
				{
					error = "bad_size";
					return true;
				}
				if (Stage.Type == "jpg")
				{
					_reader.ReadExactly(_buffer.AsSpan(0, Stage.Size));
					if (!TlLcdProtocol.ValidateJpeg(_buffer.AsSpan(0, Stage.Size), out error))
					{
						return true;
					}
					media = Finish(new long[1], new int[1] { Stage.Size }, new int[1] { 1000 });
					error = null;
					return true;
				}
				_reader.ReadExactly(_buffer.AsSpan(0, 6));
				int num = _buffer[4] | (_buffer[5] << 8);
				ReadOnlySpan<byte> magic = _buffer.AsSpan(0, 4);
				bool flag = !(magic.SequenceEqual("ONX1"u8) || magic.SequenceEqual("PGF1"u8));
				if (!flag)
				{
					bool flag2 = ((num < 1 || num > 18000) ? true : false);
					flag = flag2;
				}
				if (flag)
				{
					error = "bad_pack";
					return true;
				}
				_offsets = new long[num];
				_lengths = new int[num];
				_delays = new int[num];
			}
			long num2 = Stopwatch.GetTimestamp() + Stopwatch.Frequency / 20;
			int num3 = 0;
			while (_at < _offsets.Length && num3 < 32)
			{
				if (cancelled())
				{
					error = "cancelled";
					return true;
				}
				_reader.ReadExactly(_buffer.AsSpan(0, 6));
				int num4 = Math.Clamp(_buffer[0] | (_buffer[1] << 8), 1, 10000);
				uint num5 = (uint)(_buffer[2] | (_buffer[3] << 8) | (_buffer[4] << 16) | (_buffer[5] << 24));
				bool flag = ((num5 < 32 || num5 > 65535) ? true : false);
				if (flag || num5 > _reader.Length - _reader.Position)
				{
					error = "bad_pack";
					return true;
				}
				_offsets[_at] = _reader.Position;
				_lengths[_at] = (int)num5;
				_delays[_at] = num4;
				_duration += num4;
				if (_duration > 600000)
				{
					error = "duration_limit";
					return true;
				}
				_reader.ReadExactly(_buffer.AsSpan(0, (int)num5));
				if (!TlLcdProtocol.ValidateJpeg(_buffer.AsSpan(0, (int)num5), out error))
				{
					return true;
				}
				error = null;
				_at++;
				if (Stopwatch.GetTimestamp() >= num2)
				{
					break;
				}
				num3++;
			}
			if (_at < _offsets.Length)
			{
				return false;
			}
			if (_reader.Position != _reader.Length)
			{
				error = "bad_pack";
				return true;
			}
			media = Finish(_offsets, _lengths, _delays);
			error = null;
			return true;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException) ? true : false)
		{
			error = "bad_pack";
			return true;
		}
	}

	private TlLcdMedia Finish(long[] offsets, int[] lengths, int[] delays)
	{
		_transferred = true;
		Stage.Transfer();
		return new TlLcdMedia(_reader, Stage.Path, Stage.Type, offsets, lengths, delays);
	}

	public void Dispose()
	{
		if (!_transferred)
		{
			_reader?.Dispose();
		}
		_reader = null;
	}
}
