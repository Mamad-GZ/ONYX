using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class LegacyGpuRecoveryArchive
{
	internal static bool TrySave(string stateFile, string loadedState, AmdLegacyRecoveryProof proof)
	{
		bool flag;
		try
		{
			using FileStream fileStream = new FileStream(stateFile, FileMode.Open, FileAccess.Read, FileShare.Read);
			long length = fileStream.Length;
			flag = ((length < 1 || length > 1048576) ? true : false);
			if (flag)
			{
				flag = false;
			}
			else
			{
				byte[] array = new byte[(int)fileStream.Length];
				fileStream.ReadExactly(array);
				byte[] bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new
				{
					Schema = 1,
					OriginalFileBase64 = Convert.ToBase64String(array),
					LoadedState = loadedState,
					Proof = proof
				}));
				string text = Path.Combine(Path.GetDirectoryName(stateFile), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZo());
				Directory.CreateDirectory(text);
				if ((File.GetAttributes(text) & FileAttributes.ReparsePoint) != 0)
				{
					flag = false;
				}
				else
				{
					string path = Path.Combine(text, Convert.ToHexString(SHA256.HashData(bytes)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRZ());
					if (!File.Exists(path))
					{
						using FileStream fileStream2 = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
						fileStream2.Write(bytes);
						fileStream2.Flush(flushToDisk: true);
					}
					using FileStream fileStream3 = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
					if (fileStream3.Length != bytes.Length)
					{
						flag = false;
					}
					else
					{
						byte[] array2 = new byte[bytes.Length];
						fileStream3.ReadExactly(array2);
						flag = array2.AsSpan().SequenceEqual(bytes);
					}
				}
			}
		}
		catch
		{
			flag = false;
		}
		return flag;
	}
}
