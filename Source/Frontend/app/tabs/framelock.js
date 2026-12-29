(function () {
    "use strict";
    var t = window.ONYX;
    if (!t) { return; }
    var w = t.post, x = t.esc, St = t.state;

    function L(k) { return t.T(k); }

    var S = null;
    var filter = "games";
    var query = "";
    var openSent = false;
    var renaming = null;
    var toast = null;

    var PRESETS = [0, 30, 60, 75, 90, 120, 144, 165, 240];

    function cmd(key, payload) {
        w({ action: "flCmd", key: key, value: payload || {} });
    }

    function busy() {
        if (renaming) { return true; }
        var a = document.activeElement;
        return !!(a && a.getAttribute && a.getAttribute("data-flin"));
    }

    function onNativeMsg(d) {
        var m = d;
        if (typeof m === "string") { try { m = JSON.parse(m); } catch { return; } }
        if (!m || m.type !== "flc") { return; }
        var data = m.data;
        if (typeof data === "string") { try { data = JSON.parse(data); } catch { return; } }
        S = data;
        if (!busy()) { t.render(); }
    }

    if (window.chrome && window.chrome.webview) {
        window.chrome.webview.addEventListener("message", function (ev) { onNativeMsg(ev.data); });
    }

    function ensure() {
        if (!openSent) {
            openSent = true;
            w({ action: "flOpen" });
        }
    }

    function ico(app) {
        var key = String(app.icon || "").replace(/\|/g, "_") + ".png";
        var letter = (String(app.name || app.exe || "?").substring(0, 1)).toUpperCase();
        return '<span style="position:relative;width:34px;height:34px;flex:none;border-radius:var(--onyx-control-radius,9px);background:var(--gc-elevated);border:1px solid var(--gc-hairline);display:flex;align-items:center;justify-content:center;overflow:hidden;">'
            + '<span dir="ltr" style="position:absolute;font-size:14px;font-weight:800;color:var(--gc-text-low);">' + x(letter) + '</span>'
            + (app.icon ? '<img src="https://onyx.icons/' + encodeURIComponent(key) + '" alt="" loading="lazy" decoding="async" style="position:relative;width:30px;height:30px;object-fit:contain;" onerror="this.style.display=\'none\'">' : "")
            + '</span>';
    }


    function chip(val, active, exe, dis) {
        return '<button data-act="flPreset" data-key="' + x(exe) + '" data-flv="' + val + '"' + (dis ? ' disabled' : '') + ' style="font-family:var(--font-latin);font-size:11.5px;font-weight:700;padding:5px 10px;border-radius:var(--onyx-control-radius,8px);cursor:' + (dis ? "not-allowed;opacity:.4;" : "pointer;") + 'border:1px solid ' + (active ? "var(--gc-violet)" : "var(--gc-hairline-strong)") + ';background:' + (active ? "var(--gc-violet-dim)" : "var(--gc-elevated)") + ';color:' + (active ? "var(--gc-violet)" : "var(--gc-text-mid)") + ';transition:all .16s cubic-bezier(.2,.8,.2,1);" onmouseover="if(!this.disabled)this.style.borderColor=\'var(--gc-violet)\'" onmouseout="if(!this.disabled)this.style.borderColor=' + (active ? "'var(--gc-violet)'" : "'var(--gc-hairline-strong)'") + '">' + (val === 0 ? "∞" : val) + "</button>";
    }

    function row(app, i, last) {
        var on = !!app.on && app.fps > 0;
        var rt = !!(S && S.native && S.native.available);
        var nm = String(app.name || app.exe);
        if (renaming && renaming.exe === app.exe) { nm = renaming.value; }
        var hov = "this.style.background='var(--gc-elevated)'";
        var out = "this.style.background='transparent'";
        var html = '<div data-mk="fl-r-' + x(String(app.exe)) + '" style="display:flex;flex-direction:column;padding:12px 14px;' + (last ? "" : "border-bottom:1px solid var(--gc-hairline);") + 'transition:background .15s ease;" onmouseover="' + hov + '" onmouseout="' + out + '">'
            + '<div style="display:flex;align-items:center;gap:12px;">'
            + ico(app)
            + '<div style="flex:1;min-width:0;">'
            + '<div style="display:flex;align-items:center;gap:7px;min-width:0;">';
        if (renaming && renaming.exe === app.exe) {
            html += '<input id="fl-rename-in" data-flin="1" value="' + x(nm) + '" style="flex:1;min-width:0;background:var(--gc-inset-hero,var(--gc-elevated));border:1px solid var(--gc-violet);border-radius:7px;color:var(--gc-text);font-family:var(--font-persian);font-size:13px;font-weight:700;padding:5px 9px;">';
        } else {
            html += '<span style="font-size:13px;font-weight:700;color:var(--gc-text);white-space:nowrap;overflow:hidden;text-overflow:ellipsis;">' + x(nm) + '</span>'
                + '<button data-act="flRename" data-key="' + x(String(app.exe)) + '" title="تغییر نام" style="flex:none;background:transparent;border:none;cursor:pointer;color:var(--gc-text-low);padding:3px;border-radius:6px;display:inline-flex;"><svg width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 20h9M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4Z"/></svg></button>';
        }
        if (app.running) {
            html += '<span style="flex:none;display:inline-flex;align-items:center;gap:5px;font-size:10.5px;font-weight:700;color:var(--gc-success);background:var(--gc-success-dim);border:1px solid var(--gc-success);border-radius:999px;padding:2px 8px;white-space:nowrap;"><span style="width:5px;height:5px;border-radius:50%;background:var(--gc-success);animation:gcPulse 1.6s infinite;"></span>در حال اجرا</span>';
        }
        if (app.game) {
            html += '<span style="flex:none;font-size:10.5px;font-weight:700;color:var(--gc-violet);background:var(--gc-violet-dim);border:1px solid rgba(var(--gc-violet-rgb),.4);border-radius:999px;padding:2px 8px;white-space:nowrap;">بازی</span>';
        }
        if (app.added) {
            html += '<span style="flex:none;font-size:10.5px;font-weight:700;color:var(--gc-gold);background:var(--gc-gold-dim);border:1px solid rgba(var(--gc-gold-rgb,var(--gc-violet-rgb)),.35);border-radius:999px;padding:2px 8px;white-space:nowrap;">دستی</span>';
        }
        if (app.fps > 0 && app.on) {
            html += '<span style="flex:none;font-size:10.5px;font-weight:700;color:' + (app.live ? 'var(--gc-success);background:var(--gc-success-dim);border:1px solid var(--gc-success)' : 'var(--gc-warning);background:var(--gc-warning-dim);border:1px solid var(--gc-warning)') + ';border-radius:999px;padding:2px 8px;white-space:nowrap;">' + x(L(app.live ? "زنده" : "اجرای بعدی")) + '</span>';
        }
        html += '</div>'
            + '<div dir="ltr" style="text-align:right;font-family:var(--font-latin);font-size:10.5px;color:var(--gc-text-low);margin-top:3px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;">' + x(String(app.exe)) + '</div>'
            + '</div>';
        // right controls
        html += '<div style="display:flex;align-items:center;gap:9px;flex:none;">';
        if (on) {
            html += '<span dir="ltr" style="font-family:var(--font-latin);font-size:15px;font-weight:800;color:var(--gc-violet);min-width:52px;text-align:center;">' + app.fps + ' <span style="font-size:9.5px;font-weight:700;color:var(--gc-text-low);">FPS</span></span>';
        } else {
            html += '<span style="font-family:var(--font-latin);font-size:11.5px;font-weight:700;color:var(--gc-text-low);min-width:52px;text-align:center;">—</span>';
        }
        var swi = t.sw(on);
        html += '<button data-act="flToggle" data-key="' + x(String(app.exe)) + '" data-on="' + (on ? "1" : "0") + '" style="' + swi.track + '"><span style="' + swi.kn + '"></span></button>';
            html += '<button data-act="flRemove" data-key="' + x(String(app.exe)) + '" title="حذف" style="flex:none;width:30px;height:30px;display:flex;align-items:center;justify-content:center;background:transparent;border:1px solid transparent;border-radius:var(--onyx-control-radius,8px);cursor:pointer;color:var(--gc-text-low);transition:all .15s ease;" onmouseover="this.style.color=\'var(--gc-danger)\';this.style.borderColor=\'var(--gc-danger)\'" onmouseout="this.style.color=\'var(--gc-text-low)\';this.style.borderColor=\'transparent\'"><svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round"><path d="M4 7h16M10 11v6M14 11v6M6 7l1 12a2 2 0 0 0 2 2h6a2 2 0 0 0 2-2l1-12M9 7V5a2 2 0 0 1 2-2h2a2 2 0 0 1 2 2v2"/></svg></button>';
        html += '</div></div>';
        // preset strip + custom input
        if (!rt) {
            html += '<div style="margin-top:9px;font-size:11px;color:var(--gc-warning);">' + x(L("پروفایل درایور NVIDIA در دسترس نیست؛ کپ زنده با موتور داخلی ONYX انجام می‌شود")) + '</div>';
        } else {
            html += '<div dir="ltr" style="display:flex;align-items:center;gap:6px;flex-wrap:wrap;margin-top:10px;">';
            for (var k = 0; k < PRESETS.length; k++) {
                var v = PRESETS[k];
                html += chip(v === 0 ? 0 : v, app.fps === v, String(app.exe), false);
            }
            html += '<input data-flin="1" data-act="flCustom" data-key="' + x(String(app.exe)) + '" type="text" inputmode="numeric" placeholder="سفارشی" style="width:74px;font-family:var(--font-latin);font-size:11.5px;font-weight:700;padding:5px 8px;border-radius:var(--onyx-control-radius,8px);border:1px solid var(--gc-hairline-strong);background:var(--gc-elevated);color:var(--gc-text);text-align:center;" ' + (app.fps > 0 && PRESETS.indexOf(app.fps) < 0 ? 'value="' + app.fps + '"' : "") + '>';
            html += '</div>';
        }
        html += '</div>';
        return html;
    }

    function card(inner, mk) {
        return '<div data-mk="' + (mk || "fl-card") + '" style="background:var(--gc-surface);border:1px solid var(--gc-hairline);border-radius:var(--onyx-card-radius,14px);corner-shape:var(--onyx-card-corner,round);box-shadow:0 6px 22px var(--gc-shadow,rgba(0,0,0,.35));">' + inner + "</div>";
    }

    function headerBtn(act, label, tone, icon) {
        var c = tone === "v" ? "var(--gc-violet)" : "var(--gc-text-mid)";
        var b = tone === "v" ? "var(--gc-violet)" : "var(--gc-hairline-strong)";
        var bg = tone === "v" ? "var(--gc-violet-dim)" : "var(--gc-elevated)";
        label = L(label);
        return '<button data-act="' + act + '" style="display:inline-flex;align-items:center;gap:7px;font-family:var(--font-persian);font-size:12px;font-weight:700;padding:8px 14px;border-radius:var(--onyx-control-radius,10px);cursor:pointer;border:1px solid ' + b + ';background:' + bg + ';color:' + c + ';transition:all .16s cubic-bezier(.2,.8,.2,1);" onmouseover="this.style.transform=\'translateY(-1px)\'" onmouseout="this.style.transform=\'none\'">'
            + '<svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round"><path d="' + icon + '"/></svg>'
            + x(label) + "</button>";
    }

    window.renderFrameLock = function () {
        ensure();
        var nat = (S && S.native) || { available: false, engine: "none" };
        var apps = (S && S.apps) || [];
        var capped = (S && S.capped) || 0;
        var games = apps.filter(function (a) { return a.game || a.added; });
        var list = filter === "games" ? games : filter === "capped" ? apps.filter(function (a) { return a.fps > 0 && a.on; }) : apps;
        if (query) {
            var q = query.toLowerCase();
            list = list.filter(function (a) { return String(a.name || "").toLowerCase().indexOf(q) >= 0 || String(a.exe || "").toLowerCase().indexOf(q) >= 0; });
        }
        var head = '<div style="display:flex;align-items:center;justify-content:space-between;gap:12px;flex-wrap:wrap;padding:16px 18px 12px;">'
            + '<div style="display:flex;align-items:center;gap:11px;min-width:0;">'
            + '<span style="width:36px;height:36px;flex:none;border-radius:var(--onyx-control-radius,11px);background:var(--gc-violet-dim);border:1px solid rgba(var(--gc-violet-rgb),.35);display:flex;align-items:center;justify-content:center;color:var(--gc-violet);"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round"><path d="M12 3a9 9 0 1 0 0 18 9 9 0 0 0 0-18zM12 12l3.5-3.5M12 8v.01"/></svg></span>'
            + '<div><div style="font-size:14.5px;font-weight:800;color:var(--gc-text);">قفل فریم</div>'
            + '<div style="font-size:11.5px;color:var(--gc-text-low);margin-top:2px;">محدودسازی نرخ فریم هر بازی به‌صورت جداگانه</div></div>'
            + '</div>'
            + '<div style="display:flex;gap:8px;flex-wrap:wrap;">'
            + headerBtn("flScan", "اسکن مجدد", "n", "M21 12a9 9 0 1 1-2.6-6.3M21 3v6h-6")
            + headerBtn("flPick", "افزودن برنامه", "v", "M12 5v14M5 12h14")
            + '</div></div>';
        // engine status strip
        var strip;
        if (nat.available) {
            strip = '<div style="display:flex;align-items:center;gap:9px;padding:9px 18px 12px;flex-wrap:wrap;"><span style="display:inline-flex;align-items:center;gap:7px;font-size:11.5px;font-weight:700;color:var(--gc-success);background:var(--gc-success-dim);border:1px solid var(--gc-success);border-radius:999px;padding:5px 12px;"><span style="width:6px;height:6px;border-radius:50%;background:var(--gc-success);animation:gcPulse 1.8s infinite;"></span>' + x(L("موتور داخلی قفل فریم فعال است")) + '</span>'
                + '<span style="font-size:11px;color:var(--gc-text-low);">' + x(L("محدودسازی زنده با موتور داخلی ONYX — بدون نیاز به هیچ برنامه خارجی")) + "</span>"
                + (S && S.flerr ? '<span data-mk="fl-err" style="display:inline-flex;align-items:center;gap:7px;font-size:11px;font-weight:700;color:var(--gc-warning);background:var(--gc-warning-dim);border:1px solid var(--gc-warning);border-radius:999px;padding:5px 12px;">' + x(L("قفل فریم اعمال نشد")) + ' · <span dir="ltr">' + x(String(S.flerr)) + '</span></span>' : "") + ('<span data-mk="fl-live" style="display:inline-flex;align-items:center;gap:7px;font-size:11px;font-weight:700;color:var(--gc-success);background:var(--gc-success-dim);border:1px solid var(--gc-success);border-radius:999px;padding:5px 12px;">' + x(L("اعمال زنده توسط ONYX")) + "</span>")
                + '<span style="margin-inline-start:auto;font-size:11.5px;color:var(--gc-text-low);">' + capped + ' ' + x(L("برنامه قفل‌شده")) + "</span></div>";
        } else {
            strip = '<div style="margin:0 18px 12px;padding:13px 15px;background:var(--gc-warning-dim);border:1px solid var(--gc-warning);border-radius:var(--onyx-control-radius,12px);display:flex;align-items:center;gap:12px;flex-wrap:wrap;">'
                + '<svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="var(--gc-warning)" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round" style="flex:none;"><path d="M12 9v4M12 17h.01M10.3 3.9 1.8 18a2 2 0 0 0 1.7 3h17a2 2 0 0 0 1.7-3L13.7 3.9a2 2 0 0 0-3.4 0Z"/></svg>'
                + '<div style="flex:1;min-width:200px;font-size:12px;line-height:1.9;color:var(--gc-text-mid);">' + x(L("قفل فریم ONYX محدودیت را مستقیماً در درایور کارت گرافیک می‌نویسد. این قابلیت فعلاً در دسترس نیست — درایور NVIDIA نسخه 441.87 یا جدیدتر لازم است. تنظیم‌های شما ذخیره می‌شوند و پس از در دسترس بودن موتور اعمال می‌گردند.")) + "</div>"
                + "</div>";
        }
        // filter + search
        var fbtn = function (key, label) {
            var act = filter === key;
            label = L(label);
            return '<button data-act="flFilter" data-key="' + key + '" style="font-family:var(--font-persian);font-size:11.5px;font-weight:700;padding:6px 13px;border-radius:var(--onyx-control-radius,9px);cursor:pointer;border:1px solid ' + (act ? "var(--gc-violet)" : "transparent") + ';background:' + (act ? "var(--gc-violet-dim)" : "var(--gc-elevated)") + ';color:' + (act ? "var(--gc-violet)" : "var(--gc-text-mid)") + ';transition:all .15s ease;">' + x(label) + (key === "capped" ? " (" + capped + ")" : key === "games" ? " (" + games.length + ")" : " (" + apps.length + ")") + "</button>";
        };
        var tools = '<div style="display:flex;align-items:center;gap:8px;padding:0 18px 12px;flex-wrap:wrap;">'
            + fbtn("games", "بازی‌ها") + fbtn("capped", "قفل‌شده") + fbtn("all", "همه")
            + '<span style="margin-inline-start:auto;display:inline-flex;align-items:center;gap:8px;"><svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="var(--gc-text-low)" stroke-width="2" stroke-linecap="round"><path d="M21 21l-4.3-4.3M17 10a7 7 0 1 1-14 0 7 7 0 0 1 14 0Z"/></svg>'
            + '<input id="fl-q" data-flin="1" placeholder="جستجو…" value="' + x(query) + '" style="width:130px;font-family:var(--font-persian);font-size:12px;color:var(--gc-text);background:var(--gc-elevated);border:1px solid var(--gc-hairline-strong);border-radius:var(--onyx-control-radius,9px);padding:6px 10px;"></span></div>';
        var body;
        if (!S) {
            body = '<div style="display:flex;align-items:center;justify-content:center;gap:11px;padding:44px 0;color:var(--gc-text-mid);font-size:13px;"><span style="width:20px;height:20px;border:3px solid var(--gc-hairline-strong);border-top-color:var(--gc-violet);border-radius:50%;animation:ngSpin .8s linear infinite;display:inline-block;"></span>در حال شناسایی بازی‌ها…</div>';
        } else if (S.scanning) {
            body = '<div style="display:flex;align-items:center;justify-content:center;gap:11px;padding:34px 0;color:var(--gc-text-mid);font-size:13px;"><span style="width:20px;height:20px;border:3px solid var(--gc-hairline-strong);border-top-color:var(--gc-violet);border-radius:50%;animation:ngSpin .8s linear infinite;display:inline-block;"></span>در حال شناسایی بازی‌ها…</div>';
        } else if (!list.length) {
            body = '<div style="padding:40px 20px;text-align:center;color:var(--gc-text-low);font-size:13px;line-height:2;">برنامه‌ای پیدا نشد.<br>با «افزودن برنامه» فایل اجرایی بازی را دستی انتخاب کنید.</div>';
        } else {
                        var rows = "";
            for (var i = 0; i < list.length; i++) {
                rows += row(list[i], i, i === list.length - 1);
            }
            body = '<div style="padding:0 4px 6px;">' + rows + "</div>";
        }
        var note = '<div style="padding:10px 18px 14px;border-top:1px solid var(--gc-hairline);font-size:11px;line-height:1.9;color:var(--gc-text-low);text-align:right;">' + x(L("کپ با موتور داخلی ONYX انجام می‌شود (بدون هر برنامه‌ی جانبی): تغییر مقدار بلافاصله روی برنامه‌های در حال اجرا اثر می‌کند. برنامه‌های ضد‌تقلب و ۳۲بیتی با پروفایل درایور در اجرای بعدی محدود می‌شوند.")) + "</div>";        var toastHtml = toast ? '<div data-mk="fl-toast" style="position:fixed;bottom:22px;left:50%;transform:translateX(-50%);z-index:45;background:var(--gc-elevated);border:1px solid var(--gc-violet);color:var(--gc-text);font-size:12.5px;font-weight:700;padding:10px 18px;border-radius:999px;box-shadow:0 14px 40px var(--gc-shadow-lg,rgba(0,0,0,.5));animation:dlgIn .18s cubic-bezier(.2,.8,.2,1);">' + x(toast) + "</div>" : "";
        return '<div style="padding:18px 20px 26px;" data-mk="fl-page">'
            + card(head + strip + tools + body + note, "fl-main")
            + toastHtml + "</div>";
    };

    function setToast(m) {
        toast = m;
        t.render();
        setTimeout(function () { toast = null; if (!busy()) { t.render(); } }, 2600);
    }

    t.on("flScan", function () {
        cmd("scan");
        w({ action: "flOpen" });
    });
    t.on("flPick", function () { cmd("pick"); });
    t.on("flFilter", function (key) { filter = key; t.render(); });
    t.on("flToggle", function (key, el) {
        var on = el.getAttribute("data-on") === "1";
        var app = find(key);
        cmd("set", { exe: key, on: !on, fps: app ? app.fps : 0 });
    });
    t.on("flPreset", function (key, el) {
        var v = parseInt(el.getAttribute("data-flv"), 10) || 0;
        cmd("set", { exe: key, fps: v, on: v > 0 ? true : false });
    });
    t.on("flRemove", function (key) {
        cmd("remove", { exe: key });
        setToast(L("قفل فریم این برنامه حذف شد"));
    });
    t.on("flRename", function (key) {
        var app = find(key);
        renaming = { exe: key, value: app ? String(app.name || app.exe) : key };
        t.render();
        setTimeout(function () {
            var f = document.getElementById("fl-rename-in");
            if (f) { f.focus(); f.select(); }
        }, 0);
    });

    function find(exe) {
        var apps = (S && S.apps) || [];
        for (var i = 0; i < apps.length; i++) { if (apps[i].exe === exe) { return apps[i]; } }
        return null;
    }

    function commitFps(key, raw) {
        var v = parseInt(String(raw).replace(/[^0-9]/g, ""), 10);
        if (isNaN(v) || v < 0) { v = 0; }
        if (v > 1000) { v = 1000; }
        cmd("set", { exe: key, fps: v, on: v > 0 });
        return v;
    }

    document.addEventListener("keydown", function (ev) {
        var el = ev.target;
        if (!el || !el.getAttribute) { return; }
        var act = el.getAttribute("data-act");
        if (ev.key === "Enter") {
            if (act === "flCustom" && el.id !== "fl-q") {
                ev.preventDefault();
                commitFps(el.getAttribute("data-key"), el.value);
                el.blur();
                return;
            }
            if (el.id === "fl-rename-in") {
                ev.preventDefault();
                cmd("rename", { exe: renaming.exe, name: renaming.value });
                renaming = null;
                t.render();
                return;
            }
        }
        if (ev.key === "Escape") {
            if (el.id === "fl-rename-in") {
                renaming = null;
                t.render();
                return;
            }
            if (el.id === "fl-q") {
                query = "";
                t.render();
                return;
            }
        }
    });

    document.addEventListener("change", function (ev) {
        var el = ev.target;
        if (!el || !el.getAttribute) { return; }
        if (el.getAttribute("data-act") === "flCustom") {
            commitFps(el.getAttribute("data-key"), el.value);
        }
    });

    document.addEventListener("input", function (ev) {
        var el = ev.target;
        if (!el || !el.id) { return; }
        if (el.id === "fl-q") {
            query = el.value || "";
            var pos = el.selectionStart;
            t.render();
            var n = document.getElementById("fl-q");
            if (n) { n.focus(); try { n.setSelectionRange(pos, pos); } catch { } }
        } else if (el.id === "fl-rename-in") {
            renaming.value = el.value || "";
        }
    });
})();
