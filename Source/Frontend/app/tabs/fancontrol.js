(function () {
    "use strict";
    var t = window.ONYX;
    if (!t) { return; }
    var w = t.post, x = t.esc, F = t.fa, St = t.state;

    function FT(k) { var v = t.T(k); if (v !== k) { return v; } return t.isEn() ? k : F(k); }

    var S = null;
    var intro = null;
    var renameId = null;
    var ident = {};
    var idTimer = null;
    var switchAsk = null;
    var leaveEl = null;
    var openSent = false;
    var liveTimer = null;
    var renameOpen = false;
    var saveNameDraft = "";
    var copyFrom = null;
    var confirmAsk = null;
    var profileOpen = false;
    var selId = null;
    var pointSel = -1;
    var sourceOpenFor = null;
    var sourceHighlight = 0;
    var ptsOpen = null;
    var ptsDraft = [];
    var ptsError = "";
    var toast = null;
    var toastTimer = null;

    function cmd(key, payload) { w({ action: "fanCmd", key: key, value: payload || {} }); }
    function live() { w({ action: "fanLive" }); }

    function showToast(msg, tone) {
        toast = { msg: msg, tone: tone || "info" };
        if (toastTimer) { clearTimeout(toastTimer); }
        toastTimer = setTimeout(function () { toast = null; if (St.tab === "fancontrol" && !busy()) { t.render(); } }, 4500);
    }

    function rerender() {
        var rail = document.querySelector(".onyx-fan-rail-list");
        var railTop = rail ? rail.scrollTop : 0;
        var values = document.querySelector(".onyx-fan-values");
        var valuesTop = values ? values.scrollTop : 0;
        var openDetails = Array.prototype.map.call(document.querySelectorAll("details"), function (d) { return d.open; });
        t.render();
        var rail2 = document.querySelector(".onyx-fan-rail-list");
        if (rail2) { rail2.scrollTop = railTop; }
        var values2 = document.querySelector(".onyx-fan-values");
        if (values2) { values2.scrollTop = valuesTop; }
        Array.prototype.forEach.call(document.querySelectorAll("details"), function (d, i) { if (openDetails[i]) { d.open = true; } });
    }

    function ensure() {
        if (!openSent) {
            openSent = true;
            w({ action: "fanOpen" });
            setTimeout(function () { if (!S) { w({ action: "fanOpen" }); } }, 4000);
        }
        if (!liveTimer) {
            liveTimer = setInterval(function () {
                if (St.tab === "fancontrol" && document.visibilityState !== "hidden") { live(); }
            }, 2500);
        }
        if (!idTimer) {
            idTimer = setInterval(function () {
                var now = Date.now();
                var act = false;
                for (var k in ident) {
                    if (ident[k] > now) { act = true; }
                    else { ident[k] = 0; }
                }
                if (act && St.tab === "fancontrol" && !busy()) { rerender(); }
            }, 1000);
        }
    }

    function onNativeMsg(n) {
        if (typeof n === "string") {
            try { n = JSON.parse(n); } catch (e) { return; }
        }
        if (n && n.type === "fanc") {
            S = n.data || null;
            if (S && S.pendingSwitch && !switchAsk) { switchAsk = { to: S.pendingSwitch }; }
            if (intro && intro.scanning && S) { intro.scanning = false; }
            if (S && !selId && S.fans && S.fans.length) { selId = firstSelectable().id; }
            if (St.tab === "fancontrol" && !busy()) { rerender(); }
        }
    }
    if (window.chrome && window.chrome.webview) {
        window.chrome.webview.addEventListener("message", function (ev) { onNativeMsg(ev.data); });
    }
    window.addEventListener("message", function (ev) { onNativeMsg(ev.data); });

    function sw(on, act, key, locked, label) {
        var i = t.sw(on);
        return '<button type="button" role="switch" aria-checked="' + (on ? "true" : "false") + '" aria-label="' + x(label || "") + '" data-act="' + act + '"' + (key ? ' data-key="' + x(String(key)) + '"' : "") + ' data-on="' + (on ? "1" : "0") + '"' + (locked ? ' disabled aria-disabled="true"' : '') + ' style="' + i.track + (locked ? 'opacity:.5;cursor:not-allowed;' : '') + '"><span style="' + i.knob + '"></span></button>';
    }

    var btn = "height:32px;padding:0 14px;border-radius:var(--onyx-control-radius,6px);border:1px solid var(--gc-hairline-strong);background:transparent;color:var(--gc-text);font-size:12.5px;font-weight:600;cursor:pointer;font-family:inherit;";
    var btnP = btn + "background:var(--gc-violet);border-color:var(--gc-violet);color:var(--gc-on-accent);";
    var btnDanger = btn + "color:var(--gc-danger);border-color:var(--gc-danger);";
    var inp = "height:30px;padding:0 8px;border-radius:var(--onyx-control-radius,6px);border:1px solid var(--gc-hairline-strong);background:var(--gc-base);color:var(--gc-text);font-size:12.5px;font-family:inherit;width:64px;text-align:center;";
    var lbl = "font-size:11.5px;color:var(--gc-text-mid);font-weight:600;";

    function pc(v) { return v == null || isNaN(v) ? "—" : (Math.round(v * 10) / 10); }
    function clamp(v, a, b) { return Math.max(a, Math.min(b, v)); }

    function srcById(id) {
        if (!S) { return null; }
        for (var i = 0; i < (S.sources || []).length; i++) { if (S.sources[i].id === id) { return S.sources[i]; } }
        return null;
    }
    function srcName(id) { var s = srcById(id); return s ? s.name : "—"; }
    function curTemp(fan) {
        var s = srcById(fan.settings && fan.settings.source);
        if (!s || s.value == null || !s.valid) { return null; }
        return s.value;
    }
    function localFan(id) {
        if (!S) { return null; }
        for (var i = 0; i < (S.fans || []).length; i++) { if (S.fans[i].id === id) { return S.fans[i]; } }
        return null;
    }
    function firstSelectable() {
        var vis = ordFans((S.fans || []).filter(function (f) { return f.canControl && !f.hidden; }));
        return vis[0] || (S.fans || [])[0] || null;
    }

    function ordGet() { try { return JSON.parse(localStorage.getItem("onyxFanOrd") || "[]"); } catch (e) { return []; } }
    function ordSet(a) { try { localStorage.setItem("onyxFanOrd", JSON.stringify(a)); } catch (e) { } }
    function ordFans(list) {
        var o = ordGet();
        if (!o || !o.length) { return list; }
        var idx = {}, i;
        for (i = 0; i < o.length; i++) { if (idx[o[i]] == null) { idx[o[i]] = i; } }
        return list.map(function (f, n) { return { f: f, k: (idx[f.id] == null ? 1e6 + n : idx[f.id]) }; })
            .sort(function (a, b) { return a.k - b.k; })
            .map(function (x2) { return x2.f; });
    }

    /* ---------- preview maths ---------- */
    function curveAt(pts, temp) {
        pts = (pts || []).slice().sort(function (a, b) { return a[0] - b[0]; });
        if (!pts.length) { return null; }
        if (temp <= pts[0][0]) { return pts[0][1]; }
        if (temp >= pts[pts.length - 1][0]) { return pts[pts.length - 1][1]; }
        for (var i = 0; i < pts.length - 1; i++) {
            if (temp >= pts[i][0] && temp <= pts[i + 1][0]) {
                var span = pts[i + 1][0] - pts[i][0];
                if (span < 0.001) { return pts[i][1]; }
                return pts[i][1] + (temp - pts[i][0]) / span * (pts[i + 1][1] - pts[i][1]);
            }
        }
        return pts[pts.length - 1][1];
    }
    function linearAt(s, temp) {
        var t0 = Math.min(s.minTemp, s.maxTemp), t1 = Math.max(s.minTemp, s.maxTemp);
        var p0 = Math.min(s.minPct, s.maxPct), p1 = Math.max(s.minPct, s.maxPct);
        if (t1 - t0 < 0.5) { return p1; }
        if (temp <= t0) { return p0; }
        if (temp >= t1) { return p1; }
        return p0 + (temp - t0) / (t1 - t0) * (p1 - p0);
    }
    function clampPoint(pts, idx, temp, duty) {
        var lo = idx > 0 ? pts[idx - 1][0] + 1 : 15;
        var hi = idx < pts.length - 1 ? pts[idx + 1][0] - 1 : TEMP_MAX;
        if (hi < lo) { hi = lo; }
        pts[idx] = [clamp(temp, lo, hi), clamp(duty, 0, 100)];
        return pts;
    }

    function predicted(fan) {
        var s = fan.settings || {};
        var temp = curTemp(fan);
        if (temp == null) { return null; }
        var d = s.mode === "fixed" ? s.fixedPct : s.mode === "linear" ? linearAt(s, temp) : curveAt(s.curve, temp);
        if (d == null) { return null; }
        var floor = fan.floor == null ? 0 : fan.floor;
        var cap = fan.cap == null ? 100 : fan.cap;
        // Mirrors FanSafetyRules.ResolveDuty: Stop % is only a running floor
        // while stopping is off; with Allow Fan Stop the curve may run down to
        // a stop. Start % is never a floor — it only starts a stopped fan.
        var stopAvailable = !!s.allowStop && !!fan.canStop && !!fan.calibrated && !!fan.stopObserved && fan.role !== "pump";
        if (stopAvailable && d <= 0.5) { return clamp(0, floor, cap); }
        return clamp(d, floor, cap);
    }

    /* ---------- native icons ---------- */
    var PRESET_ICONS = {
        silent: '<path d="M3 15C3 8 8 3 15 3c0 7-5 12-12 12Z"/><path d="M4.5 13.5 12 6"/>',
        balanced: '<path d="M9 2v14"/><path d="M3 5h12"/><path d="M5 5 3 10a3 3 0 0 0 4 0L5 5Z"/><path d="m13 5-2 5a3 3 0 0 0 4 0l-2-5Z"/>',
        cool: '<path d="M2 14a7 7 0 1 1 14 0"/><path d="M9 14 12.5 8"/><circle cx="9" cy="14" r="1.4"/>',
        custom: '<path d="m2 16 1-4L13 2l3 3L6 15l-4 1Z"/><path d="m11 4 3 3"/>',
        smart: '<path d="M9 1.5 10.6 7 16 8.5 10.6 10 9 15.5 7.4 10 2 8.5 7.4 7 9 1.5Z"/>'
    };
    function presetIcon(kind) {
        return '<svg class="onyx-fan-preset-icon" viewBox="0 0 18 18" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">' + (PRESET_ICONS[kind] || PRESET_ICONS.custom) + "</svg>";
    }

    var ROLE_ICONS = {
        cpu: '<rect x="4" y="4" width="10" height="10" rx="2"/><path d="M6.5 1.5v2.5M9 1.5v2.5M11.5 1.5v2.5M6.5 14v2.5M9 14v2.5M11.5 14v2.5M1.5 6.5H4M1.5 9H4M1.5 11.5H4M14 6.5h2.5M14 9h2.5M14 11.5h2.5"/><circle cx="9" cy="9" r="2.2"/>',
        gpu: '<rect x="1.5" y="4.5" width="15" height="8" rx="1.5"/><circle cx="5.5" cy="8.5" r="2"/><circle cx="12.5" cy="8.5" r="2"/><path d="M3.5 12.5V15h5"/>',
        case: '<rect x="3" y="3" width="12" height="12" rx="2"/><circle cx="9" cy="9" r="4"/><path d="M9 5.2v3.8l2.6 2.6"/>',
        pump: '<rect x="2" y="2.5" width="14" height="4" rx="1"/><circle cx="6" cy="12" r="4"/><path d="M13 6v4.5a3 3 0 0 1-3 3"/>'
    };
    function roleIcon(role) {
        return '<svg class="onyx-fan-role-icon" viewBox="0 0 18 18" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">' + (ROLE_ICONS[role] || ROLE_ICONS.case) + "</svg>";
    }

    /* ---------- fan-card chart (temperature on X, duty on Y) ---------- */
    var TEMP_MAX = 120;
    function xPct(temp) { return clamp(temp, 0, TEMP_MAX) / TEMP_MAX * 100; }
    function yPct(duty) { return 100 - clamp(duty, 0, 100); }
    function extPts(pts) { return pts.length ? [[0, pts[0][1]]].concat(pts, [[TEMP_MAX, pts[pts.length - 1][1]]]) : []; }

    function curveChart(fan, readOnly) {
        var pts = (fan.settings && fan.settings.curve) || [];
        var temp = curTemp(fan), pd = predicted(fan);
        var grid = [0, 20, 40, 60, 80, 100, 120].map(function (a) {
            return '<i style="left:' + xPct(a).toFixed(2) + '%"><span>' + a + "°</span></i>";
        }).join("") + [0, 20, 40, 60, 80, 100].map(function (a) {
            return '<b style="top:' + yPct(a).toFixed(2) + '%"><span>' + a + "٪</span></b>";
        }).join("");
        if (fan.role === "pump") {
            grid += '<b class="onyx-fan-floor" style="top:' + yPct(30) + '%"><span>30%</span></b>';
        }
        var ext = extPts(pts);
        var poly = ext.map(function (p) { return xPct(p[0]).toFixed(2) + "," + yPct(p[1]).toFixed(2); }).join(" ");
        var uid = "onyxFan" + String(fan.id).replace(/[^a-zA-Z0-9_-]/g, "");
        var areaPts = ext.length ? "0,100 " + poly + " 100,100" : "";
        var svg = '<svg viewBox="0 0 100 100" preserveAspectRatio="none" aria-hidden="true">'
            + '<defs><linearGradient id="' + uid + 'Fill" x2="0" y2="1"><stop stop-color="var(--gc-violet)" stop-opacity=".5"/><stop offset="1" stop-color="var(--gc-violet)" stop-opacity=".025"/></linearGradient>'
            + '<linearGradient id="' + uid + 'Stroke" gradientUnits="userSpaceOnUse" x1="0" x2="100"><stop stop-color="var(--gc-violet)"/><stop offset=".55" stop-color="var(--gc-violet-ink)"/><stop offset="1" stop-color="var(--gc-violet-ink2)"/></linearGradient></defs>'
            + '<polygon points="' + areaPts + '" fill="url(#' + uid + 'Fill)"/>'
            + '<polyline points="' + poly + '" fill="none" stroke="url(#' + uid + 'Stroke)" stroke-width="3" vector-effect="non-scaling-stroke" stroke-linejoin="round"/>'
            + "</svg>";
        var now = (temp != null && pd != null)
            ? '<div class="onyx-fan-now' + (pd > 75 ? " below" : "") + '" style="left:' + xPct(temp).toFixed(2) + "%;top:" + yPct(pd).toFixed(2) + '%"><span>' + pc(temp) + "° · " + pc(pd) + "%</span></div>"
            : "";
        var dots = readOnly ? "" : pts.map(function (p, i) {
            return '<button type="button" data-fcdel="' + i + '"' + (pointSel === i ? ' data-sel="1"' : "") + ' style="left:' + xPct(p[0]).toFixed(2) + "%;top:" + yPct(p[1]).toFixed(2) + '%" aria-label="' + FT("نقطه") + " " + (i + 1) + ": " + pc(p[0]) + "°C · " + pc(p[1]) + '%"></button>';
        }).join("");
        return '<div class="onyx-fan-chart" dir="ltr"><div class="onyx-fan-plot"' + (readOnly ? "" : ' data-fcg="' + x(fan.id) + '"') + ' role="group" aria-label="' + FT("نمودار منحنی فن") + '">' + grid + svg + now + dots + "</div></div>";
    }

    function presetSeg(fan) {
        var s = fan.settings || {};
        var opts = [
            { v: "silent", label: presetIcon("silent") + "<span>" + FT("سایلنت") + "</span>" },
            { v: "balanced", label: presetIcon("balanced") + "<span>" + FT("متعادل") + "</span>" },
            { v: "cool", label: presetIcon("cool") + "<span>" + FT("خنک") + "</span>" },
            { v: "custom", label: presetIcon("custom") + "<span>" + FT("سفارشی") + "</span>" }
        ];
        if (fan.role === "gpu") {
            opts.unshift({ v: "smart", label: presetIcon("smart") + "<span>" + FT("هوشمند") + "</span>" });
        }
        var active = fan.locked ? "smart" : (s.preset || "custom");
        return '<div class="onyx-fan-preset-bar"><span style="' + lbl + '">' + FT("پیش‌تنظیم") + ":</span>"
            + '<div class="onyx-fan-preset-seg">' + t.seg("fcPreset:" + x(fan.id), opts, active, { sm: true, w: "100%" }) + "</div></div>";
    }

    function modeArea(fan) {
        var s = fan.settings;
        return '<div class="onyx-fan-mode-body">'
            + (s.mode === "linear" ? linRows(fan) : s.mode === "fixed" ? fixedArea(fan) : curveChart(fan) + chartHint() + editPointsBtn(fan))
            + "</div>";
    }

    function chartHint() {
        return '<div class="onyx-fan-chart-hint">' + FT("برای افزودن نقطه روی نمودار کلیک کنید؛ برای حذف، روی نقطه کلیک راست کنید.") + "</div>";
    }

    function editPointsBtn(fan) {
        return '<div class="onyx-fan-edit-points"><button type="button" class="fcbtn" data-act="fcPts" data-key="' + x(fan.id) + '" style="' + btn + '">' + FT("ویرایش نقاط") + "</button></div>";
    }

    function validateDraft(pts) {
        if (!pts || pts.length < 2) { return FT("حداقل ۲ نقطه لازم است."); }
        if (pts.length > 12) { return FT("حداکثر ۱۲ نقطه مجاز است."); }
        for (var i = 0; i < pts.length; i++) {
            var tt = Number(pts[i][0]), pp = Number(pts[i][1]);
            if (!isFinite(tt) || tt < 15 || tt > 120) { return FT("دمای هر نقطه باید بین ۱۵ تا ۱۲۰ باشد."); }
            if (!isFinite(pp) || pp < 0 || pp > 100) { return FT("دور هر نقطه باید بین ۰ تا ۱۰۰ باشد."); }
        }
        var sorted = pts.slice().sort(function (a, b) { return a[0] - b[0]; });
        for (var j = 1; j < sorted.length; j++) {
            if (sorted[j][0] - sorted[j - 1][0] < 1) { return FT("دمای نقاط باید حداقل ۱ درجه فاصله داشته باشد."); }
        }
        return "";
    }

    function ptsModal() {
        if (!ptsOpen) { return ""; }
        var fan = localFan(ptsOpen);
        if (!fan) { ptsOpen = null; return ""; }
        var rows = ptsDraft.map(function (p, i) {
            return '<div class="onyx-fan-point">'
                + '<span class="onyx-fan-point-n" aria-hidden="true">' + (i + 1) + "</span>"
                + '<label class="onyx-fan-draft-field">' + FT("دما") + '<span><input type="number" dir="ltr" step="0.5" min="15" max="120" data-draft-t="' + i + '" aria-label="' + FT("دمای نقطه") + " " + (i + 1) + '" value="' + (isFinite(p[0]) ? pc(p[0]) : "") + '"><i>°C</i></span></label>'
                + '<span class="onyx-fan-point-arrow">→</span>'
                + '<label class="onyx-fan-draft-field">' + FT("دور فن") + '<span><input type="number" dir="ltr" step="1" min="0" max="100" data-draft-p="' + i + '" aria-label="' + FT("درصد نقطه") + " " + (i + 1) + '" value="' + (isFinite(p[1]) ? pc(p[1]) : "") + '"><i>%</i></span></label>'
                + '<button type="button" class="onyx-fan-point-del" data-act="fcPtDel" data-key="' + i + '" aria-label="' + FT("حذف نقطه") + " " + (i + 1) + '"' + (ptsDraft.length <= 2 ? " disabled" : "") + ">×</button>"
                + "</div>";
        }).join("");
        var below = fan.floor != null && ptsDraft.some(function (p) { return Number(p[1]) < fan.floor; });
        return '<div class="onyx-fan-modal-bg" data-act="fcPtsBg"><div class="onyx-fan-modal onyx-fan-pts-modal" role="dialog" aria-modal="true" aria-label="' + FT("ویرایش نقاط") + '" data-act="fcPtsStop">'
            + '<div class="onyx-fan-modal-head"><b>' + FT("ویرایش نقاط") + '</b><button type="button" class="onyx-fan-x" data-act="fcPtsClose" aria-label="' + FT("بستن") + '">×</button></div>'
            + '<div class="onyx-fan-pts-list">' + rows + "</div>"
            + (ptsError ? '<div class="onyx-fan-pts-error" role="alert">' + x(ptsError) + "</div>" : "")
            + (below ? '<div class="onyx-fan-note">' + FT("نقاط زیر کف ایمنی هنگام اعمال به حداقل مجاز محدود می‌شوند.") + "</div>" : "")
            + '<div class="onyx-fan-pts-foot">'
            + '<button type="button" class="onyx-fan-chip" data-act="fcPtDraftAdd">+ ' + FT("افزودن نقطه") + "</button>"
            + '<span class="onyx-fan-note" style="flex:1;min-width:120px;">' + FT("حداقل ۲ و حداکثر ۱۲ نقطه؛ دما بین ۱۵ تا ۱۲۰ درجه") + "</span>"
            + '<button type="button" class="fcbtn" data-act="fcPtsCancel" style="' + btn + '">' + FT("انصراف") + "</button>"
            + '<button type="button" class="fcbtn" data-act="fcPtsApply" style="' + btnP + '">' + FT("اعمال") + "</button>"
            + "</div></div></div>";
    }

    function linRows(fan) {
        var s = fan.settings;
        return '<div style="margin-top:4px;display:flex;gap:12px;flex-wrap:wrap;align-items:center;">'
            + '<label style="' + lbl + '">' + FT("شروع از") + ' <input type="number" data-fcin="minTemp" aria-label="' + FT("شروع از") + '" value="' + pc(s.minTemp) + '" style="' + inp + '"> °C</label>'
            + '<label style="' + lbl + '">' + FT("در") + ' <input type="number" data-fcin="minPct" aria-label="' + FT("در") + '" value="' + pc(s.minPct) + '" style="' + inp + '"> %</label>'
            + '<label style="' + lbl + '">' + FT("حداکثر در") + ' <input type="number" data-fcin="maxTemp" aria-label="' + FT("حداکثر در") + '" value="' + pc(s.maxTemp) + '" style="' + inp + '"> °C</label>'
            + '<label style="' + lbl + '"><input type="number" data-fcin="maxPct" aria-label="' + FT("حداکثر دور") + '" value="' + pc(s.maxPct) + '" style="' + inp + '"> %</label>'
            + '<button type="button" class="fcbtn" data-act="fcLinSave" data-key="' + x(fan.id) + '" style="' + btnP + '">' + FT("اعمال خطی") + "</button></div>";
    }
    function fixedArea(fan) {
        var v = fan.settings.fixedPct == null ? 50 : Math.round(fan.settings.fixedPct);
        return '<div style="margin-top:4px;"><div style="display:flex;align-items:center;gap:12px;flex-wrap:wrap;">'
            + '<input type="range" min="0" max="100" step="1" value="' + v + '" data-fcin="fixedRange" aria-label="' + FT("دور ثابت") + '" style="flex:1;min-width:140px;accent-color:var(--gc-violet);cursor:pointer;">'
            + '<input type="number" min="0" max="100" value="' + v + '" data-fcin="fixedPct" aria-label="' + FT("دور ثابت") + '" style="' + inp + 'width:60px;">'
            + '<span style="' + lbl + '">%</span><b data-fxbig style="font-size:16px;font-weight:800;color:var(--gc-violet);min-width:48px;text-align:center;font-family:var(--font-latin);">' + v + '%</b></div>'
            + '<div style="' + lbl + 'margin-top:6px;">' + FT("سرعت ثابت مستقل از دما حفظ می‌شود") + "</div></div>";
    }

    function timingArea(fan) {
        var s = fan.settings;
        function cell(label, field, value, unit, max, act) {
            return '<div class="onyx-fan-delay">'
                + "<span>" + FT(label) + "</span>"
                + '<span class="onyx-fan-delay-step">'
                + '<button type="button" data-act="' + act + '" data-fan="' + x(fan.id) + '" data-field="' + field + '" data-dir="-1" aria-label="' + FT("کاهش") + '"' + (value <= 0 ? " disabled" : "") + ">−</button>"
                + "<output>" + pc(value) + " " + unit + "</output>"
                + '<button type="button" data-act="' + act + '" data-fan="' + x(fan.id) + '" data-field="' + field + '" data-dir="1" aria-label="' + FT("افزایش") + '"' + (value >= max ? " disabled" : "") + ">+</button></span></div>";
        }
        return '<div class="onyx-fan-timing" role="group" aria-label="' + FT("زمان‌بندی فن") + '">'
            + cell("زمان واکنش", "response", s.response, "s", 5, "fcResp")
            + cell("مدت افزایش", "up", s.spinUp == null ? 12 : s.spinUp, "s", 100, "fcSpin")
            + cell("مدت کاهش", "down", s.spinDown == null ? 6 : s.spinDown, "s", 100, "fcSpin")
            + "</div>";
    }

    function numField(key, label, value, min, max, unit, placeholder) {
        return '<label class="onyx-fan-field">' + FT(label) + '<span><input type="number" data-fcin="' + key + '" aria-label="' + FT(label) + '" min="' + min + '" max="' + max + '" value="' + pc(value) + '"' + (placeholder ? ' placeholder="' + FT(placeholder) + '"' : "") + ">" + (unit ? "<i>" + unit + "</i>" : "") + "</span></label>";
    }
    function stopReason(fan) {
        if (fan.role === "pump") { return "پمپ هرگز متوقف نمی‌شود و حداقل ۳۰٪ می‌ماند."; }
        if (!fan.canStop) { return "این فن توقف نرم‌افزاری را پشتیبانی نمی‌کند."; }
        if (!fan.calibrated) { return "برای فعال کردن توقف، ابتدا فن را کالیبره کنید."; }
        if (!fan.stopObserved) { return "در کالیبراسیون، توقف فن مشاهده نشد."; }
        return "";
    }
    function calibrationArea(fan) {
        if (fan.calibrating) {
            var pct = fan.calTotal ? Math.round(fan.calStep / fan.calTotal * 100) : 0;
            return '<section class="onyx-fan-cal"><div class="onyx-fan-cal-head">' + FT("در حال کالیبراسیون") + " · " + fan.calStep + "/" + fan.calTotal + " · " + pc(fan.calDuty) + "%</div>"
                + '<div class="onyx-fan-bar" role="progressbar" aria-valuemin="0" aria-valuemax="100" aria-valuenow="' + pct + '"><i style="width:' + pct + '%"></i></div>'
                + '<button type="button" class="fcbtn" data-act="fcCalCancel" data-key="' + x(fan.id) + '" style="' + btn + '">' + FT("لغو کالیبراسیون") + "</button></section>";
        }
        var calLabels = {
            "cancelled": "لغو شد", "write-failed": "نوشتن ناموفق بود", "no-tachometer": "دورسنج پاسخ نداد",
            "did-not-start": "فن دوباره شروع نشد", "inconclusive": "نتیجه ناپایدار بود",
            "high-start": "شروع فقط در دور بالا تأیید شد", "invalid": "کالیبراسیون ذخیره‌شده نامعتبر بود", "reset": "بازنشانی شد"
        };
        var status = calLabels[fan.calStatus] ? " · " + FT(calLabels[fan.calStatus]) : "";
        var kept = fan.calibrated && fan.calStatus && fan.calStatus !== "done" && fan.calStatus !== "reset" ? " · " + FT("کالیبراسیون قبلی حفظ شد") : "";
        if (!fan.calibrated) {
            return '<section class="onyx-fan-cal"><button type="button" class="fcbtn" data-act="fcCal" data-key="' + x(fan.id) + '"' + (fan.locked ? " disabled" : "") + ' style="' + btn + '">' + FT("کالیبره کردن") + '</button>'
                + '<span class="onyx-fan-note">' + FT("کالیبره نشده") + status + "</span></section>";
        }
        var startVal = fan.settings.startPct >= 0 ? fan.settings.startPct : fan.startDuty;
        var stopVal = fan.settings.stopPct >= 0 ? fan.settings.stopPct : fan.stopDuty;
        var stopAvailable = fan.canStop && fan.stopObserved && fan.role !== "pump";
        function calCell(label, field, value) {
            return '<div class="onyx-fan-delay"><span>' + FT(label) + '</span><span class="onyx-fan-delay-step">'
                + '<button type="button" data-act="fcCalStep" data-fan="' + x(fan.id) + '" data-field="' + field + '" data-dir="-1" aria-label="' + FT("کاهش") + '"' + (value <= 0 ? " disabled" : "") + ">−</button>"
                + '<input type="number" dir="ltr" min="0" max="100" step="1" data-fcin="' + field + 'Pct" value="' + pc(value) + '" aria-label="' + FT(label) + '">'
                + '<button type="button" data-act="fcCalStep" data-fan="' + x(fan.id) + '" data-field="' + field + '" data-dir="1" aria-label="' + FT("افزایش") + '"' + (value >= 100 ? " disabled" : "") + ">+</button></span></div>";
        }
        return '<section class="onyx-fan-cal onyx-fan-cal-live">'
            + '<div class="onyx-fan-cal-head"><b class="onyx-fan-cal-ok">' + FT("کالیبره شد") + ' ✓</b>' + status + kept + "</div>"
            + '<div class="onyx-fan-timing onyx-fan-cal-values">'
            + calCell("شروع", "start", startVal)
            + calCell("توقف", "stop", stopVal)
            + "</div>"
            + (stopAvailable
                ? '<label class="onyx-fan-check"><input type="checkbox" data-fcin="allowStop"' + (fan.settings.allowStop ? " checked" : "") + "> " + FT("اجازه توقف فن") + "</label>"
                : '<div class="onyx-fan-note">' + FT(stopReason(fan)) + "</div>")
            + '<div class="onyx-fan-note">' + FT("شروع فقط برای راه‌اندازی فن متوقف‌شده استفاده می‌شود؛ توقف کمترین دوری است که فن در حال چرخش می‌ماند.") + "</div>"
            + '<button type="button" class="fcbtn" data-act="fcCalReset" data-key="' + x(fan.id) + '" style="' + btn + '">' + FT("بازنشانی کالیبراسیون") + "</button>"
            + "</section>";
    }
    function aioBox(fan) {
        if (!fan.aio) { return ""; }
        var conf = fan.aio === "confirmed";
        var active = (ident[fan.id] || 0) > Date.now() || fan.identifying === true;
        return '<div class="onyx-fan-aio" style="border:1px solid ' + (conf ? "rgba(var(--gc-blue-rgb),.45);background:rgba(var(--gc-blue-rgb),.07);" : "rgba(var(--gc-warning-rgb),.4);background:rgba(var(--gc-warning-rgb),.06);") + '">'
            + '<b style="color:' + (conf ? "var(--gc-blue)" : "var(--gc-warning)") + ';">' + (conf ? FT("این خروجی هدر پمپ/واترکولینگ است") : FT("احتمال اتصال به AIO")) + "</b>" + (fan.aioreason ? " — " + x(fan.aioreason) : "")
            + (active ? '<div style="color:var(--gc-blue);font-weight:700;">' + FT("در حال ۷ ثانیه با حداکثر سرعت") + "</div>" : "")
            + '<div><b>' + FT("راهنمای شناسایی فن‌های AIO") + ":</b> " + FT("اگر تغییری در صدا یا دور فن حس نکردید، این فن احتمالاً بخشی از سیستم خنک‌کننده آب است؛ چرخش پروانه را کنار کیس یا از پنل شیشه‌ای بررسی کنید، یا هدر اتصال را با دفترچه مادربورد تطبیق دهید.") + "</div></div>";
    }
    function identBtn(fan) {
        var until = ident[fan.id] || 0, rem = Math.ceil((until - Date.now()) / 1000), act = fan.identifying === true || rem > 0;
        if (act && rem <= 0) { rem = 1; }
        var st = btn + "flex:none;padding:0 10px;color:var(--gc-violet);border-color:rgba(var(--gc-violet-rgb),.55);" + (act ? "background:rgba(var(--gc-violet-rgb),.14);animation:gcPulse 1s ease-in-out infinite;" : "");
        return act
            ? '<button type="button" class="fcbtn" data-act="fcIdentifyStop" data-key="' + x(fan.id) + '" style="' + st + '">■ ' + FT("توقف") + "</button>"
            : '<button type="button" class="fcbtn" data-act="fcIdentify" data-key="' + x(fan.id) + '" style="' + st + '">◑ ' + FT("شناسایی") + "</button>";
    }

    function lockOv(fan) {
        if (!fan.locked) { return ""; }
        var scan = fan.owner === "TemporarilySuspended";
        var smart = fan.owner === "SmartFanCurve";
        return '<div class="onyx-fan-ownbanner" role="status">'
            + '<svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="var(--gc-warning)" stroke-width="2" stroke-linecap="round" aria-hidden="true"><rect x="4" y="11" width="16" height="10" rx="2"/><path d="M8 11V7a4 4 0 0 1 8 0v4"/></svg>'
            + '<div class="onyx-fan-ownbanner-text"><b>' + (scan ? FT("در حال استفاده توسط اسکن تیون گرافیک") : smart ? FT("کرو فن هوشمند کنترل این فن را در اختیار دارد") : FT("کنترل سخت‌افزار در اختیار برنامه دیگری است")) + "</b>"
            + '<span>' + (scan ? FT("بعد از پایان اسکن خودکار آزاد می‌شود") : FT("تنظیمات شما ذخیره می‌شود و پس از آزاد شدن کنترل اعمال می‌شود.")) + "</span></div>"
            + '<button type="button" class="fcbtn" data-act="fcOpenTuning" style="' + btn + 'height:28px;">' + FT("باز کردن تیون گرافیک") + "</button></div>";
    }

    function smartProfileLabel(key) {
        if (key === "silent") { return FT("سایلنت"); }
        if (key === "balanced") { return FT("متعادل"); }
        if (key === "cool") { return FT("خنک"); }
        return key || "—";
    }

    function smartPanel(fan) {
        var sm = fan.smart || {};
        var curve = (sm.curve || []).map(function (p) { return [p[0], p[1]]; });
        var previewFan = {
            id: "smart-" + fan.id, role: "gpu",
            settings: { curve: curve, source: fan.settings.source, mode: "curve", allowStop: false },
            floor: sm.min || 0, cap: 100
        };
        return '<main class="onyx-fan-detail onyx-fan-smart" role="group" aria-label="' + x(fan.name) + '">'
            + '<div class="onyx-fan-detail-head"><div class="onyx-fan-detail-id">' + gauge(fan.duty)
            + '<div><div class="onyx-fan-title-row"><span class="onyx-fan-role">' + roleIcon("gpu") + '</span><span class="onyx-fan-name" style="cursor:default">' + x(fan.name) + "</span></div>"
            + '<div class="onyx-fan-badges">' + badge(FT("هوشمند"), "pump") + (sm.profile ? badge(smartProfileLabel(sm.profile), "shared") : "") + LOCK_BADGE + "</div>"
            + '<div class="onyx-fan-readouts"><span><b>' + (fan.rpm == null ? "—" : Math.round(fan.rpm)) + "</b> RPM</span><span><b>" + (fan.reportedDuty == null ? "—" : Math.round(fan.reportedDuty) + "%") + "</b> " + FT("گزارش‌شده") + "</span></div>"
            + "</div></div></div>"
            + '<section class="onyx-fan-smart-body">'
            + '<div class="onyx-fan-smart-head"><b>' + FT("کرو فن هوشمند") + '</b><span>' + FT("این پروفایل در تیون گرافیک انتخاب شده است") + "</span></div>"
            + (sm.active ? curveChart(previewFan, true) : '<div class="onyx-fan-note">' + FT("کرو فن هوشمند برای این کارت فعال نیست.") + "</div>")
            + '<div class="onyx-fan-smart-profiles" role="group" aria-label="' + FT("پروفایل") + '">'
            + ["silent", "balanced", "cool"].map(function (k) {
                return '<span class="onyx-fan-chip' + (sm.profile === k ? " on" : "") + '" aria-current="' + (sm.profile === k ? "true" : "false") + '">' + smartProfileLabel(k) + "</span>";
            }).join("")
            + "</div>"
            + '<div class="onyx-fan-note">' + FT("انتخاب پروفایل در تیون گرافیک انجام می‌شود و هر دو بخش از یک پروفایل استفاده می‌کنند.") + "</div>"
            + '<button type="button" class="fcbtn" data-act="fcOpenTuning" style="' + btnP + 'align-self:flex-start;">' + FT("باز کردن تیون گرافیک") + "</button>"
            + "</section></main>";
    }

    function detail(fan) {
        if (!fan) {
            return '<main class="onyx-fan-detail"><div class="onyx-fan-empty">' + FT("فن قابل کنترلی پیدا نشد. با «اسکن مجدد» دوباره تلاش کنید.") + "</div></main>";
        }
        if (!fan.canControl) {
            return '<main class="onyx-fan-detail" role="group" aria-label="' + x(fan.name) + '">'
                + '<div class="onyx-fan-detail-head"><div class="onyx-fan-detail-id">' + gauge(fan.duty)
                + '<div><div class="onyx-fan-name" style="cursor:default">' + x(fan.name) + "</div>"
                + '<div class="onyx-fan-badges">' + badge(FT("قابل کنترل نیست")) + sharedBadge(fan) + "</div>"
                + '<div class="onyx-fan-readouts"><span><b>' + (fan.rpm == null ? "—" : Math.round(fan.rpm)) + "</b> RPM</span><span>" + FT("فقط پایش") + "</span></div></div></div></div></main>";
        }
        if (fan.locked && fan.owner === "SmartFanCurve" && fan.smart && fan.smart.active) {
            return smartPanel(fan);
        }
        var s = fan.settings || {};
        var head = '<div class="onyx-fan-detail-head">'
            + '<div class="onyx-fan-detail-id">' + gauge(fan.duty)
            + "<div>" + (renameId === fan.id
                ? '<span class="onyx-fan-rename"><input id="onyx-fcname-in" value="' + x(fan.name) + '" maxlength="60" aria-label="' + FT("نام فن") + '" style="' + inp + 'width:180px;">'
                  + '<button type="button" class="fcbtn" data-act="fcNameSave" data-key="' + x(fan.id) + '" style="' + btnP + 'height:28px;">' + FT("ذخیره") + "</button>"
                  + '<button type="button" class="fcbtn" data-act="fcNameCancel" style="' + btn + 'height:28px;">' + FT("انصراف") + "</button></span>"
                : '<div class="onyx-fan-title-row"><span class="onyx-fan-role">' + roleIcon(fan.role) + '</span><button type="button" class="onyx-fan-name" data-act="fcNameEdit" data-key="' + x(fan.id) + '" title="' + FT("برای تغییر نام دوباره کلیک کنید") + '">' + x(fan.name) + "</button></div>")
            + '<div class="onyx-fan-badges">' + roleBadge(fan) + aioBadge(fan) + sharedBadge(fan) + (fan.locked ? LOCK_BADGE : "") + pendingBadge(fan) + errorBadge(fan)
            + '<span class="onyx-fan-badge group">' + x(fan.group || "") + "</span></div>"
            + '<div class="onyx-fan-readouts"><span><b>' + (fan.rpm == null ? "—" : Math.round(fan.rpm)) + "</b> RPM</span><span><b>" + (fan.reportedDuty == null ? "—" : Math.round(fan.reportedDuty) + "%") + "</b> " + FT("گزارش‌شده") + "</span>"
            + (fan.tachRpms && fan.tachRpms.length > 1 ? "<span>" + FT("دورهای این کانال") + ": " + fan.tachRpms.map(function (r) { return Math.round(r); }).join(" · ") + " RPM</span>" : "") + "</div></div></div>"
            + '<div class="onyx-fan-detail-actions">' + (fan.locked ? "" : identBtn(fan))
            + '<button type="button" class="fcbtn" data-act="fcMoveUp" data-key="' + x(fan.id) + '" aria-label="' + FT("انتقال به بالا") + '" title="' + FT("انتقال به بالا") + '" style="' + btn + 'height:28px;padding:0 8px;">↑</button>'
            + '<button type="button" class="fcbtn" data-act="fcMoveDown" data-key="' + x(fan.id) + '" aria-label="' + FT("انتقال به پایین") + '" title="' + FT("انتقال به پایین") + '" style="' + btn + 'height:28px;padding:0 8px;">↓</button>'
            + '<button type="button" class="fcbtn" data-act="fcHide" data-key="' + x(fan.id) + '" aria-label="' + FT("پنهان کردن این فن") + '" title="' + FT("پنهان کردن این فن") + '" style="' + btn + 'height:28px;padding:0 8px;">◌</button>'
            + sw(!!s.enabled, "fcEnable", fan.id, false, FT("کنترل") + " " + fan.name) + "</div></div>";

        var modes = s.preset === "custom"
            ? '<div class="onyx-fan-modes"><span style="' + lbl + '">' + FT("نوع منحنی") + ":</span>"
              + t.seg("fcMode:" + x(fan.id), [{ v: "curve", label: FT("منحنی") }, { v: "linear", label: FT("خطی") }, { v: "fixed", label: FT("دور ثابت") }], s.mode, { sm: true }) + "</div>"
            : "";
        var required = (fan.required || []).length
            ? '<div class="onyx-fan-note">' + FT("این کنترلر مشترک است؛ برای اعمال هماهنگ، خروجی‌های مرتبط را هم در نظر بگیرید:") + " " + fan.required.map(function (id) { var r = localFan(id); return r ? x(r.name) : ""; }).join("، ") + "</div>"
            : "";
        var body = head
            + (fan.locked ? lockOv(fan) : "")
            + (fan.pending ? '<div class="onyx-fan-fanapply" role="status"><span>' + FT("این فن تغییرات اعمال‌نشده دارد") + "</span>"
                + '<button type="button" class="fcbtn" data-act="fcApplyFan" data-key="' + x(fan.id) + '" style="' + btnP + 'height:26px;">' + FT("اعمال") + "</button>"
                + '<button type="button" class="fcbtn" data-act="fcRevertFan" data-key="' + x(fan.id) + '" style="' + btn + 'height:26px;">' + FT("بازگردانی") + "</button></div>" : "")
            + sensorPicker(fan) + presetSeg(fan) + modes + required
            + '<div class="onyx-fan-section">' + modeArea(fan) + "</div>"
            + timingArea(fan)
            + calibrationArea(fan)
            + aioBox(fan);
        return '<main class="onyx-fan-detail" role="group" aria-label="' + x(fan.name) + '">' + body + "</main>";
    }

    function sourceGroups() {
        var groups = {}, order = [], flat = [];
        (S.sources || []).forEach(function (o) {
            var g = o.group || "";
            if (!groups[g]) { groups[g] = []; order.push(g); }
            groups[g].push(o);
            flat.push(o);
        });
        return { groups: groups, order: order, flat: flat };
    }

    function sensorPicker(fan) {
        var sg = sourceGroups();
        var selected = srcById(fan.settings.source);
        var open = sourceOpenFor === fan.id;
        var hi = open ? clamp(sourceHighlight, 0, Math.max(0, sg.flat.length - 1)) : -1;
        var pop = open ? '<div class="onyx-fan-src-pop" id="onyx-fan-src-list-' + x(fan.id) + '" role="listbox" aria-label="' + FT("منبع دما") + '">'
            + sg.order.map(function (g) {
                return '<div class="onyx-fan-src-group" role="group" aria-label="' + x(g || FT("سایر")) + '">'
                    + '<div class="onyx-fan-src-group-label">' + x(g || FT("سایر")) + "</div>"
                    + sg.groups[g].map(function (o) {
                        var idx = sg.flat.indexOf(o);
                        return '<button type="button" role="option" id="onyx-fan-src-opt-' + idx + '" aria-selected="' + (o.id === fan.settings.source ? "true" : "false") + '" class="onyx-fan-src-opt' + (idx === hi ? " hi" : "") + (o.id === fan.settings.source ? " sel" : "") + (o.valid ? "" : " bad") + '" data-act="fcSourcePick" data-key="' + x(o.id) + '" data-fan="' + x(fan.id) + '">'
                            + '<span class="onyx-fan-src-name">' + x(o.name) + "</span>"
                            + '<span class="onyx-fan-src-val">' + (o.value != null ? Math.round(o.value) + "°C" : "—") + "</span>"
                            + (o.valid ? "" : '<span class="onyx-fan-src-bad">' + FT("نامعتبر") + "</span>")
                            + "</button>";
                    }).join("") + "</div>";
            }).join("") + "</div>" : "";
        return '<div class="onyx-fan-source" data-src-root="' + x(fan.id) + '">'
            + '<span class="onyx-fan-source-label">' + FT("منبع دما") + "</span>"
            + '<button type="button" id="onyx-fan-src-' + x(fan.id) + '" class="onyx-fan-src-trigger" role="combobox" aria-haspopup="listbox" aria-expanded="' + (open ? "true" : "false") + '" aria-controls="onyx-fan-src-list-' + x(fan.id) + '"' + (open && hi >= 0 ? ' aria-activedescendant="onyx-fan-src-opt-' + hi + '"' : "") + ' data-act="fcSourceOpen" data-key="' + x(fan.id) + '">'
            + '<span class="onyx-fan-src-current">' + (selected ? x(selected.name) : "—") + "</span>"
            + (selected && selected.value != null ? '<span class="onyx-fan-src-current-val">' + Math.round(selected.value) + "°C</span>" : "")
            + '<svg class="onyx-fan-src-chevron" width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round" aria-hidden="true"><path d="m6 9 6 6 6-6"/></svg></button>'
            + (!fan.sourceValid ? '<span class="onyx-fan-warn">' + FT("منبع دما نامعتبر است؛ از منبع جایگزین استفاده می‌شود") + "</span>" : "")
            + pop + "</div>";
    }

    function gauge(duty) {
        var d = duty == null ? null : clamp(Math.round(duty), 0, 100);
        return '<span class="onyx-fan-gauge" data-duty="' + (d == null ? "" : d) + '" role="img" aria-label="' + FT("دور فن") + ' ' + (d == null ? "—" : d + "%") + '">'
            + '<svg viewBox="0 0 68 44" fill="none" stroke-linecap="round" aria-hidden="true">'
            + '<path d="M8 38A26 26 0 0 1 60 38" stroke="var(--gc-hairline-strong)" stroke-width="4"/>'
            + '<path d="M8 38A26 26 0 0 1 60 38" stroke="var(--gc-violet)" stroke-width="5" pathLength="100" stroke-dasharray="' + (d || 0) + ' 101" opacity="' + (d ? 0.95 : 0) + '"/>'
            + '</svg><b>' + (d == null ? "—" : d + "%") + "</b></span>";
    }

    function badge(text, kind, title) {
        return '<span class="onyx-fan-badge' + (kind ? " " + kind : "") + '"' + (title ? ' title="' + x(title) + '"' : "") + ">" + text + "</span>";
    }
    var LOCK_BADGE = '<span class="onyx-fan-badge pending">' + FT("قفل‌شده") + "</span>";

    function roleBadge(fan) {
        if (fan.role === "pump") { return badge(FT("پمپ"), "pump"); }
        if (fan.role === "cpu") { return badge("CPU", ""); }
        if (fan.role === "gpu") { return badge("GPU", ""); }
        return "";
    }
    function sharedBadge(fan) {
        return fan.shared > 1 ? badge(FT("مشترک") + " · " + fan.shared, "shared", FT("کنترل مشترک")) : "";
    }
    function pendingBadge(fan) { return fan.pending ? badge(FT("در انتظار اعمال"), "pending") : ""; }
    function errorBadge(fan) {
        if (!fan.lastError) { return ""; }
        var why = fan.lastError === "write-failed" ? FT("نوشتن بر روی سخت‌افزار ناموفق بود")
            : fan.lastError === "no-tachometer" ? FT("دورسنج پاسخ نداد")
            : fan.lastError === "did-not-start" ? FT("فن پس از توقف دوباره شروع نشد")
            : fan.lastError === "inconclusive" ? FT("نتیجه کالیبراسیون ناپایدار بود")
            : fan.lastError === "high-start" ? FT("شروع فن فقط در دور بالا تأیید شد")
            : fan.lastError === "cal-invalid" ? FT("کالیبراسیون ذخیره‌شده نامعتبر بود و نادیده گرفته شد")
            : fan.lastError === "plan-restored" ? FT("تنظیمات قبلی بازگردانده شد")
            : fan.lastError === "confirm-pending" ? FT("در انتظار تأیید سخت‌افزار")
            : fan.lastError;
        return badge(FT("خطا"), "error", why);
    }
    function aioBadge(fan) {
        if (fan.aio === "confirmed") { return badge("AIO · " + FT("پمپ"), "pump"); }
        if (fan.aio === "suspect") { return badge("AIO؟", "pending"); }
        return "";
    }

    function rotor(rpm, size) {
        var sec = rpm && rpm > 0 ? Math.max(0.35, Math.min(8, 2400 / rpm)) : 0;
        return '<span class="onyx-fan-rotor" aria-hidden="true" style="--onyx-fan-spin:' + (sec ? sec + "s" : "0s") + ';animation-play-state:' + (sec ? "running" : "paused") + ';width:' + (size || 26) + 'px;height:' + (size || 26) + 'px;">'
            + '<svg viewBox="0 0 48 48" fill="currentColor">'
            + [0, 1, 2, 3, 4, 5].map(function (i) { return '<path transform="rotate(' + (i * 60) + ' 24 24)" d="M23 20 Q14 12 20 6 Q25 2 32 7 Q26 12 26 20 Z"/>'; }).join("")
            + '<circle cx="24" cy="24" r="4.5"/></svg></span>';
    }

    function hero() {
        var fans = (S.fans || []).filter(function (f) { return f.canControl; });
        var pending = fans.filter(function (f) { return f.pending; }).length;
        return '<section class="onyx-fan-hero" data-on="' + (S.engine ? "true" : "false") + '">'
            + '<div class="onyx-fan-hero-art" aria-hidden="true"><svg viewBox="-60 -60 120 120">'
            + '<defs><linearGradient id="onyxFanBlade" x1="0" y1="0" x2="1" y2="1"><stop stop-color="var(--gc-violet-ink2)"/><stop offset=".45" stop-color="var(--gc-violet-ink)"/><stop offset="1" stop-color="var(--gc-violet)"/></linearGradient></defs>'
            + '<circle r="54" fill="none" stroke="var(--gc-violet)" stroke-opacity=".35" stroke-dasharray="1 5" stroke-width="3"/>'
            + '<g class="onyx-fan-hero-blades" fill="url(#onyxFanBlade)">'
            + [0, 1, 2, 3, 4, 5, 6, 7].map(function (i) { return '<path transform="rotate(' + (i * 45) + ')" d="M-6-12Q-26-22-17-40Q-14-46 6-44Q-6-31 4-13Z"/>'; }).join("")
            + '</g><circle r="13" fill="var(--gc-surface)" stroke="var(--gc-violet-ink)"/><circle r="4.5" fill="var(--gc-violet-ink2)"/></svg></div>'
            + '<div class="onyx-fan-hero-main"><div class="onyx-fan-hero-title"><span>' + FT("کنترل فن") + "</span>"
            + sw(!!S.engine, "fcEngine", null, false, FT("موتور کنترل فن")) + "</div>"
            + '<div class="onyx-fan-hero-sub">' + fans.length + " " + FT("فن") + " · " + FT("پروفایل") + ": <b>" + x(F(S.active)) + "</b>"
            + (pending ? " · " + pending + " " + FT("در انتظار اعمال") : "") + "</div>"
            + aioChip()
            + '<div class="onyx-fan-hero-status" role="status" aria-live="polite">' + sessionText() + "</div></div>"
            + '<div class="onyx-fan-hero-tools">'
            + '<button type="button" class="fcbtn" data-act="fcProfileOpen" style="' + btn + '">' + FT("پروفایل‌ها") + "</button>"
            + '<button type="button" class="fcbtn" data-act="fcScan" style="' + btn + '">' + FT("اسکن مجدد") + "</button>"
            + (S.dirty ? '<button type="button" class="fcbtn" data-act="fcApply" style="' + btnP + '">' + FT("اعمال") + '</button><button type="button" class="fcbtn" data-act="fcRevert" style="' + btn + '">' + FT("بازگردانی") + "</button>" : "")
            + (S.session && S.session.state === "failed" ? '<button type="button" class="fcbtn" data-act="fcRestore" style="' + btnDanger + '">' + FT("بازگردانی") + "</button>" : "")
            + "</div></section>";
    }

    function aioChip() {
        if (!S || !S.aioDevice) { return ""; }
        var conf = !S.aioSuspect;
        return '<div class="onyx-fan-aio-chip" style="display:inline-flex;align-items:center;gap:6px;margin-top:6px;font-size:11px;font-weight:700;padding:3px 10px;border-radius:999px;border:1px solid ' + (conf ? "rgba(var(--gc-blue-rgb),.5);color:var(--gc-blue);background:rgba(var(--gc-blue-rgb),.08);" : "rgba(var(--gc-warning-rgb),.5);color:var(--gc-warning);background:rgba(var(--gc-warning-rgb),.07);") + '">' + (conf ? FT("خنک‌کننده آب (AIO) شناسایی شد") : FT("شواهد احتمالی خنک‌کننده آب")) + ": " + x(S.aioDevice) + "</div>";
    }

    function sessionText() {
        var st = S.session ? S.session.state : "idle";
        if (st === "confirming") { return FT("در حال تأیید تنظیمات روی سخت‌افزار…"); }
        if (st === "failed") { return FT("تأیید سخت‌افزار ناموفق بود؛ تنظیمات قبلی بازگردانده شد."); }
        if (st === "confirmed") { return FT("تنظیمات روی سخت‌افزار تأیید شد."); }
        return S.engine ? FT("موتور فعال") : FT("غیرفعال");
    }

    function rail(fans) {
        var groups = {}, order = [];
        fans.forEach(function (f) {
            var k = f.controller || "";
            if (!groups[k]) { groups[k] = []; order.push(k); }
            groups[k].push(f);
        });
        var hidden = (S.fans || []).filter(function (f) { return f.canControl && f.hidden; });
        return '<aside class="onyx-fan-rail" aria-label="' + FT("فن‌ها") + '">'
            + '<div class="onyx-fan-rail-head"><span>' + FT("فن‌ها") + " (" + fans.length + ")</span>"
            + (hidden.length ? '<button type="button" class="onyx-fan-link" data-act="fcUnhide">' + FT("نمایش پنهان‌ها") + " (" + hidden.length + ")</button>" : "") + "</div>"
            + '<div class="onyx-fan-rail-list" role="listbox" aria-label="' + FT("فن‌ها") + '">'
            + order.map(function (k) {
                return (k && order.length > 1 ? '<div class="onyx-fan-rail-group">' + x(k) + "</div>" : "")
                    + groups[k].map(function (f) {
                        var s = f.settings || {};
                        var on = selId === f.id;
                        return '<div class="onyx-fan-entry' + (on ? " on" : "") + '">'
                            + '<button type="button" role="option" aria-selected="' + (on ? "true" : "false") + '" data-act="fcSelect" data-key="' + x(f.id) + '" class="onyx-fan-entry-main" style="color:var(--gc-text);">'
                            + rotor(f.rpm, 24)
                            + '<span class="onyx-fan-entry-id"><b>' + x(f.name) + "</b><small>" + (f.rpm == null ? "—" : Math.round(f.rpm) + " RPM") + "</small></span>"
                            + (f.role === "pump" ? badge(FT("پمپ"), "pump") : "") + pendingBadge(f) + errorBadge(f)
                            + "</button>"
                            + sw(!!s.enabled, "fcEnable", f.id, f.locked && f.smart && f.smart.active, FT("کنترل") + " " + f.name)
                            + "</div>";
                    }).join("");
            }).join("")
            + "</div>"
            + (hidden.length ? '<div class="onyx-fan-rail-hidden">' + hidden.map(function (f) {
                return '<div class="onyx-fan-hidden-row"><span>' + x(f.name) + '</span><button type="button" class="onyx-fan-link" data-act="fcShow" data-key="' + x(f.id) + '">' + FT("نمایش") + "</button></div>";
            }).join("") + "</div>" : "")
            + "</aside>";
    }

    /* ---------- dialogs ---------- */
    function profileModal() {
        if (!profileOpen) { return ""; }
        function chip(p) {
            var on = p.name === S.active;
            return '<button type="button" class="onyx-fan-profile" data-act="fcProfile" data-key="' + x(p.name) + '" aria-pressed="' + (on ? "true" : "false") + '" style="' + (on ? btnP : btn) + '">' + x(F(p.name)) + "</button>";
        }
        var builtins = (S.profiles || []).filter(function (p) { return p.builtin; });
        var customs = (S.profiles || []).filter(function (p) { return !p.builtin; });
        var active = (S.profiles || []).filter(function (p) { return p.name === S.active; })[0];
        var custom = active && !active.builtin;
        return '<div class="onyx-fan-modal-bg" data-act="fcProfileBg">'
            + '<div class="onyx-fan-modal" role="dialog" aria-modal="true" aria-label="' + FT("پروفایل‌های فن") + '" data-act="fcProfileStop">'
            + '<div class="onyx-fan-modal-head"><b>' + FT("پروفایل‌های فن") + '</b><button type="button" class="onyx-fan-x" data-act="fcProfileClose" aria-label="' + FT("بستن") + '">×</button></div>'
            + '<div class="onyx-fan-profile-row">' + builtins.map(chip).join("") + "</div>"
            + '<div class="onyx-fan-divider" role="separator"></div>'
            + (customs.length ? '<div class="onyx-fan-section-label">' + FT("پروفایل‌های سفارشی") + '</div><div class="onyx-fan-profile-row custom">' + customs.map(chip).join("") + "</div>" : "")
            + '<div class="onyx-fan-section-label">' + FT("ذخیره پروفایل سفارشی") + "</div>"
            + '<div class="onyx-fan-save-row">'
            + '<input id="onyx-fcnewname" maxlength="40" value="' + x(saveNameDraft) + '" aria-label="' + FT("نام پروفایل") + '" placeholder="' + FT("نام پروفایل") + '" style="' + inp + 'flex:1;min-width:0;text-align:start;">'
            + '<button type="button" id="onyx-fc-save" class="fcbtn" data-act="fcSaveDo" style="' + btnP + '"' + (saveNameDraft.trim().length ? "" : " disabled") + ">" + FT("ذخیره") + "</button></div>"
            + (custom ? '<div class="onyx-fan-modal-row" style="justify-content:flex-end;">'
                + (renameOpen ? '<input id="onyx-fcrename" aria-label="' + FT("نام جدید") + '" placeholder="' + FT("نام جدید") + '" style="' + inp + 'width:140px;"><button type="button" class="fcbtn" data-act="fcRenameDo" style="' + btnP + '">' + FT("ثبت") + '</button><button type="button" class="fcbtn" data-act="fcRenameCancel" style="' + btn + '">' + FT("انصراف") + "</button>"
                    : '<button type="button" class="fcbtn" data-act="fcRenameBtn" style="' + btn + '">' + FT("تغییر نام") + "</button>")
                + '<button type="button" class="fcbtn" data-act="fcDeleteBtn" data-key="' + x(S.active) + '" style="' + btnDanger + '">' + FT("حذف") + "</button></div>" : "")
            + "</div></div>";
    }

    function copyModal() {
        if (!copyFrom) { return ""; }
        var src = localFan(copyFrom);
        if (!src) { copyFrom = null; return ""; }
        var targets = (S.fans || []).filter(function (f) { return f.canControl && f.id !== copyFrom; });
        return '<div class="onyx-fan-modal-bg" data-act="fcCopyBg"><div class="onyx-fan-modal" role="dialog" aria-modal="true" aria-label="' + FT("کپی تنظیمات") + '" data-act="fcCopyStop">'
            + '<div class="onyx-fan-modal-head"><b>' + FT("کپی تنظیمات") + " — " + x(src.name) + '</b><button type="button" class="onyx-fan-x" data-act="fcCopyCancel" aria-label="' + FT("بستن") + '">×</button></div>'
            + '<div class="onyx-fan-note">' + FT("منحنی، پیش‌تنظیم، منبع دما و زمان‌بندی کپی می‌شود؛ کالیبراسیون و هویت کنترلر کپی نمی‌شود.") + "</div>"
            + '<div class="onyx-fan-modal-row"><button type="button" class="onyx-fan-chip" data-act="fcCopyAll">' + FT("انتخاب همه") + '</button><button type="button" class="onyx-fan-chip" data-act="fcCopyNone">' + FT("هیچ‌کدام") + "</button></div>"
            + '<div class="onyx-fan-copy-list">'
            + targets.map(function (f) { return '<label class="onyx-fan-check"><input type="checkbox" data-copy-target="' + x(f.id) + '"> ' + x(f.name) + '<span class="onyx-fan-note">' + x(f.group || "") + "</span></label>"; }).join("")
            + "</div>"
            + '<div class="onyx-fan-modal-row" style="justify-content:flex-end;"><button type="button" id="onyx-fc-copy-go" class="fcbtn" data-act="fcCopyDo" style="' + btnP + '" disabled>' + FT("کپی") + '</button><button type="button" class="fcbtn" data-act="fcCopyCancel" style="' + btn + '">' + FT("انصراف") + "</button></div>"
            + "</div></div>";
    }

    function confirmModal() {
        if (!confirmAsk) { return ""; }
        return '<div class="onyx-fan-modal-bg"><div class="onyx-fan-modal" role="alertdialog" aria-modal="true" aria-label="' + FT("تأیید") + '">'
            + '<div class="onyx-fan-note" style="font-size:13px;">' + FT("تغییرات اعمال‌نشده حذف شوند؟") + "</div>"
            + '<div class="onyx-fan-modal-row" style="justify-content:flex-end;"><button type="button" class="fcbtn" data-act="fcConfirmYes" style="' + btnDanger + '">' + FT("بازگردانی") + '</button><button type="button" class="fcbtn" data-act="fcConfirmNo" style="' + btn + '">' + FT("انصراف") + "</button></div></div></div>";
    }

    function switchDialog() {
        if (!switchAsk) { return ""; }
        var leave = switchAsk.to.indexOf("__leave__:") === 0;
        return '<div class="onyx-fan-modal-bg"><div class="onyx-fan-modal" role="dialog" aria-modal="true" aria-label="' + (leave ? FT("خروج از کنترل فن") : FT("تغییر پروفایل")) + '">'
            + "<b>" + (leave ? FT("خروج از کنترل فن") : FT("تغییر پروفایل")) + "</b>"
            + '<div class="onyx-fan-note" style="margin:8px 0 12px;font-size:12.5px;">' + FT("تغییرات ذخیره‌نشده دارید. قبل از ادامه، چه می‌خواهید بکنید؟") + "</div>"
            + '<input id="onyx-fcswname" aria-label="' + FT("نام پروفایل") + '" placeholder="' + FT("نام پروفایل") + '" style="' + inp + 'width:180px;margin-bottom:12px;">'
            + '<div class="onyx-fan-modal-row" style="justify-content:flex-end;">'
            + '<button type="button" class="fcbtn" data-act="fcSwSave" style="' + btnP + '">' + FT("ذخیره و ادامه") + '</button>'
            + '<button type="button" class="fcbtn" data-act="fcSwDiscard" style="' + btnDanger + '">' + FT("حذف تغییرات") + '</button>'
            + '<button type="button" class="fcbtn" data-act="fcSwCancel" style="' + btn + '">' + FT("انصراف") + "</button></div></div></div>";
    }

    function introModal() {
        if (!intro) { return ""; }
        var conflicts = (S && S.conflicts) || [];
        var body = intro.scanning
            ? '<div style="text-align:center;padding:26px 0;"><div style="font-size:14px;font-weight:700;color:var(--gc-text);margin-bottom:8px;">' + FT("در حال شناسایی فن‌ها…") + '</div><div style="' + lbl + '">' + FT("لطفاً چند لحظه صبر کنید") + "</div></div>"
            : '<div class="onyx-fan-note" style="font-size:12.5px;margin-bottom:14px;">' + FT("با شروع این بخش، تمام فن‌های قابل شناسایی (کیس، مادربورد، کارت گرافیک) اسکن می‌شن. تا وقتی این قابلیت روشنه، کنترل فن‌ها دست ONYX هست.") + "</div>"
              + (conflicts.length ? '<div class="onyx-fan-warn-box">' + FT("برنامه‌های زیر پیدا شدن که ممکنه تداخل ایجاد کنن:") + " <b>" + x(conflicts.map(function (c) { return c.name; }).join("، ")) + '</b><label class="onyx-fan-check"><input type="checkbox" id="onyx-fcclose" checked> ' + FT("قبل از شروع، این برنامه‌ها بسته بشن") + "</label></div>" : "")
              + '<div class="onyx-fan-modal-row"><button type="button" class="fcbtn" data-act="fcStart" style="' + btnP + 'min-width:120px;height:36px;">' + FT("شروع") + '</button><button type="button" class="fcbtn" data-act="fcIntroClose" style="' + btn + '">' + FT("بعدا") + "</button></div>";
        return '<div class="onyx-fan-modal-bg"><div class="onyx-fan-modal" role="dialog" aria-modal="true" aria-label="' + FT("کنترل فن") + '">'
            + '<div class="onyx-fan-modal-head"><b>' + FT("کنترل فن") + '</b><span style="' + lbl + '">' + FT("شناسایی خودکار و مدیریت حرفه‌ای فن‌ها") + "</span></div>" + body + "</div></div>";
    }

    function toastBar() {
        if (!toast) { return ""; }
        return '<div class="onyx-fan-toast" data-tone="' + toast.tone + '" role="status" aria-live="polite">' + x(toast.msg) + "</div>";
    }

    /* ---------- page ---------- */
    var FC_CSS = '<style>'
        + '.onyx-fan-source{position:relative;display:flex;gap:10px;align-items:center;flex-wrap:wrap;}.onyx-fan-source-label{font-size:11.5px;color:var(--gc-text-mid);font-weight:600;}.onyx-fan-src-trigger{display:inline-flex;align-items:center;gap:8px;min-width:240px;max-width:100%;height:34px;padding:0 10px;border:1px solid var(--gc-hairline-strong);border-radius:var(--onyx-control-radius,8px);background:var(--gc-elevated);color:var(--gc-text);font-size:12.5px;font-family:inherit;font-weight:600;cursor:pointer;transition:border-color .15s,background .15s;}.onyx-fan-src-trigger:hover{border-color:var(--gc-violet);background:var(--gc-surface);}.onyx-fan-src-trigger:focus-visible{border-color:var(--gc-violet);outline:2px solid var(--gc-violet-dim);outline-offset:1px;}.onyx-fan-src-current{flex:1;min-width:0;overflow:hidden;text-overflow:ellipsis;white-space:nowrap;text-align:start;}.onyx-fan-src-current-val{font-family:var(--font-latin);color:var(--gc-text-mid);}.onyx-fan-src-chevron{flex:none;color:var(--gc-text-mid);}.onyx-fan-src-pop{position:absolute;top:calc(100% + 6px);inset-inline-start:0;z-index:20;width:min(420px,92vw);max-height:280px;overflow:auto;background:var(--gc-surface);border:1px solid var(--gc-hairline-strong);border-radius:var(--onyx-card-radius,12px);box-shadow:var(--gc-shadow-lg);padding:6px;}.onyx-fan-src-group-label{font-size:10px;font-weight:800;color:var(--gc-text-low);padding:8px 10px 4px;}.onyx-fan-src-opt{display:flex;align-items:center;gap:8px;width:100%;padding:7px 10px;border:1px solid transparent;border-radius:var(--onyx-control-radius,8px);background:none;color:var(--gc-text);font-size:12px;font-family:inherit;font-weight:600;cursor:pointer;text-align:start;}.onyx-fan-src-opt:hover,.onyx-fan-src-opt.hi{background:var(--gc-tint-1);border-color:var(--gc-hairline);}.onyx-fan-src-opt.sel{background:var(--gc-violet-dim);border-color:var(--gc-violet);}.onyx-fan-src-name{flex:1;min-width:0;overflow:hidden;text-overflow:ellipsis;white-space:nowrap;}.onyx-fan-src-val{font-family:var(--font-latin);color:var(--gc-text-mid);}.onyx-fan-src-bad{font-size:9px;font-weight:800;color:var(--gc-warning);}input[type=range]{accent-color:var(--gc-violet);}'
        + '.onyx-fan-page{display:flex;flex-direction:column;gap:14px;padding:20px 22px 26px;max-width:1500px;margin:auto;animation:ngRise .28s ease;}'
        + '.onyx-fan-hero{display:flex;align-items:center;gap:18px;padding:16px 20px;border:1px solid var(--gc-hairline);border-radius:var(--onyx-card-radius,14px);corner-shape:var(--onyx-card-corner,round);background:linear-gradient(120deg,rgba(var(--gc-violet-rgb),.12),transparent 55%),var(--gc-surface);flex-wrap:wrap;}'
        + '.onyx-fan-hero-art{width:92px;height:92px;flex:none;color:var(--gc-violet);}.onyx-fan-hero-art svg{width:100%;height:100%;}'
        + '.onyx-fan-hero-blades{transform-origin:0 0;animation:onyxFanSpin 5s linear infinite;}'
        + '.onyx-fan-hero[data-on="false"] .onyx-fan-hero-blades{animation-play-state:paused;opacity:.45;}'
        + '.onyx-fan-hero-main{flex:1;min-width:220px;}.onyx-fan-hero-title{display:flex;align-items:center;gap:12px;font-size:18px;font-weight:800;color:var(--gc-text);}'
        + '.onyx-fan-hero-sub{font-size:12px;color:var(--gc-text-mid);margin-top:4px;}.onyx-fan-hero-status{font-size:11.5px;color:var(--gc-text-low);margin-top:3px;}'
        + '.onyx-fan-hero-tools{display:flex;gap:8px;align-items:center;flex-wrap:wrap;}'
        + '.onyx-fan-layout{display:grid;grid-template-columns:320px minmax(0,1fr);gap:18px;align-items:start;}'
        + '.onyx-fan-rail{border:1px solid var(--gc-hairline);border-radius:var(--onyx-card-radius,14px);corner-shape:var(--onyx-card-corner,round);background:var(--gc-surface);overflow:hidden;position:sticky;top:10px;}'
        + '.onyx-fan-rail-head{display:flex;align-items:center;justify-content:space-between;padding:12px 14px;font-size:12px;font-weight:800;color:var(--gc-text);border-bottom:1px solid var(--gc-hairline);}'
        + '.onyx-fan-rail-list{display:flex;flex-direction:column;max-height:calc(100vh - 260px);overflow:auto;padding:4px;}'
        + '.onyx-fan-rail-group{font-size:10px;font-weight:800;color:var(--gc-text-low);padding:9px 10px 3px;text-transform:uppercase;letter-spacing:.4px;}'
        + '.onyx-fan-entry{display:flex;align-items:center;gap:6px;padding:4px 6px;border-radius:var(--onyx-control-radius,9px);}.onyx-fan-entry:hover{background:var(--gc-tint-0);}.onyx-fan-entry.on{background:rgba(var(--gc-violet-rgb),.14);box-shadow:inset 0 0 0 1px var(--gc-violet);}'
        + '.onyx-fan-entry-main{flex:1;min-width:0;display:flex;align-items:center;gap:8px;background:none;border:0;cursor:pointer;font-family:inherit;text-align:start;padding:6px 4px;border-radius:var(--onyx-control-radius,7px);}'
        + '.onyx-fan-entry-id{display:flex;flex-direction:column;min-width:0;flex:1;}.onyx-fan-entry-id b{font-size:12px;font-weight:700;overflow:hidden;text-overflow:ellipsis;white-space:nowrap;}.onyx-fan-entry-id small{font-size:10px;color:var(--gc-text-mid);}'
        + '.onyx-fan-rotor{display:inline-flex;flex:none;color:var(--gc-violet);animation:onyxFanSpin var(--onyx-fan-spin,2s) linear infinite;}.onyx-fan-rotor svg{width:100%;height:100%;}'
        + '.onyx-fan-link{background:none;border:0;color:var(--gc-violet);font-size:11px;font-weight:700;cursor:pointer;font-family:inherit;}'
        + '.onyx-fan-rail-hidden{border-top:1px dashed var(--gc-hairline-strong);padding:6px 8px;display:flex;flex-direction:column;gap:4px;}'
        + '.onyx-fan-hidden-row{display:flex;align-items:center;justify-content:space-between;gap:8px;font-size:11.5px;color:var(--gc-text-mid);}'
        + '.onyx-fan-detail{border:1px solid var(--gc-hairline);border-radius:var(--onyx-card-radius,14px);corner-shape:var(--onyx-card-corner,round);background:var(--gc-surface);padding:20px 22px;position:relative;display:flex;flex-direction:column;gap:14px;min-width:0;}'
        + '.onyx-fan-detail-head{display:flex;justify-content:space-between;gap:12px;flex-wrap:wrap;align-items:flex-start;}'
        + '.onyx-fan-detail-id{display:flex;gap:14px;align-items:center;min-width:0;}.onyx-fan-detail-actions{display:flex;gap:8px;align-items:center;flex-wrap:wrap;}'
        + '.onyx-fan-title-row{display:flex;align-items:center;gap:7px;min-width:0;}.onyx-fan-rename{display:flex;align-items:center;gap:8px;flex-wrap:wrap;}.onyx-fan-rename input{flex:0 1 180px;max-width:100%;}.onyx-fan-role{display:inline-flex;color:var(--gc-text-mid);}.onyx-fan-role-icon{width:20px;height:20px;}'
        + '.onyx-fan-name{background:none;border:0;padding:0;font-size:16px;font-weight:800;color:var(--gc-text);cursor:pointer;font-family:inherit;text-align:start;}'
        + '.onyx-fan-badges{display:flex;gap:5px;align-items:center;flex-wrap:wrap;margin-top:4px;}.onyx-fan-readouts{display:flex;gap:12px;flex-wrap:wrap;font-size:11px;color:var(--gc-text-mid);margin-top:5px;}.onyx-fan-readouts b{color:var(--gc-text);font-size:12px;}'
        + '.onyx-fan-badge{font-size:10px;font-weight:800;border:1px solid var(--gc-hairline);border-radius:999px;padding:1px 8px;flex:none;color:var(--gc-text-mid);white-space:nowrap;}'
        + '.onyx-fan-badge.pump{color:var(--gc-blue);border-color:rgba(var(--gc-blue-rgb),.55);}.onyx-fan-badge.shared{color:var(--gc-violet-ink2);border-color:rgba(var(--gc-violet-rgb),.45);}'
        + '.onyx-fan-badge.pending{color:var(--gc-warning);border-color:rgba(var(--gc-warning-rgb),.6);border-style:dashed;}.onyx-fan-badge.error{color:var(--gc-danger);border-color:rgba(var(--gc-danger-rgb),.6);}'
        + '.onyx-fan-badge.group{max-width:180px;overflow:hidden;text-overflow:ellipsis;}'
        + '.onyx-fan-gauge{display:inline-flex;flex-direction:column;align-items:center;justify-content:flex-end;width:72px;flex:none;color:var(--gc-violet);}.onyx-fan-gauge svg{width:68px;height:44px;}.onyx-fan-gauge b{font-size:13px;font-weight:800;color:var(--gc-text);margin-top:-6px;}'
        + '.onyx-fan-warn{font-size:11px;font-weight:700;color:var(--gc-warning);}'
        + '.onyx-fan-modes{display:flex;gap:10px;align-items:center;flex-wrap:wrap;}'
        + '.onyx-fan-preset-bar{display:flex;gap:10px;align-items:center;flex-wrap:wrap;}.onyx-fan-preset-seg{flex:1;min-width:280px;}'
        + '.onyx-fan-preset-seg .onyx-seg button{display:flex;align-items:center;justify-content:center;gap:7px;min-height:40px;font-size:11.5px;padding:0 8px;}'
        + '.onyx-fan-preset-icon{width:16px;height:16px;flex:none;}'
        + '.onyx-fan-chart{padding:18px 26px 38px 46px;}.onyx-fan-plot{position:relative;height:clamp(220px,38vh,360px);font-size:10px;color:var(--gc-text-low);}'
        + '.onyx-fan-plot>i,.onyx-fan-plot>b,.onyx-fan-plot>svg,.onyx-fan-now,.onyx-fan-plot>button{position:absolute;}.onyx-fan-plot>i{top:0;bottom:0;border-left:1px dashed var(--gc-hairline);font-style:normal;}.onyx-fan-plot>i span{position:absolute;top:calc(100% + 10px);transform:translateX(-50%);}'
        + '.onyx-fan-plot>b{left:0;right:0;border-top:1px solid var(--gc-hairline);font-weight:500;}.onyx-fan-plot>b span{position:absolute;right:calc(100% + 8px);transform:translateY(-50%);}'
        + '.onyx-fan-plot>b.onyx-fan-floor{border-top:1px dashed var(--gc-warning);}.onyx-fan-plot>b.onyx-fan-floor span{color:var(--gc-warning);font-weight:800;}'
        + '.onyx-fan-plot>svg{inset:0;width:100%;height:100%;overflow:visible;}'
        + '.onyx-fan-plot>button{transform:translate(-50%,-50%);width:30px;height:30px;background:none;border:none;touch-action:none;cursor:grab;padding:0;}'
        + '.onyx-fan-plot>button:before{content:"";position:absolute;left:50%;top:50%;width:11px;height:11px;transform:translate(-50%,-50%);border-radius:50%;background:var(--gc-violet);box-shadow:0 0 0 2px var(--gc-text);}'
        + '.onyx-fan-plot>button:hover:before,.onyx-fan-plot>button:focus-visible:before{box-shadow:0 0 0 2px var(--gc-text),0 0 0 8px rgba(var(--gc-violet-rgb),.35);}.onyx-fan-plot>button[data-sel="1"]:before{box-shadow:0 0 0 2px var(--gc-text),0 0 0 8px rgba(var(--gc-violet-rgb),.55);}.onyx-fan-plot>button:active{cursor:grabbing;}'
        + '.onyx-fan-now{bottom:0;border-left:1px dashed var(--gc-success);pointer-events:none;}.onyx-fan-now:before{content:"";position:absolute;left:50%;top:0;width:11px;height:11px;transform:translate(-50%,-50%);border-radius:50%;background:var(--gc-success);box-shadow:0 0 0 2px var(--gc-base),0 0 0 6px rgba(var(--gc-success-rgb),.24);}'
        + '.onyx-fan-now span{position:absolute;top:auto;bottom:calc(100% + 7px);transform:translateX(-50%);background:var(--gc-success);color:var(--gc-base);padding:3px 10px;border-radius:var(--onyx-control-radius,8px);font-weight:800;white-space:nowrap;font-size:10px;}.onyx-fan-now.below span{top:9px;bottom:auto;}'
        + '.onyx-fan-tip{position:absolute;transform:translate(-50%,-140%);background:var(--gc-elevated);border:1px solid var(--gc-violet);color:var(--gc-text);font-size:10px;font-weight:700;padding:2px 6px;border-radius:4px;pointer-events:none;white-space:nowrap;z-index:3;}'
        + '.onyx-fan-values{display:grid;grid-template-columns:repeat(auto-fill,minmax(250px,1fr));gap:8px;margin-top:12px;align-items:stretch;}'
        + '.onyx-fan-chart-hint{font-size:10.5px;color:var(--gc-text-low);margin-top:4px;}'
        + '.onyx-fan-point{display:flex;align-items:center;gap:7px;border:1px solid var(--gc-hairline-strong);border-radius:var(--onyx-control-radius,10px);background:var(--gc-inset);padding:8px 10px;min-height:44px;flex-wrap:wrap;}.onyx-fan-point.sel{border-color:var(--gc-violet);box-shadow:inset 0 0 0 1px var(--gc-violet);}'
        + '.onyx-fan-point-n{display:inline-flex;align-items:center;justify-content:center;box-sizing:border-box;line-height:1;text-align:center;justify-self:center;align-self:center;font-size:10px;font-weight:800;color:var(--gc-text-low);width:22px;height:22px;border-radius:var(--onyx-control-radius,6px);border:1px solid var(--gc-hairline);background:none;cursor:pointer;padding:0;flex:none;}.onyx-fan-point.sel .onyx-fan-point-n{color:var(--gc-violet);border-color:var(--gc-violet);}'
        + '.onyx-fan-point-cell{display:inline-flex;align-items:center;gap:2px;}.onyx-fan-point-cell input{width:48px;height:28px;border:0;background:none;color:var(--gc-text);font-size:13px;font-family:inherit;text-align:center;}.onyx-fan-point-cell i{font-style:normal;font-size:9px;color:var(--gc-text-low);}'
        + '.onyx-fan-point-arrow{color:var(--gc-text-low);font-size:10px;}.onyx-fan-point-del{width:22px;height:22px;border-radius:var(--onyx-control-radius,5px);border:1px solid rgba(var(--gc-danger-rgb),.5);background:none;color:var(--gc-danger);cursor:pointer;font-size:13px;line-height:1;margin-inline-start:auto;}.onyx-fan-point-del:disabled{opacity:.3;cursor:default;}'
        + '.onyx-fan-edit-points{margin-top:8px;}'
        + '.onyx-fan-pts-modal{width:min(580px,94vw);padding:14px 16px;gap:8px;}'
        + '.onyx-fan-pts-list{display:flex;flex-direction:column;gap:6px;max-height:46vh;overflow:auto;padding-inline-end:4px;}'
        + '.onyx-fan-pts-list .onyx-fan-point{display:grid;grid-template-columns:24px minmax(0,1fr) 14px minmax(0,1fr) 28px;align-items:center;gap:8px;min-height:48px;padding:6px 8px;}'
        + '.onyx-fan-pts-list .onyx-fan-point-del{margin-inline-start:0;justify-self:center;}'
        + '.onyx-fan-draft-field{display:flex;flex-direction:column;align-items:center;gap:3px;min-width:0;font-size:10px;font-weight:700;color:var(--gc-text-mid);text-align:center;}'
        + '.onyx-fan-draft-field span{display:flex;align-items:center;justify-content:center;gap:3px;width:100%;}'
        + '.onyx-fan-draft-field input{width:100%;max-width:76px;height:30px;box-sizing:border-box;padding:0 4px;border:1px solid var(--gc-hairline-strong);border-radius:var(--onyx-control-radius,6px);background:var(--gc-base);color:var(--gc-text);font-size:12.5px;font-family:inherit;text-align:center;line-height:1;}'
        + '.onyx-fan-draft-field input:focus-visible{border-color:var(--gc-violet);outline:2px solid var(--gc-violet-dim);outline-offset:1px;}'
        + '.onyx-fan-draft-field i{font-style:normal;font-size:9px;color:var(--gc-text-low);flex:none;}'
        + '.onyx-fan-pts-error{font-size:11.5px;font-weight:700;color:var(--gc-danger);}'
        + '.onyx-fan-pts-foot{display:flex;gap:8px;align-items:center;flex-wrap:wrap;}'
        + '.onyx-fan-page input:focus-visible,.onyx-fan-page select:focus-visible{border-color:var(--gc-violet);outline:2px solid var(--gc-violet-dim);outline-offset:1px;}'
        + '.onyx-fan-step{display:inline-flex;flex-direction:column;gap:2px;}.onyx-fan-step button{width:22px;height:18px;padding:0;border:1px solid var(--gc-hairline);border-radius:4px;background:var(--gc-elevated);color:var(--gc-text-mid);font-size:9px;line-height:1;cursor:pointer;}.onyx-fan-step button:disabled{opacity:.3;cursor:default;}'
        + '.onyx-fan-step b{font-size:11.5px;min-width:36px;text-align:center;color:var(--gc-text);}'
        + '.onyx-fan-timing{display:grid;grid-template-columns:repeat(3,minmax(150px,1fr));gap:8px;border-top:1px solid var(--gc-hairline);padding-top:10px;}'
        + '.onyx-fan-delay{display:flex;flex-direction:column;align-items:center;justify-content:center;gap:5px;border:1px solid var(--gc-hairline-strong);border-radius:var(--onyx-control-radius,10px);background:var(--gc-inset);padding:6px 10px;font-size:11px;color:var(--gc-text-mid);min-height:62px;}'
        + '.onyx-fan-delay-step{display:flex;align-items:center;gap:5px;}.onyx-fan-delay-step input{width:52px;height:22px;padding:0;border:0;background:none;color:var(--gc-violet);font-weight:800;font-size:12px;font-family:var(--font-latin);text-align:center;line-height:1;}.onyx-fan-cal-values{grid-template-columns:repeat(2,minmax(150px,1fr));}.onyx-fan-delay-step button{width:22px;height:22px;border-radius:var(--onyx-control-radius,6px);border:1px solid var(--gc-hairline);background:var(--gc-elevated);color:var(--gc-text);cursor:pointer;font-size:13px;line-height:1;}.onyx-fan-delay-step button:disabled{opacity:.3;cursor:default;}.onyx-fan-delay output{color:var(--gc-violet);font-weight:800;min-width:36px;text-align:center;}'
        + '.onyx-fan-chip{display:inline-flex;align-items:center;justify-content:center;height:28px;min-height:28px;box-sizing:border-box;padding:0 12px;line-height:1;border-radius:999px;border:1px solid var(--gc-hairline-strong);background:transparent;color:var(--gc-text);font-size:11.5px;font-weight:700;font-family:inherit;cursor:pointer;}.onyx-fan-chip:hover{border-color:var(--gc-violet);color:var(--gc-violet);}'
        + '.onyx-fan-section{border-top:1px solid var(--gc-hairline);padding-top:10px;}.onyx-fan-response{display:flex;gap:16px;align-items:center;flex-wrap:wrap;padding:8px 0;border-top:1px solid var(--gc-hairline);}'
        + '.onyx-fan-fanapply{display:flex;align-items:center;gap:8px;flex-wrap:wrap;padding:7px 10px;border-radius:var(--onyx-control-radius,8px);border:1px dashed rgba(var(--gc-warning-rgb),.5);background:rgba(var(--gc-warning-rgb),.06);font-size:11.5px;color:var(--gc-warning);}'
        + '.onyx-fan-limits{border:1px solid var(--gc-hairline);border-radius:var(--onyx-control-radius,10px);padding:10px 12px;background:var(--gc-tint-0);}.onyx-fan-limits-head{display:flex;justify-content:space-between;gap:8px;flex-wrap:wrap;font-size:11.5px;color:var(--gc-text-mid);margin-bottom:8px;}.onyx-fan-limits-head b{color:var(--gc-text);font-size:12px;}'
        + '.onyx-fan-limit-grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(130px,1fr));gap:8px;}.onyx-fan-field{display:flex;flex-direction:column;gap:4px;font-size:11px;font-weight:600;color:var(--gc-text-mid);}.onyx-fan-field span{display:flex;align-items:center;gap:4px;}.onyx-fan-field input{height:28px;width:100%;min-width:0;padding:0 6px;border-radius:var(--onyx-control-radius,6px);border:1px solid var(--gc-hairline-strong);background:var(--gc-base);color:var(--gc-text);font-size:12px;font-family:inherit;text-align:center;}.onyx-fan-field i{font-style:normal;font-size:10px;color:var(--gc-text-low);}'
        + '.onyx-fan-check{display:flex;gap:8px;align-items:center;margin-top:8px;font-size:11.5px;color:var(--gc-text-mid);font-weight:600;cursor:pointer;}.onyx-fan-check input{accent-color:var(--gc-violet);}'
        + '.onyx-fan-note{font-size:11px;color:var(--gc-text-low);line-height:1.7;}'
        + '.onyx-fan-cal{display:flex;gap:10px;align-items:center;flex-wrap:wrap;border-top:1px solid var(--gc-hairline);padding-top:9px;}.onyx-fan-cal-head{font-size:11.5px;font-weight:700;color:var(--gc-text);width:100%;}.onyx-fan-cal-ok{color:var(--gc-success);font-weight:800;}'
        + '.onyx-fan-bar{height:6px;border-radius:999px;background:var(--gc-hairline);overflow:hidden;flex:1;min-width:120px;}.onyx-fan-bar i{display:block;height:100%;background:var(--gc-violet);transition:width .2s linear;}'
        + '.onyx-fan-aio{padding:9px 12px;border-radius:var(--onyx-control-radius,9px);font-size:11.5px;line-height:1.9;color:var(--gc-text-mid);}'
        + '.onyx-fan-smart-body{display:flex;flex-direction:column;gap:12px;padding:4px 0;}'
        + '.onyx-fan-smart-head{display:flex;flex-direction:column;gap:3px;font-size:12px;color:var(--gc-text-mid);}.onyx-fan-smart-head b{font-size:15px;color:var(--gc-text);}'
        + '.onyx-fan-smart-profiles{display:flex;gap:6px;flex-wrap:wrap;align-items:center;}.onyx-fan-chip.on{background:var(--gc-violet);border-color:var(--gc-violet);color:var(--gc-on-accent);}'
        + '.onyx-fan-copy-list{display:flex;flex-direction:column;gap:2px;max-height:38vh;overflow:auto;padding-inline-end:4px;}'
        + '.onyx-fan-ownbanner{display:flex;align-items:center;gap:10px;flex-wrap:wrap;padding:9px 12px;border-radius:var(--onyx-control-radius,9px);border:1px solid rgba(var(--gc-warning-rgb),.45);background:rgba(var(--gc-warning-rgb),.06);color:var(--gc-warning);font-size:11.5px;}.onyx-fan-ownbanner-text{display:flex;flex-direction:column;gap:2px;flex:1;min-width:180px;}.onyx-fan-ownbanner-text b{font-size:12px;}.onyx-fan-ownbanner-text span{color:var(--gc-text-mid);}'
        + '.onyx-fan-empty{padding:40px 20px;text-align:center;color:var(--gc-text-mid);font-size:13px;}'
        + '.onyx-fan-modal-bg{position:fixed;inset:0;background:var(--gc-scrim);display:flex;align-items:center;justify-content:center;z-index:9998;}'
        + '.onyx-fan-modal{width:min(520px,92vw);max-height:84vh;overflow:auto;background:var(--gc-surface);border:1px solid var(--gc-hairline-strong);border-radius:var(--onyx-card-radius,14px);corner-shape:var(--onyx-card-corner,round);padding:18px 20px;box-shadow:0 24px 80px var(--gc-shadow-lg);display:flex;flex-direction:column;gap:10px;}'
        + '.onyx-fan-modal-head{display:flex;align-items:center;justify-content:space-between;gap:10px;font-size:15px;}.onyx-fan-modal-row{display:flex;gap:8px;align-items:center;flex-wrap:wrap;}'
        + '.onyx-fan-profile-row{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:6px;}.onyx-fan-profile-row.custom{grid-template-columns:repeat(auto-fill,minmax(120px,1fr));}.onyx-fan-profile-row .onyx-fan-profile{width:100%;min-height:34px;display:inline-flex;align-items:center;justify-content:center;}.onyx-fan-divider{height:1px;background:var(--gc-hairline);margin:2px 0;}.onyx-fan-section-label{font-size:10px;font-weight:800;letter-spacing:.6px;color:var(--gc-text-low);text-transform:uppercase;}.onyx-fan-save-row{display:flex;gap:8px;align-items:center;}.onyx-fan-x{background:none;border:0;color:var(--gc-text-mid);font-size:20px;cursor:pointer;line-height:1;}'
        + '.onyx-fan-warn-box{padding:10px 12px;border-radius:var(--onyx-control-radius,9px);background:rgba(var(--gc-danger-rgb),.08);border:1px solid rgba(var(--gc-danger-rgb),.35);font-size:12px;color:var(--gc-text);margin-bottom:12px;}'
        + '.onyx-fan-toast{position:fixed;inset-inline-start:50%;bottom:26px;transform:translateX(-50%);z-index:9999;padding:9px 16px;border-radius:999px;font-size:12px;font-weight:700;background:var(--gc-surface);border:1px solid var(--gc-hairline-strong);color:var(--gc-text);box-shadow:0 12px 36px var(--gc-shadow-md);}'
        + '.onyx-fan-toast[data-tone="ok"]{border-color:rgba(var(--gc-success-rgb),.5);color:var(--gc-success);}.onyx-fan-toast[data-tone="warn"]{border-color:rgba(var(--gc-warning-rgb),.5);color:var(--gc-warning);}'
        + '@keyframes onyxFanSpin{to{transform:rotate(360deg);}}'
        + '@media (max-width:900px){.onyx-fan-layout{grid-template-columns:1fr;}.onyx-fan-rail{position:static;}.onyx-fan-rail-list{max-height:220px;}.onyx-fan-hero-art{width:64px;height:64px;}.onyx-fan-preset-seg .onyx-seg button span{display:none;}}'
        + '@media (prefers-reduced-motion: reduce){.onyx-fan-rotor,.onyx-fan-hero-blades,.fcbtn,.onyx-fan-bar i{animation:none!important;transition:none!important;}}'
        + '@media (min-width:901px) and (max-width:1100px){.onyx-fan-layout{grid-template-columns:260px minmax(0,1fr);}}'
        + '@media (max-width:640px){.onyx-fan-values{grid-template-columns:1fr;}.onyx-fan-timing{grid-template-columns:1fr;}.onyx-fan-chart{padding:12px 12px 30px 34px;}.onyx-fan-preset-seg{min-width:100%;}.onyx-fan-detail{padding:14px;}.onyx-fan-pts-list{max-height:40vh;}.onyx-fan-pts-foot .onyx-fan-note{display:none;}.onyx-fan-pts-list .onyx-fan-point{grid-template-columns:24px minmax(0,1fr) minmax(0,1fr) 28px;}.onyx-fan-point-arrow{display:none;}}'
        + '</style>';

    window.renderFanControl = function () {
        ensure();
        if (!intro && !openSent) {
            try { if (!localStorage.getItem("onyxFanIntro")) { intro = { scanning: false }; } } catch (e) { }
        }
        if (!S) {
            return '<div data-mk="fc-load" style="display:flex;align-items:center;justify-content:center;min-height:60vh;"><div style="display:flex;flex-direction:column;align-items:center;gap:12px;text-align:center;">'
                + '<span style="width:22px;height:22px;flex:none;border:3px solid var(--gc-hairline-strong);border-top-color:var(--gc-violet);border-radius:50%;animation:ngSpin .8s linear infinite;"></span>'
                + '<div style="font-size:14px;font-weight:700;color:var(--gc-text);">' + FT("در حال شناسایی سخت‌افزار…") + '</div><div style="' + lbl + '">' + FT("ممکنه چند ثانیه طول بکشه") + "</div></div>" + introModal() + "</div>";
        }
        var all = S.fans || [];
        var controllable = all.filter(function (f) { return f.canControl; });
        var visible = ordFans(controllable.filter(function (f) { return !f.hidden; }));
        var selected = localFan(selId);
        if (!selected) { selected = visible[0] || controllable[0] || all[0] || null; }
        if (selected) { selId = selected.id; }
        var monitor = all.filter(function (f) { return !f.canControl; });
        return FC_CSS + '<div class="onyx-fan-page" data-mk="fc-root">'
            + hero()
            + (S.conflicts && S.conflicts.length ? conflictBanner() : "")
            + '<div class="onyx-fan-layout">' + rail(visible) + detail(selected) + "</div>"
            + (monitor.length ? '<details style="border:1px solid var(--gc-hairline);border-radius:var(--onyx-card-radius,12px);corner-shape:var(--onyx-card-corner,round);background:var(--gc-surface);padding:12px 16px;opacity:.8;"><summary style="font-size:12.5px;color:var(--gc-text-mid);cursor:pointer;">' + FT("فن‌های فقط‌خواندنی") + " (" + monitor.length + ')</summary>'
                + monitor.map(function (m) { return '<div style="display:flex;justify-content:space-between;font-size:12px;color:var(--gc-text-mid);padding:6px 0;border-top:1px solid var(--gc-hairline);"><span>' + x(m.name) + (m.monitorOnly ? " · " + FT("فقط پایش") : "") + '</span><span>' + (m.rpm == null ? "—" : Math.round(m.rpm) + " RPM") + "</span></div>"; }).join("") + "</details>" : "")
            + introModal() + profileModal() + copyModal() + ptsModal() + confirmModal() + switchDialog() + toastBar()
            + "</div>";
    };

    function conflictBanner() {
        var names = S.conflicts.map(function (c) { return c.name; }).join("، ");
        return '<div class="onyx-fan-warn-box" style="display:flex;align-items:center;justify-content:space-between;gap:10px;margin:0;">'
            + "<span>" + FT("این برنامه‌ها هم‌زمان دارن فن‌ها رو کنترل می‌کنن و ممکنه تداخل ایجاد کنن:") + " <b>" + x(names) + "</b></span>"
            + '<button type="button" class="fcbtn" data-act="fcCloseOthers" style="' + btnDanger + '">' + FT("بستن این برنامه‌ها") + "</button></div>";
    }

    function busy() {
        if (renameId || drag || copyFrom || confirmAsk || renameOpen || switchAsk || ptsOpen || sourceOpenFor) { return true; }
        var a = document.activeElement;
        if (a && a.getAttribute) {
            if (a.getAttribute("data-fcin") !== null || a.getAttribute("data-ptt") !== null || a.getAttribute("data-ptp") !== null) { return true; }
            if (a.id === "onyx-fcnewname" || a.id === "onyx-fcrename" || a.id === "onyx-fcname-in" || a.id === "onyx-fcswname") { return true; }
        }
        return false;
    }

    /* ---------- actions ---------- */
    t.on("fcEngine", function (key, el) { cmd("engine", { engine: el.getAttribute("data-on") !== "1" }); });
    t.on("fcScan", function () { cmd("scan"); showToast(FT("اسکن مجدد…")); });
    t.on("fcCloseOthers", function () { cmd("closeOthers"); showToast(FT("برنامه‌های متداخل بسته شدند"), "ok"); });
    t.on("fcSelect", function (id) { selId = id; sourceOpenFor = null; t.render(); });
    t.on("fcApply", function () { cmd("apply"); showToast(FT("تنظیمات اعمال شد"), "ok"); });
    t.on("fcApplyFan", function (id) { cmd("applyFan", { id: id }); showToast(FT("تنظیمات اعمال شد"), "ok"); });
    t.on("fcRevertFan", function (id) { cmd("revertFan", { id: id }); });
    t.on("fcRestore", function () { cmd("restore"); showToast(FT("تنظیمات قبلی بازگردانده شد"), "warn"); });
    t.on("fcRevert", function () { confirmAsk = { kind: "revert" }; t.render(); setTimeout(function () { var el = document.querySelector('[data-act="fcConfirmYes"]'); if (el) { el.focus(); } }, 0); });
    t.on("fcConfirmYes", function () { var k = confirmAsk ? confirmAsk.kind : ""; confirmAsk = null; if (k === "revert") { cmd("revert"); } t.render(); });
    t.on("fcConfirmNo", function () { confirmAsk = null; t.render(); });
    t.on("fcEnable", function (id) { var cur = localFan(id); cmd("enable", { id: id, p: !(cur && cur.settings.enabled) }); });
    t.on("fcSourceOpen", function (id) {
        if (sourceOpenFor === id) {
            sourceOpenFor = null;
        } else {
            sourceOpenFor = id;
            var sg = sourceGroups();
            var f = localFan(id);
            var idx = f ? sg.flat.findIndex(function (o) { return o.id === f.settings.source; }) : -1;
            sourceHighlight = idx < 0 ? 0 : idx;
        }
        t.render();
        focusSource(id);
    });
    t.on("fcSourcePick", function (sourceId, el) {
        var fanId = el.getAttribute("data-fan");
        cmd("source", { id: fanId, p: sourceId });
        sourceOpenFor = null;
        t.render();
    });
    function focusSource(id) {
        setTimeout(function () { var el = document.getElementById("onyx-fan-src-" + id); if (el) { el.focus(); } }, 0);
    }
    t.on("fcProfileOpen", function () { saveNameDraft = ""; profileOpen = true; t.render(); setTimeout(function () { var el = document.querySelector(".onyx-fan-modal .onyx-fan-profile"); if (el) { el.focus(); } }, 0); });
    t.on("fcProfileClose", function () { profileOpen = false; t.render(); });
    t.on("fcProfileBg", function (k, el) { if (el && el.getAttribute("data-act") === "fcProfileBg") { profileOpen = false; t.render(); } });
    t.on("fcProfileStop", function () { });
    t.on("fcProfile", function (name) { profileOpen = false; cmd("activate", { p: name }); });
    t.on("fcSaveDo", function () {
        var el = document.getElementById("onyx-fcnewname");
        var name = (el && el.value ? el.value : "").trim();
        if (!name || name.length > 40) { return; }
        if (el) { el.value = ""; }
        saveNameDraft = "";
        cmd("saveCustom", { p: name });
        showToast(FT("پروفایل ذخیره شد"), "ok");
    });
    t.on("fcRenameBtn", function () { renameOpen = true; t.render(); });
    t.on("fcRenameCancel", function () { renameOpen = false; t.render(); });
    t.on("fcRenameDo", function () {
        var el = document.getElementById("onyx-fcrename");
        var to = (el && el.value ? el.value : "").trim();
        renameOpen = false;
        if (to) { cmd("renameProfile", { from: S.active, to: to }); }
    });
    t.on("fcDeleteBtn", function (name) { cmd("deleteProfile", { p: name }); });
    t.on("fcIdentify", function (id) { ident[id] = Date.now() + 7000; cmd("identify", { id: id }); t.render(); });
    t.on("fcIdentifyStop", function (id) { delete ident[id]; var f = localFan(id); if (f) { f.identifying = false; } cmd("identifyStop", { id: id }); t.render(); });
    t.on("fcUnhide", function () { (S.fans || []).forEach(function (f) { if (f.hidden) { f.hidden = false; } }); cmd("unhideAll"); t.render(); });
    t.on("fcShow", function (id) {
        var f = localFan(id);
        if (f) { f.hidden = false; }
        selId = id;
        cmd("hide", { id: id, p: false });
        t.render();
    });
    t.on("fcHide", function (id) { var f = localFan(id); if (f) { f.hidden = true; } selId = null; cmd("hide", { id: id, p: true }); t.render(); });
    t.on("fcNameEdit", function (id) {
        renameId = id;
        t.render();
        setTimeout(function () { var el = document.getElementById("onyx-fcname-in"); if (el) { el.focus(); el.select(); } }, 0);
    });
    t.on("fcNameSave", function (id) {
        var el = document.getElementById("onyx-fcname-in");
        var nv = (el && el.value ? el.value : "").trim().slice(0, 60);
        var fan = localFan(id);
        renameId = null;
        if (!nv || !fan) { t.render(); return; }
        if (nv !== fan.name) {
            fan.name = nv;
            cmd("rename", { id: id, p: nv });
        }
        t.render();
    });
    t.on("fcNameCancel", function () {
        renameId = null;
        t.render();
    });
    t.on("fcPtDel", function (idx) {
        if (ptsOpen) {
            if (ptsDraft.length <= 2) { ptsError = FT("حداقل ۲ نقطه لازم است."); t.render(); return; }
            ptsDraft.splice(parseInt(idx, 10), 1);
            ptsError = "";
            t.render();
            return;
        }
        var fan = localFan(selId);
        if (!fan) { return; }
        var pts = (fan.settings.curve || []).slice();
        if (pts.length <= 2) { return; }
        pts.splice(parseInt(idx, 10), 1);
        pts.sort(function (a, b) { return a[0] - b[0]; });
        fan.settings.curve = pts;
        cmd("curve", { id: fan.id, pts: pts });
        t.render();
    });
    t.on("fcPts", function (id) {
        var fan = localFan(id);
        if (!fan) { return; }
        ptsOpen = id;
        ptsDraft = (fan.settings.curve || []).map(function (p) { return [p[0], p[1]]; });
        if (ptsDraft.length < 2) { ptsDraft = [[30, 20], [80, 100]]; }
        ptsError = "";
        t.render();
        setTimeout(function () { var el = document.querySelector('[data-draft-t="0"]'); if (el) { el.focus(); } }, 0);
    });
    function closePts() {
        ptsOpen = null;
        ptsDraft = [];
        ptsError = "";
        t.render();
    }
    t.on("fcPtsClose", closePts);
    t.on("fcPtsCancel", closePts);
    t.on("fcPtsBg", function (k, el) { if (el && el.getAttribute("data-act") === "fcPtsBg") { closePts(); } });
    t.on("fcPtsStop", function () { });
    t.on("fcPtDraftAdd", function () {
        if (ptsDraft.length >= 12) { ptsError = FT("حداکثر ۱۲ نقطه مجاز است."); t.render(); return; }
        var sorted = ptsDraft.slice().sort(function (a, b) { return a[0] - b[0]; });
        var nt = 45, np = 50;
        if (sorted.length) {
            var bi = -1, bg = 3;
            for (var i = 0; i < sorted.length - 1; i++) { var gv = sorted[i + 1][0] - sorted[i][0]; if (gv > bg) { bg = gv; bi = i; } }
            if (bi >= 0) { nt = Math.round((sorted[bi][0] + sorted[bi + 1][0]) / 2 * 2) / 2; np = Math.round((Number(sorted[bi][1]) + Number(sorted[bi + 1][1])) / 2); }
            else { nt = Math.min(110, sorted[sorted.length - 1][0] + 5); np = Number(sorted[sorted.length - 1][1]); }
        }
        ptsDraft.push([nt, np]);
        ptsDraft.sort(function (a, b) { return a[0] - b[0]; });
        ptsError = "";
        t.render();
    });
    t.on("fcPtsApply", function () {
        var pts = ptsDraft.map(function (p) { return [Number(p[0]), Number(p[1])]; });
        var err = validateDraft(pts);
        if (err) { ptsError = err; t.render(); return; }
        pts.sort(function (a, b) { return a[0] - b[0]; });
        var fan = localFan(ptsOpen);
        if (!fan) { closePts(); return; }
        cmd("curve", { id: fan.id, pts: pts });
        ptsOpen = null;
        ptsDraft = [];
        ptsError = "";
        showToast(FT("نقاط ذخیره شد"), "ok");
    });
    t.on("fcSelectPoint", function (idx) {
        pointSel = parseInt(idx, 10);
        t.render();
        setTimeout(function () { var el = document.querySelector(".onyx-fan-point.sel input[data-ptt]"); if (el) { el.focus(); } }, 0);
    });
    t.on("fcStep", function (key, el) {
        var fan = localFan(el.getAttribute("data-fan"));
        if (!fan) { return; }
        var idx = parseInt(el.getAttribute("data-idx"), 10), field = el.getAttribute("data-field"), dir = parseInt(el.getAttribute("data-dir"), 10) || 0;
        var pts = (fan.settings.curve || []).slice();
        if (!pts[idx]) { return; }
        var nt = field === "t" ? pts[idx][0] + dir * 0.5 : pts[idx][0];
        var np = field === "p" ? pts[idx][1] + dir : pts[idx][1];
        clampPoint(pts, idx, nt, np);
        fan.settings.curve = pts;
        cmd("curve", { id: fan.id, pts: pts });
        t.render();
    });
    t.on("fcResp", function (key, el) {
        var fan = localFan(el.getAttribute("data-fan"));
        if (!fan) { return; }
        var field = el.getAttribute("data-field"), dir = parseInt(el.getAttribute("data-dir"), 10) || 0;
        if (field === "response") { fan.settings.response = clamp((fan.settings.response || 0) + dir, 0, 5); }
        else { fan.settings.hysteresis = clamp((fan.settings.hysteresis || 0) + dir * 0.5, 0, 10); }
        cmd("spin", { id: fan.id, response: fan.settings.response, hysteresis: fan.settings.hysteresis });
        t.render();
    });
    t.on("fcSpin", function (key, el) {
        var fan = localFan(el.getAttribute("data-fan"));
        if (!fan) { return; }
        var field = el.getAttribute("data-field"), dir = parseInt(el.getAttribute("data-dir"), 10) || 0;
        if (field === "up") { fan.settings.spinUp = clamp((fan.settings.spinUp || 0) + dir * 0.5, 0, 100); }
        else { fan.settings.spinDown = clamp((fan.settings.spinDown || 0) + dir * 0.5, 0, 100); }
        cmd("spin", { id: fan.id, up: fan.settings.spinUp, down: fan.settings.spinDown });
        t.render();
    });
    t.on("fcLinSave", function (id) {
        var v = { id: id };
        ["minTemp", "minPct", "maxTemp", "maxPct"].forEach(function (k) {
            var el = document.querySelector('[data-fcin="' + k + '"]');
            if (el) { var vv = parseFloat(el.value); if (!isNaN(vv)) { v[k] = vv; } }
        });
        cmd("linear", v);
    });
    function moveFan(id, delta) {
        if (!S) { return; }
        var list = ordFans((S.fans || []).filter(function (f2) { return f2.canControl && !f2.hidden; }));
        var ids = list.map(function (f2) { return f2.id; });
        var i = ids.indexOf(String(id));
        if (i < 0) { return; }
        var j = i + delta;
        if (j < 0 || j >= ids.length) { return; }
        ids.splice(j, 0, ids.splice(i, 1)[0]);
        ordSet(ids);
        t.render();
    }
    t.on("fcMoveUp", function (id) { moveFan(id, -1); });
    t.on("fcMoveDown", function (id) { moveFan(id, 1); });
    t.on("fcCal", function (id) { cmd("calibrate", { id: id }); });
    t.on("fcCalReset", function (id) { cmd("calibrationReset", { id: id }); });
    t.on("fcCalStep", function (key, el) {
        var fan = localFan(el.getAttribute("data-fan"));
        if (!fan) { return; }
        var field = el.getAttribute("data-field"), dir = parseInt(el.getAttribute("data-dir"), 10) || 0;
        var cur = field === "start"
            ? (fan.settings.startPct >= 0 ? fan.settings.startPct : fan.startDuty)
            : (fan.settings.stopPct >= 0 ? fan.settings.stopPct : fan.stopDuty);
        var v = clamp((cur || 0) + dir, 0, 100);
        if (field === "start") { fan.settings.startPct = v; } else { fan.settings.stopPct = v; }
        cmd("calValues", { id: fan.id, start: fan.settings.startPct, stop: fan.settings.stopPct });
        t.render();
    });
    t.on("fcCalCancel", function (id) { cmd("calibrateCancel", { id: id }); });
    t.on("fcCopy", function (id) { copyFrom = id; t.render(); setTimeout(function () { var el = document.querySelector("[data-copy-target]"); if (el) { el.focus(); } }, 0); });
    t.on("fcCopyCancel", function () { copyFrom = null; t.render(); });
    t.on("fcCopyAll", function () {
        document.querySelectorAll("[data-copy-target]").forEach(function (el) { el.checked = true; });
        var b = document.getElementById("onyx-fc-copy-go");
        if (b) { b.disabled = false; }
    });
    t.on("fcCopyNone", function () {
        document.querySelectorAll("[data-copy-target]").forEach(function (el) { el.checked = false; });
        var b = document.getElementById("onyx-fc-copy-go");
        if (b) { b.disabled = true; }
    });
    t.on("fcCopyBg", function (k, el) { if (el && el.getAttribute("data-act") === "fcCopyBg") { copyFrom = null; t.render(); } });
    t.on("fcCopyStop", function () { });
    t.on("fcCopyDo", function () {
        var to = [];
        document.querySelectorAll("[data-copy-target]").forEach(function (el) { if (el.checked) { to.push(el.getAttribute("data-copy-target")); } });
        if (copyFrom && to.length) { cmd("copy", { id: copyFrom, to: to }); showToast(FT("تنظیمات کپی شد"), "ok"); }
        else { return; }
        copyFrom = null;
        t.render();
    });
    t.on("fcOpenTuning", function () { openTuning(); });
    function openTuning() {
        var el = document.querySelector('[data-act="tab"][data-key="tuning"]');
        if (el) { el.click(); }
    }
    t.on("fcSwCancel", function () { switchAsk = null; leaveEl = null; t.render(); });
    t.on("fcSwDiscard", function () {
        var to = switchAsk ? switchAsk.to : "";
        switchAsk = null;
        if (S) { S.dirty = false; }
        if (to.indexOf("__leave__:") === 0) { cmd("discard"); flushLeave(); }
        else { cmd("activate", { p: to, force: true }); }
        t.render();
    });
    t.on("fcSwSave", function () {
        var el = document.getElementById("onyx-fcswname");
        var nm = ((el && el.value) || "").trim() || (FT("پروفایل من") + " " + (((S && S.profiles) || []).length));
        var to = switchAsk ? switchAsk.to : "";
        switchAsk = null;
        if (S) { S.dirty = false; }
        cmd("saveCustom", { p: nm });
        if (to.indexOf("__leave__:") !== 0 && to) { cmd("activate", { p: to, force: true }); }
        else { flushLeave(); }
        t.render();
    });
    function flushLeave() { var e2 = leaveEl; leaveEl = null; if (e2 && e2.click) { setTimeout(function () { e2.click(); }, 60); } }

    document.addEventListener("click", function (ev) {
        if (!S || !S.dirty || switchAsk) { return; }
        var el = ev.target && ev.target.closest ? ev.target.closest('[data-act="tab"]') : null;
        if (!el) { return; }
        var to = el.getAttribute("data-key") || "";
        if (!to || to === "fancontrol") { return; }
        ev.preventDefault();
        ev.stopPropagation();
        leaveEl = el;
        switchAsk = { to: "__leave__:" + to };
        t.render();
    }, true);

    document.addEventListener("click", function (ev) {
        if (!sourceOpenFor) { return; }
        var root = ev.target && ev.target.closest ? ev.target.closest("[data-src-root]") : null;
        if (root && root.getAttribute("data-src-root") === sourceOpenFor) { return; }
        sourceOpenFor = null;
        t.render();
    });

    /* ---------- chart interaction ---------- */
    function graphXY(el, cx, cy) {
        var r = el.getBoundingClientRect();
        if (!r.width || !r.height) { return null; }
        var px = (cx - r.left) / r.width * 100;
        var py = (cy - r.top) / r.height * 100;
        if (px < -2 || px > 102 || py < -2 || py > 102) { return null; }
        return {
            t: Math.round(clamp(clamp(px, 0, 100) / 100 * TEMP_MAX, 15, TEMP_MAX) * 2) / 2,
            p: Math.round(clamp(100 - py, 0, 100))
        };
    }
    function graphPoint(ev) {
        var plot = ev.target && ev.target.closest ? ev.target.closest("[data-fcg]") : null;
        if (!plot) { return null; }
        var g = graphXY(plot, ev.clientX, ev.clientY);
        if (!g) { return null; }
        g.id = plot.getAttribute("data-fcg");
        return g;
    }
    function refreshCurveDom(plot, pts) {
        var ext = extPts(pts);
        var poly = ext.map(function (p) { return xPct(p[0]).toFixed(2) + "," + yPct(p[1]).toFixed(2); }).join(" ");
        var pl = plot.querySelector("polyline");
        if (pl) { pl.setAttribute("points", poly); }
        var area = plot.querySelector("polygon");
        if (area) { area.setAttribute("points", ext.length ? "0,100 " + poly + " 100,100" : ""); }
        var dots = plot.querySelectorAll("[data-fcdel]");
        for (var i = 0; i < dots.length && i < pts.length; i++) {
            dots[i].style.left = xPct(pts[i][0]).toFixed(2) + "%";
            dots[i].style.top = yPct(pts[i][1]).toFixed(2) + "%";
        }
    }
    function setTip(plot, temp, pct) {
        var tip = plot.querySelector("[data-fctip]");
        if (!tip) {
            tip = document.createElement("div");
            tip.setAttribute("data-fctip", "1");
            tip.className = "onyx-fan-tip";
            plot.appendChild(tip);
        }
        tip.textContent = temp.toFixed(1) + "°C · " + pct + "%";
        tip.style.left = xPct(temp).toFixed(2) + "%";
        tip.style.top = yPct(pct).toFixed(2) + "%";
    }
    function clearTip(plot) { if (!plot) { return; } var tip = plot.querySelector("[data-fctip]"); if (tip) { tip.remove(); } }
    var drag = null, justDragged = false;
    document.addEventListener("pointerdown", function (ev) {
        if (ev.button !== 0) { return; }
        var dot = ev.target && ev.target.closest ? ev.target.closest("[data-fcdel]") : null;
        if (!dot) { return; }
        var plot = dot.closest("[data-fcg]");
        var fan = plot ? localFan(plot.getAttribute("data-fcg")) : null;
        if (!fan || !fan.settings || !(fan.settings.curve || []).length) { return; }
        var idx = parseInt(dot.getAttribute("data-fcdel"), 10);
        if (isNaN(idx) || !fan.settings.curve[idx]) { return; }
        drag = { id: fan.id, idx: idx, moved: false, sx: ev.clientX, sy: ev.clientY, plot: plot };
        setTip(plot, fan.settings.curve[idx][0], fan.settings.curve[idx][1]);
        try { dot.setPointerCapture(ev.pointerId); } catch (e) { }
        ev.preventDefault();
    });
    document.addEventListener("pointermove", function (ev) {
        if (!drag) { return; }
        if (!drag.moved && Math.abs(ev.clientX - drag.sx) < 2 && Math.abs(ev.clientY - drag.sy) < 2) { return; }
        var g = graphXY(drag.plot, ev.clientX, ev.clientY);
        if (!g) { return; }
        drag.moved = true;
        var fan = localFan(drag.id);
        if (!fan || !fan.settings || !fan.settings.curve || !fan.settings.curve[drag.idx]) { return; }
        if (ev.shiftKey) { g.p = fan.settings.curve[drag.idx][1]; }
        else if (ev.altKey) { g.t = fan.settings.curve[drag.idx][0]; }
        clampPoint(fan.settings.curve, drag.idx, g.t, g.p);
        refreshCurveDom(drag.plot, fan.settings.curve);
        setTip(drag.plot, g.t, g.p);
        ev.preventDefault();
    });
    document.addEventListener("pointerup", function () {
        if (!drag) { return; }
        var d = drag; drag = null;
        if (!d.moved) { clearTip(d.plot); return; }
        clearTip(d.plot);
        justDragged = true;
        setTimeout(function () { justDragged = false; }, 300);
        var fan = localFan(d.id);
        if (!fan) { return; }
        var pts = (fan.settings.curve || []).slice();
        fan.settings.curve = pts;
        cmd("curve", { id: fan.id, pts: pts });
        t.render();
    });
    document.addEventListener("click", function (ev) {
        if (justDragged) { return; }
        var hitPoint = ev.target && ev.target.closest ? ev.target.closest("[data-fcdel]") : null;
        if (hitPoint) {
            pointSel = parseInt(hitPoint.getAttribute("data-fcdel"), 10);
            t.render();
            return;
        }
        var g = graphPoint(ev);
        if (!g) { return; }
        var fan = localFan(g.id);
        if (!fan || !fan.settings) { return; }
        if ((fan.settings.curve || []).length >= 12) { showToast(FT("حداکثر ۱۲ نقطه"), "warn"); return; }
        var pts = (fan.settings.curve || []).filter(function (p) { return Math.abs(p[0] - g.t) > 1.5; });
        pts.push([g.t, g.p]);
        pts.sort(function (a, b) { return a[0] - b[0]; });
        fan.settings.curve = pts;
        cmd("curve", { id: fan.id, pts: pts });
        t.render();
    });
    document.addEventListener("contextmenu", function (ev) {
        var dot = ev.target && ev.target.closest ? ev.target.closest("[data-fcdel]") : null;
        if (!dot) { return; }
        ev.preventDefault();
        var plot = dot.closest("[data-fcg]");
        var fan = plot ? localFan(plot.getAttribute("data-fcg")) : null;
        if (!fan || !fan.settings) { return; }
        var pts = (fan.settings.curve || []).slice();
        if (pts.length <= 2) { return; }
        pts.splice(parseInt(dot.getAttribute("data-fcdel"), 10), 1);
        pts.sort(function (a, b) { return a[0] - b[0]; });
        fan.settings.curve = pts;
        cmd("curve", { id: fan.id, pts: pts });
        t.render();
    });
    document.addEventListener("keydown", function (ev) {
        if (!sourceOpenFor) { return; }
        var sg = sourceGroups();
        if (ev.key === "ArrowDown") { sourceHighlight = Math.min(sg.flat.length - 1, sourceHighlight + 1); }
        else if (ev.key === "ArrowUp") { sourceHighlight = Math.max(0, sourceHighlight - 1); }
        else if (ev.key === "Home") { sourceHighlight = 0; }
        else if (ev.key === "End") { sourceHighlight = sg.flat.length - 1; }
        else if (ev.key === "Enter" || ev.key === " ") {
            ev.preventDefault();
            var pick = sg.flat[sourceHighlight];
            if (pick) { cmd("source", { id: sourceOpenFor, p: pick.id }); }
            sourceOpenFor = null;
            t.render();
            return;
        } else if (ev.key === "Escape") {
            ev.preventDefault();
            sourceOpenFor = null;
            t.render();
            return;
        } else { return; }
        ev.preventDefault();
        t.render();
        focusSource(sourceOpenFor);
    });

    document.addEventListener("keydown", function (ev) {
        if (ev.target && ev.target.id === "onyx-fcname-in") {
            if (ev.key === "Enter") {
                ev.preventDefault();
                var saveBtn = document.querySelector('[data-act="fcNameSave"]');
                if (saveBtn) { saveBtn.click(); }
            } else if (ev.key === "Escape") {
                ev.preventDefault();
                var cancelBtn = document.querySelector('[data-act="fcNameCancel"]');
                if (cancelBtn) { cancelBtn.click(); }
            }
            return;
        }
        var dot = ev.target && ev.target.closest ? ev.target.closest("[data-fcdel]") : null;
        if (dot) {
            var plot = dot.closest("[data-fcg]");
            var fan = plot ? localFan(plot.getAttribute("data-fcg")) : null;
            if (fan && fan.settings) {
                var idx = parseInt(dot.getAttribute("data-fcdel"), 10), p = fan.settings.curve[idx];
                if (p) {
                    var step = ev.shiftKey ? 5 : 1;
                    var nt = p[0], np = p[1];
                    if (ev.key === "ArrowLeft") { nt -= step; }
                    else if (ev.key === "ArrowRight") { nt += step; }
                    else if (ev.key === "ArrowUp") { np += step; }
                    else if (ev.key === "ArrowDown") { np -= step; }
                    else if (ev.key === "Delete" || ev.key === "Backspace") {
                        if (fan.settings.curve.length > 2) { ev.preventDefault(); fan.settings.curve.splice(idx, 1); cmd("curve", { id: fan.id, pts: fan.settings.curve }); t.render(); }
                        return;
                    } else { return; }
                    ev.preventDefault();
                    clampPoint(fan.settings.curve, idx, nt, np);
                    cmd("curve", { id: fan.id, pts: fan.settings.curve });
                    t.render();
                    return;
                }
            }
        }
        if (ev.key !== "Escape") { return; }
        if (confirmAsk) { confirmAsk = null; t.render(); }
        else if (copyFrom) { copyFrom = null; t.render(); }
        else if (profileOpen) { profileOpen = false; t.render(); }
        else if (ptsOpen) { closePts(); }
        else if (switchAsk) { switchAsk = null; leaveEl = null; t.render(); }
    });

    /* ---------- preset / mode / inputs ---------- */
    document.addEventListener("click", function (ev) {
        var presetEl = ev.target && ev.target.closest ? ev.target.closest('[data-act^="fcPreset:"]') : null;
        if (presetEl) {
            var pid = (presetEl.getAttribute("data-act") || "").slice("fcPreset:".length);
            var pv = presetEl.getAttribute("data-key") || "custom";
            if (pv === "smart") { openTuning(); }
            else { cmd("preset", { id: pid, p: pv }); }
            return;
        }
        var el = ev.target && ev.target.closest ? ev.target.closest('[data-act^="fcMode:"]') : null;
        if (el) { cmd("mode", { id: (el.getAttribute("data-act") || "").slice(7), p: el.getAttribute("data-key") || "curve" }); }
    });
    var fxTimer = null;
    document.addEventListener("input", function (ev) {
        var el = ev.target;
        if (!el || !el.getAttribute || el.getAttribute("data-fcin") !== "fixedRange") { return; }
        var c = el.closest ? el.closest(".onyx-fan-detail") : null;
        if (!c) { return; }
        var fan = localFan(selId);
        if (!fan) { return; }
        var num = c.querySelector('[data-fcin="fixedPct"]'), big = c.querySelector("[data-fxbig]");
        if (num) { num.value = el.value; }
        if (big) { big.textContent = el.value + "%"; }
        fan.settings.fixedPct = parseFloat(el.value) || 0;
        if (fxTimer) { clearTimeout(fxTimer); }
        fxTimer = setTimeout(function () { cmd("fixed", { id: fan.id, p: clamp(Math.round(parseFloat(el.value) || 0), 0, 100) }); }, 350);
    });
    document.addEventListener("input", function (ev) {
        var el = ev.target;
        if (!el || el.id !== "onyx-fcnewname") { return; }
        saveNameDraft = el.value;
        var b = document.getElementById("onyx-fc-save");
        if (b) { b.disabled = el.value.trim().length === 0; }
    });
    document.addEventListener("input", function (ev) {
        var el = ev.target;
        if (!el || !el.getAttribute) { return; }
        var ti = el.getAttribute("data-draft-t");
        var pi = el.getAttribute("data-draft-p");
        if (ti == null && pi == null) { return; }
        var idx = parseInt(ti != null ? ti : pi, 10);
        if (!ptsDraft[idx]) { return; }
        var v = parseFloat(el.value);
        if (ti != null) { ptsDraft[idx][0] = isNaN(v) ? NaN : v; }
        else { ptsDraft[idx][1] = isNaN(v) ? NaN : v; }
    });
    document.addEventListener("keydown", function (ev) {
        if (ev.key !== "Enter" || !ev.target || ev.target.id !== "onyx-fcnewname") { return; }
        var b = document.getElementById("onyx-fc-save");
        if (b && !b.disabled) { ev.preventDefault(); b.click(); }
    });
    document.addEventListener("focusout", function (ev) {
        var a = ev.target;
        if (!a || !a.getAttribute) { return; }
        if (a.getAttribute("data-fcin") !== null || a.getAttribute("data-ptt") !== null || a.getAttribute("data-ptp") !== null) {
            setTimeout(function () { if (St.tab === "fancontrol" && !busy()) { t.render(); } }, 80);
        }
    });
    document.addEventListener("change", function (ev) {
        var el = ev.target;
        if (!el || !el.getAttribute || el.getAttribute("data-copy-target") == null) { return; }
        var any = false;
        document.querySelectorAll("[data-copy-target]").forEach(function (o) { if (o.checked) { any = true; } });
        var b = document.getElementById("onyx-fc-copy-go");
        if (b) { b.disabled = !any; }
    });
    document.addEventListener("change", function (ev) {
        var el = ev.target;
        if (!el || !el.getAttribute) { return; }
        if (el.getAttribute("data-ptt") !== null || el.getAttribute("data-ptp") !== null) {
            var fanm = localFan(selId);
            if (!fanm) { return; }
            var pidx = parseInt(el.getAttribute("data-ptt") !== null ? el.getAttribute("data-ptt") : el.getAttribute("data-ptp"), 10);
            var tEl = document.querySelector('[data-ptt="' + pidx + '"]'), pEl = document.querySelector('[data-ptp="' + pidx + '"]');
            if (!tEl || !pEl) { return; }
            var ptsm = (fanm.settings.curve || []).slice();
            clampPoint(ptsm, pidx, parseFloat(tEl.value), parseFloat(pEl.value));
            fanm.settings.curve = ptsm;
            cmd("curve", { id: fanm.id, pts: ptsm });
            return;
        }
        var nm = el.getAttribute("data-fcin");
        if (!nm) { return; }
        var fan = localFan(selId);
        if (!fan) { return; }
        var id = fan.id;
        if (nm === "minTemp" || nm === "minPct" || nm === "maxTemp" || nm === "maxPct") {
            var lv = { id: id };
            ["minTemp", "minPct", "maxTemp", "maxPct"].forEach(function (k) { var e2 = document.querySelector('[data-fcin="' + k + '"]'); if (e2) { var vv = parseFloat(e2.value); if (!isNaN(vv)) { lv[k] = vv; } } });
            cmd("linear", lv);
        } else if (nm === "fixedPct" || nm === "fixedRange") {
            var fv2 = clamp(Math.round(parseFloat(el.value) || 0), 0, 100); el.value = fv2; cmd("fixed", { id: id, p: fv2 });
        } else if (nm === "spinUp" || nm === "spinDown") {
            var upEl = document.querySelector('[data-fcin="spinUp"]'), dnEl = document.querySelector('[data-fcin="spinDown"]');
            var uv = upEl ? parseFloat(upEl.value) : NaN, dv = dnEl ? parseFloat(dnEl.value) : NaN;
            cmd("spin", { id: id, up: isNaN(uv) ? null : clamp(uv, 0, 100), down: isNaN(dv) ? null : clamp(dv, 0, 100) });
        } else if (nm === "startPct" || nm === "stopPct" || nm === "allowStop") {
            var cv = { id: id };
            var stEl = document.querySelector('[data-fcin="startPct"]');
            var spEl = document.querySelector('[data-fcin="stopPct"]');
            if (stEl && stEl.value !== "") { var sv = parseFloat(stEl.value); if (!isNaN(sv)) { cv.start = clamp(sv, 0, 100); } }
            if (spEl && spEl.value !== "") { var pv = parseFloat(spEl.value); if (!isNaN(pv)) { cv.stop = clamp(pv, 0, 100); } }
            var allowEl = document.querySelector('[data-fcin="allowStop"]');
            if (allowEl) { cv.allowStop = !!allowEl.checked; }
            cmd("calValues", cv);
        }
    });
    document.addEventListener("dblclick", function (ev) {
        var el = ev.target && ev.target.closest ? ev.target.closest("[data-fcname]") : null;
        if (!el) { return; }
        renameId = el.getAttribute("data-fcname");
        t.render();
        setTimeout(function () { var f = document.getElementById("onyx-fcname-in"); if (f) { f.focus(); f.select(); } }, 0);
    });
})();
