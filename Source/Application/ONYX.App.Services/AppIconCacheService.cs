using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class AppIconCacheService
{
	private readonly string _dir;

	private readonly HashSet<string> _have = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<string> _tried = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly object _lock = new object();

	public static AppIconCacheService Instance { get; } = new AppIconCacheService();


	public string Folder => _dir;

	public AppIconCacheService()
	{
		_dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRE());
		try
		{
			Directory.CreateDirectory(_dir);
			foreach (string item in Directory.EnumerateFiles(_dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRe()))
			{
				_have.Add(Path.GetFileNameWithoutExtension(item));
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRF() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}

	public static string FileKey(string appKey)
	{
		return appKey.Replace('|', '_');
	}

	public IReadOnlyCollection<string> AvailableKeys()
	{
		lock (_lock)
		{
			return _have.ToList();
		}
	}

	public void EnsureIcon(string appKey, string fullPath)
	{
		if (string.IsNullOrWhiteSpace(appKey) || string.IsNullOrWhiteSpace(fullPath))
		{
			return;
		}
		string text = FileKey(appKey);
		lock (_lock)
		{
			if (_have.Contains(text) || _tried.Contains(text))
			{
				return;
			}
			_tried.Add(text);
		}
		try
		{
			if (!File.Exists(fullPath))
			{
				return;
			}
			string filename = Path.Combine(_dir, text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uy());
			using Icon icon = Icon.ExtractAssociatedIcon(fullPath);
			if (icon == null)
			{
				return;
			}
			using Bitmap original = icon.ToBitmap();
			using Bitmap bitmap = new Bitmap(original, new Size(32, 32));
			bitmap.Save(filename, ImageFormat.Png);
			lock (_lock)
			{
				_have.Add(text);
			}
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRf());
			defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(fullPath));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}
}
