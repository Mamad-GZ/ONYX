using System.CodeDom.Compiler;
using System.Collections;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace System.Text.RegularExpressions.Generated;

[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.26413")]
[SkipLocalsInit]
internal sealed class _003CRegexGenerator_g_003EF5F73D3A1013B3774F244868E3DA92D54AFB8062F631F95B502F7260BD4F120D9__Dimensions_0 : Regex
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
				if (num <= inputSpan.Length - 5)
				{
					ReadOnlySpan<char> readOnlySpan = inputSpan.Slice(num);
					int num2;
					for (num2 = 0; num2 < readOnlySpan.Length - 4; num2++)
					{
						int num3 = readOnlySpan.Slice(num2).IndexOfAnyDigit();
						if (num3 < 0)
						{
							break;
						}
						num2 += num3;
						if ((uint)(num2 + 1) >= (uint)readOnlySpan.Length)
						{
							break;
						}
						if (char.IsDigit(readOnlySpan[num2 + 1]))
						{
							runtextpos = num + num2;
							return true;
						}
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
				ReadOnlySpan<char> readOnlySpan = inputSpan.Slice(num);
				num2 = num;
				int i;
				for (i = 0; i < 5 && (uint)i < (uint)readOnlySpan.Length && char.IsDigit(readOnlySpan[i]); i++)
				{
				}
				if (i < 2)
				{
					UncaptureUntil(0);
					return false;
				}
				readOnlySpan = readOnlySpan.Slice(i);
				num += i;
				Capture(1, num2, num);
				if (readOnlySpan.IsEmpty || readOnlySpan[0] != 'x')
				{
					UncaptureUntil(0);
					return false;
				}
				num++;
				readOnlySpan = inputSpan.Slice(num);
				num3 = num;
				int j;
				for (j = 0; j < 5 && (uint)j < (uint)readOnlySpan.Length && char.IsDigit(readOnlySpan[j]); j++)
				{
				}
				if (j < 2)
				{
					UncaptureUntil(0);
					return false;
				}
				readOnlySpan = readOnlySpan.Slice(j);
				num += j;
				Capture(2, num3, num);
				runtextpos = num;
				Capture(0, start, num);
				return true;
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

	internal static readonly _003CRegexGenerator_g_003EF5F73D3A1013B3774F244868E3DA92D54AFB8062F631F95B502F7260BD4F120D9__Dimensions_0 Instance = new _003CRegexGenerator_g_003EF5F73D3A1013B3774F244868E3DA92D54AFB8062F631F95B502F7260BD4F120D9__Dimensions_0();

	private _003CRegexGenerator_g_003EF5F73D3A1013B3774F244868E3DA92D54AFB8062F631F95B502F7260BD4F120D9__Dimensions_0()
	{
		pattern = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bS();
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
				2
			},
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bt(),
				1
			}
		};
		capslist = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bt(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bT()
		};
		capsize = 3;
	}
}
