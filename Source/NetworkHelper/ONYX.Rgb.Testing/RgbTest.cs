using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ONYX.Rgb.Testing;

public sealed class RgbTest
{
	private readonly TextWriter _out;

	private readonly HashSet<string> _rows = new HashSet<string>(StringComparer.Ordinal);

	public string Suite { get; }

	public int Failures { get; private set; }

	public int Passes { get; private set; }

	public RgbTest(string suite, TextWriter output)
	{
		Suite = suite;
		_out = output;
	}

	public void Check(string row, bool ok, string detail = "")
	{
		if (!_rows.Add(row))
		{
			Failures++;
			_out.WriteLine("FAIL " + Suite + "/" + row + ": duplicate row name");
		}
		else if (ok)
		{
			Passes++;
			_out.WriteLine("PASS " + Suite + "/" + row);
		}
		else
		{
			Failures++;
			_out.WriteLine("FAIL " + Suite + "/" + row + ": " + ((detail.Length > 0) ? detail : "failed"));
		}
	}

	public void Eq<T>(string row, T expected, T actual)
	{
		bool ok = EqualityComparer<T>.Default.Equals(expected, actual);
		string[] array = new string[5] { "expected <", null, null, null, null };
		T val = expected;
		array[1] = val?.ToString();
		array[2] = "> got <";
		val = actual;
		array[3] = val?.ToString();
		array[4] = ">";
		Check(row, ok, string.Concat(array));
	}

	public void Hex(string row, string expectedHex, ReadOnlySpan<byte> actual)
	{
		string text = Normalize(expectedHex);
		string text2 = ToHex(actual);
		if (text == text2)
		{
			Check(row, ok: true);
			return;
		}
		string[] array = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = text2.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		int i;
		for (i = 0; i < array.Length && i < array2.Length && array[i] == array2[i]; i++)
		{
		}
		Check(row, ok: false, "first diff at byte " + i + " expected [" + text + "] got [" + text2 + "]");
	}

	public void Throws<TEx>(string row, Action a) where TEx : Exception
	{
		try
		{
			a();
			Check(row, ok: false, "no exception, expected " + typeof(TEx).Name);
		}
		catch (TEx)
		{
			Check(row, ok: true);
		}
		catch (Exception ex)
		{
			Check(row, ok: false, "threw " + ex.GetType().Name + ", expected " + typeof(TEx).Name);
		}
	}

	public static string ToHex(ReadOnlySpan<byte> b)
	{
		StringBuilder stringBuilder = new StringBuilder(b.Length * 3);
		for (int i = 0; i < b.Length; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append(b[i].ToString("X2"));
		}
		return stringBuilder.ToString();
	}

	private static string Normalize(string s)
	{
		return string.Join(" ", s.Split(new char[4] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)).ToUpperInvariant();
	}
}
