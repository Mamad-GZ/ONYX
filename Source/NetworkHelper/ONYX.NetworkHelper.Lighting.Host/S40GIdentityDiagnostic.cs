using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal static class S40GIdentityDiagnostic
{
	internal const int MaxCandidates = 2;

	internal const int DeviceBudgetMs = 12000;

	internal const int GapMs = 10;

	internal const int MaxVendorReads = 160;

	internal static string Run(Func<bool> allowed, IRgbClock clock, Action<string> log)
	{
		if (!allowed())
		{
			return "result=held candidates=0 vendor_reads=0";
		}
		if (RgbHardwareGuard.SelftestRunning)
		{
			return "result=selftest_inert candidates=0 vendor_reads=0";
		}
		return Run(new S40GIdentitySourceWin32(), allowed, clock, log);
	}

	internal static string Run(IS40GIdentitySource source, Func<bool> allowed, IRgbClock clock, Action<string> log)
	{
		if (!allowed())
		{
			return "result=held candidates=0 vendor_reads=0";
		}
		IReadOnlyList<string> source2 = source.Candidates(out string result);
		int num = 0;
		int num2 = 0;
		foreach (string item in source2.Distinct(StringComparer.OrdinalIgnoreCase))
		{
			if (!S40GIdentityProtocol.Candidate(item))
			{
				continue;
			}
			if (num >= 2)
			{
				break;
			}
			if (!allowed())
			{
				return "result=held candidates=" + num + " vendor_reads=" + num2;
			}
			num++;
			string key = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(item.ToUpperInvariant()))).Substring(0, 12);
			string result2;
			long started;
			string stop;
			using (IS40GIdentityIo iS40GIdentityIo = source.Open(item, out result2))
			{
				if (iS40GIdentityIo == null)
				{
					Note("result=" + S40GIdentityProtocol.Token(result2));
					continue;
				}
				started = clock.NowMs;
				stop = null;
				if (!Ready())
				{
					Note("result=" + stop);
					break;
				}
				S40GReply s40GReply = iS40GIdentityIo.Execute(S40GIdentityProtocol.Descriptor());
				if (!S40GIdentityProtocol.Device(s40GReply, out string firmware, out string why))
				{
					Note("stage=os_identity result=" + (s40GReply.Ok ? why : s40GReply.Result) + " win32=" + s40GReply.Error);
					continue;
				}
				Note("stage=os_identity result=verified model=XPG_SPECTRIX_S40G bus=NVMe firmware=" + firmware);
				if (!Ready())
				{
					Note("result=" + stop);
					break;
				}
				S40GReply s40GReply2 = iS40GIdentityIo.Execute(S40GIdentityProtocol.Effects());
				if (!S40GIdentityProtocol.Capability(s40GReply2, out uint effects, out why))
				{
					Note("stage=capability result=" + (s40GReply2.Ok ? why : s40GReply2.Result) + " fa_effects=" + effects.ToString("X8") + " win32=" + s40GReply2.Error);
					continue;
				}
				Note("stage=capability result=" + why + " fa_effects=" + effects.ToString("X8"));
				int num3 = 0;
				(string, int, int)[] array = new (string, int, int)[2]
				{
					("name", 4096, 16),
					("config", 7168, 64)
				};
				for (int num4 = 0; num4 < array.Length; num4++)
				{
					(string, int, int) field = array[num4];
					byte[][] array2 = new byte[2][]
					{
						new byte[field.Item3],
						new byte[field.Item3]
					};
					int[] array3 = new int[2];
					for (int i = 0; i < 2; i++)
					{
						if (stop != null)
						{
							break;
						}
						for (int j = 0; j < field.Item3; j++)
						{
							clock.Sleep(10);
							if (!Ready())
							{
								break;
							}
							if (num3 >= 160)
							{
								stop = "read_cap";
								break;
							}
							S40GRequest request = S40GIdentityProtocol.Read((ushort)(field.Item2 + j));
							S40GReply s40GReply3 = iS40GIdentityIo.Execute(request);
							num2++;
							num3++;
							if (!S40GIdentityProtocol.Byte(s40GReply3, request, out byte value, out why))
							{
								stop = (s40GReply3.Ok ? why : (s40GReply3.Result + "_win32_" + s40GReply3.Error));
								break;
							}
							array2[i][j] = value;
							array3[i]++;
						}
					}
					int num5;
					int num6;
					if (array3.All((int n) => n == field.Item3))
					{
						num5 = ((stop == null) ? 1 : 0);
						if (num5 != 0)
						{
							num6 = (array2[0].AsSpan().SequenceEqual(array2[1]) ? 1 : 0);
							goto IL_0454;
						}
					}
					else
					{
						num5 = 0;
					}
					num6 = 0;
					goto IL_0454;
					IL_0454:
					bool flag = (byte)num6 != 0;
					if (num5 != 0 && !flag)
					{
						stop = "unstable";
					}
					Note("field=" + field.Item1 + " range=" + field.Item2.ToString("X4") + "-" + (field.Item2 + field.Item3 - 1).ToString("X4") + " bytes_first=" + array3[0] + " bytes_second=" + array3[1] + " first=" + Convert.ToHexString(array2[0].AsSpan(0, array3[0])) + " second=" + Convert.ToHexString(array2[1].AsSpan(0, array3[1])) + " consistent=" + (flag ? "true" : "false") + " result=" + (stop ?? "captured"));
					if (stop != null)
					{
						break;
					}
				}
				Note("result=" + (stop ?? "complete") + " vendor_reads_requested=" + num3 + " ms=" + (clock.NowMs - started) + " budget_ms=" + 12000);
			}
			void Note(string fields)
			{
				log("diagnostic s40g_identity key=" + key + " " + fields + " data_writes=0 control_supported=false");
			}
			bool Ready()
			{
				if (!allowed())
				{
					stop = "held";
				}
				else if (clock.NowMs - started >= 12000)
				{
					stop = "budget";
				}
				return stop == null;
			}
		}
		return "result=" + S40GIdentityProtocol.Token(result) + " candidates=" + num + " vendor_reads=" + num2 + " data_writes=0 control_supported=false";
	}
}
