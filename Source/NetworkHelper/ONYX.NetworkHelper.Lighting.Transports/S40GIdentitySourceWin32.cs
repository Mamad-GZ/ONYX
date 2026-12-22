using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class S40GIdentitySourceWin32 : IS40GIdentitySource
{
	internal S40GIdentitySourceWin32()
	{
		RgbHardwareGuard.OnConstruct("s40g-storage-enum");
	}

	public IReadOnlyList<string> Candidates(out string result)
	{
		char[] array = new char[131072];
		uint num = QueryDosDeviceW(null, array, array.Length);
		if (num == 0)
		{
			result = "enumeration_error_" + Marshal.GetLastWin32Error();
			return Array.Empty<string>();
		}
		if (num > array.Length)
		{
			result = "enumeration_size_invalid";
			return Array.Empty<string>();
		}
		result = "enumerated";
		return new string(array, 0, (int)num).Split('\0', StringSplitOptions.RemoveEmptyEntries).Where(S40GIdentityProtocol.Candidate).Distinct(StringComparer.OrdinalIgnoreCase)
			.Take(2)
			.ToArray();
	}

	public IS40GIdentityIo? Open(string candidate, out string result)
	{
		if (!S40GIdentityProtocol.Candidate(candidate))
		{
			result = "candidate_refused";
			return null;
		}
		S40GIdentityIoWin32 s40GIdentityIoWin = new S40GIdentityIoWin32(candidate);
		string openError = s40GIdentityIoWin.OpenError;
		if (openError != null)
		{
			result = openError;
			s40GIdentityIoWin.Dispose();
			return null;
		}
		result = "opened";
		return s40GIdentityIoWin;
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern uint QueryDosDeviceW(string? deviceName, [Out] char[] targetPath, int maxChars);
}
