using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using ONYX.App.Engine;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class RunJournal : IDisposable
{
	private static readonly JsonSerializerOptions Json = new JsonSerializerOptions
	{
		WriteIndented = false,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	private readonly object _gate = new object();

	private StreamWriter? _w;

	private int _seq;

	private bool _broke;

	internal string Path { get; }

	internal bool Alive => _w != null;

	internal int Written { get; private set; }

	private RunJournal(string path, StreamWriter? w)
	{
		Path = path;
		_w = w;
	}

	internal static RunJournal Open(string runId)
	{
		return OpenAtPath(System.IO.Path.Combine(LogService.LogDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCw() + runId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKw()));
	}

	internal static RunJournal OpenAtPath(string path)
	{
		try
		{
			string directoryName = System.IO.Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			StreamWriter w = new StreamWriter(new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
			{
				AutoFlush = true
			};
			return new RunJournal(path, w);
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(66, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKX());
			defaultInterpolatedStringHandler.AppendFormatted(path);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKx());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return new RunJournal(path, null);
		}
	}

	internal void Header(string runId, string app, string gpu, IReadOnlyDictionary<string, object?> memory)
	{
		Write(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sj(), new Dictionary<string, object>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOH()] = runId,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW()] = app,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()] = gpu,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byd()] = memory
		});
	}

	internal void Bench(string why, int seconds, bool sampled, int hz, double score, string hash, int? cardOffsetKhz, int lockMhz, bool timedOut, bool stalled, bool cancelled, IReadOnlyDictionary<string, object?> load, MeasurementFailure failure = default(MeasurementFailure), int? workerExitCode = null)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKY()] = why,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKy()] = seconds,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byG()] = sampled,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXV()] = hz,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKZ()] = score,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKz()] = hash,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byF()] = cardOffsetKhz,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXX()] = lockMhz,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byI()] = timedOut,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkA()] = stalled,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG()] = cancelled,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXS()] = load
		};
		if (failure.Present)
		{
			dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eka()] = new Dictionary<string, object>
			{
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq()] = failure.Kind.ToString(),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkB()] = failure.NativeCode,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekb()] = failure.Detail
			};
		}
		if (workerExitCode.HasValue)
		{
			int valueOrDefault = workerExitCode.GetValueOrDefault();
			dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkC()] = valueOrDefault;
		}
		Write(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG(), dictionary);
	}

	internal void Step(string intent, string observation, bool? amdShapeReadBack = null, double? amdClockCeilingMhz = null, double amdClockToleranceMhz = 0.0, int[]? actualLeverValues = null)
	{
		Write(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baq(), new Dictionary<string, object>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfc()] = intent,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfD()] = observation,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekc()] = amdShapeReadBack,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkD()] = amdClockCeilingMhz,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekd()] = amdClockToleranceMhz,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkE()] = actualLeverValues
		});
	}

	internal void MemoryStep(string observation, MemBenchContext context)
	{
		Write(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baq(), new Dictionary<string, object>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfc()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doZ(),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfD()] = observation,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eke()] = context
		});
	}

	internal void End(string verdict, string note)
	{
		Write(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxO(), new Dictionary<string, object>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkF()] = verdict,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekf()] = note
		});
	}

	private void Write(string kind, Dictionary<string, object?> body)
	{
		if (_w == null)
		{
			return;
		}
		try
		{
			body[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkG()] = ++_seq;
			body[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq()] = kind;
			lock (_gate)
			{
				if (_w != null)
				{
					_w.WriteLine(JsonSerializer.Serialize(body, Json));
					Written++;
				}
			}
		}
		catch (Exception ex)
		{
			if (!_broke)
			{
				_broke = true;
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekg() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
			lock (_gate)
			{
				try
				{
					_w?.Dispose();
				}
				catch
				{
				}
				_w = null;
			}
		}
	}

	public void Dispose()
	{
		lock (_gate)
		{
			try
			{
				_w?.Flush();
				_w?.Dispose();
			}
			catch
			{
			}
			_w = null;
		}
	}

	internal static string F(float? v)
	{
		if (!v.HasValue)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return v.GetValueOrDefault().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb(), CultureInfo.InvariantCulture);
	}
}
