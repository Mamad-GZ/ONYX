using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace ONYX.Rgb;

public sealed class TlLcdService : IDisposable
{
	private sealed record Work(long Generation, long Job, string Act, TlLcdMedia? Content, int Brightness, int Rotation, string? Group = null);

	private sealed class Fan
	{
		public required TlLcdEndpoint Endpoint;

		public bool Present = true;

		public long Generation;

		public long LeaseUntil;

		public long NextFrameAt;

		public int Brightness = 100;

		public int Rotation;

		public int Index;

		public string State = "ok";

		public string? Error;

		public TlLcdMedia? Content;

		public TlLcdMedia? InFlightContent;

		public TlLcdMedia? Prepared;

		public TlLcdPackCursor? Parser;

		public TlLcdPackCursor? InFlightParser;

		public string? PreparedToken;

		public string? Group;

		public long PreparedAt;

		public long UploadGeneration;

		public long RenderJob;

		public TlLcdTimeline? Timeline;

		public string? BoundController;

		public int? BoundPort;

		public int? BoundIndex;

		public Work? Pending;

		public Work? InFlight;

		public TlLcdIdentity? Identity;

		public bool Configured;

		public bool ProbePending;

		public bool ClosePending;

		public long ProbeAt;

		public TlLcdJobDto? Job;

		public TlLcdStage? Stage;

		public TlLcdJobDto? PrepareJob;

		public ITlLcdLink? Link;

		public ITlLcdDevice? Device;
	}

	private sealed class PlaybackGroup
	{
		public required string Id;

		public required string Layout;

		public required List<string> Members;

		public required Dictionary<string, TlLcdMedia> Media;

		public HashSet<string> Ready = new HashSet<string>(StringComparer.Ordinal);

		public HashSet<string> Batch = new HashSet<string>(StringComparer.Ordinal);

		public TlLcdTimeline? Timeline;

		public required TlLcdJobDto Job;

		public string State = "preparing";

		public string? Error;

		public int Frame;

		public long At;

		public long Deadline;

		public double Speed = 1.0;

		public bool Loop = true;

		public bool Partial;
	}

	public const int PartMax = 49152;

	public const int MaxPackBytes = 536870912;

	public const int MaxFrames = 18000;

	public const int MaxTargets = 36;

	public const int MaxCachedBytes = 50331648;

	public const int LeaseMs = 30000;

	public const int StageMs = 30000;

	public const int PreparedMs = 600000;

	public const int MaxDurationMs = 600000;

	public const long MaxDiskBytes = 2147483648L;

	private readonly object _gate = new object();

	private readonly object _pumpGate = new object();

	private readonly Dictionary<string, Fan> _fans = new Dictionary<string, Fan>(StringComparer.Ordinal);

	private readonly Func<IReadOnlyList<TlLcdEndpoint>> _discover;

	private readonly Func<string, TlLcdOpen> _open;

	private readonly Func<bool> _foreign;

	private readonly Func<long> _now;

	private readonly Action<Action> _startLoop;

	private readonly TlLcdMediaStore _store;

	private readonly Func<IReadOnlyDictionary<string, TlLcdTelemetry>>? _telemetry;

	private readonly Func<IReadOnlyList<TlLcdControllerTelemetry>>? _controllers;

	private IReadOnlyDictionary<string, TlLcdTelemetry> _lastTelemetry = new Dictionary<string, TlLcdTelemetry>();

	private IReadOnlyList<TlLcdControllerTelemetry> _lastControllers = Array.Empty<TlLcdControllerTelemetry>();

	private int _disposed;

	private bool _started;

	private bool _scan = true;

	private bool _foreignSeen;

	private long _scanAt = -4611686018427387904L;

	private long _job;

	private string _state = "unknown";

	private string? _error;

	private int _displayWorkSinceProbe;

	private readonly Dictionary<string, PlaybackGroup> _groups = new Dictionary<string, PlaybackGroup>(StringComparer.Ordinal);

	public TlLcdService(Func<IReadOnlyList<TlLcdEndpoint>> discover, Func<string, TlLcdOpen> open, Func<long> now, Action<Action> startLoop, Func<bool>? foreign = null, Func<IReadOnlyDictionary<string, TlLcdTelemetry>>? telemetry = null, Func<IReadOnlyList<TlLcdControllerTelemetry>>? controllers = null, string? cacheDirectory = null)
	{
		_discover = discover;
		_open = open;
		_now = now;
		_startLoop = startLoop;
		_foreign = foreign ?? ((Func<bool>)(() => false));
		_store = new TlLcdMediaStore(cacheDirectory);
		_telemetry = telemetry;
		_controllers = controllers;
	}

