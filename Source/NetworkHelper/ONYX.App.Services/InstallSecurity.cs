using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace ONYX.App.Services;

internal static class InstallSecurity
{
	internal readonly record struct HardenResult(bool Applied, int ChildrenReset, string? Error);

	internal enum ProtectedInstallRole
	{
		App,
		Helper
	}

	internal readonly record struct CustodyAce(string Sid, int Mask, bool Allow, bool InheritOnly, bool Ordinary);

	internal sealed class ProtectedReadLease : IDisposable
	{
		private sealed class Shared(string root)
		{
			private sealed class HeldStream(Node node) : Stream
			{
				private long _position;

				public override bool CanRead => true;

				public override bool CanSeek => true;

				public override bool CanWrite => false;

				public override long Length => node.Length;

				public override long Position
				{
					get
					{
						return _position;
					}
					set
					{
						if (value < 0 || value > Length)
						{
							throw Closed();
						}
						_position = value;
					}
				}

				public override int Read(byte[] bytes, int offset, int count)
				{
					int num = RandomAccess.Read(node.Handle, bytes.AsSpan(offset, (int)Math.Min(count, Length - _position)), _position);
					_position += num;
					return num;
				}

				public override long Seek(long offset, SeekOrigin origin)
				{
					Position = checked(origin switch
					{
						SeekOrigin.Begin => 0L, 
						SeekOrigin.Current => _position, 
						SeekOrigin.End => Length, 
						_ => throw Closed(), 
					} + offset);
					return Position;
				}

				public override void Flush()
				{
				}

				public override void SetLength(long value)
				{
					throw new NotSupportedException();
				}

				public override void Write(byte[] bytes, int offset, int count)
				{
					throw new NotSupportedException();
				}
			}

			internal readonly object Gate = new object();

			internal int Refs = 1;

			internal readonly List<Node> Nodes = new List<Node>();

			internal string RootPath => root;

			internal void PinParents(string path)
			{
				Stack<string> stack = new Stack<string>();
				for (DirectoryInfo directoryInfo = new DirectoryInfo(path); directoryInfo != null; directoryInfo = directoryInfo.Parent)
				{
					stack.Push(directoryInfo.FullName);
				}
				string result;
				while (stack.TryPop(out result))
				{
					Pin(result, directory: true, result.Equals(root, StringComparison.OrdinalIgnoreCase), 0L);
				}
			}

			internal void Pin(string path, bool directory, bool protectedRoot, long maximum)
			{
				if (Nodes.Any((Node n) => n.Path.Equals(path, StringComparison.OrdinalIgnoreCase)))
				{
					return;
				}
				if (Nodes.Count >= 96)
				{
					throw Closed();
				}
				SafeFileHandle safeFileHandle = CustodyCreateFile(path, (uint)(0x20080 | ((!directory) ? int.MinValue : 0)), 1u, 0, 3u, (uint)(0x200000 | (directory ? 33554432 : 0)), 0);
				if (safeFileHandle.IsInvalid)
				{
					safeFileHandle.Dispose();
					throw Closed();
				}
				bool ancestor = directory && !path.Equals(root, StringComparison.OrdinalIgnoreCase) && !path.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
				try
				{
					Nodes.Add(Node.Capture(path, safeFileHandle, directory, protectedRoot, ancestor, maximum));
				}
				catch
				{
					safeFileHandle.Dispose();
					throw;
				}
			}

			internal bool Current()
			{
				lock (Gate)
				{
					try
					{
						return Refs > 0 && Nodes.All((Node n) => n.Current());
					}
					catch
					{
						return false;
					}
				}
			}

			private Node File(string relative)
			{
				if (!CanonicalProtectedRelative(relative) || !Current())
				{
					throw Closed();
				}
				string path = Path.GetFullPath(Path.Combine(root, relative.Replace('/', Path.DirectorySeparatorChar)));
				return Nodes.Single((Node n) => !n.Directory && n.Path.Equals(path, StringComparison.OrdinalIgnoreCase));
			}

