using System;
using System.Buffers.Binary;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Testing;

public sealed class Lc3AviSuite : IRgbSelftestSuite
{
	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Flt();

	public int Order => 66;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		byte[] array = Fixture();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlU(), Lc3Avi.Validate(array, out Lc3Avi.Info info, out string reason) && (object)info != null && info.Frames == 2 && info.Fps == 15 && info.Bytes == array.Length && info.Profile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mz() && info.LargestFrameBytes == Jpeg().Length && Math.Abs(info.DurationSeconds - 2.0 / 15.0) < 1E-06 && reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array2 = Fixture(60);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Flu(), array2.Length > 65535 && Lc3Avi.Validate(array2, out Lc3Avi.Info info2, out string reason2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlV(), Lc3Avi.Validate(Fixture(600, 30), out Lc3Avi.Info info3, out reason2) && info3.DurationSeconds == 20.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Flv(), !Lc3Avi.Validate(null, out info2, out reason2) && !Lc3Avi.Validate(array.Take(array.Length - 1).ToArray(), out info2, out reason2) && !Lc3Avi.Validate(new byte[16777217], out info2, out reason2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlW(), !Lc3Avi.Validate(Fixture(2, 1), out info2, out string reason3) && reason3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mX() && !Lc3Avi.Validate(Fixture(101, 5), out info2, out string reason4) && reason4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mY() && !Lc3Avi.Validate(Fixture(601, 30), out info2, out string reason5) && reason5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Flw(), Reject(array, 4, uint.MaxValue) && !Lc3Avi.Validate(array.Concat(array).ToArray(), out info2, out reason2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlX(), Reject(array, 16, 194u) && Reject(array, 92, 118u) && Reject(array, 56, 2u) && Reject(array, 140, 3u) && Reject(array, 128, 0u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Flx(), Reject(array, 64, 320u) && Reject(array, 180, 240u) && Reject(array, 160, 0u) && Reject(array, 176, uint.MaxValue), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlY(), Reject(array, 44, 0u) && Reject(array, 108, 1935963489u) && Reject(array, 112, 875967048u) && Reject(array, 188, 875967048u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int num = (int)(220 + Get(array, 216));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fly(), Reject(array, 216, uint.MaxValue) && Reject(array, 228, uint.MaxValue) && Reject(array, num + 16, 0u) && Reject(array, num + 20, 1u) && Reject(array, num + 12, 0u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FlZ(), Reject(array, 32, 1u) && Reject(array, 36, 1u) && Reject(array, 60, 1u) && Reject(array, 144, 1u) && Reject(array, 192, 1u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array3 = (byte[])array.Clone();
		int num2 = Find(array3, 232, byte.MaxValue, 192);
		array3[num2 + 1] = 194;
		byte[] array4 = (byte[])array.Clone();
		array4[num2 + 11] = 17;
		byte[] array5 = (byte[])array.Clone();
		array5[232 + Jpeg().Length - 1] = 0;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Flz(), !Lc3Avi.Validate(array3, out info2, out reason2) && !Lc3Avi.Validate(array4, out info2, out reason2) && !Lc3Avi.Validate(array5, out info2, out reason2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array6 = (byte[])array.Clone();
		array6[632] = byte.MaxValue;
		array6[633] = 216;
		byte[] array7 = (byte[])array.Clone();
		int num3 = Find(array7, 232, byte.MaxValue, 196);
		array7[num3 + 5] = byte.MaxValue;
		byte[] array8 = (byte[])array.Clone();
		array8[232 + Jpeg().Length] = 1;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMA(), !Lc3Avi.Validate(array6, out info2, out reason2) && !Lc3Avi.Validate(array7, out info2, out reason2) && !Lc3Avi.Validate(array8, out info2, out reason2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool ok = true;
		for (int i = 0; i < array.Length; i++)
		{
			if (Lc3Avi.Validate(array.AsSpan(0, i).ToArray(), out info2, out reason2))
			{
				ok = false;
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMa(), ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		ReferenceProfile(t);
	}

	private static void ReferenceProfile(RgbTest t)
	{
		byte[] file = ReferenceFixture();
		Lc3Avi.Info info;
		string reason;
		bool flag = Lc3Avi.Validate(file, out info, out reason);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMB(), flag && (object)info != null && info.Frames == 15 && info.Fps == 15 && info.Profile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nd() && info.DurationSeconds == 1.0 && info.LargestFrameBytes > 128 && reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() && Convert.ToHexString(SHA256.HashData(file)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMb(), reason);
		int num = FindTag(file, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mW());
		int num2 = FindTag(file, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.my());
		int num3 = FindTag(file, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Na());
		int num4 = FindTag(file, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nc());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMC(), Reject(file, 16, uint.MaxValue) && Reject(file, 92, uint.MaxValue) && Reject(file, 108, 1935963489u) && Reject(file, 112, 875967048u) && Reject(file, 56, 2u) && Reject(file, num - 4, uint.MaxValue), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMc(), Reject(file, 212, 2019847785u) && Reject(file, 228, 1u) && Reject(file, 244, 1u) && Reject(file, num4 - 8, 1935963489u) && Reject(file, 4436, 247u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMD(), Reject(file, num2 + 16, 0u) && Reject(file, num2 + 20, 1u) && Reject(file, num2 + 12, 0u) && Reject(file, num + 8, uint.MaxValue) && Reject(file, 48, 14u) && Reject(file, 140, 14u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMd(), Reject(file, 32, 66667u) && Reject(file, 44, 16u) && Reject(file, 60, 1u) && Reject(file, 144, 1u) && Reject(file, num3 + 16, 14u) && Reject(file, num3 + 28, 65538u) && Reject(file, 192, 1u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array = (byte[])file.Clone();
		int num5 = Find(array, num + 12, byte.MaxValue, 254);
		array[num5 + 1] = 226;
		byte[] array2 = (byte[])file.Clone();
		int num6 = Find(array2, num + 12, byte.MaxValue, 192);
		array2[num6 + 15] = 1;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FME(), !Lc3Avi.Validate(array, out Lc3Avi.Info info2, out string reason2) && !Lc3Avi.Validate(array2, out info2, out reason2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array3 = (byte[])file.Clone();
		int num7 = Find(array3, num + 12, byte.MaxValue, 196);
		num6 = Find(array3, num + 12, byte.MaxValue, 192);
		byte[] array4 = file.AsSpan(num7, num6 - num7).ToArray();
		byte[] array5 = file.AsSpan(num6, 19).ToArray();
		Array.Copy(array5, 0, array3, num7, array5.Length);
		Array.Copy(array4, 0, array3, num7 + array5.Length, array4.Length);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMe(), !Lc3Avi.Validate(array3, out info2, out reason2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int[] obj = new int[14]
		{
			0, 7, 11, 23, 87, 99, 163, 211, 4347, 4415,
			0, 0, 0, 0
		};
		obj[10] = num - 1;
		obj[11] = num + 12;
		obj[12] = num2 + 7;
		obj[13] = file.Length - 1;
		int[] source = obj;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMF(), source.All((int n) => !Lc3Avi.Validate(file.Take(n).ToArray(), out Lc3Avi.Info _, out string _)) && !Lc3Avi.Validate(file.Concat(file).ToArray(), out info2, out reason2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static int FindTag(byte[] data, string tag)
	{
		for (int i = 0; i <= data.Length - 4; i++)
		{
			if (data[i] == tag[0] && data[i + 1] == tag[1] && data[i + 2] == tag[2] && data[i + 3] == tag[3])
			{
				return i;
			}
		}
		throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMf());
	}

	internal static byte[] ReferenceFixture()
	{
		using MemoryStream stream = new MemoryStream(Convert.FromBase64String(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMG()));
		using GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress);
		using MemoryStream memoryStream = new MemoryStream();
		gZipStream.CopyTo(memoryStream);
		return memoryStream.ToArray();
	}

	private static bool Reject(byte[] source, int offset, uint value)
	{
		byte[] obj = (byte[])source.Clone();
		Set(obj, offset, value);
		Lc3Avi.Info info;
		string reason;
		return !Lc3Avi.Validate(obj, out info, out reason);
	}

	private static int Find(byte[] data, int start, byte a, byte b)
	{
		for (int i = start; i < data.Length - 1; i++)
		{
			if (data[i] == a && data[i + 1] == b)
			{
				return i;
			}
		}
		throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMg());
	}

	private static uint Get(byte[] b, int at)
	{
		return BinaryPrimitives.ReadUInt32LittleEndian(b.AsSpan(at, 4));
	}

	private static void Set(byte[] b, int at, uint value)
	{
		BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(at, 4), value);
	}

	internal static byte[] Jpeg()
	{
		byte[] array = Convert.FromBase64String(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FMH());
		byte[] array2 = new byte[1637];
		Array.Copy(array, array2, array.Length);
		array2[^3] = 15;
		array2[^2] = byte.MaxValue;
		array2[^1] = 217;
		return array2;
	}

	internal static byte[] Fixture(int frames = 2, int fps = 15)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter w = new BinaryWriter(memoryStream, Encoding.ASCII, leaveOpen: true);
		try
		{
			byte[] array = Jpeg();
			int num = 8 + array.Length + (array.Length & 1);
			Tag(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mR());
			N(224 + frames * (num + 16));
			Tag(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mr());
			Tag(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mS());
			N(192);
			Tag(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ms());
			Tag(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mT());
			N(56);
			N((int)Math.Round(1000000.0 / (double)fps, MidpointRounding.AwayFromZero));
			N(array.Length * fps);
			N(0);
			N(16);
			N(frames);
			N(0);
			N(1);
			N(array.Length);
			N(480);
			N(480);
			Z(4);
			Tag(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mS());
			N(116);
			Tag(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mt());
			Tag(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mU());
			N(56);
			Tag(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mu());
			Tag(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mV());
			Z(3);
			N(1);
			N(fps);
			N(0);
			N(frames);
			N(array.Length);
			N(-1);
			N(0);
			w.Write((short)0);
			w.Write((short)0);
			w.Write((short)480);
			w.Write((short)480);
			Tag(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mv());
			N(40);
			N(40);
			N(480);
			N(480);
			w.Write((short)1);
			w.Write((short)24);
			Tag(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mV());
			N(691200);
			Z(4);
			Tag(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mS());
			N(4 + frames * num);
			Tag(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mW());
			for (int i = 0; i < frames; i++)
			{
				Tag(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mZ());
				N(array.Length);
				w.Write(array);
				if (((uint)array.Length & (true ? 1u : 0u)) != 0)
				{
					w.Write((byte)0);
				}
			}
			Tag(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.my());
			N(frames * 16);
			for (int j = 0; j < frames; j++)
			{
				Tag(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mZ());
				N(16);
				N(4 + j * num);
				N(array.Length);
			}
			return memoryStream.ToArray();
		}
		finally
		{
			if (w != null)
			{
				((IDisposable)w).Dispose();
			}
		}
		void N(int value)
		{
			w.Write(value);
		}
		void Tag(string s)
		{
			w.Write(Encoding.ASCII.GetBytes(s));
		}
		void Z(int count)
		{
			for (int k = 0; k < count; k++)
			{
				N(0);
			}
		}
	}
}
