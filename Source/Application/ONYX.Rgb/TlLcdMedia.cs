using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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

	public long MemoryBytes
	{
		get
		{
			byte[]? image = _image;
			long num = ((image != null) ? image.LongLength : 0);
			byte[]? clear = Clear;
			long num2 = num + ((clear != null) ? clear.LongLength : 0) + (long)Delays.Length * 4L;
			long[]? offsets = _offsets;
			long num3 = num2 + ((offsets != null) ? offsets.LongLength : 0) * 8;
			int[]? lengths = _lengths;
			return num3 + ((lengths != null) ? lengths.LongLength : 0) * 4 + ((_file != null) ? 4096 : 0);
		}
	}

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
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Iw());
		}
		if (_image != null)
		{
			return _image;
		}
		byte[] array = new byte[_lengths[index]];
		FileStream? obj = _file ?? throw new ObjectDisposedException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUm());
		obj.Position = _offsets[index];
		obj.ReadExactly(array);
		if (!TlLcdProtocol.ValidateJpeg(array, out var reason))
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
