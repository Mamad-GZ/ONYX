using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class LogExportService
{
	internal sealed record Result(string Path, string[] Missing)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHD());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FG());
			builder.Append((object?)Path);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHd());
			builder.Append(Missing);
			return true;
		}
	}

	internal static Result Save(string desktop, string mainLog, string helper)
	{
		if (string.IsNullOrWhiteSpace(desktop) || !Directory.Exists(desktop))
		{
			throw new DirectoryNotFoundException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAf());
		}
		string path = "ONYX" + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAG() + DateTime.Now.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgu(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()).Substring(0, 8) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAg();
		string text = Path.Combine(desktop, path);
		string text2 = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU();
		List<string> list = new List<string>();
		int num = 0;
		try
		{
			using (FileStream stream = new FileStream(text2, FileMode.CreateNew, FileAccess.Write, FileShare.None))
			{
				using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Create);
				(string, string)[] array = new(string, string)[2]
				{
					(mainLog, "onyx.log"),
					(helper, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVC())
				};
				for (int i = 0; i < array.Length; i++)
				{
					(string, string) tuple = array[i];
					FileStream fileStream;
					try
					{
						fileStream = new FileStream(tuple.Item1, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
					}
					catch (FileNotFoundException)
					{
						list.Add(tuple.Item2);
						continue;
					}
					catch (DirectoryNotFoundException)
					{
						list.Add(tuple.Item2);
						continue;
					}
					using (fileStream)
					{
						using Stream stream2 = zipArchive.CreateEntry(tuple.Item2, CompressionLevel.Optimal).Open();
						long num2 = fileStream.Length;
						byte[] array2 = new byte[81920];
						while (num2 > 0)
						{
							int num3 = fileStream.Read(array2, 0, (int)Math.Min(array2.Length, num2));
							if (num3 != 0)
							{
								stream2.Write(array2, 0, num3);
								num2 -= num3;
								continue;
							}
							break;
						}
					}
					num++;
				}
				if (num == 0)
				{
					throw new FileNotFoundException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAh());
				}
				RgbDiagnosticExport.Add(zipArchive, mainLog, helper);
				if (ReleaseIdentity.Current.Edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cc())
				{
					PingDiagnosticLog.AddToExport(zipArchive, mainLog, helper);
				}
				IntelGpuProviderDiagnostic.AddToExport(zipArchive);
				// Legacy updater diagnostics were removed with UpdateService. The
				// live updater writes update-result.log and update-result.json under
				// %LOCALAPPDATA%\ONYX; those are collected by the log export above.
				if (list.Count > 0)
				{
					using StreamWriter streamWriter = new StreamWriter(zipArchive.CreateEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAI()).Open());
					streamWriter.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAi() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list));
				}
			}
			File.Move(text2, text);
			return new Result(text, list.ToArray());
		}
		catch
		{
			try
			{
				File.Delete(text2);
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
			throw;
		}
	}
}
