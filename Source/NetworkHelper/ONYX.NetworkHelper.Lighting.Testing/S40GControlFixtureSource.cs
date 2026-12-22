using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

internal sealed class S40GControlFixtureSource : IS40GIdentitySource
{
	internal sealed class Io : IS40GIdentityIo, IDisposable
	{
		private readonly FakeClock _clock;

		private readonly Dictionary<ushort, int> _hits = new Dictionary<ushort, int>();

		internal readonly List<S40GRequest> Calls = new List<S40GRequest>();

		internal string Mode = "ok";

		internal S40GControlAdmission? Gate;

		internal Action<S40GRequest>? BeforeIo;

		internal int Reads;

		internal int Writes;

		internal int DisposeCount;

		internal int FailWriteAt;

		internal Io(FakeClock clock)
		{
			_clock = clock;
		}

		public S40GReply Execute(S40GRequest request)
		{
			if (Gate != null && !Gate.Permit(request))
			{
				return new S40GReply(Ok: false, Array.Empty<byte>(), 0, "admission_refused");
			}
			BeforeIo?.Invoke(request);
			Calls.Add(request);
			byte[] array = request.Buffer.ToArray();
			if (request.Ioctl == 2954240 && S40GIdentityProtocol.U32(array, 0) == 0)
			{
				S40GIdentityProtocol.Put(array, 0, 36u);
				S40GIdentityProtocol.Put(array, 4, 256u);
				S40GIdentityProtocol.Put(array, 16, 40u);
				S40GIdentityProtocol.Put(array, 20, 80u);
				S40GIdentityProtocol.Put(array, 28, (Mode == "bus") ? 11u : 17u);
				Encoding.ASCII.GetBytes((Mode == "model") ? "XPG SPECTRIX S20G" : "XPG SPECTRIX S40G").CopyTo(array, 40);
				if (Mode != "firmware")
				{
					Encoding.ASCII.GetBytes("VB411D4B").CopyTo(array, 80);
				}
			}
			else if (request.Ioctl == 2954240)
			{
				S40GIdentityProtocol.Put(array, 0, 48u);
				S40GIdentityProtocol.Put(array, 4, 48u);
				S40GIdentityProtocol.Put(array, 24, 40u);
				S40GIdentityProtocol.Put(array, 1048, (!(Mode == "fa_zero")) ? 1u : 0u);
				byte[] b = array;
				S40GIdentityProtocol.Put(b, 1052, Mode switch
				{
					"fb_zero" => 0u, 
					"fb_storage_effect" => 3u, 
					"fb_restrictive" => 65537u, 
					_ => 1u, 
				});
			}
			else if (array[80] == 250)
			{
				Reads++;
				ushort num = S40GControlProtocol.Register(request);
				_hits.TryGetValue(num, out var value);
				_hits[num] = value + 1;
				array[208] = ((num >= 7168) ? Config((Mode == "invalid_count") ? 11 : 10)[num - 7168] : NameBytes((Mode == "unknown") ? "AUDA0-E6K5-0101" : "AUMA0-E6K5-0104")[num - 4096]);
				if (Mode == "unstable" && num == 4096 && value == 1)
				{
					array[208] ^= 1;
				}
				S40GIdentityProtocol.Put(array, 16, 1u);
				if (Mode == "budget" && Reads == 3)
				{
					_clock.Advance(12000L);
				}
			}
			else
			{
				Writes++;
				if (Writes == FailWriteAt)
				{
					return new S40GReply(Ok: false, Array.Empty<byte>(), 0, "timeout_cancelled");
				}
				S40GIdentityProtocol.Put(array, 16, 1u);
			}
			S40GReply s40GReply = new S40GReply(Ok: true, array, array.Length, "ok");
			Gate?.Observe(request, s40GReply);
			return s40GReply;
		}

		public void Dispose()
		{
			DisposeCount++;
		}
	}

	internal const string Alias = "SCSI#Disk&Ven_NVMe&Prod_XPG_SPECTRIX_S40#private-device#{53f56307}";

	internal readonly FakeClock Clock;

	internal readonly List<Io> Ios = new List<Io>();

	internal string Mode = "ok";

	internal bool UseAdmission;

	internal Action<S40GRequest>? BeforeIo;

	internal int CandidatesCount = 1;

	internal int Censuses;

	internal S40GControlFixtureSource(FakeClock clock)
	{
		Clock = clock;
	}

	public IReadOnlyList<string> Candidates(out string result)
	{
		Censuses++;
		result = "fixture";
		return (from i in Enumerable.Range(0, CandidatesCount)
			select "SCSI#Disk&Ven_NVMe&Prod_XPG_SPECTRIX_S40#private-device#{53f56307}" + i).ToArray();
	}

	public IS40GIdentityIo? Open(string candidate, out string result)
	{
		Io io = new Io(Clock)
		{
			Mode = Mode,
			Gate = (UseAdmission ? new S40GControlAdmission() : null),
			BeforeIo = BeforeIo
		};
		Ios.Add(io);
		result = "opened";
		return io;
	}

	internal static byte[] NameBytes(string name = "AUMA0-E6K5-0104")
	{
		byte[] array = new byte[16];
		Encoding.ASCII.GetBytes(name).AsSpan(0, Math.Min(name.Length, 15)).CopyTo(array);
		return array;
	}

	internal static byte[] Config(int count = 10, int generation = 2)
	{
		byte[] array = new byte[64];
		array[2] = (byte)count;
		array[3] = (byte)count;
		array[(generation == 1) ? 19 : 27] = 130;
		return array;
	}

	internal static S40GProfile Profile()
	{
		S40GProfile.Match(NameBytes(), Config(), out S40GProfile profile, out string _);
		return profile;
	}
}