	public bool Handle(TlLcdRequestDto? r, out TlLcdDto dto, out string? error)
	{
		lock (_gate)
		{
			error = null;
			Fan value;
			bool flag;
			if (Volatile.Read(in _disposed) != 0)
			{
				error = "disposed";
			}
			else
			{
				string text = r?.Act;
				if ((text == "info" || text == "rescan") ? true : false)
				{
					if (r.Act == "rescan" || _now() - _scanAt >= 5000)
					{
						_scan = true;
					}
				}
				else if (r != null && IsPlaybackRequest(r.Act))
				{
					error = PlaybackRequest(r);
				}
				else if (r == null || r.Target == null || !_fans.TryGetValue(r.Target, out value))
				{
					error = "target_missing";
				}
				else if (r.Act == "stop")
				{
					if (r.Data == null || TlLcdProtocol.ValidateJpeg(r.Data, out error))
					{
						DropUpload(value);
						Detach(value);
						value.Content = null;
						Queue(value, "stop", (r.Data == null) ? null : Image(r.Data, "jpg"), value.Brightness, value.Rotation, 0L);
					}
				}
				else if (!value.Present)
				{
					error = "target_missing";
				}
				else if (value.Endpoint.State != "ok")
				{
					error = value.Endpoint.Why ?? "identity_ambiguous";
				}
				else if ((object)value.Identity == null)
				{
					error = "identity_not_ready";
				}
				else
				{
					if (!_foreignSeen)
					{
						int? brightness = r.Brightness;
						if (brightness.HasValue)
						{
							int valueOrDefault = brightness.GetValueOrDefault();
							if (valueOrDefault < 0 || valueOrDefault > 100)
							{
								flag = true;
								goto IL_01ff;
							}
						}
						flag = false;
						goto IL_01ff;
					}
					error = "foreign";
				}
			}
			goto IL_088a;
			IL_01ff:
			bool flag2 = flag;
			if (!flag2)
			{
				bool flag3;
				switch (r.Rotation)
				{
				case null:
				case 0:
				case 90:
				case 180:
				case 270:
					flag3 = true;
					break;
				default:
					flag3 = false;
					break;
				}
				flag2 = !flag3;
			}
			if (flag2)
			{
				error = "bad_settings";
			}
			else
			{
				switch (r.Act)
				{
				case "bind":
					error = Bind(value, r);
					break;
				case "keepalive":
					value.LeaseUntil = _now() + 30000;
					if (value.Prepared != null)
					{
						value.PreparedAt = _now();
					}
					break;
				case "abort":
					DropUpload(value);
					break;
				case "settings":
					Queue(value, "settings", null, r.Brightness ?? value.Brightness, r.Rotation ?? value.Rotation, 0L);
					break;
				case "frame":
					if (TlLcdProtocol.ValidateJpeg(r.Data, out error) && TlLcdProtocol.ValidateJpeg(r.ClearData, out error))
					{
						if (!_store.Fits(0L, r.Data.Length + r.ClearData.Length))
						{
							error = "cache_full";
						}
						else
						{
							Queue(value, "content", _store.Own(new TlLcdMedia(r.Data, "live", r.ClearData)), r.Brightness ?? value.Brightness, r.Rotation ?? value.Rotation, 0L);
						}
					}
					break;
				case "begin":
				{
					string type = r.Type;
					flag2 = ((type == "jpg" || type == "pack") ? true : false);
					if (!flag2 || r.Size < 32 || r.Size > ((r.Type == "jpg") ? 65535 : 536870912))
					{
						error = "bad_size";
						break;
					}
					if (value.Stage != null || value.Parser != null)
					{
						error = "stage_busy";
						break;
					}
					if (!_store.Fits(r.Size, 4096L))
					{
						error = "cache_full";
						break;
					}
					try
					{
						value.Stage = _store.Create(r.Size, r.Type, _now());
						value.UploadGeneration++;
					}
					catch (IOException)
					{
						error = "cache_unavailable";
					}
					catch (UnauthorizedAccessException)
					{
						error = "cache_unavailable";
					}
					break;
				}
				case "part":
					if (!StageMatches(value, r))
					{
						error = "stage_missing";
						break;
					}
					if (r.Seq == value.Stage.Seq)
					{
						byte[] data = r.Data;
						if (data != null)
						{
							int valueOrDefault = data.Length;
							if (valueOrDefault > 0 && valueOrDefault <= 49152 && r.Data.Length <= value.Stage.Size - value.Stage.Staged)
							{
								try
								{
									value.Stage.Append(r.Data, _now());
								}
								catch (IOException)
								{
									DropUpload(value);
									error = "cache_write_failed";
								}
								break;
							}
						}
					}
					error = "bad_part";
					break;
				case "commit":
				case "prepare":
				{
					if (r.Act == "commit" && value.Prepared != null && r.Token == value.PreparedToken)
					{
						TlLcdMedia prepared = value.Prepared;
						value.Prepared = null;
						value.PreparedToken = null;
						Queue(value, "content", prepared, r.Brightness ?? value.Brightness, r.Rotation ?? value.Rotation, 0L);
						break;
					}
					if (!StageMatches(value, r) || value.Stage.Staged != value.Stage.Size)
					{
						error = "stage_incomplete";
						break;
					}
					if (!_store.Fits(0L, 353535L))
					{
						error = "cache_full";
						break;
					}
					Fan fan = value;
					Fan fan2 = value;
					TlLcdJobDto tlLcdJobDto = new TlLcdJobDto
					{
						Id = ++_job,
						Running = true
					};
					TlLcdJobDto prepareJob = tlLcdJobDto;
					fan2.Job = tlLcdJobDto;
					fan.PrepareJob = prepareJob;
					value.Parser = _store.Own(new TlLcdPackCursor(value.Stage, value.UploadGeneration, value.Job.Id, r.Act == "prepare", r.Brightness ?? value.Brightness, r.Rotation ?? value.Rotation));
					value.Stage = null;
					break;
				}
				default:
					error = "bad_request";
					break;
				}
			}
			goto IL_088a;
			IL_088a:
			Prune();
			if (!_started && _disposed == 0)
			{
				_started = true;
				_startLoop(Loop);
			}
			if (error == "")
			{
				error = null;
			}
			dto = ViewLocked();
			return error == null;
		}
	}

	private TlLcdMedia Image(byte[] jpeg, string kind)
	{
		return _store.Own(new TlLcdMedia(jpeg, kind));
	}

	private bool StageMatches(Fan f, TlLcdRequestDto r)
	{
		if (f.Stage != null && !string.IsNullOrEmpty(r.Token) && r.Token == f.Stage.Token)
		{
			return _now() - f.Stage.At <= 30000;
		}
		return false;
	}

	private static void DropStage(Fan f)
	{
		f.Stage = null;
	}

	private static void DropUpload(Fan f)
	{
		f.UploadGeneration++;
		f.Stage = null;
		f.Parser = null;
		f.Prepared = null;
		f.PreparedToken = null;
		TlLcdJobDto? prepareJob = f.PrepareJob;
		if (prepareJob != null && prepareJob.Running)
		{
			f.PrepareJob.Running = false;
			f.PrepareJob.Ok = false;
			f.PrepareJob.Error = "cancelled";
		}
	}

	private void Queue(Fan f, string act, TlLcdMedia? content, int bright, int rotation, long job = 0L)
	{
		Work pending = f.Pending;
		if ((object)pending != null && pending.Act == "stop" && pending.Group != null)
		{
			GroupStopped(f, pending.Group, "cancelled");
		}
		if ((act == "content" || act == "stop") ? true : false)
		{
			Detach(f);
		}
		long generation = ++f.Generation;
		f.Job = new TlLcdJobDto
		{
			Id = ((job == 0L) ? (++_job) : job),
			Running = true
		};
		f.RenderJob = f.Job.Id;
		f.Pending = new Work(generation, f.Job.Id, act, content, bright, rotation);
		f.LeaseUntil = _now() + 30000;
	}

	private void Loop()
	{
		while (Volatile.Read(in _disposed) == 0)
		{
			try
			{
				Thread.Sleep(Pump());
			}
			catch (Exception ex)
			{
				lock (_gate)
				{
					_error = "worker_" + ex.GetType().Name;
					_state = "error";
				}
				Thread.Sleep(1000);
			}
		}
	}