			internal void RequireSameFile(string actualPath, string relative)
			{
				Node node = File(relative);
				using SafeFileHandle safeFileHandle = CustodyCreateFile(actualPath, 2147614848u, 1u, 0, 3u, 2097152u, 0);
				if (safeFileHandle.IsInvalid)
				{
					throw Closed();
				}
				Node node2 = Node.Capture(actualPath, safeFileHandle, directory: false, protectedRoot: false, ancestor: false, node.Maximum);
				if (node2.Index != node.Index || node2.Volume != node.Volume || !node.Current())
				{
					throw Closed();
				}
			}

			internal byte[] Read(string relative, int maximum)
			{
				Node node = File(relative);
				if (node.Length < 1 || node.Length > maximum)
				{
					throw Closed();
				}
				byte[] array = new byte[(int)node.Length];
				int num;
				for (int i = 0; i < array.Length; i += num)
				{
					num = RandomAccess.Read(node.Handle, array.AsSpan(i), i);
					if (num == 0)
					{
						throw Closed();
					}
				}
				if (!Current())
				{
					throw Closed();
				}
				return array;
			}

			internal string Hash(string relative, long maximum)
			{
				Node node = File(relative);
				if (node.Length < 1 || node.Length > maximum)
				{
					throw Closed();
				}
				using IncrementalHash incrementalHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
				byte[] array = new byte[16384];
				int num2;
				for (long num = 0L; num < node.Length; num += num2)
				{
					num2 = RandomAccess.Read(node.Handle, array.AsSpan(0, (int)Math.Min(array.Length, node.Length - num)), num);
					if (num2 == 0)
					{
						throw Closed();
					}
					incrementalHash.AppendData(array.AsSpan(0, num2));
				}
				if (!Current())
				{
					throw Closed();
				}
				return Convert.ToHexString(incrementalHash.GetHashAndReset()).ToLowerInvariant();
			}

			internal (string Name, Version Version) Assembly(string relative)
			{
				using HeldStream peStream = new HeldStream(File(relative));
				using PEReader pEReader = new PEReader((Stream)peStream);
				if (!pEReader.HasMetadata)
				{
					throw Closed();
				}
				MetadataReader metadataReader = pEReader.GetMetadataReader();
				AssemblyDefinition assemblyDefinition = metadataReader.GetAssemblyDefinition();
				return (Name: metadataReader.GetString(assemblyDefinition.Name), Version: assemblyDefinition.Version);
			}
		}

