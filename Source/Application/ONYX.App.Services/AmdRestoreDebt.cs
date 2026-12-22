using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class AmdRestoreDebt
{
	internal sealed record ResetSettlement(int[] Baseline, int[] LedgerIds)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTO());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTo());
			builder.Append(Baseline);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTP());
			builder.Append(LedgerIds);
			return true;
		}
	}

	internal sealed class Domain
	{
		[JsonPropertyName("Name")]
		public string Name { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		[JsonPropertyName("Capabilities")]
		public string Capabilities { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		[JsonPropertyName("StructuralCapabilities")]
		public string StructuralCapabilities { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		[JsonPropertyName("Original")]
		public int[] Original { get; set; } = Array.Empty<int>();


		[JsonPropertyName("Known")]
		public List<int[]> Known { get; set; } = new List<int[]>();


		[JsonPropertyName("BeforeCurrent")]
		public int[] BeforeCurrent { get; set; } = Array.Empty<int>();


		[JsonPropertyName("FactoryTarget")]
		public int[]? FactoryTarget { get; set; }

		[JsonPropertyName("Ledger")]
		public Dictionary<int, int?> Ledger { get; set; } = new Dictionary<int, int?>();

	}

	internal sealed class Document
	{
		[JsonPropertyName("Schema")]
		public int Schema { get; set; } = 1;


		[JsonPropertyName("Identity")]
		public string Identity { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


		[JsonPropertyName("Domains")]
		public List<Domain> Domains { get; set; } = new List<Domain>();

	}

	internal const string FileName = "amd-native-restore.json";

	internal static string? PathOverride;

	internal static bool Restoring;

	internal static bool PreserveResetDebt;

	internal static string? Fault;

	internal static string Identity = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	internal static Func<string, int[]?> Read = (string _) => (int[]?)null;

	internal static Func<string, int[], bool> Write = (string _, int[] _) => false;

	internal static Func<IReadOnlyList<Domain>, bool>? WriteBatch;

	internal static Func<string, string> Capabilities = (string _) => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	internal static Func<string, string> StructuralCapabilities = (string _) => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	internal static Func<string, int[]> LedgerIds = (string _) => Array.Empty<int>();

	internal static Func<string, int[], int[], bool> MatchesTarget = (string _, int[] a, int[] b) => a.AsSpan().SequenceEqual(b);

	internal static Func<string, int[], int[], bool> MatchesFactoryTarget = (string _, int[] a, int[] b) => a.AsSpan().SequenceEqual(b);

	private static Document? _document;

	private static string FilePath => PathOverride ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQz());

	internal static byte[]? ReadSettledLegacyJournal(string identity)
	{
		try
		{
			using FileStream fileStream = new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
			long length = fileStream.Length;
			if (length < 1 || ((length > 65536) ? true : false))
			{
				return null;
			}
			byte[] array = new byte[(int)fileStream.Length];
			fileStream.ReadExactly(array);
			return AmdLegacyRecoveryEvidence.SettledJournal(array, identity) ? array : null;
		}
		catch
		{
			return null;
		}
	}

	private static Document Load()
	{
		Document document = _document;
		if (document != null)
		{
			return document;
		}
		if (!File.Exists(FilePath))
		{
			Document obj = new Document
			{
				Identity = Identity
			};
			_document = obj;
			return obj;
		}
		Document document2 = JsonSerializer.Deserialize<Document>(File.ReadAllText(FilePath)) ?? throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqA());
		if (document2.Schema != 1 || string.IsNullOrEmpty(document2.Identity) || document2.Domains == null || document2.Domains.Count > 100 || document2.Domains.Any(delegate(Domain x)
		{
			bool flag = string.IsNullOrEmpty(x.Name) || x.Original == null;
			if (!flag)
			{
				int num = x.Original.Length;
				flag = ((num < 1 || num > 512) ? true : false);
			}
			return flag || x.Known == null || x.Known.Count > 4 || x.Known.Any((int[] k) => k == null || k.Length != x.Original.Length) || x.Ledger == null || string.IsNullOrEmpty(x.Capabilities);
		}) || document2.Domains.Select((Domain x) => x.Name).Distinct<string>(StringComparer.Ordinal).Count() != document2.Domains.Count)
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqa());
		}
		return _document = document2;
	}

	private static void Save(Document d)
	{
		DurableFile.WriteAllText(FilePath, JsonSerializer.Serialize(d));
	}

	private static bool MatchesKnown(Domain domain, int[]? value)
	{
		int[] value2 = value;
		if (value2 != null)
		{
			if (!domain.Known.Any((int[] x) => MatchesTarget(domain.Name, value2, x)))
			{
				int[] factoryTarget = domain.FactoryTarget;
				if (factoryTarget != null)
				{
					return MatchesFactoryTarget(domain.Name, value2, factoryTarget);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static bool Equal(int[]? a, int[] b)
	{
		return a?.AsSpan().SequenceEqual(b) ?? false;
	}

	private static bool Compatible(Domain domain)
	{
		if (!string.IsNullOrEmpty(domain.StructuralCapabilities))
		{
			return StructuralCapabilities(domain.Name) == domain.StructuralCapabilities;
		}
		return Capabilities(domain.Name) == domain.Capabilities;
	}

	private static void Refuse(string why)
	{
		Fault = why;
		throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqB() + why);
	}

	internal static void Before(string name, int[]? current, int[] target, int[]? factoryTarget = null)
	{
		if (Restoring)
		{
			return;
		}
		try
		{
			if (!AmdIoSession.IsOwner)
			{
				Refuse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqb());
			}
			if (string.IsNullOrWhiteSpace(Identity))
			{
				Refuse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqC());
			}
			if (current == null || current.Length != target.Length || target.Length == 0)
			{
				Refuse(name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqc());
			}
			Document document = Load();
			if (document.Identity != Identity && document.Domains.Count > 0)
			{
				Refuse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqD());
			}
			document.Identity = Identity;
			string text = Capabilities(name);
			if (string.IsNullOrWhiteSpace(text))
			{
				Refuse(name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqd());
			}
			Domain domain = document.Domains.SingleOrDefault((Domain x) => x.Name == name);
			if (domain == null)
			{
				domain = new Domain
				{
					Name = name,
					Capabilities = text,
					StructuralCapabilities = StructuralCapabilities(name),
					Original = (int[])current.Clone(),
					Ledger = LedgerIds(name).ToDictionary((int id) => id, (int id) => AmdLeverLedger.Noted(id))
				};
				document.Domains.Add(domain);
			}
			else
			{
				if (!Compatible(domain))
				{
					Refuse(name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqE());
				}
				if (!Equal(current, domain.Original) && !MatchesKnown(domain, current))
				{
					Refuse(name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqe());
				}
			}
			domain.BeforeCurrent = (int[])current.Clone();
			domain.FactoryTarget = ((factoryTarget == null) ? null : ((int[])factoryTarget.Clone()));
			domain.Known = new List<int[]>
			{
				(int[])current.Clone(),
				(int[])target.Clone()
			};
			Save(document);
		}
		catch (Exception ex)
		{
			if (Fault == null)
			{
				Fault = name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqF() + ex.Message;
			}
			throw;
		}
	}

	internal static void After(string name)
	{
		if (Restoring)
		{
			return;
		}
		try
		{
			Document document = Load();
			Domain domain = document.Domains.SingleOrDefault((Domain x) => x.Name == name);
			if (domain == null)
			{
				return;
			}
			int[] now = Read(name);
			if (now == null)
			{
				Refuse(name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqf());
			}
			if (Equal(now, domain.Original))
			{
				document.Domains.Remove(domain);
			}
			else
			{
				if (!MatchesKnown(domain, now))
				{
					Refuse(name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqG());
				}
				if (!domain.Known.Any((int[] x) => Equal(now, x)))
				{
					domain.Known.Add((int[])now.Clone());
				}
			}
			Save(document);
		}
		catch (Exception ex)
		{
			if (Fault == null)
			{
				Fault = name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqg() + ex.Message;
			}
			throw;
		}
	}

	internal static bool Recover()
	{
		try
		{
			Document document = Load();
			if (document.Domains.Count == 0)
			{
				Fault = null;
				return true;
			}
			if (string.IsNullOrWhiteSpace(Identity) || document.Identity != Identity)
			{
				Refuse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqH());
			}
			Restoring = true;
			List<Domain> list = new List<Domain>();
			foreach (Domain domain2 in document.Domains)
			{
				int[] array = Read(domain2.Name);
				if (array == null)
				{
					Refuse(domain2.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqh());
				}
				if (!Equal(array, domain2.Original))
				{
					if (!Compatible(domain2))
					{
						Refuse(domain2.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqI());
					}
					if (!MatchesKnown(domain2, array))
					{
						Refuse(domain2.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqi());
					}
					list.Add(domain2);
				}
			}
			Func<IReadOnlyList<Domain>, bool> writeBatch = WriteBatch;
			if (writeBatch != null)
			{
				if (list.Count > 0 && !writeBatch(list))
				{
					Refuse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqJ());
				}
			}
			else
			{
				foreach (Domain item in list)
				{
					if (!Write(item.Name, item.Original))
					{
						Refuse(item.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqj());
					}
				}
			}
			Domain[] array2 = document.Domains.ToArray();
			foreach (Domain domain in array2)
			{
				if (!Equal(Read(domain.Name), domain.Original))
				{
					Refuse(domain.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqK());
				}
				AmdLeverLedger.RestoreDurably(domain.Ledger);
				document.Domains.Remove(domain);
				Save(document);
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqk() + domain.Name);
			}
			Fault = null;
			return true;
		}
		catch (Exception ex)
		{
			Fault = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqL() + ex.Message;
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dql() + Fault);
			return false;
		}
		finally
		{
			Restoring = false;
		}
	}

	internal static void SettleReset(Func<Domain, int[], ResetSettlement?> projectReset)
	{
		if (Restoring || PreserveResetDebt)
		{
			return;
		}
		try
		{
			Document document = Load();
			if (document.Domains.Count == 0)
			{
				return;
			}
			if (document.Identity != Identity)
			{
				Refuse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqM());
			}
			List<Domain> list = new List<Domain>();
			bool flag = false;
			foreach (Domain domain in document.Domains)
			{
				int[] now = Read(domain.Name);
				if (now == null)
				{
					continue;
				}
				ResetSettlement resetSettlement = projectReset(domain, now);
				if ((object)resetSettlement == null || resetSettlement.Baseline.Length != now.Length)
				{
					continue;
				}
				if (!Compatible(domain) || !domain.Known.Any((int[] x) => Equal(now, x)))
				{
					Refuse(domain.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqm());
				}
				flag = true;
				domain.Original = (int[])resetSettlement.Baseline.Clone();
				int[] ledgerIds = resetSettlement.LedgerIds;
				foreach (int num in ledgerIds)
				{
					if (domain.Ledger.ContainsKey(num))
					{
						domain.Ledger[num] = AmdLeverLedger.Noted(num);
					}
				}
				if (Equal(now, domain.Original))
				{
					list.Add(domain);
				}
			}
			if (!flag)
			{
				return;
			}
			AmdLeverLedger.PersistDurably();
			foreach (Domain item in list)
			{
				document.Domains.Remove(item);
			}
			Save(document);
		}
		catch (Exception ex)
		{
			if (Fault == null)
			{
				Fault = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqN() + ex.Message;
			}
			throw;
		}
	}

	internal static void ResetForTest()
	{
		_document = null;
		Restoring = false;
		PreserveResetDebt = false;
		Fault = null;
		Identity = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		Read = (string _) => (int[]?)null;
		Write = (string _, int[] _) => false;
		WriteBatch = null;
		Capabilities = (string _) => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		StructuralCapabilities = (string _) => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		LedgerIds = (string _) => Array.Empty<int>();
		MatchesTarget = (string _, int[] a, int[] b) => a.AsSpan().SequenceEqual(b);
		MatchesFactoryTarget = (string _, int[] a, int[] b) => a.AsSpan().SequenceEqual(b);
	}
}
