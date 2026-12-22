using System;
using System.Buffers.Binary;
using ONYX.App;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class RgbAudioShm
{
	public const int Size = 44;

	public const uint Magic = 1430341456u;

	public const ushort Version = 1;

	public const int StaleMs = 400;

	public static string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fm() + StoreEdition.DataFolder + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fj();

	public static void Write(Span<byte> b, uint seq, long tickMs, in RgbAudio a)
	{
		BinaryPrimitives.WriteUInt32LittleEndian(b, 1430341456u);
		ref Span<byte> reference = ref b;
		BinaryPrimitives.WriteUInt16LittleEndian(reference.Slice(4, reference.Length - 4), 1);
		reference = ref b;
		BinaryPrimitives.WriteUInt16LittleEndian(reference.Slice(6, reference.Length - 6), 0);
		reference = ref b;
		BinaryPrimitives.WriteUInt32LittleEndian(reference.Slice(8, reference.Length - 8), seq);
		reference = ref b;
		BinaryPrimitives.WriteUInt32LittleEndian(reference.Slice(12, reference.Length - 12), 0u);
		reference = ref b;
		BinaryPrimitives.WriteInt64LittleEndian(reference.Slice(16, reference.Length - 16), tickMs);
		reference = ref b;
		BinaryPrimitives.WriteSingleLittleEndian(reference.Slice(24, reference.Length - 24), (float)a.Level);
		reference = ref b;
		BinaryPrimitives.WriteSingleLittleEndian(reference.Slice(28, reference.Length - 28), (float)a.Bass);
		reference = ref b;
		BinaryPrimitives.WriteSingleLittleEndian(reference.Slice(32, reference.Length - 32), (float)a.Mid);
		reference = ref b;
		BinaryPrimitives.WriteSingleLittleEndian(reference.Slice(36, reference.Length - 36), (float)a.Treble);
		reference = ref b;
		BinaryPrimitives.WriteSingleLittleEndian(reference.Slice(40, reference.Length - 40), (float)a.Beat);
	}

	public static bool TryParse(ReadOnlySpan<byte> b, long nowTickMs, out RgbAudio a)
	{
		a = RgbAudio.Silent;
		if (b.Length >= 44 && BinaryPrimitives.ReadUInt32LittleEndian(b) == 1430341456)
		{
			ref ReadOnlySpan<byte> reference = ref b;
			if (BinaryPrimitives.ReadUInt16LittleEndian(reference.Slice(4, reference.Length - 4)) == 1)
			{
				reference = ref b;
				if ((BinaryPrimitives.ReadUInt32LittleEndian(reference.Slice(8, reference.Length - 8)) & (true ? 1u : 0u)) != 0)
				{
					return false;
				}
				reference = ref b;
				long num = nowTickMs - BinaryPrimitives.ReadInt64LittleEndian(reference.Slice(16, reference.Length - 16));
				if (num < -400 || num > 400)
				{
					return false;
				}
				reference = ref b;
				double level = F(reference.Slice(24, reference.Length - 24));
				reference = ref b;
				double bass = F(reference.Slice(28, reference.Length - 28));
				reference = ref b;
				double mid = F(reference.Slice(32, reference.Length - 32));
				reference = ref b;
				double treble = F(reference.Slice(36, reference.Length - 36));
				reference = ref b;
				a = new RgbAudio(level, bass, mid, treble, F(reference.Slice(40, reference.Length - 40)));
				return true;
			}
		}
		return false;
	}

	private static double F(ReadOnlySpan<byte> b)
	{
		float num = BinaryPrimitives.ReadSingleLittleEndian(b);
		return float.IsFinite(num) ? Math.Clamp(num, 0f, 1f) : 0f;
	}
}
