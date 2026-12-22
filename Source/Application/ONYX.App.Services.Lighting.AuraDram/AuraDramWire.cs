using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting.AuraDram;

internal static class AuraDramWire
{
	private const int MaxBytes = 65536;

	internal static async Task Write<T>(Stream stream, T value, CancellationToken token)
	{
		byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(value);
		int num = bytes.Length;
		if ((num < 1 || num > 65536) ? true : false)
		{
			throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrX());
		}
		await stream.WriteAsync(BitConverter.GetBytes(bytes.Length), token).ConfigureAwait(continueOnCapturedContext: false);
		await stream.WriteAsync(bytes, token).ConfigureAwait(continueOnCapturedContext: false);
		await stream.FlushAsync(token).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal static async Task<T> Read<T>(Stream stream, CancellationToken token)
	{
		byte[] header = new byte[4];
		await stream.ReadExactlyAsync(header, token).ConfigureAwait(continueOnCapturedContext: false);
		int num = BitConverter.ToInt32(header);
		if ((num < 1 || num > 65536) ? true : false)
		{
			throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrX());
		}
		byte[] bytes = new byte[num];
		await stream.ReadExactlyAsync(bytes, token).ConfigureAwait(continueOnCapturedContext: false);
		return JsonSerializer.Deserialize<T>(bytes) ?? throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grx());
	}
}
