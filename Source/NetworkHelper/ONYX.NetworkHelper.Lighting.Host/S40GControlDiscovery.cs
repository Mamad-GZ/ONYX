using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal static class S40GControlDiscovery
{
	internal static string Run(IS40GIdentitySource source, Func<bool> identityAllowed, Func<bool> outputAllowed, IRgbClock clock, HoldGate hold, Action<S40GDevice> register, Action<string> log)
	{
		return Run(source, identityAllowed, (bool _) => outputAllowed(), clock, hold, register, log);
	}

	internal static string Run(IS40GIdentitySource source, Func<bool> identityAllowed, Func<bool, bool> outputAllowed, IRgbClock clock, HoldGate hold, Action<S40GDevice> register, Action<string> log)
	{
		if (!identityAllowed())
		{
			return "result=held candidates=0 registered=0 vendor_reads=0";
		}
		IReadOnlyList<string> source2 = source.Candidates(out string result);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (string item in source2.Distinct(StringComparer.OrdinalIgnoreCase))
		{
			if (!S40GIdentityProtocol.Candidate(item))
			{
				continue;
			}
			if (num >= 2 || !identityAllowed())
			{
				break;
			}
			num++;
			string key = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(item.ToUpperInvariant()))).Substring(0, 12);
			IS40GIdentityIo iS40GIdentityIo = source.Open(item, out string result2);
			if (iS40GIdentityIo == null)
			{
				Note("result=" + S40GIdentityProtocol.Token(result2));
				continue;
			}
			bool flag = false;
			try
			{
				long started = clock.NowMs;
				string stop = null;
				if (!Ready())
				{
					Note("result=" + stop);
					break;
				}
				S40GReply s40GReply = iS40GIdentityIo.Execute(S40GIdentityProtocol.Descriptor());
				if (!S40GIdentityProtocol.Device(s40GReply, out string firmware, out string why) || firmware == "unavailable")
				{
					string? text;
					if (s40GReply.Ok)
					{
						text = ((firmware == "unavailable") ? "firmware_missing" : why);
					}
					else
					{
						text = s40GReply.Result;
					}
					Note("stage=os_identity result=" + text);
					continue;
				}
				Note("stage=os_identity result=verified model=XPG_SPECTRIX_S40G firmware=" + firmware);
				if (!Ready())
				{
					Note("result=" + stop);
					break;
				}
				S40GReply s40GReply2 = iS40GIdentityIo.Execute(S40GIdentityProtocol.Effects());
				if (!S40GControlProtocol.Capability(s40GReply2, out uint fa, out uint fb, out why))
				{
					Note("stage=capability result=" + (s40GReply2.Ok ? why : s40GReply2.Result) + " fa_effects=" + fa.ToString("X8") + " fb_effects=" + fb.ToString("X8"));
					continue;
				}
				Note("stage=capability result=" + why + " fa_effects=" + fa.ToString("X8") + " fb_effects=" + fb.ToString("X8"));
				S40GReadEvidence s40GReadEvidence = new S40GReadEvidence();
				int num4 = 0;
				(string, int, int)[] array = new (string, int, int)[2]
				{
					("name", 4096, 16),
					("config", 7168, 64)
				};
				for (int num5 = 0; num5 < array.Length; num5++)
				{
					(string, int, int) field = array[num5];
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
							if (num4 >= 160)
							{
								stop = "read_cap";
								break;
							}
							ushort num6 = (ushort)(field.Item2 + j);
							S40GRequest request = S40GIdentityProtocol.Read(num6);
							S40GReply s40GReply3 = iS40GIdentityIo.Execute(request);
							num4++;
							num2++;
							if (!S40GIdentityProtocol.Byte(s40GReply3, request, out byte value, out why))
							{
								stop = (s40GReply3.Ok ? why : S40GIdentityProtocol.Token(s40GReply3.Result));
								break;
							}
							array2[i][j] = value;
							array3[i]++;
							s40GReadEvidence.Observe(num6, value);
						}
					}
					int num7;
					int num8;
					if (stop == null)
					{
						num7 = (array3.All((int n) => n == field.Item3) ? 1 : 0);
						if (num7 != 0)
						{
							num8 = (array2[0].AsSpan().SequenceEqual(array2[1]) ? 1 : 0);
							goto IL_046d;
						}
					}
					else
					{
						num7 = 0;
					}
					num8 = 0;
					goto IL_046d;
					IL_046d:
					bool flag2 = (byte)num8 != 0;
					if (num7 != 0 && !flag2)
					{
						stop = "unstable_identity";
					}
					Note("field=" + field.Item1 + " bytes_first=" + array3[0] + " bytes_second=" + array3[1] + " first=" + Convert.ToHexString(array2[0].AsSpan(0, array3[0])) + " second=" + Convert.ToHexString(array2[1].AsSpan(0, array3[1])) + " consistent=" + (flag2 ? "true" : "false"));
					if (stop != null)
					{
						break;
					}
				}
				if (stop != null || (object)s40GReadEvidence.Profile == null)
				{
					Note("result=" + (stop ?? s40GReadEvidence.Reason) + " vendor_reads=" + num4);
					continue;
				}
				if (!Ready())
				{
					Note("result=" + stop);
					continue;
				}
				S40GDevice obj = new S40GDevice(key, firmware, s40GReadEvidence.Profile, iS40GIdentityIo, hold, outputAllowed, clock);
				register(obj);
				flag = true;
				num3++;
				Note("result=registered ene=" + s40GReadEvidence.Profile.Name + " leds=" + s40GReadEvidence.Profile.Leds + " vendor_reads=" + num4);
				bool Ready()
				{
					if (!identityAllowed())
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
			finally
			{
				if (!flag)
				{
					iS40GIdentityIo.Dispose();
				}
			}
			void Note(string fields)
			{
				log("diagnostic s40g_control key=" + key + " " + fields + " data_writes=0 physical_state=unverified");
			}
		}
		return "result=" + S40GIdentityProtocol.Token(result) + " candidates=" + num + " registered=" + num3 + " vendor_reads=" + num2;
	}
}
