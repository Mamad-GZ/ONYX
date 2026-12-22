using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal static class RyujinBulkDiscovery
{
	internal static IEnumerable<Guid> Guids(params object?[] values)
	{
		return (from s in values.SelectMany((object v) =>
			{
				string[] result = ((!(v is string[] array)) ? ((v is string text) ? new string[1] { text } : Array.Empty<string>()) : array);
				return result;
			})
			select (!Guid.TryParse(s, out var result)) ? Guid.Empty : result into g
			where g != Guid.Empty
			select g).Distinct();
	}

	internal static bool Matches(string path, ushort pid)
	{
		if ((object)RyujinModel.ByPid(pid) == null || !path.StartsWith("\\\\?\\usb#", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		string[] array = path.Split('#');
		if (array.Length != 4 || array[2].Length == 0)
		{
			return false;
		}
		string[] tokens = array[1].Split('&');
		string[] expected = new string[3]
		{
			"vid_0b05",
			"pid_" + pid.ToString("x4"),
			"mi_00"
		};
		if (expected.All((string e) => tokens.Count((string t) => t.Equals(e, StringComparison.OrdinalIgnoreCase)) == 1))
		{
			return tokens.All((string t) => expected.Contains(t, StringComparer.OrdinalIgnoreCase) || (t.StartsWith("rev_", StringComparison.OrdinalIgnoreCase) && t.Length == 8 && t.Substring(4, t.Length - 4).All(Uri.IsHexDigit)));
		}
		return false;
	}

	internal static IReadOnlyList<string> Paths(ushort pid, IEnumerable<Guid> guids, Func<Guid, IReadOnlyList<string>> list)
	{
		return (from p in guids.Distinct().SelectMany(list)
			where Matches(p, pid)
			select p).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
	}

	internal static T? Open<T>(IReadOnlyList<string> paths, Func<string, (T? Link, int Error, string Stage)> open, Action<int, int, string> failed, out int error, out string stage) where T : class
	{
		error = 0;
		stage = "no_bulk_interface";
		for (int i = 0; i < paths.Count; i++)
		{
			(T, int, string) tuple = open(paths[i]);
			if (tuple.Item1 != null)
			{
				error = 0;
				stage = "ok";
				return tuple.Item1;
			}
			failed(i + 1, tuple.Item2, tuple.Item3);
			int num = error;
			if ((num != 5 && num != 32) || 1 == 0)
			{
				error = tuple.Item2;
				stage = tuple.Item3;
			}
		}
		return null;
	}
}
