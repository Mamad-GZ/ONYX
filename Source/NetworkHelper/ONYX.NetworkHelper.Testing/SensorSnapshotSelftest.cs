using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;
using ONYX.Shared;

namespace ONYX.NetworkHelper.Testing;

internal static class SensorSnapshotSelftest
{
	private static int _fails;

	private static int _passes;

	private const long SweptAt = 10000000L;

	private const int SweepGap = 2000;

	private const int Elapsed = 20;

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

	private static void C(string name, int got, int want, string why)
	{
		C(name, got.ToString(CultureInfo.InvariantCulture), want.ToString(CultureInfo.InvariantCulture), why);
	}

	private static string Num(float v)
	{
		return v.ToString("0.###", CultureInfo.InvariantCulture);
	}

	private static string Triple(HelperResponse r)
	{
		return $"{Num(r.CpuTemp)}/{r.CpuTempSrc ?? "—"}/{r.CpuAgeMs.ToString(CultureInfo.InvariantCulture)}";
	}

	private static SensorEngine.CpuSample SampleN()
	{
		return new SensorEngine.CpuSample(57f, 28.4f, 5170f, "CPU Package", "CPU Package", "P-Core #3", new List<string> { "Temperature|57|CPU Package", "Power|28.4|CPU Package", "Clock|5170|P-Core #3" }, 10000000L);
	}

	private static SensorEngine.CpuSample SampleN1()
	{
		return new SensorEngine.CpuSample(38f, 30.1f, 5170f, "Core Max", "CPU Package", "P-Core #3", new List<string> { "Temperature||CPU Package", "Temperature|38|Core Max", "Temperature|31|P-Core #1", "Power|30.1|CPU Package" }, 10002000L);
	}

	private static HelperResponse NewWire(SensorEngine.CpuSample? s, long nowTicks, bool wantInventory)
	{
		return new HelperResponse
		{
			Ok = true,
			Op = "hw_sensors",
			HelperVersion = "selftest"
		}.WithCpuSnapshot(SensorEngine.SnapshotOf(s, nowTicks), wantInventory);
	}

	private static HelperResponse OldWire(SensorEngine.CpuSample? atHandler, SensorEngine.CpuSample? atSerialize, long nowTicks)
	{
		return new HelperResponse
		{
			Ok = true,
			Op = "hw_sensors",
			HelperVersion = "selftest",
			CpuTemp = (atHandler?.Temp ?? 0f),
			CpuPower = (atHandler?.Power ?? 0f),
			CpuClock = (atHandler?.Clock ?? 0f),
			CpuAgeMs = (((object)atSerialize == null) ? (-1) : SensorEngine.AgeOf(atSerialize.MeasuredTicks, nowTicks)),
			CpuTempSrc = atSerialize?.TempSrc,
			CpuPowerSrc = atSerialize?.PowerSrc,
			CpuClockSrc = atSerialize?.ClockSrc,
			CpuSensors = atSerialize?.Inventory
		};
	}

	private static int OldNextMs(int spentMs)
	{
		return Math.Max(500, 2000 - spentMs);
	}

	private static int NewNextMs(int demandGapMs, long demandAtMs, long nowMs, int costMs, int spentMs)
	{
		return Math.Max(500, SensorCadence.SweepGapMs(demandGapMs, demandAtMs, nowMs, costMs) - spentMs);
	}

