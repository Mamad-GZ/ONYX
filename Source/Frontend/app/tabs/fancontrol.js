(function () {
    "use strict";
    var t = window.ONYX;
    if (!t) { return; }
    var w = t.post, x = t.esc, F = t.fa, St = t.state;

    function FT(k) { var v = t.T(k); if (v !== k) { return v; } return t.isEn() ? k : F(k); }

    var S = null;
    var intro = null;
    var ptsOpen = null;
    var renameId = null;
    var ident = {};
    var idTimer = null;
    var switchAsk = null;
    var leaveEl = null;
    var openSent = false;
    var liveTimer = null;
    var saveNameOpen = false;
    var renameOpen = false;

    function cmd(key, payload) {
        w({ action: "fanCmd", key: key, value: payload || {} });
    }

    function live() {
        w({ action: "fanLive" });
    }

    function ensure() {
        if (!openSent) {
            openSent = true;
            w({ action: "fanOpen" });
            setTimeout(function () {
                if (!S) { w({ action: "fanOpen" }); }
            }, 4000);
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
                if (act && St.tab === "fancontrol" && !busy()) { t.render(); }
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
            if (St.tab === "fancontrol" && !busy()) { t.render(); }
        }
    }
    if (window.chrome && window.chrome.webview) {
        window.chrome.webview.addEventListener("message", function (ev) { onNativeMsg(ev.data); });
    }
    window.addEventListener("message", function (ev) { onNativeMsg(ev.data); });

    function sw(on, act, key, locked) {
        var i = t.sw(on);
        return '<button data-act="' + act + '"' + (key ? ' data-key="' + x(String(key)) + '"' : "") + ' data-on="' + (on ? "1" : "0") + '"' + (locked ? ' disabled aria-disabled="true"' : '') + ' style="' + i.track + (locked ? 'opacity:.5;cursor:not-allowed;' : '') + '"><span style="' + i.knob + '"></span></button>';
    }

    var card = "background:var(--gc-surface);border:1px solid var(--gc-hairline);border-radius:var(--onyx-control-radius,6px);corner-shape:var(--onyx-card-corner,round);padding:16px 18px;";
    var btn = "height:32px;padding:0 14px;border-radius:var(--onyx-control-radius,6px);border:1px solid var(--gc-hairline-strong);background:transparent;color:var(--gc-text);font-size:12.5px;font-weight:600;cursor:pointer;font-family:inherit;";
    var btnP = btn + "background:var(--gc-violet);border-color:var(--gc-violet);color:#fff;";
    var inp = "height:30px;padding:0 8px;border-radius:6px;border:1px solid var(--gc-hairline-strong);background:var(--gc-bg);color:var(--gc-text);font-size:12.5px;font-family:inherit;width:64px;text-align:center;";
    var lbl = "font-size:11.5px;color:var(--gc-text-mid);font-weight:600;";

    function pc(v) { return v == null ? "—" : (Math.round(v * 10) / 10); }

    function srcName(id) {
        if (!S) { return "—"; }
        for (var i = 0; i < S.sources.length; i++) { if (S.sources[i].id === id) { return S.sources[i].name; } }
        return "—";
    }

    function curTemp(fan) {
        if (!S) { return null; }
        for (var i = 0; i < S.sources.length; i++) { if (S.sources[i].id === fan.settings.source) { return S.sources[i].value; } }
        return null;
    }

    /* interactive graph: click adds a point, right-click on a point removes it */
    var GVW = 260, GVH = 150, PX0 = 34, PY0 = 10, PW = 218, PH = 104, GT0 = 20, GT1 = 105;

    function gx(t) { return PX0 + (Math.max(GT0, Math.min(GT1, t)) - GT0) / (GT1 - GT0) * PW; }
    function gy(p) { return PY0 + PH - Math.max(0, Math.min(100, p)) / 100 * PH; }

    function localFan(id) {
        if (!S) { return null; }
        for (var i = 0; i < (S.fans || []).length; i++) { if (S.fans[i].id === id) { return S.fans[i]; } }
        return null;
    }

    function extPts(pts) {
        if (!pts.length) { return []; }
        return [[GT0, pts[0][1]]].concat(pts, [[GT1, pts[pts.length - 1][1]]]);
    }

    function curveSvg(fan) {
        var pts = (fan.settings && fan.settings.curve) || [];
        var grid = "";
        [30, 45, 60, 75, 90, 105].forEach(function (t) {
            var xx = gx(t).toFixed(1);
            grid += '<line x1="' + xx + '" y1="' + PY0 + '" x2="' + xx + '" y2="' + (PY0 + PH) + '" stroke="var(--gc-hairline)" stroke-dasharray="2 4"/>';
            grid += '<text x="' + xx + '" y="' + (PY0 + PH + 12) + '" text-anchor="middle" font-size="8" fill="var(--gc-text-low)">' + t + "</text>";
        });
        [0, 25, 50, 75, 100].forEach(function (pp) {
            var yy = gy(pp).toFixed(1);
            grid += '<line x1="' + PX0 + '" y1="' + yy + '" x2="' + (PX0 + PW) + '" y2="' + yy + '" stroke="var(--gc-hairline)" stroke-dasharray="2 4"/>';
            grid += '<text x="' + (PX0 - 4) + '" y="' + (parseFloat(yy) + 3).toFixed(1) + '" text-anchor="end" font-size="8" fill="var(--gc-text-low)">' + pp + "</text>";
        });
        grid += '<rect x="' + PX0 + '" y="' + PY0 + '" width="' + PW + '" height="' + PH + '" fill="none" stroke="var(--gc-hairline-strong)" rx="4"/>';
        grid += '<text x="' + (PX0 + PW / 2) + '" y="' + (GVH - 6) + '" text-anchor="middle" font-size="9.5" font-weight="700" fill="var(--gc-text-mid)">' + FT("\u062f\u0645\u0627 (\u00B0C)") + "</text>";
        grid += '<text x="11" y="' + (PY0 + PH / 2) + '" text-anchor="middle" font-size="9.5" font-weight="700" fill="var(--gc-text-mid)" transform="rotate(-90 11 ' + (PY0 + PH / 2) + ')">' + FT("\u062f\u0648\u0631 \u0641\u0646 (%)") + "</text>";
        var area = "", poly = "";
        var ext = extPts(pts);
        if (ext.length) {
            poly = ext.map(function (p) { return gx(p[0]).toFixed(1) + "," + gy(p[1]).toFixed(1); }).join(" ");
            area = '<polygon points="' + poly + " " + (PX0 + PW) + "," + (PY0 + PH) + " " + PX0 + "," + (PY0 + PH) + '" fill="rgba(124,92,255,.14)" stroke="none"/>';
        }
        var mark = "";
        var temp = curTemp(fan);
        if (temp != null) {
            var mx = gx(temp).toFixed(1);
            mark = '<line x1="' + mx + '" y1="' + PY0 + '" x2="' + mx + '" y2="' + (PY0 + PH) + '" stroke="#1fe0a8" stroke-width="1" stroke-dasharray="3 3"/>';
        }
        var dots = pts.map(function (p, idx) {
            return '<circle data-fcdel="' + idx + '" cx="' + gx(p[0]).toFixed(1) + '" cy="' + gy(p[1]).toFixed(1) + '" r="4" fill="var(--gc-violet)" stroke="var(--gc-bg)" stroke-width="1.5" style="cursor:grab;touch-action:none;"/>';
        }).join("");
        return '<svg data-fcg="' + x(fan.id) + '" width="100%" viewBox="0 0 ' + GVW + " " + GVH + '" preserveAspectRatio="xMidYMid meet" style="direction:ltr;display:block;background:var(--gc-bg);border:1px solid var(--gc-hairline);border-radius:8px;cursor:crosshair;touch-action:manipulation;">'
            + grid + area + '<polyline points="' + poly + '" fill="none" stroke="var(--gc-violet)" stroke-width="2"/>' + mark + dots + "</svg>";
    }

    function curveArea(fan) {
        return '<div style="margin-top:10px;">' + curveSvg(fan)
            + '<div style="' + lbl + 'margin-top:5px;line-height:1.8;">' + FT("\u0628\u0631\u0627\u06cc \u0627\u0641\u0632\u0648\u062f\u0646 \u0646\u0642\u0637\u0647 \u0631\u0648\u06cc \u0646\u0645\u0648\u062f\u0627\u0631 \u06a9\u0644\u06cc\u06a9 \u06a9\u0646\u06cc\u062f\u061b \u0628\u0631\u0627\u06cc \u062d\u0630\u0641\u060c \u0631\u0648\u06cc \u0646\u0642\u0637\u0647 \u06a9\u0644\u06cc\u06a9 \u0631\u0627\u0633\u062a \u06a9\u0646\u06cc\u062f.") + "</div>"
            + '<div style="display:flex;gap:8px;margin-top:8px;flex-wrap:wrap;">'
            + '<button class="fcbtn" data-act="fcPts" data-key="' + x(fan.id) + '" style="' + btn + '">' + FT("\u0648\u06cc\u0631\u0627\u06cc\u0634 \u0646\u0642\u0627\u0637") + "</button></div></div>";
    }

    function linRows(fan) {
        var s = fan.settings;
        return '<div style="margin-top:12px;display:flex;gap:12px;flex-wrap:wrap;align-items:center;">'
            + '<label style="' + lbl + '">' + FT("شروع از") + ' <input type="number" data-fcin="minTemp" value="' + pc(s.minTemp) + '" style="' + inp + '"> °C</label>'
            + '<label style="' + lbl + '">' + FT("در") + ' <input type="number" data-fcin="minPct" value="' + pc(s.minPct) + '" style="' + inp + '"> %</label>'
            + '<label style="' + lbl + '">' + FT("حداکثر در") + ' <input type="number" data-fcin="maxTemp" value="' + pc(s.maxTemp) + '" style="' + inp + '"> °C</label>'
            + '<label style="' + lbl + '"><input type="number" data-fcin="maxPct" value="' + pc(s.maxPct) + '" style="' + inp + '"> %</label>'
            + '<button class="fcbtn" data-act="fcLinSave" data-key="' + x(fan.id) + '" style="' + btnP + '">' + FT("اعمال خطی") + "</button></div>";
    }

    function identBtn(fan) {
        var until = ident[fan.id] || 0;
        var rem = Math.ceil((until - Date.now()) / 1000);
        var act = fan.identifying === true || rem > 0;
        if (act && rem <= 0) { rem = 1; }
        var st = btn + "flex:none;padding:0 10px;color:var(--gc-violet);border-color:rgba(124,92,255,.55);" + (act ? "background:var(--gc-violet-dim,rgba(124,92,255,.14));animation:gcPulse 1s ease-in-out infinite;" : "");
        if (act) {
            return '<button class="fcbtn" data-act="fcIdentifyStop" data-key="' + x(fan.id) + '" title="' + FT("شناسایی را متوقف کنید و سرعت قبلی فن را بازگردانید") + '" style="' + st + '">\u25A0 ' + FT("توقف") + "</button>";
        }
        return '<button class="fcbtn" data-act="fcIdentify" data-key="' + x(fan.id) + '" title="' + FT("برای 7 ثانیه با حداکثر سرعت کار می‌کند تا این فن را پیدا کنید") + '" style="' + st + '">\u25D1 ' + FT("شناسایی") + "</button>";
    }

    function aioChip() {
        if (!S || !S.aioDevice) { return ""; }
        var conf = !S.aioSuspect;
        return '<div style="display:inline-flex;align-items:center;gap:6px;margin-top:7px;font-size:11px;font-weight:700;padding:3px 11px;border-radius:999px;border:1px solid ' + (conf ? "rgba(64,180,255,.5);color:#40b4ff;background:rgba(64,180,255,.08);" : "rgba(255,180,60,.5);color:#ffb43c;background:rgba(255,180,60,.07);") + '">' + (conf ? FT("خنک‌کننده آب (AIO) شناسایی شد") : FT("شواهد احتمالی خنک‌کننده آب")) + ": " + x(S.aioDevice) + "</div>";
    }

    function aioBadge(fan) {
        if (fan.aio === "confirmed") {
            return '<span style="font-size:10px;font-weight:800;color:#40b4ff;border:1px solid rgba(64,180,255,.55);border-radius:999px;padding:1px 8px;flex:none;">AIO\u00B7\u067e\u0645\u067e</span>';
        }
        if (fan.aio === "suspect") {
            return '<span style="font-size:10px;font-weight:800;color:#ffb43c;border:1px dashed rgba(255,180,60,.6);border-radius:999px;padding:1px 8px;flex:none;">AIO\u061F</span>';
        }
        return "";
    }

    function aioBox(fan) {
        if (!fan.aio) { return ""; }
        var conf = fan.aio === "confirmed";
        var active = (ident[fan.id] || 0) > Date.now() || fan.identifying === true;
        return '<div style="margin-top:10px;padding:9px 12px;border-radius:8px;font-size:11.5px;line-height:1.9;color:var(--gc-text-mid);border:1px solid ' + (conf ? "rgba(64,180,255,.45);background:rgba(64,180,255,.07);" : "rgba(255,180,60,.4);background:rgba(255,180,60,.06);") + '">'
            + '<b style="color:' + (conf ? "#40b4ff" : "#ffb43c") + ';">' + (conf ? FT("این خروجی هدر پمپ/واترکولینگ است") : FT("احتمال اتصال به AIO")) + "</b>" + (fan.aioreason ? " \u2014 " + x(fan.aioreason) : "")
            + (active ? '<div style="margin-top:3px;color:#40b4ff;font-weight:700;">' + FT("در حال ۷ ثانیه با حداکثر سرعت") + "</div>" : "")
            + '<div style="margin-top:4px;"><b>' + FT("راهنمای شناسایی فن‌های AIO") + ":</b> " + FT("اگر تغییری در صدا یا دور فن حس نکردید، این فن احتمالاً بخشی از سیستم خنک‌کننده آب است؛ چرخش پروانه را کنار کیس یا از پنل شیشه‌ای بررسی کنید، یا هدر اتصال را با دفترچه مادربرد تطبیق دهید.") + "</div></div>";
    }

    function fixedArea(fan) {
        var v = fan.settings.fixedPct == null ? 50 : Math.round(fan.settings.fixedPct);
        return '<div style="margin-top:12px;">'
            + '<div style="display:flex;align-items:center;gap:12px;flex-wrap:wrap;">'
            + '<input type="range" min="0" max="100" step="1" value="' + v + '" data-fcin="fixedRange" style="flex:1;min-width:140px;accent-color:var(--gc-violet);cursor:pointer;">'
            + '<input type="number" min="0" max="100" value="' + v + '" data-fcin="fixedPct" style="' + inp + 'width:60px;">'
            + '<span style="' + lbl + '">%</span>'
            + '<b data-fxbig style="font-size:16px;font-weight:800;color:var(--gc-violet);min-width:48px;text-align:center;font-family:var(--font-latin);">' + v + '%</b>'
            + '</div>'
            + '<div style="' + lbl + 'margin-top:6px;">' + FT("سرعت ثابت مستقل از دما حفظ می‌شود") + "</div></div>";
    }

    var EYE_OFF = '<svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="vertical-align:-2px;"><path d="M9.9 4.24A9.1 9.1 0 0 1 12 4c6.5 0 10 8 10 8a18.5 18.5 0 0 1-2.16 3.19M6.6 6.6A18.9 18.9 0 0 0 2 12s3.5 8 10 8a9.1 9.1 0 0 0 5.4-1.6"/><path d="M14.1 14.1a3 3 0 1 1-4.2-4.2"/><path d="m2 2 20 20"/></svg>';

    var LOCK_BADGE = '<span title="' + FT("توسط خمینه هوشمند فن گرافیک کنترل می‌شود") + '" style="display:inline-flex;flex:none;color:#ffb43c;"><svg width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round"><rect x="4" y="11" width="16" height="10" rx="2"/><path d="M8 11V7a4 4 0 0 1 8 0v4"/></svg></span>';

    function lockOv(fan) {
        if (!fan.locked) { return ""; }
        var scan = fan.owner === "TemporarilySuspended";
        return '<div style="position:absolute;inset:0;z-index:6;border-radius:inherit;background:rgba(10,9,18,.74);display:flex;flex-direction:column;align-items:center;justify-content:center;gap:8px;cursor:not-allowed;text-align:center;padding:14px;">'
            + '<svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="#ffb43c" stroke-width="2" stroke-linecap="round"><rect x="4" y="11" width="16" height="10" rx="2"/><path d="M8 11V7a4 4 0 0 1 8 0v4"/></svg>'
            + '<div style="font-size:12.5px;font-weight:800;color:#ffb43c;">' + (scan ? FT("در حال استفاده توسط اسکن تیون گرافیک") : FT("توسط خمینه هوشمند فن گرافیک کنترل می‌شود")) + "</div>"
            + '<div style="font-size:11px;color:var(--gc-text-mid);">' + (scan ? FT("بعد از پایان اسکن خودکار آزاد می‌شود") : FT("در تب تیون گرافیک — کرو فن هوشمند")) + "</div></div>";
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


    function fanCard(fan, idx, total) {
        var s = fan.settings || {};
        var temp = curTemp(fan);
        var head = '<div style="display:flex;align-items:center;justify-content:space-between;gap:10px;flex-wrap:wrap;">'
            + '<div style="min-width:0;">' + (renameId === fan.id
                ? '<div style="display:flex;gap:6px;align-items:center;flex-wrap:wrap;"><input id="onyx-fcname-in" value="' + x(fan.name) + '" style="' + inp + 'width:170px;max-width:44vw;text-align:right;">'
                  + '<button class="fcbtn" data-act="fcNameSave" data-key="' + x(fan.id) + '" style="' + btnP + 'height:28px;">' + FT("ذخیره") + '</button>'
                  + '<button class="fcbtn" data-act="fcNameCancel" style="' + btn + 'height:28px;">' + FT("انصراف") + '</button></div>'
                : '<div style="display:flex;align-items:center;gap:5px;min-width:0;">' + (fan.canControl ? '<span style="display:inline-flex;flex-direction:column;justify-content:center;gap:1px;flex:none;margin-inline-end:3px;">' + '<button class="fcbtn" data-act="fcMoveUp" data-key="' + x(fan.id) + '" title="' + FT("انتقال به بالا") + '"' + (idx === 0 ? " disabled" : "") + ' style="background:none;border:none;padding:1px 2px;line-height:0;display:flex;cursor:pointer;color:var(--gc-text-low);' + (idx === 0 ? "opacity:.28;cursor:default;" : "") + '"><svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.6" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M12 19V5M5 12l7-7 7 7"/></svg></button>' + '<button class="fcbtn" data-act="fcMoveDown" data-key="' + x(fan.id) + '" title="' + FT("انتقال به پایین") + '"' + (idx >= total - 1 ? " disabled" : "") + ' style="background:none;border:none;padding:1px 2px;line-height:0;display:flex;cursor:pointer;color:var(--gc-text-low);' + (idx >= total - 1 ? "opacity:.28;cursor:default;" : "") + '"><svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.6" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M12 5v14M19 12l-7 7-7-7"/></svg></button></span>' : "") + '<span data-fcname="' + x(fan.id) + '" title="' + FT("برای تغییر نام دوباره کلیک کنید") + '" style="font-size:14px;font-weight:700;color:var(--gc-text);cursor:pointer;overflow:hidden;text-overflow:ellipsis;white-space:nowrap;">' + x(fan.name) + '</span>'
                  + '<button class="fcbtn" data-act="fcNameEdit" data-key="' + x(fan.id) + '" title="' + FT("برچسب دلخواه برای این فن") + '" style="background:none;border:none;cursor:pointer;color:var(--gc-text-low);font-size:13px;padding:0 3px;line-height:1;flex:none;">✎</button>'
                  + (fan.canControl ? '<button class="fcbtn" data-act="fcHide" data-key="' + x(fan.id) + '" title="' + FT("پنهان کردن این فن") + '" style="background:none;border:none;cursor:pointer;color:var(--gc-text-low);padding:0 3px;line-height:1;flex:none;">' + EYE_OFF + "</button>" : "")
                  + ' <span style="font-size:10px;color:var(--gc-text-mid);font-weight:600;border:1px solid var(--gc-hairline);border-radius:999px;padding:1px 7px;flex:none;">' + x(fan.group || "") + '</span>' + aioBadge(fan) + (fan.locked ? LOCK_BADGE : "") + '</div>')
            + '<div style="' + lbl + 'margin-top:3px;">' + FT("منبع دما") + ": " + x(srcName(s.source)) + (temp != null ? " · " + pc(temp) + "°C" : "") + "</div></div>"
            + '<div style="display:flex;align-items:center;gap:10px;flex-wrap:wrap;">'
            + '<div style="text-align:center;min-width:56px;"><div style="font-size:16px;font-weight:800;color:var(--gc-text);">' + (fan.rpm == null ? "—" : Math.round(fan.rpm)) + '</div><div style="' + lbl + '">RPM</div></div>'
            + '<div style="text-align:center;min-width:44px;"><div style="font-size:16px;font-weight:800;color:' + (s.enabled ? "#1fe0a8" : "var(--gc-text)") + ';">' + (fan.duty == null ? "—" : Math.round(fan.duty) + "%") + '</div><div style="' + lbl + '">' + FT("دور فعلی") + "</div></div>"
            + (fan.canControl ? identBtn(fan) + sw(!!s.enabled, "fcEnable", fan.id, fan.locked) : '<span style="' + lbl + '">' + FT("قابل کنترل نیست") + "</span>")
            + "</div></div>";
        if (!fan.canControl) { return '<div data-fccard="' + x(fan.id) + '" style="' + card + 'opacity:.55;">' + head + "</div>"; }
        var sel = '<select data-fcin="source" class="fc-src" style="height:30px;border-radius:6px;border:1px solid var(--gc-hairline-strong);background:var(--gc-bg);color:var(--gc-text);font-size:12px;font-family:inherit;max-width:320px;color-scheme:dark;">'
            + (S.sources || []).map(function (o) {
                return '<option value="' + x(o.id) + '"' + (o.id === s.source ? " selected" : "") + ">" + x(o.name) + (o.value != null ? " (" + Math.round(o.value) + "°C)" : "") + "</option>";
            }).join("") + "</select>";
        var controls = '<div style="margin-top:12px;display:flex;gap:10px;align-items:center;flex-wrap:wrap;">'
            + '<span style="' + lbl + '">' + FT("منبع دما") + ":</span>" + sel
            + "</div>"
            + '<div style="margin-top:10px;display:flex;gap:10px;align-items:center;flex-wrap:wrap;">'
            + '<span style="' + lbl + ';">' + FT("حالت") + ":</span>"
            + t.seg("fcMode:" + x(fan.id), [{ v: "curve", label: FT("منحنی") }, { v: "linear", label: FT("خطی") }, { v: "fixed", label: FT("دور ثابت") }], s.mode, { sm: true })
            + "</div>"
            + '<div style="margin-top:10px;display:flex;gap:12px;flex-wrap:wrap;align-items:center;">'
            + '<label style="' + lbl + '" title="' + FT("مدت افزایش دور فن بر حسب ثانیه. فن در همین مدت به هدف جدید می‌رسد، فارغ از میزان تغییر درصد؛ اگر هدف وسط راه جابه‌جا شود، از موقعیت فعلی به‌نرمی ادامه می‌دهد. 0 = بدون تأخیر (پرش آنی). این محدودیت روی فرمان واقعی سخت‌افزار اعمال می‌شود، نه فقط نمایش.") + '">' + FT("مدت افزایش") + ' <input type="number" step="0.5" min="0" max="100" data-fcin="spinUp" value="' + (s.spinUp == null ? 12 : s.spinUp) + '" style="' + inp + 'width:52px;"> ' + FT("ثانیه") + ' <span style="margin-inline-start:2px;width:14px;height:14px;display:inline-flex;align-items:center;justify-content:center;border-radius:99px;border:1px solid var(--gc-text-low);color:var(--gc-text-low);font-size:10px;font-weight:800;cursor:help;line-height:1;">?</span></label>'
            + '<label style="' + lbl + '" title="' + FT("مدت کاهش دور فن بر حسب ثانیه؛ فن در همین مدت به هدف پایین‌تر می‌رسد و از افت ناگهانی جلوگیری می‌شود. 0 = بدون تأخیر.") + '">' + FT("مدت کاهش") + ' <input type="number" step="0.5" min="0" max="100" data-fcin="spinDown" value="' + (s.spinDown == null ? 6 : s.spinDown) + '" style="' + inp + 'width:52px;"> ' + FT("ثانیه") + ' <span style="margin-inline-start:2px;width:14px;height:14px;display:inline-flex;align-items:center;justify-content:center;border-radius:99px;border:1px solid var(--gc-text-low);color:var(--gc-text-low);font-size:10px;font-weight:800;cursor:help;line-height:1;">?</span></label>'
            + "</div>"
            + '<div style="margin-top:12px;">' + (s.mode === "linear" ? linRows(fan) : s.mode === "fixed" ? fixedArea(fan) : curveArea(fan)) + "</div>"
            + aioBox(fan);
        var body = head + controls;
        if (fan.locked) { body = '<fieldset disabled style="border:0;padding:0;margin:0;min-width:0;display:block;">' + body + "</fieldset>"; }
        return '<div data-fccard="' + x(fan.id) + '" style="' + card + 'position:relative;">' + body + lockOv(fan) + "</div>";
    }

    function profileBar() {
        var chips = (S.profiles || []).map(function (p) {
            var on = p.name === S.active;
            return '<button data-act="fcProfile" data-key="' + x(p.name) + '" style="' + (on ? btnP : btn) + '">' + x(F(p.name)) + "</button>";
        }).join("");
        var active = (S.profiles || []).filter(function (p) { return p.name === S.active; })[0];
        var custom = active && !active.builtin;
        var saveBox = saveNameOpen
            ? '<input id="onyx-fcnewname" placeholder="' + FT("نام پروفایل") + '" style="' + inp + 'width:150px;text-align:right;">'
              + '<button class="fcbtn" data-act="fcSaveDo" style="' + btnP + '">' + FT("ذخیره") + "</button>"
              + '<button class="fcbtn" data-act="fcSaveCancel" style="' + btn + '">' + FT("انصراف") + "</button>"
            : '<button class="fcbtn" data-act="fcSaveBtn" style="' + btn + '">' + FT("ذخیره به‌عنوان…") + "</button>";
        var renBox = renameOpen
            ? '<input id="onyx-fcrename" placeholder="' + FT("نام جدید") + '" style="' + inp + 'width:130px;text-align:right;">'
              + '<button class="fcbtn" data-act="fcRenameDo" style="' + btnP + '">' + FT("ثبت") + "</button>"
              + '<button class="fcbtn" data-act="fcRenameCancel" style="' + btn + '">' + FT("انصراف") + "</button>"
            : (custom ? '<button class="fcbtn" data-act="fcRenameBtn" style="' + btn + '">' + FT("تغییر نام") + "</button>" : "");
        return '<div style="display:flex;align-items:center;gap:8px;flex-wrap:wrap;">'
            + '<span style="font-size:12.5px;font-weight:800;color:var(--gc-text);">' + FT("پروفایل") + ":</span>" + chips
            + (S.dirty ? '<span style="font-size:10px;font-weight:800;color:#ffb43c;border:1px dashed rgba(255,180,60,.6);border-radius:999px;padding:2px 9px;">' + FT("تغییرات ذخیره‌نشده") + "</span>" : "")
            + (S.dirty ? '<button class="fcbtn" data-act="fcDiscard" style="' + btn + 'height:28px;">' + FT("بازگردانی") + "</button>" : "")
            + '<span style="width:1px;height:20px;background:var(--gc-hairline);"></span>'
            + saveBox + renBox
            + (custom ? '<button class="fcbtn" data-act="fcDeleteBtn" data-key="' + x(S.active) + '" style="' + btn + 'color:#ff2e63;border-color:#ff2e63;">' + FT("حذف") + "</button>" : "")
            + "</div>";
    }

    function hiddenBar() {
        if (!S) { return ""; }
        var hid = (S.fans || []).filter(function (f) { return f.canControl && f.hidden; });
        if (!hid.length) { return ""; }
        return '<div style="display:flex;align-items:center;gap:10px;flex-wrap:wrap;padding:9px 14px;border-radius:var(--onyx-control-radius,6px);border:1px dashed var(--gc-hairline-strong);background:rgba(255,255,255,.02);">'
            + '<span style="display:inline-flex;align-items:center;gap:7px;font-size:12.5px;color:var(--gc-text-mid);font-weight:700;">' + EYE_OFF + hid.length + " " + FT("فن پنهان شده") + "</span>"
            + hid.map(function (f) { return '<button class="fcbtn" data-act="fcShow" data-key="' + x(f.id) + '" title="' + FT("نمایش دوباره") + '" style="' + btn + 'height:26px;font-size:11.5px;padding:0 10px;">' + x(f.name) + " \u21BA</button>"; }).join("")
            + '<button class="fcbtn" data-act="fcUnhide" style="' + btnP + 'margin-inline-start:auto;height:28px;">' + FT("نمایش فن‌های پنهان") + "</button></div>";
    }

    function suggestBanner() {
        if (!S || !S.suggested || S.suggested === S.active) { return ""; }
        return '<div style="display:flex;align-items:center;justify-content:space-between;gap:10px;padding:10px 14px;border-radius:var(--onyx-control-radius,6px);background:rgba(124,92,255,.12);border:1px solid var(--gc-hairline);">'
            + '<span style="font-size:12.5px;color:var(--gc-text);">' + FT("بر اساس سخت‌افزار شما پروفایل") + " <b>" + x(F(S.suggested)) + "</b> " + FT("پیشنهاد می‌شه.") + "</span>"
            + '<button class="fcbtn" data-act="fcProfile" data-key="' + x(S.suggested) + '" style="' + btnP + '">' + FT("اعمال پیشنهاد") + "</button></div>";
    }

    function conflictBanner() {
        if (!S || !(S.conflicts || []).length) { return ""; }
        var names = S.conflicts.map(function (c) { return c.name; }).join("، ");
        return '<div style="display:flex;align-items:center;justify-content:space-between;gap:10px;padding:10px 14px;border-radius:var(--onyx-control-radius,6px);background:rgba(255,46,99,.10);border:1px solid rgba(255,46,99,.4);">'
            + '<span style="font-size:12.5px;color:var(--gc-text);">' + FT("این برنامه‌ها هم‌زمان دارن فن‌ها رو کنترل می‌کنن و ممکنه تداخل ایجاد کنن:") + " <b>" + x(names) + "</b></span>"
            + '<button class="fcbtn" data-act="fcCloseOthers" style="' + btn + 'color:#ff2e63;border-color:#ff2e63;">' + FT("بستن این برنامه‌ها") + "</button></div>";
    }

    function busy() {
        if (ptsOpen || renameId || drag) { return true; }
        var a = document.activeElement;
        if (a && a.getAttribute) {
            if (a.getAttribute("data-fcin") !== null || a.getAttribute("data-ptt") !== null || a.getAttribute("data-ptp") !== null) { return true; }
            if (a.id === "onyx-fcnewname" || a.id === "onyx-fcrename" || a.id === "onyx-fcname-in" || a.id === "onyx-fcswname") { return true; }
        }
        return false;
    }

    function collectPts(fan) {
        var pts = [];
        var max = Math.min(12, (fan.settings.curve || []).length);
        for (var i = 0; i < max; i++) {
            var tt = document.querySelector('[data-ptt="' + i + '"]');
            var pp = document.querySelector('[data-ptp="' + i + '"]');
            if (tt && pp) {
                var av = parseFloat(tt.value), bv = parseFloat(pp.value);
                if (!isNaN(av) && !isNaN(bv)) { pts.push([Math.round(Math.max(15, Math.min(120, av)) * 2) / 2, Math.max(0, Math.min(100, Math.round(bv)))]); }
            }
        }
        return pts;
    }

    function ptsModal() {
        if (!ptsOpen) { return ""; }
        var fan = localFan(ptsOpen);
        if (!fan) { ptsOpen = null; return ""; }
        var pts = (fan.settings.curve || []).slice(0, 12);
        var rows = pts.map(function (p, i2) {
            return '<div style="display:flex;gap:8px;align-items:center;margin-bottom:6px;direction:ltr;">'
                + '<input type="number" step="0.5" min="15" max="120" value="' + pc(p[0]) + '" data-ptt="' + i2 + '" style="' + inp + 'width:64px;">'
                + '<span style="' + lbl + '">\u00B0C \u2192</span>'
                + '<input type="number" step="1" min="0" max="100" value="' + pc(p[1]) + '" data-ptp="' + i2 + '" style="' + inp + 'width:58px;">'
                + '<span style="' + lbl + '">%</span>'
                + '<button class="fcbtn" data-act="fcPtDel" data-key="' + i2 + '" style="' + btn + 'padding:0 10px;color:#ff2e63;border-color:#ff2e63;">\u2715</button></div>';
        }).join("");
        return '<div style="position:fixed;inset:0;background:rgba(0,0,0,.55);display:flex;align-items:center;justify-content:center;z-index:9998;" data-act="fcPtsBg">'
            + '<div style="width:min(430px,92vw);max-height:82vh;overflow:auto;background:var(--gc-surface);border:1px solid var(--gc-hairline-strong);border-radius:14px;padding:20px 22px;box-shadow:0 24px 80px rgba(0,0,0,.5);" data-act="fcPtsStop">'
            + '<div style="font-size:15px;font-weight:800;color:var(--gc-text);margin-bottom:2px;">' + FT("\u0646\u0642\u0627\u0637 \u0645\u0646\u062d\u0646\u06cc") + ' \u2014 ' + x(fan.name) + "</div>"
            + '<div style="' + lbl + 'margin-bottom:12px;">' + FT("\u0628\u0631\u0627\u06cc \u0627\u0641\u0632\u0648\u062f\u0646 \u0646\u0642\u0637\u0647 \u0631\u0648\u06cc \u0646\u0645\u0648\u062f\u0627\u0631 \u06a9\u0644\u06cc\u06a9 \u06a9\u0646\u06cc\u062f") + "</div>"
            + '<div style="direction:ltr;">' + rows + "</div>"
            + '<div style="display:flex;gap:8px;margin-top:12px;flex-wrap:wrap;justify-content:space-between;align-items:center;">'
            + '<button class="fcbtn" data-act="fcPtAdd" style="' + btn + 'color:var(--gc-violet);border-color:rgba(124,92,255,.55);">+ ' + FT("افزودن نقطه") + "</button>"
            + '<span style="display:flex;gap:8px;">'
            + '<button class="fcbtn" data-act="fcPtsSave" style="' + btnP + '">' + FT("\u0630\u062e\u06cc\u0631\u0647") + "</button>"
            + '<button class="fcbtn" data-act="fcPtsClose" style="' + btn + '">' + FT("\u0628\u0633\u062a\u0646") + "</button></span></div></div></div>";
    }

    function switchDialog() {
        if (!switchAsk) { return ""; }
        var leave = switchAsk.to.indexOf("__leave__:") === 0;
        return '<div style="position:fixed;inset:0;background:rgba(0,0,0,.55);display:flex;align-items:center;justify-content:center;z-index:9999;">'
            + '<div style="width:min(470px,92vw);background:var(--gc-surface);border:1px solid var(--gc-hairline-strong);border-radius:14px;padding:20px 22px;box-shadow:0 24px 80px rgba(0,0,0,.5);">'
            + '<div style="font-size:15px;font-weight:800;color:var(--gc-text);margin-bottom:4px;">' + (leave ? FT("خروج از کنترل فن") : FT("تغییر پروفایل")) + "</div>"
            + '<div style="font-size:12.5px;color:var(--gc-text-mid);line-height:2;margin-bottom:12px;">' + FT("تغییرات ذخیره‌نشده دارید. قبل از ادامه، چه می‌خواهید بکنید؟") + "</div>"
            + '<div style="display:flex;gap:8px;align-items:center;margin-bottom:14px;flex-wrap:wrap;">'
            + '<input id="onyx-fcswname" placeholder="' + FT("نام پروفایل") + '" style="' + inp + 'width:180px;text-align:right;">'
            + "</div>"
            + '<div style="display:flex;gap:8px;flex-wrap:wrap;justify-content:flex-end;">'
            + '<button class="fcbtn" data-act="fcSwSave" style="' + btnP + '">' + FT("ذخیره و ادامه") + "</button>"
            + '<button class="fcbtn" data-act="fcSwDiscard" style="' + btn + 'color:#ff2e63;border-color:#ff2e63;">' + FT("حذف تغییرات") + "</button>"
            + '<button class="fcbtn" data-act="fcSwCancel" style="' + btn + '">' + FT("انصراف") + "</button></div></div></div>";
    }

    function introModal() {
        if (!intro) { return ""; }
        var conflicts = (S && S.conflicts) || [];
        var body;
        if (intro.scanning) {
            body = '<div style="text-align:center;padding:26px 0;"><div style="font-size:14px;font-weight:700;color:var(--gc-text);margin-bottom:8px;">' + FT("در حال شناسایی فن‌ها…") + "</div>"
                + '<div style="' + lbl + '">' + FT("لطفاً چند لحظه صبر کنید") + "</div></div>";
        } else {
            body = '<div style="font-size:12.5px;color:var(--gc-text-mid);line-height:2;margin-bottom:14px;">'
                + FT("با شروع این بخش، تمام فن‌های قابل شناسایی (کیس، مادربرد، کارت گرافیک) اسکن می‌شن. تا وقتی این قابلیت روشنه، کنترل فن‌ها دست ONYX هست.")
                + "</div>"
                + (conflicts.length
                    ? '<div style="padding:10px 12px;border-radius:8px;background:rgba(255,46,99,.08);border:1px solid rgba(255,46,99,.35);margin-bottom:14px;font-size:12.5px;color:var(--gc-text);">'
                      + FT("برنامه‌های زیر پیدا شدن که ممکنه تداخل ایجاد کنن:") + " <b>" + x(conflicts.map(function (c) { return c.name; }).join("، ")) + "</b>"
                      + '<label style="display:flex;gap:8px;align-items:center;margin-top:8px;cursor:pointer;"><input type="checkbox" id="onyx-fcclose" checked> ' + FT("قبل از شروع، این برنامه‌ها بسته بشن") + "</label></div>"
                    : "")
                + '<div style="display:flex;gap:8px;"><button class="fcbtn" data-act="fcStart" style="' + btnP + 'padding:0 26px;height:36px;">' + FT("شروع") + "</button>"
                + '<button class="fcbtn" data-act="fcIntroClose" style="' + btn + '">' + FT("بعدا") + "</button></div>";
        }
        return '<div style="position:fixed;inset:0;background:rgba(0,0,0,.55);display:flex;align-items:center;justify-content:center;z-index:9999;" data-act="fcIntroBg">'
            + '<div style="width:min(520px,92vw);background:var(--gc-surface);border:1px solid var(--gc-hairline-strong);border-radius:14px;padding:22px 24px;box-shadow:0 24px 80px rgba(0,0,0,.5);">'
            + '<div style="font-size:17px;font-weight:800;color:var(--gc-text);margin-bottom:4px;">' + FT("کنترل فن") + "</div>"
            + '<div style="' + lbl + 'margin-bottom:16px;">' + FT("شناسایی خودکار و مدیریت حرفه‌ای فن‌ها") + "</div>"
            + body + "</div></div>";
    }

    var FC_CSS = '<style>.fc-src{color-scheme:dark}.fc-src option{background:#1a1a22;color:#f1f1f4;padding:5px 8px;}.fc-src{background:#15151b;}input[type=range]{accent-color:var(--gc-violet);}</style>';

    window.renderFanControl = function () {
        ensure();
        if (!intro && !openSent) {
            try {
                if (!localStorage.getItem("onyxFanIntro")) { intro = { scanning: false }; }
            } catch (e) { }
        }
        if (!S) {
            return '<div data-mk="fc-load" style="display:flex;align-items:center;justify-content:center;min-height:60vh;">'
                + '<div style="display:flex;flex-direction:column;align-items:center;gap:12px;text-align:center;">'
                + '<span style="width:22px;height:22px;flex:none;border:3px solid var(--gc-hairline-strong);border-top-color:var(--gc-violet);border-radius:50%;animation:ngSpin .8s linear infinite;"></span>'
                + '<div style="font-size:14px;font-weight:700;color:var(--gc-text);">' + FT("در حال شناسایی سخت‌افزار…") + "</div>"
                + '<div style="' + lbl + '">' + FT("ممکنه چند ثانیه طول بکشه") + "</div></div>"
                + introModal() + "</div>";
        }
        var cfans = (S.fans || []).filter(function (f2) { return f2.canControl; });
        var fans = cfans.filter(function (f2b) { return !f2b.hidden; });
        var ro = (S.fans || []).filter(function (f3) { return !f3.canControl; });
        return FC_CSS + '<div data-mk="fc-root" style="display:flex;flex-direction:column;gap:14px;padding:22px 24px 26px;animation:ngRise .28s ease;">'
            + '<div style="display:flex;align-items:center;justify-content:space-between;gap:12px;flex-wrap:wrap;">'
            + '<div><h2 style="margin:0;font-size:18px;font-weight:800;color:var(--gc-text);">' + FT("کنترل فن") + "</h2>"
            + '<p style="margin:2px 0 0;' + lbl + '">' + FT("نمودار دور فن بر اساس دما — دقیق، پایدار و خودکار") + "</p>" + aioChip() + "</div>"
            + '<div style="display:flex;align-items:center;gap:10px;">'
            + '<span style="' + lbl + '">' + (S.engine ? FT("موتور فعال") : FT("غیرفعال")) + "</span>" + sw(!!S.engine, "fcEngine")
            + '<button class="fcbtn" data-act="fcScan" style="' + btn + '">' + FT("اسکن مجدد") + "</button></div></div>"
            + suggestBanner() + conflictBanner() + hiddenBar()
            + (intro ? "" : profileBar())
            + (cfans.length ? (fans.length ? '<div id="onyx-fangrid" style="display:grid;grid-template-columns:repeat(auto-fill,minmax(360px,1fr));gap:12px;align-items:start;">' + ordFans(fans).map(function (f5, i5) { return fanCard(f5, i5, fans.length); }).join("") + "</div>" : "")
                : '<div style="' + card + 'text-align:center;color:var(--gc-text-mid);font-size:13px;padding:26px;">' + FT("فن قابل کنترلی پیدا نشد. با «اسکن مجدد» دوباره تلاش کنید.") + "</div>")
            + (ro.length ? '<details style="' + card + 'opacity:.75;"><summary style="font-size:12.5px;color:var(--gc-text-mid);cursor:pointer;">' + FT("فن‌های فقط‌خواندنی") + " (" + ro.length + ')</summary>'
                + ro.map(function (f4) { return '<div style="display:flex;justify-content:space-between;font-size:12px;color:var(--gc-text-mid);padding:6px 0;border-top:1px solid var(--gc-hairline);"><span>' + x(f4.name) + '</span><span>' + (f4.rpm == null ? "—" : Math.round(f4.rpm) + " RPM") + "</span></div>"; }).join("")
                + "</details>" : "")
            + introModal() + ptsModal() + switchDialog() + "</div>";
    };

    /* ---------- click handlers ---------- */
    t.on("fcEngine", function (key, el) {
        cmd("engine", { engine: el.getAttribute("data-on") !== "1" });
    });
    t.on("fcScan", function () { cmd("scan"); });
    t.on("fcCloseOthers", function () { cmd("closeOthers"); });
    t.on("fcProfile", function (name) { cmd("activate", { p: name }); });
    t.on("fcEnable", function (id) {
        var el = document.querySelector('[data-fcname="' + id + '"]');
        var c = el && el.closest ? el.closest("[data-fccard]") : null;
        var swb = c ? c.querySelector('[data-act="fcEnable"]') : null;
        cmd("enable", { id: id, p: !(swb && swb.getAttribute("data-on") === "1") });
    });
    t.on("fcSaveBtn", function () { saveNameOpen = true; renameOpen = false; t.render(); });
    t.on("fcSaveCancel", function () { saveNameOpen = false; t.render(); });
    t.on("fcSaveDo", function () {
        var el = document.getElementById("onyx-fcnewname");
        var name = (el && el.value ? el.value : "").trim();
        if (!name) { name = FT("پروفایل من") + " " + (S.profiles || []).length + 1; }
        saveNameOpen = false;
        cmd("saveCustom", { p: name });
    });
    t.on("fcRenameBtn", function () { renameOpen = true; saveNameOpen = false; t.render(); });
    t.on("fcRenameCancel", function () { renameOpen = false; t.render(); });
    t.on("fcRenameDo", function () {
        var el = document.getElementById("onyx-fcrename");
        var to = (el && el.value ? el.value : "").trim();
        renameOpen = false;
        if (to) { cmd("renameProfile", { from: S.active, to: to }); }
    });
    t.on("fcDeleteBtn", function (name) { cmd("deleteProfile", { p: name }); });
    t.on("fcPts", function (id) { ptsOpen = id; t.render(); });
    t.on("fcIdentify", function (id) {
        ident[id] = Date.now() + 7000;
        cmd("identify", { id: id });
        t.render();
    });
    t.on("fcIdentifyStop", function (id) {
        delete ident[id];
        var f = localFan(id);
        if (f) { f.identifying = false; }
        cmd("identifyStop", { id: id });
        t.render();
    });
    t.on("fcHide", function (id) {
        var f = localFan(id);
        if (f) { f.hidden = true; }
        cmd("hide", { id: id, p: true });
        t.render();
    });
    t.on("fcShow", function (id) {
        var f = localFan(id);
        if (f) { f.hidden = false; }
        cmd("hide", { id: id, p: false });
        t.render();
    });
    t.on("fcUnhide", function () {
        (S && S.fans || []).forEach(function (f) { if (f.hidden) { f.hidden = false; } });
        cmd("unhideAll");
        t.render();
    });
    t.on("fcDiscard", function () { cmd("discard"); });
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
    function flushLeave() {
        var e2 = leaveEl;
        leaveEl = null;
        if (e2 && e2.click) { setTimeout(function () { e2.click(); }, 60); }
    }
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
    t.on("fcNameEdit", function (id) {
        renameId = id;
        t.render();
        setTimeout(function () { var el = document.getElementById("onyx-fcname-in"); if (el) { el.focus(); el.select(); } }, 0);
    });
    t.on("fcNameCancel", function () { renameId = null; t.render(); });
    t.on("fcNameSave", function (id) {
        var el = document.getElementById("onyx-fcname-in");
        renameId = null;
        if (!el) { t.render(); return; }
        var nv = (el.value || "").trim().slice(0, 60);
        var fan = localFan(id);
        if (nv && (!fan || nv !== fan.name)) { cmd("rename", { id: id, p: nv }); }
        t.render();
    });
    t.on("fcPtsClose", function () { ptsOpen = null; t.render(); });
    t.on("fcPtsBg", function (k, el) { if (el && el.getAttribute("data-act") === "fcPtsBg") { ptsOpen = null; t.render(); } });
    t.on("fcPtsStop", function () { });
    t.on("fcPtDel", function (idx) {
        var fan = localFan(ptsOpen);
        if (!fan) { return; }
        var pts = (fan.settings.curve || []).slice();
        pts.splice(parseInt(idx, 10), 1);
        if (pts.length < 2) { return; }
        pts.sort(function (a, b) { return a[0] - b[0]; });
        fan.settings.curve = pts;
        cmd("curve", { id: fan.id, pts: pts });
        t.render();
    });
    t.on("fcPtsSave", function () {
        var fan = localFan(ptsOpen);
        if (!fan) { return; }
        var pts = collectPts(fan);
        if (pts.length >= 2) {
            pts.sort(function (a, b) { return a[0] - b[0]; });
            fan.settings.curve = pts;
            cmd("curve", { id: fan.id, pts: pts });
        }
        ptsOpen = null;
        t.render();
    });
    t.on("fcPtAdd", function () {
        var fan = localFan(ptsOpen);
        if (!fan || !fan.settings) { return; }
        var pts = (fan.settings.curve || []).slice();
        if (pts.length >= 12) { return; }
        fan.settings.curve = pts;
        if (!pts.length) {
            pts.push([45, 40]);
        } else {
            var bi = -1, bg = 3;
            for (var i = 0; i < pts.length - 1; i++) {
                var gapv = pts[i + 1][0] - pts[i][0];
                if (gapv > bg) { bg = gapv; bi = i; }
            }
            if (bi >= 0) {
                pts.push([(pts[bi][0] + pts[bi + 1][0]) / 2, Math.round((pts[bi][1] + pts[bi + 1][1]) / 2)]);
            } else {
                var last = pts[pts.length - 1];
                pts.push([Math.min(105, last[0] + 5), last[1]]);
            }
        }
        pts.sort(function (a, b) { return a[0] - b[0]; });
        for (var j = 0; j < pts.length; j++) { pts[j][0] = Math.round(pts[j][0] * 2) / 2; }
        fan.settings.curve = pts;
        cmd("curve", { id: fan.id, pts: pts });
        t.render();
    });
    t.on("fcStart", function () {
        var cb = document.getElementById("onyx-fcclose");
        if (cb && cb.checked) { cmd("closeOthers"); }
        try { localStorage.setItem("onyxFanIntro", "1"); } catch (e) { }
        intro = { scanning: true };
        t.render();
        setTimeout(function () { if (intro && intro.scanning) { intro.scanning = false; t.render(); } }, 12000);
    });
    t.on("fcIntroClose", function () {
        try { localStorage.setItem("onyxFanIntro", "1"); } catch (e) { }
        intro = null;
        t.render();
    });
    t.on("fcCurveSave", function (id) {
        var c = document.querySelector('[data-fccard="' + id + '"]');
        if (!c) { return; }
        var pts = [];
        for (var i = 0; i < 8; i++) {
            var tt = c.querySelector('[data-fcin="curveT"][data-i="' + i + '"]');
            var pp = c.querySelector('[data-fcin="curveP"][data-i="' + i + '"]');
            if (tt && pp) {
                var a = parseFloat(tt.value), b = parseFloat(pp.value);
                if (!isNaN(a) && !isNaN(b)) { pts.push([a, Math.max(0, Math.min(100, b))]); }
            }
        }
        if (pts.length >= 2) { cmd("curve", { id: id, pts: pts }); }
    });
    t.on("fcLinSave", function (id) {
        var c = document.querySelector('[data-fccard="' + id + '"]');
        if (!c) { return; }
        var v = { id: id };
        ["minTemp", "minPct", "maxTemp", "maxPct"].forEach(function (k) {
            var el = c.querySelector('[data-fcin="' + k + '"]');
            if (el) { var vv = parseFloat(el.value); if (!isNaN(vv)) { v[k] = vv; } }
        });
        cmd("linear", v);
    });

    var fxTimer = null;
    document.addEventListener("input", function (ev) {
        var el = ev.target;
        if (!el || !el.getAttribute || el.getAttribute("data-fcin") !== "fixedRange") { return; }
        var c = el.closest ? el.closest("[data-fccard]") : null;
        if (!c) { return; }
        var id = c.getAttribute("data-fccard");
        if (!id) { return; }
        var num = c.querySelector('[data-fcin="fixedPct"]');
        var big = c.querySelector("[data-fxbig]");
        if (num) { num.value = el.value; }
        if (big) { big.textContent = el.value + "%"; }
        var fan = localFan(id);
        if (fan && fan.settings) { fan.settings.fixedPct = parseFloat(el.value) || 0; }
        if (fxTimer) { clearTimeout(fxTimer); }
        fxTimer = setTimeout(function () {
            cmd("fixed", { id: id, p: Math.max(0, Math.min(100, Math.round(parseFloat(el.value) || 0))) });
        }, 350);
    });

    document.addEventListener("focusout", function (ev) {
        var a = ev.target;
        if (!a || !a.getAttribute) { return; }
        if (a.getAttribute("data-fcin") !== null || a.getAttribute("data-ptt") !== null || a.getAttribute("data-ptp") !== null) {
            setTimeout(function () { if (St.tab === "fancontrol" && !busy()) { t.render(); } }, 80);
        }
    });

    /* ---------- interactive graph ---------- */
    function graphXY(svg, cx, cy) {
        var r = svg.getBoundingClientRect();
        if (!r.width) { return null; }
        var scale = r.width / GVW;
        var vx = (cx - r.left) / scale;
        var vy = (cy - r.top) / scale;
        if (vx < PX0 - 6 || vx > PX0 + PW + 6 || vy < PY0 - 6 || vy > PY0 + PH + 6) { return null; }
        var temp = GT0 + (Math.max(PX0, Math.min(PX0 + PW, vx)) - PX0) / PW * (GT1 - GT0);
        var pct = (PY0 + PH - Math.max(PY0, Math.min(PY0 + PH, vy))) / PH * 100;
        return { t: Math.round(temp * 2) / 2, p: Math.round(Math.max(0, Math.min(100, pct))) };
    }
    function graphPoint(ev) {
        var svg = ev.target && ev.target.closest ? ev.target.closest("[data-fcg]") : null;
        if (!svg) { return null; }
        var g = graphXY(svg, ev.clientX, ev.clientY);
        if (!g) { return null; }
        g.id = svg.getAttribute("data-fcg");
        return g;
    }
    function refreshCurveDom(svg, pts) {
        var ext = extPts(pts);
        var poly = ext.map(function (p) { return gx(p[0]).toFixed(1) + "," + gy(p[1]).toFixed(1); }).join(" ");
        var pl = svg.querySelector("polyline");
        if (pl) { pl.setAttribute("points", poly); }
        var onyx = svg.querySelector("polygon");
        if (onyx && ext.length) {
            onyx.setAttribute("points", poly + " " + (PX0 + PW) + "," + (PY0 + PH) + " " + PX0 + "," + (PY0 + PH));
        }
        var dots = svg.querySelectorAll("[data-fcdel]");
        for (var i = 0; i < dots.length && i < pts.length; i++) {
            dots[i].setAttribute("cx", gx(pts[i][0]).toFixed(1));
            dots[i].setAttribute("cy", gy(pts[i][1]).toFixed(1));
        }
    }
    var SVGNS = "http://www.w3.org/2000/svg";
    function setTip(svg, temp, pct) {
        var g = svg.querySelector("[data-fctip]");
        if (!g) {
            g = document.createElementNS(SVGNS, "g");
            g.setAttribute("data-fctip", "1");
            var r = document.createElementNS(SVGNS, "rect");
            r.setAttribute("rx", "3");
            r.setAttribute("height", "14");
            r.setAttribute("fill", "rgba(22,18,38,.93)");
            r.setAttribute("stroke", "rgba(124,92,255,.85)");
            var tx = document.createElementNS(SVGNS, "text");
            tx.setAttribute("font-size", "9");
            tx.setAttribute("font-weight", "700");
            tx.setAttribute("fill", "#fff");
            tx.setAttribute("text-anchor", "middle");
            g.appendChild(r);
            g.appendChild(tx);
            svg.appendChild(g);
        }
        var txt = temp.toFixed(1) + "\u00B0C \u00B7 " + pct + "%";
        var wd = txt.length * 5.4 + 10;
        var px = gx(temp), py = gy(pct);
        var rx = Math.max(2, Math.min(GVW - wd - 2, px - wd / 2));
        var ry = py > PY0 + 24 ? py - 21 : py + 8;
        var r2 = g.querySelector("rect");
        r2.setAttribute("x", rx.toFixed(1));
        r2.setAttribute("y", ry.toFixed(1));
        r2.setAttribute("width", wd.toFixed(1));
        var t2 = g.querySelector("text");
        t2.setAttribute("x", (rx + wd / 2).toFixed(1));
        t2.setAttribute("y", (ry + 10.5).toFixed(1));
        t2.textContent = txt;
    }
    function clearTip(svg) {
        if (!svg) { return; }
        var g = svg.querySelector("[data-fctip]");
        if (g) { g.remove(); }
    }
    var drag = null;
    var justDragged = false;
    document.addEventListener("pointerdown", function (ev) {
        if (ev.button !== 0) { return; }
        var dot = ev.target && ev.target.closest ? ev.target.closest("[data-fcdel]") : null;
        if (!dot) { return; }
        var svg = dot.closest("[data-fcg]");
        var fan = svg ? localFan(svg.getAttribute("data-fcg")) : null;
        if (!fan || !fan.settings || fan.settings.mode === "linear" || !(fan.settings.curve || []).length) { return; }
        var idx = parseInt(dot.getAttribute("data-fcdel"), 10);
        if (isNaN(idx) || !fan.settings.curve[idx]) { return; }
        drag = { id: fan.id, idx: idx, moved: false, sx: ev.clientX, sy: ev.clientY, svg: svg };
        setTip(svg, fan.settings.curve[idx][0], fan.settings.curve[idx][1]);
        try { dot.setPointerCapture(ev.pointerId); } catch (e) { }
        ev.preventDefault();
    });
    document.addEventListener("pointermove", function (ev) {
        if (!drag) { return; }
        if (!drag.moved && Math.abs(ev.clientX - drag.sx) < 2 && Math.abs(ev.clientY - drag.sy) < 2) { return; }
        var g = graphXY(drag.svg, ev.clientX, ev.clientY);
        if (!g) { return; }
        drag.moved = true;
        var fan = localFan(drag.id);
        if (!fan || !fan.settings || !fan.settings.curve || !fan.settings.curve[drag.idx]) { return; }
        if (ev.shiftKey) { g.p = fan.settings.curve[drag.idx][1]; }
        else if (ev.altKey) { g.t = fan.settings.curve[drag.idx][0]; }
        fan.settings.curve[drag.idx] = [g.t, g.p];
        refreshCurveDom(drag.svg, fan.settings.curve);
        setTip(drag.svg, g.t, g.p);
        ev.preventDefault();
    });
    document.addEventListener("pointerup", function (ev) {
        if (!drag) { return; }
        var d = drag;
        drag = null;
        if (!d.moved) { clearTip(d.svg); return; }
        clearTip(d.svg);
        justDragged = true;
        setTimeout(function () { justDragged = false; }, 300);
        var fan = localFan(d.id);
        if (!fan) { return; }
        var pts = (fan.settings.curve || []).slice().sort(function (a, b) { return a[0] - b[0]; });
        fan.settings.curve = pts;
        cmd("curve", { id: fan.id, pts: pts });
        t.render();
    });
    document.addEventListener("click", function (ev) {
        if (justDragged) { return; }
        var hit = ev.target && ev.target.closest ? ev.target.closest("[data-fcdel]") : null;
        if (hit) { return; }
        var g = graphPoint(ev);
        if (!g) { return; }
        var fan = localFan(g.id);
        if (!fan || !fan.settings || fan.settings.mode === "linear") { return; }
        var pts = (fan.settings.curve || []).filter(function (p) { return Math.abs(p[0] - g.t) > 1.5; });
        pts.push([g.t, g.p]);
        pts.sort(function (a, b) { return a[0] - b[0]; });
        if (pts.length > 12) { pts = pts.slice(0, 12); }
        fan.settings.curve = pts;
        cmd("curve", { id: fan.id, pts: pts });
        t.render();
    });
    document.addEventListener("contextmenu", function (ev) {
        var dot = ev.target && ev.target.closest ? ev.target.closest("[data-fcdel]") : null;
        if (!dot) { return; }
        ev.preventDefault();
        var svg = dot.closest("[data-fcg]");
        var fan = svg ? localFan(svg.getAttribute("data-fcg")) : null;
        if (!fan || !fan.settings) { return; }
        var pts = (fan.settings.curve || []).slice();
        if (pts.length <= 2) { return; }
        pts.splice(parseInt(dot.getAttribute("data-fcdel"), 10), 1);
        pts.sort(function (a, b) { return a[0] - b[0]; });
        fan.settings.curve = pts;
        cmd("curve", { id: fan.id, pts: pts });
        t.render();
    });

    /* ---------- native control handlers ---------- */
    document.addEventListener("click", function (ev) {
        var el = ev.target && ev.target.closest ? ev.target.closest('[data-act^="fcMode:"]') : null;
        if (el) {
            var act = el.getAttribute("data-act") || "";
            cmd("mode", { id: act.slice(7), p: el.getAttribute("data-key") || "curve" });
        }
    });

    document.addEventListener("change", function (ev) {
        var el = ev.target;
        if (!el || !el.getAttribute) { return; }
        if (el.getAttribute("data-ptt") !== null || el.getAttribute("data-ptp") !== null) {
            var fanm = localFan(ptsOpen);
            if (fanm) {
                var ptsm = collectPts(fanm);
                if (ptsm.length >= 2) {
                    ptsm.sort(function (aa, bb) { return aa[0] - bb[0]; });
                    fanm.settings.curve = ptsm;
                    cmd("curve", { id: fanm.id, pts: ptsm });
                }
            }
            return;
        }
        var nm = el.getAttribute("data-fcin");
        if (!nm) { return; }
        var c = el.closest ? el.closest("[data-fccard]") : null;
        var id = c ? c.getAttribute("data-fccard") : "";
        if (!id) { return; }
        if (nm === "source") { cmd("source", { id: id, p: el.value }); }
        else if (nm === "minTemp" || nm === "minPct" || nm === "maxTemp" || nm === "maxPct") {
            var lv = { id: id };
            ["minTemp", "minPct", "maxTemp", "maxPct"].forEach(function (k) {
                var e2 = c.querySelector('[data-fcin="' + k + '"]');
                if (e2) { var vv = parseFloat(e2.value); if (!isNaN(vv)) { lv[k] = vv; } }
            });
            if (nm === "minTemp" || nm === "maxTemp") {
                ["minPct", "maxPct"].forEach(function (k) { if (lv[k] != null) { lv[k] = Math.max(0, Math.min(100, lv[k])); } });
            } else if (lv[nm] != null) { lv[nm] = Math.max(0, Math.min(100, lv[nm])); el.value = lv[nm]; }
            cmd("linear", lv);
        }
        else if (nm === "fixedPct" || nm === "fixedRange") {
            var fv2 = Math.max(0, Math.min(100, Math.round(parseFloat(el.value) || 0)));
            el.value = fv2;
            cmd("fixed", { id: id, p: fv2 });
        }
        else if (nm === "spinUp" || nm === "spinDown") {
            var card = el.closest("[data-fccard]");
            var upEl = card ? card.querySelector('[data-fcin="spinUp"]') : null;
            var dnEl = card ? card.querySelector('[data-fcin="spinDown"]') : null;
            var uv = upEl ? parseFloat(upEl.value) : NaN;
            var dv = dnEl ? parseFloat(dnEl.value) : NaN;
            if (!isNaN(uv)) { uv = Math.max(0, Math.min(100, uv)); if (upEl) upEl.value = uv; }
            if (!isNaN(dv)) { dv = Math.max(0, Math.min(100, dv)); if (dnEl) dnEl.value = dv; }
            cmd("spin", { id: id, up: isNaN(uv) ? null : uv, down: isNaN(dv) ? null : dv });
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
