using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class HotkeyRules
{
	public readonly record struct Binding(uint Mod, uint Vk)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGS());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGs());
			builder.Append(Mod.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGT());
			builder.Append(Vk.ToString());
			return true;
		}
	}

	public readonly record struct Repair(string Slot, Binding From, Binding To)
	{
		public bool Disabled => To.Vk == 0;

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGt());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaW());
			builder.Append((object?)Slot);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGU());
			builder.Append(From.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGu());
			builder.Append(To.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGV());
			builder.Append(Disabled.ToString());
			return true;
		}
	}

	public const string SlotOverlay = "overlay";

	public const string SlotOverlayEdit = "overlayEdit";

	public const string SlotRecorder = "recorder";

	public const string SlotReplay = "replay";

	public const string SlotScreenshot = "screenshot";

	public static readonly string[] Priority = new string[5]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akz(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLs()
	};

	public const int TwinPathWindowMs = 300;

	public const int TwinEventWindowMs = 500;

	public const int RepeatStaleMs = 1100;

	public const int MinRecBeforeHotkeyStopMs = 2000;

	public static readonly (uint Mod, uint Vk) LegacyRecorderDefault = (Mod: 1u, Vk: 82u);

	private static readonly (uint Mod, uint Vk, string Owner)[] Foreign = new(uint, uint, string)[39]
	{
		(1u, 90u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW()),
		(1u, 82u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwD()),
		(5u, 82u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW()),
		(1u, 112u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW()),
		(1u, 119u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW()),
		(1u, 120u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW()),
		(1u, 121u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW()),
		(1u, 113u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW()),
		(1u, 114u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW()),
		(5u, 121u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW()),
		(1u, 123u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwd()),
		(1u, 73u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwE()),
		(1u, 67u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dBI()),
		(1u, 77u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwe()),
		(9u, 44u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwF()),
		(1u, 44u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwf()),
		(6u, 83u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI()),
		(6u, 73u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI()),
		(6u, 74u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI()),
		(6u, 85u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI()),
		(6u, 69u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI()),
		(6u, 67u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI()),
		(6u, 77u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI()),
		(6u, 71u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI()),
		(6u, 76u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI()),
		(6u, 79u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI()),
		(1u, 85u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI()),
		(1u, 76u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI()),
		(1u, 75u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI()),
		(8u, 71u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwF()),
		(9u, 82u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwF()),
		(9u, 84u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwF()),
		(9u, 70u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwF()),
		(9u, 71u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwF()),
		(4u, 9u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dDa()),
		(1u, 9u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwf()),
		(1u, 115u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwf()),
		(1u, 27u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwf()),
		(1u, 32u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwf())
	};

	public static string Label(string slot)
	{
		if (!(slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl()))
		{
			if (!(slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akz()))
			{
				if (!(slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq()))
				{
					if (!(slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA()))
					{
						if (slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLs())
						{
							return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwA();
						}
						return slot;
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWz();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWZ();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWy();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWY();
	}

	public static (uint Mod, uint Vk) Default(string slot)
	{
		if (!(slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl()))
		{
			if (!(slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akz()))
			{
				if (!(slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq()))
				{
					if (!(slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA()))
					{
						if (slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLs())
						{
							return (Mod: 1u, Vk: 74u);
						}
						return (Mod: 0u, Vk: 0u);
					}
					return (Mod: 1u, Vk: 83u);
				}
				return (Mod: 1u, Vk: 71u);
			}
			return (Mod: 1u, Vk: 80u);
		}
		return (Mod: 1u, Vk: 79u);
	}

	public static bool HasCtrlOrAlt(uint mod)
	{
		return (mod & 3) != 0;
	}

	public static bool NeedsCtrlOrAlt(uint mod, uint vk)
	{
		if (vk != 0)
		{
			return !HasCtrlOrAlt(mod);
		}
		return false;
	}

	public static bool FirstOfTwoPaths(long nowMs, long lastFireMs)
	{
		return nowMs > lastFireMs + 300;
	}

	public static int Since(uint fromMs, uint toMs)
	{
		return (int)(toMs - fromMs);
	}

	public static bool IsTwin(uint keyMs, uint? lastKeyMs)
	{
		if (lastKeyMs.HasValue)
		{
			return Math.Abs((long)Since(lastKeyMs.GetValueOrDefault(), keyMs)) <= 500;
		}
		return false;
	}

	public static bool FreshPress(ref bool held, ref uint lastDownMs, uint keyMs)
	{
		int num2;
		if (held)
		{
			int num = Since(lastDownMs, keyMs);
			num2 = ((num >= 0 && num < 1100) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		held = true;
		lastDownMs = keyMs;
		return num2 == 0;
	}

	public static bool StopTooSoon(uint stopKeyMs, uint? startKeyMs)
	{
		if (startKeyMs.HasValue)
		{
			int num = Since(startKeyMs.GetValueOrDefault(), stopKeyMs);
			if (num >= 0)
			{
				return num < 2000;
			}
			return false;
		}
		return false;
	}

	public static (uint Mod, uint Vk) Effective(string slot, bool onyxUnlocked, uint mod, uint vk)
	{
		if (onyxUnlocked || !RequiresOnyx(slot))
		{
			return (Mod: mod, Vk: vk);
		}
		return (Mod: 0u, Vk: 0u);
	}

	public static bool RequiresOnyx(string slot)
	{
		return slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA();
	}

	public static string Text(uint mod, uint vk)
	{
		if (vk == 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwa();
		}
		List<string> list = new List<string>();
		if ((mod & 2u) != 0)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwB());
		}
		if ((mod & (true ? 1u : 0u)) != 0)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwb());
		}
		if ((mod & 4u) != 0)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwC());
		}
		if ((mod & 8u) != 0)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwc());
		}
		Keys keys = (Keys)vk;
		list.Add(keys.ToString());
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dep(), list);
	}

	public static string? ForeignOwner(uint mod, uint vk)
	{
		if (vk == 0)
		{
			return null;
		}
		(uint, uint, string)[] foreign = Foreign;
		for (int i = 0; i < foreign.Length; i++)
		{
			(uint, uint, string) tuple = foreign[i];
			if (tuple.Item1 == mod && tuple.Item2 == vk)
			{
				return tuple.Item3;
			}
		}
		return null;
	}

	public static (Dictionary<string, Binding> Result, List<Repair> Repairs) Resolve(IReadOnlyDictionary<string, Binding> current)
	{
		Dictionary<string, Binding> dictionary = new Dictionary<string, Binding>(current.Count);
		foreach (KeyValuePair<string, Binding> item in current)
		{
			dictionary[item.Key] = item.Value;
		}
		List<Repair> list = new List<Repair>();
		HashSet<(uint, uint)> hashSet = new HashSet<(uint, uint)>();
		string[] priority = Priority;
		foreach (string text in priority)
		{
			if (dictionary.TryGetValue(text, out var value) && value.Vk != 0 && !hashSet.Add((value.Mod, value.Vk)))
			{
				var (num, num2) = Default(text);
				Binding binding2 = (dictionary[text] = ((num2 != 0 && !hashSet.Contains((num, num2))) ? new Binding(num, num2) : new Binding(0u, 0u)));
				Binding to = binding2;
				if (to.Vk != 0)
				{
					hashSet.Add((to.Mod, to.Vk));
				}
				list.Add(new Repair(text, value, to));
			}
		}
		return (Result: dictionary, Repairs: list);
	}
}
