using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class GpuLiveJournal
{
	internal readonly record struct LiveState(string Tune, int Level, int VramKhz, string CardKey, string Vendor)
	{
		internal bool Any
		{
			get
			{
				if (Tune.Length <= 0)
				{
					return VramKhz > 0;
				}
				return true;
			}
		}

		internal string Text
		{
			get
			{
				if (!Any)
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzx();
				}
				string obj = ((Tune.Length > 0) ? (Tune + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn() + Level.ToString(CultureInfo.InvariantCulture)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzY());
				string text = ((VramKhz > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzy() + VramKhz.ToString(CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzZ()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzz());
				defaultInterpolatedStringHandler.AppendFormatted((CardKey.Length > 0) ? CardKey : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFF());
				defaultInterpolatedStringHandler.AppendFormatted((Vendor.Length > 0) ? Vendor : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				return obj + text + defaultInterpolatedStringHandler.ToStringAndClear();
			}
		}

		internal static readonly LiveState None = new LiveState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAA());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAa());
			builder.Append((object?)Tune);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAB());
			builder.Append(Level.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAb());
			builder.Append(VramKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAC());
			builder.Append((object?)CardKey);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUD());
			builder.Append((object?)Vendor);
			return true;
		}
	}

	internal sealed class Timeline
	{
		private readonly record struct Seg(DateTime From, DateTime? To, LiveState State)
		{
			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giL());
				stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
				if (PrintMembers(stringBuilder))
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append('}');
				return stringBuilder.ToString();
			}

			[CompilerGenerated]
			private bool PrintMembers(StringBuilder builder)
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gil());
				builder.Append(From.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGu());
				builder.Append(To.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mn());
				builder.Append(State.ToString());
				return true;
			}
		}

		internal readonly record struct RunIv(string Kind, DateTime Start, DateTime? End, bool Result)
		{
			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giM());
				stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
				if (PrintMembers(stringBuilder))
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append('}');
				return stringBuilder.ToString();
			}

			[CompilerGenerated]
			private bool PrintMembers(StringBuilder builder)
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ll());
				builder.Append((object?)Kind);
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlO());
				builder.Append(Start.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVv());
				builder.Append(End.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eF());
				builder.Append(Result.ToString());
				return true;
			}
		}

		internal readonly record struct GameIv(string Exe, DateTime Start, DateTime? End, string Cause)
		{
			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gim());
				stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
				if (PrintMembers(stringBuilder))
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append('}');
				return stringBuilder.ToString();
			}

			[CompilerGenerated]
			private bool PrintMembers(StringBuilder builder)
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNa());
				builder.Append((object?)Exe);
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlO());
				builder.Append(Start.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVv());
				builder.Append(End.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giN());
				builder.Append((object?)Cause);
				return true;
			}
		}

		private readonly List<Seg> _segs = new List<Seg>();

		private readonly List<RunIv> _runs = new List<RunIv>();

		private readonly List<GameIv> _games = new List<GameIv>();

		internal List<DateTime> Boots { get; } = new List<DateTime>();


		internal List<DateTime> Wakes { get; } = new List<DateTime>();


		internal long HandledTicks { get; private set; }

		internal string? Error { get; private set; }

		internal int LineCount { get; private set; }

		internal DateTime? LastBootUtc { get; private set; }

		internal DateTime? LastLineUtc { get; private set; }

		internal bool HasLinesAfterLastBoot { get; private set; }

		internal bool HasDeadProcessLines
		{
			get
			{
				if (LastBootUtc.HasValue)
				{
					return HasLinesAfterLastBoot;
				}
				return LineCount > 0;
			}
		}

		internal IReadOnlyList<RunIv> Runs => _runs;

		internal IReadOnlyList<GameIv> Games => _games;

		internal static Timeline Empty => new Timeline();

		internal bool IsUnreadable => Error != null;

		internal LiveState? LastStateOfDeadProcess
		{
			get
			{
				if (!HasDeadProcessLines)
				{
					return null;
				}
				List<Seg> list = _segs.Where(delegate(Seg s)
				{
					if (LastBootUtc.HasValue)
					{
						DateTime from = s.From;
						DateTime? lastBootUtc = LastBootUtc;
						return from >= lastBootUtc;
					}
					return true;
				}).ToList();
				if (list.Count == 0)
				{
					return LiveState.None;
				}
				Seg seg = list[list.Count - 1];
				return (!seg.To.HasValue) ? seg.State : LiveState.None;
			}
		}

		internal string? OwnRunOpenAtEnd
		{
			get
			{
				RunIv runIv = _runs.LastOrDefault(delegate(RunIv r)
				{
					if (!r.End.HasValue)
					{
						if (LastBootUtc.HasValue)
						{
							DateTime start = r.Start;
							DateTime? lastBootUtc = LastBootUtc;
							return start >= lastBootUtc;
						}
						return true;
					}
					return false;
				});
				string kind = runIv.Kind;
				if (kind == null || kind.Length <= 0)
				{
					return null;
				}
				return runIv.Kind;
			}
		}

		internal static Timeline Unreadable(string why)
		{
			return new Timeline
			{
				Error = why
			};
		}

		internal static Timeline Parse(IEnumerable<string> lines)
		{
			Timeline t = new Timeline();
			Seg? open = null;
			List<(string Kind, DateTime Start)> openRuns = new List<(string, DateTime)>();
			(string Exe, DateTime Start)? openGame = null;
			foreach (string line in lines)
			{
				string[] p = (line ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Split('|');
				if (p.Length < 2 || !DateTime.TryParse(p[0], CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result))
				{
					continue;
				}
				result = DateTime.SpecifyKind(result, DateTimeKind.Utc);
				t.LineCount++;
				t.LastLineUtc = result;
				if (t.LastBootUtc.HasValue && p[1] != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH())
				{
					t.HasLinesAfterLastBoot = true;
				}
				string text = p[1];
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oe()))
				{
					if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm()))
					{
						if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO()))
						{
							if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH()))
							{
								if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bys()))
								{
									if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZD() && p.Length >= 3 && long.TryParse(p[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
									{
										t.HandledTicks = result2;
									}
								}
								else
								{
									CloseSeg(result);
									t.Wakes.Add(result);
								}
								continue;
							}
							CloseSeg(result);
							CloseRuns(result);
							if (openGame.HasValue)
							{
								(string, DateTime) valueOrDefault = openGame.GetValueOrDefault();
								t._games.Add(new GameIv(valueOrDefault.Item1, valueOrDefault.Item2, result, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAc()));
								openGame = null;
							}
							t.Boots.Add(result);
							t.LastBootUtc = result;
							t.HasLinesAfterLastBoot = false;
						}
						else if (p.Length >= 4)
						{
							if (p[2] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN())
							{
								CloseGame(result, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oG());
								openGame = (p[3], result);
							}
							else
							{
								CloseGame(result, p[3]);
							}
						}
					}
					else
					{
						if (p.Length < 4)
						{
							continue;
						}
						if (p[2] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN())
						{
							openRuns.Add((p[3], result));
							continue;
						}
						int num = openRuns.FindLastIndex(((string Kind, DateTime Start) r) => r.Kind == p[3]);
						DateTime start = ((num >= 0) ? openRuns[num].Start : result);
						if (num >= 0)
						{
							openRuns.RemoveAt(num);
						}
						t._runs.Add(new RunIv(p[3], start, result, p.Length >= 5 && p[4] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxo()));
					}
				}
				else
				{
					if (p.Length < 6)
					{
						continue;
					}
					CloseSeg(result);
					string tune = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
					int result3 = 0;
					if (p[2] != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw())
					{
						int num2 = p[2].LastIndexOf('@');
						tune = ((num2 > 0) ? p[2].Substring(0, num2) : p[2]);
						if (num2 > 0)
						{
							string text2 = p[2];
							int num3 = num2 + 1;
							int.TryParse(text2.Substring(num3, text2.Length - num3), NumberStyles.Integer, CultureInfo.InvariantCulture, out result3);
						}
					}
					int.TryParse(p[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result4);
					open = new Seg(result, null, new LiveState(tune, result3, Math.Max(0, result4), p[4], p[5]));
				}
			}
			if (open.HasValue)
			{
				Seg valueOrDefault2 = open.GetValueOrDefault();
				t._segs.Add(valueOrDefault2);
			}
			foreach (var item in openRuns)
			{
				t._runs.Add(new RunIv(item.Kind, item.Start, null, Result: false));
			}
			if (openGame.HasValue)
			{
				(string, DateTime) valueOrDefault3 = openGame.GetValueOrDefault();
				t._games.Add(new GameIv(valueOrDefault3.Item1, valueOrDefault3.Item2, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
			}
			return t;
			void CloseGame(DateTime at, string cause)
			{
				if (openGame.HasValue)
				{
					(string, DateTime) valueOrDefault4 = openGame.GetValueOrDefault();
					t._games.Add(new GameIv(valueOrDefault4.Item1, valueOrDefault4.Item2, at, cause));
					openGame = null;
				}
			}
			void CloseRuns(DateTime at)
			{
				foreach (var item2 in openRuns)
				{
					t._runs.Add(new RunIv(item2.Kind, item2.Start, at, Result: false));
				}
				openRuns.Clear();
			}
			void CloseSeg(DateTime at)
			{
				if (open.HasValue)
				{
					Seg valueOrDefault5 = open.GetValueOrDefault();
					t._segs.Add(valueOrDefault5 with
					{
						To = at
					});
					open = null;
				}
			}
		}

		internal LiveState? LiveBetween(DateTime from, DateTime to, IReadOnlyList<DateTime>? endMarks = null)
		{
			string tune = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			string cardKey = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			string vendor = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			int level = 0;
			int num = 0;
			bool flag = false;
			foreach (Seg seg in _segs)
			{
				if (!seg.State.Any)
				{
					continue;
				}
				DateTime dateTime = seg.To ?? DateTime.MaxValue;
				if (endMarks != null)
				{
					foreach (DateTime endMark in endMarks)
					{
						if (endMark > seg.From && endMark < dateTime)
						{
							dateTime = endMark;
						}
					}
				}
				if (!(seg.From > to) && !(dateTime < from))
				{
					flag = true;
					if (seg.State.Tune.Length > 0)
					{
						tune = seg.State.Tune;
						level = seg.State.Level;
					}
					num = Math.Max(num, seg.State.VramKhz);
					if (seg.State.CardKey.Length > 0)
					{
						cardKey = seg.State.CardKey;
					}
					if (seg.State.Vendor.Length > 0)
					{
						vendor = seg.State.Vendor;
					}
				}
			}
			if (!flag)
			{
				return null;
			}
			return new LiveState(tune, level, num, cardKey, vendor);
		}

		internal bool AnyLiveIn(DateTime from, DateTime to)
		{
			return LiveBetween(from, to).HasValue;
		}

		internal string? OwnRunBetween(DateTime from, DateTime to)
		{
			foreach (RunIv run in _runs)
			{
				if (run.Start <= to && (run.End ?? DateTime.MaxValue) >= from)
				{
					return run.Kind;
				}
			}
			return null;
		}

		internal bool FinishedWithResultAfter(DateTime t, string kind)
		{
			return _runs.Any(delegate(RunIv r)
			{
				if (r.Kind == kind && r.Result)
				{
					DateTime? end = r.End;
					if (end.HasValue)
					{
						return end.GetValueOrDefault() > t;
					}
				}
				return false;
			});
		}

		internal bool InGameAt(DateTime t)
		{
			return _games.Any((GameIv g) => g.Start <= t && (g.End ?? DateTime.MaxValue) >= t);
		}

		internal (DateTime At, string Cause)? GameEndAfter(DateTime t, TimeSpan within)
		{
			foreach (GameIv game in _games)
			{
				if (!(game.Start <= t))
				{
					continue;
				}
				DateTime? end = game.End;
				if (end.HasValue)
				{
					DateTime valueOrDefault = end.GetValueOrDefault();
					if (valueOrDefault >= t && valueOrDefault <= t + within && game.Cause.Length > 0)
					{
						return (valueOrDefault, game.Cause);
					}
				}
			}
			return null;
		}

		internal bool GameOpenAt(DateTime t)
		{
			return _games.Any((GameIv g) => g.Start <= t && !g.End.HasValue);
		}

		internal string FactsAt(DateTime t0, DateTime t1, IReadOnlyList<DateTime>? endMarks = null)
		{
			LiveState? liveState = LiveBetween(t0.AddSeconds(-10.0), t0.AddSeconds(2.0), endMarks);
			GameIv gameIv = _games.LastOrDefault((GameIv g) => g.Start <= t0);
			string exe = gameIv.Exe;
			string text;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (exe == null || exe.Length <= 0)
			{
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAD();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAd());
				defaultInterpolatedStringHandler.AppendFormatted(gameIv.Exe);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(Z(gameIv.Start));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAE());
				DateTime? end = gameIv.End;
				string value = ((!end.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duQ() : (Z(end.GetValueOrDefault()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + gameIv.Cause));
				defaultInterpolatedStringHandler.AppendFormatted(value);
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			string value2 = text;
			RunIv runIv = _runs.FirstOrDefault((RunIv r) => r.Start <= t1 && (r.End ?? DateTime.MaxValue) >= t0.AddSeconds(-10.0));
			exe = runIv.Kind;
			string text2;
			if (exe == null || exe.Length <= 0)
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAe();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuX());
				defaultInterpolatedStringHandler.AppendFormatted(runIv.Kind);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(Z(runIv.Start));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAE());
				DateTime? end2 = runIv.End;
				string value3 = ((!end2.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duQ() : Z(end2.GetValueOrDefault()));
				defaultInterpolatedStringHandler.AppendFormatted(value3);
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			string value4 = text2;
			List<string> list = (from m in Wakes.Concat(Boots).Concat(endMarks ?? Array.Empty<DateTime>())
				where m >= t0.AddMinutes(-5.0) && m <= t1.AddMinutes(2.0)
				orderby m
				select m).Select(Z).ToList();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLB());
			defaultInterpolatedStringHandler.AppendFormatted(liveState?.Text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fzx());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler.AppendFormatted(value4);
			return defaultInterpolatedStringHandler.ToStringAndClear() + ((list.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAF() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			static string Z(DateTime u)
			{
				return u.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtR(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnK();
			}
		}
	}

	private const int TrimAboveBytes = 131072;

	private const int KeepLines = 1000;

	private static string? _pathOverride;

	private static readonly object Gate = new object();

	private static readonly object FileGate = new object();

	private static readonly List<(string Line, bool Durable)> Pending = new List<(string, bool)>();

	private static readonly AutoResetEvent Signal = new AutoResetEvent(initialState: false);

	private static Thread? _writer;

	private static string _lastLive = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private static long _handledMirror;

	private static readonly HashSet<string> WarnedWrite = new HashSet<string>(StringComparer.Ordinal);

	internal static bool Enabled { get; set; }

	internal static string PathOf
	{
		get
		{
			return _pathOverride ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGn());
		}
		set
		{
			_pathOverride = value;
		}
	}

	internal static long HandledMirrorTicks => Interlocked.Read(ref _handledMirror);

	internal static void SeenHandled(long ticks)
	{
		Interlocked.Exchange(ref _handledMirror, ticks);
	}

	internal static void ResetForTest()
	{
		lock (Gate)
		{
			Pending.Clear();
			_lastLive = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		Interlocked.Exchange(ref _handledMirror, 0L);
	}

	internal static string FormatLine(DateTime utc, string kind, params string[] fields)
	{
		return string.Concat(DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy(), CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc(), kind, string.Concat(fields.Select((string f) => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + Clean(f))));
		static string Clean(string s)
		{
			return (s ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Replace('|', '/').Replace('\r', ' ').Replace('\n', ' ');
		}
	}

	internal static string TuneField(string tune, int level)
	{
		if (tune.Length != 0)
		{
			return tune + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn() + level.ToString(CultureInfo.InvariantCulture);
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw();
	}

	internal static void NoteLive(string tune, int level, int vramKhz, string cardKey, string vendor, DateTime? atUtc = null)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
		defaultInterpolatedStringHandler.AppendFormatted(TuneField(tune, level));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		defaultInterpolatedStringHandler.AppendFormatted(vramKhz.ToString(CultureInfo.InvariantCulture));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		defaultInterpolatedStringHandler.AppendFormatted(cardKey);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		defaultInterpolatedStringHandler.AppendFormatted(vendor);
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		lock (Gate)
		{
			if (text == _lastLive)
			{
				return;
			}
			_lastLive = text;
		}
		Enqueue(FormatLine(atUtc ?? DateTime.UtcNow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oe(), TuneField(tune, level), vramKhz.ToString(CultureInfo.InvariantCulture), cardKey, vendor), durable: true);
	}

	internal static void NoteRun(bool start, string kind, bool result = false, DateTime? atUtc = null)
	{
		Enqueue(start ? FormatLine(atUtc ?? DateTime.UtcNow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN(), kind) : FormatLine(atUtc ?? DateTime.UtcNow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxO(), kind, result ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxo() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()), durable: true);
	}

	internal static void NoteGame(bool start, string exeOrCause, DateTime? atUtc = null)
	{
		Enqueue(FormatLine(atUtc ?? DateTime.UtcNow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), start ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxO(), exeOrCause), durable: false);
	}

	internal static void NoteBoot(DateTime? atUtc = null)
	{
		lock (Gate)
		{
			_lastLive = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		Enqueue(FormatLine(atUtc ?? DateTime.UtcNow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH(), Environment.ProcessId.ToString(CultureInfo.InvariantCulture), AppInfo.Version), durable: true);
	}

	internal static void NoteWake(string source, DateTime? atUtc = null)
	{
		lock (Gate)
		{
			_lastLive = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		Enqueue(FormatLine(atUtc ?? DateTime.UtcNow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bys(), source), durable: true);
	}

	internal static void NoteHandled(DateTime throughUtc)
	{
		SeenHandled(throughUtc.Ticks);
		Enqueue(FormatLine(DateTime.UtcNow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZD(), throughUtc.Ticks.ToString(CultureInfo.InvariantCulture)), durable: true);
	}

	private static void Enqueue(string line, bool durable)
	{
		if (!Enabled)
		{
			return;
		}
		lock (Gate)
		{
			Pending.Add((line, durable));
			if (_writer == null)
			{
				_writer = new Thread(WriterLoop)
				{
					IsBackground = true,
					Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGO(),
					Priority = ThreadPriority.BelowNormal
				};
				_writer.Start();
			}
		}
		Signal.Set();
	}

	internal static bool Flush(int timeoutMs)
	{
		long num = Environment.TickCount64 + timeoutMs;
		while (Environment.TickCount64 < num)
		{
			lock (Gate)
			{
				if (Pending.Count == 0)
				{
					return true;
				}
			}
			Signal.Set();
			Thread.Sleep(10);
		}
		lock (Gate)
		{
			return Pending.Count == 0;
		}
	}

	private static void WriterLoop()
	{
		while (true)
		{
			Signal.WaitOne(2000);
			(string, bool)[] array;
			lock (Gate)
			{
				array = Pending.ToArray();
			}
			if (array.Length == 0)
			{
				continue;
			}
			lock (FileGate)
			{
				try
				{
					WriteBatch(PathOf, array.Select(((string Line, bool Durable) b) => b.Line).ToList(), array.Any(((string Line, bool Durable) b) => b.Durable));
				}
				catch (Exception ex)
				{
					bool flag;
					lock (Gate)
					{
						flag = WarnedWrite.Add(ex.GetType().Name);
					}
					if (flag)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGo() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGP());
					}
				}
				lock (Gate)
				{
					Pending.RemoveRange(0, Math.Min(array.Length, Pending.Count));
				}
			}
		}
	}

	private static void WriteBatch(string path, List<string> lines, bool durable)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(path));
		byte[] bytes = Encoding.UTF8.GetBytes(string.Concat(lines.Select((string l) => l + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ())));
		using (FileStream fileStream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite, 4096, durable ? FileOptions.WriteThrough : FileOptions.None))
		{
			fileStream.Write(bytes, 0, bytes.Length);
			fileStream.Flush(durable);
		}
		if (new FileInfo(path).Length > 131072)
		{
			List<string> contents = TrimKeep(File.ReadAllLines(path), 1000);
			File.WriteAllLines(path, contents);
		}
	}

	internal static List<string> TrimKeep(IReadOnlyList<string> all, int keep)
	{
		if (all.Count <= keep)
		{
			return all.ToList();
		}
		int num = all.Count - keep;
		List<string> list = new List<string>();
		string[] array = new string[6]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZG(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGp(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGQ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGq(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGR(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGr()
		};
		foreach (string value in array)
		{
			int num2 = -1;
			for (int num3 = num - 1; num3 >= 0; num3--)
			{
				if (all[num3].Contains(value, StringComparison.Ordinal))
				{
					num2 = num3;
					break;
				}
			}
			if (num2 >= 0)
			{
				list.Add(all[num2]);
			}
		}
		list.Sort(string.CompareOrdinal);
		return list.Concat(all.Skip(num)).ToList();
	}

	internal static Timeline Load()
	{
		try
		{
			List<string> list;
			lock (FileGate)
			{
				string pathOf = PathOf;
				list = new List<string>();
				if (File.Exists(pathOf))
				{
					using FileStream stream = new FileStream(pathOf, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
					using StreamReader streamReader = new StreamReader(stream);
					for (string text = streamReader.ReadLine(); text != null; text = streamReader.ReadLine())
					{
						list.Add(text);
					}
				}
				lock (Gate)
				{
					list.AddRange(Pending.Select(((string Line, bool Durable) p) => p.Line));
				}
			}
			Timeline timeline = Timeline.Parse(list);
			if (timeline.HandledTicks > 0)
			{
				SeenHandled(timeline.HandledTicks);
			}
			return timeline;
		}
		catch (Exception ex)
		{
			return Timeline.Unreadable(ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
		}
	}

	internal static IReadOnlyList<string> Tail(int n)
	{
		try
		{
			lock (FileGate)
			{
				string pathOf = PathOf;
				if (!File.Exists(pathOf))
				{
					return new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGS() };
				}
				using FileStream stream = new FileStream(pathOf, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
				using StreamReader streamReader = new StreamReader(stream);
				List<string> list = new List<string>();
				for (string text = streamReader.ReadLine(); text != null; text = streamReader.ReadLine())
				{
					list.Add(text);
				}
				return list.Skip(Math.Max(0, list.Count - n)).ToList();
			}
		}
		catch (Exception ex)
		{
			return new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGs() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh() };
		}
	}
}