	internal static int Run()
	{
		try
		{
			Console.OutputEncoding = Encoding.UTF8;
		}
		catch
		{
		}
		_fails = (_passes = 0);
		Console.WriteLine("hw_sensors — does the answer's age and sensor name belong to the answer's number?");
		Console.WriteLine();
		SensorEngine.CpuSample cpuSample = SampleN();
		SensorEngine.CpuSample cpuSample2 = SampleN1();
		long nowTicks = 10002020L;
		C("age/plain", SensorEngine.AgeOf(10000000L, 10001234L), 1234, "سن = فاصله\u0654 دو تیک، همین.");
		C("age/zero-at-the-same-tick", SensorEngine.AgeOf(10000000L, 10000000L), 0, "همان لحظه = ۰.");
		C("age/never-negative", SensorEngine.AgeOf(10000005L, 10000000L), 0, "\ud83d\udd34 نمونه\u200cای که یک لحظه از «حالا» جلوتر مهر خورده (پرش\u0650 تیک) نباید سن\u0650 منفی بسازد؛ سن\u0650 منفی در مصرف\u200cکننده «تازه\u200cتر از همیشه» معنی می\u200cدهد.");
		Console.WriteLine();
		C("atomic/value-name-and-age-from-one-sample", Triple(NewWire(cpuSample, nowTicks, wantInventory: true)), "57/CPU Package/2020", "\ud83d\udd34 گزاره\u0654 فیکس: هر سه از نمونه\u0654 n. عدد ۲۰۲۰ms کهنه است و پاسخ همین را می\u200cگوید.");
		C("atomic/tracks-the-newer-sample-too", Triple(NewWire(cpuSample2, nowTicks, wantInventory: true)), "38/Core Max/20", "\ud83d\udd34 کنترل\u0650 مثبت: قاعده «همیشه نمونه\u0654 قدیمی» نیست — هر نمونه\u200cای بدهی، همان را جفت می\u200cکند.");
		C("atomic/all-six-fields-agree", $"{NewWire(cpuSample, nowTicks, wantInventory: true).CpuPowerSrc}|{NewWire(cpuSample, nowTicks, wantInventory: true).CpuClockSrc}|{NewWire(cpuSample, nowTicks, wantInventory: true).CpuSensors?.Count}", "CPU Package|P-Core #3|3", "نام\u0650 توان و کلاک و خود\u0650 فهرست هم از همان نمونه\u200cاند — تا دیروز هرکدام خوانش\u0650 جدا بودند.");
		C("atomic/never-measured-stays-unknown", $"{NewWire(null, nowTicks, wantInventory: true).CpuAgeMs} {((NewWire(null, nowTicks, wantInventory: true).CpuTempSrc == null) ? "null" : "str")} {((NewWire(null, nowTicks, wantInventory: true).CpuSensors == null) ? "null" : "list")}", "-1 null null", "\ud83d\udd34 صفر یعنی «همین الان». هلپری که هیچ\u200cوقت نخوانده نباید بتواند «تازه» ادعا کند.");
		Console.WriteLine();
		HelperResponse helperResponse = OldWire(cpuSample, cpuSample2, nowTicks);
		C("teeth/old-age-lies-about-freshness", helperResponse.CpuAgeMs, 20, "\ud83d\udd34 عدد ۵۷ از جاروی ۲۰۲۰ میلی\u200cثانیه پیش بود و پاسخ می\u200cگفت ۲۰ms — یعنی همان فیلدی که برای بستن\u0650 «نمی\u200cدانم چقدر کهنه است» اضافه شده بود، خودش دروغ می\u200cگفت.");
		C("teeth/old-pairs-the-value-with-another-sample-name", Triple(helperResponse), "57/Core Max/20", "\ud83d\udd34 «۵۷ درجه از Core Max» — در حالی که Core Max در آن جارو ۳۸ خوانده بود. نام\u0650 سنسور دقیقا\u064b برای داوری\u0650 عدد روی سیم رفت و همان\u200cجا به عدد\u0650 دیگری چسبیده بود.");
		C("teeth/old-inventory-belongs-to-the-other-sweep", $"{helperResponse.CpuSensors?.Count} / {NewWire(cpuSample, nowTicks, wantInventory: true).CpuSensors?.Count}", "4 / 3", "\ud83d\udd34 فهرست\u0650 چهارسطری\u0650 نمونه\u0654 n+1 (با «Temperature||CPU Package»، یعنی سنسور\u0650 بسته آن جارو مقدار نداد) کنار\u0650 عدد\u0650 سه\u200cسطری\u0650 نمونه\u0654 n نشسته بود؛ یعنی مدرکی که قرار بود انتخاب\u0650 سنسور را ثابت کند، مال\u0650 خوانش\u0650 دیگری بود.");
		C("teeth/old-differs-from-new", (Triple(helperResponse) == Triple(NewWire(cpuSample, nowTicks, wantInventory: true))) ? "same" : "different", "different", "\ud83d\udd34 اگر «same» بدهد یعنی این فیکس اصلا\u064b رفتاری را عوض نکرده.");
		C("teeth/old-agreed-when-no-sweep-landed-in-the-window", (Triple(OldWire(cpuSample, cpuSample, nowTicks)) == Triple(NewWire(cpuSample, nowTicks, wantInventory: true))) ? "same" : "different", "same", "\ud83d\udd34 کنترل\u0650 مثبت: در حالت\u0650 غالب (هیچ جارویی وسط\u0650 پاسخ نمی\u200cنشیند) دو منطق یکی\u200cاند. یعنی بازسازی\u0650 بالا واقعا\u064b کد\u0650 دیروز را مدل می\u200cکند و باگ «همیشه خراب» نبود — همان چیزی که ماه\u200cها پنهانش نگه داشت.");
		C("teeth/window-is-real-not-theoretical", (OldWire(cpuSample, cpuSample2, nowTicks).CpuAgeMs < 2000) ? "understated" : "ok", "understated", "پنجره کوچک است ولی نرخ\u0650 برخورد نیست: با فاصله\u0654 پرسش\u0650 ۱ ثانیه و جاروی ۲ ثانیه، هر پاسخ شانس\u0650 واقعی\u0650 افتادن در آن را دارد — و وقتی می\u200cافتد، سن کمتر از حقیقت گزارش می\u200cشود.");
		Console.WriteLine();
		string text = JsonSerializer.Serialize(NewWire(cpuSample, nowTicks, wantInventory: true), HelperJsonContext.Default.HelperResponse);
		C("wire/json-carries-the-age", text.Contains("\"cpu_age_ms\":2020") ? "yes" : "no", "yes", "\ud83d\udd34 ثبت\u0650 source-gen\u0650 فیلدها فقط در زمان\u0650 اجرا ثابت می\u200cشود، نه با خواندن\u0650 کد.");
		C("wire/json-carries-the-winner-name", text.Contains("\"cpu_temp_src\":\"CPU Package\"") ? "yes" : "no", "yes", "همان الگوی گزارش\u0650 GPU: هر عدد با نام\u0650 سنسورش.");
		C("wire/json-carries-the-inventory", text.Contains("\"cpu_sensors\":[") ? "yes" : "no", "yes", "فهرست باید واقعا\u064b روی سیم برود، نه فقط در حافظه باشد.");
		HelperResponse helperResponse2 = JsonSerializer.Deserialize(text, HelperJsonContext.Default.HelperResponse);
		C("wire/round-trip-keeps-the-pairing", (helperResponse2 == null) ? "null" : Triple(helperResponse2), "57/CPU Package/2020", "\ud83d\udd34 با getterهای فقط\u200cخواندنی\u0650 دیروز این ردیف اصلا\u064b ممکن نبود؛ حالا سیم در هر دو جهت خوانده می\u200cشود.");
		HelperResponse helperResponse3 = new HelperResponse
		{
			Ok = true,
			Op = "status",
			HelperVersion = "selftest"
		};
		string text2 = JsonSerializer.Serialize(helperResponse3, HelperJsonContext.Default.HelperResponse);
		C("wire/other-ops-carry-nothing", $"{helperResponse3.CpuAgeMs} {((helperResponse3.CpuSensors == null) ? "null" : "list")} {((helperResponse3.CpuTempSrc == null) ? "null" : "str")}", "-1 null null", "گارد\u0650 Op برداشته شد و جایش را «فقط هندلر\u0650 hw_sensors پر می\u200cکند» گرفت؛ این ردیف همان را می\u200cسنجد.");
		C("wire/status-json-omits-inventory", text2.Contains("\"cpu_sensors\"") ? "present" : "absent", "absent", "نظرسنجی\u200cهای هر ثانیه نباید چند کیلوبایت فهرست\u0650 سنسور با خودشان ببرند.");
		C("wire/status-json-still-says-unknown", text2.Contains("\"cpu_age_ms\":-1") ? "yes" : "no", "yes", "\ud83d\udd34 نبود\u0650 مقدار\u0650 اولیه\u0654 \u200e-1\u200e یعنی هر پاسخ\u0650 دیگری «همین الان اندازه گرفته شد» ادعا می\u200cکرد.");
		HelperResponse helperResponse4 = NewWire(cpuSample, nowTicks, wantInventory: false);
		string text3 = JsonSerializer.Serialize(helperResponse4, HelperJsonContext.Default.HelperResponse);
		C("lean/inventory-key-is-absent-not-empty", text3.Contains("\"cpu_sensors\"") ? "present" : "absent", "absent", "\ud83d\udd34 پیکربندی\u0650 شیپ\u200cشونده. آرایه\u0654 خالی «پرسیدم و نبود» است، نبود\u0650 کلید «نپرسیدم».");
		C("lean/everything-else-survives", Triple(helperResponse4), "57/CPU Package/2020", "حذف\u0650 فهرست نباید اتمی\u200cبودن\u0650 آن هفت فیلد\u0650 دیگر را خراب کند.");
		C("lean/winner-names-still-ride-along", helperResponse4.CpuPowerSrc + "|" + helperResponse4.CpuClockSrc, "CPU Package|P-Core #3", "نام\u0650 سنسورها چند بایت\u200cاند و همیشه می\u200cروند؛ فقط فهرست\u0650 ۲۰۰ ردیفی اختیاری است.");
		C("lean/is-the-smaller-wire", (text3.Length < text.Length) ? "smaller" : "not-smaller", "smaller", "کل\u0650 دلیل\u0650 اختیاری\u200cکردن همین است؛ اگر اندازه فرق نکند، تغییر بی\u200cمعنی بوده.");
		Console.WriteLine();
		C("gap/no-demand-is-exactly-yesterday", SensorCadence.SweepGapMs(-1, -1L, 1000000L, 120), 2000, "\ud83d\udd34 کنترل\u0650 مثبت و تضمین\u0650 رگرسیون\u0650 صفر: هلپری که با اپ\u0650 قدیمی حرف می\u200cزند هیچ خواسته\u200cای نمی\u200cگیرد و مو\u200cبه\u200cمو مثل\u0650 دیروز رفتار می\u200cکند.");
		C("gap/demand-1000-with-a-120ms-sweep", SensorCadence.SweepGapMs(1000, 1000000L, 1000000L, 120), 1000, "کف\u0650 duty برای جاروی ۱۲۰ms برابر\u0650 ۷۲۰ است، پس خواسته\u0654 ۱۰۰۰ می\u200cبندد.");
		C("gap/demand-500-with-a-120ms-sweep", SensorCadence.SweepGapMs(500, 1000000L, 1000000L, 120), 720, "\ud83d\udd34 حالا کف\u0650 duty می\u200cبندد، نه یک ثابت: ۱۲۰×۶.");
		C("gap/demand-500-with-a-40ms-sweep", SensorCadence.SweepGapMs(500, 1000000L, 1000000L, 40), 500, "جاروی ارزان ⇒ کف\u0650 مطلق\u0650 ۵۰۰ می\u200cبندد (همان ۵۰۰ی که از قبل در موتور بود، پایین\u200cتر نیامد).");
		C("gap/demand-below-the-floor-is-clamped", SensorCadence.SweepGapMs(100, 1000000L, 1000000L, 40), 500, "خواسته\u0654 ۱۰۰ms اورلی نباید سرویس را به ۱۰۰ms ببرد؛ هیچ اندازه\u200cگیری\u0650 واقعی\u200cای برای کف\u0650 کمتر نداریم.");
		C("gap/default-timer-resolution-is-not-a-regression", SensorCadence.SweepGapMs(500, 1000000L, 1000000L, 315), 1890, "\ud83d\udd34 بدترین حالت\u0650 «رزولوشن\u0650 ۱ms نگرفت» (جاروی ۳۱۵ms): ۱۸۹۰ ⇒ هنوز از ۲۰۰۰\u0650 امروز کندتر نمی\u200cشود.");
		C("gap/recorded-spike-is-throttled-hard", SensorCadence.SweepGapMs(500, 1000000L, 1000000L, 5600), 30000, "اسپایک\u0650 ثبت\u200cشده\u0654 ۵٫۶ ثانیه ⇒ سقف\u0650 ۳۰ ثانیه. عدد کهنه می\u200cشود و cpu_age_ms همین را می\u200cگوید؛ کهنگی\u0650 صادقانه از فریز بهتر است.");
		C("gap/spike-throttles-even-without-demand", SensorCadence.SweepGapMs(-1, -1L, 1000000L, 5600), 30000, "\ud83d\udd34 گارد\u0650 فریز به تقاضا وابسته نیست — روی همان اپ\u0650 قدیمی هم کار می\u200cکند.");
		C("gap/stale-demand-decays-to-default", SensorCadence.SweepGapMs(500, 1000000L, 1005001L, 120), 2000, "بستن\u0650 اورلی نباید آهنگ\u0650 تندش را تا آخر\u0650 نشست جا بگذارد.");
		Console.WriteLine();
		C("teeth/old-rule-ignored-every-demand", $"{OldNextMs(120) + 120}/{OldNextMs(120) + 120}/{OldNextMs(120) + 120} vs {NewNextMs(100, 1000000L, 1000000L, 120, 120) + 120}/{NewNextMs(500, 1000000L, 1000000L, 120, 120) + 120}/{NewNextMs(1000, 1000000L, 1000000L, 120, 120) + 120}", "2000/2000/2000 vs 720/720/1000", "\ud83d\udd34 همان سه خواسته\u0654 ۱۰۰ و ۵۰۰ و ۱۰۰۰ms: قاعده\u0654 دیروز ورودی\u0650 تقاضا نداشت و هر سه بار ۲۰۰۰ می\u200cداد — یعنی «حالا با نرخ\u0650 اورلی جلو می\u200cرود» روی هیچ دستگاهی درست نبود. حالا دوره واقعا\u064b حرکت می\u200cکند (و ۱۰۰ به کف\u0650 ۷۲۰ گرفته می\u200cشود، نه به ۱۰۰).");
		C("teeth/old-rule-turned-the-spike-into-a-busy-loop", OldNextMs(5600), 500, "\ud83d\udd34 با جاروی ۵۶۰۰ms قاعده\u0654 دیروز فقط ۵۰۰ms بی\u200cکاری می\u200cداد ⇒ دوره\u0654 ۶۱۰۰ms با ۹۲٪ داخل\u0650 LHM. همان فریز\u0650 چندثانیه\u200cای\u0650 ثبت\u200cشده.");
		C("teeth/new-rule-leaves-the-machine-alone", NewNextMs(500, 1000000L, 1000000L, 5600, 5600), 24400, "همان ورودی، حالا ~۲۴ ثانیه بی\u200cکاری بعد از یک جاروی ۵٫۶ ثانیه\u200cای (دوره = ۳۰ ثانیه، duty ۱۹٪).");
		C("teeth/old-and-new-agree-when-nobody-asked", (OldNextMs(120) == NewNextMs(-1, -1L, 1000000L, 120, 120)) ? "same" : "different", "same", "\ud83d\udd34 کنترل\u0650 مثبت\u0650 دوم: بدون\u0650 تقاضا و بدون\u0650 اسپایک، قاعده\u0654 تازه دقیقا\u064b همان عدد\u0650 قدیمی را می\u200cدهد.");
		Console.WriteLine();
		int num = SensorCadence.FoldSweepCost(0, 5600);
		int num2 = SensorCadence.FoldSweepCost(num, 120);
		int num3 = SensorCadence.FoldSweepCost(num2, 120);
		int num4 = SensorCadence.FoldSweepCost(num3, 120);
		int num5 = SensorCadence.FoldSweepCost(num4, 120);
		int value = SensorCadence.FoldSweepCost(num5, 120);
		C("cost/decays-by-half-after-a-spike", $"{num} {num2} {num3} {num4} {num5} {value}", "5600 2800 1400 700 350 175", "\ud83d\udd34 نه «آخرین هزینه» (اسپایک بلافاصله فراموش می\u200cشد) و نه «بیشینه\u0654 همیشگی» (یک اسپایک تا آخر\u0650 عمر\u0650 سرویس آهنگ را کند نگه می\u200cداشت): ~یک دقیقه نفس، بعد آهنگ\u0650 عادی.");
		C("cost/never-below-the-real-cost", SensorCadence.FoldSweepCost(0, 120), 120, "کف\u0650 پوسیدگی همیشه هزینه\u0654 واقعی\u0650 همین جاروست.");
		C("cost/floor-is-the-real-cost-again", SensorCadence.FoldSweepCost(175, 120), 120, "بعد از پوسیدن\u0650 کامل، ورودی دوباره همان هزینه\u0654 واقعی است.");
		(int, long) tuple = SensorCadence.FoldDemand(-1, -1L, 1000, 1000000L);
		C("demand/first-request-wins", $"{tuple.Item1}", "1000", "هیچ خواسته\u200cای نبود ⇒ همین ثبت می\u200cشود.");
		(int, long) tuple2 = SensorCadence.FoldDemand(1000, 1000000L, 500, 1000010L);
		C("demand/faster-wins-immediately", $"{tuple2.Item1}", "500", "تندترین مصرف\u200cکننده تعیین می\u200cکند.");
		(int, long) tuple3 = SensorCadence.FoldDemand(500, 1000000L, 3000, 1000010L);
		C("demand/slower-loses-while-the-fast-one-is-alive", $"{tuple3.Item1}", "500", "تیک\u0650 کند\u0650 سلامت نباید خواسته\u0654 اورلی را پس بزند.");
		(int, long) tuple4 = SensorCadence.FoldDemand(500, 1000000L, 3000, 1005001L);
		C("demand/slower-wins-after-the-window", $"{tuple4.Item1}", "3000", "\ud83d\udd34 کمینه\u0654 خالص یک\u200cطرفه بود: با بسته\u200cشدن\u0650 اورلی، عدد\u0650 تندش تا آخر\u0650 نشست می\u200cماند.");
		C("arg/plain-number", SensorCadence.ParseDemandMs("1000"), 1000, "قرارداد\u0650 سیم: عدد\u0650 خالص\u0650 میلی\u200cثانیه.");
		C("arg/missing-is-no-demand", SensorCadence.ParseDemandMs(null), -1, "\ud83d\udd34 اپ\u0650 قدیمی Arg نمی\u200cفرستد ⇒ باید دقیقا\u064b رفتار\u0650 دیروز شود، نه «صفر = تندترین ممکن».");
		C("arg/empty-is-no-demand", SensorCadence.ParseDemandMs(""), -1, "رشته\u0654 خالی هم «نگفت».");
		C("arg/zero-is-no-demand", SensorCadence.ParseDemandMs("0"), -1, "۰ یک آهنگ نیست.");
		C("arg/negative-is-rejected", SensorCadence.ParseDemandMs("-5"), -1, "NumberStyles.None علامت را رد می\u200cکند.");
		C("arg/whitespace-is-rejected", SensorCadence.ParseDemandMs(" 100"), -1, "و فاصله را هم.");
		C("arg/overlong-is-rejected", SensorCadence.ParseDemandMs("999999999"), -1, "سقف\u0650 ۸ رقم: هیچ ورودی\u200cای نمی\u200cتواند سرریز کند.");
		C("arg/garbage-is-rejected", SensorCadence.ParseDemandMs("1e3"), -1, "هر چیز\u0650 دیگری = «نگفت».");
		Console.WriteLine();
		Console.WriteLine($"sensorsnap-selftest: {_passes} passed, {_fails} FAILURE(S)");
		return (_fails != 0) ? 1 : 0;
	}
}
