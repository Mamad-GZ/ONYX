using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal readonly record struct RtssApp(int Pid, string Name, uint Flags, double? Fps, uint OsdZoom, int OsdX = 0, int OsdY = 0, int ResX = 0, int ResY = 0, uint SampleTime = 0u)
{
	public uint Api => Flags & 0xFFFFu;

	public string ApiName
	{
		get
		{
			switch (Api)
			{
			case 1u:
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKI();
			case 2u:
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKi();
			case 3u:
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKJ();
			case 4u:
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKj();
			case 5u:
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKK();
			case 6u:
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKk();
			case 7u:
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKL();
			case 8u:
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKl();
			case 9u:
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKM();
			case 10u:
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKm();
			default:
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EEH());
				defaultInterpolatedStringHandler.AppendFormatted(Api);
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			}
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKN());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lz());
		builder.Append(Pid.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
		builder.Append((object?)Name);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKn());
		builder.Append(Flags.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKO());
		builder.Append(Fps.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKo());
		builder.Append(OsdZoom.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKP());
		builder.Append(OsdX.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKp());
		builder.Append(OsdY.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKQ());
		builder.Append(ResX.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKq());
		builder.Append(ResY.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKR());
		builder.Append(SampleTime.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKr());
		builder.Append(Api.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKS());
		builder.Append((object?)ApiName);
		return true;
	}
}
