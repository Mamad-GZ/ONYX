using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class RgbSupportCoverage
{
	internal sealed class Snapshot
	{
		internal string Role = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		internal string File = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		internal string FileStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		internal string Session = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		internal string Build = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		internal string CapturedUtc = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		internal long Bytes;

		internal int Records;

		internal int ParseErrors;

		internal int ManifestCount;

		internal bool LimitReached;

		internal bool ValidManifest;

		internal bool MissingFinalNewline;

		internal readonly Dictionary<string, long> Quality = new Dictionary<string, long>(StringComparer.Ordinal);

		internal readonly Dictionary<string, int> Observations = new Dictionary<string, int>(StringComparer.Ordinal);

		internal readonly Dictionary<string, int> FirstFailures = new Dictionary<string, int>(StringComparer.Ordinal);

		internal readonly Dictionary<string, int> LatestFailures = new Dictionary<string, int>(StringComparer.Ordinal);

		internal readonly Dictionary<string, long> FailureOccurrences = new Dictionary<string, long>(StringComparer.Ordinal);

		internal readonly Dictionary<string, SortedSet<string>> ReportedResults = new Dictionary<string, SortedSet<string>>(StringComparer.Ordinal);

		internal bool Partial
		{
			get
			{
				if (!(FileStatus != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eio()) && ValidManifest && ParseErrors == 0 && !LimitReached && !MissingFinalNewline)
				{
					return Quality.Any(delegate(KeyValuePair<string, long> p)
					{
						string key = p.Key;
						return !(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJM()) && !(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJp()) && p.Value > 0;
					});
				}
				return true;
			}
		}

		internal string Status
		{
			get
			{
				if (FileStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSs())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSs();
				}
				string fileStatus = FileStatus;
				if (fileStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eim() || fileStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiN() || ((fileStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ein()) ? true : false))
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km();
				}
				return Partial ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiY();
			}
		}
	}

	internal const int MaxSnapshotBytes = 8388608;

	internal const int MaxLineBytes = 32768;

	internal const int MaxRecords = 2048;

	internal static readonly string[] Categories = new string[13]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iN(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.io(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iP(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ip(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iQ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iq(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.@in(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iR(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iS(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iO(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.@is(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iT()
	};

	private static readonly string[] Counters = new string[10]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJL(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJl(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJM(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJm(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJN(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJn(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJO(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJo(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJP(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJp()
	};

	internal static Snapshot Read(string role, string file, string fileStatus, ReadOnlyMemory<byte> bytes, long sourceBytes = 0L)
	{
		Snapshot snapshot = new Snapshot
		{
			Role = role,
			File = file,
			FileStatus = fileStatus,
			Bytes = ((sourceBytes > 0) ? sourceBytes : bytes.Length)
		};
		string[] categories = Categories;
		foreach (string key in categories)
		{
			snapshot.Observations[key] = 0;
			Dictionary<string, int> firstFailures = snapshot.FirstFailures;
			int num2 = (snapshot.LatestFailures[key] = 0);
			int value = num2;
			firstFailures[key] = value;
			snapshot.FailureOccurrences[key] = 0L;
			snapshot.ReportedResults[key] = new SortedSet<string>(StringComparer.Ordinal);
		}
		categories = Counters;
		foreach (string key2 in categories)
		{
			snapshot.Quality[key2] = 0L;
		}
		if (bytes.Length > 8388608)
		{
			snapshot.LimitReached = true;
			return snapshot;
		}
		ReadOnlySpan<byte> span;
		int num3;
		if (bytes.Length != 0)
		{
			span = bytes.Span;
			num3 = ((span[span.Length - 1] != 10) ? 1 : 0);
		}
		else
		{
			num3 = 0;
		}
		snapshot.MissingFinalNewline = (byte)num3 != 0;
		int num4 = 0;
		while (num4 < bytes.Length)
		{
			if (snapshot.Records >= 2048)
			{
				snapshot.LimitReached = true;
				break;
			}
			span = bytes.Span;
			int num5 = num4;
			ReadOnlySpan<byte> span2 = span.Slice(num5, span.Length - num5);
			int num6 = span2.IndexOf<byte>(10);
			int num7 = ((num6 < 0) ? span2.Length : num6);
			ReadOnlyMemory<byte> utf8Json = bytes.Slice(num4, num7);
			num4 += num7 + ((num6 >= 0) ? 1 : 0);
			if (num7 == 0)
			{
				continue;
			}
			if (num7 == 1)
			{
				span = utf8Json.Span;
				if (span[0] == 13)
				{
					continue;
				}
			}
			snapshot.Records++;
			if (num7 > 32768)
			{
				snapshot.ParseErrors++;
				snapshot.LimitReached = true;
				continue;
			}
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(utf8Json, new JsonDocumentOptions
				{
					MaxDepth = 8
				});
				JsonElement rootElement = jsonDocument.RootElement;
				if (rootElement.ValueKind != JsonValueKind.Object)
				{
					snapshot.ParseErrors++;
					continue;
				}
				string text = String(rootElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq(), 32);
				if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiP())
				{
					snapshot.ManifestCount++;
					if (snapshot.ManifestCount != 1 || snapshot.Records != 1)
					{
						snapshot.ParseErrors++;
						snapshot.ValidManifest = false;
						continue;
					}
					snapshot.Session = String(rootElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF(), 128);
					snapshot.Build = String(rootElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eip(), 1024);
					snapshot.CapturedUtc = String(rootElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiQ(), 64);
					snapshot.ValidManifest = String(rootElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDS(), 16) == role && snapshot.Session.Length != 0 && snapshot.Build.Length != 0 && rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dM(), out var value2) && value2.ValueKind == JsonValueKind.Number && value2.TryGetInt32(out var value3) && value3 == 1 && DateTimeOffset.TryParse(snapshot.CapturedUtc, CultureInfo.InvariantCulture, DateTimeStyles.None, out var _);
					if (!snapshot.ValidManifest)
					{
						snapshot.ParseErrors++;
					}
					categories = Counters;
					foreach (string text2 in categories)
					{
						if (rootElement.TryGetProperty(text2, out var value4))
						{
							if (value4.ValueKind == JsonValueKind.Number && value4.TryGetInt64(out var value5) && value5 >= 0)
							{
								snapshot.Quality[text2] = value5;
							}
							else
							{
								snapshot.ParseErrors++;
							}
						}
					}
				}
				else
				{
					if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iW())
					{
						string key3 = String(rootElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eiq(), 32);
						if (!snapshot.Observations.ContainsKey(key3) || !rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cEs(), out var value6) || value6.ValueKind != JsonValueKind.String || (value6.GetString()?.Length ?? 0) <= 0)
						{
							continue;
						}
						snapshot.Observations[key3]++;
						categories = value6.GetString().Split(' ', StringSplitOptions.RemoveEmptyEntries);
						foreach (string text3 in categories)
						{
							if (!text3.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cto(), StringComparison.Ordinal))
							{
								continue;
							}
							int length = text3.Length;
							if (length <= 7 || length > 55)
							{
								continue;
							}
							string text4 = text3;
							if (text4.Substring(7, text4.Length - 7).All(delegate(char c)
							{
								switch (c)
								{
								case '-':
								case '0':
								case '1':
								case '2':
								case '3':
								case '4':
								case '5':
								case '6':
								case '7':
								case '8':
								case '9':
								case 'A':
								case 'B':
								case 'C':
								case 'D':
								case 'E':
								case 'F':
								case 'G':
								case 'H':
								case 'I':
								case 'J':
								case 'K':
								case 'L':
								case 'M':
								case 'N':
								case 'O':
								case 'P':
								case 'Q':
								case 'R':
								case 'S':
								case 'T':
								case 'U':
								case 'V':
								case 'W':
								case 'X':
								case 'Y':
								case 'Z':
								case '_':
								case 'a':
								case 'b':
								case 'c':
								case 'd':
								case 'e':
								case 'f':
								case 'g':
								case 'h':
								case 'i':
								case 'j':
								case 'k':
								case 'l':
								case 'm':
								case 'n':
								case 'o':
								case 'p':
								case 'q':
								case 'r':
								case 's':
								case 't':
								case 'u':
								case 'v':
								case 'w':
								case 'x':
								case 'y':
								case 'z':
									return true;
								default:
									return false;
								}
							}))
							{
								SortedSet<string> sortedSet = snapshot.ReportedResults[key3];
								if (sortedSet.Count < 32)
								{
									text4 = text3;
									sortedSet.Add(text4.Substring(7, text4.Length - 7));
								}
							}
						}
						continue;
					}
					if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iw() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iX()) ? true : false))
					{
						string key4 = String(rootElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eiq(), 32);
						if (!rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cEs(), out var value7) || value7.ValueKind != JsonValueKind.String || string.IsNullOrEmpty(value7.GetString()) || !rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiR(), out var value8) || value8.ValueKind != JsonValueKind.Number || !value8.TryGetInt64(out var value9) || value9 <= 0)
						{
							snapshot.ParseErrors++;
						}
						else if (snapshot.Observations.ContainsKey(key4))
						{
							if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iw())
							{
								snapshot.FirstFailures[key4]++;
								continue;
							}
							snapshot.LatestFailures[key4]++;
							long num8 = snapshot.FailureOccurrences[key4];
							snapshot.FailureOccurrences[key4] = ((value9 > long.MaxValue - num8) ? long.MaxValue : (num8 + value9));
						}
					}
					else if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iu()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iV()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ix()))
					{
						snapshot.ParseErrors++;
					}
				}
			}
			catch (JsonException)
			{
				snapshot.ParseErrors++;
			}
		}
		if (snapshot.ManifestCount != 1)
		{
			snapshot.ValidManifest = false;
		}
		return snapshot;
	}

	private static string String(JsonElement row, string name, int max)
	{
		if (!row.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		string text = value.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (text.Length > max)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return text;
	}

	internal static void Write(Stream output, IReadOnlyList<Snapshot> sources)
	{
		using Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(output, new JsonWriterOptions
		{
			Indented = true
		});
		utf8JsonWriter.WriteStartObject();
		utf8JsonWriter.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dM(), 1);
		utf8JsonWriter.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy(), Status(sources));
		utf8JsonWriter.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cdw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eir());
		utf8JsonWriter.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eis());
		utf8JsonWriter.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eit());
		utf8JsonWriter.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eiu());
		utf8JsonWriter.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eiv());
		utf8JsonWriter.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eiw());
		utf8JsonWriter.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eix());
		WriteSources(utf8JsonWriter, sources);
		utf8JsonWriter.WriteEndObject();
		utf8JsonWriter.Flush();
	}

	private static string Status(IReadOnlyList<Snapshot> sources)
	{
		if (sources.All((Snapshot s) => s.Status == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSs()))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSs();
		}
		if (sources.All(delegate(Snapshot s)
		{
			string status = s.Status;
			return (status == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSs() || status == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km()) ? true : false;
		}))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km();
		}
		Snapshot snapshot = sources.FirstOrDefault((Snapshot s) => s.Role == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEY());
		if (!sources.Any((Snapshot s) => s.Status != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiY()) && snapshot != null && !snapshot.Observations.Any((KeyValuePair<string, int> p) => p.Value == 0))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiY();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cy();
	}

	internal static void WriteSources(Utf8JsonWriter writer, IReadOnlyList<Snapshot> sources)
	{
		writer.WriteStartArray(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eiy());
		foreach (Snapshot source in sources)
		{
			writer.WriteStartObject();
			writer.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDS(), source.Role);
			writer.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiZ(), source.File);
			writer.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eiz(), source.FileStatus);
			writer.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy(), source.Status);
			writer.WriteBoolean(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJA(), source.ValidManifest);
			writer.WriteBoolean(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJa(), value: false);
			writer.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF(), source.Session);
			writer.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eip(), source.Build);
			writer.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiQ(), source.CapturedUtc);
			writer.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJb());
			writer.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJc());
			writer.WriteStartObject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJD());
			writer.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJd(), source.Bytes);
			writer.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJE(), source.Records);
			writer.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJe(), source.ParseErrors);
			writer.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJF(), source.ManifestCount);
			writer.WriteBoolean(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJf(), source.LimitReached);
			writer.WriteBoolean(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJG(), source.MissingFinalNewline);
			foreach (KeyValuePair<string, long> item in source.Quality)
			{
				writer.WriteNumber(item.Key, item.Value);
			}
			writer.WriteEndObject();
			writer.WriteStartArray(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJg());
			string[] categories = Categories;
			foreach (string text in categories)
			{
				int num = source.Observations[text];
				writer.WriteStartObject();
				writer.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eiq(), text);
				string propertyName = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy();
				string value = ((num == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJH() : (source.ValidManifest ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiY() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cy()));
				writer.WriteString(propertyName, value);
				writer.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJh(), num);
				writer.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJI(), source.FirstFailures[text]);
				writer.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJi(), source.LatestFailures[text]);
				writer.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJJ(), source.FailureOccurrences[text]);
				writer.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJK());
				writer.WriteStartArray(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJk());
				foreach (string item2 in source.ReportedResults[text])
				{
					writer.WriteStringValue(item2);
				}
				writer.WriteEndArray();
				writer.WriteEndObject();
			}
			writer.WriteEndArray();
			writer.WriteEndObject();
		}
		writer.WriteEndArray();
	}
}