		private sealed record Node(string Path, SafeFileHandle Handle, bool Directory, bool ProtectedRoot, bool Ancestor, long Maximum, ulong Index, uint Volume, long Length, long Written, string FinalPath, string SecurityHash)
		{
			internal static Node Capture(string path, SafeFileHandle h, bool directory, bool protectedRoot, bool ancestor, long maximum)
			{
				if (CustodyGetFileType(h) != 1 || !CustodyGetInfo(h, out var info) || (info.Attributes & 0x10) != 0 != directory || (info.Attributes & 0x5E40) != 0 || (!directory && info.Links != 1))
				{
					throw Closed();
				}
				ulong num = ((ulong)info.IndexHigh << 32) | info.IndexLow;
				long num2 = (long)(((ulong)info.SizeHigh << 32) | info.SizeLow);
				if (num == 0L || (!directory && (num2 < 1 || num2 > maximum)))
				{
					throw Closed();
				}
				StringBuilder stringBuilder = new StringBuilder(2048);
				uint num3 = CustodyFinalPath(h, stringBuilder, 2048u, 0u);
				StringBuilder stringBuilder2 = new StringBuilder(2048);
				uint num4 = CustodyFinalPath(h, stringBuilder2, 2048u, 1u);
				StringBuilder stringBuilder3 = new StringBuilder(32);
				bool flag = ((num3 >= 2048 || num3 == 0) ? true : false);
				bool flag2 = flag;
				if (!flag2)
				{
					bool flag3 = ((num4 >= 2048 || num4 == 0) ? true : false);
					flag2 = flag3;
				}
				if (flag2 || !stringBuilder2.ToString().StartsWith("\\\\?\\Volume{", StringComparison.Ordinal) || !stringBuilder.ToString().TrimEnd('\\').Equals(("\\\\?\\" + System.IO.Path.GetFullPath(path)).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase) || !CustodyVolume(h, 0, 0u, 0, 0, 0, stringBuilder3, 32u) || stringBuilder3.ToString() != "NTFS")
				{
					throw Closed();
				}
				RawSecurityDescriptor rawSecurityDescriptor = ReadSecurity(h);
				List<CustodyAce> list = new List<CustodyAce>();
				RawAcl discretionaryAcl = rawSecurityDescriptor.DiscretionaryAcl;
				if (discretionaryAcl != null)
				{
					foreach (GenericAce item in discretionaryAcl)
					{
						CommonAce commonAce = item as CommonAce;
						flag2 = commonAce?.IsCallback ?? true;
						if (!flag2)
						{
							AceQualifier aceQualifier = commonAce.AceQualifier;
							flag = (uint)aceQualifier <= 1u;
							flag2 = !flag;
						}
						if (flag2)
						{
							throw Closed();
						}
						list.Add(new CustodyAce(commonAce.SecurityIdentifier.Value, commonAce.AccessMask, commonAce.AceQualifier == AceQualifier.AccessAllowed, (commonAce.AceFlags & AceFlags.InheritOnly) != 0, Ordinary: true));
					}
				}
				if (!ProtectedReadPolicy(rawSecurityDescriptor.Owner?.Value, (rawSecurityDescriptor.ControlFlags & ControlFlags.DiscretionaryAclPresent) != 0, (rawSecurityDescriptor.ControlFlags & ControlFlags.DiscretionaryAclProtected) != 0, list, ancestor, protectedRoot))
				{
					throw Closed();
				}
				byte[] array = new byte[rawSecurityDescriptor.BinaryLength];
				rawSecurityDescriptor.GetBinaryForm(array, 0);
				return new Node(path, h, directory, protectedRoot, ancestor, maximum, num, info.Volume, num2, ((long)info.Write.dwHighDateTime << 32) | (uint)info.Write.dwLowDateTime, stringBuilder2.ToString(), Convert.ToHexString(SHA256.HashData(array)));
			}

			internal bool Current()
			{
				if (Handle.IsClosed || Handle.IsInvalid)
				{
					return false;
				}
				Node node = Capture(Path, Handle, Directory, ProtectedRoot, Ancestor, Maximum);
				if (node.Index == Index && node.Volume == Volume && (Directory || (node.Length == Length && node.Written == Written)) && node.FinalPath == FinalPath)
				{
					return node.SecurityHash == SecurityHash;
				}
				return false;
			}
		}

		private struct Info
		{
			internal uint Attributes;

			internal FILETIME Creation;

			internal FILETIME Access;

			internal FILETIME Write;

			internal uint Volume;

			internal uint SizeHigh;

			internal uint SizeLow;

			internal uint Links;

			internal uint IndexHigh;

			internal uint IndexLow;
		}

		private readonly Shared _shared;

		private int _released;

		internal string RootPath => _shared.RootPath;

		private ProtectedReadLease(Shared shared)
		{
			_shared = shared;
		}

		internal bool Current()
		{
			if (Volatile.Read(in _released) == 0)
			{
				return _shared.Current();
			}
			return false;
		}

		internal ProtectedReadLease Borrow()
		{
			if (!Current())
			{
				throw Closed();
			}
			lock (_shared.Gate)
			{
				if (_released != 0 || _shared.Refs == 0)
				{
					throw Closed();
				}
				_shared.Refs++;
				return new ProtectedReadLease(_shared);
			}
		}

