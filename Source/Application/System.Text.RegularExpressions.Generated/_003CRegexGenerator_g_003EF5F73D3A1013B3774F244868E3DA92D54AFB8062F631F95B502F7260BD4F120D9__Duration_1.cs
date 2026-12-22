using System.CodeDom.Compiler;
using System.Collections;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace System.Text.RegularExpressions.Generated;

[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.26413")]
[SkipLocalsInit]
internal sealed class _003CRegexGenerator_g_003EF5F73D3A1013B3774F244868E3DA92D54AFB8062F631F95B502F7260BD4F120D9__Duration_1 : Regex
{
	private sealed class RunnerFactory : RegexRunnerFactory
	{
		private sealed class Runner : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> inputSpan)
			{
				while (TryFindNextPossibleStartingPosition(inputSpan) && !TryMatchAtCurrentPosition(inputSpan) && runtextpos != inputSpan.Length)
				{
					runtextpos++;
					if (_003CRegexGenerator_g_003EF5F73D3A1013B3774F244868E3DA92D54AFB8062F631F95B502F7260BD4F120D9__Utilities.s_hasTimeout)
					{
						CheckTimeout();
					}
				}
			}

			private bool TryFindNextPossibleStartingPosition(ReadOnlySpan<char> inputSpan)
			{
				int num = runtextpos;
				if (num <= inputSpan.Length - 15)
				{
					int num2 = inputSpan.Slice(num).IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfp());
					if (num2 >= 0)
					{
						runtextpos = num + num2;
						return true;
					}
				}
				runtextpos = inputSpan.Length;
				return false;
			}

			private bool TryMatchAtCurrentPosition(ReadOnlySpan<char> inputSpan)
			{
				int num = runtextpos;
				int start = num;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				int num8 = 0;
				int pos = 0;
				int num9 = 0;
				ReadOnlySpan<char> span = inputSpan.Slice(num);
				if (!span.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfp()))
				{
					UncaptureUntil(0);
					return false;
				}
				num += 9;
				span = inputSpan.Slice(num);
				int i;
				for (i = 0; (uint)i < (uint)span.Length && char.IsWhiteSpace(span[i]); i++)
				{
				}
				if (i == 0)
				{
					UncaptureUntil(0);
					return false;
				}
				span = span.Slice(i);
				num += i;
				num2 = num;
				int j;
				for (j = 0; (uint)j < (uint)span.Length && char.IsDigit(span[j]); j++)
				{
				}
				if (j == 0)
				{
					UncaptureUntil(0);
					return false;
				}
				span = span.Slice(j);
				num += j;
				Capture(1, num2, num);
				if (span.IsEmpty || span[0] != ':')
				{
					UncaptureUntil(0);
					return false;
				}
				num++;
				span = inputSpan.Slice(num);
				num3 = num;
				int k;
				for (k = 0; (uint)k < (uint)span.Length && char.IsDigit(span[k]); k++)
				{
				}
				if (k == 0)
				{
					UncaptureUntil(0);
					return false;
				}
				span = span.Slice(k);
				num += k;
				Capture(2, num3, num);
				if (span.IsEmpty || span[0] != ':')
				{
					UncaptureUntil(0);
					return false;
				}
				num++;
				span = inputSpan.Slice(num);
				num4 = num;
				num6 = num;
				int l;
				for (l = 0; (uint)l < (uint)span.Length && char.IsDigit(span[l]); l++)
				{
				}
				if (l == 0)
				{
					UncaptureUntil(0);
					return false;
				}
				span = span.Slice(l);
				num += l;
				num7 = num;
				num6++;
				while (true)
				{
					num5 = Crawlpos();
					num9 = pos;
					num8 = 0;
					while (true)
					{
						_003CRegexGenerator_g_003EF5F73D3A1013B3774F244868E3DA92D54AFB8062F631F95B502F7260BD4F120D9__Utilities.StackPush(ref runstack, ref pos, Crawlpos(), num);
						num8++;
						if (!span.IsEmpty && span[0] == '.')
						{
							num++;
							span = inputSpan.Slice(num);
							int m;
							for (m = 0; (uint)m < (uint)span.Length && char.IsDigit(span[m]); m++)
							{
							}
							if (m != 0)
							{
								span = span.Slice(m);
								num += m;
								if (num8 == 0)
								{
									continue;
								}
								goto IL_02ab;
							}
						}
						if (--num8 < 0)
						{
							break;
						}
						num = runstack[--pos];
						UncaptureUntil(runstack[--pos]);
						span = inputSpan.Slice(num);
						goto IL_02ab;
						IL_02ab:
						pos = num9;
						Capture(3, num4, num);
						runtextpos = num;
						Capture(0, start, num);
						return true;
					}
					UncaptureUntil(num5);
					if (_003CRegexGenerator_g_003EF5F73D3A1013B3774F244868E3DA92D54AFB8062F631F95B502F7260BD4F120D9__Utilities.s_hasTimeout)
					{
						CheckTimeout();
					}
					if (num6 >= num7)
					{
						break;
					}
					num = --num7;
					span = inputSpan.Slice(num);
				}
				UncaptureUntil(0);
				return false;
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				void UncaptureUntil(int capturePosition)
				{
					while (Crawlpos() > capturePosition)
					{
						Uncapture();
					}
				}
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new Runner();
		}
	}

	internal static readonly _003CRegexGenerator_g_003EF5F73D3A1013B3774F244868E3DA92D54AFB8062F631F95B502F7260BD4F120D9__Duration_1 Instance = new _003CRegexGenerator_g_003EF5F73D3A1013B3774F244868E3DA92D54AFB8062F631F95B502F7260BD4F120D9__Duration_1();

	private _003CRegexGenerator_g_003EF5F73D3A1013B3774F244868E3DA92D54AFB8062F631F95B502F7260BD4F120D9__Duration_1()
	{
		pattern = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bU();
		roptions = RegexOptions.CultureInvariant;
		Regex.ValidateMatchTimeout(_003CRegexGenerator_g_003EF5F73D3A1013B3774F244868E3DA92D54AFB8062F631F95B502F7260BD4F120D9__Utilities.s_defaultTimeout);
		internalMatchTimeout = _003CRegexGenerator_g_003EF5F73D3A1013B3774F244868E3DA92D54AFB8062F631F95B502F7260BD4F120D9__Utilities.s_defaultTimeout;
		factory = new RunnerFactory();
		base.CapNames = new Hashtable
		{
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(),
				0
			},
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bT(),
				1
			},
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bu(),
				2
			},
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV(),
				3
			}
		};
		capslist = new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bT(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bu(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV()
		};
		capsize = 4;
	}
}
