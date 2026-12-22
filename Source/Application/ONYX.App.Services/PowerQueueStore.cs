using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class PowerQueueStore
{
	private const int MaxItems = 20;

	private static readonly JsonSerializerOptions ReadOpts = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true
	};

	private static readonly JsonSerializerOptions WriteOpts = new JsonSerializerOptions
	{
		WriteIndented = true
	};

	private readonly string _dir;

	private readonly string _file;

	public List<LocalPowerItem> Items { get; } = new List<LocalPowerItem>();


	public int DroppedOnLoad { get; private set; }

	public bool IsFull => Items.Count >= 20;

	public PowerQueueStore(string? dirOverride = null)
	{
		_dir = dirOverride ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), InstallationIdentity.Current.FolderName);
		_file = Path.Combine(_dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cam());
	}

	internal static string NormalizeTarget(int op, string? target)
	{
		if (op != 2 || string.IsNullOrWhiteSpace(target))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF();
		}
		string text = target.Trim();
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cac() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ()) ? true : false))
		{
			return text;
		}
		if (text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfY(), StringComparison.Ordinal))
		{
			string text2 = text;
			string text3 = text2.Substring(3, text2.Length - 3).Trim();
			if (text3.StartsWith('{') && text3.EndsWith('}'))
			{
				text2 = text3;
				text3 = text2.Substring(1, text2.Length - 1 - 1);
			}
			if (Guid.TryParse(text3, out var _))
			{
				return text;
			}
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF();
	}

	public void Load()
	{
		Items.Clear();
		DroppedOnLoad = 0;
		try
		{
			if (!File.Exists(_file))
			{
				return;
			}
			List<LocalPowerItem> list = JsonSerializer.Deserialize<List<LocalPowerItem>>(File.ReadAllText(_file), ReadOpts);
			if (list == null)
			{
				return;
			}
			DateTime utcNow = DateTime.UtcNow;
			foreach (LocalPowerItem item in list)
			{
				bool flag = item == null;
				if (!flag)
				{
					int op = item.Op;
					flag = ((op < 0 || op > 3) ? true : false);
				}
				if (flag)
				{
					continue;
				}
				if (string.IsNullOrWhiteSpace(item.Id))
				{
					item.Id = LocalPowerItem.NewId();
				}
				item.Target = NormalizeTarget(item.Op, item.Target);
				LocalPowerItem localPowerItem = item;
				localPowerItem.DueUtc = item.DueUtc.Kind switch
				{
					DateTimeKind.Utc => item.DueUtc, 
					DateTimeKind.Local => item.DueUtc.ToUniversalTime(), 
					_ => DateTime.SpecifyKind(item.DueUtc, DateTimeKind.Utc), 
				};
				if (item.DueUtc <= utcNow)
				{
					DroppedOnLoad++;
					continue;
				}
				if (item.DueUtc > utcNow.AddDays(2.0))
				{
					DroppedOnLoad++;
					continue;
				}
				if (item.Immediate)
				{
					DroppedOnLoad++;
					continue;
				}
				Items.Add(item);
				if (Items.Count < 20)
				{
					continue;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			Items.Clear();
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efy(), ex);
		}
		if (DroppedOnLoad > 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfZ());
			defaultInterpolatedStringHandler.AppendFormatted(DroppedOnLoad);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efz());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			Save();
		}
	}

	public void Save()
	{
		try
		{
			Directory.CreateDirectory(_dir);
			List<LocalPowerItem> value = Items.Where((LocalPowerItem i) => !i.Immediate).Take(20).ToList();
			File.WriteAllText(_file, JsonSerializer.Serialize(value, WriteOpts));
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGA(), ex);
		}
	}
}
