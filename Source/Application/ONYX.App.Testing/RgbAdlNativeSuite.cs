using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using ONYX.App.Services.Lighting;
using ONYX.Rgb;
using ONYX.Rgb.Testing;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

public sealed class RgbAdlNativeSuite : IRgbSelftestSuite
{
	private static readonly string[] ExpectedExports = new string[6]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcA(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fca(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcB(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWm(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWi(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fcb()
	};

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCR();

	public int Order => 22;

	public RgbHostKind Host => RgbHostKind.App;

	public void Run(RgbTest t)
	{
		int constructed = RgbHardwareGuard.Constructed;
		int blockedAttempts = RgbHardwareGuard.BlockedAttempts;
		Type typeFromHandle = typeof(AdlNativeApi);
		List<Type> list = new List<Type>();
		Collect(typeFromHandle, list);
		List<MethodInfo> source = list.SelectMany((Type x) => x.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)).ToList();
		List<(MethodInfo M, DllImportAttribute A)> list2 = (from m in source
			where (m.Attributes & MethodAttributes.PinvokeImpl) != 0
			select (M: m, A: m.GetCustomAttribute<DllImportAttribute>())).ToList();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCr(), list2.Count == ExpectedExports.Length && list2.All<(MethodInfo M, DllImportAttribute A)>(((MethodInfo M, DllImportAttribute A) p) => p.A != null), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jd() + list2.Count);
		List<string> list3 = (from p in list2
			where p.A != null
			select p.A.EntryPoint ?? p.M.Name).ToList();
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCS(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), ExpectedExports.OrderBy<string, string>((string s) => s, StringComparer.Ordinal)), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list3.OrderBy<string, string>((string s) => s, StringComparer.Ordinal)));
		List<MethodInfo> list4 = (from p in list2
			where p.A?.EntryPoint == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWi()
			select p.M).ToList();
		ParameterInfo[] array = ((list4.Count == 1) ? list4[0].GetParameters() : Array.Empty<ParameterInfo>());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCs(), list4.Count == 1 && list4[0].ReturnType == typeof(int) && array.Length == 4 && typeof(MulticastDelegate).IsAssignableFrom(array[0].ParameterType) && array[1].ParameterType == typeof(int) && array[2].IsOut && array[2].ParameterType == typeof(nint).MakeByRefType() && array[3].ParameterType == typeof(int), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCT() + list4.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCt() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array.Select((ParameterInfo p) => p.ParameterType.Name)));
		List<MethodInfo> list5 = source.Where((MethodInfo m) => m.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghW() || m.GetCustomAttribute<DllImportAttribute>()?.EntryPoint == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghW()).ToList();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCU(), list5.Count == 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list5.Select((MethodInfo m) => m.Name)));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCu(), list3.All((string e) => e.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ghw(), StringComparison.Ordinal)), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list3));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCV(), ok: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		List<string> list6 = (from p in list2.Where<(MethodInfo M, DllImportAttribute A)>(delegate((MethodInfo M, DllImportAttribute A) p)
			{
				DefaultDllImportSearchPathsAttribute customAttribute = p.M.GetCustomAttribute<DefaultDllImportSearchPathsAttribute>();
				return customAttribute == null || customAttribute.Paths != DllImportSearchPath.System32;
			})
			select p.M.Name).ToList();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCv(), list6.Count == 0 && list2.Count > 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list6));
		string lib = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCW();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCw(), lib.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCX(), StringComparison.OrdinalIgnoreCase) && lib.IndexOfAny(new char[3] { '\\', '/', ':' }) < 0 && list2.All<(MethodInfo M, DllImportAttribute A)>(((MethodInfo M, DllImportAttribute A) p) => p.A?.Value == lib), lib);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCx(), list2.All<(MethodInfo M, DllImportAttribute A)>(delegate((MethodInfo M, DllImportAttribute A) p)
		{
			DllImportAttribute item = p.A;
			return item != null && item.CallingConvention == CallingConvention.Cdecl && item.ExactSpelling;
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		ParameterInfo[] array2 = (from p in list2
			where p.A?.EntryPoint == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWm()
			select p.M.GetParameters()).FirstOrDefault();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCY(), array2 != null && array2.Length == 3 && array2[2].ParameterType == typeof(AdlI2cRecord).MakeByRefType() && !array2[2].IsOut && Marshal.SizeOf<AdlI2cRecord>() == 40, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCy(), typeof(IAdlApi).IsAssignableFrom(typeFromHandle) && typeof(IDisposable).IsAssignableFrom(typeFromHandle), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCZ(), typeFromHandle.GetFields(BindingFlags.Static | BindingFlags.NonPublic).Any((FieldInfo f) => f.IsInitOnly && typeof(MulticastDelegate).IsAssignableFrom(f.FieldType)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCz(), RgbHardwareGuard.Constructed == constructed && RgbHardwareGuard.BlockedAttempts == blockedAttempts && constructed == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Collect(Type t, List<Type> into)
	{
		into.Add(t);
		Type[] nestedTypes = t.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic);
		for (int i = 0; i < nestedTypes.Length; i++)
		{
			Collect(nestedTypes[i], into);
		}
	}
}
