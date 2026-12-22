using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class LcdStreamStore
{
	public sealed class Meta
	{
		[JsonPropertyName("type")]
		public string Type { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		[JsonPropertyName("name")]
		public string Name { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		[JsonPropertyName("thumb")]
		public string? Thumb { get; set; }

		[JsonPropertyName("kb")]
		public int Kb { get; set; }

		[JsonPropertyName("bright")]
		public int Bright { get; set; } = -1;


		[JsonPropertyName("has")]
		public bool Has { get; set; }
	}

	private static readonly JsonSerializerOptions Json = new JsonSerializerOptions
	{
		WriteIndented = false
	};

	private readonly string _dir;

	private readonly object _gate = new object();

	public static LcdStreamStore Default { get; } = new LcdStreamStore(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWH()));


	private string MetaPath => Path.Combine(_dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWe());

	private string DataPath => Path.Combine(_dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWF());

	public LcdStreamStore(string dir)
	{
		_dir = dir;
	}

	public Meta? ReadMeta()
	{
		lock (_gate)
		{
			try
			{
				if (!File.Exists(MetaPath))
				{
					return null;
				}
				Meta meta = JsonSerializer.Deserialize<Meta>(File.ReadAllText(MetaPath), Json);
				if (meta == null)
				{
					return null;
				}
				meta.Thumb = RgbLcdBridge.CleanThumb(meta.Thumb);
				meta.Name = RgbLcdBridge.CleanName(meta.Name);
				int bright = meta.Bright;
				meta.Bright = ((bright >= 0 && bright <= 100) ? meta.Bright : (-1));
				Meta meta2 = meta;
				bool flag = meta.Has;
				if (flag)
				{
					string type = meta.Type;
					flag = ((type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK() || type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk()) ? true : false);
				}
				meta2.Has = flag;
				return meta;
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is JsonException) ? 1 : 0) != 0)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWf() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				return null;
			}
		}
	}

	public (string Type, byte[] Data)? ReadContent()
	{
		Meta meta = ReadMeta();
		if (meta == null || !meta.Has)
		{
			return null;
		}
		lock (_gate)
		{
			try
			{
				FileInfo fileInfo = new FileInfo(DataPath);
				if (!fileInfo.Exists || fileInfo.Length > 25165824)
				{
					return null;
				}
				byte[] array = File.ReadAllBytes(DataPath);
				string reason;
				List<byte[]> frames;
				List<int> delays;
				return ((meta.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK()) ? LianLiLcdProtocol.ValidateJpeg(array, out reason) : LianLiLcdProtocol.ParsePack(array, out frames, out delays, out reason)) ? new(string, byte[])?((meta.Type, array)) : null;
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWG() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				return null;
			}
		}
	}

	public void SaveContent(string type, byte[] data, string name, string? thumb)
	{
		Meta meta = ReadMeta() ?? new Meta();
		meta.Type = type;
		meta.Name = RgbLcdBridge.CleanName(name);
		meta.Thumb = RgbLcdBridge.CleanThumb(thumb);
		meta.Kb = (data.Length + 1023) / 1024;
		meta.Has = true;
		Write(meta, data);
	}

	public void SaveBright(int bright)
	{
		Meta meta = ReadMeta() ?? new Meta();
		meta.Bright = Math.Clamp(bright, 0, 100);
		Write(meta, null);
	}

	private void Write(Meta m, byte[]? data)
	{
		lock (_gate)
		{
			try
			{
				Directory.CreateDirectory(_dir);
				if (data != null)
				{
					File.WriteAllBytes(DataPath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU(), data);
					File.Move(DataPath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU(), DataPath, overwrite: true);
				}
				File.WriteAllText(MetaPath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU(), JsonSerializer.Serialize(m, Json));
				File.Move(MetaPath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU(), MetaPath, overwrite: true);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWg() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
		}
	}
}
