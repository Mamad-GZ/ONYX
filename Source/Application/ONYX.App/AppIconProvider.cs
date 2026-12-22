using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App;

public static class AppIconProvider
{
	private static Icon? _cached;

	public static Icon Load()
	{
		if (_cached != null)
		{
			return _cached;
		}
		try
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			string[] manifestResourceNames = executingAssembly.GetManifestResourceNames();
			foreach (string text in manifestResourceNames)
			{
				if (!text.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RS(), StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				using Stream stream = executingAssembly.GetManifestResourceStream(text);
				if (stream == null)
				{
					continue;
				}
				return _cached = new Icon(stream);
			}
		}
		catch
		{
		}
		try
		{
			string processPath = Environment.ProcessPath;
			if (!string.IsNullOrWhiteSpace(processPath))
			{
				Icon icon = Icon.ExtractAssociatedIcon(processPath);
				if (icon != null)
				{
					return _cached = icon;
				}
			}
		}
		catch
		{
		}
		return _cached = SystemIcons.Application;
	}
}
