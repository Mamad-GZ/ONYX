using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using ONYX.App.Services;
using ONYX.Rgb;
using ONYX.Rgb.Testing;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

public sealed class RgbCriticalEvidenceSuite : IRgbSelftestSuite
{
	private sealed class Sink : IRgbLogSink
	{
		public List<string> Lines { get; } = new List<string>();


		public bool Throw { get; set; }

		public void Line(string text)
		{
			if (Throw)
			{
				throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIa());
			}
			Lines.Add(text);
		}
	}

	private sealed class Files : IDisposable
	{
		private readonly string _parent = Path.GetFullPath(Path.GetTempPath()).TrimEnd(Path.DirectorySeparatorChar);

		private readonly string _name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIB() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co());

		public string Root { get; }

		public string Journal => Path.Combine(Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.it());

		public Files()
		{
			Root = Path.Combine(_parent, _name);
			Directory.CreateDirectory(Root);
		}

		public void Dispose()
		{
			string fullPath = Path.GetFullPath(Root);
			if (string.Equals(fullPath, Path.Combine(_parent, _name), StringComparison.OrdinalIgnoreCase))
			{
				ReadOnlySpan<char> readOnlySpan = _parent;
				char reference = Path.DirectorySeparatorChar;
				if (fullPath.StartsWith(string.Concat(readOnlySpan, new ReadOnlySpan<char>(ref reference)), StringComparison.OrdinalIgnoreCase))
				{
					if (Directory.Exists(fullPath))
					{
						Directory.Delete(fullPath, recursive: true);
					}
					return;
				}
			}
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIb());
		}
	}

	private static readonly DateTime Epoch = new DateTime(2026, 10, 16, 0, 0, 0, DateTimeKind.Utc);

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhG();

	public int Order => 84;

	public RgbHostKind Host => RgbHostKind.App;

	public void Run(RgbTest t)
	{
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhg(), delegate
		{
			LateIdentity(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhH(), delegate
		{
			Capacity(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhh(), delegate
		{
			FailureHistory(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhI(), delegate
		{
			FailureCapacity(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJg(), delegate
		{
			Categories(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhi(), delegate
		{
			Hostile(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sv(), delegate
		{
			Disk(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhJ(), delegate
		{
			Defer(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhj(), delegate
		{
			LoggingBudget(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhK(), delegate
		{
			DeferredFailureSaturation(t);
		});
		Case(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhk(), delegate
		{
			ExceptionIsolation(t);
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

	private static RgbDiagnosticJournal Journal(string directory, string session = "fixture")
	{
		return new RgbDiagnosticJournal(directory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhl(), manual: true, () => Epoch, session);
	}

	private static List<JsonElement> Rows(string path)
	{
		return (from line in File.ReadLines(path)
			where line.Length > 0
			select line).Select(delegate(string line)
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(line);
			return jsonDocument.RootElement.Clone();
		}).ToList();
	}

	private static string Kind(JsonElement row)
	{
		return row.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq()).GetString();
	}

	private static string Text(JsonElement row)
	{
		return row.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cEs()).GetString();
	}

	private static JsonElement[] Evidence(string path)
	{
		return (from row in Rows(path)
			where Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iW()
			select row).ToArray();
	}

	private static void SaturateRoutineSections(RgbDiagnosticJournal journal)
	{
		for (int i = 0; i < 200; i++)
		{
			journal.Record(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhM() + i, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhm() + i);
		}
		for (int j = 0; j < 72; j++)
		{
			journal.State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhN() + j, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhn());
		}
		for (int k = 0; k < 264; k++)
		{
			journal.Record(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhO() + k);
		}
	}

	private static void LateIdentity(RgbTest t)
	{
		using Files files = new Files();
		using (RgbDiagnosticJournal rgbDiagnosticJournal = Journal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fho()))
		{
			SaturateRoutineSections(rgbDiagnosticJournal);
			rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhp());
			for (int i = 0; i < 276; i++)
			{
				rgbDiagnosticJournal.Record(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhQ() + i);
			}
			rgbDiagnosticJournal.Flush();
			List<JsonElement> list = Rows(files.Journal);
			JsonElement[] array = Evidence(files.Journal);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhq(), array.Length == 1 && Text(array[0]).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhR(), StringComparison.Ordinal) && !list.Any((JsonElement row2) => Kind(row2) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ix() && Text(row2).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jm(), StringComparison.Ordinal)) && list[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJL()).GetInt64() == 8 && list[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJl()).GetInt64() == 8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhr();
			int num;
			if (array[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eiq()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ip() && array[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etO()).GetDateTime() == Epoch && array[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkG()).GetInt64() > 0)
			{
				JsonElement value = array[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eto());
				if (value.GetInt64() >= 0 && !array[0].TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKU(), out value))
				{
					num = ((!File.ReadAllText(files.Journal).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhS(), StringComparison.Ordinal)) ? 1 : 0);
					goto IL_01df;
				}
			}
			num = 0;
			goto IL_01df;
			IL_01df:
			t.Check(row3, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (RgbDiagnosticJournal rgbDiagnosticJournal2 = Journal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhs()))
		{
			rgbDiagnosticJournal2.Flush();
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhT(), Evidence(files.Journal + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iY()).Length == 1 && Rows(files.Journal + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iY())[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fho() && Rows(files.Journal)[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Capacity(RgbTest t)
	{
		using Files files = new Files();
		using RgbDiagnosticJournal rgbDiagnosticJournal = Journal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn());
		for (int i = 0; i < 256; i++)
		{
			rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fht() + i, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhU() + i);
		}
		rgbDiagnosticJournal.Flush();
		long @int = Evidence(files.Journal).Single((JsonElement row) => Text(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIC()).GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkG()).GetInt64();
		rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhV());
		rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhW());
		rgbDiagnosticJournal.Flush();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhw(), Rows(files.Journal)[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJN()).GetInt64() == 2 && Evidence(files.Journal).Length == 256 && Evidence(files.Journal).Any((JsonElement row) => Text(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIC()) && !Evidence(files.Journal).Any((JsonElement row) => Text(row).StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIc(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhx());
		rgbDiagnosticJournal.Flush();
		JsonElement[] array = Evidence(files.Journal);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhY(), array.Length == 256 && !array.Any((JsonElement row) => Text(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIC()) && array.Single((JsonElement row) => Text(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhx()).GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkG()).GetInt64() > @int && array.Count((JsonElement row) => Text(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gID()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhy(), array.Select((JsonElement row) => row.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkG()).GetInt64()).SequenceEqual(from value in array.Select(delegate(JsonElement row)
			{
				JsonElement jsonElement = row;
				return jsonElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkG()).GetInt64();
			})
			orderby value
			select value), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void FailureHistory(RgbTest t)
	{
		using Files files = new Files();
		using RgbDiagnosticJournal rgbDiagnosticJournal = Journal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn());
		rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhz());
		SaturateRoutineSections(rgbDiagnosticJournal);
		rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIA(), failure: true);
		rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIa(), failure: true);
		rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIB());
		for (int i = 0; i < 276; i++)
		{
			rgbDiagnosticJournal.Record(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIb() + i);
		}
		rgbDiagnosticJournal.Flush();
		List<JsonElement> source = Rows(files.Journal);
		JsonElement row4 = source.Single((JsonElement row3) => Kind(row3) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iw());
		JsonElement row5 = source.Single((JsonElement row3) => Kind(row3) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIC(), Text(row4) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIA() && Text(row5) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIa() && row4.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiR()).GetInt64() == 2 && row4.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkG()).GetInt64() < row5.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkG()).GetInt64() && row5.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etn()).GetInt64() == row4.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkG()).GetInt64(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIc(), Evidence(files.Journal).Single().GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cEs()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIB() && row4.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eiq()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iO() && !File.ReadAllText(files.Journal).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fID(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fId(), !source.Any((JsonElement row3) => Kind(row3) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ix() && Text(row3).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gId(), StringComparison.Ordinal)) && source.Count((JsonElement row3) => Kind(row3) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iw()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIe());
		rgbDiagnosticJournal.Flush();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIF(), Rows(files.Journal).Count((JsonElement row3) => Kind(row3) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iw()) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void FailureCapacity(RgbTest t)
	{
		using Files files = new Files();
		using RgbDiagnosticJournal rgbDiagnosticJournal = Journal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn());
		for (int i = 0; i < 256; i++)
		{
			rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIf() + i, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIG());
		}
		for (int j = 0; j < 64; j++)
		{
			rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIg() + j, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIH() + j, failure: true);
		}
		rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fII(), failure: true);
		rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIJ(), failure: true);
		rgbDiagnosticJournal.Flush();
		List<JsonElement> list = Rows(files.Journal);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIj(), list.Count((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iw()) == 64 && list.Count((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iX()) == 64 && Evidence(files.Journal).Length == 256, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIK(), list[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJO()).GetInt64() == 1 && list.Any((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iw() && Text(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIE()) && list.Any((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iX() && Text(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIJ()) && !list.Any((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iw() && Text(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fII()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIk(), RgbDiagnosticJournal.PrivateKey(new string('x', 10000) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBp()).Length <= 256 && RgbDiagnosticJournal.PrivateKey(new string('x', 10000) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBp()) != RgbDiagnosticJournal.PrivateKey(new string('x', 10000) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrG()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string key = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIL() + new string('x', 10000);
		rgbDiagnosticJournal.Evidence(key, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIl());
		rgbDiagnosticJournal.Flush();
		using Files files2 = new Files();
		using RgbDiagnosticJournal rgbDiagnosticJournal2 = Journal(files2.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn());
		rgbDiagnosticJournal2.Evidence(key, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIl(), failure: true);
		rgbDiagnosticJournal2.Flush();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIM(), Evidence(files2.Journal).Single().GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eiq()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.@is() && !File.ReadAllText(files2.Journal).Contains(new string('x', 80), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Categories(RgbTest t)
	{
		using Files files = new Files();
		using RgbDiagnosticJournal rgbDiagnosticJournal = Journal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn());
		string[] array = new string[13]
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
		string[] array2 = array;
		foreach (string text in array2)
		{
			rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iM() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIm() + text, text);
		}
		array2 = new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIN(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIn(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIO(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIo(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIP()
		};
		foreach (string key in array2)
		{
			rgbDiagnosticJournal.Evidence(key, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIp());
		}
		rgbDiagnosticJournal.Flush();
		JsonElement[] rows = Evidence(files.Journal);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIQ(), array.All((string category) => rows.Any((JsonElement row) => Text(row) == category && row.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eiq()).GetString() == category)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIq(), rows.Count((JsonElement row) => row.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eiq()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cO()) == 5 && !File.ReadAllText(files.Journal).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIR(), StringComparison.Ordinal) && !File.ReadAllText(files.Journal).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIr(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Hostile(RgbTest t)
	{
		using Files files = new Files();
		string text = new string('\0', 4096) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIS();
		using RgbDiagnosticJournal rgbDiagnosticJournal = new RgbDiagnosticJournal(files.Root, text, text, manual: true, () => Epoch, text);
		for (int i = 0; i < 192; i++)
		{
			rgbDiagnosticJournal.Record(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhM() + i);
		}
		for (int j = 0; j < 64; j++)
		{
			rgbDiagnosticJournal.State(j.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIs(), CultureInfo.InvariantCulture) + text, text);
		}
		for (int k = 0; k < 256; k++)
		{
			rgbDiagnosticJournal.Record(text);
		}
		for (int l = 0; l < 255; l++)
		{
			rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIf() + l, text, failure: true);
		}
		string value = new string('x', 1024 - _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.il().Length - 1) + char.ConvertFromUtf32(128293) + new string('x', 100);
		rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIT(), value, failure: true);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIt(), !File.Exists(files.Journal) && !File.Exists(files.Journal + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbDiagnosticJournal.Flush();
		List<JsonElement> list = Rows(files.Journal);
		JsonElement[] array = Evidence(files.Journal);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIU(), new FileInfo(files.Journal).Length <= 8388608 && list.Count((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iu()) == 96 && list.Count((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iV()) == 192 && list.Count((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv()) == 64 && list.Count((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ix()) == 256 && array.Length == 256 && list.Count((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iw()) == 64 && list.Count((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iX()) == 64, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIu(), list.All(delegate(JsonElement row)
		{
			string text2 = Kind(row);
			if (text2 != null)
			{
				switch (text2.Length)
				{
				case 8:
				{
					char c2 = text2[0];
					if (c2 != 'e')
					{
						if (c2 != 'm' || !(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiP()))
						{
							break;
						}
					}
					else if (!(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iW()))
					{
						break;
					}
					goto IL_00ea;
				}
				case 5:
				{
					char c = text2[0];
					if (c != 'f')
					{
						if (c != 's' || !(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv()))
						{
							break;
						}
					}
					else if (!(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iu()))
					{
						break;
					}
					goto IL_00ea;
				}
				case 4:
					if (!(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iV()))
					{
						break;
					}
					goto IL_00ea;
				case 6:
					if (!(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ix()))
					{
						break;
					}
					goto IL_00ea;
				case 13:
					if (!(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iw()))
					{
						break;
					}
					goto IL_00ea;
				case 14:
					{
						if (!(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iX()))
						{
							break;
						}
						goto IL_00ea;
					}
					IL_00ea:
					return true;
				}
			}
			return false;
		}) && array.All((JsonElement row) => Text(row).Length <= 1024 && Text(row).EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.il(), StringComparison.Ordinal)) && list[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJn()).GetInt64() == 256 && list[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJN()).GetInt64() == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIV(), array.Any((JsonElement row) => Text(row).StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIe(), StringComparison.Ordinal) && !Text(row).Contains('\ufffd') && !Text(row).Any(char.IsSurrogate)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Disk(RgbTest t)
	{
		using Files files = new Files();
		string text = Path.Combine(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKJ());
		File.WriteAllText(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIv());
		using (RgbDiagnosticJournal rgbDiagnosticJournal = Journal(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn()))
		{
			rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIw());
			rgbDiagnosticJournal.Flush();
			File.Delete(text);
			rgbDiagnosticJournal.Flush();
			string path = Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.it());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIX(), Evidence(path).Single().GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cEs()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIw() && Rows(path)[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJm()).GetInt64() == 1 && Rows(path)[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etL()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIx() && Rows(path)[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etl()).GetInt32() != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using RgbDiagnosticJournal rgbDiagnosticJournal2 = Journal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn());
		rgbDiagnosticJournal2.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIy());
		rgbDiagnosticJournal2.Flush();
		byte[] array = File.ReadAllBytes(files.Journal);
		using (new FileStream(files.Journal + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU(), FileMode.Create, FileAccess.ReadWrite, FileShare.None))
		{
			rgbDiagnosticJournal2.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIZ());
			rgbDiagnosticJournal2.Flush();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIz(), array.AsSpan().SequenceEqual(File.ReadAllBytes(files.Journal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		rgbDiagnosticJournal2.Flush();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiA(), Evidence(files.Journal).Single().GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cEs()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIZ() && Rows(files.Journal)[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJm()).GetInt64() == 1 && Rows(files.Journal)[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etL()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIx() && Rows(files.Journal)[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etl()).GetInt32() != 0 && !File.Exists(files.Journal + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbDiagnosticJournal2.Dispose();
		array = File.ReadAllBytes(files.Journal);
		rgbDiagnosticJournal2.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fia());
		rgbDiagnosticJournal2.Flush();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiB(), array.AsSpan().SequenceEqual(File.ReadAllBytes(files.Journal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Defer(RgbTest t)
	{
		using Files files = new Files();
		using RgbDiagnosticJournal rgbDiagnosticJournal = Journal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn());
		RgbDiagnosticJournal journalForTest = RgbLog.JournalForTest;
		IRgbLogSink sink = RgbLog.Sink;
		Sink sink2 = new Sink();
		int num = 0;
		try
		{
			RgbLog.JournalForTest = rgbDiagnosticJournal;
			RgbLog.Sink = sink2;
			RgbLog.ResetLatchesForTest();
			SaturateRoutineSections(rgbDiagnosticJournal);
			rgbDiagnosticJournal.Flush();
			byte[] array = File.ReadAllBytes(files.Journal);
			RgbLog.BeginDefer();
			num++;
			RgbLog.BeginDefer();
			num++;
			bool flag = RgbLog.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fib(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fic());
			bool flag2 = RgbLog.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fib(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiD());
			bool flag3 = RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fid(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiE());
			rgbDiagnosticJournal.Flush();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fie(), sink2.Lines.Count == 0 && array.AsSpan().SequenceEqual(File.ReadAllBytes(files.Journal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbLog.EndDefer();
			num--;
			rgbDiagnosticJournal.Flush();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiF(), sink2.Lines.Count == 0 && array.AsSpan().SequenceEqual(File.ReadAllBytes(files.Journal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbLog.EndDefer();
			num--;
			rgbDiagnosticJournal.Flush();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fif(), flag && !flag2 && flag3 && sink2.Lines.Count == 2 && sink2.Lines[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiG() && sink2.Lines[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fig(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiH(), Evidence(files.Journal).Length == 1 && Text(Evidence(files.Journal).Single()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fih() && Rows(files.Journal)[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJL()).GetInt64() == 10 && !File.ReadAllText(files.Journal).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiI(), StringComparison.Ordinal) && !File.ReadAllText(files.Journal).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fii(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			bool flag4 = RgbLog.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fib(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiJ());
			rgbDiagnosticJournal.Flush();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fij(), !flag4 && sink2.Lines.Count == 2 && Text(Evidence(files.Journal).Single()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			sink2.Throw = true;
			bool flag5 = RgbLog.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fik(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fil());
			rgbDiagnosticJournal.Flush();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiM(), flag5 && Evidence(files.Journal).Any((JsonElement row) => Text(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIF()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		finally
		{
			while (num-- > 0)
			{
				RgbLog.EndDefer();
			}
			RgbLog.JournalForTest = journalForTest;
			RgbLog.Sink = sink;
			RgbLog.ResetLatchesForTest();
		}
	}

	private static void LoggingBudget(RgbTest t)
	{
		using Files files = new Files();
		using RgbDiagnosticJournal rgbDiagnosticJournal = Journal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn());
		RgbDiagnosticJournal journalForTest = RgbLog.JournalForTest;
		IRgbLogSink sink = RgbLog.Sink;
		Sink sink2 = new Sink();
		bool flag = false;
		try
		{
			RgbLog.JournalForTest = rgbDiagnosticJournal;
			RgbLog.Sink = sink2;
			RgbLog.ResetLatchesForTest();
			for (int i = 0; i < 4106; i++)
			{
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fim() + i, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiN());
			}
			RgbLog.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fin(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fio(), failure: true);
			rgbDiagnosticJournal.Flush();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiP(), sink2.Lines.Count == 4096 && Evidence(files.Journal).Any((JsonElement row) => Text(row).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIf(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fip(), Rows(files.Journal).Any((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iw() && Text(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIG()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbLog.ResetLatchesForTest();
			sink2.Lines.Clear();
			RgbLog.BeginDefer();
			flag = true;
			for (int j = 0; j < 266; j++)
			{
				RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiQ() + j);
			}
			RgbLog.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fir(), failure: true);
			RgbLog.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fis(), failure: true);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiT(), sink2.Lines.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbLog.EndDefer();
			flag = false;
			rgbDiagnosticJournal.Flush();
			List<JsonElement> list = Rows(files.Journal);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fit(), sink2.Lines.Count == 258 && Evidence(files.Journal).Any((JsonElement row) => Text(row).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIg(), StringComparison.Ordinal)) && list[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJo()).GetInt64() == 10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiU(), list.Any((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iw() && Text(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIH()) && list.Any((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iX() && Text(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIh()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		finally
		{
			if (flag)
			{
				RgbLog.EndDefer();
			}
			RgbLog.JournalForTest = journalForTest;
			RgbLog.Sink = sink;
			RgbLog.ResetLatchesForTest();
		}
	}

	private static void DeferredFailureSaturation(RgbTest t)
	{
		using Files files = new Files();
		using RgbDiagnosticJournal rgbDiagnosticJournal = Journal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn());
		RgbDiagnosticJournal journalForTest = RgbLog.JournalForTest;
		IRgbLogSink sink = RgbLog.Sink;
		Sink sink2 = new Sink();
		bool flag = false;
		try
		{
			RgbLog.JournalForTest = rgbDiagnosticJournal;
			RgbLog.Sink = sink2;
			RgbLog.ResetLatchesForTest();
			rgbDiagnosticJournal.Flush();
			byte[] array = File.ReadAllBytes(files.Journal);
			RgbLog.BeginDefer();
			flag = true;
			for (int i = 0; i < 276; i++)
			{
				RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiu() + i);
			}
			for (int j = 0; j < 64; j++)
			{
				RgbLog.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiV() + j, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiv() + j, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiv() + j, failure: true);
			}
			for (int k = 1; k <= 300; k++)
			{
				RgbLog.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiw() + k, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiw() + k, failure: true);
			}
			for (int l = 0; l < 3; l++)
			{
				RgbLog.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fix() + l, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiY(), failure: true);
			}
			rgbDiagnosticJournal.Flush();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiy(), sink2.Lines.Count == 0 && array.AsSpan().SequenceEqual(File.ReadAllBytes(files.Journal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbLog.EndDefer();
			flag = false;
			rgbDiagnosticJournal.Flush();
			List<JsonElement> list = Rows(files.Journal);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiZ(), list.Any((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iw() && Text(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gII()) && list.Any((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iX() && Text(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIi()) && Evidence(files.Journal).Any((JsonElement row) => Text(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIi()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fiz(), sink2.Lines.Count == 321 && list.Count((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iw()) == 64 && list[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJo()).GetInt64() == 20 && list[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJP()).GetInt64() == 3 && list[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJp()).GetInt64() == 299 && !list.Any((JsonElement row) => row.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cEs(), out var value) && value.GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIJ()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			JsonElement jsonElement = list.Single((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iX() && Text(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIi());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJA(), jsonElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiR()).GetInt64() == 2 && jsonElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etm()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string text = Path.Combine(files.Root, "onyx.log");
			string text2 = Path.Combine(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEY());
			Directory.CreateDirectory(text2);
			string text3 = Path.Combine(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVC());
			File.WriteAllText(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJa());
			File.WriteAllText(text3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJB());
			string text4 = Path.Combine(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJb());
			Directory.CreateDirectory(text4);
			using ZipArchive zipArchive = ZipFile.OpenRead(LogExportService.Save(text4, text, text3).Path);
			using StreamReader streamReader = new StreamReader(zipArchive.GetEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJC()).Open());
			JsonElement[] array2 = streamReader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(delegate(string line)
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(line);
				return jsonDocument.RootElement.Clone();
			})
				.ToArray();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJc(), array2[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJP()).GetInt64() == 3 && array2[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJp()).GetInt64() == 299 && array2.Any((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iw() && Text(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gII()) && array2.Any((JsonElement row) => Kind(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iX() && Text(row) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIi()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		finally
		{
			if (flag)
			{
				RgbLog.EndDefer();
			}
			RgbLog.JournalForTest = journalForTest;
			RgbLog.Sink = sink;
			RgbLog.ResetLatchesForTest();
		}
	}

	private static void ExceptionIsolation(RgbTest t)
	{
		using Files files = new Files();
		bool clockThrows = false;
		using RgbDiagnosticJournal rgbDiagnosticJournal = new RgbDiagnosticJournal(files.Root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQn(), manual: true, delegate
		{
			if (!clockThrows)
			{
				return Epoch;
			}
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIj());
		});
		RgbDiagnosticJournal journalForTest = RgbLog.JournalForTest;
		IRgbLogSink sink = RgbLog.Sink;
		Sink sink2 = new Sink();
		try
		{
			RgbLog.JournalForTest = rgbDiagnosticJournal;
			RgbLog.Sink = sink2;
			RgbLog.ResetLatchesForTest();
			clockThrows = true;
			bool flag = RgbLog.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJE(), failure: true);
			RgbDiagnosticState.Capture(new RgbStatusDto());
			clockThrows = false;
			rgbDiagnosticJournal.Flush();
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJe(), flag && sink2.Lines.SequenceEqual(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJF() }) && !File.ReadAllText(files.Journal).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJf(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		finally
		{
			clockThrows = false;
			RgbLog.JournalForTest = journalForTest;
			RgbLog.Sink = sink;
			RgbLog.ResetLatchesForTest();
		}
	}
}
