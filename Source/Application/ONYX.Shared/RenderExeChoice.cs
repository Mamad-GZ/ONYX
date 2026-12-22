using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Shared;

internal static class RenderExeChoice
{
	internal readonly record struct Inputs(string? ForegroundCandidate, string? FirstRunningCandidate, string? SessionExe, bool SessionExeRunning, bool SessionExeIsLauncher)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTF());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTf());
			builder.Append((object?)ForegroundCandidate);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTG());
			builder.Append((object?)FirstRunningCandidate);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTg());
			builder.Append((object?)SessionExe);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTH());
			builder.Append(SessionExeRunning.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTh());
			builder.Append(SessionExeIsLauncher.ToString());
			return true;
		}
	}

	internal static string? Choose(in Inputs i)
	{
		if (!string.IsNullOrWhiteSpace(i.ForegroundCandidate))
		{
			return i.ForegroundCandidate;
		}
		if (!string.IsNullOrWhiteSpace(i.FirstRunningCandidate))
		{
			return i.FirstRunningCandidate;
		}
		if (i.SessionExeIsLauncher)
		{
			return null;
		}
		if (!i.SessionExeRunning)
		{
			return null;
		}
		if (!string.IsNullOrWhiteSpace(i.SessionExe))
		{
			return i.SessionExe;
		}
		return null;
	}

	internal static string? ChooseUserFolderTarget(string? current, IReadOnlyList<string> candidates, string? foreground, string? sessionExe)
	{
		bool hasRenderer = candidates.Any((string e) => !IsFolderBootstrap(e) && !IsCompanionExe(e));
		if (Eligible(current))
		{
			return current;
		}
		if (Eligible(foreground))
		{
			return foreground;
		}
		if (Eligible(sessionExe))
		{
			return sessionExe;
		}
		return candidates.FirstOrDefault(Eligible);
		bool Eligible(string? exe)
		{
			if (!string.IsNullOrWhiteSpace(exe) && !IsCompanionExe(exe) && (!hasRenderer || !IsFolderBootstrap(exe)))
			{
				return candidates.Contains<string>(exe, StringComparer.OrdinalIgnoreCase);
			}
			return false;
		}
	}

	internal static string? NextUserFolderTarget(string current, IReadOnlyList<string> candidates, IReadOnlySet<string> tried, string? foreground)
	{
		bool hasRenderer = candidates.Any((string e) => !IsFolderBootstrap(e) && !IsCompanionExe(e));
		if (Fresh(foreground))
		{
			return foreground;
		}
		foreach (string candidate in candidates)
		{
			if (Fresh(candidate))
			{
				return candidate;
			}
		}
		return null;
		bool Fresh(string? e)
		{
			if (!string.IsNullOrWhiteSpace(e) && !tried.Contains(e) && !string.Equals(e, current, StringComparison.OrdinalIgnoreCase) && candidates.Contains<string>(e, StringComparer.OrdinalIgnoreCase) && !IsCompanionExe(e))
			{
				if (hasRenderer)
				{
					return !IsFolderBootstrap(e);
				}
				return true;
			}
			return false;
		}
	}

	private static bool IsFolderBootstrap(string exe)
	{
		return string.Equals(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cr(), StringComparison.OrdinalIgnoreCase);
	}

	internal static bool IsCompanionExe(string exe)
	{
		string text = exe.ToLowerInvariant();
		bool flag = text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cS()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cs()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cT()) || text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ct(), StringComparison.Ordinal) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cU()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cu()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cV()) || text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cv(), StringComparison.Ordinal);
		if (!flag)
		{
			flag = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cW() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cw() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cX()) ? true : false);
		}
		return flag;
	}
}