	public int Pump()
	{
		lock (_pumpGate)
		{
			if (_disposed != 0)
			{
				return 50;
			}
			bool scan;
			lock (_gate)
			{
				scan = _scan;
				_scan = false;
			}
			if (scan)
			{
				Scan();
			}
			bool flag = _foreign();
			lock (_gate)
			{
				_foreignSeen = flag;
				foreach (Fan value in _fans.Values)
				{
					if (value.ClosePending)
					{
						Close(value);
						value.ClosePending = false;
					}
					if (value.Stage != null && _now() - value.Stage.At > 30000)
					{
						DropStage(value);
					}
					if (value.Prepared != null && _now() - value.PreparedAt > 600000)
					{
						value.Prepared = null;
						value.PreparedToken = null;
					}
					if (flag && ((object)value.Pending != null || value.Content != null || value.Link != null))
					{
						Work pending = value.Pending;
						if ((object)pending != null && pending.Act == "stop" && pending.Group != null)
						{
							GroupStopped(value, pending.Group, "foreign");
						}
						FailGroup(value.Group, "foreign");
						value.Generation++;
						value.Pending = null;
						value.Content = null;
						DropUpload(value);
						Fail(value, "foreign");
						Close(value);
					}
				}
				SweepGroups();
				Prune();
			}
			if (flag)
			{
				return 500;
			}
			byte[] array = null;
			bool flag2 = false;
			TlLcdPackCursor tlLcdPackCursor = null;
			int index = 0;
			bool flag3 = false;
			Fan fan;
			Work work;
			long generation;
			lock (_gate)
			{
				fan = (from f in _fans.Values
					where f.Content != null && f.LeaseUntil <= _now()
					orderby f.LeaseUntil
					select f).FirstOrDefault();
				if (fan != null)
				{
					array = ((fan.Content.Kind == "live") ? fan.Content.Clear : null);
					fan.Content = null;
					fan.Pending = null;
					fan.Generation++;
					work = new Work(fan.Generation, 0L, "stop", (array == null) ? null : Image(array, "jpg"), fan.Brightness, fan.Rotation);
					fan.Error = "lease_expired";
					TlLcdJobDto? job = fan.Job;
					if (job != null && job.Running)
					{
						fan.Job.Running = false;
						fan.Job.Ok = false;
						fan.Job.Error = "lease_expired";
					}
				}
				else
				{
					fan = _fans.Values.FirstOrDefault((Fan f) => (object)f.Pending != null);
					if (fan != null)
					{
						work = fan.Pending;
						fan.Pending = null;
						fan.InFlight = work;
					}
					else
					{
						work = null;
						fan = (from f in _fans.Values
							where f.Content != null && f.NextFrameAt <= _now()
							orderby f.NextFrameAt
							select f).FirstOrDefault();
						Fan fan2 = (from f in _fans.Values
							where f.Present && f.ProbePending && f.Endpoint.State == "ok"
							orderby f.ProbeAt
							select f).FirstOrDefault();
						Fan fan3 = (from f in _fans.Values
							where f.Parser != null
							orderby f.Parser.LastStep
							select f).FirstOrDefault();
						if ((fan3 != null || fan2 != null) && (fan == null || _displayWorkSinceProbe >= Math.Max(1, Enumerable.Count(_fans.Values, (Fan f) => f.Content != null))))
						{
							if (fan3 != null)
							{
								fan = fan3;
								tlLcdPackCursor = (fan.InFlightParser = fan.Parser);
							}
							else
							{
								fan = fan2;
								flag2 = true;
							}
							_displayWorkSinceProbe = 0;
						}
						if (fan == null)
						{
							long num = _now();
							return (int)Math.Clamp((from f in _fans.Values
								where f.Content != null
								select Math.Min(f.NextFrameAt, f.LeaseUntil)).DefaultIfEmpty(num + 50).Min() - num, 1L, 50L);
						}
						if (!flag2 && tlLcdPackCursor == null)
						{
							fan.InFlightContent = fan.Content;
							index = FrameIndex(fan);
						}
					}
				}
				generation = fan.Generation;
			}
			if (flag2)
			{
				Probe(fan);
				return 1;
			}
			if (tlLcdPackCursor != null)
			{
				ParseStep(fan, tlLcdPackCursor);
				return 1;
			}
			Fan selected = fan;
			string error = null;
			try
			{
				if (Cancelled())
				{
					lock (_gate)
					{
						fan.InFlight = null;
					}
					return 1;
				}
				if (_foreign())
				{
					error = "foreign";
				}
				else if (!(work?.Act == "stop") || work.Content != null)
				{
					if (fan.Device == null)
					{
						TlLcdOpen tlLcdOpen = _open(fan.Endpoint.Id);
						if (tlLcdOpen.Link == null)
						{
							error = tlLcdOpen.Why ?? tlLcdOpen.State;
						}
						else
						{
							fan.Link = tlLcdOpen.Link;
							fan.Device = tlLcdOpen.Device ?? new TlLcdDevice(tlLcdOpen.Link);
							TlLcdIdentity tlLcdIdentity = fan.Device.ReadIdentity(out error);
							if ((object)tlLcdIdentity == null)
							{
								if (error == null)
								{
									error = "bad_identity";
								}
							}
							else
							{
								TlLcdIdentity identity = fan.Identity;
								if ((object)identity != null && identity != tlLcdIdentity)
								{
									fan.Identity = null;
									error = "device_changed";
								}
								else
								{
									fan.Identity = tlLcdIdentity;
								}
							}
						}
					}
					if (error == null)
					{
						ITlLcdDevice device = fan.Device;
						if (device != null)
						{
							lock (TlLcdDevice.ChainGate)
							{
								int num2 = work?.Brightness ?? fan.Brightness;
								int num3 = work?.Rotation ?? fan.Rotation;
								if (!fan.Configured || work?.Act == "settings" || num2 != fan.Brightness || num3 != fan.Rotation)
								{
									error = device.Configure(num2, num3, NativeCancelled);
									if (error == null)
									{
										fan.Configured = true;
									}
								}
								byte[] array2 = (work?.Content ?? fan.InFlightContent)?.Frame(index) ?? array;
								if (error == null && array2 != null && !Cancelled())
								{
									flag3 = true;
									error = device.SendFrame(array2, streaming: true, NativeCancelled);
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				error = "io_" + ex.GetType().Name;
			}
			if (error == "cancelled" && _foreign())
			{
				error = "foreign";
			}
			lock (_gate)
			{
				_displayWorkSinceProbe++;
				fan.InFlight = null;
				fan.InFlightContent = null;
				if (Cancelled())
				{
					Close(fan);
				}
				else if (error != null)
				{
					if ((object)work != null && work.Act == "stop" && work.Group != null)
					{
						GroupStopped(fan, work.Group, error);
					}
					else
					{
						FailGroup(work?.Group ?? fan.Group, error);
					}
					Fail(fan, error);
					fan.Content = null;
					Close(fan);
				}
				else
				{
					fan.State = "ok";
					if ((object)work != null && work.Act == "stop")
					{
						fan.Content = null;
						fan.Timeline = null;
						Close(fan);
						if (work.Group != null)
						{
							GroupStopped(fan, work.Group);
						}
					}
					else
					{
						fan.Error = null;
						if ((object)work != null)
						{
							fan.Brightness = work.Brightness;
							fan.Rotation = work.Rotation;
							if (work.Content != null)
							{
								fan.Content = work.Content;
								fan.Index = 0;
								fan.Timeline = new TlLcdTimeline(work.Content.Delays, _now());
							}
						}
						if (work?.Act == "group_prepare")
						{
							GroupPrepared(fan, work.Group);
						}
						if (flag3 && fan.Content != null)
						{
							FrameApplied(fan, index);
						}
					}
					if ((object)work != null && work.Job > 0 && work.Act != "group_prepare" && fan.Job?.Id == work.Job)
					{
						fan.Job.Running = false;
						fan.Job.Ok = true;
					}
				}
				Prune();
			}
			return 1;
			bool Cancelled()
			{
				lock (_gate)
				{
					return generation != selected.Generation || !selected.Present;
				}
			}
			bool NativeCancelled()
			{
				if (!Cancelled())
				{
					return _foreign();
				}
				return true;
			}
		}
	}

	private void Scan()
	{
		try
		{
			IReadOnlyList<TlLcdEndpoint> readOnlyList = _discover();
			TlLcdEndpoint[] array = readOnlyList.Take(37).ToArray();
			string text = (readOnlyList as TlLcdDiscovery)?.Error;
			if (!_foreign())
			{
				try
				{
					IReadOnlyDictionary<string, TlLcdTelemetry> readOnlyDictionary = _telemetry?.Invoke();
					IReadOnlyList<TlLcdControllerTelemetry> readOnlyList2 = _controllers?.Invoke();
					lock (_gate)
					{
						if (readOnlyDictionary != null)
						{
							_lastTelemetry = readOnlyDictionary;
						}
						if (readOnlyList2 != null)
						{
							_lastControllers = readOnlyList2;
						}
					}
				}
				catch (Exception)
				{
				}
			}
			HashSet<string> hashSet = (from g in array.GroupBy((TlLcdEndpoint e) => e.Id, StringComparer.Ordinal)
				where g.Count() != 1
				select g.Key).ToHashSet(StringComparer.Ordinal);
			lock (_gate)
			{
				_scanAt = _now();
				foreach (Fan value2 in _fans.Values)
				{
					value2.Present = false;
				}
				foreach (TlLcdEndpoint item in array.Take(36))
				{
					if (string.IsNullOrEmpty(item.Id) || item.Id.Length > 160 || hashSet.Contains(item.Id))
					{
						continue;
					}
					if (!_fans.TryGetValue(item.Id, out Fan value))
					{
						Dictionary<string, Fan> fans = _fans;
						string id = item.Id;
						Fan fan = new Fan
						{
							Endpoint = item,
							State = "probing"
						};
						value = fan;
						fans[id] = fan;
					}
					if (value.Endpoint.Serial != item.Serial || value.Endpoint.Port != item.Port || value.Endpoint.Index != item.Index)
					{
						FailGroup(value.Group, "device_changed");
						value.Generation++;
						value.Pending = null;
						value.Content = null;
						value.Identity = null;
						DropUpload(value);
						Close(value);
						Fail(value, "device_changed");
					}
					value.Endpoint = item;
					value.Present = true;
					if (item.State != "ok")
					{
						FailGroup(value.Group, item.Why ?? item.State);
						value.Generation++;
						value.Pending = null;
						value.Content = null;
						DropUpload(value);
						Close(value);
						Fail(value, item.Why ?? item.State);
					}
					Fan fan2 = value;
					bool flag = item.State == "ok";
					if (flag)
					{
						bool flag2 = (object)value.Identity == null;
						if (!flag2)
						{
							string state = value.State;
							bool flag3 = ((state == "error" || state == "foreign") ? true : false);
							flag2 = flag3;
						}
						flag = flag2;
					}
					fan2.ProbePending = flag;
				}
				foreach (Fan item2 in _fans.Values.Where((Fan f) => !f.Present))
				{
					FailGroup(item2.Group, "target_missing");
					item2.Generation++;
					item2.Pending = null;
					item2.Content = null;
					DropUpload(item2);
					Close(item2);
					Fail(item2, "target_missing");
				}
				string[] array2 = (from x in _fans
					where !x.Value.Present
					select x.Key).ToArray();
				foreach (string key in array2)
				{
					_fans.Remove(key);
				}
				ref string? error = ref _error;
				string text2;
				if (array.Length > 36)
				{
					text2 = "too_many_targets";
				}
				else
				{
					text2 = ((hashSet.Count > 0) ? "identity_ambiguous" : text);
				}
				error = text2;
				ref string state2 = ref _state;
				string text3;
				if (_error == null)
				{
					text3 = ((_fans.Count == 0) ? "none" : "ok");
				}
				else
				{
					text3 = (_fans.Values.Any((Fan f) =>
					{
						bool flag4 = f.Present;
						if (flag4)
						{
							string state3 = f.State;
							bool flag5 = ((state3 == "ok" || state3 == "probing") ? true : false);
							flag4 = flag5;
						}
						return flag4;
					}) ? "partial" : "error");
				}
				state2 = text3;
			}
		}
		catch (Exception ex2)
		{
			lock (_gate)
			{
				_state = "error";
				_error = "discovery_" + ex2.GetType().Name;
				foreach (Fan value3 in _fans.Values)
				{
					FailGroup(value3.Group, "discovery_failed");
					value3.Present = false;
					value3.Generation++;
					value3.Content = null;
					value3.Pending = null;
					DropUpload(value3);
					Close(value3);
					Fail(value3, "discovery_failed");
				}
			}
		}
	}

	private void Probe(Fan f)
	{
		lock (_gate)
		{
			f.ProbePending = false;
			f.ProbeAt = _now();
		}
		try
		{
			if (_foreign())
			{
				lock (_gate)
				{
					Fail(f, "foreign");
					return;
				}
			}
			TlLcdOpen tlLcdOpen = _open(f.Endpoint.Id);
			if (tlLcdOpen.Link == null)
			{
				lock (_gate)
				{
					Fail(f, tlLcdOpen.Why ?? tlLcdOpen.State);
					return;
				}
			}
			using (tlLcdOpen.Link)
			{
				TlLcdIdentity tlLcdIdentity = (tlLcdOpen.Device ?? new TlLcdDevice(tlLcdOpen.Link)).ReadIdentity(out string error);
				lock (_gate)
				{
					if ((object)tlLcdIdentity == null)
					{
						Fail(f, error ?? "bad_identity");
						return;
					}
					TlLcdIdentity identity = f.Identity;
					if ((object)identity != null && identity != tlLcdIdentity)
					{
						FailGroup(f.Group, "device_changed");
						f.Generation++;
						f.Pending = null;
						f.Content = null;
						DropUpload(f);
						Close(f);
					}
					f.Identity = tlLcdIdentity;
					f.State = "ok";
					f.Error = null;
				}
			}
		}
		catch (Exception ex)
		{
			lock (_gate)
			{
				Fail(f, "identity_" + ex.GetType().Name);
			}
		}
	}

	private static void Close(Fan f)
	{
		f.Link?.Dispose();
		f.Link = null;
		f.Device = null;
		f.Configured = false;
	}

	private static void Fail(Fan f, string error)
	{
		f.Error = error;
		f.State = ((error == "foreign") ? "foreign" : "error");
		if (f.Job != null)
		{
			f.Job.Running = false;
			f.Job.Ok = false;
			f.Job.Error = error;
		}
	}

	private TlLcdDto ViewLocked()
	{
		return new TlLcdDto
		{
			State = ((_scan && _state == "unknown") ? "scanning" : _state),
			Error = _error,
			Groups = _groups.Values.Select(GroupView).ToList(),
			Controllers = _lastControllers.Select((TlLcdControllerTelemetry c) => new TlLcdControllerDto
			{
				Id = c.ControllerId,
				Name = c.Name,
				Fans = c.Fans.Select((TlLcdControllerFanReading f) => (_now() - c.SampleAtMs <= 15000) ? f : f with
				{
					Rpm = null
				}).ToList(),
				SampleAtMs = c.SampleAtMs,
				State = ((_now() - c.SampleAtMs > 15000 && c.State == "ok") ? "stale" : c.State),
				Error = c.Error
			}).ToList(),
			Fans = (from f in _fans.Values
				where f.Present
				select new TlLcdFanDto
				{
					Id = f.Endpoint.Id,
					Transport = f.Endpoint.Transport,
					Serial = (f.Identity?.Serial ?? f.Endpoint.Serial),
					Port = (f.Identity?.Port ?? f.Endpoint.Port),
					Position = (f.Identity?.Index ?? f.Endpoint.Index),
					State = (_foreignSeen ? "foreign" : f.State),
					Error = (_foreignSeen ? "foreign" : f.Error),
					Brightness = f.Brightness,
					Rotation = f.Rotation,
					Content = (f.Content?.Kind ?? "none"),
					StageToken = f.Stage?.Token,
					Staged = (f.Stage?.Staged ?? 0),
					Job = ((f.Job == null) ? null : new TlLcdJobDto
					{
						Id = f.Job.Id,
						Running = f.Job.Running,
						Ok = f.Job.Ok,
						Error = f.Job.Error
					}),
					PrepareJob = CopyJob(f.PrepareJob),
					PreparedToken = f.PreparedToken,
					PreparedFrames = (f.Prepared?.FrameCount ?? 0),
					PreparedDurationMs = (f.Prepared?.DurationMs ?? 0),
					GroupId = f.Group,
					Playback = PlaybackView(f),
					Telemetry = TelemetryView(f),
					ControllerId = TelemetryView(f)?.ControllerId,
					Rpm = TelemetryView(f)?.Rpm
				}).ToList()
		};
	}

	private string? Bind(Fan fan, TlLcdRequestDto request)
	{
		if (string.IsNullOrEmpty(request.ControllerId))
		{
			fan.BoundController = null;
			fan.BoundPort = (fan.BoundIndex = null);
			return null;
		}
		if (fan.Endpoint.Transport != "hid")
		{
			return "unsupported_binding";
		}
		bool flag;
		switch (request.Port)
		{
		default:
			flag = true;
			break;
		case null:
		case 1:
		case 2:
		case 3:
			flag = false;
			break;
		}
		bool flag2 = flag;
		if (!flag2)
		{
			bool flag3;
			switch (request.Position)
			{
			default:
				flag3 = true;
				break;
			case null:
			case 0:
			case 1:
			case 2:
				flag3 = false;
				break;
			}
			flag2 = flag3;
		}
		if (flag2 || !request.Port.HasValue || !request.Position.HasValue)
		{
			return "bad_calibration";
		}
		TlLcdControllerTelemetry tlLcdControllerTelemetry = _lastControllers.FirstOrDefault((TlLcdControllerTelemetry c) => c.ControllerId == request.ControllerId);
		if ((object)tlLcdControllerTelemetry == null || tlLcdControllerTelemetry.State != "ok" || _now() - tlLcdControllerTelemetry.SampleAtMs > 15000)
		{
			return "controller_not_ready";
		}
		if (!tlLcdControllerTelemetry.Fans.Any((TlLcdControllerFanReading f) => f.Port == request.Port && f.Index == request.Position && f.Detected && !f.Upgrading))
		{
			return "controller_fan_missing";
		}
		fan.BoundController = request.ControllerId;
		fan.BoundPort = request.Port;
		fan.BoundIndex = request.Position;
		return null;
	}

	private TlLcdTelemetry? TelemetryView(Fan fan)
	{
		if (fan.Endpoint.Transport != "hid")
		{
			return null;
		}
		TlLcdTelemetry valueOrDefault = _lastTelemetry.GetValueOrDefault(fan.Endpoint.Id);
		string id = fan.BoundController ?? valueOrDefault?.ControllerId;
		if (id == null)
		{
			if ((object)valueOrDefault != null)
			{
				return valueOrDefault with
				{
					Rpm = null
				};
			}
			return null;
		}
		TlLcdControllerTelemetry tlLcdControllerTelemetry = _lastControllers.FirstOrDefault((TlLcdControllerTelemetry c) => c.ControllerId == id);
		int? port = ((fan.BoundController != null) ? fan.BoundPort : fan.Identity?.Port);
		int? index = ((fan.BoundController != null) ? fan.BoundIndex : fan.Identity?.Index);
		TlLcdControllerFanReading tlLcdControllerFanReading = tlLcdControllerTelemetry?.Fans.FirstOrDefault((TlLcdControllerFanReading f) => f.Port == port && f.Index == index);
		int? rpm = ((fan.BoundController != null && (object)tlLcdControllerTelemetry != null && tlLcdControllerTelemetry.State == "ok" && _now() - tlLcdControllerTelemetry.SampleAtMs <= 15000 && (object)tlLcdControllerFanReading != null && tlLcdControllerFanReading.Detected && !tlLcdControllerFanReading.Upgrading) ? tlLcdControllerFanReading.Rpm : ((int?)null));
		return new TlLcdTelemetry(id, tlLcdControllerTelemetry?.Name ?? valueOrDefault?.ControllerName, rpm, tlLcdControllerTelemetry?.SampleAtMs ?? 0, (fan.BoundController != null) ? "manual" : valueOrDefault?.Association);
	}

	private void ParseStep(Fan fan, TlLcdPackCursor parser)
	{
		parser.LastStep = _now();
		bool flag = parser.Step(Cancelled, out TlLcdMedia media, out string error);
		lock (_gate)
		{
			fan.InFlightParser = null;
			if (Cancelled())
			{
				media?.Dispose();
				if (fan.Parser == parser)
				{
					fan.Parser = null;
				}
			}
			else if (flag)
			{
				fan.Parser = null;
				if (error != null || media == null)
				{
					if (fan.PrepareJob?.Id == parser.Job)
					{
						fan.PrepareJob.Running = false;
						fan.PrepareJob.Ok = false;
						fan.PrepareJob.Error = error ?? "bad_pack";
					}
				}
				else
				{
					_store.Own(media);
					if (parser.Prepare)
					{
						fan.Prepared = media;
						fan.PreparedToken = Guid.NewGuid().ToString("N");
						fan.PreparedAt = _now();
						if (fan.PrepareJob?.Id == parser.Job)
						{
							fan.PrepareJob.Running = false;
							fan.PrepareJob.Ok = true;
						}
					}
					else
					{
						if (fan.PrepareJob?.Id == parser.Job)
						{
							fan.PrepareJob.Running = false;
							fan.PrepareJob.Ok = true;
						}
						Queue(fan, "content", media, parser.Brightness, parser.Rotation, parser.Job);
					}
				}
			}
			Prune();
		}
		bool Cancelled()
		{
			lock (_gate)
			{
				return parser.Generation != fan.UploadGeneration || !fan.Present || _disposed != 0;
			}
		}
	}

	private void Prune()
	{
		List<ITlLcdResource> list = new List<ITlLcdResource>();
		foreach (Fan value in _fans.Values)
		{
			TlLcdMedia[] array = new TlLcdMedia[5]
			{
				value.Content,
				value.InFlightContent,
				value.Prepared,
				value.Pending?.Content,
				value.InFlight?.Content
			};
			foreach (TlLcdMedia tlLcdMedia in array)
			{
				if (tlLcdMedia != null)
				{
					list.Add(tlLcdMedia);
				}
			}
			if (value.Stage != null)
			{
				list.Add(value.Stage);
			}
			TlLcdPackCursor[] array2 = new TlLcdPackCursor[2] { value.Parser, value.InFlightParser };
			foreach (TlLcdPackCursor tlLcdPackCursor in array2)
			{
				if (tlLcdPackCursor != null)
				{
					list.Add(tlLcdPackCursor);
					list.Add(tlLcdPackCursor.Stage);
				}
			}
		}
		foreach (PlaybackGroup value2 in _groups.Values)
		{
			list.AddRange(value2.Media.Values);
		}
		_store.Prune(list);
	}

	public void Dispose()
	{
		Interlocked.Exchange(ref _disposed, 1);
		lock (_pumpGate)
		{
			lock (_gate)
			{
				foreach (Fan value in _fans.Values)
				{
					Close(value);
				}
				_store.Dispose();
				_fans.Clear();
				_groups.Clear();
			}
		}
	}

	private static TlLcdJobDto? CopyJob(TlLcdJobDto? job)
	{
		if (job != null)
		{
			return new TlLcdJobDto
			{
				Id = job.Id,
				Running = job.Running,
				Ok = job.Ok,
				Error = job.Error
			};
		}
		return null;
	}

	private static bool IsPlaybackRequest(string? act)
	{
		switch (act)
		{
		case "pause":
		case "speed":
		case "loop":
		case "seek":
		case "start_group":
		case "stop_group":
		case "resume":
		case "restart":
			return true;
		default:
			return false;
		}
	}

	private string? PlaybackRequest(TlLcdRequestDto request)
	{
		if (request.Act == "start_group")
		{
			return StartGroup(request);
		}
		if (request.Act == "stop_group")
		{
			if (request.Group == null || !_groups.TryGetValue(request.Group, out PlaybackGroup value))
			{
				return "group_missing";
			}
			if (request.Data != null && !TlLcdProtocol.ValidateJpeg(request.Data, out string reason))
			{
				return reason;
			}
			value.State = "stopping";
			value.Job = new TlLcdJobDto
			{
				Id = ++_job,
				Running = true
			};
			value.Ready = value.Members.ToHashSet(StringComparer.Ordinal);
			string[] array = value.Members.ToArray();
			foreach (string text in array)
			{
				if (!_fans.TryGetValue(text, out Fan value2))
				{
					value.Ready.Remove(text);
					continue;
				}
				value2.Content = null;
				value2.Timeline = null;
				value2.Group = null;
				DropUpload(value2);
				value2.Generation++;
				value2.Job = new TlLcdJobDto
				{
					Id = value.Job.Id,
					Running = true
				};
				value2.RenderJob = value.Job.Id;
				value2.Pending = new Work(value2.Generation, value.Job.Id, "stop", (request.Data == null) ? null : Image(request.Data, "jpg"), value2.Brightness, value2.Rotation, value.Id);
			}
			value.Media.Clear();
			value.Batch.Clear();
			if (value.Ready.Count == 0)
			{
				value.State = "stopped";
				value.Job.Running = false;
				value.Job.Ok = true;
			}
			return null;
		}
		if (_foreignSeen)
		{
			return "foreign";
		}
		if (request.Act == "speed" && (!request.Speed.HasValue || !TlLcdTimeline.ValidSpeed(request.Speed.Value)))
		{
			return "bad_speed";
		}
		if (request.Act == "seek" && !request.PositionMs.HasValue)
		{
			return "bad_position";
		}
		if (request.Act == "loop" && !request.Loop.HasValue)
		{
			return "bad_loop";
		}
		if (request.Group != null)
		{
			if (!_groups.TryGetValue(request.Group, out PlaybackGroup value3))
			{
				return "group_missing";
			}
			bool flag = value3.Timeline == null;
			if (!flag)
			{
				string state = value3.State;
				bool flag2 = ((state == "error" || state == "stopped") ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				return "group_not_ready";
			}
			ChangeClock(value3.Timeline, request);
			value3.Job = new TlLcdJobDto
			{
				Id = ++_job,
				Running = true
			};
			value3.Frame = value3.Timeline.FrameAt(_now());
			value3.Batch = value3.Members.ToHashSet(StringComparer.Ordinal);
			foreach (string member in value3.Members)
			{
				Fan fan = _fans[member];
				fan.Generation++;
				fan.Pending = null;
				fan.NextFrameAt = _now();
				fan.LeaseUntil = _now() + 30000;
				fan.Job = new TlLcdJobDto
				{
					Id = value3.Job.Id,
					Running = true
				};
				fan.RenderJob = value3.Job.Id;
			}
			return null;
		}
		if (request.Target == null || !_fans.TryGetValue(request.Target, out Fan value4) || !value4.Present)
		{
			return "target_missing";
		}
		if (value4.Group != null)
		{
			return "group_control_required";
		}
		if (value4.Content == null || value4.Timeline == null || value4.Content.Kind == "live")
		{
			return "playback_unavailable";
		}
		ChangeClock(value4.Timeline, request);
		value4.Generation++;
		value4.Pending = null;
		value4.NextFrameAt = _now();
		value4.LeaseUntil = _now() + 30000;
		value4.Job = new TlLcdJobDto
		{
			Id = ++_job,
			Running = true
		};
		value4.RenderJob = value4.Job.Id;
		return null;
	}

	private void ChangeClock(TlLcdTimeline clock, TlLcdRequestDto request)
	{
		long now = _now();
		switch (request.Act)
		{
		case "pause":
			clock.Pause(now);
			break;
		case "resume":
			clock.Resume(now);
			break;
		case "restart":
			clock.Restart(now);
			break;
		case "seek":
			clock.Seek(request.PositionMs.Value, now);
			break;
		case "speed":
			clock.SetSpeed(request.Speed.Value, now);
			break;
		case "loop":
			clock.SetLoop(request.Loop.Value, now);
			break;
		}
	}

	private string? StartGroup(TlLcdRequestDto request)
	{
		if (_foreignSeen)
		{
			return "foreign";
		}
		List<TlLcdGroupMemberDto> members = request.Members;
		string text = request.Layout ?? "duplicate";
		bool flag = members == null;
		int count;
		if (!flag)
		{
			count = members.Count;
			bool flag2 = ((count < 1 || count > 36) ? true : false);
			flag = flag2;
		}
		bool flag3 = flag;
		if (!flag3)
		{
			bool flag2;
			switch (text)
			{
			case "duplicate":
			case "horizontal":
			case "vertical":
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			flag3 = !flag2;
		}
		if (flag3)
		{
			return "bad_group";
		}
		flag3 = text != "duplicate";
		if (flag3)
		{
			count = members.Count;
			flag = (uint)(count - 2) <= 1u;
			flag3 = !flag;
		}
		if (flag3)
		{
			return "bad_group";
		}
		if (members.Select((TlLcdGroupMemberDto m) => m.Target).Distinct(StringComparer.Ordinal).Count() != members.Count || members.Select((TlLcdGroupMemberDto m) => m.Slot).Order().Where((int slot, int index) => slot != index)
			.Any())
		{
			return "bad_group";
		}
		double? speed = request.Speed;
		if (speed.HasValue)
		{
			double valueOrDefault = speed.GetValueOrDefault();
			if (!TlLcdTimeline.ValidSpeed(valueOrDefault))
			{
				return "bad_speed";
			}
		}
		string text2 = request.Group ?? Guid.NewGuid().ToString("N");
		count = text2.Length;
		flag3 = ((count < 1 || count > 96) ? true : false);
		if (flag3 || text2.Any((char c) =>
		{
			bool flag4 = !char.IsAsciiLetterOrDigit(c);
			if (flag4)
			{
				bool flag5 = ((c == '-' || c == '_') ? true : false);
				flag4 = !flag5;
			}
			return flag4;
		}))
		{
			return "bad_group";
		}
		Dictionary<string, TlLcdMedia> dictionary = new Dictionary<string, TlLcdMedia>(StringComparer.Ordinal);
		foreach (TlLcdGroupMemberDto item in members)
		{
			if (!_fans.TryGetValue(item.Target, out Fan value) || !value.Present || value.Endpoint.State != "ok" || (object)value.Identity == null)
			{
				return "target_unavailable";
			}
			if (value.Prepared == null || item.Token != value.PreparedToken || _now() - value.PreparedAt > 600000)
			{
				return "prepared_missing";
			}
			int? brightness = item.Brightness;
			if (brightness.HasValue)
			{
				count = brightness.GetValueOrDefault();
				if (count < 0 || count > 100)
				{
					flag3 = true;
					goto IL_02e1;
				}
			}
			flag3 = false;
			goto IL_02e1;
			IL_02e1:
			flag = flag3;
			if (!flag)
			{
				bool flag2;
				switch (item.Rotation)
				{
				case null:
				case 0:
				case 90:
				case 180:
				case 270:
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = !flag2;
			}
			if (flag)
			{
				return "bad_settings";
			}
			if (value.Prepared.Kind == "live")
			{
				return "group_live_unsupported";
			}
			dictionary.Add(item.Target, value.Prepared);
		}
		TlLcdMedia first = dictionary.Values.First();
		if (dictionary.Values.Any((TlLcdMedia media) => !media.Delays.AsSpan().SequenceEqual(first.Delays)))
		{
			return "timeline_mismatch";
		}
		if (_groups.TryGetValue(text2, out PlaybackGroup value2))
		{
			FailGroup(value2.Id, "group_replaced");
		}
		foreach (TlLcdGroupMemberDto item2 in members)
		{
			Detach(_fans[item2.Target]);
		}
		PlaybackGroup[] array = (from g in _groups.Values.Where((PlaybackGroup g) =>
			{
				string state = g.State;
				return (state == "error" || state == "stopped") ? true : false;
			})
			orderby g.At
			select g).Take(Math.Max(0, _groups.Count - 36 + 1)).ToArray();
		foreach (PlaybackGroup playbackGroup in array)
		{
			_groups.Remove(playbackGroup.Id);
		}
		PlaybackGroup playbackGroup2 = new PlaybackGroup
		{
			Id = text2,
			Layout = text,
			Members = (from m in members
				orderby m.Slot
				select m.Target).ToList(),
			Media = dictionary,
			At = _now(),
			Deadline = _now() + 30000,
			Speed = (request.Speed ?? 1.0),
			Loop = (request.Loop ?? true),
			Job = new TlLcdJobDto
			{
				Id = ++_job,
				Running = true
			}
		};
		_groups[text2] = playbackGroup2;
		foreach (TlLcdGroupMemberDto item3 in members)
		{
			Fan fan = _fans[item3.Target];
			fan.Group = text2;
			fan.Prepared = null;
			fan.PreparedToken = null;
			fan.Generation++;
			fan.Job = new TlLcdJobDto
			{
				Id = playbackGroup2.Job.Id,
				Running = true
			};
			fan.LeaseUntil = _now() + 30000;
			fan.RenderJob = playbackGroup2.Job.Id;
			fan.Pending = new Work(fan.Generation, playbackGroup2.Job.Id, "group_prepare", null, item3.Brightness ?? fan.Brightness, item3.Rotation ?? fan.Rotation, text2);
		}
		return null;
	}

	private void GroupPrepared(Fan fan, string id)
	{
		if (!_groups.TryGetValue(id, out PlaybackGroup value) || value.State != "preparing" || fan.Group != id)
		{
			return;
		}
		value.Ready.Add(fan.Endpoint.Id);
		if (value.Ready.Count != value.Members.Count)
		{
			return;
		}
		value.Timeline = new TlLcdTimeline(value.Media.Values.First().Delays, _now() + 50, value.Speed, value.Loop);
		value.State = "starting";
		value.Frame = 0;
		value.Batch = value.Members.ToHashSet(StringComparer.Ordinal);
		foreach (string member in value.Members)
		{
			Fan fan2 = _fans[member];
			fan2.Content = value.Media[member];
			fan2.Timeline = value.Timeline;
			fan2.Index = 0;
			fan2.NextFrameAt = _now() + 50;
			fan2.LeaseUntil = _now() + 30000;
		}
	}

	private int FrameIndex(Fan fan)
	{
		if (fan.Group != null && _groups.TryGetValue(fan.Group, out PlaybackGroup value) && value.Timeline != null)
		{
			if (value.Batch.Count == 0)
			{
				value.Frame = value.Timeline.FrameAt(_now());
				value.Batch = value.Members.ToHashSet(StringComparer.Ordinal);
			}
			return value.Frame;
		}
		return fan.Timeline?.FrameAt(_now()) ?? 0;
	}

	private void FrameApplied(Fan fan, int index)
	{
		fan.Index = index;
		TlLcdJobDto job = fan.Job;
		if (job != null && job.Running && fan.Job.Id == fan.RenderJob)
		{
			fan.Job.Running = false;
			fan.Job.Ok = true;
		}
		if (fan.Group != null && _groups.TryGetValue(fan.Group, out PlaybackGroup value) && value.Timeline != null)
		{
			value.Batch.Remove(fan.Endpoint.Id);
			fan.NextFrameAt = long.MaxValue;
			if (value.Batch.Count != 0)
			{
				return;
			}
			value.Job.Running = false;
			value.Job.Ok = true;
			value.State = (value.Partial ? "partial" : value.Timeline.State(_now()));
			long nextFrameAt = Math.Max(_now() + 34, value.Timeline.NextDue(_now()));
			{
				foreach (string member in value.Members)
				{
					if (_fans.TryGetValue(member, out Fan value2))
					{
						value2.NextFrameAt = nextFrameAt;
					}
				}
				return;
			}
		}
		fan.NextFrameAt = Math.Max(_now() + 34, fan.Timeline?.NextDue(_now()) ?? (_now() + 1000));
	}

	private void Detach(Fan fan)
	{
		if (fan.Group == null || !_groups.TryGetValue(fan.Group, out PlaybackGroup value))
		{
			fan.Group = null;
			return;
		}
		if (value.State == "preparing" || value.Job.Running)
		{
			FailGroup(value.Id, "group_detached");
			fan.Group = null;
			fan.Timeline = null;
			return;
		}
		value.Members.Remove(fan.Endpoint.Id);
		value.Media.Remove(fan.Endpoint.Id);
		value.Ready.Remove(fan.Endpoint.Id);
		value.Batch.Remove(fan.Endpoint.Id);
		string state = value.State;
		if ((state == "error" || state == "stopped") ? true : false)
		{
			fan.Group = null;
			fan.Timeline = null;
			return;
		}
		value.Partial = true;
		value.State = ((value.Members.Count == 0) ? "stopped" : "partial");
		fan.Group = null;
		fan.Timeline = null;
		if (value.Members.Count == 0)
		{
			value.Job.Running = false;
			value.Job.Ok = false;
			value.Job.Error = "group_detached";
		}
		else
		{
			if (value.Batch.Count != 0 || value.Timeline == null)
			{
				return;
			}
			foreach (string member in value.Members)
			{
				if (_fans.TryGetValue(member, out Fan value2))
				{
					value2.NextFrameAt = _now();
				}
			}
		}
	}

	private void FailGroup(string? id, string error)
	{
		PlaybackGroup value = default;
		bool flag = id == null || !_groups.TryGetValue(id, out value);
		if (!flag)
		{
			string state = value.State;
			bool flag2 = ((state == "error" || state == "stopped") ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		value.State = "error";
		value.Error = error;
		value.Job.Running = false;
		value.Job.Ok = false;
		value.Job.Error = error;
		foreach (string member in value.Members)
		{
			if (_fans.TryGetValue(member, out Fan value2) && !(value2.Group != id))
			{
				value2.Generation++;
				value2.Pending = null;
				value2.Content = null;
				value2.Timeline = null;
				value2.ClosePending = true;
				Fail(value2, error);
			}
		}
		value.Media.Clear();
		value.Batch.Clear();
		value.Ready.Clear();
	}

	private void SweepGroups()
	{
		PlaybackGroup[] array = _groups.Values.Where((PlaybackGroup g) =>
		{
			string state = g.State;
			bool flag = ((state == "error" || state == "stopped") ? true : false);
			return !flag;
		}).ToArray();
		foreach (PlaybackGroup playbackGroup in array)
		{
			if (playbackGroup.State == "stopping")
			{
				string[] array2 = playbackGroup.Ready.Where((string id) => !_fans.TryGetValue(id, out Fan value) || !value.Present).ToArray();
				foreach (string item in array2)
				{
					playbackGroup.Ready.Remove(item);
					playbackGroup.Error = "target_missing";
				}
				FinishGroupStop(playbackGroup);
			}
			else if (playbackGroup.State == "preparing" && _now() >= playbackGroup.Deadline)
			{
				FailGroup(playbackGroup.Id, "group_timeout");
			}
			else if (playbackGroup.Members.Any((string id) => !_fans.TryGetValue(id, out Fan value) || !value.Present || value.LeaseUntil <= _now()))
			{
				FailGroup(playbackGroup.Id, "lease_expired");
			}
		}
	}

	private void GroupStopped(Fan fan, string id, string? error = null)
	{
		if (_groups.TryGetValue(id, out PlaybackGroup value) && !(value.State != "stopping"))
		{
			value.Ready.Remove(fan.Endpoint.Id);
			if (error != null)
			{
				value.Error = error;
				value.Job.Error = error;
			}
			FinishGroupStop(value);
		}
	}

	private static void FinishGroupStop(PlaybackGroup group)
	{
		if (group.Ready.Count == 0)
		{
			group.State = ((group.Error == null) ? "stopped" : "error");
			group.Job.Running = false;
			group.Job.Ok = group.Error == null;
			group.Job.Error = group.Error;
		}
	}

	private TlLcdPlaybackDto? PlaybackView(Fan fan)
	{
		if (fan.Content != null && fan.Timeline != null)
		{
			return new TlLcdPlaybackDto
			{
				State = fan.Timeline.State(_now()),
				PositionMs = fan.Timeline.PositionMs(_now()),
				DurationMs = fan.Timeline.DurationMs,
				FrameIndex = fan.Index,
				FrameCount = fan.Content.FrameCount,
				Speed = fan.Timeline.Speed,
				Loop = fan.Timeline.Loop
			};
		}
		return null;
	}

	private TlLcdGroupDto GroupView(PlaybackGroup group)
	{
		TlLcdGroupDto tlLcdGroupDto = new TlLcdGroupDto();
		tlLcdGroupDto.Id = group.Id;
		TlLcdGroupDto tlLcdGroupDto2 = tlLcdGroupDto;
		bool flag;
		switch (group.State)
		{
		case "error":
		case "stopped":
		case "stopping":
		case "preparing":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		tlLcdGroupDto2.State = ((flag || group.Partial) ? group.State : (group.Timeline?.State(_now()) ?? group.State));
		tlLcdGroupDto.Layout = group.Layout;
		tlLcdGroupDto.Members = group.Members.ToList();
		tlLcdGroupDto.PositionMs = group.Timeline?.PositionMs(_now()) ?? 0;
		tlLcdGroupDto.DurationMs = group.Timeline?.DurationMs ?? group.Media.Values.FirstOrDefault()?.DurationMs ?? 0;
		tlLcdGroupDto.Speed = group.Timeline?.Speed ?? group.Speed;
		tlLcdGroupDto.Loop = group.Timeline?.Loop ?? group.Loop;
		tlLcdGroupDto.Job = CopyJob(group.Job);
		tlLcdGroupDto.Error = group.Error;
		return tlLcdGroupDto;
	}
}
