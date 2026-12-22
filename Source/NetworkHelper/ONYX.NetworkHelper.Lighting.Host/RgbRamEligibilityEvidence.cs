using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal sealed class RgbRamEligibilityEvidence
{
	internal const int MaxEntries = 64;

	private readonly object _gate = new object();

	private readonly HashSet<string> _emitted = new HashSet<string>(StringComparer.Ordinal);

	internal void Capture(IReadOnlyList<ISmbusFamily> families, RgbPlatformFacts facts, string admission, bool diagnosticCandidate, Action<string> log)
	{
		lock (_gate)
		{
			if (_emitted.Count >= 64)
			{
				return;
			}
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			foreach (ISmbusFamily family in families)
			{
				bool flag = family.PreGate(facts, out string reason);
				string text = family.Family.ToString();
				if (flag)
				{
					list.Add(text);
				}
				list2.Add(text + ":" + (flag ? "eligible" : "excluded") + ":" + Token(reason));
			}
			string text2 = "diagnostic ram_eligibility admission=" + Token(admission) + " candidate_families=" + ((list.Count == 0) ? "none" : string.Join(",", list)) + " eligibility=" + ((list.Count == 0) ? "unsupported" : "supported_candidate") + " diagnostic_candidate=" + (diagnosticCandidate ? "true" : "false") + " identity_status=" + ((list.Count > 0) ? "control_candidate" : (diagnosticCandidate ? "known_rgb_unsupported" : "identity_needed")) + " diagnostic_model=" + (RgbRamIdentityDiagnostic.Classify(facts.Smbios) ?? "none") + " modules=" + facts.Smbios.Memory.Count + " family_gates=" + string.Join(",", list2) + " scope=smbios_pregate additional_io=0";
			if (_emitted.Add(text2))
			{
				log(text2);
			}
		}
	}

	private static string Token(string? value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			return new string(value.Take(64).Select((char c) =>
			{
				bool flag;
				switch (c)
				{
				case '-':
				case '0':
				case '1':
				case '2':
				case '3':
				case '4':
				case '5':
				case '6':
				case '7':
				case '8':
				case '9':
				case 'A':
				case 'B':
				case 'C':
				case 'D':
				case 'E':
				case 'F':
				case 'G':
				case 'H':
				case 'I':
				case 'J':
				case 'K':
				case 'L':
				case 'M':
				case 'N':
				case 'O':
				case 'P':
				case 'Q':
				case 'R':
				case 'S':
				case 'T':
				case 'U':
				case 'V':
				case 'W':
				case 'X':
				case 'Y':
				case 'Z':
				case '_':
				case 'a':
				case 'b':
				case 'c':
				case 'd':
				case 'e':
				case 'f':
				case 'g':
				case 'h':
				case 'i':
				case 'j':
				case 'k':
				case 'l':
				case 'm':
				case 'n':
				case 'o':
				case 'p':
				case 'q':
				case 'r':
				case 's':
				case 't':
				case 'u':
				case 'v':
				case 'w':
				case 'x':
				case 'y':
				case 'z':
					flag = true;
					break;
				default:
					flag = false;
					break;
				}
				return (!flag) ? '_' : c;
			}).ToArray());
		}
		return "unknown";
	}
}
