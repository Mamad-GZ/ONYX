using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting.AuraDram;

internal sealed class AuraDramClient : IAuraDramSession
{
	private readonly AuraWorkerProcess _worker;

	private readonly Action<string> _log;

	private readonly TimeSpan _openTimeout;

	private readonly TimeSpan _frameTimeout;

	private readonly TimeSpan _closeTimeout;

	private AuraDramInfo[] _devices = Array.Empty<AuraDramInfo>();

	private long _sequence;

	private volatile bool _broken;

	private volatile bool _closed;

	private AuraDramClose _result;

	private string _stage = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grn();

	internal AuraDramClient(Func<string[], ProcessStartInfo>? start = null, Action<string>? log = null, TimeSpan? openTimeout = null, TimeSpan? frameTimeout = null, TimeSpan? closeTimeout = null)
	{
		_log = log ?? ((Action<string>)delegate(string message)
		{
			RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJZ() + message);
		});
		_openTimeout = openTimeout ?? TimeSpan.FromSeconds(30.0);
		_frameTimeout = frameTimeout ?? TimeSpan.FromSeconds(2.0);
		_closeTimeout = closeTimeout ?? TimeSpan.FromSeconds(8.0);
		_worker = new AuraWorkerProcess(start ?? new Func<string[], ProcessStartInfo>(SelfStart), delegate(AuraWorkerOwner owner)
		{
			_log(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrW() + owner.Pid + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grw() + owner.StartTicks);
		});
		try
		{
			AuraDramReply auraDramReply = Read(0L, TimeSpan.FromSeconds(10.0));
			if (auraDramReply.Kind != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk() || auraDramReply.Stage != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrO())
			{
				throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gro());
			}
		}
		catch (Exception ex)
		{
			try
			{
				_worker.Dispose();
			}
			catch (Exception ex2)
			{
				throw new AggregateException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrP(), ex, ex2);
			}
			throw;
		}
	}

	internal static ProcessStartInfo SelfStart(string[] args)
	{
		string? obj = Environment.ProcessPath ?? throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grp());
		ProcessStartInfo processStartInfo = new ProcessStartInfo(obj);
		if (string.Equals(Path.GetFileNameWithoutExtension(obj), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrQ(), StringComparison.OrdinalIgnoreCase))
		{
			processStartInfo.ArgumentList.Add(Assembly.GetEntryAssembly().Location);
		}
		processStartInfo.ArgumentList.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UQ());
		foreach (string item in args)
		{
			processStartInfo.ArgumentList.Add(item);
		}
		return processStartInfo;
	}

	private AuraDramReply Read(long sequence, TimeSpan timeout)
	{
		AuraDramReply result = AuraDramWire.Read<AuraDramReply>(_worker.Output, default(CancellationToken)).WaitAsync(timeout).GetAwaiter()
			.GetResult();
		if (result.Nonce != _worker.Nonce || result.Sequence != sequence)
		{
			throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grq());
		}
		return result;
	}

	private AuraDramReply Exchange(string operation, byte[][]? frames = null, long frameSequence = 0L)
	{
		if (_closed || _broken)
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrR());
		}
		AuraDramRequest value = new AuraDramRequest(_worker.Nonce, ++_sequence, operation, frames, frameSequence);
		TimeSpan timeSpan = ((!(operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duQ())) ? ((operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eal()) ? _closeTimeout : _frameTimeout) : _openTimeout);
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			AuraDramWire.Write(_worker.Input, value, default(CancellationToken)).WaitAsync(timeSpan).GetAwaiter()
				.GetResult();
			for (int i = 0; i < 512; i++)
			{
				TimeSpan timeSpan2 = timeSpan - stopwatch.Elapsed;
				if (timeSpan2 <= TimeSpan.Zero)
				{
					throw new TimeoutException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grr());
				}
				AuraDramReply auraDramReply = Read(_sequence, timeSpan2);
				if (auraDramReply.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ean())
				{
					_stage = auraDramReply.Stage ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();
					continue;
				}
				if (auraDramReply.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA())
				{
					throw new AuraDramException(auraDramReply.Stage ?? _stage, auraDramReply.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrS(), auraDramReply.HResult);
				}
				return auraDramReply;
			}
			throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grs());
		}
		catch (Exception ex)
		{
			if (!(ex is AuraDramException))
			{
				_broken = true;
			}
			if (ex is AuraDramException)
			{
				throw;
			}
			throw new AuraDramException(_stage, ex.ToString(), ex.HResult);
		}
	}

	public AuraDramInfo[] Open()
	{
		AuraDramReply auraDramReply = Exchange(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duQ(), null, 0L);
		if (!(auraDramReply.Kind != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eam()))
		{
			AuraDramInfo[] devices = auraDramReply.Devices;
			if (devices != null)
			{
				AuraDramTopology.Validate(devices);
				_devices = devices;
				return devices;
			}
		}
		throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrT());
	}

	public void Write(Rgb8[][] frames, long frameSequence)
	{
		if (_devices.Length == 0 || frames.Length != _devices.Length || frames.Where((Rgb8[] f, int i) => f == null || f.Length != _devices[i].Leds).Any())
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grt());
		}
		byte[][] frames2 = frames.Select((Rgb8[] f) => f.SelectMany((Rgb8 c) => new byte[3] { c.R, c.G, c.B }).ToArray()).ToArray();
		if (Exchange(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(), frames2, frameSequence).Kind != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsy())
		{
			throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrU());
		}
	}

	public void Revoke()
	{
		try
		{
			if (!_closed)
			{
				_worker.Revoke();
			}
		}
		catch (ObjectDisposedException) when (_closed)
		{
		}
	}

	public void Abort()
	{
		if (_closed)
		{
			return;
		}
		_broken = true;
		try
		{
			_worker.Revoke();
			_worker.End(force: true, 2000);
		}
		catch (ObjectDisposedException) when (_closed)
		{
		}
	}

	public AuraDramClose Close()
	{
		if (_closed)
		{
			return _result;
		}
		Revoke();
		bool flag = false;
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (!_broken)
		{
			try
			{
				AuraDramReply auraDramReply = Exchange(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eal(), null, 0L);
				flag = auraDramReply.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHd() && auraDramReply.ReleaseConfirmed && auraDramReply.Error == null;
				text = auraDramReply.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			catch (Exception ex)
			{
				text = ex.ToString();
			}
		}
		try
		{
			_worker.Input.Close();
		}
		catch
		{
		}
		bool flag2 = _worker.End(force: false, 500);
		bool forced = !flag2;
		if (!flag2)
		{
			flag2 = _worker.End(force: true, 2000);
		}
		int? num = (flag2 ? _worker.ExitCode : null);
		string errorText = _worker.ErrorText;
		if (errorText.Length > 0)
		{
			text = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gru() + errorText;
		}
		int? num2;
		if ((num ?? 1) != 0)
		{
			string text2 = text;
			string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrV();
			num2 = num;
			int? num3 = num2;
			text = text2 + text3 + num3;
		}
		_result = new AuraDramClose(flag2, flag && flag2 && num == 0, forced, text);
		Action<string> log = _log;
		string[] array = new string[10]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grv(),
			flag2.ToString(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAF(),
			_result.Released.ToString(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAf(),
			forced.ToString(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFb(),
			null,
			null,
			null
		};
		num2 = num;
		array[7] = num2.ToString();
		array[8] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nM();
		array[9] = text;
		log(string.Concat(array));
		if (flag2)
		{
			_closed = true;
			_worker.Dispose();
		}
		return _result;
	}
}