		internal static ProtectedReadLease OpenCurrentInstallation(ProtectedInstallRole role)
		{
			string processPath = Environment.ProcessPath;
			Assembly entryAssembly = Assembly.GetEntryAssembly();
			string text = role switch
			{
				ProtectedInstallRole.App => "ONYX", 
				ProtectedInstallRole.Helper => "ONYX.NetworkHelper", 
				_ => throw Closed(), 
			};
			if (processPath == null || entryAssembly?.GetName().Name != text || string.IsNullOrEmpty(entryAssembly.Location))
			{
				throw Closed();
			}
			processPath = LongLocalPath(processPath);
			string text2 = LongLocalPath(entryAssembly.Location);
			if (!Path.GetFileName(processPath).Equals(text + ".exe", StringComparison.OrdinalIgnoreCase))
			{
				throw Closed();
			}
			string text3 = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.GetDirectoryName(processPath)));
			if (role == ProtectedInstallRole.Helper && !Path.GetFileName(text3).Equals("NetworkHelper", StringComparison.OrdinalIgnoreCase))
			{
				throw Closed();
			}
			string text4 = ((role == ProtectedInstallRole.App) ? text3 : Path.GetDirectoryName(text3));
			if (text4.Length < 3 || !char.IsAsciiLetter(text4[0]) || text4[1] != ':' || text4[2] != '\\' || !text2.Equals(Path.Combine(text3, text + ".dll"), StringComparison.OrdinalIgnoreCase))
			{
				throw Closed();
			}
			Shared shared = new Shared(text4);
			ProtectedReadLease protectedReadLease = new ProtectedReadLease(shared);
			try
			{
				shared.PinParents(text4);
				protectedReadLease.OpenFile("ONYX.exe", 134217728L);
				protectedReadLease.OpenFile("ONYX.dll", 134217728L);
				if (role == ProtectedInstallRole.Helper)
				{
					protectedReadLease.OpenFile("NetworkHelper/ONYX.NetworkHelper.exe", 134217728L);
					protectedReadLease.OpenFile("NetworkHelper/ONYX.NetworkHelper.dll", 134217728L);
				}
				string text5 = ((role == ProtectedInstallRole.App) ? string.Empty : "NetworkHelper/");
				shared.RequireSameFile(processPath, text5 + text + ".exe");
				shared.RequireSameFile(text2, text5 + text + ".dll");
				string text6 = LongLocalPath(typeof(ProtectedReadLease).Assembly.Location);
				if (!text6.Equals(text2, StringComparison.OrdinalIgnoreCase))
				{
					if (!Path.GetDirectoryName(Path.GetFullPath(text6)).Equals(text4, StringComparison.OrdinalIgnoreCase))
					{
						throw Closed();
					}
					protectedReadLease.OpenFile(Path.GetFileName(text6), 134217728L);
				}
				(string, Version) tuple = protectedReadLease.ReadAssembly((role == ProtectedInstallRole.App) ? "ONYX.dll" : "NetworkHelper/ONYX.NetworkHelper.dll");
				if (tuple.Item1 != text || tuple.Item2 != entryAssembly.GetName().Version)
				{
					throw Closed();
				}
				return protectedReadLease;
			}
			catch
			{
				protectedReadLease.Dispose();
				throw;
			}
		}

		internal void OpenFile(string relative, long maximum)
		{
			if (!CanonicalProtectedRelative(relative) || !Current())
			{
				throw Closed();
			}
			string fullPath = Path.GetFullPath(Path.Combine(RootPath, relative.Replace('/', Path.DirectorySeparatorChar)));
			if (!fullPath.StartsWith(RootPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
			{
				throw Closed();
			}
			_shared.PinParents(Path.GetDirectoryName(fullPath));
			_shared.Pin(fullPath, directory: false, protectedRoot: false, maximum);
		}

		internal byte[] ReadFile(string relative, int maximum)
		{
			return _shared.Read(relative, maximum);
		}

		internal string HashFile(string relative, long maximum)
		{
			return _shared.Hash(relative, maximum);
		}

		internal (string Name, Version Version) ReadAssembly(string relative)
		{
			return _shared.Assembly(relative);
		}

		public void Dispose()
		{
			if (Interlocked.Exchange(ref _released, 1) != 0)
			{
				return;
			}
			lock (_shared.Gate)
			{
				if (--_shared.Refs != 0)
				{
					return;
				}
				foreach (Node item in _shared.Nodes.AsEnumerable().Reverse())
				{
					item.Handle.Dispose();
				}
			}
		}

		private static RawSecurityDescriptor ReadSecurity(SafeFileHandle handle)
		{
			nint descriptor = 0;
			try
			{
				if (CustodySecurity(handle, 1u, 5u, out var _, out var _, out var _, out var _, out descriptor) != 0 || descriptor == 0)
				{
					throw Closed();
				}
				uint num = CustodySecurityLength(descriptor);
				if ((num < 20 || num > 32768) ? true : false)
				{
					throw Closed();
				}
				byte[] array = new byte[num];
				Marshal.Copy(descriptor, array, 0, array.Length);
				return new RawSecurityDescriptor(array, 0);
			}
			finally
			{
				if (descriptor != 0)
				{
					CustodyLocalFree(descriptor);
				}
			}
		}

		private static IOException Closed()
		{
			return new IOException("protected_installation_unavailable");
		}

		private static string LongLocalPath(string path)
		{
			StringBuilder stringBuilder = new StringBuilder(2048);
			uint num = CustodyLongPath(path, stringBuilder, 2048u);
			if ((num >= 2048 || num == 0) ? true : false)
			{
				throw Closed();
			}
			string text = stringBuilder.ToString();
			if (text.StartsWith("\\\\?\\", StringComparison.Ordinal))
			{
				string text2 = text;
				text = text2.Substring(4, text2.Length - 4);
			}
			if (text.Length < 3 || !char.IsAsciiLetter(text[0]) || text[1] != ':' || text[2] != '\\')
			{
				throw Closed();
			}
			return Path.GetFullPath(text);
		}

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "CreateFileW", SetLastError = true)]
		private static extern SafeFileHandle CustodyCreateFile(string path, uint access, uint share, nint security, uint disposition, uint flags, nint template);

		[DllImport("kernel32.dll", EntryPoint = "GetFileType", SetLastError = true)]
		private static extern uint CustodyGetFileType(SafeFileHandle h);

		[DllImport("kernel32.dll", EntryPoint = "GetFileInformationByHandle", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool CustodyGetInfo(SafeFileHandle h, out Info info);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetFinalPathNameByHandleW", SetLastError = true)]
		private static extern uint CustodyFinalPath(SafeFileHandle h, StringBuilder text, uint capacity, uint flags);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetVolumeInformationByHandleW", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool CustodyVolume(SafeFileHandle h, nint name, uint capacity, nint serial, nint component, nint flags, StringBuilder fs, uint fsCapacity);

		[DllImport("advapi32.dll", EntryPoint = "GetSecurityInfo")]
		private static extern uint CustodySecurity(SafeFileHandle h, uint type, uint security, out nint owner, out nint group, out nint dacl, out nint sacl, out nint descriptor);

		[DllImport("advapi32.dll", EntryPoint = "GetSecurityDescriptorLength")]
		private static extern uint CustodySecurityLength(nint sd);

		[DllImport("kernel32.dll", EntryPoint = "LocalFree")]
		private static extern nint CustodyLocalFree(nint value);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetLongPathNameW", SetLastError = true)]
		private static extern uint CustodyLongPath(string path, StringBuilder text, uint capacity);
	}

	private static readonly WellKnownSidType[] BroadSidTypes = new WellKnownSidType[4]
	{
		WellKnownSidType.BuiltinUsersSid,
		WellKnownSidType.AuthenticatedUserSid,
		WellKnownSidType.WorldSid,
		WellKnownSidType.InteractiveSid
	};

	private const int WriteMaskSpecific = 852310;

	private const int WriteMaskGeneric = 1342177280;

	private const int WriteMask = 1343029590;

	private const InheritanceFlags SubtreeInherit = InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit;

	private static SecurityIdentifier Sid(WellKnownSidType t)
	{
		return new SecurityIdentifier(t, null);
	}

	public static DirectorySecurity BuildProtectedSecurity(bool setOwnerAdministrators)
	{
		DirectorySecurity directorySecurity = new DirectorySecurity();
		directorySecurity.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
		if (setOwnerAdministrators)
		{
			directorySecurity.SetOwner(Sid(WellKnownSidType.BuiltinAdministratorsSid));
		}
		directorySecurity.AddAccessRule(new FileSystemAccessRule(Sid(WellKnownSidType.LocalSystemSid), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		directorySecurity.AddAccessRule(new FileSystemAccessRule(Sid(WellKnownSidType.BuiltinAdministratorsSid), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		directorySecurity.AddAccessRule(new FileSystemAccessRule(Sid(WellKnownSidType.BuiltinUsersSid), FileSystemRights.ReadAndExecute, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		return directorySecurity;
	}

	public static bool IsBroadWritable(string path, out List<string> reasons)
	{
		reasons = new List<string>();
		try
		{
			AppendBroadWriteReasons(new DirectoryInfo(path).GetAccessControl(AccessControlSections.Access), reasons);
		}
		catch (Exception ex)
		{
			reasons.Add("read-failed:" + ex.GetType().Name);
			return true;
		}
		return reasons.Count > 0;
	}

	public static bool IsBroadWritable(CommonObjectSecurity sec, out List<string> reasons)
	{
		reasons = new List<string>();
		AppendBroadWriteReasons(sec, reasons);
		return reasons.Count > 0;
	}

	private static void AppendBroadWriteReasons(CommonObjectSecurity sec, List<string> reasons)
	{
		HashSet<string> hashSet = new HashSet<string>(BroadSidTypes.Select((WellKnownSidType t) => Sid(t).Value), StringComparer.OrdinalIgnoreCase);
		foreach (FileSystemAccessRule accessRule in sec.GetAccessRules(includeExplicit: true, includeInherited: true, typeof(SecurityIdentifier)))
		{
			if (accessRule.AccessControlType == AccessControlType.Allow)
			{
				string value = ((SecurityIdentifier)accessRule.IdentityReference).Value;
				if (hashSet.Contains(value) && (accessRule.FileSystemRights & (FileSystemRights)0x500D0156) != 0 && !reasons.Contains(value))
				{
					reasons.Add(value);
				}
			}
		}
		reasons.Sort(StringComparer.Ordinal);
	}

	public static HardenResult Harden(string path, bool setOwner)
	{
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			directoryInfo.SetAccessControl(BuildProtectedSecurity(setOwner));
			int childrenReset = ResetChildren(directoryInfo);
			return new HardenResult(Applied: true, childrenReset, null);
		}
		catch (Exception ex)
		{
			return new HardenResult(Applied: false, 0, ex.GetType().Name);
		}
	}

	private static int ResetChildren(DirectoryInfo root)
	{
		int num = 0;
		IEnumerable<FileSystemInfo> enumerable;
		try
		{
			enumerable = root.EnumerateFileSystemInfos("*", SearchOption.AllDirectories);
		}
		catch
		{
			return 0;
		}
		foreach (FileSystemInfo item in enumerable)
		{
			try
			{
				if (item is DirectoryInfo directoryInfo)
				{
					DirectorySecurity accessControl = directoryInfo.GetAccessControl(AccessControlSections.Access);
					if (ResetOne(accessControl))
					{
						directoryInfo.SetAccessControl(accessControl);
						num++;
					}
				}
				else if (item is FileInfo fileInfo)
				{
					FileSecurity accessControl2 = fileInfo.GetAccessControl(AccessControlSections.Access);
					if (ResetOne(accessControl2))
					{
						fileInfo.SetAccessControl(accessControl2);
						num++;
					}
				}
			}
			catch
			{
			}
		}
		return num;
	}

	private static bool ResetOne(FileSystemSecurity sec)
	{
		bool result = false;
		if (sec.AreAccessRulesProtected)
		{
			sec.SetAccessRuleProtection(isProtected: false, preserveInheritance: false);
			result = true;
		}
		HashSet<string> hashSet = new HashSet<string>(BroadSidTypes.Select((WellKnownSidType t) => Sid(t).Value), StringComparer.OrdinalIgnoreCase);
		foreach (FileSystemAccessRule accessRule in sec.GetAccessRules(includeExplicit: true, includeInherited: false, typeof(SecurityIdentifier)))
		{
			if (accessRule.AccessControlType == AccessControlType.Allow)
			{
				string value = ((SecurityIdentifier)accessRule.IdentityReference).Value;
				if (hashSet.Contains(value) && (accessRule.FileSystemRights & (FileSystemRights)0x500D0156) != 0)
				{
					sec.RemoveAccessRuleSpecific(accessRule);
					result = true;
				}
			}
		}
		return result;
	}

	internal static bool ProtectedReadPolicy(string? owner, bool daclPresent, bool protectedDacl, IReadOnlyList<CustodyAce> aces, bool ancestor, bool requireProtected)
	{
		bool flag = !Trusted(owner) || !daclPresent || (requireProtected && !protectedDacl);
		if (!flag)
		{
			int count = aces.Count;
			bool flag2 = ((count < 1 || count > 128) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return false;
		}
		foreach (CustodyAce ace in aces)
		{
			if (!ace.Ordinary || (ace.Allow && !Trusted(ace.Sid) && (!ancestor || !ace.InheritOnly) && (ace.Mask & (ancestor ? 1343029570 : 1343029590)) != 0))
			{
				return false;
			}
		}
		return true;
		static bool Trusted(string? sid)
		{
			switch (sid)
			{
			case "S-1-5-18":
			case "S-1-5-32-544":
			case "S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464":
				return true;
			default:
				return false;
			}
		}
	}

	internal static bool CanonicalProtectedRelative(string value)
	{
		int length = value.Length;
		bool flag = ((length < 1 || length > 512) ? true : false);
		if (flag || value.StartsWith('/') || value.Contains('\\') || value.Any((char c2) => char.IsControl(c2) || "<>:\"|?*".Contains(c2)))
		{
			return false;
		}
		string[] array = value.Split('/');
		foreach (string text in array)
		{
			int length2 = text.Length;
			flag = ((length2 < 1 || length2 > 128) ? true : false);
			bool flag2 = flag;
			if (!flag2)
			{
				bool flag3 = ((text == "." || text == "..") ? true : false);
				flag2 = flag3;
			}
			if (flag2 || text.Trim() != text || text.EndsWith('.'))
			{
				return false;
			}
			string text2 = text.Split('.')[0].ToUpperInvariant();
			switch (text2)
			{
			case "CON":
			case "PRN":
			case "AUX":
			case "NUL":
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			if (!flag2)
			{
				if (text2.Length != 4 || (!text2.StartsWith("COM") && !text2.StartsWith("LPT")))
				{
					continue;
				}
				char c = text2[3];
				if (c < '1' || c > '9')
				{
					continue;
				}
			}
			return false;
		}
		return true;
	}
}
