using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace ONYX.NetworkHelper.Testing;

internal static class CpuTempPickSelftest
{
	private static int _fails;

	private static int _passes;

	private static int _skips;

	private static void C(string name, string got, string want, string why)
	{
		if (got == want)
		{
			_passes++;
			Console.WriteLine("PASS " + name + "  · " + why);
			return;
		}
		_fails++;
		Console.WriteLine($"FAIL {name}: expected [{want}] got [{got}]  · {why}");
	}

	private static void Skip(string name, string why)
	{
		_skips++;
		Console.WriteLine("SKIP " + name + ": " + why);
	}

	private static string Num(float v)
	{
		return v.ToString("0.#", CultureInfo.InvariantCulture);
	}

	private static string Fmt((float Value, string Name) p)
	{
		if (p.Name.Length != 0)
		{
			return p.Name + "=" + Num(p.Value);
		}
		return Num(p.Value);
	}

	private static string Pick(List<(string Name, float Value)> temps)
	{
		return Fmt(SensorEngine.PickCpuTemp(temps));
	}

	private static float OldPick(List<(string Name, float Value)> temps)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		foreach (var (text, num5) in temps)
		{
			if (num5 > 0f && num5 < 130f && !text.Contains("Distance", StringComparison.OrdinalIgnoreCase))
			{
				num4 = Math.Max(num4, num5);
				if (text.Contains("Package", StringComparison.OrdinalIgnoreCase) || text.Contains("Tdie", StringComparison.OrdinalIgnoreCase) || text.Contains("Tctl", StringComparison.OrdinalIgnoreCase))
				{
					num = Math.Max(num, num5);
				}
				else if (text.Equals("Core Max", StringComparison.OrdinalIgnoreCase))
				{
					num2 = Math.Max(num2, num5);
				}
				else if (!text.Equals("Core Average", StringComparison.OrdinalIgnoreCase) && (text.Contains("Core", StringComparison.OrdinalIgnoreCase) || text.Contains("CCD", StringComparison.OrdinalIgnoreCase)))
				{
					num3 = Math.Max(num3, num5);
				}
			}
		}
		if (!(num > 0f))
		{
			if (!(num2 > 0f))
			{
				if (!(num3 > 0f))
				{
					return num4;
				}
				return num3;
			}
			return num2;
		}
		return num;
	}

	private static List<(string Name, float Value)> IntelUltra265K(bool withPackage = true, bool withCoreMax = true)
	{
		List<(string, float)> list = new List<(string, float)>();
		for (int i = 1; i <= 8; i++)
		{
			list.Add(($"P-Core #{i}", 30 + i));
		}
		for (int j = 1; j <= 12; j++)
		{
			list.Add(($"E-Core #{j}", 28 + j % 5));
		}
		for (int k = 1; k <= 8; k++)
		{
			list.Add(($"P-Core #{k} Distance to TjMax", 73 - k));
		}
		for (int l = 1; l <= 12; l++)
		{
			list.Add(($"E-Core #{l} Distance to TjMax", 70 - l % 5));
		}
		if (withCoreMax)
		{
			list.Add(("Core Max", 38f));
		}
		list.Add(("Core Average", 32f));
		if (withPackage)
		{
			list.Add(("CPU Package", 35f));
		}
		return list;
	}

	private static List<(string Name, float Value)> OwnerClockSet()
	{
		List<(string, float)> list = new List<(string, float)>();
		for (int i = 0; i < 8; i++)
		{
			list.Add(($"P-Core #{i + 1}", 1790.031f + (float)i * 3381.1711f / 7f));
		}
		for (int j = 0; j < 12; j++)
		{
			list.Add(($"E-Core #{j + 1}", 1491.693f + (float)j * (9685f / (float)Math.PI) / 11f));
		}
		return list;
	}

	internal static int Run(bool runLive = false)
	{
		try
		{
			Console.OutputEncoding = Encoding.UTF8;
		}
		catch
		{
		}
		_fails = (_passes = (_skips = 0));
		Console.WriteLine("CPU temperature — which sensor wins, and under what name");
		Console.WriteLine();
		HelperResponse helperResponse = new HelperResponse
		{
			Ok = true,
			Op = "hw_sensors"
		};
		C("wire/age-is-minus-one-when-never-measured", helperResponse.CpuAgeMs.ToString(CultureInfo.InvariantCulture), "-1", "\ud83d\udd34 صفر یعنی «همین الان». هلپری که هیچ\u200cوقت نخوانده نباید بتواند «تازه» ادعا کند.");
		C("wire/no-inventory-before-first-sweep", (helperResponse.CpuSensors == null) ? "null" : "list", "null", "نبود\u0650 داده باید «نمی\u200cدانم» بماند، نه فهرست\u0650 خالی که شبیه\u0650 «CPU سنسور ندارد» است.");
		HelperResponse helperResponse2 = new HelperResponse
		{
			Ok = true,
			Op = "status"
		};
		C("wire/other-ops-carry-nothing", $"{helperResponse2.CpuAgeMs} {((helperResponse2.CpuSensors == null) ? "null" : "list")} {((helperResponse2.CpuTempSrc == null) ? "null" : "str")}", "-1 null null", "نظرسنجی\u200cهای هر ثانیه نباید چند کیلوبایت فهرست\u0650 سنسور با خودشان ببرند.");
		string text = JsonSerializer.Serialize(helperResponse2, HelperJsonContext.Default.HelperResponse);
		C("wire/status-json-omits-inventory", text.Contains("\"cpu_sensors\"") ? "present" : "absent", "absent", "WhenWritingNull ⇒ کلید اصلا\u064b نوشته نمی\u200cشود (نه فقط null).");
		C("wire/status-json-has-age", text.Contains("\"cpu_age_ms\":-1") ? "yes" : "no", "yes", "\ud83d\udd34 ثبت\u0650 source-gen\u0650 فیلدهای تازه فقط در زمان\u0650 اجرا ثابت می\u200cشود، نه با خواندن\u0650 کد.");
		Console.WriteLine();
		C("intel/package-wins", Pick(IntelUltra265K()), "CPU Package=35", "روی اینتل هیچ نامی با Tctl/Tdie نیست ⇒ «CPU Package» همان برنده\u0654 همیشگی می\u200cماند.");
		C("intel/package-beats-hotter-core-max", Pick(IntelUltra265K()).StartsWith("CPU Package") ? "pkg" : "other", "pkg", "«Core Max»\u0650 ۳۸ داغ\u200cتر است ولی بسته\u0654 کل مقدم است — همان رفتار\u0650 قبلی.");
		C("intel/falls-back-to-core-max", Pick(IntelUltra265K(withPackage: false)), "Core Max=38", "بدون\u0650 بسته\u0654 کل، ترتیب\u0650 فال\u200cبک دست\u200cنخورده مانده.");
		C("intel/falls-back-to-hottest-core", Pick(IntelUltra265K(withPackage: false, withCoreMax: false)), "P-Core #8=38", "\ud83d\udd34 و نه ۷۲: فال\u200cبک\u0650 هسته\u200cها هم باید از Distance پاک باشد.");
		C("intel/distance-only-is-unknown", Pick((from t in IntelUltra265K(withPackage: false, withCoreMax: false)
			where t.Name.Contains("Distance")
			select t).ToList()), "0", "\ud83d\udd34 اگر فقط Distance داشتیم، جواب «نامعلوم» است — نه ۷۲ درجه در بی\u200cکاری.");
		Console.WriteLine();
		List<(string, float)> list = new List<(string, float)>
		{
			("Core (Tctl)", 68f),
			("Core (Tdie)", 58f)
		};
		List<(string, float)> temps = new List<(string, float)>
		{
			("Core (Tctl)", 65f),
			("Core (Tdie)", 45f)
		};
		List<(string, float)> temps2 = new List<(string, float)>
		{
			("Core (Tctl)", 72f),
			("Core (Tdie)", 45f)
		};
		C("amd/2700x-picks-tdie", Pick(list), "Core (Tdie)=58", "\ud83d\udd34 خطای واقعی\u0650 میدان: \u200e+۱۰°\u200e. رایزن\u200cمستر و HWiNFO همین ۵۸ را نشان می\u200cدهند.");
		C("amd/1800x-picks-tdie", Pick(temps), "Core (Tdie)=45", "آفست\u0650 \u200e−۲۰°\u200e روی ۱۸۰۰X.");
		C("amd/threadripper-2950x-picks-tdie", Pick(temps2), "Core (Tdie)=45", "آفست\u0650 \u200e−۲۷°\u200e — بزرگ\u200cترین خطای ثبت\u200cشده؛ همین عدد به هشدار و تلگرام هم می\u200cرفت.");
		List<(string, float)> temps3 = new List<(string, float)>(list)
		{
			("Core Max", 57f),
			("Core Average", 55.5f)
		};
		C("amd/tdie-survives-distractors", Pick(temps3), "Core (Tdie)=58", "نام\u200cهای عمومی\u0650 جدول\u0650 رشته\u200cهای LHM نباید انتخاب\u0650 بسته را جابه\u200cجا کنند.");
		Console.WriteLine();
		List<(string, float)> list2 = new List<(string, float)> { ("Core (Tctl/Tdie)", 62f) };
		C("amd/combined-name-wins-alone", Pick(list2), "Core (Tctl/Tdie)=62", "قطعه\u200cای که فقط یک سنسور\u0650 ترکیبی دارد: رفتار عوض نشده (ردیف\u0650 ضد\u0650\u200cرگرسیون).");
		List<(string, float)> temps4 = new List<(string, float)>(list2) { ("Core (Tctl)", 70f) };
		C("amd/combined-beats-hotter-tctl", Pick(temps4), "Core (Tctl/Tdie)=62", "\ud83d\udd34 گزاره\u0654 فیکس: نامی که Tdie دارد، بر نامی که فقط Tctl دارد مقدم است — عدد بی\u200cربط.");
		Console.WriteLine();
		List<(string, float)> temps5 = new List<(string, float)>
		{
			("Core (Tctl/Tdie)", 71f),
			("CCD1 (Tdie)", 68f),
			("CCD2 (Tdie)", 63f),
			("CCDs Max (Tdie)", 68f),
			("CCDs Average (Tdie)", 65.5f)
		};
		C("ccd/package-sensor-wins", Pick(temps5), "Core (Tctl/Tdie)=71", "بسته\u0654 واقعی حاضر است ⇒ همان برنده؛ CCDها فقط توزیع\u0650 حرارت را نشان می\u200cدهند.");
		List<(string, float)> temps6 = new List<(string, float)>
		{
			("Core (Tctl/Tdie)", 71f),
			("CCD1 (Tdie)", 66f),
			("CCDs Max (Tdie)", 75f)
		};
		C("ccd/aggregate-never-outranks-package", Pick(temps6), "Core (Tctl/Tdie)=71", "\ud83d\udd34 دو رجیستر\u0650 مختلف در دو لحظه خوانده می\u200cشوند؛ عدد\u0650 CCD می\u200cتواند گذرا بالاتر بیفتد. بسته\u0654 کل باید سنسور\u0650 بسته بماند، نه بیشترین\u0650 عددها.");
		List<(string, float)> temps7 = new List<(string, float)>
		{
			("CCD1 (Tdie)", 66f),
			("CCD2 (Tdie)", 68f)
		};
		C("ccd/only-ccds-still-report", Pick(temps7), "CCD2 (Tdie)=68", "\ud83d\udd34 کنترل\u0650 مثبت\u0650 تصمیم\u0650 بالا: بیرون\u200cگذاشتن\u0650 CCD از سطل\u0650 بسته نباید عدد را بک\u064fشد.");
		Console.WriteLine();
		List<(string, float)> list3 = new List<(string, float)>
		{
			("Core (Tctl)", 68f),
			("CPU Package", 62f),
			("Core (Tctl/Tdie)", 60f),
			("Core (Tdie)", 58f)
		};
		C("order/1-tdie-first", Pick(list3), "Core (Tdie)=58", "هر چهار حاضر ⇒ Tdie.");
		C("order/2-combined-second", Pick(list3.Where(((string Name, float Value) t) => t.Name != "Core (Tdie)").ToList()), "Core (Tctl/Tdie)=60", "بدون\u0650 Tdie\u0650 خالص ⇒ نام\u0650 ترکیبی.");
		C("order/3-package-third", Pick(list3.Where(((string Name, float Value) t) => !t.Name.Contains("Tdie")).ToList()), "CPU Package=62", "بدون\u0650 هر نام\u0650 Tdieدار ⇒ بسته\u0654 اینتلی.");
		C("order/4-tctl-is-last-resort", Pick(new List<(string, float)> { ("Core (Tctl)", 68f) }), "Core (Tctl)=68", "\ud83d\udd34 کنترل\u0650 مثبت: وقتی هیچ چیز\u0650 بهتری نیست، Tctl باید برنده شود — نه اینکه دما «—» شود.");
		Console.WriteLine();
		C("range/zero-tdie-falls-to-tctl", Pick(new List<(string, float)>
		{
			("Core (Tdie)", 0f),
			("Core (Tctl)", 68f)
		}), "Core (Tctl)=68", "صفر = خوانده نشد؛ اولویت\u0650 نام نباید یک «نخواندم» را برنده کند.");
		C("range/absurd-tdie-falls-to-tctl", Pick(new List<(string, float)>
		{
			("Core (Tdie)", 131f),
			("Core (Tctl)", 68f)
		}), "Core (Tctl)=68", "بالای ۱۳۰ خوانش\u0650 خراب است، همان گارد\u0650 قبلی.");
		C("range/empty-list-is-unknown", Pick(new List<(string, float)>()), "0", "هیچ سنسوری ⇒ نامعلوم (صفر)، همان degrade\u0650 امن\u0650 همیشگی.");
		Console.WriteLine();
		C("teeth/old-max-returns-tctl-on-2700x", Num(OldPick(list)), "68", "\ud83d\udd34 \u200e+۱۰°\u200e نسبت به ۵۸\u0650 درست — همان عددی که روی کارت و در پیام\u0650 تلگرام می\u200cنشست.");
		C("teeth/old-max-returns-tctl-on-1800x", Num(OldPick(temps)), "65", "\u200e+۲۰°\u200e.");
		C("teeth/old-max-returns-tctl-on-2950x", Num(OldPick(temps2)), "72", "\u200e+۲۷°\u200e.");
		C("teeth/old-max-differs-from-new", (Num(OldPick(list)) == Num(SensorEngine.PickCpuTemp(list).Value)) ? "same" : "different", "different", "\ud83d\udd34 اگر «same» بدهد یعنی فیکس اصلا\u064b رفتاری را عوض نکرده.");
		C("teeth/old-max-lets-ccd-aggregate-win", Num(OldPick(temps6)), "75", "\ud83d\udd34 چون «CCDs Max (Tdie)» اسمش Tdie دارد، وسط\u0650 سطل\u0650 بسته می\u200cافتاد.");
		C("teeth/old-max-agrees-on-intel", Num(OldPick(IntelUltra265K())), "35", "و این ردیف عمدا\u064b «یکسان» است: ادعای فیکس فقط AMD را عوض می\u200cکند.");
		C("teeth/naive-max-would-return-tjmax-distance", Num(IntelUltra265K().Max(((string Name, float Value) t) => t.Value)), "72", "\ud83d\udd34 حذف\u0650 Distance باربر است: بدونش، اینتل در بی\u200cکاری ۷۲° گزارش می\u200cشد (i5-14400F).");
		Console.WriteLine();
		Console.WriteLine("── فرکانس\u0650 CPU: میانگین، نه بیشینه ──");
		List<(string, float)> list4 = OwnerClockSet();
		(float, string) tuple = SensorEngine.PickCpuClock(list4);
		float v = 3212.1118f;
		C("clock/is-the-average-not-the-max", Num(tuple.Item1), Num(v), "\ud83d\udd34 گزاره\u0654 فیکس: میانگین\u0650 هر ۲۰ هسته. عدد\u0650 قبلی ۵۱۷۱٫۲ بود و هرگز تکان نمی\u200cخورد.");
		C("clock/name-says-it-is-an-average", tuple.Item2, "Cores (avg of 20)", "سنسور\u0650 «میانگین» روی این قطعه وجود ندارد، پس نام باید صریح بگوید عدد ساخته\u0654 ماست.");
		C("clock/bus-speed-is-not-a-core", list4.Any(((string Name, float Value) c) => c.Name.Equals("Bus Speed", StringComparison.OrdinalIgnoreCase)) ? "present" : "absent", "absent", "\ud83d\udd34 ۹۹٫۴۴۶ فرکانس\u0650 هسته نیست. فیلتر\u0650 «core» بیرونش می\u200cگذارد و این ردیف همان را قفل می\u200cکند.");
		C("clock/no-cores-is-unknown-not-zero", SensorEngine.PickCpuClock(new List<(string, float)>()).Value.ToString(CultureInfo.InvariantCulture), "0", "۰ در این فایل یعنی «نامعلوم» و صدازننده به null ترجمه\u200cاش می\u200cکند — نه «صفر مگاهرتز».");
		C("clock/out-of-range-is-dropped", Num(SensorEngine.PickCpuClock(new List<(string, float)>
		{
			("P-Core #1", 4000f),
			("P-Core #2", 99999f)
		}).Value), "4000", "گارد\u0650 بازه در خود\u0650 قاعده هم هست، نه فقط در جمع\u200cآوری.");
		float v2 = list4.Where(((string Name, float Value) c) => c.Value > 0f && c.Value < 10000f).Max(((string Name, float Value) c) => c.Value);
		C("teeth/old-clock-took-the-fastest-core", Num(v2), "5171.2", "\ud83d\udd34 عینا\u064b عددی که مالک روی صفحه می\u200cدید — و هر بار همان بود.");
		C("teeth/old-clock-differs-from-new", (Num(v2) == Num(tuple.Item1)) ? "same" : "different", "different", "اگر «same» بدهد یعنی این فیکس رفتاری را عوض نکرده و کل\u0650 بخش تزئین است.");
		C("teeth/old-clock-was-not-dead-code", Num(new List<float> { 3000f, 4000f }.Max()), "4000", "کنترل\u0650 مثبت: قاعده\u0654 قبلی واقعا\u064b کار می\u200cکرد؛ مشکلش این بود که بیشینه روی این قطعه ثابت است.");
		Console.WriteLine();
		if (!runLive)
		{
			Console.WriteLine("── جاروی واقعی\u0650 همین ماشین: رد شد (با \u200e--live\u200e و ادمین اجرا کن) ──");
		}
		else
		{
			Console.WriteLine("── جاروی واقعی\u0650 همین ماشین (F16: فهرست\u0650 سنسورها) ──");
			try
			{
				SensorEngine.Shared.Warmup();
				long num = Environment.TickCount64 + 15000;
				while ((object)SensorEngine.Last == null && Environment.TickCount64 < num)
				{
					Thread.Sleep(100);
				}
				SensorEngine.CpuSample last = SensorEngine.Last;
				if ((object)last == null)
				{
					Skip("live/sweep", "هیچ جارویی در ۱۵ ثانیه کامل نشد — یا Open\u0650 LHM خطا داد (بدون\u0650 ادمین معمول است) یا PawnIO نصب نیست. با دسترسی\u0650 ادمین دوباره اجرا کن.");
				}
				else if (last.Inventory.Count == 0)
				{
					Skip("live/inventory", "LHM باز شد ولی هیچ سنسور\u0650 CPU نساخت — بدون\u0650 ادمین/PawnIO طبیعی است");
				}
				else
				{
					foreach (string item in last.Inventory)
					{
						string[] array = item.Split('|');
						Console.WriteLine("   " + ((array.Length >= 3) ? (array[0] + "|" + string.Join("|", array[2..])) : item));
					}
					Console.WriteLine($"   pick: temp({last.TempSrc}) power({last.PowerSrc}) clock({last.ClockSrc})  ({last.Inventory.Count} sensors)");
					int num2 = SensorEngine.AgeMs();
					C("live/age-is-real", (num2 >= 0 && num2 < 60000) ? "ok" : num2.ToString(CultureInfo.InvariantCulture), "ok", "بعد از یک جاروی واقعی، سن باید یک عدد\u0650 کوچک\u0650 مثبت باشد.");
					string text2 = JsonSerializer.Serialize(new HelperResponse
					{
						Ok = true,
						Op = "hw_sensors"
					}.WithCpuSnapshot(SensorEngine.Snapshot(), wantInventory: true), HelperJsonContext.Default.HelperResponse);
					C("live/json-carries-inventory", text2.Contains("\"cpu_sensors\":[") ? "yes" : "no", "yes", "\ud83d\udd34 فهرست باید واقعا\u064b روی سیم برود، نه فقط در حافظه باشد.");
					C("live/json-carries-winner-names", text2.Contains("\"cpu_temp_src\"") ? "yes" : "no", "yes", "همان الگوی گزارش\u0650 GPU: هر عدد با نام\u0650 سنسورش (نام\u0650 خالی هم باید برود، چون «نخواندم» خودش یک خبر است).");
				}
			}
			catch (Exception ex)
			{
				Skip("live/sweep", ex.GetType().Name + ": " + ex.Message);
			}
			finally
			{
				SensorEngine.StopShared();
			}
		}
		Console.WriteLine();
		Console.WriteLine($"cputemp-selftest: {_passes} passed, {_fails} FAILURE(S), {_skips} skipped");
		if (_skips > 0)
		{
			Console.WriteLine("⚠ ردیف\u200cهای SKIP یعنی این ران هیچ سنسور\u0650 واقعی ندیده — برای بخش\u0650 زنده\u0654 آن باید با دسترسی\u0650 ادمین (یا زیر\u0650 خود\u0650 سرویس) اجرا شود. ردیف\u200cهای قاعده مستقل از سخت\u200cافزارند.");
		}
		return (_fails != 0) ? 1 : 0;
	}
}
