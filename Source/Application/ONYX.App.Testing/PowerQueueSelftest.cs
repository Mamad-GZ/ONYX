using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class PowerQueueSelftest
{
	private static int _pass;

	private static int _fail;

	private static void Check(string name, object? got, object? want)
	{
		if (object.Equals(got?.ToString(), want?.ToString()))
		{
			_pass++;
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azy() + name);
			return;
		}
		_fail++;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azZ());
		defaultInterpolatedStringHandler.AppendFormatted(name);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAz());
		defaultInterpolatedStringHandler.AppendFormatted<object>(got);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caA());
		defaultInterpolatedStringHandler.AppendFormatted<object>(want);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caa());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public static int Run()
	{
		string text = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caB() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()).Substring(0, 8));
		Directory.CreateDirectory(text);
		try
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cab());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caC(), PowerQueueStore.NormalizeTarget(2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cac()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cac());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caD(), PowerQueueStore.NormalizeTarget(2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cad(), PowerQueueStore.NormalizeTarget(2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caE()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caE());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cae(), PowerQueueStore.NormalizeTarget(1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cac()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caf(), PowerQueueStore.NormalizeTarget(3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cac()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caG(), PowerQueueStore.NormalizeTarget(2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cag()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caH(), PowerQueueStore.NormalizeTarget(2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cah()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caI(), PowerQueueStore.NormalizeTarget(2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cai(), PowerQueueStore.NormalizeTarget(2, null), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caJ());
			DateTime dueUtc = DateTime.UtcNow.AddHours(3.0);
			List<LocalPowerItem> value = new List<LocalPowerItem>
			{
				new LocalPowerItem
				{
					Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caj(),
					Op = 3,
					Target = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF(),
					DueUtc = dueUtc
				},
				new LocalPowerItem
				{
					Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caK(),
					Op = 2,
					Target = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cac(),
					DueUtc = dueUtc
				},
				new LocalPowerItem
				{
					Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cak(),
					Op = 2,
					Target = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caE(),
					DueUtc = dueUtc
				},
				new LocalPowerItem
				{
					Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caL(),
					Op = 2,
					Target = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cah(),
					DueUtc = dueUtc
				},
				new LocalPowerItem
				{
					Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cal(),
					Op = 1,
					Target = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF(),
					DueUtc = DateTime.UtcNow.AddHours(-1.0)
				},
				new LocalPowerItem
				{
					Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caM(),
					Op = 7,
					Target = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF(),
					DueUtc = dueUtc
				}
			};
			File.WriteAllText(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cam()), JsonSerializer.Serialize(value));
			PowerQueueStore powerQueueStore = new PowerQueueStore(text);
			powerQueueStore.Load();
			Dictionary<string, LocalPowerItem> dictionary = powerQueueStore.Items.ToDictionary((LocalPowerItem i) => i.Id, (LocalPowerItem i) => i);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caN(), dictionary.ContainsKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caj()), true);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.can(), dictionary.TryGetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caj(), out var value2) ? value2.Op : (-1), 3);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caO(), dictionary.TryGetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caK(), out var value3) ? value3.Target : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cao(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cac());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caP(), dictionary.TryGetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cak(), out var value4) ? value4.Target : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cao(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caE());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cap(), dictionary.TryGetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caL(), out var value5) ? value5.Target : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cao(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caQ(), dictionary.ContainsKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cal()), false);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caq(), dictionary.ContainsKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caM()), false);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caR(), powerQueueStore.DroppedOnLoad, 1);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.car(), powerQueueStore.Items.Count, 4);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caS());
			powerQueueStore.Save();
			PowerQueueStore powerQueueStore2 = new PowerQueueStore(text);
			powerQueueStore2.Load();
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cas(), powerQueueStore2.Items.FirstOrDefault((LocalPowerItem i) => i.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caK())?.Target ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cao(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cac());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caT(), powerQueueStore2.Items.FirstOrDefault((LocalPowerItem i) => i.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caj())?.Op.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cao(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHq());
		}
		finally
		{
			try
			{
				Directory.Delete(text, recursive: true);
			}
			catch
			{
			}
		}
		Console.WriteLine();
		string value6;
		if (_fail != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cat());
			defaultInterpolatedStringHandler.AppendFormatted(_fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmB());
			defaultInterpolatedStringHandler.AppendFormatted(_pass + _fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caU());
			value6 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(12, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cau());
			defaultInterpolatedStringHandler2.AppendFormatted(_pass);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caU());
			value6 = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		Console.WriteLine(value6);
		return (_fail != 0) ? 1 : 0;
	}
}
