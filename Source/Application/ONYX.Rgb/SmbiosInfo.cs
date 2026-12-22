using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record SmbiosInfo(string BoardManufacturer, string BoardProduct, IReadOnlyList<SmbiosMemory> Memory)
{
	public static SmbiosInfo Empty { get; } = new SmbiosInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Array.Empty<SmbiosMemory>());


	public string BiosVendor { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string BiosVersion { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string BiosReleaseDate { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string BoardRevision { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lg());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LH());
		builder.Append((object?)BoardManufacturer);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lh());
		builder.Append((object?)BoardProduct);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LI());
		builder.Append(Memory);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Li());
		builder.Append((object?)BiosVendor);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LJ());
		builder.Append((object?)BiosVersion);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lj());
		builder.Append((object?)BiosReleaseDate);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LK());
		builder.Append((object?)BoardRevision);
		return true;
	}

	[CompilerGenerated]
	private SmbiosInfo(SmbiosInfo original)
	{
		BoardManufacturer = original.BoardManufacturer;
		BoardProduct = original.BoardProduct;
		Memory = original.Memory;
		BiosVendor = original.BiosVendor;
		BiosVersion = original.BiosVersion;
		BiosReleaseDate = original.BiosReleaseDate;
		BoardRevision = original.BoardRevision;
	}
}
