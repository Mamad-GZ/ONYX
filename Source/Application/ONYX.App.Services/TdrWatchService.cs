using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class TdrWatchService
{
	internal sealed record EvidenceRead(List<TdrHit> Hits, List<DateTime> WakesUtc, List<DateTime> BootsUtc, List<DateTime> DriverInstallsUtc, bool Truncated, DateTime? OldestReachedUtc, int Scanned, string? Error)
	{
		internal static EvidenceRead Failed(string why)
		{
			return new EvidenceRead(new List<TdrHit>(), new List<DateTime>(), new List<DateTime>(), new List<DateTime>(), Truncated: false, null, 0, why);
		}

		internal static EvidenceRead Of(IEnumerable<TdrHit> hits, IEnumerable<DateTime>? wakes = null, IEnumerable<DateTime>? boots = null, IEnumerable<DateTime>? installs = null)
		{
			return new EvidenceRead(hits.ToList(), (wakes ?? Array.Empty<DateTime>()).ToList(), (boots ?? Array.Empty<DateTime>()).ToList(), (installs ?? Array.Empty<DateTime>()).ToList(), Truncated: false, null, 0, null);
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNb());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNC());
			builder.Append(Hits);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNc());
			builder.Append(WakesUtc);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GND());
			builder.Append(BootsUtc);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNd());
			builder.Append(DriverInstallsUtc);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erh());
			builder.Append(Truncated.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNE());
			builder.Append(OldestReachedUtc.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNe());
			builder.Append(Scanned.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QM());
			builder.Append((object?)Error);
			return true;
		}
	}

	internal enum GpuEvidence
	{
		None,
		Reset,
		Fault
	}

	internal enum TdrKind
	{
		Reset,
		Disabled,
		AppBlocked,
		NvidiaError
	}

	internal sealed record TdrHit(DateTime WhenUtc, TdrKind Kind, int EventId, string Subject, string Vendor)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNF());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNf());
			builder.Append(WhenUtc.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ck());
			builder.Append(Kind.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNG());
			builder.Append(EventId.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNg());
			builder.Append((object?)Subject);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUD());
			builder.Append((object?)Vendor);
			return true;
		}
	}

	internal sealed record AppReset(DateTime WhenUtc, string Hr, string Where)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNH());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNf());
			builder.Append(WhenUtc.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNh());
			builder.Append((object?)Hr);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbR());
			builder.Append((object?)Where);
			return true;
		}
	}

	internal const string Query = "*[System[(Provider[@Name='Display'] and (EventID=4101 or EventID=4109 or EventID=4113)) or (Provider[@Name='nvlddmkm'] and (Level=1 or Level=2 or Level=3))]]";

	internal const string EvidenceQuery = "*[System[(Provider[@Name='Display'] and (EventID=4101 or EventID=4109 or EventID=4113)) or (Provider[@Name='nvlddmkm'] and (Level=1 or Level=2 or Level=3)) or (Provider[@Name='Microsoft-Windows-Power-Troubleshooter'] and EventID=1) or (Provider[@Name='Microsoft-Windows-Kernel-General'] and EventID=12) or (Provider[@Name='Microsoft-Windows-UserPnp'] and (EventID=20001 or EventID=20003))]]";

	internal const string JudgedElsewhere = "  — this line only lists the records; the crash rule judges each one by what of ours was live at its own time";

	internal static string AppResetsPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOx());

	internal static EvidenceRead ReadEvidence(string path, PathType type, DateTime fromUtc, DateTime toUtc, int max = 2000, int scanCap = 4000)
	{
		List<TdrHit> list = new List<TdrHit>();
		List<DateTime> list2 = new List<DateTime>();
		List<DateTime> list3 = new List<DateTime>();
		List<DateTime> list4 = new List<DateTime>();
		int num = 0;
		DateTime? oldestReachedUtc = null;
		bool truncated = false;
		try
		{
			using EventLogReader eventLogReader = new EventLogReader(new EventLogQuery(path, type, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBW())
			{
				ReverseDirection = true
			});
			int num2 = 0;
			for (EventRecord eventRecord = eventLogReader.ReadEvent(); eventRecord != null; eventRecord = eventLogReader.ReadEvent())
			{
				using (eventRecord)
				{
					if (++num > scanCap || num2 >= max)
					{
						truncated = true;
						break;
					}
					DateTime? dateTime;
					try
					{
						dateTime = eventRecord.TimeCreated?.ToUniversalTime();
					}
					catch
					{
						goto end_IL_0055;
					}
					if (dateTime.HasValue)
					{
						DateTime valueOrDefault = dateTime.GetValueOrDefault();
						if (valueOrDefault < fromUtc - TimeSpan.FromMinutes(10.0))
						{
							break;
						}
						oldestReachedUtc = valueOrDefault;
						if (!(valueOrDefault < fromUtc) && !(valueOrDefault > toUtc))
						{
							string xml;
							try
							{
								xml = eventRecord.ToXml();
							}
							catch
							{
								goto end_IL_0055;
							}
							string providerName = eventRecord.ProviderName;
							if (!(providerName == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOT()))
							{
								if (!(providerName == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOt()))
								{
									if (providerName == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOU())
									{
										list4.Add(valueOrDefault);
										num2++;
									}
									else
									{
										TdrHit tdrHit;
										try
										{
											tdrHit = FromXml(xml);
										}
										catch
										{
											tdrHit = null;
										}
										if ((object)tdrHit != null)
										{
											list.Add(tdrHit);
											num2++;
										}
									}
								}
								else
								{
									DateTime? dateTime2 = WakeDiagnosticsService.BootUtcOf(xml);
									if (dateTime2.HasValue)
									{
										DateTime valueOrDefault2 = dateTime2.GetValueOrDefault();
										list3.Add(valueOrDefault2);
										num2++;
									}
								}
							}
							else
							{
								DateTime? dateTime3 = WakeDiagnosticsService.WakeUtcOf(xml);
								if (dateTime3.HasValue)
								{
									DateTime valueOrDefault3 = dateTime3.GetValueOrDefault();
									list2.Add(valueOrDefault3);
									num2++;
								}
							}
						}
					}
					end_IL_0055:;
				}
			}
			list.Sort((TdrHit a, TdrHit b) => a.WhenUtc.CompareTo(b.WhenUtc));
			list2.Sort();
			list3.Sort();
			list4.Sort();
			return new EvidenceRead(list, list2, list3, list4, truncated, oldestReachedUtc, num, null);
		}
		catch (Exception ex)
		{
			return new EvidenceRead(list, list2, list3, list4, truncated, oldestReachedUtc, num, ex.GetType().Name);
		}
	}

	internal static GpuEvidence ClassifyEvidence(TdrHit h, string tunedVendor)
	{
		switch (h.Kind)
		{
		case TdrKind.Reset:
		case TdrKind.Disabled:
		{
			string vendor = h.Vendor;
			if ((vendor == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL() || ((vendor == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR()) ? true : false)) && (tunedVendor.Length == 0 || h.Vendor == tunedVendor))
			{
				return GpuEvidence.Reset;
			}
			break;
		}
		case TdrKind.NvidiaError:
			if ((tunedVendor == null || tunedVendor.Length != 0) && (!(tunedVendor == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()) || 1 == 0))
			{
				break;
			}
			if (!h.Subject.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOu(), StringComparison.OrdinalIgnoreCase))
			{
				if (!MeasuredFaultSubject(h.Subject))
				{
					return GpuEvidence.None;
				}
				return GpuEvidence.Fault;
			}
			return GpuEvidence.Reset;
		}
		return GpuEvidence.None;
	}

	internal static bool MeasuredFaultSubject(string subject)
	{
		if (!subject.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOV(), StringComparison.Ordinal) && !subject.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOv(), StringComparison.Ordinal))
		{
			return subject.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOW(), StringComparison.Ordinal);
		}
		return true;
	}

	internal static string VendorOf(string driver)
	{
		string text = driver.Trim().ToLowerInvariant();
		if (text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dX(), StringComparison.Ordinal))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL();
		}
		if (text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dx(), StringComparison.Ordinal) || text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOw(), StringComparison.Ordinal))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR();
		}
		if (text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYp(), StringComparison.Ordinal) || text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dos(), StringComparison.Ordinal))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYQ();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	internal static TdrHit? FromXml(string xml)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		string text5 = xmlDocument.GetElementsByTagName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkO()).Cast<XmlNode>().FirstOrDefault()?.Attributes?[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfX()]?.Value ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string s = xmlDocument.GetElementsByTagName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkP()).Cast<XmlNode>().FirstOrDefault()?.InnerText ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string s2 = xmlDocument.GetElementsByTagName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eko()).Cast<XmlNode>().FirstOrDefault()?.Attributes?[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbQ()]?.Value ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (!int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return null;
		}
		if (!DateTime.TryParse(s2, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result2))
		{
			return null;
		}
		List<string> list = (from XmlNode n in xmlDocument.GetElementsByTagName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekq())
			select n.InnerText).ToList();
		string text6 = ((list.Count > 0) ? list[0].Trim() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (text5.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOX(), StringComparison.OrdinalIgnoreCase))
		{
			return result switch
			{
				4101 => new TdrHit(result2, TdrKind.Reset, result, text6, VendorOf(text6)), 
				4113 => new TdrHit(result2, TdrKind.Disabled, result, text6, VendorOf(text6)), 
				4109 => new TdrHit(result2, TdrKind.AppBlocked, result, text6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), 
				_ => null, 
			};
		}
		if (text5.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYO(), StringComparison.OrdinalIgnoreCase))
		{
			string text7 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list.Where((string text4) => text4.Length > 0 && !text4.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNI(), StringComparison.OrdinalIgnoreCase)));
			return new TdrHit(result2, TdrKind.NvidiaError, result, (text7.Length <= 80) ? text7 : text7.Substring(0, 80), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL());
		}
		return null;
	}

	internal static List<TdrHit> Read(string path, PathType type, DateTime sinceUtc, int max = 16)
	{
		return ReadSince(path, type, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBv(), sinceUtc, max).Select(delegate(string x)
		{
			try
			{
				return FromXml(x);
			}
			catch
			{
				return (TdrHit)null;
			}
		}).OfType<TdrHit>().ToList();
	}

	internal static List<string> ReadSince(string path, PathType type, string query, DateTime sinceUtc, int max)
	{
		using EventLogReader eventLogReader = new EventLogReader(new EventLogQuery(path, type, query)
		{
			ReverseDirection = true
		});
		List<string> list = new List<string>(4);
		int num = 0;
		for (EventRecord eventRecord = eventLogReader.ReadEvent(); eventRecord != null; eventRecord = eventLogReader.ReadEvent())
		{
			using (eventRecord)
			{
				if (++num > 256 || list.Count >= max)
				{
					break;
				}
				try
				{
					DateTime? dateTime = eventRecord.TimeCreated?.ToUniversalTime();
					if (!dateTime.HasValue)
					{
						goto end_IL_0049;
					}
					if (dateTime < sinceUtc - TimeSpan.FromMinutes(10.0))
					{
						break;
					}
					if (!(dateTime < sinceUtc))
					{
						list.Add(eventRecord.ToXml());
					}
					end_IL_0049:;
				}
				catch
				{
				}
				continue;
			}
		}
		return list;
	}

	private static string Z(DateTime utc)
	{
		return utc.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zs(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnK();
	}

	internal static void NoteAppObservedReset(int hr, string where)
	{
		try
		{
			string appResetsPath = AppResetsPath;
			Directory.CreateDirectory(Path.GetDirectoryName(appResetsPath));
			File.AppendAllText(appResetsPath, FormatAppReset(DateTime.UtcNow, hr, where) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ());
			if (new FileInfo(appResetsPath).Length > 16384)
			{
				string[] array = File.ReadAllLines(appResetsPath);
				File.WriteAllLines(appResetsPath, array.Skip(Math.Max(0, array.Length - 64)));
			}
		}
		catch
		{
		}
	}

	internal static string FormatAppReset(DateTime utc, int hr, string where)
	{
		return utc.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOY() + hr.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + where.Replace('|', '/');
	}

	internal static List<AppReset> ParseAppResets(IEnumerable<string> lines, DateTime sinceUtc)
	{
		List<AppReset> list = new List<AppReset>();
		foreach (string line in lines)
		{
			string[] array = line.Split('|');
			if (array.Length >= 3 && DateTime.TryParse(array[0], CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result) && !(result < sinceUtc))
			{
				list.Add(new AppReset(result, array[1], array[2]));
			}
		}
		list.Sort((AppReset a, AppReset b) => b.WhenUtc.CompareTo(a.WhenUtc));
		return list;
	}

	internal static List<AppReset> ReadAppResets(DateTime sinceUtc)
	{
		try
		{
			string appResetsPath = AppResetsPath;
			return File.Exists(appResetsPath) ? ParseAppResets(File.ReadAllLines(appResetsPath), sinceUtc) : new List<AppReset>();
		}
		catch
		{
			return new List<AppReset>();
		}
	}

	internal static string Summarize(IReadOnlyList<TdrHit> hits, TimeSpan window, IReadOnlyList<AppReset>? appResets = null)
	{
		string text = window.TotalHours.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), CultureInfo.InvariantCulture);
		IReadOnlyList<AppReset> readOnlyList = appResets ?? Array.Empty<AppReset>();
		string text2;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (readOnlyList.Count != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOy());
			defaultInterpolatedStringHandler.AppendFormatted(readOnlyList.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOZ());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), readOnlyList.Take(6).Select(delegate(AppReset a)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(7, 3);
				defaultInterpolatedStringHandler3.AppendFormatted(Z(a.WhenUtc));
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNi());
				defaultInterpolatedStringHandler3.AppendFormatted(a.Hr);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				defaultInterpolatedStringHandler3.AppendFormatted(a.Where);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				return defaultInterpolatedStringHandler3.ToStringAndClear();
			}));
		}
		else
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		string text3 = text2;
		if (hits.Count == 0 && readOnlyList.Count == 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOz() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoA();
		}
		if (hits.Count == 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eoa() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoA() + text3;
		}
		List<TdrHit> list = hits.Where((TdrHit h) => (uint)h.Kind <= 1u).ToList();
		int num = list.Count((TdrHit h) => h.Vendor.Length > 0);
		int num2 = list.Count - num;
		int num3 = hits.Count((TdrHit h) => h.Kind == TdrKind.AppBlocked);
		int num4 = hits.Count((TdrHit h) => h.Kind == TdrKind.NvidiaError);
		int num5 = NvidiaTdrClusters(hits);
		string[] array = new string[8];
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoB());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eob());
		array[0] = defaultInterpolatedStringHandler.ToStringAndClear();
		string text4;
		if (num5 <= 0)
		{
			text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler.AppendFormatted(num5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoC());
			text4 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		array[1] = text4;
		string text5;
		if (num2 <= 0)
		{
			text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eoc());
			text5 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		array[2] = text5;
		string text6;
		if (num3 <= 0)
		{
			text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler.AppendFormatted(num3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoD());
			text6 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		array[3] = text6;
		string text7;
		if (num4 <= 0)
		{
			text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler.AppendFormatted(num4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eod());
			text7 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		array[4] = text7;
		array[5] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoE();
		array[6] = text;
		array[7] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eoe();
		return string.Concat(string.Concat(array), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), hits.Select(delegate(TdrHit h)
		{
			string text8 = Z(h.WhenUtc);
			string text9;
			switch (h.Kind)
			{
			case TdrKind.Reset:
				text9 = h.Subject + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + ((h.Vendor.Length > 0) ? h.Vendor : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNJ()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNj();
				break;
			case TdrKind.Disabled:
				text9 = h.Subject + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + ((h.Vendor.Length > 0) ? h.Vendor : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNJ()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNK();
				break;
			case TdrKind.AppBlocked:
				text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNk() + h.Subject + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNL();
				break;
			default:
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(18, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNl());
				defaultInterpolatedStringHandler2.AppendFormatted(h.EventId.ToString(CultureInfo.InvariantCulture));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiD());
				defaultInterpolatedStringHandler2.AppendFormatted(h.Subject);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
				text9 = defaultInterpolatedStringHandler2.ToStringAndClear();
				break;
			}
			}
			return text8 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + text9;
		})), text3);
	}

	internal static int NvidiaTdrClusters(IEnumerable<TdrHit> hits)
	{
		int num = 0;
		DateTime? dateTime = null;
		using IEnumerator<TdrHit> enumerator = (from h in hits
			where h.Kind == TdrKind.NvidiaError && h.Subject.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOu(), StringComparison.OrdinalIgnoreCase)
			orderby h.WhenUtc
			select h).GetEnumerator();
		TdrHit current;
		for (; enumerator.MoveNext(); dateTime = current.WhenUtc)
		{
			current = enumerator.Current;
			if (dateTime.HasValue)
			{
				DateTime valueOrDefault = dateTime.GetValueOrDefault();
				if (!((current.WhenUtc - valueOrDefault).TotalSeconds > 30.0))
				{
					continue;
				}
			}
			num++;
		}
		return num;
	}

	internal static (bool Warn, string Text) Line(IReadOnlyList<TdrHit> hits, TimeSpan window, string liveProfile, string liveDetail, IReadOnlyList<AppReset>? appResets = null)
	{
		string text = Summarize(hits, window, appResets);
		if (hits.Count == 0 && (appResets == null || appResets.Count == 0))
		{
			return (Warn: false, Text: text);
		}
		if (hits.Count == 0)
		{
			return (Warn: true, Text: text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoF());
		}
		string text2;
		if (liveProfile.Length <= 0)
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eof();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoG());
			defaultInterpolatedStringHandler.AppendFormatted(liveProfile);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adC());
			defaultInterpolatedStringHandler.AppendFormatted(liveDetail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return (Warn: true, Text: text + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eog());
	}

	public static void LogRecent(AgentSettingsService settings, TimeSpan window)
	{
		try
		{
			DateTime sinceUtc = DateTime.UtcNow - window;
			var (flag, message) = Line(Read(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uW(), PathType.LogName, sinceUtc), window, settings.Settings.GpuTuneLiveProfile, settings.Settings.GpuTuneLiveDetail, ReadAppResets(sinceUtc));
			if (flag)
			{
				LogService.Warn(message);
			}
			else
			{
				LogService.Info(message);
			}
		}
		catch (UnauthorizedAccessException)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EoH());
		}
		catch (Exception ex2)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eoh() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}
}
