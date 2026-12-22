using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed record MachineProfilePaths(string RoamingDirectory, string LocalDirectory, bool UsesLegacy, PhysicalMachineIdentity Identity, string Reason)
{
	internal static MachineProfilePaths Current => Cached.Value;

	internal const string OwnerFile = "machine-profile-owner.v1";

	private static readonly Lazy<MachineProfilePaths> Cached = new Lazy<MachineProfilePaths>(() => CreateCurrent(claimLegacy: true));

	internal static MachineProfilePaths PreviewCurrent()
	{
		if (!Cached.IsValueCreated)
		{
			return CreateCurrent(claimLegacy: false);
		}
		return Cached.Value;
	}

	internal string LoginDeviceUuid(string? existingUuid)
	{
		if (!UsesLegacy || string.IsNullOrWhiteSpace(existingUuid))
		{
			return Identity.DeviceUuid;
		}
		return existingUuid;
	}

	private static MachineProfilePaths CreateCurrent(bool claimLegacy)
	{
		string userDataFolder = ReleaseIdentity.Current.UserDataFolder;
		MachineProfilePaths machineProfilePaths = Resolve(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), userDataFolder), Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), userDataFolder), PhysicalMachineIdentity.Current, NetworkBootEnvironment.IsImageBoot(), claimLegacy);
		if (claimLegacy)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAR() + machineProfilePaths.Reason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAr() + machineProfilePaths.Identity.Source);
		}
		return machineProfilePaths;
	}

	internal static MachineProfilePaths Resolve(string roamingRoot, string localRoot, PhysicalMachineIdentity identity, bool imageBoot, bool claimLegacy = true)
	{
		MachineProfilePaths machineProfilePaths = Scoped(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAS());
		if (Directory.Exists(machineProfilePaths.RoamingDirectory) || Directory.Exists(machineProfilePaths.LocalDirectory))
		{
			return machineProfilePaths;
		}
		string[] array = new string[2] { roamingRoot, localRoot }.Distinct<string>(StringComparer.OrdinalIgnoreCase).ToArray();
		try
		{
			string[] source = array.Select(ReadOwner).ToArray();
			if (source.Any((string x) => x != null && x != identity.Key))
			{
				return Scoped(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAs());
			}
			if (!File.Exists(Path.Combine(roamingRoot, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwJ())) && !File.Exists(Path.Combine(localRoot, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtA())))
			{
				return machineProfilePaths;
			}
			if (imageBoot && source.Any((string x) => x == null))
			{
				return Scoped(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAT());
			}
			if (!claimLegacy)
			{
				return new MachineProfilePaths(roamingRoot, localRoot, UsesLegacy: true, identity, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAt());
			}
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				ClaimOwner(array2[i], identity.Key);
			}
			if (array.Any((string root) => ReadOwner(root) != identity.Key))
			{
				return Scoped(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAs());
			}
			return new MachineProfilePaths(roamingRoot, localRoot, UsesLegacy: true, identity, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAU());
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return Scoped(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAu());
		}
		MachineProfilePaths Scoped(string why)
		{
			return new MachineProfilePaths(Path.Combine(roamingRoot, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHG(), identity.Key), Path.Combine(localRoot, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHG(), identity.Key), UsesLegacy: false, identity, why);
		}
	}

	private static string? ReadOwner(string root)
	{
		string path = Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZw());
		if (!File.Exists(path))
		{
			return null;
		}
		using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		if (fileStream.Length != 64)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BII();
		}
		using StreamReader streamReader = new StreamReader(fileStream, Encoding.ASCII);
		string text = streamReader.ReadToEnd();
		return (text.Length == 64 && text.All(Uri.IsHexDigit)) ? text.ToLowerInvariant() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BII();
	}

	private static void ClaimOwner(string root, string key)
	{
		Directory.CreateDirectory(root);
		string path = Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZw());
		try
		{
			using FileStream fileStream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
			fileStream.Write(Encoding.ASCII.GetBytes(key));
			fileStream.Flush(flushToDisk: true);
		}
		catch (IOException) when (File.Exists(path))
		{
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAV());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAv());
		builder.Append((object?)RoamingDirectory);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAW());
		builder.Append((object?)LocalDirectory);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAw());
		builder.Append(UsesLegacy.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAX());
		builder.Append(Identity);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAx());
		builder.Append((object?)Reason);
		return true;
	}

	[CompilerGenerated]
	private MachineProfilePaths(MachineProfilePaths original)
	{
		RoamingDirectory = original.RoamingDirectory;
		LocalDirectory = original.LocalDirectory;
		UsesLegacy = original.UsesLegacy;
		Identity = original.Identity;
		Reason = original.Reason;
	}
}
