using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace ONYX.NetworkHelper;

internal static class PingTunnelEvidence
{
	internal delegate uint RouteTableReader(nint table, ref uint size, bool order);

	public static IEnumerable<string> DiagnosticEvents(string text)
	{
		if (text.Contains("Inactivity timeout", StringComparison.Ordinal))
		{
			yield return "inactivity_timeout";
		}
		if (text.Contains("AUTH_FAILED", StringComparison.Ordinal))
		{
			yield return "auth_failed";
		}
		if (text.Contains("VERIFY ERROR", StringComparison.Ordinal))
		{
			yield return "verify_failed";
		}
		if (text.Contains("TLS Error", StringComparison.Ordinal))
		{
			yield return "tls_error";
		}
		if (text.Contains("SIGUSR1", StringComparison.Ordinal))
		{
			yield return "restart";
		}
		if (text.Contains("SIGTERM", StringComparison.Ordinal))
		{
			yield return "termination";
		}
		if (text.Contains("Exiting due to fatal error", StringComparison.Ordinal))
		{
			yield return "fatal_exit";
		}
		if (text.Contains("TLS: Initial packet from", StringComparison.Ordinal))
		{
			yield return "tls_first_packet";
		}
		if (text.Contains("Peer Connection Initiated", StringComparison.Ordinal))
		{
			yield return "tls_established";
		}
		if (text.Contains("PUSH_REPLY", StringComparison.Ordinal))
		{
			yield return "config_received";
		}
		if (text.Contains("Notified TAP-Windows driver to set a DHCP", StringComparison.Ordinal))
		{
			yield return "dhcp_requested";
		}
		if (text.Contains("AEAD Decrypt error", StringComparison.Ordinal))
		{
			yield return "decrypt_error";
		}
		if (text.Contains("bad packet ID", StringComparison.Ordinal))
		{
			yield return "replay_or_reorder";
		}
	}

	public static string LogState(string text, string previous)
	{
		string[] array = text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].TrimEnd();
			if (text2.EndsWith("Initialization Sequence Completed", StringComparison.Ordinal))
			{
				previous = "connected";
			}
			else if (text2.Contains("Inactivity timeout (--ping-restart), restarting", StringComparison.Ordinal) || text2.Contains("Restart pause", StringComparison.Ordinal) || text2.Contains("SIGUSR1", StringComparison.Ordinal))
			{
				previous = "reconnecting";
			}
			else if (text2.Contains("AUTH_FAILED", StringComparison.Ordinal) || text2.Contains("VERIFY ERROR", StringComparison.Ordinal) || text2.Contains("Exiting due to fatal error", StringComparison.Ordinal))
			{
				return "failed";
			}
		}
		return previous;
	}

	public static bool HasOwnedRoutes(string adapterId, out string reason)
	{
		reason = "inspection_error";
		try
		{
			NetworkInterface networkInterface = NetworkInterface.GetAllNetworkInterfaces().SingleOrDefault((NetworkInterface x) => Guid.TryParse(x.Id, out var result) && result == Guid.Parse(adapterId));
			if (networkInterface == null || networkInterface.OperationalStatus != OperationalStatus.Up)
			{
				reason = "adapter_not_up";
				return false;
			}
			IPInterfaceProperties iPProperties = networkInterface.GetIPProperties();
			IPv4InterfaceProperties iPv4Properties = iPProperties.GetIPv4Properties();
			if (iPv4Properties.Mtu != 1280)
			{
				reason = "adapter_mtu";
				return false;
			}
			if (!iPProperties.UnicastAddresses.Any((UnicastIPAddressInformation x) => x.Address.AddressFamily == AddressFamily.InterNetwork && x.Address.GetAddressBytes()[0] != 169))
			{
				reason = "adapter_address";
				return false;
			}
			return CheckRoutes(iPv4Properties.Index, GetIpForwardTable, out reason);
		}
		catch
		{
			return false;
		}
	}

	internal static bool CheckRoutes(int interfaceIndex, RouteTableReader read, out string reason)
	{
		reason = "route_table_error";
		int num = 0;
		bool flag;
		while (true)
		{
			if (num < 3)
			{
				uint size = 0u;
				flag = read(0, ref size, order: false) != 122;
				if (!flag)
				{
					bool flag2 = ((size < 4 || size > 1048576) ? true : false);
					flag = flag2;
				}
				if (flag)
				{
					return false;
				}
				uint num2 = size;
				nint num3 = Marshal.AllocHGlobal((int)num2);
				try
				{
					switch (read(num3, ref size, order: false))
					{
					case 122u:
						break;
					case 0u:
						if (size >= 4 && size <= num2)
						{
							int num4 = Marshal.ReadInt32(num3);
							if (num4 < 0 || num4 > (size - 4) / 56)
							{
								flag = false;
								goto end_IL_0124;
							}
							bool flag3 = false;
							bool flag4 = false;
							for (int i = 0; i < num4; i++)
							{
								nint ptr = num3 + 4 + i * 56;
								if (Marshal.ReadInt32(ptr, 16) == interfaceIndex && Marshal.ReadInt32(ptr, 4) == 128)
								{
									int num5 = Marshal.ReadInt32(ptr);
									flag3 |= num5 == 0;
									flag4 |= num5 == 128;
								}
							}
							reason = ((flag3 & flag4) ? "ok" : "routes_absent");
							flag = flag3 & flag4;
							goto end_IL_0124;
						}
						goto default;
					default:
						flag = false;
						goto end_IL_0124;
					}
				}
				finally
				{
					Marshal.FreeHGlobal(num3);
				}
				num++;
				continue;
			}
			reason = "route_table_changed";
			return false;
			continue;
			end_IL_0124:
			break;
		}
		return flag;
	}

	[DllImport("iphlpapi.dll", SetLastError = true)]
	private static extern uint GetIpForwardTable(nint table, ref uint size, [MarshalAs(UnmanagedType.Bool)] bool order);
}
