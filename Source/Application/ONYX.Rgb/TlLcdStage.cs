using System;
using System.IO;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

internal sealed class TlLcdStage : ITlLcdResource, IDisposable
{
	public int Staged;

	public int Seq;

	public long At;

	private FileStream? _writer;

	private bool _ownsFile = true;

	public string Path { get; }

	public int Size { get; }

	public string Type { get; }

	public string Token { get; } = Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co());


	public long DiskBytes => _ownsFile ? Size : 0;

	public long MemoryBytes => (_writer != null) ? 4096 : 0;

	public TlLcdStage(string path, int size, string type, long now)
	{
		Path = path;
		Size = size;
		Type = type;
		At = now;
		_writer = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.SequentialScan);
	}

	public void Append(byte[] data, long now)
	{
		_writer.Write(data);
		Staged += data.Length;
		Seq++;
		At = now;
	}

	public FileStream OpenRead()
	{
		_writer?.Dispose();
		_writer = null;
		return new FileStream(Path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.RandomAccess);
	}

	public void Transfer()
	{
		_ownsFile = false;
	}

	public void Dispose()
	{
		_writer?.Dispose();
		_writer = null;
		if (_ownsFile)
		{
			try
			{
				File.Delete(Path);
			}
			catch (IOException)
			{
			}
		}
		_ownsFile = false;
	}
}
