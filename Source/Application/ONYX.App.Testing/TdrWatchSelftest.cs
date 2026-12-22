using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Xml;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class TdrWatchSelftest
{
	internal const string LegacyQuery = "*[System[Provider[@Name='nvlddmkm'] and (EventID=4101)]] or *[System[Provider[@Name='amdkmdap'] and (EventID=4101)]] or *[System[Provider[@Name='igfxlhm'] and (EventID=4101)]]";

	private const string LegacyAppCrashQuery = "*[System[(EventID=1000)]]";

	private const string LegacyDotnetCrashQuery = "*[System[Provider[@Name='.NET Runtime'] and (EventID=1026)]]";

	private static readonly long[] FixtureRids = new long[22]
	{
		202460L, 202473L, 202630L, 203969L, 203985L, 204052L, 204053L, 204222L, 204236L, 204287L,
		204688L, 204702L, 204753L, 209721L, 221100L, 221113L, 223410L, 223423L, 224938L, 227516L,
		227534L, 227535L
	};

	private const long Nv153Rid = 202630L;

	private static int _fail;

	private static readonly (string Label, string From, string To)[] QueryMutants = new(string, string, string)[6]
	{
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDa()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDb()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDG())
	};

	private static readonly (string Name, string Xml)[] Samples = new(string, string)[4]
	{
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDH()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDI()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDJ()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDK())
	};

	private static void R(string name, bool ok, string failDetail)
	{
		string value;
		if (!ok)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afo());
			defaultInterpolatedStringHandler.AppendFormatted<string>(name, -60);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(failDetail);
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVc() + name;
		}
		Console.WriteLine(value);
		if (!ok)
		{
			_fail++;
		}
	}

	public static int Run()
	{
		_fail = 0;
		string fx = FindFixture();
		if (fx == null)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBt());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBU());
			return 1;
		}
		List<(long Rid, string Xml)> recs = ReadAll(fx);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBu(), (from r in recs
			select r.Rid into x
			orderby x
			select x).SequenceEqual(FixtureRids), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), recs.Select(((long Rid, string Xml) r) => r.Rid)));
		string[] source = new string[20]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBV(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBv(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBW(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBw(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adB(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBX(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBx(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBY(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBy(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBZ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBz(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbA(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dba(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbB(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbb(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbC(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbc(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbD(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbd(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbE()
		};
		source = source.Distinct().ToArray();
		Dictionary<string, HashSet<long>> dictionary = source.ToDictionary((string q) => q, (string q) => EngineRids(fx, q));
		List<string> list = Disagreements(source, dictionary, recs, Eval);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbe());
		defaultInterpolatedStringHandler.AppendFormatted(source.Length);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbF());
		defaultInterpolatedStringHandler.AppendFormatted(recs.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbf());
		R(defaultInterpolatedStringHandler.ToStringAndClear(), list.Count == 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), list.Take(4)));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbG(), dictionary.Values.Count((HashSet<long> s) => s.Count > 0 && s.Count < recs.Count) >= 12, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), dictionary.Values.Select((HashSet<long> s) => s.Count)));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbg(), Disagreements(source, dictionary, recs, (string x, string q) => Eval(x, q, foldValues: false)).Count > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbH());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbh(), Disagreements(source, dictionary, recs, (string x, string q) => Eval(x, q, foldValues: true, stripNamespace: false)).Count > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbI());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbi(), dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBV()].Count == 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBV()]));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbJ(), dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBv()].SetEquals(new long[1] { 202630L }), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), dictionary[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBv()]));
		(string, string)[] samples = Samples;
		for (int i = 0; i < samples.Length; i++)
		{
			var (text18, eventXml) = samples[i];
			R(text18 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbj(), !Eval(eventXml, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBV()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			R(text18 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbK(), Eval(eventXml, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBv()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbk(), Passes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBv()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbL(), !Passes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBV()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(string, string, string)[] queryMutants = QueryMutants;
		for (int j = 0; j < queryMutants.Length; j++)
		{
			(string, string, string) tuple2 = queryMutants[j];
			string item = tuple2.Item1;
			string item2 = tuple2.Item2;
			string item3 = tuple2.Item3;
			string text19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBv().Replace(item2, item3, StringComparison.Ordinal);
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbl() + item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbM(), text19 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBv() && !Passes(text19), (text19 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DBv()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbm() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		List<TdrWatchService.TdrHit> list2 = TdrWatchService.Read(fx, PathType.FilePath, new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbN(), list2.Count == 1 && list2[0] == new TdrWatchService.TdrHit(new DateTime(2026, 7, 23, 16, 44, 53, 161, DateTimeKind.Utc).AddTicks(6850L), TdrWatchService.TdrKind.NvidiaError, 153, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), list2));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbn(), TdrWatchService.Read(fx, PathType.FilePath, new DateTime(2026, 7, 23, 16, 44, 54, DateTimeKind.Utc)).Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string text20;
		try
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbO());
			defaultInterpolatedStringHandler.AppendFormatted(TdrWatchService.Read(Path.Combine(Path.GetDirectoryName(fx), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwe()), PathType.FilePath, DateTime.MinValue).Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbo());
			text20 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		catch (Exception ex)
		{
			text20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qx() + ex.GetType().Name;
		}
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbP(), text20.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qx(), StringComparison.Ordinal), text20);
		string item4 = recs.Single(((long Rid, string Xml) r) => r.Rid == 202473).Xml;
		string item5 = recs.Single(((long Rid, string Xml) r) => r.Rid == 202460).Xml;
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbp(), string.CompareOrdinal(Attr(item5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbQ()), Attr(item4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbQ())) > 0, Attr(item5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbQ()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB() + Attr(item4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbQ()));
		List<string> list3 = TdrWatchService.ReadSince(fx, PathType.FilePath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbq(), new DateTime(2026, 7, 23, 11, 33, 15, DateTimeKind.Utc), 64);
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbR();
		bool ok = list3.Any((string x) => x.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpf(), StringComparison.Ordinal)) && !list3.Any((string x) => x.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpG(), StringComparison.Ordinal)) && list3.Count == 12;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 1);
		defaultInterpolatedStringHandler.AppendFormatted(list3.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbr());
		R(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		TdrWatchService.TdrHit[] array = Samples.Select(((string Name, string Xml) x) => TdrWatchService.FromXml(x.Xml)).ToArray();
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbS();
		TdrWatchService.TdrHit tdrHit = array[0];
		R(name2, (object)tdrHit != null && tdrHit.Kind == TdrWatchService.TdrKind.Reset && tdrHit.EventId == 4101 && tdrHit.Subject == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYO() && tdrHit.Vendor == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL(), $"{array[0]}");
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbs();
		tdrHit = array[1];
		R(name3, (object)tdrHit != null && tdrHit.Kind == TdrWatchService.TdrKind.AppBlocked && tdrHit.Subject == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYu() && tdrHit.Vendor == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), $"{array[1]}");
		string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbT();
		tdrHit = array[2];
		R(name4, (object)tdrHit != null && tdrHit.Kind == TdrWatchService.TdrKind.NvidiaError && tdrHit.EventId == 14 && tdrHit.Subject == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYm(), $"{array[2]}");
		string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbt();
		tdrHit = array[3];
		R(name5, (object)tdrHit != null && tdrHit.Kind == TdrWatchService.TdrKind.Reset && tdrHit.Subject == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYp() && tdrHit.Vendor == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYQ(), $"{array[3]}");
		TdrWatchService.TdrHit tdrHit2 = TdrWatchService.FromXml(Samples[0].Xml.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbu(), StringComparison.Ordinal));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbV(), (object)tdrHit2 != null && tdrHit2.Kind == TdrWatchService.TdrKind.Disabled && tdrHit2.Vendor == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL(), $"{tdrHit2}");
		TdrWatchService.TdrHit tdrHit3 = TdrWatchService.FromXml(Samples[0].Xml.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbW(), StringComparison.Ordinal));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbw(), (object)tdrHit3 != null && tdrHit3.Kind == TdrWatchService.TdrKind.Reset && tdrHit3.Vendor == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), $"{tdrHit3}");
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbX(), (object)TdrWatchService.FromXml(Samples[0].Xml.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbx(), StringComparison.Ordinal)) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		List<string> list4 = (from v in new(string Driver, string Want)[10]
			{
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dby(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYQ()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DbZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYQ()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dbz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYQ()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
			}
			where TdrWatchService.VendorOf(v.Driver) != v.Want
			select v.Driver + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpg() + TdrWatchService.VendorOf(v.Driver) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj()).ToList();
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCB(), list4.Count == 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list4));
		TimeSpan window = TimeSpan.FromHours(24.0);
		string text21 = TdrWatchService.Summarize(Array.Empty<TdrWatchService.TdrHit>(), window);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCb(), text21 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCC(), text21);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCc(), text21 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCD() && !text21.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCd(), StringComparison.Ordinal), text21);
		string text22 = TdrWatchService.Summarize(new TdrWatchService.TdrHit[4]
		{
			array[3],
			array[1],
			array[0],
			array[2]
		}, window);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCE(), text22 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCe(), text22);
		string text23 = TdrWatchService.Summarize(new TdrWatchService.TdrHit[3]
		{
			tdrHit2,
			tdrHit3,
			list2[0]
		}, window);
		(bool, string) value = TdrWatchService.Line(Array.Empty<TdrWatchService.TdrHit>(), window, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCf());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCG(), !value.Item1 && value.Item2 == text21, $"{value}");
		(bool, string) tuple3 = TdrWatchService.Line(new TdrWatchService.TdrHit[1] { list2[0] }, window, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCg());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCH(), tuple3.Item1 && tuple3.Item2 == TdrWatchService.Summarize(new TdrWatchService.TdrHit[1] { list2[0] }, window) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCh() && !tuple3.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCI(), StringComparison.Ordinal), tuple3.Item2);
		List<TdrWatchService.AppReset> list5 = TdrWatchService.ParseAppResets(new string[4]
		{
			TdrWatchService.FormatAppReset(new DateTime(2026, 9, 24, 11, 58, 42, DateTimeKind.Utc), -2005270521, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxr()),
			TdrWatchService.FormatAppReset(new DateTime(2026, 9, 24, 12, 17, 20, DateTimeKind.Utc), -2005270521, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxr()),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCi(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCJ()
		}, new DateTime(2026, 9, 23, 12, 30, 0, DateTimeKind.Utc));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCj(), list5.Count == 2 && list5[0].WhenUtc.Hour == 12 && list5[0].Hr == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCK() && list5[1].Where == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxr(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list5));
		(bool, string) tuple4 = TdrWatchService.Line(Array.Empty<TdrWatchService.TdrHit>(), window, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCf(), list5);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCk(), tuple4.Item1 && !tuple4.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCL(), StringComparison.Ordinal) && tuple4.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCl(), StringComparison.Ordinal) && tuple4.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCM(), StringComparison.Ordinal) && !tuple4.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCm(), StringComparison.Ordinal), tuple4.Item2);
		string text24 = TdrWatchService.Summarize(new TdrWatchService.TdrHit[1] { list2[0] }, window, list5);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCN(), text24.StartsWith(TdrWatchService.Summarize(new TdrWatchService.TdrHit[1] { list2[0] }, window), StringComparison.Ordinal) && text24.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCn(), StringComparison.Ordinal), text24);
		(bool, string) tuple5 = TdrWatchService.Line(Array.Empty<TdrWatchService.TdrHit>(), window, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Array.Empty<TdrWatchService.AppReset>());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCO(), !tuple5.Item1 && tuple5.Item2 == text21, tuple5.Item2);
		(bool, string) tuple6 = TdrWatchService.Line(new TdrWatchService.TdrHit[1] { list2[0] }, window, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCo(), tuple6.Item1 && tuple6.Item2.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCP(), StringComparison.Ordinal), tuple6.Item2);
		TdrWatchService.EvidenceRead evidenceRead = TdrWatchService.ReadEvidence(fx, PathType.FilePath, new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 30, 0, 0, 0, DateTimeKind.Utc));
		string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCp();
		bool ok2 = evidenceRead.Error == null && !evidenceRead.Truncated && evidenceRead.Hits.Count == 1 && evidenceRead.Hits[0] == list2[0] && TdrWatchService.ClassifyEvidence(evidenceRead.Hits[0], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()) == TdrWatchService.GpuEvidence.Fault && evidenceRead.BootsUtc.Any((DateTime b) => b.Date == new DateTime(2026, 9, 19)) && evidenceRead.WakesUtc.Count == 0 && evidenceRead.DriverInstallsUtc.Count == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCQ());
		defaultInterpolatedStringHandler.AppendFormatted(evidenceRead.Hits.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCq());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), evidenceRead.BootsUtc.Select((DateTime b) => b.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAJ(), CultureInfo.InvariantCulture))));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCR());
		defaultInterpolatedStringHandler.AppendFormatted(evidenceRead.Error);
		R(name6, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
		TdrWatchService.EvidenceRead evidenceRead2 = TdrWatchService.ReadEvidence(Path.Combine(Path.GetDirectoryName(fx), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwe()), PathType.FilePath, DateTime.MinValue, DateTime.MaxValue);
		string name7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCr();
		string error = evidenceRead2.Error;
		R(name7, error != null && error.Length > 0 && evidenceRead2.Hits.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCS() + evidenceRead2.Error);
		TdrWatchService.EvidenceRead evidenceRead3 = TdrWatchService.ReadEvidence(fx, PathType.FilePath, new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 30, 0, 0, 0, DateTimeKind.Utc), 1);
		string name8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCs();
		bool ok3 = evidenceRead3.Truncated && evidenceRead3.OldestReachedUtc.HasValue;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCT());
		defaultInterpolatedStringHandler.AppendFormatted(evidenceRead3.Truncated);
		R(name8, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCt(), TdrWatchService.ClassifyEvidence(array[2], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()) == TdrWatchService.GpuEvidence.None, $"{array[2]}");
		string text25 = TdrWatchService.Summarize(new(string, string)[16]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYi()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYI()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYh()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYi()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYI()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK())
		}.Select(((string, string) x) => new TdrWatchService.TdrHit(DateTime.Parse(x.Item1, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal), TdrWatchService.TdrKind.NvidiaError, 153, x.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL())).ToList(), window);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCV(), text25.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCv(), StringComparison.Ordinal), text25.Substring(0, Math.Min(120, text25.Length)));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCW(), text23 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCw(), text23);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCX(), EngineRids(fx, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCx()).Count == 0 && EngineRids(fx, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCY()).Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Sys(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCy(), U(2026, 9, 9, 20, 4, 10), U(2026, 9, 9, 20, 11, 30), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCZ());
		Sys(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DCz(), U(2026, 7, 28, 19, 5, 50), U(2026, 7, 28, 19, 24, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcA());
		Sys(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dca(), U(2026, 7, 27, 15, 10, 0), U(2026, 7, 27, 15, 31, 30), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcB());
		Sys(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcb(), U(2026, 7, 27, 18, 10, 30), U(2026, 7, 27, 18, 19, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcC());
		Sys(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcc(), U(2026, 9, 12, 14, 17, 40), U(2026, 9, 12, 16, 55, 30), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcD());
		Sys(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcd(), U(2026, 9, 6, 1, 8, 0), U(2026, 9, 6, 6, 49, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcE());
		Sys(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dce(), U(2026, 8, 9, 21, 45, 20), U(2026, 8, 9, 21, 52, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcF());
		Sys(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcf(), U(2026, 8, 9, 21, 54, 48), U(2026, 8, 9, 22, 0, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcF());
		Sys(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcG(), U(2026, 8, 9, 21, 54, 51), U(2026, 8, 9, 22, 0, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcg());
		Sys(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcH(), U(2026, 9, 19, 6, 27, 20), U(2026, 9, 19, 20, 31, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcg());
		string item6 = recs.Single(((long Rid, string Xml) r) => r.Rid == 209721).Xml;
		string text26 = RunMarkerService.SummarizeSystemCrash(new string[3]
		{
			Again(item6, 209790, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dch()),
			item6,
			Again(item6, 209755, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcI())
		}, U(2026, 8, 9, 21, 45, 20));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dci(), text26 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcJ(), text26);
		string text27 = recs.Single(((long Rid, string Xml) r) => r.Rid == 221113).Xml.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcK(), StringComparison.Ordinal);
		string text28 = RunMarkerService.SummarizeSystemCrash(new string[1] { text27 }, U(2026, 9, 6, 1, 8, 0));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dck(), text27.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcL(), StringComparison.Ordinal) && text28.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcl(), StringComparison.Ordinal), text28);
		string text29 = RunMarkerService.ReadSystemCrashRecordFor(U(2026, 7, 23, 9, 24, 0), U(2026, 7, 28, 19, 24, 0), fx, PathType.FilePath);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcM(), Regex.Matches(text29, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcm()).Count == 3 && text29.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcN(), StringComparison.Ordinal) && text29.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcn(), StringComparison.Ordinal) && !text29.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcO(), StringComparison.Ordinal), text29);
		string text30 = RunMarkerService.ReadSystemCrashRecordFor(U(2026, 9, 9, 20, 4, 10), U(2026, 9, 9, 20, 11, 30), Path.Combine(Path.GetDirectoryName(fx), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwe()), PathType.FilePath);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dco(), text30.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcP(), StringComparison.Ordinal), text30);
		var (previousOutcome, text31) = RunMarkerService.JudgeMarkerText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNz());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcp(), previousOutcome == RunMarkerService.PreviousOutcome.Died && text31 != null && text31.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcQ(), StringComparison.Ordinal) && !text31.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcq(), StringComparison.Ordinal), text31 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zb());
		var (previousOutcome2, text32) = RunMarkerService.JudgeMarkerText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNz(), (fx, PathType.FilePath));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcR(), previousOutcome2 == RunMarkerService.PreviousOutcome.Died && text32 != null && text32.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcr(), StringComparison.Ordinal) && text32.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcS(), StringComparison.Ordinal), text32 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zb());
		string value2;
		if (_fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcs());
			defaultInterpolatedStringHandler.AppendFormatted(_fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcT();
		}
		Console.WriteLine(value2);
		return (_fail != 0) ? 1 : 0;
		static string Again(string xml, int rid, string time)
		{
			string oldValue = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDk();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(31, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDL());
			defaultInterpolatedStringHandler2.AppendFormatted(rid);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDl());
			return xml.Replace(oldValue, defaultInterpolatedStringHandler2.ToStringAndClear(), StringComparison.Ordinal).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DDM(), time, StringComparison.Ordinal);
		}
		bool Passes(string q)
		{
			if (EngineRids(fx, q).SetEquals(new long[1] { 202630L }))
			{
				return Samples.All(((string Name, string Xml) s) => Eval(s.Xml, q));
			}
			return false;
		}
		void Sys(string text17, DateTime lastSeen, DateTime now, string want)
		{
			string text33 = RunMarkerService.ReadSystemCrashRecordFor(lastSeen, now, fx, PathType.FilePath);
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpH() + text17, text33 == want, text33);
		}
	}

	private static DateTime U(int y, int mo, int d, int h, int mi, int s)
	{
		return new DateTime(y, mo, d, h, mi, s, DateTimeKind.Utc);
	}

	private static string Attr(string xml, string name)
	{
		Match match = Regex.Match(xml, name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dct());
		if (!match.Success)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return match.Groups[1].Value;
	}

	internal static bool Eval(string eventXml, string query)
	{
		return Eval(eventXml, query, foldValues: true, stripNamespace: true);
	}

	private static bool Eval(string eventXml, string query, bool foldValues = true, bool stripNamespace = true)
	{
		string xml = (stripNamespace ? Regex.Replace(eventXml, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) : eventXml);
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		if (foldValues)
		{
			foreach (XmlAttribute item in xmlDocument.SelectNodes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcu()))
			{
				if (item.Name != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcV() && item.Prefix != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcV())
				{
					item.Value = item.Value.ToLowerInvariant();
				}
			}
			foreach (XmlNode item2 in xmlDocument.SelectNodes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcv()))
			{
				item2.Value = item2.Value?.ToLowerInvariant();
			}
			query = Regex.Replace(query, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcW(), (Match m) => m.Value.ToLowerInvariant());
		}
		return (bool)xmlDocument.CreateNavigator().Evaluate(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcw() + query + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
	}

	private static List<string> Disagreements(string[] battery, Dictionary<string, HashSet<long>> engine, List<(long Rid, string Xml)> recs, Func<string, string, bool> eval)
	{
		List<string> list = new List<string>();
		foreach (string text in battery)
		{
			foreach (var rec in recs)
			{
				long item = rec.Rid;
				string item2 = rec.Xml;
				bool flag = engine[text].Contains(item);
				if (eval(item2, text) != flag)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcX());
					defaultInterpolatedStringHandler.AppendFormatted(item);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcx());
					defaultInterpolatedStringHandler.AppendFormatted(flag);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcY());
					defaultInterpolatedStringHandler.AppendFormatted(text);
					list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
		}
		return list;
	}

	private static HashSet<long> EngineRids(string evtx, string query)
	{
		HashSet<long> hashSet = new HashSet<long>();
		using EventLogReader eventLogReader = new EventLogReader(new EventLogQuery(evtx, PathType.FilePath, query));
		for (EventRecord eventRecord = eventLogReader.ReadEvent(); eventRecord != null; eventRecord = eventLogReader.ReadEvent())
		{
			using (eventRecord)
			{
				long? recordId = eventRecord.RecordId;
				if (recordId.HasValue)
				{
					long valueOrDefault = recordId.GetValueOrDefault();
					hashSet.Add(valueOrDefault);
				}
			}
		}
		return hashSet;
	}

	private static List<(long Rid, string Xml)> ReadAll(string evtx)
	{
		List<(long, string)> list = new List<(long, string)>();
		using EventLogReader eventLogReader = new EventLogReader(new EventLogQuery(evtx, PathType.FilePath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adB()));
		for (EventRecord eventRecord = eventLogReader.ReadEvent(); eventRecord != null; eventRecord = eventLogReader.ReadEvent())
		{
			using (eventRecord)
			{
				list.Add((eventRecord.RecordId.GetValueOrDefault(-1L), eventRecord.ToXml()));
			}
		}
		return list;
	}

	internal static string? FindFixture()
	{
		string[] array = new string[2]
		{
			AppContext.BaseDirectory,
			Environment.CurrentDirectory
		};
		for (int i = 0; i < array.Length; i++)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(array[i]);
			int num = 0;
			while (directoryInfo != null && num < 12)
			{
				string text = Path.Combine(directoryInfo.FullName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DcZ());
				if (File.Exists(text))
				{
					return text;
				}
				num++;
				directoryInfo = directoryInfo.Parent;
			}
		}
		return null;
	}
}
