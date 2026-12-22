using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class PingControlTransport
{
	private sealed class ClientLease
	{
		internal readonly HttpClient Client;

		internal readonly PingControlRoute Route;

		internal int Users;

		internal bool Retired;

		public ClientLease(HttpClient client, PingControlRoute route)
		{
			Client = client;
			Route = route;
		}
	}

	internal static readonly Uri Endpoint = new Uri(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EEC());

	internal const int DnsCacheMilliseconds = 120000;

	private readonly IPingControlRouteSource _routes;

	private readonly Func<long> _tick;

	private readonly Func<PingControlRoute, HttpMessageHandler> _handler;

	private readonly object _gate = new object();

	private PingControlRoute? _route;

	private ClientLease? _client;

	private long _preparation;

	private string _evidence = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edy();

	private string? _ownedInterfaceId;

	internal static bool LiveIranAccount
	{
		get
		{
			if (ReleaseIdentity.Current.Edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cc())
			{
				return ReleaseIdentity.Current.AccountEndpoint == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGV();
			}
			return false;
		}
	}

	internal string Evidence => Volatile.Read(ref _evidence);

	internal PingControlTransport()
		: this(new PingControlWindowsRouteSource(), () => Environment.TickCount64, null)
	{
	}

	internal PingControlTransport(IPingControlRouteSource routes, Func<long> tick, Func<PingControlRoute, HttpMessageHandler>? handler)
	{
		_routes = routes;
		_tick = tick;
		_handler = handler ?? ((Func<PingControlRoute, HttpMessageHandler>)((PingControlRoute route) => CreateHandler(route, () => !OwnInterface(route))));
	}

	internal bool RememberOwnedInterface(string? id)
	{
		if (!Guid.TryParse(id, out var result) || result == Guid.Empty)
		{
			return false;
		}
		Volatile.Write(ref _ownedInterfaceId, result.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtA()));
		return true;
	}

	private bool OwnInterface(PingControlRoute route)
	{
		if (Guid.TryParse(route.InterfaceId, out var result))
		{
			return result.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtA()) == Volatile.Read(ref _ownedInterfaceId);
		}
		return false;
	}

	internal static bool Critical(string action)
	{
		if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdZ() || action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edz())
		{
			return true;
		}
		return false;
	}

	internal async Task<bool> PrepareAsync(string peer)
	{
		long version = Interlocked.Increment(ref _preparation);
		if (!PingTunnelProfile.PublicV4(peer))
		{
			return false;
		}
		try
		{
			using CancellationTokenSource deadline = new CancellationTokenSource(TimeSpan.FromSeconds(3.0));
			PingControlRoute pingControlRoute = await _routes.ResolveAsync(peer, Endpoint.DnsSafeHost, deadline.Token).WaitAsync(deadline.Token).ConfigureAwait(continueOnCapturedContext: false);
			IPAddress address = null;
			Guid result;
			bool flag = pingControlRoute.Peer != peer || pingControlRoute.InterfaceIndex <= 0 || !Guid.TryParse(pingControlRoute.InterfaceId, out result) || !IPAddress.TryParse(pingControlRoute.LocalAddress, out address) || address.AddressFamily != AddressFamily.InterNetwork;
			if (!flag)
			{
				byte b = address.GetAddressBytes()[0];
				flag = ((b >= 224 || b == 0 || b == 127 || b == 169) ? true : false);
			}
			bool flag2 = flag;
			if (!flag2)
			{
				int num = pingControlRoute.ServerAddresses.Length;
				flag2 = ((num < 1 || num > 16) ? true : false);
			}
			if (flag2 || pingControlRoute.ServerAddresses.Any((IPAddress ip) => !PingTunnelProfile.PublicV4(ip.ToString())) || OwnInterface(pingControlRoute) || !_routes.IsCurrent(pingControlRoute))
			{
				return false;
			}
			pingControlRoute = pingControlRoute with
			{
				ServerAddresses = pingControlRoute.ServerAddresses.Distinct().ToArray(),
				ValidUntilTick = _tick() + 120000
			};
			lock (_gate)
			{
				if (version != _preparation || OwnInterface(pingControlRoute))
				{
					return false;
				}
				_route = pingControlRoute;
				Volatile.Write(ref _evidence, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gjj());
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	internal async Task<ApiResult<PingApiResponse>> SendAsync(PingApiRequest request)
	{
		if (!Critical(request.Action) || !LiveIranAccount)
		{
			return ApiResult<PingApiResponse>.Fail(ApiFailKind.NotConfigured);
		}
		ClientLease lease = null;
		try
		{
			lock (_gate)
			{
				PingControlRoute route = _route;
				if ((object)route == null || route.ValidUntilTick <= _tick())
				{
					Volatile.Write(ref _evidence, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GjK());
					return ApiResult<PingApiResponse>.Fail(ApiFailKind.Dns);
				}
				if (OwnInterface(route) || !_routes.IsCurrent(route))
				{
					Volatile.Write(ref _evidence, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gjk());
					return ApiResult<PingApiResponse>.Fail(ApiFailKind.NoRoute);
				}
				if (_client == null || (object)_client.Route != route)
				{
					ClientLease client = _client;
					if (client != null)
					{
						client.Retired = true;
						if (client.Users == 0)
						{
							client.Client.Dispose();
						}
					}
					_client = new ClientLease(new HttpClient(_handler(route))
					{
						Timeout = Timeout.InfiniteTimeSpan
					}, route);
				}
				lease = _client;
				lease.Users++;
			}
			DateTimeOffset? controlExpiresAtUtc = request.ControlExpiresAtUtc;
			double num;
			if (controlExpiresAtUtc.HasValue)
			{
				DateTimeOffset valueOrDefault = controlExpiresAtUtc.GetValueOrDefault();
				num = Math.Min(8.0, (valueOrDefault - DateTimeOffset.UtcNow).TotalSeconds);
			}
			else
			{
				num = 8.0;
			}
			double num2 = num;
			if (num2 <= 0.0)
			{
				return ApiResult<PingApiResponse>.Fail(ApiFailKind.Timeout);
			}
			using CancellationTokenSource deadline = new CancellationTokenSource(TimeSpan.FromSeconds(num2));
			string content = ReleaseIdentity.Current.AccountRequest(JsonSerializer.Serialize(request), AppInfo.Version);
			using HttpRequestMessage message = new HttpRequestMessage(HttpMethod.Post, Endpoint)
			{
				Content = new StringContent(content, Encoding.UTF8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GjL())
			};
			message.Headers.UserAgent.ParseAdd(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMi() + AppInfo.Version);
			using HttpResponseMessage response = await lease.Client.SendAsync(message, HttpCompletionOption.ResponseHeadersRead, deadline.Token).ConfigureAwait(continueOnCapturedContext: false);
			int status = (int)response.StatusCode;
			if (status >= 300 && status < 400)
			{
				return Bad(status, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gjl());
			}
			using Stream stream = await response.Content.ReadAsStreamAsync(deadline.Token).ConfigureAwait(continueOnCapturedContext: false);
			using MemoryStream data = new MemoryStream();
			byte[] buffer = new byte[8192];
			while (true)
			{
				int num3 = await stream.ReadAsync(buffer, deadline.Token).ConfigureAwait(continueOnCapturedContext: false);
				if (num3 == 0)
				{
					break;
				}
				if (data.Length + num3 > 262144)
				{
					return Bad(status, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GjM());
				}
				data.Write(buffer, 0, num3);
			}
			if (data.Length == 0L)
			{
				return Bad(status, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPE());
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(data.ToArray());
			JsonElement value = default(JsonElement);
			bool flag = jsonDocument.RootElement.ValueKind != JsonValueKind.Object || !jsonDocument.RootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), out value);
			if (!flag)
			{
				flag = (int)(value.ValueKind - 5) > 1;
			}
			if (flag)
			{
				return Bad(status, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPF());
			}
			PingApiResponse pingApiResponse = jsonDocument.RootElement.Deserialize<PingApiResponse>();
			flag = pingApiResponse == null || (pingApiResponse.Ok && (pingApiResponse.SchemaVersion != 1 || pingApiResponse.Edition != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cc()));
			if (!flag)
			{
				bool flag2 = !pingApiResponse.Ok;
				if (flag2)
				{
					bool flag3 = string.IsNullOrEmpty(pingApiResponse.Error) || pingApiResponse.Error.Length > 64 || pingApiResponse.Error.Any(delegate(char c)
					{
						bool flag4;
						switch (c)
						{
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
							flag4 = true;
							break;
						default:
							flag4 = false;
							break;
						}
						return !flag4;
					});
					if (!flag3)
					{
						string edition = pingApiResponse.Edition;
						flag3 = (edition != null && !(edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cc())) || 1 == 0;
					}
					flag2 = flag3;
				}
				flag = flag2;
			}
			if (flag)
			{
				return Bad(status, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPF());
			}
			Volatile.Write(ref _evidence, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gjm());
			return ApiResult<PingApiResponse>.Success(pingApiResponse, status);
		}
		catch (OperationCanceledException)
		{
			return Failed(request.Action, ApiFailKind.Timeout);
		}
		catch (JsonException)
		{
			return Failed(request.Action, ApiFailKind.BadResponse);
		}
		catch (HttpRequestException ex3)
		{
			bool num4 = ex3.HttpRequestError == HttpRequestError.SecureConnectionError || ex3.InnerException is AuthenticationException;
			PingControlTransport pingControlTransport = this;
			string action = request.Action;
			ApiFailKind kind = ((!num4) ? ((ex3.HttpRequestError == HttpRequestError.NameResolutionError) ? ApiFailKind.Dns : ApiFailKind.Network) : ApiFailKind.Tls);
			return pingControlTransport.Failed(action, kind);
		}
		catch
		{
			return Failed(request.Action, ApiFailKind.Network);
		}
		finally
		{
			if (lease != null)
			{
				lock (_gate)
				{
					lease.Users--;
					if (lease.Retired && lease.Users == 0)
					{
						lease.Client.Dispose();
					}
				}
			}
		}
	}

	private ApiResult<PingApiResponse> Bad(int status, string issue)
	{
		Volatile.Write(ref _evidence, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EEA());
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EEa());
		defaultInterpolatedStringHandler.AppendFormatted(status);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EEB());
		defaultInterpolatedStringHandler.AppendFormatted(issue);
		LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		return ApiResult<PingApiResponse>.Fail(ApiFailKind.BadResponse, null, status, issue);
	}

	private ApiResult<PingApiResponse> Failed(string action, ApiFailKind kind)
	{
		Volatile.Write(ref _evidence, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EEA());
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EEb());
		defaultInterpolatedStringHandler.AppendFormatted(action);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WU());
		defaultInterpolatedStringHandler.AppendFormatted(kind);
		LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		return ApiResult<PingApiResponse>.Fail(kind);
	}

	internal static HttpMessageHandler CreateHandler(PingControlRoute route, Func<bool>? allowed = null, Action<int, bool>? connected = null)
	{
		Func<bool> allowed2 = allowed;
		Action<int, bool> connected2 = connected;
		return new SocketsHttpHandler
		{
			AllowAutoRedirect = false,
			UseProxy = false,
			ConnectTimeout = TimeSpan.FromSeconds(3.0),
			PooledConnectionLifetime = TimeSpan.FromSeconds(30.0),
			ConnectCallback = async delegate(SocketsHttpConnectionContext context, CancellationToken cancellation)
			{
				if (!(context.DnsEndPoint.Host != Endpoint.DnsSafeHost) && context.DnsEndPoint.Port == 443)
				{
					Func<bool> func = allowed2;
					if ((func == null || func()) && new PingControlWindowsRouteSource().IsCurrent(route))
					{
						IPAddress[] serverAddresses = route.ServerAddresses;
						IPAddress[] array = serverAddresses;
						foreach (IPAddress address in array)
						{
							Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
							try
							{
								socket.SetSocketOption(SocketOptionLevel.IP, (SocketOptionName)31, InterfaceOption(route.InterfaceIndex));
								socket.Bind(new IPEndPoint(IPAddress.Parse(route.LocalAddress), 0));
								await socket.ConnectAsync(new IPEndPoint(address, 443), cancellation).ConfigureAwait(continueOnCapturedContext: false);
								connected2?.Invoke(route.InterfaceIndex, socket.LocalEndPoint is IPEndPoint iPEndPoint && iPEndPoint.Address.ToString() == route.LocalAddress);
								return new NetworkStream(socket, ownsSocket: true);
							}
							catch
							{
								socket.Dispose();
								if (cancellation.IsCancellationRequested)
								{
									throw;
								}
							}
						}
						throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJl());
					}
				}
				throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gjk());
			}
		};
	}

	internal static int InterfaceOption(int index)
	{
		return IPAddress.HostToNetworkOrder(index);
	}
}
