using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class ReplayEvidenceContract
{
	internal enum Kind
	{
		LegacyHeavyBurst,
		CurrentDeclared,
		Unknown,
		Invalid
	}

	internal readonly record struct Evidence(Kind Kind, int? CoveredLightVersion, string Why)
	{
		internal bool IsLegacyHeavyBurst => Kind == Kind.LegacyHeavyBurst;

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECH());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ll());
			builder.Append(Kind.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gem());
			builder.Append(CoveredLightVersion.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append((object?)Why);
			return true;
		}
	}

	private static readonly HashSet<string> ModernEvidenceKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkE(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekc(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkD(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekd(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSf(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSG(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNp(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNQ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eke()
	};

	internal static Evidence Read(IReadOnlyList<string> lines)
	{
		int num = 0;
		int num2 = 0;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		int? coveredLightVersion = null;
		foreach (string line in lines)
		{
			string text = line.Trim();
			if (text.Length == 0 || text[0] != '{')
			{
				continue;
			}
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(text);
				JsonElement rootElement = jsonDocument.RootElement;
				if (HasDuplicates(rootElement))
				{
					return Invalid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erV());
				}
				flag4 |= HasModernEvidence(rootElement) || HasLightRow(rootElement);
				if (!rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq(), out var value) || value.ValueKind != JsonValueKind.String || value.GetString() != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baq() || !rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfc(), out var value2) || value2.ValueKind != JsonValueKind.String)
				{
					continue;
				}
				string @string = value2.GetString();
				if (@string != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV() && @string != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceT() && @string != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFA())
				{
					continue;
				}
				if (!rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfD(), out var value3) || value3.ValueKind != JsonValueKind.String)
				{
					return Invalid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erv());
				}
				using JsonDocument jsonDocument2 = JsonDocument.Parse(value3.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				JsonElement rootElement2 = jsonDocument2.RootElement;
				if (rootElement2.ValueKind != JsonValueKind.Object || HasDuplicates(rootElement2))
				{
					return Invalid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erW());
				}
				flag4 |= HasModernEvidence(rootElement2);
				if (@string == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV())
				{
					if (++num2 != 1)
					{
						return Invalid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erw());
					}
					if (!Int(rootElement2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erX(), out var value4) || value4 <= 0)
					{
						return Invalid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erx());
					}
					if (rootElement2.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erY(), out var value5))
					{
						if (value5.ValueKind != JsonValueKind.Number || !value5.TryGetInt32(out var value6))
						{
							return Invalid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ery());
						}
						coveredLightVersion = value6;
					}
					flag5 = rootElement2.EnumerateObject().Any(delegate(JsonProperty p)
					{
						string name = p.Name;
						return !(name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erX()) && !(name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erY());
					});
					continue;
				}
				if (++num != 1)
				{
					return Invalid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erZ());
				}
				flag = @string == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceT();
				if (flag && rootElement2.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erz(), out var value7) && value7.ValueKind == JsonValueKind.Object && value7.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSA(), out var value8) && value8.ValueKind == JsonValueKind.Object)
				{
					flag3 = value8.EnumerateObject().Any((JsonProperty p) => string.Equals(p.Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geN(), StringComparison.OrdinalIgnoreCase));
					flag2 = Int(value8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSa(), out var value9) && value9 > 0 && Int(value8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSB(), out var value10) && value10 > 0 && Int(value8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSb(), out var value11) && value11 >= 0;
				}
			}
			catch (JsonException)
			{
				return Invalid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSC());
			}
		}
		if (num != 1)
		{
			return new Evidence(Kind.Unknown, coveredLightVersion, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSc());
		}
		if (coveredLightVersion.HasValue)
		{
			int valueOrDefault = coveredLightVersion.GetValueOrDefault();
			if (valueOrDefault != 1)
			{
				return new Evidence(Kind.Unknown, valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSD());
			}
			return new Evidence(Kind.CurrentDeclared, valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSd());
		}
		if (flag4 || flag5)
		{
			return new Evidence(Kind.Unknown, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSE());
		}
		if (!flag || !flag2 || flag3)
		{
			return new Evidence(Kind.Unknown, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSe());
		}
		return new Evidence(Kind.LegacyHeavyBurst, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSF());
	}

	private static Evidence Invalid(string why)
	{
		return new Evidence(Kind.Invalid, null, why);
	}

	private static bool Int(JsonElement obj, string name, out int value)
	{
		value = 0;
		if (obj.TryGetProperty(name, out var value2) && value2.ValueKind == JsonValueKind.Number)
		{
			return value2.TryGetInt32(out value);
		}
		return false;
	}

	private static bool HasDuplicates(JsonElement value)
	{
		if (value.ValueKind == JsonValueKind.Object)
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			foreach (JsonProperty item in value.EnumerateObject())
			{
				if (!hashSet.Add(item.Name) || HasDuplicates(item.Value))
				{
					return true;
				}
			}
		}
		else if (value.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement item2 in value.EnumerateArray())
			{
				if (HasDuplicates(item2))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool HasModernEvidence(JsonElement value)
	{
		if (value.ValueKind == JsonValueKind.Object)
		{
			foreach (JsonProperty item in value.EnumerateObject())
			{
				if (ModernEvidenceKeys.Contains(item.Name) || HasModernEvidence(item.Value))
				{
					return true;
				}
			}
		}
		if (value.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement item2 in value.EnumerateArray())
			{
				if (HasModernEvidence(item2))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool HasLightRow(JsonElement row)
	{
		if (row.ValueKind == JsonValueKind.Object && row.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq(), out var value) && value.ValueKind == JsonValueKind.String && value.GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG() && row.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKY(), out var value2) && value2.ValueKind == JsonValueKind.String)
		{
			if (!value2.GetString().StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFf(), StringComparison.Ordinal))
			{
				return value2.GetString().StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFG(), StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}
}
