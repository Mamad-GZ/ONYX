using System;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class HighlightWebcamPolicy
{
	internal sealed record CaptureIdentity(string DeviceKey, WebcamDevices.Choice? Mode, string UnresolvedQuality)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGP());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGp());
			builder.Append((object?)DeviceKey);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mk());
			builder.Append(Mode);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGQ());
			builder.Append((object?)UnresolvedQuality);
			return true;
		}
	}

	internal enum SettingsAction
	{
		Keep,
		Start,
		Restart,
		RestartAfterSave
	}

	internal static bool ShouldRun(bool enabled, bool armed, bool running, bool recovering, bool gaveUp, bool gameExpected, bool recordingBusy)
	{
		if (enabled && armed && !gaveUp && gameExpected && !recordingBusy)
		{
			return running || recovering;
		}
		return false;
	}

	internal static CaptureIdentity? Identity(WebcamDevices.Device? device, WebcamDevices.Choice? mode, string? quality)
	{
		if ((object)device == null)
		{
			return null;
		}
		if (WebcamDevices.UsesDeviceDefaults(device))
		{
			mode = new WebcamDevices.Choice(0, 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Mjpeg: false, DeviceDefaults: true);
		}
		return new CaptureIdentity((device.Path.Length > 0) ? device.Path : device.Name, mode, ((object)mode == null) ? (quality ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	internal static bool SameCapture(CaptureIdentity? a, CaptureIdentity? b)
	{
		if ((object)a != b)
		{
			if ((object)a != null && (object)b != null && string.Equals(a.DeviceKey, b.DeviceKey, StringComparison.OrdinalIgnoreCase) && a.Mode == b.Mode)
			{
				return a.UnresolvedQuality == b.UnresolvedQuality;
			}
			return false;
		}
		return true;
	}

	internal static CaptureIdentity? RequestedIdentity(WebcamDevices.Device? device, WebcamDevices.Choice? mode, string? quality, CaptureIdentity? active, string? previousQuality)
	{
		CaptureIdentity captureIdentity = Identity(device, mode, quality);
		if ((object)captureIdentity != null && (object)captureIdentity.Mode == null && (object)active?.Mode != null && quality == previousQuality && string.Equals(captureIdentity.DeviceKey, active.DeviceKey, StringComparison.OrdinalIgnoreCase))
		{
			return captureIdentity with
			{
				Mode = active.Mode,
				UnresolvedQuality = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()
			};
		}
		return captureIdentity;
	}

	internal static SettingsAction Settings(CaptureIdentity? active, CaptureIdentity? previous, CaptureIdentity? requested, bool consumerPresent, bool saving)
	{
		if (!SameCapture(active ?? previous, requested))
		{
			if (!saving)
			{
				return SettingsAction.Restart;
			}
			return SettingsAction.RestartAfterSave;
		}
		if (!consumerPresent)
		{
			return SettingsAction.Start;
		}
		return SettingsAction.Keep;
	}

	internal static string SaveFailureNotice(string? reason)
	{
		if (reason != null)
		{
			switch (reason.Length)
			{
			case 21:
			{
				char c = reason[7];
				if (c != 'b')
				{
					if (c != 's' || !(reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWh()))
					{
						break;
					}
				}
				else if (!(reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWS()))
				{
					break;
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWu();
			}
			case 40:
				if (reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWx())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWY();
				}
				break;
			case 25:
				if (reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWR())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWt();
				}
				break;
			case 26:
				if (!(reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWy()))
				{
					break;
				}
				goto IL_00e5;
			case 22:
				if (!(reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWr()))
				{
					break;
				}
				goto IL_00e5;
			case 19:
				if (!(reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWs()))
				{
					break;
				}
				goto IL_00df;
			case 31:
				{
					if (!(reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWT()))
					{
						break;
					}
					goto IL_00df;
				}
				IL_00df:
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWV();
				IL_00e5:
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWU();
			}
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWz();
	}
}
