using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ONYX.Rgb;

internal sealed class TlLcdMedia : ITlLcdResource, IDisposable
{
	private readonly byte[]? _image;

	private readonly long[]? _offsets;

	private readonly int[]? _lengths;

	private FileStream? _file;

	private readonly string? _path;

	private readonly long _storedBytes;

	public string Kind { get; }

	public int[] Delays { get; }

	public int FrameCount => Delays.Length;

	public long DurationMs => ((IEnumerable<int>)Delays).Sum((Func<int, long>)((int d) => d));

	public byte[]? Clear { get; }

	public long DiskBytes
	{
		get
		{
			if (_file != null)
			{
				return _storedBytes;
			}
			return 0L;
		}
	}

	public long MemoryBytes => (_image?.LongLength ?? 0) + (Clear?.LongLength ?? 0) + (long)Delays.Length * 4L + (_offsets?.LongLength ?? 0) * 8 + (_lengths?.LongLength ?? 0) * 4 + ((_file != null) ? 4096 : 0);

	public TlLcdMedia(byte[] image, string kind, byte[]? clear = null)
	{
		_image = (byte[])image.Clone();
		Kind = kind;
		Clear = ((clear == null) ? null : ((byte[])clear.Clone()));
		Delays = new int[1] { 1000 };
	}

	public TlLcdMedia(FileStream file, string path, string kind, long[] offsets, int[] lengths, int[] delays)
	{
		_file = file;
		_path = path;
		_storedBytes = file.Length;
		Kind = kind;
		_offsets = offsets;
		_lengths = lengths;
		Delays = delays;
	}

	public byte[] Frame(int index)
	{
		if (index < 0 || index >= FrameCount)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		if (_image != null)
		{
			return _image;
		}
		byte[] array = new byte[_lengths[index]];
		FileStream? fileStream = _file ?? throw new ObjectDisposedException("TlLcdMedia");
		fileStream.Position = _offsets[index];
		fileStream.ReadExactly(array);
		if (!TlLcdProtocol.ValidateJpeg(array, out string reason))
		{
			throw new InvalidDataException(reason);
		}
		return array;
	}

	public void Dispose()
	{
		_file?.Dispose();
		_file = null;
		if (_path != null)
		{
			try
			{
				File.Delete(_path);
			}
			catch (IOException)
			{
			}
		}
	}
}
