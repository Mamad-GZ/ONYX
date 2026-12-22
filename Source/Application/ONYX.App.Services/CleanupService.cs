using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class CleanupService
{
	public sealed record CleanupTarget(string Key, string Name, IReadOnlyList<string> Paths, bool Indexed)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftB());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.El());
			builder.Append((object?)Key);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftb());
			builder.Append(Paths);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftC());
			builder.Append(Indexed.ToString());
			return true;
		}
	}

	public sealed record CleanupItem(string Key, string Name, long Bytes, int Files, IReadOnlyList<string> Paths)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftc());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.El());
			builder.Append((object?)Key);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qi());
			builder.Append(Bytes.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftD());
			builder.Append(Files.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftb());
			builder.Append(Paths);
			return true;
		}
	}

	public sealed record CleanupScan(IReadOnlyList<CleanupItem> Items, int MissingPaths, int TotalPaths)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftd());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftE());
			builder.Append(Items);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fte());
			builder.Append(MissingPaths.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftF());
			builder.Append(TotalPaths.ToString());
			return true;
		}
	}

	public sealed record CleanupResult(long BytesFreed, int FilesDeleted, int TargetsCleaned, int Skipped, IReadOnlyList<string> LockedNames)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftf());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftG());
			builder.Append(BytesFreed.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftg());
			builder.Append(FilesDeleted.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftH());
			builder.Append(TargetsCleaned.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fth());
			builder.Append(Skipped.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftI());
			builder.Append(LockedNames);
			return true;
		}
	}

	public sealed record CleanupProgress(string Name, long Bytes)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fti());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBa());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qi());
			builder.Append(Bytes.ToString());
			return true;
		}
	}

	private static readonly TimeSpan TempMinAge = TimeSpan.FromHours(1.0);

	private readonly string _local;

	private readonly string _localLow;

	private readonly string _temp;

	private readonly string _appData;

	private static readonly (string Exe, string Name)[] KnownLaunchers = new(string, string)[9]
	{
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsI()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsJ()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsK()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsL()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsL()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsm()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsm()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsO()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dso(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsP())
	};

	private const string TmpSuffix = ".pgclean-tmp";

	public int TotalPaths => Targets().Sum((CleanupTarget t) => t.Paths.Count);

	public CleanupService()
	{
		_local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
		_appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
		_temp = Path.GetTempPath();
		_localLow = Path.GetFullPath(Path.Combine(_local, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSW()));
	}

	public static IReadOnlyList<string> RunningLaunchers()
	{
		List<string> list = new List<string>();
		try
		{
			HashSet<string> hashSet = new HashSet<string>(Process.GetProcesses().Select(delegate(Process p)
			{
				try
				{
					return p.ProcessName;
				}
				catch
				{
					return string.Empty;
				}
			}), StringComparer.OrdinalIgnoreCase);
			(string, string)[] knownLaunchers = KnownLaunchers;
			for (int i = 0; i < knownLaunchers.Length; i++)
			{
				var (item, item2) = knownLaunchers[i];
				if (hashSet.Contains(item) && !list.Contains(item2))
				{
					list.Add(item2);
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public Task<CleanupScan> ScanAsync()
	{
		return Task.Run((Func<CleanupScan>)Scan);
	}

	private CleanupScan Scan()
	{
		List<CleanupItem> list = new List<CleanupItem>();
		int num = 0;
		int num2 = 0;
		foreach (CleanupTarget item in Targets())
		{
			long num3 = 0L;
			int num4 = 0;
			List<string> list2 = new List<string>();
			foreach (string path in item.Paths)
			{
				num++;
				if (Directory.Exists(path))
				{
					var (num5, num6) = MeasureDirectory(path, !item.Indexed);
					if (num6 != 0 || num5 != 0L)
					{
						num3 += num5;
						num4 += num6;
						list2.Add(path);
						num2++;
					}
				}
			}
			if (list2.Count > 0)
			{
				list.Add(new CleanupItem(item.Key, item.Name, num3, num4, list2));
			}
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSw());
		defaultInterpolatedStringHandler.AppendFormatted(list.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSX());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSx());
		defaultInterpolatedStringHandler.AppendFormatted(list.Sum((CleanupItem i) => i.Bytes) / 1048576);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSY());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		return new CleanupScan(list, num - num2, num);
	}

	private static (long Bytes, int Files) MeasureDirectory(string dir, bool skipFresh = false)
	{
		FileInfo[] array = EnumerateFiles(dir);
		long num = 0L;
		int num2 = 0;
		DateTime utcNow = DateTime.UtcNow;
		FileInfo[] array2 = array;
		foreach (FileInfo fileInfo in array2)
		{
			try
			{
				if (fileInfo.LinkTarget == null && (!skipFresh || !IsFresh(fileInfo, utcNow)))
				{
					num += fileInfo.Length;
					num2++;
				}
			}
			catch
			{
			}
		}
		return (Bytes: num, Files: num2);
	}

	private static FileInfo[] EnumerateFiles(string dir)
	{
		DirectoryInfo directoryInfo;
		try
		{
			directoryInfo = new DirectoryInfo(dir);
		}
		catch
		{
			return Array.Empty<FileInfo>();
		}
		try
		{
			return directoryInfo.GetFiles(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adB(), SearchOption.AllDirectories);
		}
		catch
		{
			try
			{
				return directoryInfo.GetFiles();
			}
			catch
			{
				return Array.Empty<FileInfo>();
			}
		}
	}

	public Task<CleanupResult> RunAsync(IEnumerable<string> keys, IProgress<CleanupProgress>? progress = null)
	{
		IProgress<CleanupProgress> progress2 = progress;
		HashSet<string> set = new HashSet<string>(keys, StringComparer.OrdinalIgnoreCase);
		return Task.Run(() => Run(set, progress2));
	}

	private CleanupResult Run(HashSet<string> keys, IProgress<CleanupProgress>? progress)
	{
		long num = 0L;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		int num5 = 0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		foreach (CleanupTarget item in Targets())
		{
			if (!keys.Contains(item.Key))
			{
				list.Add(item.Key + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSy());
				continue;
			}
			progress?.Report(new CleanupProgress(item.Name, num));
			bool flag = false;
			foreach (string path in item.Paths)
			{
				if (!Directory.Exists(path))
				{
					num5++;
					continue;
				}
				int num6 = 0;
				long num7;
				int num8;
				if (!item.Indexed)
				{
					(num7, num8, num6) = CleanTempContents(path);
				}
				else
				{
					SweepLeftovers(path);
					(long Bytes, int Files, bool Locked) tuple2 = CleanIndexedCache(path);
					(num7, num8, _) = tuple2;
					if (tuple2.Locked)
					{
						flag = true;
						list.Add(item.Key + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSZ() + path);
						continue;
					}
				}
				if (num8 > 0 || num7 > 0)
				{
					num3++;
				}
				num += num7;
				num2 += num8;
				num4 += num6;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 5);
				defaultInterpolatedStringHandler.AppendFormatted(item.Key);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
				defaultInterpolatedStringHandler.AppendFormatted(num8);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSz());
				defaultInterpolatedStringHandler.AppendFormatted(FormatBytes(num7));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
				defaultInterpolatedStringHandler.AppendFormatted(num6);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsA());
				defaultInterpolatedStringHandler.AppendFormatted(path);
				list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				progress?.Report(new CleanupProgress(item.Name, num));
			}
			if (flag)
			{
				list2.Add(item.Name);
			}
		}
		if (num5 > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsa());
			defaultInterpolatedStringHandler.AppendFormatted(num5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsB());
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (list2.Count > 0)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsb() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list2) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
		string level = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NC();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsC());
		defaultInterpolatedStringHandler.AppendFormatted(num / 1048576);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsc());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSz());
		defaultInterpolatedStringHandler.AppendFormatted(num3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsD());
		LogService.Block(level, defaultInterpolatedStringHandler.ToStringAndClear(), list, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsd());
		return new CleanupResult(num, num2, num3, num4, list2);
	}

	private static string FormatBytes(long b)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (b < 1048576)
		{
			if (b < 1024)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
				defaultInterpolatedStringHandler.AppendFormatted(b);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsE());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler.AppendFormatted(b / 1024);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VN());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
		defaultInterpolatedStringHandler.AppendFormatted(b / 1048576);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSY());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private IEnumerable<CleanupTarget> Targets()
	{
		yield return new CleanupTarget(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftJ(), new string[1] { _temp }, Indexed: false);
		yield return new CleanupTarget(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftK(), new string[2]
		{
			Path.Combine(_local, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftk()),
			Path.Combine(_local, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftL())
		}, Indexed: true);
		yield return new CleanupTarget(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftl(), new string[5]
		{
			Path.Combine(_localLow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftm()),
			Path.Combine(_localLow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftN()),
			Path.Combine(_local, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftm()),
			Path.Combine(_local, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftN()),
			Path.Combine(_appData, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftn())
		}, Indexed: true);
		yield return new CleanupTarget(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftO(), new string[4]
		{
			Path.Combine(_local, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fto()),
			Path.Combine(_local, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftP()),
			Path.Combine(_local, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftN()),
			Path.Combine(_local, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftp())
		}, Indexed: true);
		yield return new CleanupTarget(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftq(), new string[1] { Path.Combine(_local, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftR()) }, Indexed: true);
		yield return new CleanupTarget(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftS(), new string[1] { Path.Combine(_local, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fts(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftT()) }, Indexed: true);
	}

	private static (long Bytes, int Files, bool Locked) CleanIndexedCache(string dir)
	{
		string directoryName = Path.GetDirectoryName(dir);
		if (string.IsNullOrEmpty(directoryName))
		{
			return (Bytes: 0L, Files: 0, Locked: true);
		}
		string text = Path.Combine(directoryName, Path.GetFileName(dir) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dse());
		try
		{
			if (Directory.Exists(text))
			{
				Directory.Delete(text, recursive: true);
			}
		}
		catch
		{
		}
		try
		{
			Directory.Move(dir, text);
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsF());
			defaultInterpolatedStringHandler.AppendFormatted(dir);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsf());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return (Bytes: 0L, Files: 0, Locked: true);
		}
		var (item, item2) = MeasureDirectory(text);
		try
		{
			Directory.Delete(text, recursive: true);
		}
		catch (Exception ex2)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(38, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsG());
			defaultInterpolatedStringHandler2.AppendFormatted(text);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dsg());
			defaultInterpolatedStringHandler2.AppendFormatted(ex2.GetType().Name);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		try
		{
			Directory.CreateDirectory(dir);
		}
		catch
		{
		}
		return (Bytes: item, Files: item2, Locked: false);
	}

	private static void SweepLeftovers(string dir)
	{
		string directoryName = Path.GetDirectoryName(dir);
		if (string.IsNullOrEmpty(directoryName) || !Directory.Exists(directoryName))
		{
			return;
		}
		try
		{
			string[] directories = Directory.GetDirectories(directoryName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsH());
			foreach (string path in directories)
			{
				try
				{
					Directory.Delete(path, recursive: true);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private static (long Bytes, int Files, int Skipped) CleanTempContents(string dir)
	{
		long num = 0L;
		int num2 = 0;
		int num3 = 0;
		DateTime utcNow = DateTime.UtcNow;
		FileInfo[] array = EnumerateFiles(dir);
		foreach (FileInfo fileInfo in array)
		{
			try
			{
				if (fileInfo.LinkTarget == null && !IsFresh(fileInfo, utcNow))
				{
					long length = fileInfo.Length;
					fileInfo.Attributes = FileAttributes.Normal;
					fileInfo.Delete();
					num += length;
					num2++;
				}
			}
			catch
			{
				num3++;
			}
		}
		try
		{
			DirectoryInfo[] directories = new DirectoryInfo(dir).GetDirectories();
			foreach (DirectoryInfo directoryInfo in directories)
			{
				try
				{
					if (directoryInfo.LinkTarget == null && !directoryInfo.EnumerateFileSystemInfos().Any())
					{
						directoryInfo.Delete(recursive: true);
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return (Bytes: num, Files: num2, Skipped: num3);
	}

	private static bool IsFresh(FileInfo f, DateTime nowUtc)
	{
		try
		{
			DateTime dateTime = ((f.LastWriteTimeUtc > f.CreationTimeUtc) ? f.LastWriteTimeUtc : f.CreationTimeUtc);
			return nowUtc - dateTime < TempMinAge;
		}
		catch
		{
			return true;
		}
	}
}
