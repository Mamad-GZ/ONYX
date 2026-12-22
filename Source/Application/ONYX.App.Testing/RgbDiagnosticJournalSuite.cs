using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using ONYX.App.Services;
using ONYX.Rgb;
using ONYX.Rgb.Testing;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

public sealed class RgbDiagnosticJournalSuite : IRgbSelftestSuite
{
	private sealed class Files : IDisposable
	{
		private readonly string _parent = System.IO.Path.GetFullPath(System.IO.Path.GetTempPath()).TrimEnd(System.IO.Path.DirectorySeparatorChar);

		private readonly string _name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIK() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co());

		public string Root { get; }

		public Files()
		{
			Root = System.IO.Path.Combine(_parent, _name);
			System.IO.Directory.CreateDirectory(Root);
		}

		public string Path(string relative)
		{
			return System.IO.Path.Combine(Root, relative);
		}

		public string Directory(string relative)
		{
			string text = Path(relative);
			System.IO.Directory.CreateDirectory(text);
			return text;
		}

		public string JournalPath()
		{
			return Path(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.it());
		}

		public void Dispose()
		{
			string fullPath = System.IO.Path.GetFullPath(Root);
			string b = System.IO.Path.Combine(_parent, _name);
			if (string.Equals(fullPath, b, StringComparison.OrdinalIgnoreCase))
			{
				ReadOnlySpan<char> readOnlySpan = _parent;
				char reference = System.IO.Path.DirectorySeparatorChar;
				if (fullPath.StartsWith(string.Concat(readOnlySpan, new ReadOnlySpan<char>(ref reference)), StringComparison.OrdinalIgnoreCase))
				{
					if (System.IO.Directory.Exists(fullPath))
					{
						System.IO.Directory.Delete(fullPath, recursive: true);
					}
					return;
				}
			}
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIb());
		}
	}

	private static readonly DateTime Epoch = new DateTime(2026, 10, 7, 0, 0, 0, DateTimeKind.Utc);

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJG();

	public int Order => 83;

	public RgbHostKind Host => RgbHostKind.App;

	public void Run(RgbTest t)
	{
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJg(), delegate
		{
			Retention(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv(), delegate
		{
			State(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJH(), delegate
		{
			StatusRemoval(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJh(), delegate
		{
			AtomicStatus(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSB(), delegate
		{
			Sessions(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJI(), delegate
		{
			BoundedJson(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sv(), delegate
		{
			DiskFailure(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJb(), delegate
		{
			Export(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJi(), delegate
		{
			ExportRotationThreshold(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJJ(), delegate
		{
			ExportUnavailable(t);
		});
	}

	private static void Case(RgbTest t, string name, Action action)
	{
		try
		{
			action();
		}
		catch (Exception ex)
		{
			t.Check(name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhL(), ok: false, ex.GetType().Name);
		}
	}

	private static RgbDiagnosticJournal Journal(string directory, string session, string role = "app", string build = "fixture-build")
	{
		return new RgbDiagnosticJournal(directory, role, build, manual: true, () => Epoch, session);
	}

	private static List<JsonElement> ReadJournal(string path)
	{
		return ParseLines(File.ReadAllText(path));
	}

	private static List<JsonElement> ParseLines(string text)
	{
		return text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(delegate(string line)
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(line);
			return jsonDocument.RootElement.Clone();
		}).ToList();
	}

	private static string Kind(JsonElement e)
	{
		return e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq()).GetString();
	}

	private static string Text(JsonElement e)
	{
		return e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cEs()).GetString();
	}

	private static JsonElement Manifest(string path)
	{
		return ReadJournal(path).Single((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiP());
	}

	private static void Retention(RgbTest t)
	{
		using Files files = new Files();
		using RgbDiagnosticJournal rgbDiagnosticJournal = Journal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhl());
		rgbDiagnosticJournal.Record(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJj());
		rgbDiagnosticJournal.Record(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJk());
		for (int i = 0; i < 364; i++)
		{
			rgbDiagnosticJournal.Record(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJL() + i);
		}
		rgbDiagnosticJournal.Flush();
		List<JsonElement> list = ReadJournal(files.JournalPath());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJl(), list.Any((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iu() && Text(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJj()) && !list.Any((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ix() && Text(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJj()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJM(), list.Any((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iV() && Text(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJK()) && !list.Any((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ix() && Text(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJK()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJm(), !File.ReadAllText(files.JournalPath()).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJk(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJN(), list.Count((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iu()) == 96 && list.Count((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ix()) == 256 && list[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJM()).GetInt64() > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJn(), list[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eip()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhl() && list[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiQ()).GetDateTime() == Epoch && list.Where((JsonElement e) => Kind(e) != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiP()).All((JsonElement e) => e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etO()).GetDateTime() == Epoch), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void State(RgbTest t)
	{
		using Files files = new Files();
		using RgbDiagnosticJournal rgbDiagnosticJournal = Journal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhl());
		rgbDiagnosticJournal.State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.he());
		rgbDiagnosticJournal.Flush();
		byte[] array = File.ReadAllBytes(files.JournalPath());
		for (int i = 0; i < 100; i++)
		{
			rgbDiagnosticJournal.State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.he());
		}
		rgbDiagnosticJournal.Flush();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJO(), array.AsSpan().SequenceEqual(File.ReadAllBytes(files.JournalPath())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbDiagnosticJournal.State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gb());
		rgbDiagnosticJournal.Flush();
		List<JsonElement> source = ReadJournal(files.JournalPath());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJo(), source.Count((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv()) == 1 && source.Single((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv()).GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKU()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKW() && Text(source.Single((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv())) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJP(), source.Any((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ix() && Text(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.he()) && source.Any((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ix() && Text(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gb()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		for (int j = 1; j < 64; j++)
		{
			rgbDiagnosticJournal.State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJp() + j, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ENa());
		}
		rgbDiagnosticJournal.Flush();
		rgbDiagnosticJournal.State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJq());
		rgbDiagnosticJournal.State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJq());
		rgbDiagnosticJournal.Flush();
		source = ReadJournal(files.JournalPath());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJr(), source[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJl()).GetInt64() == 2 && source.Count((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv()) == 64, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbDiagnosticJournal.State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJS());
		rgbDiagnosticJournal.Flush();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJs(), ReadJournal(files.JournalPath()).Any((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv() && e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKU()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKW() && Text(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJS()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void StatusRemoval(RgbTest t)
	{
		using Files files = new Files();
		using RgbDiagnosticJournal rgbDiagnosticJournal = Journal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhl());
		RgbDiagnosticJournal journalForTest = RgbLog.JournalForTest;
		try
		{
			RgbLog.JournalForTest = rgbDiagnosticJournal;
			rgbDiagnosticJournal.State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJt());
			RgbStatusDto obj = new RgbStatusDto
			{
				Transports = new RgbTransportsDto
				{
					Hid = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()
				},
				Ram = new RgbRamDto
				{
					Consent = true
				},
				Devices = new List<RgbDeviceDto>
				{
					new RgbDeviceDto
					{
						Family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA(),
						Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJU(),
						State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwR()
					},
					new RgbDeviceDto
					{
						Family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jb(),
						Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJu(),
						State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwR()
					}
				},
				Groups = new List<RgbGroupDto>
				{
					new RgbGroupDto
					{
						Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH(),
						State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()
					},
					new RgbGroupDto
					{
						Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(),
						State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()
					}
				}
			};
			RgbDiagnosticState.Capture(obj);
			rgbDiagnosticJournal.Flush();
			JsonElement[] source = (from e in ReadJournal(files.JournalPath())
				where Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv()
				select e).ToArray();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJV(), source.Any((JsonElement e) => e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKU()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJW()) && source.Any((JsonElement e) => e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKU()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJx()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			obj.Devices.RemoveAt(0);
			obj.Groups.RemoveAt(0);
			obj.Transports = null;
			obj.Ram = null;
			RgbDiagnosticState.Capture(obj);
			rgbDiagnosticJournal.Flush();
			List<JsonElement> source2 = ReadJournal(files.JournalPath());
			Dictionary<string, string> dictionary = source2.Where((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv()).ToDictionary((Func<JsonElement, string>)((JsonElement e) => e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKU()).GetString()), (Func<JsonElement, string>)Text, (IEqualityComparer<string>?)StringComparer.Ordinal);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJv(), !dictionary.ContainsKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJW()) && dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJw()].Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJu(), StringComparison.Ordinal) && !dictionary.Values.Any((string v) => v.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJU(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJX(), !dictionary.ContainsKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJx()) && dictionary.ContainsKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJY()) && !dictionary.ContainsKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iZ()) && !dictionary.ContainsKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iz()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJy(), dictionary.ContainsKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJT()) && source2.Any((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ix() && Text(e).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJU(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			obj.Devices.Clear();
			obj.Groups = null;
			RgbDiagnosticState.Capture(obj);
			rgbDiagnosticJournal.Flush();
			dictionary = (from e in ReadJournal(files.JournalPath())
				where Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv()
				select e).ToDictionary((Func<JsonElement, string>)((JsonElement e) => e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKU()).GetString()), (Func<JsonElement, string>)Text, (IEqualityComparer<string>?)StringComparer.Ordinal);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJZ(), !dictionary.Keys.Any((string k) => k.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ja(), StringComparison.Ordinal) && k != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JD()) && !dictionary.Keys.Any((string k) => k.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JB(), StringComparison.Ordinal)) && dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JD()] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			obj.Devices.Add(null);
			RgbDiagnosticState.Capture(obj);
			rgbDiagnosticJournal.Flush();
			source2 = ReadJournal(files.JournalPath());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjA(), source2.Any((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv() && e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKU()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JA() && Text(e).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIk(), StringComparison.Ordinal)) && source2.Any((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iw() && e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eiq()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iS()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			obj.Devices.Clear();
			RgbDiagnosticState.Capture(obj);
			rgbDiagnosticJournal.Flush();
			source2 = ReadJournal(files.JournalPath());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fja(), !source2.Any((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv() && e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKU()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JA()) && source2.Any((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iw()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		finally
		{
			RgbLog.JournalForTest = journalForTest;
		}
		rgbDiagnosticJournal.State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjB());
		rgbDiagnosticJournal.Flush();
		byte[] array = File.ReadAllBytes(files.JournalPath());
		bool flag = false;
		try
		{
			rgbDiagnosticJournal.ReplaceStateScope(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ja(), new KeyValuePair<string, string>[1]
			{
				new KeyValuePair<string, string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BII())
			});
		}
		catch (ArgumentException)
		{
			flag = true;
		}
		rgbDiagnosticJournal.Flush();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjb(), flag && array.AsSpan().SequenceEqual(File.ReadAllBytes(files.JournalPath())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void AtomicStatus(RgbTest t)
	{
		Files files = new Files();
		List<Dictionary<string, string>> snapshots;
		bool observe;
		bool reading;
		RgbDiagnosticJournal journal;
		try
		{
			snapshots = new List<Dictionary<string, string>>();
			observe = false;
			reading = false;
			journal = null;
			using (journal = new RgbDiagnosticJournal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn(), manual: true, Utc, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjC()))
			{
				RgbDiagnosticJournal journalForTest = RgbLog.JournalForTest;
				try
				{
					RgbLog.JournalForTest = journal;
					journal.State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjD());
					RgbDiagnosticState.Capture(Status(1));
					journal.Flush();
					observe = true;
					RgbDiagnosticState.Capture(Status(2));
					observe = false;
					journal.Flush();
					snapshots.Add(Current());
					t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjd(), snapshots.Count >= 2 && snapshots.All(delegate(Dictionary<string, string> snapshot)
					{
						int rev = ((!snapshot[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()].StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fje(), StringComparison.Ordinal)) ? 1 : 2);
						return snapshot[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()].StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jl() + rev + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), StringComparison.Ordinal) && new string[4]
						{
							_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iZ(),
							_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iz(),
							_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJw(),
							_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJx()
						}.All((string key) => snapshot[key].Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKE() + rev, StringComparison.Ordinal));
					}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjE();
					List<Dictionary<string, string>> list = snapshots;
					t.Check(row, list[list.Count - 1][_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()].StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fje(), StringComparison.Ordinal) && snapshots.All((Dictionary<string, string> snapshot) => snapshot[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjc()] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjD()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				}
				finally
				{
					observe = false;
					RgbLog.JournalForTest = journalForTest;
				}
			}
		}
		finally
		{
			if (files != null)
			{
				((IDisposable)files).Dispose();
			}
		}
		Dictionary<string, string> Current()
		{
			return (from e in ReadJournal(files.JournalPath())
				where Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv()
				select e).ToDictionary((Func<JsonElement, string>)((JsonElement e) => e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKU()).GetString()), (Func<JsonElement, string>)Text, (IEqualityComparer<string>?)StringComparer.Ordinal);
		}
		static RgbStatusDto Status(int revision)
		{
			return new RgbStatusDto
			{
				Rev = revision,
				Transports = new RgbTransportsDto
				{
					Hid = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKE() + revision
				},
				Ram = new RgbRamDto
				{
					Smbios = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKE() + revision
				},
				Devices = new List<RgbDeviceDto>
				{
					new RgbDeviceDto
					{
						Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKE() + revision,
						State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwR()
					}
				},
				Groups = new List<RgbGroupDto>
				{
					new RgbGroupDto
					{
						Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH(),
						State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKE() + revision
					}
				}
			};
		}
		DateTime Utc()
		{
			if (observe && !reading)
			{
				reading = true;
				try
				{
					journal.Flush();
					snapshots.Add(Current());
				}
				finally
				{
					reading = false;
				}
			}
			return Epoch;
		}
	}

	private static void Sessions(RgbTest t)
	{
		using Files files = new Files();
		using (RgbDiagnosticJournal rgbDiagnosticJournal = Journal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhl()))
		{
			rgbDiagnosticJournal.Record(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjF());
			rgbDiagnosticJournal.Flush();
		}
		byte[] array = File.ReadAllBytes(files.JournalPath());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjf(), !File.Exists(files.JournalPath() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iY()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		using (RgbDiagnosticJournal rgbDiagnosticJournal2 = Journal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhl()))
		{
			rgbDiagnosticJournal2.Record(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjg());
			rgbDiagnosticJournal2.Flush();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjH(), Manifest(files.JournalPath()).GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjG() && Manifest(files.JournalPath() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iY()).GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iu() && array.AsSpan().SequenceEqual(File.ReadAllBytes(files.JournalPath() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iY())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			rgbDiagnosticJournal2.Record(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjh());
			rgbDiagnosticJournal2.Flush();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjI(), array.AsSpan().SequenceEqual(File.ReadAllBytes(files.JournalPath() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iY())) && ReadJournal(files.JournalPath()).Any((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ix() && Text(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjh()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using RgbDiagnosticJournal rgbDiagnosticJournal3 = Journal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fji(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhl());
		rgbDiagnosticJournal3.Flush();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjJ(), Manifest(files.JournalPath()).GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fji() && Manifest(files.JournalPath() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iY()).GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void BoundedJson(RgbTest t)
	{
		using Files files = new Files();
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjj() + new string('\0', 3072);
		using RgbDiagnosticJournal rgbDiagnosticJournal = Journal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjK(), text, text);
		for (int i = 0; i <= 192; i++)
		{
			rgbDiagnosticJournal.Record(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhm() + i);
		}
		for (int j = 0; j < 64; j++)
		{
			rgbDiagnosticJournal.State(j.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIs(), CultureInfo.InvariantCulture) + text, text);
		}
		for (int k = 0; k < 256; k++)
		{
			rgbDiagnosticJournal.Record(text);
		}
		rgbDiagnosticJournal.Flush();
		List<JsonElement> list = ReadJournal(files.JournalPath());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjk(), list.All(delegate(JsonElement e)
		{
			string text2 = Kind(e);
			return (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiP() || text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iu() || text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iV() || text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv() || text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ix()) ? true : false;
		}) && list.Where((JsonElement e) => Kind(e) != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiP()).All((JsonElement e) => Text(e).Length <= 1056), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjL(), list.Count((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iu()) <= 96 && list.Count((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iV()) == 192 && list.Count((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv()) == 64 && list.Count((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ix()) == 256 && list[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJL()).GetInt64() == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjl(), new FileInfo(files.JournalPath()).Length <= 8388608, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void DiskFailure(RgbTest t)
	{
		using Files files = new Files();
		string text = files.Path(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKJ());
		File.WriteAllText(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjM());
		using (RgbDiagnosticJournal rgbDiagnosticJournal = Journal(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhl()))
		{
			rgbDiagnosticJournal.Record(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjm());
			rgbDiagnosticJournal.Flush();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjN(), File.Exists(text), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			File.Delete(text);
			rgbDiagnosticJournal.Flush();
			List<JsonElement> list = ReadJournal(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.it()));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjn(), list[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJm()).GetInt64() == 1 && list[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etL()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIx() && list[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etl()).GetInt32() != 0 && list.Any((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ix() && Text(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjm()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		string text2 = files.Path(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjO());
		using RgbDiagnosticJournal rgbDiagnosticJournal2 = Journal(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhl());
		rgbDiagnosticJournal2.Flush();
		string text3 = Path.Combine(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.it());
		byte[] array = File.ReadAllBytes(text3);
		using (new FileStream(text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU(), FileMode.Create, FileAccess.ReadWrite, FileShare.None))
		{
			rgbDiagnosticJournal2.Record(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjo());
			rgbDiagnosticJournal2.Flush();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjP(), array.AsSpan().SequenceEqual(File.ReadAllBytes(text3)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		rgbDiagnosticJournal2.Flush();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjp(), Manifest(text3).GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJm()).GetInt64() == 1 && Manifest(text3).GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etL()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIx() && Manifest(text3).GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etl()).GetInt32() != 0 && ReadJournal(text3).Any((JsonElement e) => Kind(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ix() && Text(e) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjo()) && !File.Exists(text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Export(RgbTest t)
	{
		using Files files = new Files();
		string text = files.Directory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjQ());
		string text2 = files.Directory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjq());
		string text3 = Path.Combine(text, "onyx.log");
		string text4 = Path.Combine(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVC());
		File.WriteAllText(text3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjR());
		File.WriteAllText(text4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjr());
		File.WriteAllText(Path.Combine(text, "onyx.old.log"), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjS());
		File.WriteAllText(text4 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjs());
		(string, string)[] array = new(string, string)[2]
		{
			(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW()),
			(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEY())
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, string) tuple = array[i];
			using (RgbDiagnosticJournal rgbDiagnosticJournal = Journal(tuple.Item1, tuple.Item2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjT(), tuple.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhl()))
			{
				rgbDiagnosticJournal.Flush();
			}
			using RgbDiagnosticJournal rgbDiagnosticJournal2 = Journal(tuple.Item1, tuple.Item2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjt(), tuple.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhl());
			rgbDiagnosticJournal2.Flush();
		}
		LogExportService.Result result = LogExportService.Save(files.Directory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzR()), text3, text4);
		ZipArchive zip = ZipFile.OpenRead(result.Path);
		try
		{
			string[] source = new string[9]
			{
				"onyx.log",
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVC(),
				"onyx.old.log",
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eie(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJC(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjU(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fju(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjV(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiJ()
			};
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjv(), source.All((string name) => zip.GetEntry(name) != null) && result.Missing.Length == 0 && !File.Exists(result.Path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjW(), EntryText(zip, "onyx.old.log") == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjS() && EntryText(zip, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eie()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjw(), new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEY()
			}.All((string role) => ParseLines(EntryText(zip, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiF() + role + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdu()))[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF()).GetString() == role + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjt() && ParseLines(EntryText(zip, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiF() + role + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eif()))[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF()).GetString() == role + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjT()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			using JsonDocument jsonDocument = JsonDocument.Parse(EntryText(zip, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiJ()));
			JsonElement[] array2 = jsonDocument.RootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiL()).EnumerateArray().ToArray();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjX(), array2.Length == 6 && array2.All((JsonElement e) => e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eio() && e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eil()).GetInt64() == zip.GetEntry(e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw()).GetString()).Length), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		finally
		{
			if (zip != null)
			{
				((IDisposable)zip).Dispose();
			}
		}
	}

	private static void ExportUnavailable(RgbTest t)
	{
		using Files files = new Files();
		string path = files.Directory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjQ());
		string path2 = files.Directory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjq());
		string text = Path.Combine(path, "onyx.log");
		string helper = Path.Combine(path2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVC());
		File.WriteAllText(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjx());
		using (FileStream fileStream = new FileStream(Path.Combine(path, "onyx.old.log"), FileMode.Create, FileAccess.Write))
		{
			fileStream.SetLength(4194305L);
		}
		Directory.CreateDirectory(Path.Combine(path, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.it()));
		string path3 = Path.Combine(path2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.it());
		File.WriteAllText(path3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjY());
		using (new FileStream(path3, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
		{
			LogExportService.Result result = LogExportService.Save(files.Directory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzR()), text, helper);
			using ZipArchive zipArchive = ZipFile.OpenRead(result.Path);
			using JsonDocument jsonDocument = JsonDocument.Parse(EntryText(zipArchive, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiJ()));
			Dictionary<string, string> dictionary = jsonDocument.RootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiL()).EnumerateArray().ToDictionary<JsonElement, string, string>((JsonElement e) => e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw()).GetString(), (JsonElement e) => e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()).GetString(), StringComparer.Ordinal);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjy(), zipArchive.GetEntry("onyx.log") != null && result.Missing.SequenceEqual(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVC() }) && zipArchive.GetEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAI()) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjZ(), dictionary["onyx.old.log"] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ein() && dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJC()] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eim() && dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fju()] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiN() && dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eie()] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSs() && dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjV()] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fjz(), zipArchive.GetEntry("onyx.old.log") == null && zipArchive.GetEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJC()) == null && zipArchive.GetEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fju()) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	private static void ExportRotationThreshold(RgbTest t)
	{
		using Files files = new Files();
		string text = Path.Combine(files.Directory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW()), "onyx.log");
		string text2 = Path.Combine(files.Directory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEY()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVC());
		File.WriteAllText(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW());
		File.WriteAllText(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEY());
		string path = text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiE();
		byte[] array = new byte[2097403];
		byte[] bytes = Encoding.UTF8.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKA());
		bytes.CopyTo(array, array.Length - bytes.Length);
		File.WriteAllBytes(path, array);
		using (ZipArchive zipArchive = ZipFile.OpenRead(LogExportService.Save(files.Directory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKa()), text, text2).Path))
		{
			using MemoryStream memoryStream = new MemoryStream();
			using (Stream stream = zipArchive.GetEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eie())?.Open())
			{
				stream?.CopyTo(memoryStream);
			}
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKB(), memoryStream.ToArray().AsSpan().SequenceEqual(array), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			using JsonDocument jsonDocument = JsonDocument.Parse(EntryText(zipArchive, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiJ()));
			JsonElement jsonElement = jsonDocument.RootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiL()).EnumerateArray().Single((JsonElement e) => e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eie());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKb(), jsonElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eio() && jsonElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eil()).GetInt64() == array.Length, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write))
		{
			fileStream.SetLength(4194304L);
		}
		using (ZipArchive zipArchive2 = ZipFile.OpenRead(LogExportService.Save(files.Directory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKC()), text, text2).Path))
		{
			string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKc();
			ZipArchiveEntry entry = zipArchive2.GetEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eie());
			t.Check(row, entry != null && entry.Length == 4194304, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (FileStream fileStream2 = new FileStream(path, FileMode.Create, FileAccess.Write))
		{
			fileStream2.SetLength(4194305L);
		}
		using ZipArchive zipArchive3 = ZipFile.OpenRead(LogExportService.Save(files.Directory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKD()), text, text2).Path);
		using JsonDocument jsonDocument2 = JsonDocument.Parse(EntryText(zipArchive3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiJ()));
		JsonElement jsonElement2 = jsonDocument2.RootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiL()).EnumerateArray().Single((JsonElement e) => e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eie());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fKd(), zipArchive3.GetEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eie()) == null && jsonElement2.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ein() && jsonElement2.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eil()).GetInt64() == 4194305, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static string EntryText(ZipArchive zip, string name)
	{
		using StreamReader streamReader = new StreamReader(zip.GetEntry(name).Open(), Encoding.UTF8);
		return streamReader.ReadToEnd();
	}
}
