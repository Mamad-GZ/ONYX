using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class TimeplayDailySummary
{
	public sealed record Day(string Date, long Seconds, string Status, bool Today)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNY());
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
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNy());
			builder.Append((object?)Date);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erB());
			builder.Append(Seconds.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExN());
			builder.Append((object?)Status);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNZ());
			builder.Append(Today.ToString());
			return true;
		}
	}

	public sealed record Week(string StartDate, string EndDate, IReadOnlyList<Day> Days, long TotalSeconds, int CompleteDays, double? AverageSeconds, string? MostDate, string? LeastDate, string? TopGame)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNz());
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
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnA());
			builder.Append((object?)StartDate);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gna());
			builder.Append((object?)EndDate);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EnI());
			builder.Append(Days);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnB());
			builder.Append(TotalSeconds.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnb());
			builder.Append(CompleteDays.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnC());
			builder.Append(AverageSeconds.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnc());
			builder.Append((object?)MostDate);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnD());
			builder.Append((object?)LeastDate);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnd());
			builder.Append((object?)TopGame);
			return true;
		}
	}

	public sealed record Snapshot(string TimeZone, string UpdatedUtc, int WeekStartsOn, int SkippedSessions, Week Current, Week Previous)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgE());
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
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnE());
			builder.Append((object?)TimeZone);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gne());
			builder.Append((object?)UpdatedUtc);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnF());
			builder.Append(WeekStartsOn.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnf());
			builder.Append(SkippedSessions.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnG());
			builder.Append(Current);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gng());
			builder.Append(Previous);
			return true;
		}
	}

	private sealed record Window(string Game, DateTimeOffset Start, DateTimeOffset End)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnH());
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
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gnh());
			builder.Append((object?)Game);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlO());
			builder.Append(Start.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVv());
			builder.Append(End.ToString());
			return true;
		}
	}

	public static Snapshot Build(IEnumerable<PerfSessionDto> sessions, PerfSessionDto? active, DateTimeOffset now, TimeZoneInfo zone, DayOfWeek firstDay)
	{
		now = now.ToUniversalTime();
		Dictionary<string, Window> dictionary = new Dictionary<string, Window>(StringComparer.OrdinalIgnoreCase);
		int num = 0;
		foreach (PerfSessionDto item in sessions.Concat((active == null) ? ((IEnumerable<PerfSessionDto>)Array.Empty<PerfSessionDto>()) : ((IEnumerable<PerfSessionDto>)new PerfSessionDto[1] { active })))
		{
			if (item == null || string.IsNullOrWhiteSpace(item.GameName) || !DateTimeOffset.TryParse(item.StartedAt, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result))
			{
				num++;
			}
			else if (item.DurationSeconds > 0 && !(result >= now))
			{
				DateTimeOffset dateTimeOffset;
				try
				{
					dateTimeOffset = result.AddSeconds(item.DurationSeconds);
				}
				catch (ArgumentOutOfRangeException)
				{
					num++;
					continue;
				}
				if (dateTimeOffset > now)
				{
					dateTimeOffset = now;
				}
				string key = item.GameName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + result.UtcTicks.ToString(CultureInfo.InvariantCulture);
				if (!dictionary.TryGetValue(key, out var value) || dateTimeOffset > value.End)
				{
					dictionary[key] = new Window(item.GameName, result, dateTimeOffset);
				}
			}
		}
		DateTime today = TimeZoneInfo.ConvertTime(now, zone).Date;
		DateTime date2 = today.AddDays(-((7 + today.DayOfWeek - firstDay) % 7));
		Window[] rows = dictionary.Values.ToArray();
		DateTime? firstRetainedDay = ((rows.Length == 0) ? null : new DateTime?(TimeZoneInfo.ConvertTime(rows.Min((Window x) => x.Start), zone).Date));
		return new Snapshot(zone.Id, now.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy()), (int)firstDay, num, MakeWeek(date2), MakeWeek(date2.AddDays(-7.0)));
		Week MakeWeek(DateTime date)
		{
			List<Day> list = new List<Day>(7);
			Dictionary<string, long> dictionary2 = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
			DateTime dateTime;
			long num2;
			string text;
			string status;
			for (int i = 0; i < 7; status = text, list.Add(new Day(IsoDate(dateTime), num2, status, dateTime == today)), i++)
			{
				dateTime = date.AddDays(i);
				DateTimeOffset dateTimeOffset2 = MidnightUtc(dateTime, zone);
				DateTimeOffset dateTimeOffset3 = MidnightUtc(dateTime.AddDays(1.0), zone);
				if (dateTimeOffset3 > now)
				{
					dateTimeOffset3 = now;
				}
				num2 = 0L;
				if (dateTimeOffset2 < dateTimeOffset3)
				{
					Window[] array = rows;
					foreach (Window window in array)
					{
						DateTimeOffset dateTimeOffset4 = ((window.Start > dateTimeOffset2) ? window.Start : dateTimeOffset2);
						DateTimeOffset dateTimeOffset5 = ((window.End < dateTimeOffset3) ? window.End : dateTimeOffset3);
						long num3 = ((dateTimeOffset5 > dateTimeOffset4) ? ((long)(dateTimeOffset5 - window.Start).TotalSeconds - (long)(dateTimeOffset4 - window.Start).TotalSeconds) : 0);
						if (num3 > 0)
						{
							num2 += num3;
							dictionary2[window.Game] = dictionary2.GetValueOrDefault(window.Game) + num3;
						}
					}
				}
				if (!(dateTime > today))
				{
					if (firstRetainedDay.HasValue)
					{
						DateTime value2 = dateTime;
						DateTime? dateTime2 = firstRetainedDay;
						if (!(value2 < dateTime2))
						{
							if (!(dateTime == today))
							{
								value2 = dateTime;
								DateTime? dateTime3 = firstRetainedDay;
								if (!(value2 == dateTime3))
								{
									text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZ();
									continue;
								}
							}
							text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pn();
							continue;
						}
					}
					text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();
				}
				else
				{
					text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.beV();
				}
			}
			Day[] array2 = list.Where((Day d) => d.Status == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZ()).ToArray();
			return new Week(IsoDate(date), IsoDate(date.AddDays(6.0)), list, list.Sum((Day d) => d.Seconds), array2.Length, (array2.Length == 0) ? null : new double?(array2.Average((Day d) => d.Seconds)), array2.OrderByDescending((Day d) => d.Seconds).FirstOrDefault()?.Date, array2.OrderBy((Day d) => d.Seconds).FirstOrDefault()?.Date, dictionary2.OrderByDescending((KeyValuePair<string, long> g) => g.Value).ThenBy<KeyValuePair<string, long>, string>((KeyValuePair<string, long> g) => g.Key, StringComparer.OrdinalIgnoreCase).FirstOrDefault()
				.Key);
		}
	}

	private static string IsoDate(DateTime date)
	{
		return date.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUL(), CultureInfo.InvariantCulture);
	}

	private static DateTimeOffset MidnightUtc(DateTime date, TimeZoneInfo zone)
	{
		DateTime dateTime = DateTime.SpecifyKind(date.Date, DateTimeKind.Unspecified);
		while (zone.IsInvalidTime(dateTime))
		{
			dateTime = dateTime.AddMinutes(1.0);
		}
		TimeSpan offset = (zone.IsAmbiguousTime(dateTime) ? zone.GetAmbiguousTimeOffsets(dateTime).Max() : zone.GetUtcOffset(dateTime));
		return new DateTimeOffset(dateTime, offset).ToUniversalTime();
	}
}
