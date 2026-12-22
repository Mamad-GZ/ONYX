using System;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class StableForegroundGame
{
	internal readonly record struct Candidate(string Exe, string Game, int Pid, string Reason)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsW());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNa());
			builder.Append((object?)Exe);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNB());
			builder.Append((object?)Game);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FH());
			builder.Append(Pid.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAx());
			builder.Append((object?)Reason);
			return true;
		}
	}

	private Candidate? _pending;

	private int _ticks;

	public void Reset()
	{
		_pending = null;
		_ticks = 0;
	}

	public Candidate? Observe(Candidate? candidate, string? currentGame)
	{
		Candidate valueOrDefault;
		if (candidate.HasValue)
		{
			valueOrDefault = candidate.GetValueOrDefault();
			if (valueOrDefault.Pid > 0 && !string.IsNullOrWhiteSpace(valueOrDefault.Exe) && !string.IsNullOrWhiteSpace(valueOrDefault.Game))
			{
				Candidate? pending = _pending;
				if (pending.HasValue)
				{
					Candidate valueOrDefault2 = pending.GetValueOrDefault();
					if (valueOrDefault2.Pid == valueOrDefault.Pid && string.Equals(valueOrDefault2.Exe, valueOrDefault.Exe, StringComparison.OrdinalIgnoreCase) && string.Equals(valueOrDefault2.Game, valueOrDefault.Game, StringComparison.Ordinal))
					{
						_ticks = Math.Min(2, _ticks + 1);
						goto IL_00cf;
					}
				}
				_pending = valueOrDefault;
				_ticks = 1;
				goto IL_00cf;
			}
		}
		Reset();
		return null;
		IL_00cf:
		if (!string.Equals(valueOrDefault.Game, currentGame, StringComparison.Ordinal) && _ticks < 2)
		{
			return null;
		}
		return valueOrDefault;
	}
}
