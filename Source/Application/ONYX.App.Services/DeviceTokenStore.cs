using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class DeviceTokenStore
{
	public sealed record Saved(string DeviceUuid, string Token, long ExpiresAt, string? CallName, string? Phone, bool Complete = false, long UserId = 0L)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftv());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftW());
			builder.Append((object?)DeviceUuid);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftw());
			builder.Append((object?)Token);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Rz());
			builder.Append(ExpiresAt.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftX());
			builder.Append((object?)CallName);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftx());
			builder.Append((object?)Phone);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftY());
			builder.Append(Complete.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fty());
			builder.Append(UserId.ToString());
			return true;
		}
	}

	public enum TokenState
	{
		Ok,
		Missing,
		Expired,
		Foreign,
		Unreadable
	}

	private static readonly object Gate = new object();

	private static readonly byte[] Entropy = Encoding.UTF8.GetBytes(ReleaseIdentity.Current.TokenProtectionPurpose);

	private static readonly HashSet<string> SignedOutPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private static string FilePath => Path.Combine(MachineProfilePaths.Current.LocalDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtA());

	internal static bool HasSignOutMarker()
	{
		return HasSignOutMarker(FilePath);
	}

	internal static bool HasSignOutMarker(string filePath)
	{
		lock (Gate)
		{
			return SignedOutPaths.Contains(filePath) || File.Exists(filePath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dta());
		}
	}

	public static bool Save(Saved data)
	{
		return Save(FilePath, data);
	}

	internal static bool Save(string filePath, Saved data)
	{
		lock (Gate)
		{
			try
			{
				string directoryName = Path.GetDirectoryName(filePath);
				if (!string.IsNullOrEmpty(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				byte[] bytes = ProtectedData.Protect(JsonSerializer.SerializeToUtf8Bytes(data), Entropy, DataProtectionScope.CurrentUser);
				string text = filePath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU();
				File.WriteAllBytes(text, bytes);
				File.Move(text, filePath, overwrite: true);
				if (File.Exists(filePath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dta()))
				{
					File.Delete(filePath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dta());
				}
				SignedOutPaths.Remove(filePath);
				return true;
			}
			catch (Exception ex)
			{
				LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtB(), ex);
				return false;
			}
		}
	}

	public static Saved? Load()
	{
		return Read().Data;
	}

	internal static bool SaveIfCurrent(Saved expected, Saved replacement)
	{
		return SaveIfCurrent(FilePath, expected, replacement);
	}

	internal static bool SaveIfCurrent(string filePath, Saved expected, Saved replacement)
	{
		lock (Gate)
		{
			return Read(filePath).Data == expected && Save(filePath, replacement);
		}
	}

	public static (TokenState State, Saved? Data) Read()
	{
		return Read(FilePath);
	}

	internal static (TokenState State, Saved? Data) Read(string filePath)
	{
		lock (Gate)
		{
			try
			{
				if (SignedOutPaths.Contains(filePath) || File.Exists(filePath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dta()))
				{
					return (State: TokenState.Missing, Data: null);
				}
				if (!File.Exists(filePath))
				{
					return (State: TokenState.Missing, Data: null);
				}
				Saved saved = JsonSerializer.Deserialize<Saved>(ProtectedData.Unprotect(File.ReadAllBytes(filePath), Entropy, DataProtectionScope.CurrentUser));
				if ((object)saved == null || string.IsNullOrWhiteSpace(saved.Token) || string.IsNullOrWhiteSpace(saved.DeviceUuid))
				{
					return (State: TokenState.Missing, Data: null);
				}
				if (saved.ExpiresAt > 0 && DateTimeOffset.FromUnixTimeSeconds(saved.ExpiresAt) <= DateTimeOffset.UtcNow)
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtb());
					return (State: TokenState.Expired, Data: null);
				}
				return (State: TokenState.Ok, Data: saved);
			}
			catch (CryptographicException)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtC());
				Clear(filePath);
				return (State: TokenState.Foreign, Data: null);
			}
			catch (Exception ex2)
			{
				LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtc(), ex2);
				return (State: TokenState.Unreadable, Data: null);
			}
		}
	}

	public static bool Exists()
	{
		lock (Gate)
		{
			try
			{
				return File.Exists(FilePath);
			}
			catch
			{
				return false;
			}
		}
	}

	public static void Clear()
	{
		Clear(FilePath);
	}

	internal static void Clear(string filePath)
	{
		lock (Gate)
		{
			SignedOutPaths.Add(filePath);
			try
			{
				string directoryName = Path.GetDirectoryName(filePath);
				if (!string.IsNullOrEmpty(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				File.WriteAllText(filePath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dta(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtD());
			}
			catch (Exception ex)
			{
				LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtd(), ex);
			}
			try
			{
				if (File.Exists(filePath))
				{
					File.Delete(filePath);
				}
			}
			catch (Exception ex2)
			{
				LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtE(), ex2);
			}
		}
	}
}
