using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.Win32.SafeHandles;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class InstallSecurity
{
	internal readonly record struct HardenResult(bool Applied, int ChildrenReset, string? Error)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGv());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGW());
			builder.Append(Applied.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGw());
			builder.Append(ChildrenReset.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QM());
			builder.Append((object?)Error);
			return true;
		}
	}

	internal enum ProtectedInstallRole
	{
		App,
		Helper
	}

	internal readonly record struct CustodyAce(string Sid, int Mask, bool Allow, bool InheritOnly, bool Ordinary)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGX());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGx());
			builder.Append((object?)Sid);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGY());
			builder.Append(Mask.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGy());
			builder.Append(Allow.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGZ());
			builder.Append(InheritOnly.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGz());
			builder.Append(Ordinary.ToString());
			return true;
		}
	}

	internal sealed class ProtectedReadLease : IDisposable
	{
		private sealed class Shared
		{
			private sealed class HeldStream : Stream
			{
				[CompilerGenerated]
				private Node _003Cnode_003EP;

				private long _position;

				public override bool CanRead => true;

				public override bool CanSeek => true;

				public override bool CanWrite => false;

				public override long Length => _003Cnode_003EP.Length;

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

				public HeldStream(Node node)
				{
					_003Cnode_003EP = node;
				}

				public override int Read(byte[] bytes, int offset, int count)
				{
					int num = RandomAccess.Read(_003Cnode_003EP.Handle, bytes.AsSpan(offset, (int)Math.Min(count, Length - _position)), _position);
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

			[CompilerGenerated]
			private string _003Croot_003EP;

			internal readonly object Gate;

			internal int Refs;

			internal readonly List<Node> Nodes;

			internal string RootPath => _003Croot_003EP;

			public Shared(string root)
			{
				_003Croot_003EP = root;
				Gate = new object();
				Refs = 1;
				Nodes = new List<Node>();
			}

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
					Pin(result, directory: true, result.Equals(_003Croot_003EP, StringComparison.OrdinalIgnoreCase), 0L);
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
				SafeFileHandle safeFileHandle = CustodyCreateFile(path, 0x20080u | ((!directory) ? 2147483648u : 0u), 1u, 0, 3u, 0x200000u | (directory ? 33554432u : 0u), 0);
				if (safeFileHandle.IsInvalid)
				{
					safeFileHandle.Dispose();
					throw Closed();
				}
				int num;
				if (directory && !path.Equals(_003Croot_003EP, StringComparison.OrdinalIgnoreCase))
				{
					string text = path;
					ReadOnlySpan<char> readOnlySpan = _003Croot_003EP;
					char reference = Path.DirectorySeparatorChar;
					num = ((!text.StartsWith(string.Concat(readOnlySpan, new ReadOnlySpan<char>(ref reference)), StringComparison.OrdinalIgnoreCase)) ? 1 : 0);
				}
				else
				{
					num = 0;
				}
				bool ancestor = (byte)num != 0;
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
				string path = Path.GetFullPath(Path.Combine(_003Croot_003EP, relative.Replace('/', Path.DirectorySeparatorChar)));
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
				if (CustodyGetFileType(h) != 1 || !CustodyGetInfo(h, out var info) || (info.Attributes & 0x10) != 0 != directory || (info.Attributes & 0x5E40u) != 0 || (!directory && info.Links != 1))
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
				if (!flag)
				{
					flag = ((num4 >= 2048 || num4 == 0) ? true : false);
				}
				if (flag || !stringBuilder2.ToString().StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giw(), StringComparison.Ordinal) || !stringBuilder.ToString().TrimEnd('\\').Equals((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgC() + System.IO.Path.GetFullPath(path)).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase) || !CustodyVolume(h, 0, 0u, 0, 0, 0, stringBuilder3, 32u) || stringBuilder3.ToString() != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giX())
				{
					throw Closed();
				}
				RawSecurityDescriptor rawSecurityDescriptor = ReadSecurity(h);
				List<CustodyAce> list = new List<CustodyAce>();
				RawAcl discretionaryAcl = rawSecurityDescriptor.DiscretionaryAcl;
				if (discretionaryAcl != null)
				{
					AceEnumerator enumerator = discretionaryAcl.GetEnumerator();
					while (enumerator.MoveNext())
					{
						CommonAce commonAce = enumerator.Current as CommonAce;
						flag = commonAce?.IsCallback ?? true;
						if (!flag)
						{
							flag = (uint)commonAce.AceQualifier > 1u;
						}
						if (flag)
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

			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gix());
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
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FG());
				builder.Append((object?)Path);
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giY());
				builder.Append(Handle);
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giy());
				builder.Append(Directory.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giZ());
				builder.Append(ProtectedRoot.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giz());
				builder.Append(Ancestor.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHL());
				builder.Append(Maximum.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eg());
				builder.Append(Index.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJA());
				builder.Append(Volume.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJa());
				builder.Append(Length.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJB());
				builder.Append(Written.ToString());
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJb());
				builder.Append((object?)FinalPath);
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJC());
				builder.Append((object?)SecurityHash);
				return true;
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
			if (Volatile.Read(ref _released) == 0)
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
				ProtectedInstallRole.App => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU(), 
				ProtectedInstallRole.Helper => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dAU(), 
				_ => throw Closed(), 
			};
			if (processPath == null || entryAssembly?.GetName().Name != text || string.IsNullOrEmpty(entryAssembly.Location))
			{
				throw Closed();
			}
			processPath = LongLocalPath(processPath);
			string text2 = LongLocalPath(entryAssembly.Location);
			if (!Path.GetFileName(processPath).Equals(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgN(), StringComparison.OrdinalIgnoreCase))
			{
				throw Closed();
			}
			string text3 = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.GetDirectoryName(processPath)));
			if (role == ProtectedInstallRole.Helper && !Path.GetFileName(text3).Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edq(), StringComparison.OrdinalIgnoreCase))
			{
				throw Closed();
			}
			string text4 = ((role == ProtectedInstallRole.App) ? text3 : Path.GetDirectoryName(text3));
			if (text4.Length < 3 || !char.IsAsciiLetter(text4[0]) || text4[1] != ':' || text4[2] != '\\' || !text2.Equals(Path.Combine(text3, text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCX()), StringComparison.OrdinalIgnoreCase))
			{
				throw Closed();
			}
			Shared shared = new Shared(text4);
			ProtectedReadLease protectedReadLease = new ProtectedReadLease(shared);
			try
			{
				shared.PinParents(text4);
				protectedReadLease.OpenFile(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amW(), 134217728L);
				protectedReadLease.OpenFile(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgA(), 134217728L);
				if (role == ProtectedInstallRole.Helper)
				{
					protectedReadLease.OpenFile(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gga(), 134217728L);
					protectedReadLease.OpenFile(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgB(), 134217728L);
				}
				string text5 = ((role == ProtectedInstallRole.App) ? string.Empty : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CM());
				shared.RequireSameFile(processPath, text5 + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgN());
				shared.RequireSameFile(text2, text5 + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCX());
				string text6 = LongLocalPath(typeof(ProtectedReadLease).Assembly.Location);
				if (!text6.Equals(text2, StringComparison.OrdinalIgnoreCase))
				{
					if (!Path.GetDirectoryName(Path.GetFullPath(text6)).Equals(text4, StringComparison.OrdinalIgnoreCase))
					{
						throw Closed();
					}
					protectedReadLease.OpenFile(Path.GetFileName(text6), 134217728L);
				}
				(string, Version) tuple = protectedReadLease.ReadAssembly((role == ProtectedInstallRole.App) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgB());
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
			ReadOnlySpan<char> readOnlySpan = RootPath;
			char reference = Path.DirectorySeparatorChar;
			if (!fullPath.StartsWith(string.Concat(readOnlySpan, new ReadOnlySpan<char>(ref reference)), StringComparison.OrdinalIgnoreCase))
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
				if (num < 20 || num > 32768)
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
			return new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggb());
		}

		private static string LongLocalPath(string path)
		{
			StringBuilder stringBuilder = new StringBuilder(2048);
			uint num = CustodyLongPath(path, stringBuilder, 2048u);
			if (num >= 2048 || num == 0)
			{
				throw Closed();
			}
			string text = stringBuilder.ToString();
			if (text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgC(), StringComparison.Ordinal))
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
			reasons.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyS() + ex.GetType().Name);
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
				if (hashSet.Contains(value) && (accessRule.FileSystemRights & (FileSystemRights)1343029590) != 0 && !reasons.Contains(value))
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
			enumerable = root.EnumerateFileSystemInfos(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adB(), SearchOption.AllDirectories);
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
				if (hashSet.Contains(value) && (accessRule.FileSystemRights & (FileSystemRights)1343029590) != 0)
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
			flag = ((count < 1 || count > 128) ? true : false);
		}
		if (flag)
		{
			return false;
		}
		foreach (CustodyAce ace in aces)
		{
			if (!ace.Ordinary || (ace.Allow && !Trusted(ace.Sid) && (!ancestor || !ace.InheritOnly) && ((uint)ace.Mask & (ancestor ? 1343029570u : 1343029590u)) != 0))
			{
				return false;
			}
		}
		return true;
		static bool Trusted(string? sid)
		{
			if (sid == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyv() || sid == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyW() || sid == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyw())
			{
				return true;
			}
			return false;
		}
	}

	internal static bool CanonicalProtectedRelative(string value)
	{
		int length = value.Length;
		if (length < 1 || length > 512 || false || value.StartsWith('/') || value.Contains('\\') || value.Any((char c2) => char.IsControl(c2) || _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggc().Contains(c2)))
		{
			return false;
		}
		string[] array = value.Split('/');
		foreach (string text in array)
		{
			int length2 = text.Length;
			bool flag = ((length2 < 1 || length2 > 128) ? true : false);
			if (!flag)
			{
				flag = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH()) ? true : false);
			}
			if (flag || text.Trim() != text || text.EndsWith('.'))
			{
				return false;
			}
			string text2 = text.Split('.')[0].ToUpperInvariant();
			if (!(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dys()) && !(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyT()) && !(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyt()) && !(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyU()))
			{
				if (text2.Length != 4 || (!text2.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyu()) && !text2.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyV())))
				{
					continue;
				}
				char c3 = text2[3];
				if (c3 < '1' || c3 > '9')
				{
					continue;
				}
			}
			return false;
		}
		return true;
	}
}
