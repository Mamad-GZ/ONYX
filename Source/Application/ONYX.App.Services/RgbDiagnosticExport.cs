using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class RgbDiagnosticExport
{
	internal const int MaxRotatedBytes = 4194304;

	internal static void Add(ZipArchive zip, string mainLog, string helper)
	{
		RgbDiagnosticJournal.Current?.Flush();
		List<(string Name, string Status, long Bytes, string? Sha256)> items = new List<(string, string, long, string)>();
		List<RgbSupportCoverage.Snapshot> snapshots = new List<RgbSupportCoverage.Snapshot>();
		AddFile(Path.Combine(Path.GetDirectoryName(mainLog), "onyx.old.log"), "onyx.old.log", 4194304L);
		AddFile(helper + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eie(), 4194304L);
		(string, string)[] array = new(string, string)[2]
		{
			(mainLog, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW()),
			(helper, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEY())
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, string) tuple = array[i];
			string text = Path.Combine(Path.GetDirectoryName(tuple.Item1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.it());
			AddFile(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiF() + tuple.Item2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdu(), 8388608L, tuple.Item2);
			AddFile(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiF() + tuple.Item2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eif(), 8388608L);
		}
		using (Stream output = zip.CreateEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiG(), CompressionLevel.Optimal).Open())
		{
			RgbSupportCoverage.Write(output, snapshots);
		}
		using (StreamWriter streamWriter = new StreamWriter(zip.CreateEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eig(), CompressionLevel.Optimal).Open(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)))
		{
			streamWriter.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiH());
			streamWriter.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eih());
			streamWriter.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiI());
			streamWriter.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eii());
		}
		using (Stream utf8Json = zip.CreateEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiJ(), CompressionLevel.Optimal).Open())
		{
			using Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(utf8Json, new JsonWriterOptions
			{
				Indented = true
			});
			utf8JsonWriter.WriteStartObject();
			utf8JsonWriter.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dM(), 1);
			utf8JsonWriter.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eij(), DateTime.UtcNow);
			utf8JsonWriter.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eik());
			utf8JsonWriter.WriteStartArray(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiL());
			foreach (var item in items)
			{
				utf8JsonWriter.WriteStartObject();
				utf8JsonWriter.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw(), item.Name);
				utf8JsonWriter.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy(), item.Status);
				utf8JsonWriter.WriteNumber(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eil(), item.Bytes);
				if (item.Sha256 != null)
				{
					utf8JsonWriter.WriteString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiM(), item.Sha256);
				}
				utf8JsonWriter.WriteEndObject();
			}
			utf8JsonWriter.WriteEndArray();
			RgbSupportCoverage.WriteSources(utf8JsonWriter, snapshots);
			utf8JsonWriter.WriteEndObject();
			utf8JsonWriter.Flush();
		}
		void AddFile(string path, string name, long limit, string? currentRole = null)
		{
			string currentRole2 = currentRole;
			FileStream fileStream;
			try
			{
				fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			}
			catch (FileNotFoundException)
			{
				Unavailable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSs(), 0L);
				return;
			}
			catch (DirectoryNotFoundException)
			{
				Unavailable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSs(), 0L);
				return;
			}
			catch (UnauthorizedAccessException)
			{
				Unavailable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eim(), 0L);
				return;
			}
			catch (IOException)
			{
				Unavailable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiN(), 0L);
				return;
			}
			using (fileStream)
			{
				using MemoryStream memoryStream = new MemoryStream();
				long length;
				long num;
				try
				{
					length = fileStream.Length;
					if (length > limit)
					{
						Unavailable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ein(), length);
						return;
					}
					byte[] array2 = new byte[81920];
					num = length;
					while (num > 0)
					{
						int num2 = fileStream.Read(array2, 0, (int)Math.Min(array2.Length, num));
						if (num2 == 0)
						{
							break;
						}
						memoryStream.Write(array2, 0, num2);
						num -= num2;
					}
				}
				catch (IOException)
				{
					Unavailable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiN(), memoryStream.Length);
					return;
				}
				catch (UnauthorizedAccessException)
				{
					Unavailable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eim(), memoryStream.Length);
					return;
				}
				using Stream destination = zip.CreateEntry(name, CompressionLevel.Optimal).Open();
				memoryStream.Position = 0L;
				memoryStream.CopyTo(destination);
				string text2 = ((num == 0L) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eio() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiO());
				Memory<byte> memory = memoryStream.GetBuffer().AsMemory(0, checked((int)memoryStream.Length));
				items.Add((name, text2, memoryStream.Length, Convert.ToHexString(SHA256.HashData(memory.Span)).ToLowerInvariant()));
				if (currentRole2 != null)
				{
					snapshots.Add(RgbSupportCoverage.Read(currentRole2, name, text2, memory, length));
				}
			}
			void Unavailable(string status, long bytes)
			{
				items.Add((name, status, bytes, null));
				if (currentRole2 != null)
				{
					snapshots.Add(RgbSupportCoverage.Read(currentRole2, name, status, ReadOnlyMemory<byte>.Empty, bytes));
				}
			}
		}
	}
}
