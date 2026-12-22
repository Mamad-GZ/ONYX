using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class UserGameLibrary
{
	public readonly record struct FolderShape(int Subdirs, bool HasExe, bool HasGameInternals)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GOv());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GOW());
			builder.Append(Subdirs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GOw());
			builder.Append(HasExe.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GOX());
			builder.Append(HasGameInternals.ToString());
			return true;
		}
	}

	public const int ProbeCap = 8;

	private const int KnownLibraryChildren = 2;

	private const int UnknownLibraryChildren = 4;

	private static readonly string[] LibraryNames = new string[18]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESL(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESl(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESM(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dDa(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESm(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESN(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESn(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESO(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESo(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESP(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESp(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESQ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESq(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DsL(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESR(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dDP(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESr(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESS()
	};

	public static readonly string[] GameInternalFolders = new string[24]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESs(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EST(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESt(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESU(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pg(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPS(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iQ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkU(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ot(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESu(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESV(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESv(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESW(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SM(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESw(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESX(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dcg(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dAS(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESx(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESY(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESy(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESZ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESz(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsA()
	};

	public const string LibraryRootReason = "همه\u200cی بازی\u200cهات توی این پوشه جمعن، پوشه\u200cی خود بازی رو بده.";

	public static string Normalize(string? path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return string.Empty;
		}
		try
		{
			string text = Path.GetFullPath(path.Trim().Replace('/', '\\'));
			if (text.Length > 3)
			{
				text = text.TrimEnd('\\');
			}
			return text;
		}
		catch
		{
			return string.Empty;
		}
	}

	public static bool IsDriveRoot(string normalized)
	{
		int length = normalized.Length;
		if (length < 2 || length > 3)
		{
			return false;
		}
		if (char.IsLetter(normalized[0]))
		{
			return normalized[1] == ':';
		}
		return false;
	}

	public static bool IsUnder(string parent, string child)
	{
		if (parent.Length == 0 || child.Length == 0)
		{
			return false;
		}
		if (string.Equals(parent, child, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		string value = (parent.EndsWith('\\') ? parent : (parent + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESH()));
		return child.StartsWith(value, StringComparison.OrdinalIgnoreCase);
	}

	public static IReadOnlyList<string> SystemFolders()
	{
		List<string> list = new List<string>();
		Add(Environment.SpecialFolder.Windows);
		Add(Environment.SpecialFolder.System);
		Add(Environment.SpecialFolder.SystemX86);
		Add(Environment.SpecialFolder.ProgramFiles);
		Add(Environment.SpecialFolder.ProgramFilesX86);
		Add(Environment.SpecialFolder.CommonApplicationData);
		Add(Environment.SpecialFolder.UserProfile);
		string text = Normalize(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
		if (text.Length > 0)
		{
			string text2 = Normalize(Path.GetDirectoryName(text) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			if (text2.Length > 0 && !IsDriveRoot(text2))
			{
				list.Add(text2);
			}
		}
		return list;
		void Add(Environment.SpecialFolder f)
		{
			string text3 = Normalize(Environment.GetFolderPath(f));
			if (text3.Length > 0)
			{
				list.Add(text3);
			}
		}
	}

	public static bool IsGameInternalFolder(string folderName)
	{
		return GameInternalFolders.Any((string n) => string.Equals(n, folderName, StringComparison.OrdinalIgnoreCase));
	}

	public static bool LooksLikeLibraryRoot(string normalized, FolderShape shape)
	{
		if (normalized.Length == 0)
		{
			return false;
		}
		if (shape.HasExe)
		{
			return false;
		}
		if (shape.HasGameInternals)
		{
			return false;
		}
		string name = Path.GetFileName(normalized);
		bool flag = LibraryNames.Any((string n) => string.Equals(n, name, StringComparison.OrdinalIgnoreCase));
		return shape.Subdirs >= (flag ? 2 : 4);
	}

	public static string? RejectReason(string normalized, IEnumerable<string> existing, IReadOnlyList<string> systemFolders, Func<string, bool> exists, Func<string, FolderShape> shape)
	{
		if (normalized.Length == 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESh();
		}
		if (IsDriveRoot(normalized))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESI();
		}
		foreach (string systemFolder in systemFolders)
		{
			if (IsUnder(normalized, systemFolder))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESi();
			}
		}
		if (!exists(normalized))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESJ();
		}
		foreach (string item in existing)
		{
			if (string.Equals(item, normalized, StringComparison.OrdinalIgnoreCase))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESj();
			}
			if (IsUnder(item, normalized))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESK();
			}
			if (IsUnder(normalized, item))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESk();
			}
		}
		if (LooksLikeLibraryRoot(normalized, shape(normalized)))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJi();
		}
		return null;
	}

	public static string SuggestName(string normalized)
	{
		if (normalized.Length == 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		string fileName = Path.GetFileName(normalized);
		if (fileName.Length <= 0)
		{
			return normalized;
		}
		return fileName;
	}

	public static UserGameFolder? Find(IReadOnlyList<UserGameFolder> games, string imagePath)
	{
		if (games.Count == 0 || string.IsNullOrEmpty(imagePath))
		{
			return null;
		}
		foreach (UserGameFolder game in games)
		{
			if (IsUnder(game.Path, imagePath))
			{
				return game;
			}
		}
		return null;
	}
}
