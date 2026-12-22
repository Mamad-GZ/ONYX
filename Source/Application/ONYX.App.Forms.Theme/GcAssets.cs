using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms.Theme;

internal static class GcAssets
{
	private static readonly object _gate = new object();

	private static bool _loaded;

	private static Image? _brandMark;

	private static Image? _brandLogoWhite;

	public static Image? BrandMark
	{
		get
		{
			EnsureLoaded();
			return _brandMark;
		}
	}

	public static Image? BrandLogoWhite
	{
		get
		{
			EnsureLoaded();
			return _brandLogoWhite;
		}
	}

	private static void EnsureLoaded()
	{
		if (_loaded)
		{
			return;
		}
		lock (_gate)
		{
			if (!_loaded)
			{
				try
				{
					_brandMark = LoadByHint(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePd()) ?? LoadByHint(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePE());
				}
				catch
				{
					_brandMark = null;
				}
				try
				{
					_brandLogoWhite = LoadByHint(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePe());
				}
				catch
				{
					_brandLogoWhite = null;
				}
				_loaded = true;
			}
		}
	}

	private static Image? LoadByHint(string hint)
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string[] manifestResourceNames = executingAssembly.GetManifestResourceNames();
		foreach (string text in manifestResourceNames)
		{
			if (text.IndexOf(hint, StringComparison.OrdinalIgnoreCase) < 0 || (!text.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uy(), StringComparison.OrdinalIgnoreCase) && !text.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePF(), StringComparison.OrdinalIgnoreCase)))
			{
				continue;
			}
			using Stream stream = executingAssembly.GetManifestResourceStream(text);
			if (stream == null)
			{
				continue;
			}
			return Image.FromStream(stream);
		}
		foreach (string item in Roots())
		{
			if (string.IsNullOrEmpty(item))
			{
				continue;
			}
			string path = Path.Combine(item, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESu(), hint + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uy());
			if (File.Exists(path))
			{
				using (FileStream stream2 = File.OpenRead(path))
				{
					return Image.FromStream(stream2);
				}
			}
		}
		return null;
	}

	private static IEnumerable<string?> Roots()
	{
		yield return AppContext.BaseDirectory;
		yield return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		yield return Environment.CurrentDirectory;
	}
}
