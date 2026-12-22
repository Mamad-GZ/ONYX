using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
			_out.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qs() + Suite + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + row + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QT());
		}
		else if (ok)
		{
			Passes++;
			_out.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qt() + Suite + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + row);
		}
		else
		{
			Failures++;
			_out.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qs() + Suite + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + row + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ((detail.Length > 0) ? detail : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA()));
		}
	}

	public void Eq<T>(string row, T expected, T actual)
	{
		bool ok = EqualityComparer<T>.Default.Equals(expected, actual);
		string[] array = new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QU(),
			null,
			null,
			null,
			null
		};
		T val = expected;
		ref T reference = ref val;
		T val2 = default(T);
		object obj;
		if (val2 == null)
		{
			val2 = reference;
			reference = ref val2;
			if (val2 == null)
			{
				obj = null;
				goto IL_0051;
			}
		}
		obj = reference.ToString();
		goto IL_0051;
		IL_0051:
		array[1] = (string)obj;
		array[2] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qu();
		val = actual;
		ref T reference2 = ref val;
		val2 = default(T);
		object obj2;
		if (val2 == null)
		{
			val2 = reference2;
			reference2 = ref val2;
			if (val2 == null)
			{
				obj2 = null;
				goto IL_008f;
			}
		}
		obj2 = reference2.ToString();
		goto IL_008f;
		IL_008f:
		array[3] = (string)obj2;
		array[4] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QV();
		Check(row, ok, string.Concat(array));
	}

	public void Hex(string row, string expectedHex, ReadOnlySpan<byte> actual)
	{
		string text = Normalize(expectedHex);
		string text2 = ToHex(actual);
		if (text == text2)
		{
			Check(row, ok: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			return;
		}
		string[] array = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = text2.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		int i;
		for (i = 0; i < array.Length && i < array2.Length && array[i] == array2[i]; i++)
		{
		}
		Check(row, ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qv() + i + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QW() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qw() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
	}

	public void Throws<TEx>(string row, Action a) where TEx : Exception
	{
		try
		{
			a();
			Check(row, ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QX() + typeof(TEx).Name);
		}
		catch (TEx)
		{
			Check(row, ok: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		catch (Exception ex)
		{
			Check(row, ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qx() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QY() + typeof(TEx).Name);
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
			stringBuilder.Append(b[i].ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()));
		}
		return stringBuilder.ToString();
	}

	private static string Normalize(string s)
	{
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), s.Split(new char[4] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)).ToUpperInvariant();
	}
}
