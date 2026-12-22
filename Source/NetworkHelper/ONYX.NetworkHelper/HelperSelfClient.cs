using System;
using System.IO;
using System.IO.Pipes;
using System.Text.Json;

namespace ONYX.NetworkHelper;

internal static class HelperSelfClient
{
	private const int ConnectTimeoutMs = 3000;

	private const int ReadTimeoutMs = 60000;

	public static bool TryRestoreAll(out string summary)
	{
		return Send("sys_restore_all", out summary);
	}

	public static bool TryProbe(out string summary)
	{
		return Send("probe", out summary);
	}

	private static bool Send(string op, out string summary)
	{
		summary = string.Empty;
		try
		{
			using NamedPipeClientStream namedPipeClientStream = new NamedPipeClientStream(".", HelperProtocol.PipeName, PipeDirection.InOut, PipeOptions.None);
			namedPipeClientStream.Connect(3000);
			try
			{
				namedPipeClientStream.ReadMode = PipeTransmissionMode.Message;
			}
			catch
			{
			}
			byte[] array = JsonSerializer.SerializeToUtf8Bytes(new HelperRequest
			{
				Op = op
			}, HelperJsonContext.Default.HelperRequest);
			namedPipeClientStream.Write(array, 0, array.Length);
			namedPipeClientStream.Flush();
			byte[] array2 = ReadAll(namedPipeClientStream);
			if (array2.Length == 0)
			{
				summary = "no_response";
				return false;
			}
			HelperResponse helperResponse = JsonSerializer.Deserialize(array2, HelperJsonContext.Default.HelperResponse);
			if (helperResponse == null)
			{
				summary = "bad_response";
				return false;
			}
			summary = $"ok={helperResponse.Ok} applied={helperResponse.Applied} rejected={helperResponse.Rejected} helper={helperResponse.HelperVersion}" + (string.IsNullOrEmpty(helperResponse.Error) ? "" : (" err=" + helperResponse.Error)) + (string.IsNullOrEmpty(helperResponse.Fail) ? "" : (" failed=[" + helperResponse.Fail + "]"));
			return helperResponse.Ok;
		}
		catch (Exception ex)
		{
			summary = ex.GetType().Name;
			return false;
		}
	}

	private static byte[] ReadAll(NamedPipeClientStream pipe)
	{
		using MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[8192];
		long num = Environment.TickCount64 + 60000;
		while (Environment.TickCount64 < num)
		{
			int num2;
			try
			{
				num2 = pipe.Read(array, 0, array.Length);
			}
			catch
			{
				break;
			}
			if (num2 <= 0)
			{
				break;
			}
			memoryStream.Write(array, 0, num2);
			if ((pipe.ReadMode == PipeTransmissionMode.Message && pipe.IsMessageComplete) || memoryStream.Length > 524288)
			{
				break;
			}
		}
		return memoryStream.ToArray();
	}
}
