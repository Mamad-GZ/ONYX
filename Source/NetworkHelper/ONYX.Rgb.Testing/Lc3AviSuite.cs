using System;
using System.Buffers.Binary;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace ONYX.Rgb.Testing;

public sealed class Lc3AviSuite : IRgbSelftestSuite
{
	public string Name => "lc3-avi";

	public int Order => 66;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		byte[] array = Fixture();
		t.Check("valid-real-baseline-mjpg-and-timing", Lc3Avi.Validate(array, out Lc3Avi.Info info, out string reason) && (object)info != null && info.Frames == 2 && info.Fps == 15 && info.Bytes == array.Length && info.Profile == "browser_mjpg_v1" && info.LargestFrameBytes == Jpeg().Length && Math.Abs(info.DurationSeconds - 2.0 / 15.0) < 1E-06 && reason == "");
		byte[] array2 = Fixture(60);
		t.Check("animation-over-jpeg-16bit-limit", array2.Length > 65535 && Lc3Avi.Validate(array2, out Lc3Avi.Info info2, out string reason2));
		t.Check("600-frames-20-seconds-accepted", Lc3Avi.Validate(Fixture(600, 30), out Lc3Avi.Info info3, out reason2) && info3.DurationSeconds == 20.0);
		t.Check("reject-null-truncated-or-oversize", !Lc3Avi.Validate(null, out info2, out reason2) && !Lc3Avi.Validate(array.Take(array.Length - 1).ToArray(), out info2, out reason2) && !Lc3Avi.Validate(new byte[16777217], out info2, out reason2));
		t.Check("reject-unsupported-fps-duration-and-count", !Lc3Avi.Validate(Fixture(2, 1), out info2, out string reason3) && reason3 == "bad_fps" && !Lc3Avi.Validate(Fixture(101, 5), out info2, out string reason4) && reason4 == "bad_duration" && !Lc3Avi.Validate(Fixture(601, 30), out info2, out string reason5) && reason5 == "bad_frames");
		t.Check("reject-riff-size-overflow-and-concatenation", Reject(array, 4, uint.MaxValue) && !Lc3Avi.Validate(array.Concat(array).ToArray(), out info2, out reason2));
		t.Check("reject-header-list-boundary-and-stream-count", Reject(array, 16, 194u) && Reject(array, 92, 118u) && Reject(array, 56, 2u) && Reject(array, 140, 3u) && Reject(array, 128, 0u));
		t.Check("reject-dimension-and-rectangle-mismatch", Reject(array, 64, 320u) && Reject(array, 180, 240u) && Reject(array, 160, 0u) && Reject(array, 176, uint.MaxValue));
		t.Check("reject-missing-index-audio-and-other-codec", Reject(array, 44, 0u) && Reject(array, 108, 1935963489u) && Reject(array, 112, 875967048u) && Reject(array, 188, 875967048u));
		int num = (int)(220 + Get(array, 216));
		t.Check("reject-movi-size-chunk-overflow-and-wrong-index", Reject(array, 216, uint.MaxValue) && Reject(array, 228, uint.MaxValue) && Reject(array, num + 16, 0u) && Reject(array, num + 20, 1u) && Reject(array, num + 12, 0u));
		t.Check("reject-timing-and-buffer-contradictions", Reject(array, 32, 1u) && Reject(array, 36, 1u) && Reject(array, 60, 1u) && Reject(array, 144, 1u) && Reject(array, 192, 1u));
		byte[] array3 = (byte[])array.Clone();
		int num2 = Find(array3, 232, byte.MaxValue, 192);
		array3[num2 + 1] = 194;
		byte[] array4 = (byte[])array.Clone();
		array4[num2 + 11] = 17;
		byte[] array5 = (byte[])array.Clone();
		array5[232 + Jpeg().Length - 1] = 0;
		t.Check("reject-progressive-wrong-sampling-and-missing-eoi", !Lc3Avi.Validate(array3, out info2, out reason2) && !Lc3Avi.Validate(array4, out info2, out reason2) && !Lc3Avi.Validate(array5, out info2, out reason2));
		byte[] array6 = (byte[])array.Clone();
		array6[632] = byte.MaxValue;
		array6[633] = 216;
		byte[] array7 = (byte[])array.Clone();
		int num3 = Find(array7, 232, byte.MaxValue, 196);
		array7[num3 + 5] = byte.MaxValue;
		byte[] array8 = (byte[])array.Clone();
		array8[232 + Jpeg().Length] = 1;
		t.Check("reject-embedded-image-malformed-table-and-nonzero-pad", !Lc3Avi.Validate(array6, out info2, out reason2) && !Lc3Avi.Validate(array7, out info2, out reason2) && !Lc3Avi.Validate(array8, out info2, out reason2));
		bool ok = true;
		for (int i = 0; i < array.Length; i++)
		{
			if (Lc3Avi.Validate(array.AsSpan(0, i).ToArray(), out info2, out reason2))
			{
				ok = false;
			}
		}
		t.Check("every-truncated-prefix-rejected-without-exception", ok);
		ReferenceProfile(t);
	}

	private static void ReferenceProfile(RgbTest t)
	{
		byte[] file = ReferenceFixture();
		bool flag = Lc3Avi.Validate(file, out Lc3Avi.Info info, out string reason);
		t.Check("reference/actual-ffmpeg-muxed-mjpg420-fixture", flag && (object)info != null && info.Frames == 15 && info.Fps == 15 && info.Profile == "ffmpeg_mjpg_v1" && info.DurationSeconds == 1.0 && info.LargestFrameBytes > 128 && reason == "" && Convert.ToHexString(SHA256.HashData(file)) == "8A0BC768927EA41955F2D225846940F1DCB959376F7205F1CB413DBF32FDB471", reason);
		int num = FindTag(file, "movi");
		int num2 = FindTag(file, "idx1");
		int num3 = FindTag(file, "vprp");
		int num4 = FindTag(file, "ISFT");
		t.Check("reference/reject-overflow-nested-audio-and-other-codec", Reject(file, 16, uint.MaxValue) && Reject(file, 92, uint.MaxValue) && Reject(file, 108, 1935963489u) && Reject(file, 112, 875967048u) && Reject(file, 56, 2u) && Reject(file, num - 4, uint.MaxValue));
		t.Check("reference/reject-activated-opendml-and-hidden-reserve-data", Reject(file, 212, 2019847785u) && Reject(file, 228, 1u) && Reject(file, 244, 1u) && Reject(file, num4 - 8, 1935963489u) && Reject(file, 4436, 247u));
		t.Check("reference/reject-index-and-frame-boundary-contradictions", Reject(file, num2 + 16, 0u) && Reject(file, num2 + 20, 1u) && Reject(file, num2 + 12, 0u) && Reject(file, num + 8, uint.MaxValue) && Reject(file, 48, 14u) && Reject(file, 140, 14u));
		t.Check("reference/reject-header-timing-buffers-and-picture-properties", Reject(file, 32, 66667u) && Reject(file, 44, 16u) && Reject(file, 60, 1u) && Reject(file, 144, 1u) && Reject(file, num3 + 16, 14u) && Reject(file, num3 + 28, 65538u) && Reject(file, 192, 1u));
		byte[] array = (byte[])file.Clone();
		int num5 = Find(array, num + 12, byte.MaxValue, 254);
		array[num5 + 1] = 226;
		byte[] array2 = (byte[])file.Clone();
		int num6 = Find(array2, num + 12, byte.MaxValue, 192);
		array2[num6 + 15] = 1;
		t.Check("reference/reject-icc-app-markers-and-unexpected-quant-table", !Lc3Avi.Validate(array, out Lc3Avi.Info info2, out string reason2) && !Lc3Avi.Validate(array2, out info2, out reason2));
		byte[] array3 = (byte[])file.Clone();
		int num7 = Find(array3, num + 12, byte.MaxValue, 196);
		num6 = Find(array3, num + 12, byte.MaxValue, 192);
		byte[] array4 = file.AsSpan(num7, num6 - num7).ToArray();
		byte[] array5 = file.AsSpan(num6, 19).ToArray();
		Array.Copy(array5, 0, array3, num7, array5.Length);
		Array.Copy(array4, 0, array3, num7 + array5.Length, array4.Length);
		t.Check("reference/reject-reordered-legal-jpeg-outside-encoder-profile", !Lc3Avi.Validate(array3, out info2, out reason2));
		int[] source = new int[14]
		{
			0,
			7,
			11,
			23,
			87,
			99,
			163,
			211,
			4347,
			4415,
			num - 1,
			num + 12,
			num2 + 7,
			file.Length - 1
		};
		t.Check("reference/truncation-and-concatenation-bounded", source.All((int n) => !Lc3Avi.Validate(file.Take(n).ToArray(), out Lc3Avi.Info _, out string _)) && !Lc3Avi.Validate(file.Concat(file).ToArray(), out info2, out reason2));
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
		throw new InvalidOperationException("fixture chunk missing");
	}

	internal static byte[] ReferenceFixture()
	{
		using MemoryStream stream = new MemoryStream(Convert.FromBase64String("H4sIAAAAAAAACu3dMU8TYRzH8d9DsWBBuV5oKIYQI2pIMITWBFmMMZgzrYBEkIE42NAQakogbdM4OppoeBFOvgInBwZfgHESHbjZyZGJM3dtA08bF4MQ5ftJLne/p+3d5dI8T55/m7snOc8bqUn3V3JX53JLyzOutFGslAv10saMpBfdRu8LijgXpYHGpkyjRb5RtLQL9+U7UrVWKVdrlWhf9VKxOp9ffHj8feFHW/sM1zfjUhAEQet13/imWqusj0sKl9bxjNKK9vU20XHs/NOFR2lH6m7mqaniWucZAgAAAACA/1l9u7L94FgesOoK5tj2Ufvv6hxhraHbSFvFzXJxs7xxoPMrrPlckZRb8B7nlrzly2Fbob4+nZ3MZCczU5noah3Ezvo8AZxVD/HhmbS5VS+FVdmo2vs18OXkvZwn09XogBUcypkr1Nems5PZmajnCL5rVr2JRF+i71LEGXCOuK6bSqVc1w03BwdTqaGhoVQqXA0PD4+OjoyMjV2fmLgdfNK8THsvHjemvS3e43T09cmOlmBXyV7jGz9mrqkrqVhSwTf1x4y6krGk7umNGd/fPfmrCADnhgn2GC0AAP/QaNHTObe4cDJzix3tf3nFdwEA/hijBQCA0YK5BQCcBOYWAABGC+YWAMDcoolfuQHgL6MSBQBgtKASBQDMLahEAcDpoBIFAGC0oBIFAMwtmvhPFABQiWq/AtwnCgBOnQn2SsWXmZ/N50k6ajxfMrzLYCtn43Z+3m/nHdfOH9N2/jFq5/QNO3sTdq5l7Pzujp0/37Xz4aydb+XtvLpo59crjfwLxtnlGSR0AAA="));
		using GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress);
		using MemoryStream memoryStream = new MemoryStream();
		gZipStream.CopyTo(memoryStream);
		return memoryStream.ToArray();
	}

	private static bool Reject(byte[] source, int offset, uint value)
	{
		byte[] array = (byte[])source.Clone();
		Set(array, offset, value);
		Lc3Avi.Info info;
		string reason;
		return !Lc3Avi.Validate(array, out info, out reason);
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
		throw new InvalidOperationException("fixture marker missing");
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
		byte[] array = Convert.FromBase64String("/9j/4AAQSkZJRgABAQAAAQABAAD/2wBDAAYEBQYFBAYGBQYHBwYIChAKCgkJChQODwwQFxQYGBcUFhYaHSUfGhsjHBYWICwgIyYnKSopGR8tMC0oMCUoKSj/2wBDAQcHBwoIChMKChMoGhYaKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKCj/wAARCAHgAeADASIAAhEBAxEB/8QAFQABAQAAAAAAAAAAAAAAAAAAAAP/xAAUEAEAAAAAAAAAAAAAAAAAAAAA/8QAFgEBAQEAAAAAAAAAAAAAAAAAAAYH/8QAFBEBAAAAAAAAAAAAAAAAAAAAAP/aAAwDAQACEQMRAD8AoAuWag==");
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
			Tag("RIFF");
			N(224 + frames * (num + 16));
			Tag("AVI ");
			Tag("LIST");
			N(192);
			Tag("hdrl");
			Tag("avih");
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
			Tag("LIST");
			N(116);
			Tag("strl");
			Tag("strh");
			N(56);
			Tag("vids");
			Tag("MJPG");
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
			Tag("strf");
			N(40);
			N(40);
			N(480);
			N(480);
			w.Write((short)1);
			w.Write((short)24);
			Tag("MJPG");
			N(691200);
			Z(4);
			Tag("LIST");
			N(4 + frames * num);
			Tag("movi");
			for (int i = 0; i < frames; i++)
			{
				Tag("00dc");
				N(array.Length);
				w.Write(array);
				if ((array.Length & 1) != 0)
				{
					w.Write((byte)0);
				}
			}
			Tag("idx1");
			N(frames * 16);
			for (int j = 0; j < frames; j++)
			{
				Tag("00dc");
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
