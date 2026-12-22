using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Runtime.Versioning;
using Microsoft.Data.Sqlite;
using ONYX.App;

namespace ONYX.NetworkHelper;

[SupportedOSPlatform("windows")]
public static class NetUsageStore
{
	public sealed record Sample(string AppKey, string Name, string Exe, string Publisher, long Up, long Down, string Via = "");

	public sealed record AppRow(string AppKey, string Name, string Exe, string Publisher, long Up, long Down, string Via);

	public sealed record SeriesPoint(long Bucket, long Up, long Down);

	public const int Tier5Min = 0;

	public const int TierHour = 1;

	public const int TierDay = 2;

	private const int Keep5MinDays = 7;

	private const int KeepHourDays = 90;

	private static readonly string DefaultDbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), InstallationIdentity.Current.FolderName, "netusage.db");

	internal static string DbPathOverride = "";

	private static readonly object Gate = new object();

	private static SqliteConnection? _conn;

	private static string DbPath
	{
		get
		{
			if (DbPathOverride.Length <= 0)
			{
				return DefaultDbPath;
			}
			return DbPathOverride;
		}
	}

	private static string ConnString => new SqliteConnectionStringBuilder
	{
		DataSource = DbPath,
		Mode = SqliteOpenMode.ReadWriteCreate,
		Cache = SqliteCacheMode.Private,
		Pooling = false
	}.ToString();

	private static SqliteConnection Conn()
	{
		SqliteConnection conn = _conn;
		if (conn != null && conn.State == ConnectionState.Open)
		{
			return _conn;
		}
		Directory.CreateDirectory(Path.GetDirectoryName(DbPath));
		SqliteConnection sqliteConnection = new SqliteConnection(ConnString);
		sqliteConnection.Open();
		Exec(sqliteConnection, "PRAGMA journal_mode=WAL;PRAGMA synchronous=NORMAL;PRAGMA busy_timeout=3000;CREATE TABLE IF NOT EXISTS apps( app_key TEXT PRIMARY KEY, name TEXT NOT NULL DEFAULT '', exe TEXT NOT NULL DEFAULT '', publisher TEXT NOT NULL DEFAULT '', seen INTEGER NOT NULL DEFAULT 0);CREATE TABLE IF NOT EXISTS usage( tier INTEGER NOT NULL, bucket INTEGER NOT NULL, app_key TEXT NOT NULL, via TEXT NOT NULL DEFAULT '', up INTEGER NOT NULL DEFAULT 0, down INTEGER NOT NULL DEFAULT 0, PRIMARY KEY(tier,bucket,app_key,via)) WITHOUT ROWID;");
		MigrateAddVia(sqliteConnection);
		_conn = sqliteConnection;
		return sqliteConnection;
	}

	private static void MigrateAddVia(SqliteConnection c)
	{
		try
		{
			bool flag = false;
			using (SqliteCommand sqliteCommand = c.CreateCommand())
			{
				sqliteCommand.CommandText = "PRAGMA table_info(usage);";
				using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
				while (sqliteDataReader.Read())
				{
					if (string.Equals(sqliteDataReader.GetString(1), "via", StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
					}
				}
			}
			if (!flag)
			{
				Exec(c, "DROP TABLE IF EXISTS usage;CREATE TABLE usage( tier INTEGER NOT NULL, bucket INTEGER NOT NULL, app_key TEXT NOT NULL, via TEXT NOT NULL DEFAULT '', up INTEGER NOT NULL DEFAULT 0, down INTEGER NOT NULL DEFAULT 0, PRIMARY KEY(tier,bucket,app_key,via)) WITHOUT ROWID;");
			}
		}
		catch
		{
		}
	}

	private static void Exec(SqliteConnection c, string sql)
	{
		using SqliteCommand sqliteCommand = c.CreateCommand();
		sqliteCommand.CommandText = sql;
		sqliteCommand.ExecuteNonQuery();
	}

	public static long BucketOf(DateTimeOffset now, int tier)
	{
		DateTimeOffset dateTimeOffset = now.ToLocalTime();
		return (tier switch
		{
			0 => new DateTimeOffset(dateTimeOffset.Year, dateTimeOffset.Month, dateTimeOffset.Day, dateTimeOffset.Hour, dateTimeOffset.Minute / 5 * 5, 0, dateTimeOffset.Offset), 
			1 => new DateTimeOffset(dateTimeOffset.Year, dateTimeOffset.Month, dateTimeOffset.Day, dateTimeOffset.Hour, 0, 0, dateTimeOffset.Offset), 
			_ => new DateTimeOffset(dateTimeOffset.Year, dateTimeOffset.Month, dateTimeOffset.Day, 0, 0, 0, dateTimeOffset.Offset), 
		}).ToUnixTimeSeconds();
	}

	public static void Write(IReadOnlyCollection<Sample> samples, DateTimeOffset now)
	{
		if (samples.Count == 0)
		{
			return;
		}
		lock (Gate)
		{
			SqliteConnection sqliteConnection = Conn();
			using SqliteTransaction sqliteTransaction = sqliteConnection.BeginTransaction();
			using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
			sqliteCommand.Transaction = sqliteTransaction;
			sqliteCommand.CommandText = "INSERT INTO apps(app_key,name,exe,publisher,seen) VALUES($k,$n,$e,$p,$s) ON CONFLICT(app_key) DO UPDATE SET  name=CASE WHEN length($n)>0 THEN $n ELSE name END, exe=CASE WHEN length($e)>0 THEN $e ELSE exe END, publisher=CASE WHEN length($p)>0 THEN $p ELSE publisher END, seen=$s";
			SqliteParameter sqliteParameter = sqliteCommand.Parameters.Add("$k", SqliteType.Text);
			SqliteParameter sqliteParameter2 = sqliteCommand.Parameters.Add("$n", SqliteType.Text);
			SqliteParameter sqliteParameter3 = sqliteCommand.Parameters.Add("$e", SqliteType.Text);
			SqliteParameter sqliteParameter4 = sqliteCommand.Parameters.Add("$p", SqliteType.Text);
			SqliteParameter sqliteParameter5 = sqliteCommand.Parameters.Add("$s", SqliteType.Integer);
			using SqliteCommand sqliteCommand2 = sqliteConnection.CreateCommand();
			sqliteCommand2.Transaction = sqliteTransaction;
			sqliteCommand2.CommandText = "INSERT INTO usage(tier,bucket,app_key,via,up,down) VALUES($t,$b,$k,$v,$u,$d) ON CONFLICT(tier,bucket,app_key,via) DO UPDATE SET up=up+$u, down=down+$d";
			SqliteParameter sqliteParameter6 = sqliteCommand2.Parameters.Add("$t", SqliteType.Integer);
			SqliteParameter sqliteParameter7 = sqliteCommand2.Parameters.Add("$b", SqliteType.Integer);
			SqliteParameter sqliteParameter8 = sqliteCommand2.Parameters.Add("$k", SqliteType.Text);
			SqliteParameter sqliteParameter9 = sqliteCommand2.Parameters.Add("$v", SqliteType.Text);
			SqliteParameter sqliteParameter10 = sqliteCommand2.Parameters.Add("$u", SqliteType.Integer);
			SqliteParameter sqliteParameter11 = sqliteCommand2.Parameters.Add("$d", SqliteType.Integer);
			long num = now.ToUnixTimeSeconds();
			long[] array = new long[3]
			{
				BucketOf(now, 0),
				BucketOf(now, 1),
				BucketOf(now, 2)
			};
			foreach (Sample sample in samples)
			{
				sqliteParameter.Value = sample.AppKey;
				sqliteParameter2.Value = sample.Name;
				sqliteParameter3.Value = sample.Exe;
				sqliteParameter4.Value = sample.Publisher;
				sqliteParameter5.Value = num;
				sqliteCommand.ExecuteNonQuery();
				if (sample.Up > 0 || sample.Down > 0)
				{
					sqliteParameter8.Value = sample.AppKey;
					sqliteParameter9.Value = sample.Via;
					sqliteParameter10.Value = sample.Up;
					sqliteParameter11.Value = sample.Down;
					for (int i = 0; i < 3; i++)
					{
						sqliteParameter6.Value = i;
						sqliteParameter7.Value = array[i];
						sqliteCommand2.ExecuteNonQuery();
					}
				}
			}
			sqliteTransaction.Commit();
		}
	}

	public static (List<AppRow> Apps, List<SeriesPoint> Series) Query(int tier, long fromUnix, long toUnix, int maxApps = 500)
	{
		List<AppRow> list = new List<AppRow>();
		List<SeriesPoint> list2 = new List<SeriesPoint>();
		bool flag = ((tier < 0 || tier > 2) ? true : false);
		if (flag || toUnix <= fromUnix)
		{
			return (Apps: list, Series: list2);
		}
		lock (Gate)
		{
			SqliteConnection sqliteConnection = Conn();
			using (SqliteCommand sqliteCommand = sqliteConnection.CreateCommand())
			{
				sqliteCommand.CommandText = "SELECT u.app_key, COALESCE(a.name,''), COALESCE(a.exe,''), COALESCE(a.publisher,''), SUM(u.up), SUM(u.down), u.via FROM usage u LEFT JOIN apps a ON a.app_key=u.app_key WHERE u.tier=$t AND u.bucket>=$f AND u.bucket<$e GROUP BY u.app_key, u.via ORDER BY SUM(u.up)+SUM(u.down) DESC LIMIT $m";
				sqliteCommand.Parameters.AddWithValue("$t", tier);
				sqliteCommand.Parameters.AddWithValue("$f", fromUnix);
				sqliteCommand.Parameters.AddWithValue("$e", toUnix);
				sqliteCommand.Parameters.AddWithValue("$m", maxApps);
				using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
				while (sqliteDataReader.Read())
				{
					list.Add(new AppRow(sqliteDataReader.GetString(0), sqliteDataReader.GetString(1), sqliteDataReader.GetString(2), sqliteDataReader.GetString(3), sqliteDataReader.GetInt64(4), sqliteDataReader.GetInt64(5), sqliteDataReader.GetString(6)));
				}
			}
			using SqliteCommand sqliteCommand2 = sqliteConnection.CreateCommand();
			sqliteCommand2.CommandText = "SELECT bucket, SUM(up), SUM(down) FROM usage WHERE tier=$t AND bucket>=$f AND bucket<$e GROUP BY bucket ORDER BY bucket";
			sqliteCommand2.Parameters.AddWithValue("$t", tier);
			sqliteCommand2.Parameters.AddWithValue("$f", fromUnix);
			sqliteCommand2.Parameters.AddWithValue("$e", toUnix);
			using SqliteDataReader sqliteDataReader2 = sqliteCommand2.ExecuteReader();
			while (sqliteDataReader2.Read())
			{
				list2.Add(new SeriesPoint(sqliteDataReader2.GetInt64(0), sqliteDataReader2.GetInt64(1), sqliteDataReader2.GetInt64(2)));
			}
		}
		return (Apps: list, Series: list2);
	}

	public static long? FirstBucket()
	{
		lock (Gate)
		{
			using SqliteCommand sqliteCommand = Conn().CreateCommand();
			sqliteCommand.CommandText = "SELECT MIN(bucket) FROM usage WHERE tier=$t";
			sqliteCommand.Parameters.AddWithValue("$t", 2);
			object obj = sqliteCommand.ExecuteScalar();
			bool flag = ((obj == null || obj is DBNull) ? true : false);
			return flag ? ((long?)null) : new long?(Convert.ToInt64(obj));
		}
	}

	public static void Purge()
	{
		lock (Gate)
		{
			SqliteConnection c = Conn();
			Exec(c, "DELETE FROM usage; DELETE FROM apps;");
			Exec(c, "PRAGMA wal_checkpoint(TRUNCATE); VACUUM;");
		}
	}

	public static void Maintain(DateTimeOffset now)
	{
		lock (Gate)
		{
			SqliteConnection sqliteConnection = Conn();
			using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
			sqliteCommand.CommandText = "DELETE FROM usage WHERE tier=$t0 AND bucket<$c0; DELETE FROM usage WHERE tier=$t1 AND bucket<$c1;";
			sqliteCommand.Parameters.AddWithValue("$t0", 0);
			sqliteCommand.Parameters.AddWithValue("$c0", now.AddDays(-7.0).ToUnixTimeSeconds());
			sqliteCommand.Parameters.AddWithValue("$t1", 1);
			sqliteCommand.Parameters.AddWithValue("$c1", now.AddDays(-90.0).ToUnixTimeSeconds());
			sqliteCommand.ExecuteNonQuery();
			Exec(sqliteConnection, "PRAGMA wal_checkpoint(TRUNCATE);");
		}
	}

	public static void Close()
	{
		lock (Gate)
		{
			try
			{
				_conn?.Close();
			}
			catch
			{
			}
			_conn = null;
		}
	}
}
