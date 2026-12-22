using System;
using System.IO;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

internal sealed class TlLcdSystemBackground : IDisposable
{
	private readonly FileStream _file;

	private readonly long[] _offsets;

	private readonly long[] _ends;

	private readonly int[] _lengths;

	private int _last = -1;

	private byte[]? _jpeg;

	public TlLcdSystemBackground(string path, string type)
	{
		_file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.RandomAccess);
		try
		{
			long length = _file.Length;
			if (length <= 0 || ((length > 536870912) ? true : false))
			{
				throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYr());
			}
			if (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK())
			{
				if (_file.Length > 65535)
				{
					throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYS());
				}
				_offsets = new long[1];
				_lengths = new int[1] { (int)_file.Length };
				_ends = new long[1] { 1000L };
				return;
			}
			Span<byte> buffer = stackalloc byte[6];
			_file.ReadExactly(buffer);
			int num = buffer[4] | (buffer[5] << 8);
			ReadOnlySpan<byte> magic = buffer.Slice(0, 4);
			bool flag = !(magic.SequenceEqual("ONX1"u8) || magic.SequenceEqual("PGF1"u8));
			if (!flag)
			{
				flag = ((num < 1 || num > 18000) ? true : false);
			}
			if (flag)
			{
				throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pS());
			}
			_offsets = new long[num];
			_lengths = new int[num];
			_ends = new long[num];
			long num2 = 0L;
			for (int i = 0; i < num; i++)
			{
				_file.ReadExactly(buffer);
				int num3 = buffer[0] | (buffer[1] << 8);
				uint num4 = (uint)(buffer[2] | (buffer[3] << 8) | (buffer[4] << 16) | (buffer[5] << 24));
				bool flag2 = num4 < 32 || num4 > 65535 || num4 > _file.Length - _file.Position;
				if (!flag2)
				{
					flag2 = ((num3 < 1 || num3 > 10000) ? true : false);
				}
				if (flag2)
				{
					throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pS());
				}
				num2 += num3;
				if (num2 > 600000)
				{
					throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYs());
				}
				_offsets[i] = _file.Position;
				_lengths[i] = (int)num4;
				_ends[i] = num2;
				_file.Position += num4;
			}
			if (_file.Position == _file.Length)
			{
				return;
			}
			throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pS());
		}
		catch
		{
			_file.Dispose();
			throw;
		}
	}

	public int Index(long position)
	{
		long num = Math.Max(0L, position) % _ends[^1];
		int num2 = Array.BinarySearch(_ends, num + 1);
		if (num2 >= 0)
		{
			return num2;
		}
		return ~num2;
	}

	public byte[] Read(long position)
	{
		int num = Index(position);
		if (_last == num && _jpeg != null)
		{
			return _jpeg;
		}
		byte[] array = new byte[_lengths[num]];
		_file.Position = _offsets[num];
		_file.ReadExactly(array);
		if (!TlLcdProtocol.ValidateJpeg(array, out var reason))
		{
			throw new InvalidDataException(reason);
		}
		_last = num;
		return _jpeg = array;
	}

	public void Dispose()
	{
		_file.Dispose();
	}
}
