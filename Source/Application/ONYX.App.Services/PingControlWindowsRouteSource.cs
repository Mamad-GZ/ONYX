using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class PingControlWindowsRouteSource : IPingControlRouteSource
{
	public async Task<PingControlRoute> ResolveAsync(string peer, string host, CancellationToken cancellation)
	{
		PingControlRoute route = Capture(peer);
		IPAddress[] array = (await Dns.GetHostAddressesAsync(host, cancellation).ConfigureAwait(continueOnCapturedContext: false)).Where((IPAddress ip) => ip.AddressFamily == AddressFamily.InterNetwork && PingTunnelProfile.PublicV4(ip.ToString())).Distinct().Take(16)
			.ToArray();
		if (array.Length == 0 || !IsCurrent(route))
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJM());
		}
		return route with
		{
			ServerAddresses = array
		};
	}

	public bool IsCurrent(PingControlRoute route)
	{
		try
		{
			PingControlRoute pingControlRoute = Capture(route.Peer);
			return pingControlRoute.InterfaceId == route.InterfaceId && pingControlRoute.InterfaceIndex == route.InterfaceIndex && pingControlRoute.LocalAddress == route.LocalAddress;
		}
		catch
		{
			return false;
		}
	}

	private static PingControlRoute Capture(string peer)
	{
		if (!OperatingSystem.IsWindows() || !PingTunnelProfile.PublicV4(peer))
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GjN());
		}
		if (GetBestInterface(BitConverter.ToUInt32(IPAddress.Parse(peer).GetAddressBytes()), out var index) != 0 || index == 0)
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gjn());
		}
		NetworkInterface networkInterface = NetworkInterface.GetAllNetworkInterfaces().SingleOrDefault((NetworkInterface n) => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback && n.Supports(NetworkInterfaceComponent.IPv4) && !OwnTunnel(n.Name) && n.GetIPProperties().GetIPv4Properties()?.Index == index);
		if (networkInterface == null || !Guid.TryParse(networkInterface.Id, out var _))
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GjO());
		}
		string text = (from a in networkInterface.GetIPProperties().UnicastAddresses.Where(delegate(UnicastIPAddressInformation a)
			{
				bool flag = a.Address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a.Address);
				if (flag)
				{
					byte b = a.Address.GetAddressBytes()[0];
					flag = (b != 0 && b != 169) || 1 == 0;
				}
				return flag;
			})
			select a.Address.ToString()).OrderBy<string, string>((string a) => a, StringComparer.Ordinal).FirstOrDefault();
		if (text == null)
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gjo());
		}
		return new PingControlRoute(peer, networkInterface.Id, checked((int)index), text, Array.Empty<IPAddress>(), 0L);
	}

	internal static bool OwnTunnel(string name)
	{
		if (!name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eds(), StringComparison.Ordinal))
		{
			return name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GjP(), StringComparison.Ordinal);
		}
		return true;
	}

	[DllImport("iphlpapi.dll", ExactSpelling = true)]
	private static extern uint GetBestInterface(uint destinationAddress, out uint bestInterfaceIndex);
}
