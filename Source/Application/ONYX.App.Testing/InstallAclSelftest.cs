using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class InstallAclSelftest
{
	private const InheritanceFlags OiCi = InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit;

	private const FileSystemRights AnyWrite = FileSystemRights.Write | FileSystemRights.DeleteSubdirectoriesAndFiles | FileSystemRights.Delete | FileSystemRights.ChangePermissions | FileSystemRights.TakeOwnership;

	public static int Run()
	{
		int fails = 0;
		SecurityIdentifier user = WindowsIdentity.GetCurrent().User;
		SecurityIdentifier securityIdentifier2 = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);
		SecurityIdentifier securityIdentifier3 = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);
		SecurityIdentifier sidUsers = new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null);
		SecurityIdentifier sidAuthed = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null);
		string text = null;
		try
		{
			text = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYI() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()).Substring(0, 12));
			Directory.CreateDirectory(text);
			DirectorySecurity directorySecurity = new DirectorySecurity();
			directorySecurity.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
			directorySecurity.AddAccessRule(new FileSystemAccessRule(user, FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			directorySecurity.AddAccessRule(new FileSystemAccessRule(sidAuthed, FileSystemRights.Modify, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			new DirectoryInfo(text).SetAccessControl(directorySecurity);
			string text2 = Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU());
			Directory.CreateDirectory(text2);
			bool flag2 = new DirectoryInfo(text2).GetAccessControl(AccessControlSections.Access).GetAccessRules(includeExplicit: true, includeInherited: true, typeof(SecurityIdentifier)).Cast<FileSystemAccessRule>()
				.Any((FileSystemAccessRule r) => r.AccessControlType == AccessControlType.Allow && ((SecurityIdentifier)r.IdentityReference).Value == sidAuthed.Value && (r.FileSystemRights & FileSystemRights.Write) != 0);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYi(), flag2);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYJ(), InstallSecurity.IsBroadWritable(text2, out var reasons));
			string text3 = Path.Combine(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYj());
			File.WriteAllText(text3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			string path = Path.Combine(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYK());
			Directory.CreateDirectory(path);
			InstallSecurity.HardenResult hardenResult = InstallSecurity.Harden(text2, setOwner: false);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYk(), hardenResult.Applied);
			DirectorySecurity accessControl = new DirectoryInfo(text2).GetAccessControl(AccessControlSections.Access);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYL(), accessControl.AreAccessRulesProtected);
			List<FileSystemAccessRule> source = accessControl.GetAccessRules(includeExplicit: true, includeInherited: true, typeof(SecurityIdentifier)).Cast<FileSystemAccessRule>().ToList();
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYl(), source.All((FileSystemAccessRule r) => !r.IsInherited));
			List<FileSystemAccessRule> allow = source.Where((FileSystemAccessRule r) => r.AccessControlType == AccessControlType.Allow).ToList();
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYM(), Has(securityIdentifier2, FileSystemRights.FullControl));
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYm(), Has(securityIdentifier3, FileSystemRights.FullControl));
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYN(), Has(sidUsers, FileSystemRights.ReadAndExecute));
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYn(), allow.Count == 3);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYO(), !allow.Any((FileSystemAccessRule r) => IsBroad(r, sidUsers, sidAuthed) && (r.FileSystemRights & (FileSystemRights.Write | FileSystemRights.DeleteSubdirectoriesAndFiles | FileSystemRights.Delete | FileSystemRights.ChangePermissions | FileSystemRights.TakeOwnership)) != 0));
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYo(), !InstallSecurity.IsBroadWritable(text2, out reasons));
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYP(), !FileBroadWritable(text3));
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYp(), !InstallSecurity.IsBroadWritable(path, out reasons));
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYQ(), !InstallSecurity.IsBroadWritable(InstallSecurity.BuildProtectedSecurity(setOwnerAdministrators: false), out reasons));
			bool Has(SecurityIdentifier securityIdentifier, FileSystemRights rights)
			{
				return allow.Any((FileSystemAccessRule r) => ((SecurityIdentifier)r.IdentityReference).Value == securityIdentifier.Value && r.FileSystemRights == (rights | FileSystemRights.Synchronize) && (r.InheritanceFlags & (InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit)) == (InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit));
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYq() + ex.GetType().Name);
			fails++;
		}
		finally
		{
			TryCleanup(text, user);
		}
		Console.WriteLine((fails == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYr() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYR() + fails + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcJ()));
		return (fails != 0) ? 1 : 0;
		void C(string what, bool flag)
		{
			Console.WriteLine((flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qt() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qs()) + what);
			if (!flag)
			{
				fails++;
			}
		}
	}

	private static bool IsBroad(FileSystemAccessRule r, SecurityIdentifier users, SecurityIdentifier authed)
	{
		string value = ((SecurityIdentifier)r.IdentityReference).Value;
		if (!(value == users.Value))
		{
			return value == authed.Value;
		}
		return true;
	}

	private static bool FileBroadWritable(string file)
	{
		List<string> reasons;
		return InstallSecurity.IsBroadWritable(new FileInfo(file).GetAccessControl(AccessControlSections.Access), out reasons);
	}

	private static void TryCleanup(string? parent, SecurityIdentifier me)
	{
		if (parent == null)
		{
			return;
		}
		try
		{
			if (!Directory.Exists(parent))
			{
				return;
			}
			GrantSelfFull(new DirectoryInfo(parent), me);
			foreach (FileSystemInfo item in new DirectoryInfo(parent).EnumerateFileSystemInfos(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adB(), SearchOption.AllDirectories))
			{
				try
				{
					if (item is DirectoryInfo d)
					{
						GrantSelfFull(d, me);
					}
					else if (item is FileInfo f)
					{
						GrantSelfFullFile(f, me);
					}
				}
				catch
				{
				}
			}
			Directory.Delete(parent, recursive: true);
		}
		catch
		{
		}
	}

	private static void GrantSelfFull(DirectoryInfo d, SecurityIdentifier me)
	{
		DirectorySecurity accessControl = d.GetAccessControl(AccessControlSections.Access);
		accessControl.SetAccessRuleProtection(isProtected: false, preserveInheritance: false);
		accessControl.AddAccessRule(new FileSystemAccessRule(me, FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		d.SetAccessControl(accessControl);
	}

	private static void GrantSelfFullFile(FileInfo f, SecurityIdentifier me)
	{
		FileSecurity accessControl = f.GetAccessControl(AccessControlSections.Access);
		accessControl.SetAccessRuleProtection(isProtected: false, preserveInheritance: false);
		accessControl.AddAccessRule(new FileSystemAccessRule(me, FileSystemRights.FullControl, AccessControlType.Allow));
		f.SetAccessControl(accessControl);
	}
}
