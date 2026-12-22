using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms.Theme;

internal static class GcFonts
{
	private readonly record struct FontSpec(FontFamily Family, FontStyle Style)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYQ());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejb());
			builder.Append(Family);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iF());
			builder.Append(Style.ToString());
			return true;
		}
	}

	private readonly record struct LoadedFace(FontFamily Family, bool IsRibbiBold)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYq());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejb());
			builder.Append(Family);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYR());
			builder.Append(IsRibbiBold.ToString());
			return true;
		}
	}

	private static readonly object _gate = new object();

	private static bool _initialized;

	private static readonly List<PrivateFontCollection> _collections = new List<PrivateFontCollection>();

	private static readonly List<nint> _memoryFontHandles = new List<nint>();

	private static readonly List<LoadedFace> _faces = new List<LoadedFace>();

	private static readonly Dictionary<GcWeight, FontSpec> _persian = new Dictionary<GcWeight, FontSpec>();

	private static readonly Dictionary<GcWeight, FontSpec> _latin = new Dictionary<GcWeight, FontSpec>();

	private const string PersianFallback = "Segoe UI";

	private const string LatinFallback = "Segoe UI";

	private const uint FR_PRIVATE = 16u;

	private static readonly string[] WeightWords = new string[8]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePj(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePG(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePg(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePH(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePJ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePI(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePh(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePi()
	};

	public static bool PersianEmbedded { get; private set; }

	public static bool LatinEmbedded { get; private set; }

	public static Font WindowTitle => Persian(21f, GcWeight.Bold);

	public static Font SectionTitle => Persian(15f, GcWeight.Bold);

	public static Font CardTitle => Persian(12f, GcWeight.Medium);

	public static Font Body => Persian(11f);

	public static Font Caption => Persian(10f);

	public static Font FieldLabel => Persian(10f, GcWeight.Bold);

	public static Font DataValue => Latin(14f, GcWeight.DemiBold);

	public static Font DataValueLarge => Latin(18f, GcWeight.DemiBold);

	public static Font CapsLabel => Latin(9f, GcWeight.Bold);

	public static Font TitleBarText => Latin(10f, GcWeight.Medium);

	public static Font Persian(float pointSize, GcWeight weight = GcWeight.Regular)
	{
		if (!UiLang.IsEn)
		{
			return Make(_persian, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyf(), pointSize, weight);
		}
		return Latin(pointSize, weight);
	}

	public static Font Latin(float pointSize, GcWeight weight = GcWeight.Regular)
	{
		return Make(_latin, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyf(), pointSize, weight);
	}

	private static Font Make(Dictionary<GcWeight, FontSpec> map, string fallback, float pointSize, GcWeight weight)
	{
		EnsureInitialized();
		if (TryResolve(map, weight, out var spec))
		{
			return new Font(spec.Family, pointSize, spec.Style, GraphicsUnit.Point);
		}
		FontStyle style = (((uint)(weight - 4) <= 2u) ? FontStyle.Bold : FontStyle.Regular);
		return new Font(fallback, pointSize, style, GraphicsUnit.Point);
	}

	private static bool TryResolve(Dictionary<GcWeight, FontSpec> map, GcWeight want, out FontSpec spec)
	{
		if (map.TryGetValue(want, out spec))
		{
			return true;
		}
		List<GcWeight> list = new List<GcWeight>();
		for (int i = (int)(want + 1); i <= 6; i++)
		{
			list.Add((GcWeight)i);
		}
		for (int num = (int)(want - 1); num >= 0; num--)
		{
			list.Add((GcWeight)num);
		}
		foreach (GcWeight item in list)
		{
			if (map.TryGetValue(item, out spec))
			{
				return true;
			}
		}
		spec = default(FontSpec);
		return false;
	}

	[DllImport("gdi32.dll")]
	private static extern nint AddFontMemResourceEx(nint pbFont, uint cbFont, nint pdv, ref uint pcFonts);

	[DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
	private static extern int AddFontResourceEx(string lpszFilename, uint fl, nint pdv);

	public static void EnsureInitialized()
	{
		if (_initialized)
		{
			return;
		}
		lock (_gate)
		{
			if (_initialized)
			{
				return;
			}
			try
			{
				LoadFromDisk();
				LoadFromEmbeddedResources();
				MapFamilies();
			}
			catch
			{
			}
			finally
			{
				_initialized = true;
			}
		}
	}

	private static void LoadFromDisk()
	{
		foreach (string item in CandidateFontDirs())
		{
			if (!Directory.Exists(item))
			{
				continue;
			}
			foreach (string item2 in Directory.EnumerateFiles(item).OrderBy<string, string>((string f) => f, StringComparer.OrdinalIgnoreCase))
			{
				string extension = Path.GetExtension(item2);
				if (extension.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsD(), StringComparison.OrdinalIgnoreCase) || extension.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePf(), StringComparison.OrdinalIgnoreCase))
				{
					try
					{
						byte[] fontFile = File.ReadAllBytes(item2);
						PrivateFontCollection privateFontCollection = new PrivateFontCollection();
						privateFontCollection.AddFontFile(item2);
						Adopt(privateFontCollection, fontFile);
						AddFontResourceEx(item2, 16u, IntPtr.Zero);
					}
					catch
					{
					}
				}
			}
		}
	}

	private static IEnumerable<string> CandidateFontDirs()
	{
		string[] obj = new string[3]
		{
			AppContext.BaseDirectory,
			Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location),
			Environment.CurrentDirectory
		};
		HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string[] array = obj;
		string?[] array2 = array;
		foreach (string text in array2)
		{
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyq());
				if (seen.Add(text2))
				{
					yield return text2;
				}
			}
		}
	}

	private static void LoadFromEmbeddedResources()
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string[] manifestResourceNames = executingAssembly.GetManifestResourceNames();
		foreach (string text in manifestResourceNames)
		{
			if (!text.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsD(), StringComparison.OrdinalIgnoreCase) && !text.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePf(), StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			try
			{
				using Stream stream = executingAssembly.GetManifestResourceStream(text);
				if (stream == null)
				{
					continue;
				}
				byte[] array = new byte[stream.Length];
				int num;
				for (int j = 0; j < array.Length; j += num)
				{
					num = stream.Read(array, j, array.Length - j);
					if (num <= 0)
					{
						break;
					}
				}
				nint num2 = Marshal.AllocCoTaskMem(array.Length);
				Marshal.Copy(array, 0, num2, array.Length);
				_memoryFontHandles.Add(num2);
				PrivateFontCollection privateFontCollection = new PrivateFontCollection();
				privateFontCollection.AddMemoryFont(num2, array.Length);
				Adopt(privateFontCollection, array);
				uint pcFonts = 0u;
				AddFontMemResourceEx(num2, (uint)array.Length, IntPtr.Zero, ref pcFonts);
			}
			catch
			{
			}
		}
	}

	private static void Adopt(PrivateFontCollection pfc, byte[] fontFile)
	{
		_collections.Add(pfc);
		bool isRibbiBold = IsRibbiBold(fontFile);
		FontFamily[] families = pfc.Families;
		foreach (FontFamily family in families)
		{
			_faces.Add(new LoadedFace(family, isRibbiBold));
		}
	}

	private static bool IsRibbiBold(byte[] f)
	{
		if (f.Length < 12)
		{
			return false;
		}
		int num = (f[4] << 8) | f[5];
		for (int i = 0; i < num; i++)
		{
			int num2 = 12 + 16 * i;
			if (num2 + 16 > f.Length)
			{
				break;
			}
			if (f[num2] == 104 && f[num2 + 1] == 101 && f[num2 + 2] == 97 && f[num2 + 3] == 100)
			{
				int num3 = (f[num2 + 8] << 24) | (f[num2 + 9] << 16) | (f[num2 + 10] << 8) | f[num2 + 11];
				if (num3 >= 0 && num3 + 46 <= f.Length)
				{
					return (f[num3 + 45] & 1) != 0;
				}
				return false;
			}
		}
		return false;
	}

	private static void MapFamilies()
	{
		MapBrand(_persian, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsM(), (GcWeight.Light, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePG()), (GcWeight.Regular, null), (GcWeight.Medium, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePg()), (GcWeight.DemiBold, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePJ()), (GcWeight.Bold, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePh()), (GcWeight.ExtraBold, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePI()), (GcWeight.Black, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePi()));
		PersianEmbedded = _persian.Count > 0;
		MapBrand(_latin, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsb(), (GcWeight.Light, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePG()), (GcWeight.Regular, null), (GcWeight.Medium, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePg()), (GcWeight.DemiBold, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePJ()), (GcWeight.Bold, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePh()), (GcWeight.ExtraBold, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePI()), (GcWeight.Black, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePi()));
		LatinEmbedded = _latin.Count > 0;
	}

	private static void MapBrand(Dictionary<GcWeight, FontSpec> target, string brandPrefix, params (GcWeight weight, string? suffix)[] weights)
	{
		for (int i = 0; i < weights.Length; i++)
		{
			var (gcWeight, suffix) = weights[i];
			if (suffix == null)
			{
				FontFamily fontFamily = BaseFace(bold: false);
				if (fontFamily != null && fontFamily.IsStyleAvailable(FontStyle.Regular))
				{
					target[gcWeight] = new FontSpec(fontFamily, FontStyle.Regular);
				}
				continue;
			}
			FontFamily family = _faces.FirstOrDefault((LoadedFace x) => StartsWithBrand(x.Family) && string.Equals(TrailingWeightWord(x.Family.Name), suffix, StringComparison.OrdinalIgnoreCase)).Family;
			if (family != null && family.IsStyleAvailable(FontStyle.Regular))
			{
				target[gcWeight] = new FontSpec(family, FontStyle.Regular);
			}
			else if (gcWeight == GcWeight.Bold)
			{
				FontFamily fontFamily2 = BaseFace(bold: true);
				if (fontFamily2 != null && fontFamily2.IsStyleAvailable(FontStyle.Bold))
				{
					target[gcWeight] = new FontSpec(fontFamily2, FontStyle.Bold);
				}
			}
		}
		FontFamily? BaseFace(bool bold)
		{
			return _faces.FirstOrDefault((LoadedFace x) => StartsWithBrand(x.Family) && TrailingWeightWord(x.Family.Name) == null && x.IsRibbiBold == bold).Family;
		}
		bool StartsWithBrand(FontFamily f)
		{
			return f.Name.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).StartsWith(brandPrefix, StringComparison.OrdinalIgnoreCase);
		}
	}

	private static string? TrailingWeightWord(string family)
	{
		string compact = family.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		return (from w in WeightWords
			where compact.EndsWith(w, StringComparison.OrdinalIgnoreCase)
			orderby w.Length descending
			select w).FirstOrDefault();
	}
}
