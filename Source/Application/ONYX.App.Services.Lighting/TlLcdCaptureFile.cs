using System;
using System.IO;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class TlLcdCaptureFile : IDisposable
{
	private readonly string _directory;

	public string Path { get; }

	private TlLcdCaptureFile(string directory, string path)
	{
		_directory = directory;
		Path = path;
	}

	internal static TlLcdCaptureFile Create(string extension)
	{
		if (!(extension == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uy()) && !(extension == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV()))
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eya());
		}
		string text = System.IO.Path.Combine(System.IO.Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyB(), Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()));
		Directory.CreateDirectory(text);
		return new TlLcdCaptureFile(text, System.IO.Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrY() + extension));
	}

	public void Dispose()
	{
		try
		{
			File.Delete(Path);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
		}
		try
		{
			Directory.Delete(_directory);
		}
		catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
		}
	}
}
