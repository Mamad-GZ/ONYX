using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class PowerConditionEngine : IDisposable
{
	public const int TickMs = 5000;

	public const int MaxRules = 5;

	private const double ExDownloadMbps = 1.5;

	private static readonly JsonSerializerOptions ReadOpts = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true
	};

	private static readonly JsonSerializerOptions WriteOpts = new JsonSerializerOptions
	{
		WriteIndented = true,
		DefaultIgnoreCondition = JsonIgnoreCondition.Never
	};

	private readonly object _gate = new object();

	private readonly ConditionInputs _in;

	private readonly string _dir;

	private readonly string _file;

	private readonly Dictionary<string, int> _held = new Dictionary<string, int>();

	private readonly Dictionary<string, RuleStatus> _status = new Dictionary<string, RuleStatus>();

	private Timer? _timer;

	private bool _disposed;

	public List<PowerRule> Rules { get; private set; } = new List<PowerRule>();



	public event Action<PowerRule>? RuleFired;

	public PowerConditionEngine(ConditionInputs inputs, string? overrideDir = null)
	{
		_in = inputs;
		_dir = overrideDir ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), InstallationIdentity.Current.FolderName);
		_file = Path.Combine(_dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efi());
	}

	public void Start()
	{
		Load();
		if (_timer == null)
		{
			_timer = new Timer(delegate
			{
				Tick();
			}, null, 5000, 5000);
		}
	}

	public void Load()
	{
		lock (_gate)
		{
			Rules.Clear();
			try
			{
				if (!File.Exists(_file))
				{
					return;
				}
				List<PowerRule> list = JsonSerializer.Deserialize<List<PowerRule>>(File.ReadAllText(_file), ReadOpts);
				if (list == null)
				{
					return;
				}
				foreach (PowerRule item in list)
				{
					if (item == null)
					{
						continue;
					}
					bool flag = !IsValidKind(item.Kind);
					if (!flag)
					{
						int op = item.Op;
						flag = ((op < 0 || op > 2) ? true : false);
					}
					if (flag)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 3);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfJ());
						defaultInterpolatedStringHandler.AppendFormatted(item.Id);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efj());
						defaultInterpolatedStringHandler.AppendFormatted(item.Kind);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfK());
						defaultInterpolatedStringHandler.AppendFormatted(item.Op);
						LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
						continue;
					}
					if (string.IsNullOrWhiteSpace(item.Id))
					{
						item.Id = Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()).Substring(0, 8);
					}
					item.HoldSec = Math.Clamp(item.HoldSec, 0, 86400);
					item.Threshold = Math.Clamp(item.Threshold, 0.0, 100000.0);
					Rules.Add(item);
					if (Rules.Count < 5)
					{
						continue;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				Rules.Clear();
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efk(), ex);
			}
		}
	}

	public void Save()
	{
		lock (_gate)
		{
			try
			{
				Directory.CreateDirectory(_dir);
				File.WriteAllText(_file, JsonSerializer.Serialize(Rules.Take(5).ToList(), WriteOpts));
			}
			catch (Exception ex)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfL(), ex);
			}
		}
	}

	public static bool IsValidKind(string? k)
	{
		if (k == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efh() || k == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efl() || k == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXS() || k == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny())
		{
			return true;
		}
		return false;
	}

	public bool Add(PowerRule r)
	{
		lock (_gate)
		{
			if (Rules.Count >= 5)
			{
				return false;
			}
			bool flag = !IsValidKind(r.Kind);
			if (!flag)
			{
				int op = r.Op;
				flag = ((op < 0 || op > 2) ? true : false);
			}
			if (flag)
			{
				return false;
			}
			r.HoldSec = Math.Clamp(r.HoldSec, 0, 86400);
			r.Threshold = Math.Clamp(r.Threshold, 0.0, 100000.0);
			r.FiredAtUtc = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			Rules.Add(r);
		}
		Save();
		return true;
	}

	public void Remove(string id)
	{
		lock (_gate)
		{
			Rules.RemoveAll((PowerRule x) => x.Id == id);
			_held.Remove(id);
			_status.Remove(id);
		}
		Save();
	}

	public void Toggle(string id, bool on)
	{
		lock (_gate)
		{
			PowerRule powerRule = Rules.FirstOrDefault((PowerRule x) => x.Id == id);
			if (powerRule == null)
			{
				return;
			}
			powerRule.Enabled = on;
			if (on)
			{
				powerRule.FiredAtUtc = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			_held[id] = 0;
		}
		Save();
	}

	public void Tick(int elapsedSec = 5)
	{
		List<PowerRule> list;
		lock (_gate)
		{
			list = Rules.ToList();
		}
		foreach (PowerRule item2 in list)
		{
			if (!item2.Enabled || item2.FiredAtUtc.Length > 0)
			{
				SetStatus(item2.Id, (item2.FiredAtUtc.Length > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(), 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				continue;
			}
			var (flag, text) = Evaluate(item2);
			if (!flag.HasValue)
			{
				lock (_gate)
				{
					_held[item2.Id] = 0;
				}
				SetStatus(item2.Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP(), 0, 0, text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				continue;
			}
			if (flag == false)
			{
				lock (_gate)
				{
					_held[item2.Id] = 0;
				}
				SetStatus(item2.Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfI(), 0, 0, text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				continue;
			}
			int value;
			lock (_gate)
			{
				_held.TryGetValue(item2.Id, out value);
				value += Math.Max(1, elapsedSec);
				_held[item2.Id] = value;
			}
			int pct = ((item2.HoldSec <= 0) ? 100 : ((int)Math.Min(100.0, Math.Round((double)value * 100.0 / (double)item2.HoldSec))));
			if (value < item2.HoldSec)
			{
				SetStatus(item2.Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efm(), pct, value, text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				continue;
			}
			string text2 = BlockedBy(item2);
			if (text2.Length > 0)
			{
				SetStatus(item2.Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKJ(), 100, value, text, text2);
				continue;
			}
			lock (_gate)
			{
				item2.FiredAtUtc = DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zs(), CultureInfo.InvariantCulture);
				item2.Enabled = false;
				_held[item2.Id] = 0;
			}
			Save();
			SetStatus(item2.Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfM(), 100, value, text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			try
			{
				this.RuleFired?.Invoke(item2);
			}
			catch (Exception ex)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfN(), ex);
			}
		}
	}

	private (bool? met, string text) Evaluate(PowerRule r)
	{
		string kind = r.Kind;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (!(kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efh()))
		{
			if (!(kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXS()))
			{
				if (!(kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny()))
				{
					if (kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efl())
					{
						double? num = _in.NetUpMbps();
						if (!num.HasValue)
						{
							return (met: null, text: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efn());
						}
						bool? item = num.Value < r.Threshold;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfS());
						defaultInterpolatedStringHandler.AppendFormatted(num.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efo());
						defaultInterpolatedStringHandler.AppendFormatted(r.Threshold, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						return (met: item, text: defaultInterpolatedStringHandler.ToStringAndClear());
					}
					return (met: null, text: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				}
				int? num2 = _in.IdleSeconds();
				if (!num2.HasValue)
				{
					return (met: null, text: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efq());
				}
				bool? item2 = num2.Value >= Math.Max(5, (int)r.Threshold);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfR());
				defaultInterpolatedStringHandler.AppendFormatted(num2.Value);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efr());
				return (met: item2, text: defaultInterpolatedStringHandler.ToStringAndClear());
			}
			float? num3 = _in.CpuLoadPct();
			float? num4 = _in.GpuLoadPct();
			if (!num3.HasValue && !num4.HasValue)
			{
				return (met: null, text: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfP());
			}
			return (met: (!num3.HasValue || (double)num3.Value < r.Threshold) && (!num4.HasValue || (double)num4.Value < r.Threshold), text: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efp() + ((!num3.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr() : (Math.Round(num3.Value) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfQ() + ((!num4.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr() : (Math.Round(num4.Value) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR())));
		}
		double? num5 = _in.NetDownMbps();
		if (!num5.HasValue)
		{
			return (met: null, text: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efn());
		}
		bool? item3 = num5.Value < r.Threshold;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfO());
		defaultInterpolatedStringHandler.AppendFormatted(num5.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efo());
		defaultInterpolatedStringHandler.AppendFormatted(r.Threshold, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		return (met: item3, text: defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private string BlockedBy(PowerRule r)
	{
		if (r.ExRecording && _in.RecordingActive())
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efs();
		}
		if (r.ExGame && _in.GameActive())
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfT();
		}
		if (r.ExDownload && r.Kind != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efh())
		{
			double? num = _in.NetDownMbps();
			if (num.HasValue && num.Value >= 1.5)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eft();
			}
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	private void SetStatus(string id, string state, int pct, int held, string text, string blockedBy)
	{
		lock (_gate)
		{
			_status[id] = new RuleStatus
			{
				Id = id,
				State = state,
				ProgressPct = pct,
				HeldSec = held,
				Text = text,
				BlockedBy = blockedBy
			};
		}
	}

	public RuleStatus StatusOf(string id)
	{
		lock (_gate)
		{
			RuleStatus value;
			return _status.TryGetValue(id, out value) ? value : new RuleStatus
			{
				Id = id
			};
		}
	}

	public List<RuleStatus> AllStatus()
	{
		lock (_gate)
		{
			RuleStatus value;
			return Rules.Select((PowerRule r) => _status.TryGetValue(r.Id, out value) ? value : new RuleStatus
			{
				Id = r.Id
			}).ToList();
		}
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		try
		{
			_timer?.Dispose();
		}
		catch
		{
		}
	}
}
