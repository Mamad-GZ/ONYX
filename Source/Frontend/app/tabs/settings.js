(function(){"use strict";var n=window.ONYX,a=n.state,z=n.fa,u=n.esc,f=n.swL,c=n.post;function p(){n.render()}function m(e,t,o){var i=f(o);return'<div style="display:flex;justify-content:space-between;align-items:center;padding:16px 18px;'+(t==="autoStart"?"border-bottom:1px solid var(--gc-hairline);":"")+'"><div><div style="font-size:17px">'+e+'</div></div><button data-act="'+t+'" style="'+i.track+'"><span style="'+i.knob+'"></span></button></div>'}var b=[["gaming","\u062D\u0627\u0644\u062A \u06AF\u06CC\u0645\u06CC\u0646\u06AF","Gaming mode"],["tuning","تیون گرافیک","GPU tuning"],["system","\u06A9\u0646\u062A\u0631\u0644 \u0633\u06CC\u0633\u062A\u0645","System control"],["fancontrol","کنترل فن","Fan control"],["report","\u0645\u0627\u0646\u06CC\u062A\u0648\u0631\u06CC\u0646\u06AF","Monitoring"],["framelock","قفل فریم","Frame lock"],["pingstab","پایداری پینگ","Ping stability"],["overlay","\u0646\u0645\u0627\u06CC\u0634\u06AF\u0631 \u0634\u0646\u0627\u0648\u0631","Overlay"],["rgb","\u0646\u0648\u0631\u067E\u0631\u062F\u0627\u0632\u06CC","RGB"],["recorder","\u0636\u0628\u0637 \u06A9\u0646\u0646\u062F\u0647","Recorder"]];function v(){return b}function r(e,t){return n.isEn()?t:e}function h(){var e=Array.isArray(a.hiddenMenuItems)?a.hiddenMenuItems:[],t=v().map(function(i){var s=e.indexOf(i[0])<0,d=f(s),l=n.isEn()?(i[2]||n.T(i[1])):i[1];return'<div style="display:flex;align-items:center;justify-content:space-between;gap:12px;min-height:46px;padding:8px 13px;border:1px solid var(--gc-hairline);border-radius:var(--onyx-control-radius,8px);background:var(--gc-elevated);"><span style="font-size:14px;">'+l+'</span><button type="button" role="switch" aria-label="'+u(r("\u0646\u0645\u0627\u06CC\u0634 ","Show ")+l)+'" aria-checked="'+s+'" data-act="menuToggle" data-key="'+i[0]+'" style="'+d.track+'"><span style="'+d.knob+'"></span></button></div>'}).join(""),o="min-height:34px;padding:6px 12px;border:1px solid var(--gc-hairline);border-radius:var(--onyx-control-radius,8px);background:var(--gc-elevated);color:var(--gc-text-mid);font-family:var(--font-persian);font-size:14px;cursor:pointer;";return'<div style="margin-bottom:22px;"><div style="font-size:13px;font-weight:700;color:var(--gc-text-mid);margin-bottom:10px;">'+r("\u0634\u062E\u0635\u06CC\u200C\u0633\u0627\u0632\u06CC \u0645\u0646\u0648","Customize menu")+'</div><div style="background:var(--gc-surface);border:1px solid var(--gc-hairline);border-radius:var(--onyx-card-radius,14px);padding:14px;"><div style="display:flex;align-items:center;justify-content:space-between;flex-wrap:wrap;gap:8px;"><div style="font-size:15px;font-weight:700;">'+r("\u0646\u0645\u0627\u06CC\u0634 \u0628\u062E\u0634\u200C\u0647\u0627 \u062F\u0631 \u0645\u0646\u0648","Show sections in menu")+'</div><div style="display:flex;gap:8px;flex-wrap:wrap;"><button data-act="menuShowAll" style="'+o+'">'+r("\u0646\u0645\u0627\u06CC\u0634 \u0647\u0645\u0647","Show all")+'</button><button data-act="menuHideAll" style="'+o+'">'+r("\u067E\u0646\u0647\u0627\u0646 \u0647\u0645\u0647","Hide all")+'</button></div></div><div style="color:var(--gc-text-mid);font-size:12px;line-height:1.8;margin:3px 0 12px;">'+r("\u0628\u062E\u0634\u200C\u0647\u0627\u06CC \u062F\u0644\u062E\u0648\u0627\u0647\u062A \u0631\u0648 \u0645\u062E\u0641\u06CC \u06CC\u0627 \u062F\u0648\u0628\u0627\u0631\u0647 \u0638\u0627\u0647\u0631 \u06A9\u0646.","Hide or show the sections you choose.")+'</div><div style="display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:8px;">'+t+'</div><div style="font-size:12px;color:var(--gc-text-mid);line-height:1.8;margin-top:10px;">'+r("\u0645\u062E\u0641\u06CC \u06A9\u0631\u062F\u0646 \u0645\u0646\u0648\u060C \u0642\u0627\u0628\u0644\u06CC\u062A\u200C\u0647\u0627\u06CC \u0641\u0639\u0627\u0644 \u0631\u0648 \u062E\u0627\u0645\u0648\u0634 \u0646\u0645\u06CC\u200C\u06A9\u0646\u0647.","Hiding a menu does not turn off active features.")+"</div></div></div>"}function g(e){a.hiddenMenuItems=e,p(),c({action:"hiddenMenuItems",value:e})}n.on("menuToggle",function(e){if(v().some(function(o){return o[0]===e})){var t=Array.isArray(a.hiddenMenuItems)?a.hiddenMenuItems:[];g(t.indexOf(e)<0?t.concat(e):t.filter(function(o){return o!==e}))}}),n.on("menuShowAll",function(){g([])}),n.on("menuHideAll",function(){g(v().map(function(e){return e[0]}))});var x=[80,90,100,110,125,150];function w(){var e=a.uiZoom||100,t=a.uiZoomMax||200,o=x.map(function(s){var d=s>t;return{v:s,label:"<bdi>"+s+"%</bdi>"+(d?'<span class="scale-tooltip" role="tooltip" id="settings-scale-limit-'+s+'">'+r("\u0627\u06CC\u0646 \u0633\u0627\u06CC\u0632 \u0631\u0648 \u0645\u0627\u0646\u06CC\u062A\u0648\u0631\u062A \u067E\u0634\u062A\u06CC\u0628\u0627\u0646\u06CC \u0646\u0645\u06CC\u06A9\u0646\u0647","Your monitor does not support this size")+"</span>":"")}}),i=n.seg("uiZoom",o,e,{mk:"settings-scale",ltr:!0});return i=i.replace('class="onyx-seg','role="radiogroup" aria-label="'+r("\u0645\u0642\u06CC\u0627\u0633 \u0646\u0645\u0627\u06CC\u0634","Display scale")+'" class="scale-options onyx-seg'),i=i.replace(/<button data-act="uiZoom" data-key="(\d+)"/g,function(s,d){var l=Number(d),y=l>t;return s+' type="button" role="radio" aria-checked="'+(l===e)+'" aria-disabled="'+y+'"'+(y?' aria-describedby="settings-scale-limit-'+d+'"':"")}),'<section class="settings-column settings-scale"><h2>'+r("\u0645\u0642\u06CC\u0627\u0633 \u0646\u0645\u0627\u06CC\u0634","Display scale")+'</h2><div class="scale-card">'+i+'</div><p class="scale-note">'+r("\u0628\u0627 \u0627\u0641\u0632\u0627\u06CC\u0634 \u0645\u0642\u06CC\u0627\u0633\u060C \u0646\u0648\u0634\u062A\u0647\u200C\u0647\u0627 \u0648 \u0627\u062C\u0632\u0627\u06CC \u0628\u0631\u0646\u0627\u0645\u0647 \u0628\u0632\u0631\u06AF\u200C\u062A\u0631 \u0645\u06CC\u200C\u0634\u0648\u0646\u062F","Larger scales make text and controls bigger")+"</p></section>"}function k(){
  var e = a.upd || {};
  var o = e.verCur || a.appVersion || "\u2014";
  var ph = e.phase || "idle";
  function btn(act, label, dis){
    return '<button data-act="' + act + '"' + (dis ? ' disabled style="opacity:.55;cursor:default;"' : '') + '>' + label + '</button>';
  }
  var iconCheck = '<path d="M20 6 9 17l-5-5"/>';
  var iconSync = '<path d="M21 12a9 9 0 1 1-2.64-6.36M21 3v6h-6"/>';
  var iconWarn = '<path d="M12 9v4M12 17h.01M10.3 3.9 1.8 18a2 2 0 0 0 1.7 3h17a2 2 0 0 0 1.7-3L13.7 3.9a2 2 0 0 0-3.4 0z"/>';
  var iconDl = '<path d="M12 3v12M7 10l5 5 5-5M4 21h16"/>';
  var status, tone = "current";
  if (ph === "checking") { status = r("\u0628\u0631\u0631\u0633\u06cc \u0628\u0647\u200c\u0631\u0648\u0632\u0631\u0633\u0627\u0646\u06cc", "Checking\u2026"); tone = "busy"; }
  else if (ph === "uptodate") { status = r("\u0628\u0647\u200c\u0631\u0648\u0632 \u0647\u0633\u062a\u06cc\u062f", "You\u2019re up to date"); tone = "ok"; }
  else if (ph === "available") { status = r("\u0628\u0647\u200c\u0631\u0648\u0632\u0631\u0633\u0627\u0646\u06cc \u062c\u062f\u06cc\u062f \u0645\u0648\u062c\u0648\u062f \u0627\u0633\u062a", "Update available"); tone = "new"; }
  else if (ph === "downloading") { status = r("\u062f\u0631\u06cc\u0627\u0641\u062a \u0628\u0647\u200c\u0631\u0648\u0632\u0631\u0633\u0627\u0646\u06cc", "Downloading update"); tone = "busy"; }
  else if (ph === "verifying") { status = r("\u062a\u0623\u06cc\u06cc\u062f \u0633\u0644\u0627\u0645\u062a \u0641\u0627\u06cc\u0644", "Verifying download"); tone = "busy"; }
  else if (ph === "ready" || ph === "applying") { status = r("\u0622\u0645\u0627\u062f\u0647 \u0646\u0635\u0628", "Installing update"); tone = "busy"; }
  else if (ph === "failed" || ph === "neterror") { status = r("\u062e\u0637\u0627 \u062f\u0631 \u0628\u0647\u200c\u0631\u0648\u0632\u0631\u0633\u0627\u0646\u06cc", "Update failed"); tone = "bad"; }
  else { status = r("\u0646\u0633\u062e\u0647 \u0641\u0639\u0644\u06cc", "Current version"); tone = "current"; }
  var markIcon = tone === "ok" ? iconCheck : tone === "new" ? iconDl : tone === "bad" ? iconWarn : iconSync;
  var markColor = tone === "ok" ? "var(--gc-success)" : tone === "new" ? "var(--gc-gold-ink)" : tone === "bad" ? "var(--gc-danger)" : tone === "busy" ? "var(--gc-violet)" : "var(--gc-text-mid)";
  var mark = '<span class="release-mark" aria-hidden="true"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="' + markColor + '" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"' + (tone === "busy" ? ' style="animation:ngSpin .8s linear infinite;"' : '') + '>' + markIcon + '</svg></span>';
  var rows = '<dl><div><dt>' + r("\u0646\u0633\u062e\u0647 \u0646\u0635\u0628 \u0634\u062f\u0647", "Installed version") + '</dt><dd><bdi>' + u(o) + '</bdi></dd></div>'
    + (e.verNew ? '<div><dt>' + r("\u0646\u0633\u062e\u0647 \u062c\u062f\u06cc\u062f", "New version") + '</dt><dd style="color:var(--gc-gold-ink);"><bdi>v' + u(e.verNew) + '</bdi></dd></div>' : '') + '</dl>';
  var copy = '<div class="release-copy">' + rows + '</div>';
  var btnArea = "";
  if (ph === "idle" || ph === "uptodate" || ph === "failed" || ph === "neterror") {
    btnArea = btn("updCheck", r("\u0628\u0631\u0631\u0633\u06cc \u0628\u0647\u200c\u0631\u0648\u0632\u0631\u0633\u0627\u0646\u06cc", "Check for Updates"));
  } else if (ph === "checking") {
    btnArea = btn("updCheck", r("\u062f\u0631 \u062d\u0627\u0644 \u0628\u0631\u0631\u0633\u06cc\u2026", "Checking\u2026"), true);
  } else if (ph === "available") {
    btnArea = btn("updInstall", r("\u062f\u0627\u0646\u0644\u0648\u062f \u0648 \u0646\u0635\u0628", "Download and Install"));
  } else if (ph === "downloading") {
    var pct = Math.max(0, Math.min(100, e.pct || 0));
    btnArea = '<div style="grid-column:2;grid-row:1 / 3;align-self:center;min-width:190px;"><div style="height:7px;border-radius:99px;background:var(--gc-elevated);overflow:hidden;"><div style="height:100%;width:' + pct + '%;border-radius:99px;background:var(--gc-violet);transition:width .2s ease;"></div></div><div dir="ltr" style="display:flex;justify-content:space-between;font-family:var(--font-latin);font-size:11.5px;color:var(--gc-text-mid);margin-top:7px;"><span>' + pct + '%</span><span>' + (e.totalMb ? (Math.min(e.doneMb || 0, e.totalMb)).toFixed(1) + ' / ' + e.totalMb.toFixed(1) + ' MB' : '\u2014') + '</span></div></div>';
  } else if (ph === "verifying") {
    btnArea = '<div style="grid-column:2;grid-row:1 / 3;align-self:center;font-size:13px;color:var(--gc-text-mid);">' + r("\u062a\u0623\u06cc\u06cc\u062f \u0633\u0644\u0627\u0645\u062a \u0641\u0627\u06cc\u0644\u2026", "Verifying download\u2026") + '</div>';
  } else if (ph === "ready" || ph === "applying") {
    btnArea = '<div style="grid-column:2;grid-row:1 / 3;align-self:center;font-size:13px;color:var(--gc-text-mid);max-width:230px;">' + r("\u0646\u0635\u0628 \u062f\u0631 \u062c\u0631\u06cc\u0627\u0646 \u0627\u0633\u062a\u061b \u0627\u0648\u0646\u06cc\u06a9\u0633 \u0628\u0647\u200c\u0632\u0648\u062f\u06cc \u0645\u062c\u062f\u062f \u0627\u062c\u0631\u0627 \u0645\u06cc\u200c\u0634\u0648\u062f.", "Installing \u2014 ONYX will restart automatically.") + '</div>';
  }
  var note = "";
  if (ph === "uptodate") {
    note = '<p class="scale-note" style="margin:0;">' + r("\u062f\u0631 \u062d\u0627\u0644 \u062d\u0627\u0636\u0631 \u062c\u062f\u06cc\u062f\u200c\u062a\u0631\u06cc\u0646 \u0646\u0633\u062e\u0647 \u0631\u0627 \u062f\u0627\u0631\u06cc\u062f.", "You are running the latest version.") + '</p>';
  } else if (ph === "failed" || ph === "neterror") {
    var msgMap = {
      "update.err.net": [r("\u0627\u062a\u0635\u0627\u0644 \u0628\u0647 \u0633\u0631\u0648\u0631 \u0628\u0647\u200c\u0631\u0648\u0632\u0631\u0633\u0627\u0646\u06cc \u0628\u0631\u0642\u0631\u0627\u0631 \u0646\u0634\u062f. \u062f\u0648\u0628\u0627\u0631\u0647 \u062a\u0644\u0627\u0634 \u06a9\u0646\u06cc\u062f.", "Could not reach the update server. Try again.")],
      "update.err.hash": [r("\u0633\u0644\u0627\u0645\u062a \u0641\u0627\u06cc\u0644 \u062a\u0623\u06cc\u06cc\u062f \u0646\u0634\u062f \u0648 \u062f\u0627\u0646\u0644\u0648\u062f \u06a9\u0646\u0627\u0631 \u06af\u0630\u0627\u0634\u062a\u0647 \u0634\u062f. \u0647\u06cc\u0686 \u0686\u06cc\u0632\u06cc \u062a\u063a\u06cc\u06cc\u0631 \u0646\u06a9\u0631\u062f\u0647 \u0627\u0633\u062a.", "The downloaded file failed its integrity check and was discarded. Nothing was changed.")],
      "update.err.feed": [r("اطلاعات به\u200cروزرسانی تأیید نشد. هیچ چیز تغییر نکرد.", "Update metadata failed signature verification. Nothing was changed.")],
      "update.err.generic": [r("به\u200cروزرسانی کامل نشد. نصب شما تغییری نکرده است.", "The update did not finish. Your installation is unchanged.")],
      "update.err.permission": [r("اجازه به\u200cروزرسانی پوشه وجود ندارد. هیچ چیز تغییر نکرد.", "ONYX does not have permission to update this folder. Nothing was changed.")],
      "update.err.installer": [r("نصب کامل نشد. نسخه قبلی بازگردانده شد.", "The installer did not finish. The previous version was restored.")],
      "update.err.apply": [r("جایگزینی فایل ها ناموفق بود. نسخه قبلی بازگردانده شد.", "Replacing files failed. The previous version was restored.")],
      "update.err.locked": [r("یک فایل توسط برنامه دیگری قفل است. هیچ چیز تغییر نکرد.", "A file is locked by another process. Nothing was changed.")],
      "update.err.appRunning": [r("اونیکس به\u200cموقع بسته نشد؛ به\u200cروزرسانی لغو شد.", "ONYX did not close in time; the update was cancelled.")],
      "update.err.backup": [r("نسخه پشتیبان معتبر ایجاد نشد. هیچ چیز تغییر نکرد.", "A verified backup could not be created. Nothing was changed.")],
      "update.err.rollback": [r("بازگشت خودکار کامل نشد. اونیکس در شروع بعدی تعمیر می\u200cشود.", "Automatic rollback failed. ONYX will repair itself at next start.")],
      "update.err.version": [r("نسخه جدید پس از نصب تأیید نشد؛ نسخه قبلی بازگردانده شد.", "The new version could not be verified; the previous version was restored.")],
      "update.err.timeout": [r("زمان به\u200cروزرسانی به\u200cپایان رسید. هیچ چیز تغییر نکرد.", "The update timed out. Nothing was changed.")],
      "update.err.busy": [r("یک به\u200cروزرسانی در حال اجرا است.", "Another update is already in progress.")],
      "update.err.disk": [r("\u0641\u0636\u0627\u06cc \u06a9\u0627\u0641\u06cc \u0631\u0648\u06cc \u062f\u06cc\u0633\u06a9 \u0648\u062c\u0648\u062f \u0646\u062f\u0627\u0631\u062f.", "There is not enough free disk space.")],
      "update.err.noupdater": [r("\u06a9\u0645\u06a9\u200c\u06cc\u0627\u0631 \u0628\u0647\u200c\u0631\u0648\u0632\u0631\u0633\u0627\u0646\u06cc \u067e\u06cc\u062f\u0627 \u0646\u0634\u062f.", "The update helper is missing.")],
      "update.err.handoff": [r("\u0628\u0647\u200c\u0631\u0648\u0632\u0631\u0633\u0627\u0646\u06cc \u0622\u0645\u0627\u062f\u0647 \u0646\u0634\u062f. \u0627\u0648\u0646\u06cc\u06a9\u0633 \u0628\u062f\u0648\u0646 \u062a\u063a\u06cc\u06cc\u0631 \u0631\u0648\u0634\u0646 \u0645\u0627\u0646\u062f.", "The update could not be prepared. ONYX was left running and unchanged.")],
      "update.err.asset": [r("\u0628\u0633\u062a\u0647 \u0645\u0648\u0631\u062f \u0646\u06cc\u0627\u0632 \u0627\u06cc\u0646 \u0646\u0635\u0628 \u062f\u0631 \u0627\u06cc\u0646 \u0627\u0646\u062a\u0634\u0627\u0631 \u06cc\u0627\u0641\u062a \u0646\u0634\u062f.", "The release does not contain the expected download.")],
      "update.err.pathlong": [r("پوشه اونیکس در مسیری قرار دارد که برای ویندوز بیش از حد عمیق است. اونیکس را به مسیر کوتاه‌تری منتقل کنید و دوباره تلاش کنید. هیچ چیزی تغییر نکرده است.", "The ONYX folder is in a location that is too deep for Windows. Move ONYX to a shorter folder path and try the update again. Nothing was changed.")],
      "update.err.recover": [r("یک به\u200cروزرسانی نیمه\u200cکاره شناسایی شد. بازگرداندن خودکار نسخه قبلی کامل نشد - لطفاً گزارش به\u200cروزرسانی اونیکس را بررسی کنید و دوباره تلاش کنید.", "An interrupted update was detected. The previous version could not be fully restored automatically - please check the ONYX update log and try the update again.")],
    };
    var pair = msgMap[e.error];
    var msg = pair ? pair[0] : r("\u0628\u0647\u200c\u0631\u0648\u0632\u0631\u0633\u0627\u0646\u06cc \u0627\u0646\u062c\u0627\u0645 \u0646\u0634\u062f. \u0627\u0648\u0646\u06cc\u06a9\u0633 \u0628\u062f\u0648\u0646 \u062a\u063a\u06cc\u06cc\u0631 \u0631\u0648\u0634\u0646 \u0645\u0627\u0646\u062f.", "The update did not finish. ONYX was left running and unchanged.");
    note = '<p class="scale-note" style="margin:0;color:var(--gc-danger);">' + msg + '</p>';
  }
  return '<section class="settings-column settings-update"><h2>' + r("\u0628\u0647\u200c\u0631\u0648\u0632\u0631\u0633\u0627\u0646\u06cc", "Update") + '</h2><div class="settings-release ' + (ph === "available" ? "available" : "current") + '">' + mark + '<span class="release-status">' + status + '</span>' + copy + btnArea + '</div>' + note + '</section>';
}
n.on("updCheck", function(){ c({action:"updCheck"}); });
n.on("updInstall", function(){ c({action:"updInstall"}); });
window.renderSettings=function(){var e=a,t='<div style="display:flex;justify-content:space-between;align-items:center;padding:12px 18px;border-bottom:1px solid var(--gc-hairline);"><div><div style="font-size:17px">\u0632\u0628\u0627\u0646 \u0628\u0631\u0646\u0627\u0645\u0647</div></div>'+n.dd("lang",[{v:"fa",label:"\u0641\u0627\u0631\u0633\u06CC"},{v:"en",label:"English"}],e.lang==="en"?"en":"fa",{mk:"dd-lang",fa:!0,w:"150px"})+"</div>",o='<div style="font-size:13px;font-weight:700;color:var(--gc-text-mid);margin-bottom:10px;">\u062A\u0646\u0638\u06CC\u0645\u0627\u062A \u0645\u062D\u0644\u06CC</div><div class="settings-local-card" style="background:var(--gc-surface);border:1px solid var(--gc-hairline);margin-bottom:22px;">'+(e.edition==="global"?"":t)+m("\u0627\u062C\u0631\u0627\u06CC \u062E\u0648\u062F\u06A9\u0627\u0631 \u0628\u0627 \u0648\u06CC\u0646\u062F\u0648\u0632","autoStart",!!e.autoStart)+m("\u0627\u0639\u0644\u0627\u0646\u200C\u0647\u0627\u06CC \u06A9\u0646\u0627\u0631 \u0633\u0627\u0639\u062A \u0648\u06CC\u0646\u062F\u0648\u0632","notify",!!e.notify)+'<div class="settings-window-row" style="display:flex;justify-content:space-between;align-items:center;padding:16px 18px;"><div><div style="font-size:17px">'+r("\u062F\u06A9\u0645\u0647\u200C\u0647\u0627\u06CC \u067E\u0646\u062C\u0631\u0647","Window controls")+'</div></div>'+n.seg("windowControls",[{v:"windows",label:r("\u0648\u06CC\u0646\u062F\u0648\u0632","Windows")},{v:"mac",label:r("\u0645\u06A9","Mac")}],((e.windowControls||(window.localStorage&&window.localStorage.onyxWinCtrls))==="mac"?"mac":"windows"),{mk:"settings-window-controls",w:"136px"})+"</div>",i=n.normalizeTheme(e.theme),s='<section class="settings-column settings-theme"><h2>\u062A\u0645 \u0628\u0631\u0646\u0627\u0645\u0647</h2><div class="settings-theme-card">'+n.editions.renderPicker(i)+'</div><p class="scale-note">\u0627\u0648\u0631\u0644\u06CC \u062F\u0627\u062E\u0644 \u0628\u0627\u0632\u06CC \u0647\u0645\u06CC\u0634\u0647 \u062A\u06CC\u0631\u0647 \u0645\u06CC\u200C\u0645\u0648\u0646\u0647 \u06A9\u0647 \u0631\u0648\u06CC \u062A\u0635\u0648\u06CC\u0631 \u0628\u0627\u0632\u06CC \u062E\u0648\u0627\u0646\u0627 \u0628\u0634\u0647.</p></section>',d='<div style="font-size:13px;font-weight:700;color:var(--gc-text-mid);margin-top:22px;margin-bottom:10px;">\u062D\u0631\u06CC\u0645 \u062E\u0635\u0648\u0635\u06CC</div><div style="background:var(--gc-surface);border:1px solid var(--gc-hairline);border-right:3px solid var(--gc-success);padding:16px 18px;margin-bottom:22px;font-size:14px;color:var(--gc-text-mid);line-height:2;">\u0635\u0641\u062D\u0647 \u0636\u0628\u0637 \u0646\u0645\u06CC\u200C\u0634\u0648\u062F \xB7 \u06A9\u06CC\u0628\u0648\u0631\u062F \u0648 \u0645\u0627\u0648\u0633 \u062E\u0648\u0627\u0646\u062F\u0647 \u0646\u0645\u06CC\u200C\u0634\u0648\u062F \xB7 \u0641\u0627\u06CC\u0644\u200C\u0647\u0627\u06CC \u0628\u0627\u0632\u06CC \u0628\u0627\u0632 \u0646\u0645\u06CC\u200C\u0634\u0648\u062F. \u0645\u062A\u0631\u06CC\u06A9\u200C\u0647\u0627\u06CC \u062A\u062C\u0645\u06CC\u0639\u06CC FPS/\u0639\u0645\u0644\u06A9\u0631\u062F \u062B\u0628\u062A \u0645\u06CC\u200C\u0634\u0648\u062F \u0648 \u062F\u0627\u062F\u0647\u0654 \u062E\u0627\u0645 frame-time \u0647\u0631\u06AF\u0632 \u0622\u067E\u0644\u0648\u062F \u0646\u0645\u06CC\u200C\u0634\u0648\u062F.</div>',l='<div style="display:flex;justify-content:space-between;align-items:center;padding-top:24px;margin-top:22px;border-top:1px solid var(--gc-hairline);"><div style="display:flex;flex-direction:column;gap:7px;"><span dir="ltr" style="font-family:var(--font-latin);font-size:12px;color:var(--gc-text-low);">ONYX \xB7 '+u(e.appVersion||e.upd&&e.upd.verCur||"\u2014")+'</span></div><div style="display:flex;gap:10px;"><button data-act="viewLog" style="font-family:var(--font-persian);font-weight:600;border-radius:var(--onyx-control-radius,4px);border:none;background:transparent;color:var(--gc-text-mid);padding:10px 18px;font-size:14px;cursor:pointer;">\u0630\u062E\u06CC\u0631\u0647 \u0641\u0627\u06CC\u0644 \u0644\u0627\u06AF</button></div></div>';return'<div class="settings-layout" style="padding:22px 24px 26px;">'+h()+'<div class="settings-pair"><section class="settings-column">'+o+"</section>"+k()+'</div><div class="settings-pair settings-appearance">'+s+w()+"</div>"+tgHtml()+d+l+"</div>"},n.on("theme",function(e){var t=n.normalizeTheme(e);a.theme!==t&&(a.theme=t,n.applyTheme(t),p(),c({action:"theme",value:t}))}),n.on("autoStart",function(){a.autoStart=!a.autoStart,p(),c({action:"autoStart",value:!!a.autoStart})}),n.on("notify",function(){a.notify=!a.notify,p(),c({action:"notify",value:!!a.notify})}),n.on("uiZoom",function(e){var t=parseInt(e,10);x.indexOf(t)<0||t>(a.uiZoomMax||200)||(a.uiZoom=t,p(),c({action:"uiZoom",value:t}))}),n.on("lang",function(e){if(a.edition!=="global"){var t=e==="en"?"en":"fa";if(a.dd=null,(a.lang==="en"?"en":"fa")===t){p();return}a.lang=t,n.applyLang(t),p(),c({action:"lang",value:t})}}),n.on("viewLog",function(){c({action:"viewLog"})});

var tgOwnOpen = false, tgOwnMode = null, tgDiscPending = false, tgConnectOpen = false, tgConnectQr = "", tgConnectLink = "", tgConnectBusy = false, tgConnectErr = "", tgDiscDone = null, tgDiscFinish = null, tgConnectSeq = 0, tgDiscConfirmOpen = false, tgBackendErr = false, tgConnectBot = "";
var tgProxyForm = null, tgProxyMsg = "", tgProxyMsgErr = false, tgPingBusy = false, tgPingSeenSeq = 0;
// The backend owns the custom-bot configuration: which bot it polls and how the
// owner chat is registered. The page only reads that mode, never a token.
function tgBase(){ return String(a.tgBackend || "http://127.0.0.1:8787").replace(/\/+$/, ""); }
function tgIsCustom(){ return (tgCfg && tgCfg.mode === "custom") || a.tgMode === "custom"; }
function tgCfgFetch(){
  if (typeof fetch !== "function") { return; }
  fetch(tgBase() + "/api/bot/config", { method: "GET", mode: "cors", credentials: "omit", cache: "no-store" })
    .then(function(r){ return r.json().catch(function(){ return {}; }); })
    .then(function(j){
      if (!j || !j.ok) { tgCfgFail(); return; }
      tgCfgDown = false;
      var mode = j.mode === "custom" ? "custom" : "official";
      var bot = String(j.bot || "");
      var changed = !tgCfg || tgCfg.mode !== mode || tgCfg.bot !== bot;
      tgCfg = { mode: mode, bot: bot };
      if (changed) { p(); }
    })
    .catch(function(){ tgCfgFail(); });
}
// The relay (ONYX service) is a separate process; when it is not listening we
// must not pretend "no bot configured" (that forced the token form open while
// the account was still Connected). Show a service row with Retry instead and
// keep probing until the service is back.
function tgCfgFail(){
  if (!tgCfgDown) { tgCfgDown = true; p(); }
  if (!tgCfgRetryTimer) {
    tgCfgRetryTimer = setTimeout(function(){ tgCfgRetryTimer = 0; tgCfgFetch(); }, 10000);
  }
}
n.on("tgSvcRetry", function(){
  tgCfgDown = false; p();
  // poke the app: it auto-starts the relay when it is not listening
  c({ action: "telegramPing" });
  if (tgCfgRetryTimer) { clearTimeout(tgCfgRetryTimer); tgCfgRetryTimer = 0; }
  setTimeout(tgCfgFetch, 1500);
});
function tgOwnFailMsg(err){
  if (err === "bad_token") {
    return n.isEn() ? "Telegram rejected this token. Check it and try again." : "\u062A\u0644\u06AF\u0631\u0627\u0645 \u0627\u06CC\u0646 \u062A\u0648\u06A9\u0646 \u0631\u0627 \u0646\u067E\u0630\u06CC\u0631\u0641\u062A. \u062F\u0648\u0628\u0627\u0631\u0647 \u0628\u0631\u0631\u0633\u06CC \u06A9\u0646\u06CC\u062F.";
  }
  if (err === "token_rejected" || err === "token_unreachable" || err === "bot_unreachable" || err === "tg_unreachable" || err === "relay_error") {
    return n.isEn()
      ? "The ONYX service is running, but Telegram is not reachable from this computer. Set up your proxy in the Proxy section below (or start your filter-bypass tool), press Test Ping until it is green, then Save & Connect again."
      : "\u0633\u0631\u0648\u06CC\u0633 ONYX \u062f\u0631 \u062d\u0627\u0644 \u0627\u062c\u0631\u0627\u0633\u062a \u0648\u0644\u06cc \u062a\u0644\u06af\u0631\u0627\u0645 \u0627\u0632 \u0627\u06cc\u0646 \u0631\u0627\u06cc\u0627\u0646\u0647 \u062f\u0631 \u062f\u0633\u062a\u0631\u0633 \u0646\u06cc\u0633\u062a. \u062f\u0631 \u0628\u062e\u0634 \u067e\u0631\u0627\u06a9\u0633\u06cc \u067e\u0627\u06cc\u06cc\u0646\u060c \u067e\u0631\u0627\u06a9\u0633\u06cc \u062e\u0648\u062f \u0631\u0627 \u0648\u0627\u0631\u062f \u06a9\u0646\u06cc\u062f (\u06cc\u0627 \u0641\u06cc\u0644\u062a\u0631\u0634\u06a9\u0646 \u0631\u0627 \u0631\u0648\u0634\u0646 \u06a9\u0646\u06cc\u062f)\u060c \u062a\u0627 \u00ab\u062a\u0633\u062a \u067e\u06cc\u0646\u06af\u00bb \u0633\u0628\u0632 \u0634\u0648\u062f \u060c \u0633\u067e\u0633 \u062f\u0648\u0628\u0627\u0631\u0647 \u00ab\u0630\u062e\u06cc\u0631\u0647 \u0648 \u0627\u062a\u0635\u0627\u0644\u00bb \u06a9\u0646\u06cc\u062F.";
  }
  return n.isEn() ? "Could not reach the ONYX service. Make sure it is running, then try again." : "\u062F\u0633\u062A\u0631\u0633\u06CC \u0628\u0647 \u0633\u0631\u0648\u06CC\u0633 ONYX \u0645\u0645\u06A9\u0646 \u0646\u0634\u062F. \u0645\u0637\u0645\u0626\u0646 \u0634\u0648\u06CC\u062F \u0633\u0631\u0648\u06CC\u0633 \u062F\u0631 \u062D\u0627\u0644 \u0627\u062C\u0631\u0627\u0633\u062A \u0648 \u062F\u0648\u0628\u0627\u0631\u0647 \u062A\u0644\u0627\u0634 \u06A9\u0646\u06CC\u062F.";
}
var tgCfg = null, tgOwnErr = "", tgCfgDown = false, tgCfgRetryTimer = 0;
// A Disconnect owns the pairing session until it has finished. Connect waits
// on this promise instead of issuing a token against a session still going away.
function tgDiscArm(){ if (!tgDiscDone) { tgDiscDone = new Promise(function(res){ tgDiscFinish = res; }); } return tgDiscDone; }
function tgDiscSettle(){ if (tgDiscFinish) { var f = tgDiscFinish; tgDiscFinish = null; tgDiscDone = null; f(); } }
var tgDiscMode = "unbind";

function tgHasBot(){ return !!(tgCfg && tgCfg.mode === "custom") || a.tgMode === "custom"; }

function tgHtml(){
  var en = n.isEn();
  var hasBot = tgHasBot();
  var bound = String(a.tgBoundChat || "");
  var botName = String((tgCfg && tgCfg.bot) || a.tgBotHandle || "");
  var backend = String(a.tgBackend || "");
  // A connected account never needs the token form. Force it open only while
  // nothing is paired yet AND the service answered (a service outage must not
  // fall back to the token form - saving there would fail anyway).
  if (!hasBot && !bound && !tgCfgDown) { tgOwnOpen = true; }
  var ownOpen = tgOwnOpen === true && (!bound || hasBot);
  var box = "width:100%;box-sizing:border-box;border:1px solid var(--gc-hairline);border-radius:var(--onyx-control-radius,8px);background:var(--gc-elevated);color:var(--gc-text);padding:10px 12px;font-size:14px;font-family:var(--font-latin);direction:ltr;";
  var btn = "border:1px solid var(--gc-hairline);border-radius:var(--onyx-control-radius,6px);background:var(--gc-elevated);color:var(--gc-text);padding:9px 16px;font-size:14px;cursor:pointer;";
  var danger = "border:1px solid var(--gc-danger);border-radius:var(--onyx-control-radius,6px);background:transparent;color:var(--gc-danger);padding:9px 16px;font-size:14px;cursor:pointer;";
  var head = "font-size:13px;font-weight:700;color:var(--gc-text-mid);margin-bottom:10px;";
  var title = en ? "Telegram Connection" : "\u0627\u062a\u0635\u0627\u0644 \u062a\u0644\u06af\u0631\u0627\u0645";
  var lActive = en ? "Bot" : "\u0631\u0628\u0627\u062a";
  var lChat = en ? "Chat ID" : "\u0634\u0646\u0627\u0633\u0647 \u0686\u062a";
  var lToken = en ? "Bot token" : "\u062a\u0648\u06a9\u0646 \u0631\u0628\u0627\u062a";
  var lPaste = en ? "Paste" : "\u0686\u0633\u0628\u0627\u0646\u062f\u0646";
  var lSave = en ? "Save & connect" : "\u0630\u062e\u06cc\u0631\u0647 \u0648 \u0627\u062a\u0635\u0627\u0644";
  var lCancel = en ? "Cancel" : "\u0627\u0646\u0635\u0631\u0627\u0641";
  var lDisc = en ? "Disconnect" : "\u0642\u0637\u0639 \u0627\u062a\u0635\u0627\u0644";
  var lConn = en ? "Pairing code" : "\u06a9\u062f \u0627\u062a\u0635\u0627\u0644";
  var lChange = en ? "Change bot" : "\u062a\u063a\u06cc\u06cc\u0631 \u0631\u0628\u0627\u062a";
  var lRemove = en ? "Remove bot" : "\u062d\u0630\u0641 \u0631\u0628\u0627\u062a";
  var sOn = en ? "Connected" : "\u0645\u062a\u0635\u0644";
  var sWait = en ? "Not paired yet" : "\u0647\u0646\u0648\u0632 \u062c\u0641\u062a \u0646\u0634\u062f\u0647";
  var sNone = en ? "No bot configured" : "\u0631\u0628\u0627\u062a\u06cc \u062a\u0646\u0638\u06cc\u0645 \u0646\u0634\u062f\u0647";
  var pill = bound ? sOn : (hasBot ? sWait : sNone);
  var pillColor = bound ? "var(--gc-success)" : (hasBot ? "#c9a227" : "var(--gc-text-low)");
  var lErrBad = en ? "Enter a valid bot token (digits, then a colon, then letters)." : "\u06cc\u06a9 \u062a\u0648\u06a9\u0646 \u0645\u0639\u062a\u0628\u0631 \u0648\u0627\u0631\u062f \u06a9\u0646\u06cc\u062f (\u0627\u0639\u062f\u0627\u062f\u060c \u062f\u0648\u0646\u0648\u060c \u062d\u0631\u0648\u0641).";
  var hint = en
    ? "ONYX ships without a bot. Create your own in 30 seconds: message @BotFather on Telegram, send /newbot, then paste the token here. It is stored only on this PC and talks straight to Telegram - no vendor server ever sees it."
    : "\u0627\u0648\u0646\u06cc\u06a9\u0633 \u0628\u0627 \u0631\u0628\u0627\u062a \u0622\u0645\u0627\u062f\u0647 \u0645\u0646\u062a\u0634\u0631 \u0646\u0645\u06cc\u200c\u0634\u0648\u062f. \u062f\u0631 30 \u062b\u0627\u0646\u06cc\u0647 \u0631\u0628\u0627\u062a \u062e\u0648\u062f\u062a\u0627\u0646 \u0631\u0627 \u0628\u0633\u0627\u0632\u06cc\u062f: \u062f\u0631 \u062a\u0644\u06af\u0631\u0627\u0645 \u0628\u0647 @BotFather \u067e\u06cc\u0627\u0645 \u062f\u0647\u06cc\u062f\u060c /newbot \u0628\u0641\u0631\u0633\u062a\u06cc\u062f \u0648 \u062a\u0648\u06a9\u0646 \u0631\u0627 \u0627\u06cc\u0646\u062c\u0627 \u0648\u0627\u0631\u062f \u06a9\u0646\u06cc\u062f. \u062a\u0648\u06a9\u0646 \u0641\u0642\u0637 \u0631\u0648\u06cc \u0647\u0645\u06cc\u0646 \u0631\u0627\u06cc\u0627\u0646\u0647 \u0645\u06cc\u200c\u0645\u0627\u0646\u062f \u0648 \u0645\u0633\u062a\u0642\u06cc\u0645 \u0628\u0647 \u062a\u0644\u06af\u0631\u0627\u0645 \u0635\u0644 \u0645\u06cc\u200c\u0634\u0648\u062f\u061b \u0647\u06cc\u0686 \u0633\u0631\u0648\u0631 \u0633\u0627\u0632\u0646\u062f\u0647\u200c\u0627\u06cc \u0622\u0646 \u0631\u0627 \u0646\u0645\u06cc\u200c\u0628\u06cc\u0646\u062f.";
  var steps = en
    ? ["Open Telegram, message @BotFather and send /newbot.", "Paste the bot token below and save.", "Scan the pairing QR with your phone and tap Start."]
    : ["\u062f\u0631 \u062a\u0644\u06af\u0631\u0627\u0645 \u0628\u0627 @BotFather \u06af\u0641\u062a\u06af\u0648 \u06a9\u0646\u06cc\u062f \u0648 /newbot \u0628\u0641\u0631\u0633\u062a\u06cc\u062f.", "\u062a\u0648\u06a9\u0646 \u0631\u0628\u0627\u062a \u0631\u0627 \u067e\u0627\u06cc\u06cc\u0646 \u0648\u0627\u0631\u062f \u06a9\u0631\u062f\u0647 \u0648 \u0630\u062e\u06cc\u0631\u0647 \u06a9\u0646\u06cc\u062f.", "\u06a9\u062f QR \u0631\u0627 \u0628\u0627 \u06af\u0648\u0634\u06cc \u0627\u0633\u06a9\u0646 \u06a9\u0631\u062f\u0647 \u0648 Start \u0631\u0627 \u0628\u0632\u0646\u06cc\u062f."];
  var lReady = en ? "Your bot is live - tap \u201cPairing code\u201d, scan the QR and press Start." : "\u0631\u0628\u0627\u062a \u0634\u0645\u0627 \u0641\u0639\u0627\u0644 \u0627\u0633\u062a - \u0631\u0648\u06cc \u00ab\u06a9\u062f \u0627\u062a\u0635\u0627\u0644\u00bb \u0628\u0632\u0646\u06cc\u062f\u060c QR \u0631\u0627 \u0627\u0633\u06a9\u0646 \u06a9\u0631\u062f\u0647 \u0648 Start \u0631\u0627 \u0628\u0632\u0646\u06cc\u062f.";
  if (!bound) { tgDiscPending = false; tgDiscSettle(); }
  if (bound && tgConnectOpen) { tgConnectOpen = false; tgConnectQr = ""; tgConnectLink = ""; tgConnectErr = ""; tgConnectBusy = false; }
  var lBackend = en ? "Backend URL" : "\u0622\u062f\u0631\u0633 \u0633\u0631\u0648\u06cc\u0633";
  var backendRow = (backend && (tgConnectErr || tgBackendErr))
    ? '<div class="onyx-tg-row">'
      + '<span class="onyx-tg-label">' + lBackend + '</span>'
      + '<span class="onyx-tg-value onyx-tg-mask" dir="ltr" tabindex="0"><span class="onyx-tg-mask-full">' + u(backend) + '</span><span class="onyx-tg-mask-dots" aria-hidden="true">' + dots + '</span></span>'
      + '</div>'
    : "";
  var dots = "\u2022\u2022\u2022\u2022\u2022\u2022\u2022\u2022\u2022\u2022";
  var svcRow = tgCfgDown
    ? '<div class="onyx-tg-row" style="align-items:center;">'
      + '<span class="onyx-tg-label">' + (en ? "Service" : "\u0633\u0631\u0648\u06CC\u0633") + '</span>'
      + '<span style="display:flex;gap:10px;align-items:center;flex-wrap:wrap;justify-content:flex-end;">'
      + '<span style="color:var(--gc-danger);font-size:13px;">' + (en ? "ONYX service unreachable" : "\u0633\u0631\u0648\u06CC\u0633 ONYX \u062F\u0631 \u062F\u0633\u062A\u0631\u0633 \u0646\u06CC\u0633\u062A") + '</span>'
      + '<button type="button" data-act="tgSvcRetry" style="' + btn + '">' + (en ? "Retry" : "\u062A\u0644\u0627\u0634 \u062F\u0648\u0628\u0627\u0631\u0647") + '</button>'
      + '</span></div>'
    : "";
  var actionRow = (hasBot || bound)
    ? '<div class="onyx-tg-row">'
      + '<span class="onyx-tg-label">' + (en ? "Access" : "\u062f\u0633\u062a\u0631\u0633\u06cc") + '</span>'
      + '<span style="display:flex;gap:10px;flex-wrap:wrap;justify-content:flex-end;">'
      + (bound
          ? '<button type="button" data-act="tgDisconnect"' + (tgDiscPending ? ' disabled aria-disabled="true"' : '') + ' style="' + danger + (tgDiscPending ? 'opacity:.6;cursor:default;' : '') + '">' + (tgDiscPending ? (en ? "Disconnecting\u2026" : "\u062f\u0631 \u062d\u0627\u0644 \u0642\u0637\u0639...") : lDisc) + '</button>'
          : (hasBot ? '<button type="button" data-act="tgConnect" style="' + btn + '">' + lConn + '</button>' : ''))
      + (hasBot ? '<button type="button" data-act="tgRemoveBot" style="' + btn + '">' + lRemove + '</button>' : '')
      + '</span></div>'
    : "";
  var readyRow = (hasBot && !bound && !ownOpen)
    ? '<div class="onyx-tg-start">' + (botName ? '<span dir="ltr">@' + u(botName) + '</span> ' : "") + lReady + '</div>'
    : "";
  var panel = ownOpen
    ? '<div class="onyx-tg-panel">'
      + '<ol style="margin:6px 0 12px;padding-inline-start:20px;font-size:13px;color:var(--gc-text-mid);line-height:1.9;">' + steps.map(function(x){ return '<li>' + u(x) + '</li>'; }).join("") + '</ol>'
      + '<label class="onyx-tg-label" for="onyxTgToken">' + lToken + '</label>'
      + '<div class="onyx-tg-token-row">'
      + '<input id="onyxTgToken" type="password" autocomplete="off" spellcheck="false" placeholder="123456:ABC-DEF..." style="' + box + 'flex:1 1 auto;min-width:0;"/>'
      + '<button type="button" data-act="tgPasteToken" class="onyx-tg-paste">' + lPaste + '</button>'
      + '</div>'
      + (tgOwnErr ? '<div class="onyx-tg-err">' + u(tgOwnErr) + '</div>' : "")
      + '<div style="display:flex;gap:10px;align-items:center;flex-wrap:wrap;">'
      + '<button type="button" data-act="tgSave" style="' + btn + '">' + lSave + '</button>'
      + (hasBot ? '<button type="button" data-act="tgOwnClose" style="' + btn + '">' + lCancel + '</button>' : "")
      + '</div>'
      + '</div>'
    : "";
  var html = '<div class="onyx-tg" style="margin-top:22px;">'
    + '<div style="' + head + '">' + title + '</div>'
    + '<div class="onyx-tg-card">'
    + '<div class="onyx-tg-row">'
    + '<div style="display:flex;flex-direction:column;gap:3px;min-width:0;">'
    + '<span class="onyx-tg-label">' + lActive + '</span>'
    + '<span class="onyx-tg-bot" dir="ltr">' + u(hasBot ? (botName ? "@" + botName : "\u2026") : "\u2014") + '</span>'
    + '</div>'
    + '<span class="onyx-tg-pill" style="color:' + pillColor + ';">' + pill + '</span>'
    + '</div>'
    + '<div class="onyx-tg-row">'
    + '<span class="onyx-tg-label">' + lChat + '</span>'
    + (bound
        ? '<span class="onyx-tg-value onyx-tg-mask" dir="ltr" tabindex="0"><span class="onyx-tg-mask-full">' + u(bound) + '</span><span class="onyx-tg-mask-dots" aria-hidden="true">' + dots + '</span></span>'
        : '<span class="onyx-tg-value" dir="ltr">\u2014</span>')
    + '</div>'
    + backendRow + svcRow + readyRow + actionRow
    + panel
    + tgProxySection(en)
    + '<div class="onyx-tg-hint">' + hint + '</div>'
    + '</div></div>' + tgConnectModal(en) + tgDiscConfirmModal(en);
  return html;
}

// ---- proxy section: SOCKS5 / HTTP / MTProto (Secret) + system fallback ----
// tgProxyForm holds only fields the user actually touched; untouched fields
// keep following the state the app pushes (saved config, post-reload edits).
function tgProxyVals(){
  var f = tgProxyForm || {};
  function g(k, v){ return (f[k] === undefined || f[k] === null) ? v : f[k]; }
  return {
    mode: g("mode", String(a.tgProxyMode || "system")),
    host: g("host", String(a.tgProxyHost || "")),
    port: g("port", String(a.tgProxyPort || "")),
    user: g("user", String(a.tgProxyUser || "")),
    pass: String(f.pass || ""),
    secret: String(f.secret || "")
  };
}
function tgProxyReadDom(){
  var f = tgProxyForm = tgProxyForm || {};
  var g = function(id){ var e = document.getElementById(id); return (e && e.tagName === "INPUT") ? String(e.value || "") : null; };
  var m0 = document.getElementById("onyxTgProxyMode"); var m = (m0 && m0.tagName === "SELECT") ? String(m0.value || "") : null; if (m) { f.mode = m; }
  var h = g("onyxTgProxyHost"); if (h !== null) { f.host = h.trim(); }
  var pt = g("onyxTgProxyPort"); if (pt !== null) { f.port = pt.trim(); }
  var us = g("onyxTgProxyUser"); if (us !== null) { f.user = us.trim(); }
  var pw = g("onyxTgProxyPass"); if (pw !== null) { f.pass = pw; }
  var sc = g("onyxTgProxySecret"); if (sc !== null) { f.secret = sc.trim(); }
}
function tgProxySection(en){
  var f = tgProxyVals();
  var box = "width:100%;box-sizing:border-box;border:1px solid var(--gc-hairline);border-radius:var(--onyx-control-radius,8px);background:var(--gc-elevated);color:var(--gc-text);padding:9px 12px;font-size:14px;font-family:var(--font-latin);direction:ltr;";
  var btn = "border:1px solid var(--gc-hairline);border-radius:var(--onyx-control-radius,6px);background:var(--gc-elevated);color:var(--gc-text);padding:9px 16px;font-size:14px;cursor:pointer;";
  var label = "font-size:13px;color:var(--gc-text-mid);margin:10px 0 4px;";
  var explicit = f.mode === "socks5" || f.mode === "http" || f.mode === "mtproto";
  var auth = f.mode === "socks5" || f.mode === "http";
  var opts = [["system", en ? "System (auto-detect)" : "\u0633\u06cc\u0633\u062a\u0645\u06cc (\u062a\u0634\u062e\u06cc\u0635 \u062e\u0648\u062f\u06a9\u0627\u0631)"], ["none", en ? "Direct (no proxy)" : "\u0645\u0633\u062a\u0642\u06cc\u0645 (\u0628\u062f\u0648\u0646 \u067e\u0631\u0627\u06a9\u0633\u06cc)"], ["socks5", "SOCKS5"], ["http", "HTTP"], ["mtproto", en ? "MTProto (Secret)" : "MTProto (\u0633\u06a9\u0631\u062a)"]];
  var sel = '<select id="onyxTgProxyMode" style="' + box + '">' + opts.map(function(o){ return '<option value="' + o[0] + '"' + (f.mode === o[0] ? " selected" : "") + '>' + u(o[1]) + '</option>'; }).join("") + "</select>";
  var active = String(a.tgProxyActive || "");
  var fields = "";
  if (explicit) {
    fields = '<div style="display:grid;grid-template-columns:1fr 100px;gap:8px 10px;margin-top:6px;">'
      + '<div><div style="' + label + '">' + (en ? "Host" : "\u0622\u062f\u0631\u0633 \u0633\u0631\u0648\u0631") + '</div><input id="onyxTgProxyHost" dir="ltr" autocomplete="off" spellcheck="false" placeholder="proxy.example.com" style="' + box + '" value="' + u(f.host) + '"/></div>'
      + '<div><div style="' + label + '">' + (en ? "Port" : "\u067e\u0648\u0631\u062a") + '</div><input id="onyxTgProxyPort" dir="ltr" inputmode="numeric" autocomplete="off" placeholder="1080" style="' + box + '" value="' + u(f.port) + '"/></div>'
      + "</div>";
    if (auth) {
      fields += '<div style="display:grid;grid-template-columns:1fr 1fr;gap:8px 10px;">'
        + '<div><div style="' + label + '">' + (en ? "Username (optional)" : "\u06a9\u0627\u0631\u0628\u0631\u06cc (\u0627\u062e\u062a\u06cc\u0627\u0631\u06cc)") + '</div><input id="onyxTgProxyUser" dir="ltr" autocomplete="off" style="' + box + '" value="' + u(f.user) + '"/></div>'
        + '<div><div style="' + label + '">' + (en ? "Password (optional)" : "\u0631\u0645\u0632 \u0639\u0628\u0648\u0631 (\u0627\u062e\u062a\u06cc\u0627\u0631\u06cc)") + '</div><input id="onyxTgProxyPass" type="password" dir="ltr" autocomplete="off" placeholder="' + (a.tgProxyPassSet ? "\u2022\u2022\u2022\u2022\u2022\u2022 \u00b7 saved" : "") + '" style="' + box + '" value="' + u(f.pass) + '"/></div>'
        + "</div>";
    } else if (f.mode === "mtproto") {
      fields += '<div><div style="' + label + '">' + (en ? "Secret" : "\u0633\u06a9\u0631\u062a (Secret)") + '</div><input id="onyxTgProxySecret" dir="ltr" autocomplete="off" spellcheck="false" placeholder="' + (a.tgProxySecretSet ? "\u2022\u2022\u2022\u2022 \u00b7 saved" : "cafe\u2026babe (32 hex)") + '" style="' + box + '" value="' + u(f.secret) + '"/></div>'
        + '<div style="color:var(--gc-text-mid);font-size:12px;line-height:1.8;margin-top:6px;">' + (en
          ? "MTProto proxies tunnel raw TCP to Telegram's servers; the proxy itself decides where the Bot API traffic lands. Use Test Ping to verify your secret and route."
          : "\u067e\u0631\u0627\u06a9\u0633\u06cc MTProto \u062a\u0631\u0627\u0641\u06cc\u06a9 \u0631\u0627 \u0628\u0647 \u0633\u0631\u0648\u0631\u0647\u0627\u06cc \u062a\u0644\u06af\u0631\u0627\u0645 \u062a\u0648\u0646\u0644 \u0645\u06cc\u200c\u06a9\u0646\u062f\u061b \u062e\u0648\u062f \u067e\u0631\u0627\u06a9\u0633\u06cc \u0645\u0634\u062e\u0635 \u0645\u06cc\u200c\u06a9\u0646\u062f \u062a\u0631\u0627\u0641\u06cc\u06a9 Bot API \u0628\u0647 \u06a9\u062c\u0627 \u0645\u06cc\u200c\u0631\u0633\u062f. \u0628\u0627 \u00ab\u062a\u0633\u062a \u067e\u06cc\u0646\u06af\u00bb \u0635\u062d\u062a \u0633\u06a9\u0631\u062a \u0648 \u0645\u0633\u06cc\u0631 \u0631\u0627 \u0628\u0631\u0631\u0633\u06cc \u06a9\u0646\u06cc\u062f.") + '</div>';
    }
  }
  var msg = tgProxyMsg ? '<div style="margin-top:8px;font-size:12px;color:' + (tgProxyMsgErr ? "var(--gc-danger)" : "var(--gc-success)") + ';">' + u(tgProxyMsg) + '</div>' : "";
  var statusRow = (active && explicit)
    ? '<div style="color:var(--gc-text-mid);font-size:12px;margin-top:8px;" dir="ltr">\u21b3 ' + u(active) + '</div>'
    : "";
  // single persistent Test Ping status (one button, one result line)
  var ping = a.tgPing;
  if (ping && Number(ping.seq) > tgPingSeenSeq) { tgPingBusy = false; tgPingSeenSeq = Number(ping.seq); }
  var pdot, ptext, pcolor;
  if (tgPingBusy) { pdot = "\u23f3"; ptext = en ? "Testing\u2026" : "\u062f\u0631 \u062d\u0627\u0644 \u062a\u0633\u062a..."; pcolor = "var(--gc-warning)"; }
  else if (ping && ping.ok) {
    pdot = "\u25cf";
    ptext = (en ? "Connected" : "\u0645\u062a\u0635\u0644") + " \u00b7 <bdi dir=\"ltr\">" + Number(ping.ms || 0) + " ms</bdi> \u00b7 " + u(String(ping.via || "direct"));
    pcolor = "var(--gc-success)";
  } else if (ping) {
    pdot = "\u25cf";
    ptext = (en ? "No connection" : "\u0628\u062f\u0648\u0646 \u0627\u062a\u0635\u0627\u0644") + " \u00b7 " + u(String(ping.error || "error"));
    pcolor = "var(--gc-danger)";
  } else { pdot = "\u25cb"; ptext = en ? "Not tested yet" : "\u0647\u0646\u0648\u0632 \u062a\u0633\u062a \u0646\u0634\u062f\u0647"; pcolor = "var(--gc-text-low)"; }
  var pingStatus = '<span data-mk="onyx-tgp-' + (tgPingBusy ? "b" : (ping ? (ping.ok ? "y" + Number(ping.seq) : "n" + Number(ping.seq)) : "x")) + '" style="font-size:12.5px;color:' + pcolor + ';overflow:hidden;text-overflow:ellipsis;white-space:nowrap;min-width:0;flex:1;text-align:end;" title="' + u(ping && (ping.detail || ping.proxy) ? String(ping.detail || "") + (ping.proxy ? " \u00b7 " + ping.proxy : "") : "") + '"><span style="margin-inline-end:6px;">' + pdot + '</span>' + ptext + '</span>';
  return '<div style="border-top:1px solid var(--gc-hairline);margin-top:14px;padding-top:12px;">'
    + '<div style="font-size:14px;font-weight:700;">' + (en ? "Proxy" : "\u067e\u0631\u0627\u06a9\u0633\u06cc") + '</div>'
    + '<div style="color:var(--gc-text-mid);font-size:12px;line-height:1.8;margin:3px 0 8px;">' + (en
      ? "Route every Telegram connection (bot API, pairing and polling) through a SOCKS5, HTTP or MTProto proxy. \u201cSystem\u201d keeps automatic Windows proxy detection with direct-first fallback."
      : "\u0647\u0645\u0647 \u0627\u0631\u062a\u0628\u0627\u0637\u0627\u062a \u062a\u0644\u06af\u0631\u0627\u0645 (API \u0631\u0628\u0627\u062a\u060c \u06a9\u062f \u0627\u062a\u0635\u0627\u0644 \u0648 \u0631\u06cc\u0633\u067e\u0627\u0633\u06cc) \u0627\u0632 \u067e\u0631\u0627\u06a9\u0633\u06cc SOCKS5\u060c HTTP \u06cc\u0627 MTProto \u0645\u0633\u06cc\u0631 \u0645\u06cc\u200c\u0634\u0648\u062f. \u0631\u0648\u06cc \u00ab\u0633\u06cc\u0633\u062a\u0645\u06cc\u00bb \u062a\u0634\u062e\u06cc\u0635 \u062e\u0648\u062f\u06a9\u0627\u0631 \u067e\u0631\u0627\u06a9\u0633\u06cc \u0648\u06cc\u0646\u062f\u0648\u0632 \u0628\u0627 \u0627\u0631\u062c\u062d\u06cc\u062a \u0627\u062a\u0635\u0627\u0644 \u0645\u0633\u062a\u0642\u06cc\u0645 \u0641\u0639\u0627\u0644 \u0645\u06cc\u200c\u0645\u0627\u0646\u062f.") + '</div>'
    + sel + fields + statusRow
    + '<div style="display:flex;gap:10px;align-items:center;margin-top:12px;flex-wrap:wrap;">'
    + '<button type="button" data-act="tgProxySave" style="' + btn + '">' + (en ? "Save proxy" : "\u0630\u062e\u06cc\u0631\u0647 \u067e\u0631\u0627\u06a9\u0633\u06cc") + '</button>'
    + '<button type="button" data-act="tgPing" style="' + btn + '"' + (tgPingBusy ? ' disabled aria-disabled="true"' : '') + '>' + (en ? "Test Ping" : "\u062a\u0633\u062a \u067e\u06cc\u0646\u06af") + '</button>'
    + pingStatus
    + '</div>' + msg + '</div>';
}
document.addEventListener("input", function(e){
  // Live-capture typing into the proxy draft cache. Background state pushes
  // (ping results, bot status, polling) re-render this card, and the diff
  // renderer restores unfocused inputs from the rendered value attributes -
  // without this, every push would snap blurred fields back to the last
  // saved values. With it, the cache and the DOM always agree.
  var t = e && e.target;
  if (!t || !t.id) { return; }
  var f = tgProxyForm = tgProxyForm || {};
  if (t.id === "onyxTgProxyHost") { f.host = String(t.value || ""); }
  else if (t.id === "onyxTgProxyPort") { f.port = String(t.value || ""); }
  else if (t.id === "onyxTgProxyUser") { f.user = String(t.value || ""); }
  else if (t.id === "onyxTgProxyPass") { f.pass = String(t.value || ""); }
  else if (t.id === "onyxTgProxySecret") { f.secret = String(t.value || ""); }
  else { return; }
});
document.addEventListener("change", function(e){
  var t = e && e.target;
  if (t && t.id === "onyxTgProxyMode") {
    var f = tgProxyVals();
    tgProxyReadDom();
    tgProxyForm.mode = String(t.value || "system");
    tgProxyMsg = "";
    p();
  }
});
n.on("tgProxySave", function(){
  tgProxyReadDom();
  var f = tgProxyVals();
  tgProxyMsgErr = false;
  if (f.mode === "socks5" || f.mode === "http" || f.mode === "mtproto") {
    if (!f.host) { tgProxyMsg = en2("Enter the proxy address first.", "\u0627\u0648\u0644 \u0622\u062f\u0631\u0633 \u067e\u0631\u0627\u06a9\u0633\u06cc \u0631\u0627 \u0648\u0627\u0631\u062f \u06a9\u0646\u06cc\u062f."); tgProxyMsgErr = true; p(); return; }
    var pn = parseInt(f.port, 10);
    if (!(pn > 0 && pn <= 65535)) { tgProxyMsg = en2("Enter a valid port (1-65535).", "\u06cc\u06a9 \u067e\u0648\u0631\u062a \u0645\u0639\u062a\u0628\u0631 (\u06f1\u062a\u0627\u06f6\u06f5\u06f5\u06f3\u06f5) \u0648\u0627\u0631\u062f \u06a9\u0646\u06cc\u062f."); tgProxyMsgErr = true; p(); return; }
    if (f.mode === "mtproto" && !f.secret && !a.tgProxySecretSet) { tgProxyMsg = en2("Paste the proxy Secret (32 hex characters).", "\u0633\u06a9\u0631\u062a \u067e\u0631\u0627\u06a9\u0633\u06cc (\u06f3\u06f2 \u0647\u06af\u0632 \u0641\u0627\u0635\u0644\u0647) \u0631\u0627 \u0648\u0627\u0631\u062f \u06a9\u0646\u06cc\u062f."); tgProxyMsgErr = true; p(); return; }
  }
  tgProxyMsg = en2("Saved - testing the route\u2026", "\u0630\u062e\u06cc\u0631\u0647 \u0634\u062f - \u0628\u0631\u0631\u0633\u06cc \u0645\u0633\u06cc\u0631\u2026");
  p();
  c({ action: "telegramProxy", value: { mode: f.mode, host: f.host, port: parseInt(f.port, 10) || 0, user: f.user, pass: f.pass, secret: f.secret } });
});
function en2(fa, f2){ return n.isEn() ? fa : f2; }
n.on("tgPing", function(){
  tgProxyReadDom();
  tgPingBusy = true;
  tgProxyMsg = "";
  p();
  c({ action: "telegramPing" });
  setTimeout(function(){ if (tgPingBusy) { tgPingBusy = false; p(); } }, 25000);
});

function tgDiscConfirmModal(en){
  if (!tgDiscConfirmOpen) { return ""; }
  var removing = tgDiscMode === "remove";
  var badge = removing ? (en ? "Remove bot" : "\u062d\u0630\u0641 \u0631\u0628\u0627\u062a") : (en ? "Disconnect" : "\u0642\u0637\u0639 \u0627\u062a\u0635\u0627\u0644");
  var message = removing
    ? (en ? "Remove this bot token from ONYX? Remote commands stop working until you configure a bot again." : "\u062a\u0648\u06a9\u0646 \u0627\u06cc\u0646 \u0631\u0628\u0627\u062a \u0627\u0632 ONYX \u062d\u0630\u0641 \u0634\u0648\u062f\u061f \u062f\u0633\u062a\u0648\u0631\u0647\u0627\u06cc \u0627\u0632 \u062f\u0648\u0631 \u062a\u0627 \u062a\u0646\u0638\u06cc\u0645 \u062f\u0648\u0628\u0627\u0631\u0647 \u0631\u0628\u0627\u062a \u0627\u0632 \u06a9\u0627\u0631 \u0645\u06cc\u200c\u0627\u0641\u062a\u0646\u062f.")
    : (en ? "Disconnect this PC from Telegram? Commands stop working until you scan the pairing code again. Your bot token stays saved." : "\u0627\u06cc\u0646 \u0631\u0627\u06cc\u0627\u0646\u0647 \u0627\u0632 \u062a\u0644\u06af\u0631\u0627\u0645 \u062c\u062f\u0627 \u0634\u0648\u062f\u061f \u062f\u0633\u062a\u0648\u0631\u0647\u0627 \u062a\u0627 \u0627\u0633\u06a9\u0646 \u062f\u0648\u0628\u0627\u0631\u0647 \u06a9\u062f \u0627\u062a\u0635\u0627\u0644 \u0627\u0632 \u06a9\u0627\u0631 \u0645\u06cc\u200c\u0627\u0641\u062a\u0646\u062f. \u062a\u0648\u06a9\u0646 \u0631\u0628\u0627\u062a \u0634\u0645\u0627 \u0645\u06cc\u200c\u0645\u0627\u0646\u062f.");
  var yes = removing ? (en ? "Remove" : "\u062d\u0630\u0641") : (en ? "Disconnect" : "\u0642\u0637\u0639 \u0627\u062a\u0635\u0627\u0644");
  var no = en ? "Cancel" : "\u0627\u0646\u0635\u0631\u0627\u0641";
  return '<div class="onyx-tg-modal" data-act="tgDiscConfirmNo">'
    + '<div class="onyx-tg-modal-card onyx-tg-confirm" role="dialog" aria-modal="true" data-act="tgDiscConfirmStop">'
    + '<div class="onyx-tg-confirm-body">'
    + '<div class="onyx-tg-confirm-head"><span class="onyx-tg-confirm-badge"><span class="onyx-tg-confirm-dot"></span>' + badge + '</span></div>'
    + '<div class="onyx-tg-confirm-msg">' + u(message) + '</div>'
    + '<div class="onyx-tg-confirm-actions">'
    + '<button type="button" data-act="tgDiscConfirmYes" class="onyx-tg-confirm-yes">' + yes + '</button>'
    + '<button type="button" data-act="tgDiscConfirmNo" class="onyx-tg-confirm-no">' + no + '</button>'
    + '</div>'
    + '</div></div></div>';
}
function tgConnectModal(en){
  if (!tgConnectOpen) { return ""; }
  var title = en ? "Connect to Telegram" : "\u0627\u062a\u0635\u0627\u0644 \u0628\u0647 \u062a\u0644\u06af\u0631\u0627\u0645";
  var close = en ? "Close" : "\u0628\u0633\u062a\u0646";
  var steps = en
    ? ["Open Telegram and scan this code with your phone.", "Tap Start in the bot chat.", "This PC then shows up as Connected."]
    : ["\u062a\u0644\u06af\u0631\u0627\u0645 \u0631\u0627 \u0628\u0627\u0632 \u06a9\u0646\u06cc\u062f \u0648 \u0627\u06cc\u0646 \u06a9\u062f \u0631\u0627 \u0628\u0627 \u06af\u0648\u0634\u06cc \u0627\u0633\u06a9\u0646 \u06a9\u0646\u06cc\u062f.", "\u062f\u0631 \u0686\u062a \u0631\u0628\u0627\u062a \u062f\u06a9\u0645\u0647 Start \u0631\u0627 \u0628\u0632\u0646\u06cc\u062f.", "\u0627\u06cc\u0646 \u0631\u0627\u06cc\u0627\u0646\u0647 \u0648\u0635\u0644 \u0645\u06cc\u200c\u0634\u0648\u062f."];
  var body;
  if (tgConnectBusy) {
    body = '<div class="onyx-tg-modal-note">' + (en ? "Preparing a fresh pairing code\u2026" : "\u062f\u0631 \u062d\u0627\u0644 \u0633\u0627\u062e\u062a \u06a9\u062f \u0627\u062a\u0635\u0627\u0644 \u062a\u0627\u0632\u0647\u2026") + '</div>';
  } else if (tgConnectErr) {
    body = '<div class="onyx-tg-modal-err">' + u(tgConnectErr) + '</div>'
      + '<button type="button" class="onyx-tg-modal-retry" data-act="tgConnect">' + (en ? "Try again" : "\u062a\u0644\u0627\u0634 \u062f\u0648\u0628\u0627\u0631\u0647") + '</button>';
  } else {
    var handle = String(tgConnectBot || a.tgBotHandle || "").replace(/^@/, "");
    var copyHint = en ? "Copy" : "\u06a9\u067e\u06cc";
    body = '<button type="button" class="onyx-tg-modal-qrbtn" data-act="tgCopyQr" aria-label="' + u(copyHint) + '" title="' + u(copyHint) + '">'
      + '<img class="onyx-tg-modal-qr" src="' + u(tgConnectQr) + '" alt="' + u(en ? "Pairing QR code" : "\u06a9\u062f QR \u0627\u062a\u0635\u0627\u0644") + '"/>'
      + '<span class="onyx-tg-modal-qrcopy">' + u(copyHint) + '</span></button>'
      + (handle ? '<div class="onyx-tg-modal-bot" dir="ltr">@' + u(handle) + '</div>' : "");
  }
  var list = steps.map(function(s){ return '<li>' + u(s) + '</li>'; }).join("");
  return '<div class="onyx-tg-modal" data-act="tgConnectClose">'
    + '<div class="onyx-tg-modal-card" data-act="tgConnectStop">'
    + '<div class="onyx-tg-modal-head"><span>' + title + '</span>'
    + '<button type="button" class="onyx-tg-modal-x" data-act="tgConnectClose" aria-label="' + u(close) + '" title="' + u(close) + '">&#10005;</button></div>'
    + '<div class="onyx-tg-modal-body">' + body + '<ol class="onyx-tg-modal-steps' + (en ? ' onyx-tg-modal-steps-en' : '') + '">' + list + '</ol></div>'
    + '<div class="onyx-tg-modal-foot"><button type="button" data-act="tgConnectClose">' + close + '</button></div>'
    + '</div></div>';
}

n.on("tgOwn", function(){ if (String(a.tgBoundChat || "") && !tgHasBot()) { return; } tgOwnOpen = true; tgCfgFetch(); p(); });
n.on("tgOwnClose", function(){ if (tgHasBot()) { tgOwnOpen = false; } p(); });
n.on("tgConnect", function(){ tgConnectStart(); });
n.on("tgConnectClose", function(){
  tgConnectSeq++;
  tgConnectOpen = false; tgConnectQr = ""; tgConnectLink = ""; tgConnectErr = ""; tgConnectBusy = false; p();
});
n.on("tgCopyQr", function(){
  if (!tgConnectLink) { return; }
  if (navigator.clipboard && navigator.clipboard.writeText) {
    navigator.clipboard.writeText(tgConnectLink).catch(function(){ tgLegacyCopy(tgConnectLink); });
  } else {
    tgLegacyCopy(tgConnectLink);
  }
});
function tgLegacyCopy(text){
  try {
    var ta = document.createElement("textarea");
    ta.value = text; ta.style.position = "fixed"; ta.style.opacity = "0";
    document.body.appendChild(ta); ta.select();
    var ok = document.execCommand("copy");
    ta.remove();
    return ok;
  } catch { return false; }
}
document.addEventListener("keydown", function(e){
  if ((tgConnectOpen || tgDiscConfirmOpen) && (e.key === "Escape" || e.key === "Esc")) {
    if (tgDiscConfirmOpen) { tgDiscConfirmOpen = false; p(); return; }
    tgConnectSeq++;
    tgConnectOpen = false; tgConnectQr = ""; tgConnectLink = ""; tgConnectErr = ""; tgConnectBusy = false; p();
  }
});
function tgConnectStart(){
  if (tgConnectBusy) { return; }
  tgConnectOpen = true; tgConnectQr = ""; tgConnectLink = ""; tgConnectErr = ""; tgConnectBusy = true; tgConnectBot = ""; p();
  var seq = ++tgConnectSeq;
  var msgFor = function(err){
    if (err === "still_paired" || err === "stale") {
      return n.isEn()
        ? "The previous connection has not finished disconnecting yet. Try again in a moment."
        : "\u062d\u0627\u0644\u0627 \u0627\u062a\u0635\u0627\u0644 \u0642\u0628\u0644\u06cc \u0647\u0646\u0648\u0632 \u0642\u0637\u0639 \u0646\u0634\u062f\u0647\u200c\u0627\u0646\u062f. \u0644\u062d\u0638\u0647\u200c\u0627\u06cc \u062f\u06cc\u06af\u0631 \u062f\u0648\u0628\u0627\u0631\u0647 \u062a\u0644\u0627\u0634 \u06a9\u0646\u06cc\u062f.";
    }
    if (err === "token_missing") {
      return n.isEn()
        ? "No bot token is configured yet. Save your bot token first."
        : "\u0647\u0646\u0648\u0632 \u062a\u0648\u06a9\u0646 \u0631\u0628\u0627\u062a\u06cc \u062a\u0646\u0638\u06cc\u0645 \u0646\u0634\u062f\u0647 \u0627\u0633\u062a. \u0627\u0648\u0644 \u062a\u0648\u06a9\u0646 \u0631\u0628\u0627\u062a \u0631\u0627 \u0630\u062e\u06cc\u0631\u0647 \u06a9\u0646\u06cc\u062f.";
    }
    if (err === "app_offline") {
      return n.isEn()
        ? "ONYX is not ready to pair yet. Open ONYX and try again in a moment."
        : "\u0648\u0646\u0641\u0642 ONYX \u0647\u0646\u0648\u0632 \u0622\u0645\u0627\u062f\u0647 \u0627\u062a\u0635\u0627\u0644 \u0646\u06cc\u0633\u062a. \u0628\u0631\u0646\u0627\u0645\u0647 ONYX \u0631\u0627 \u0628\u0627\u0632 \u06a9\u0646\u06cc\u062f \u0648 \u0644\u062d\u0638\u0647\u200c\u0627\u06cc \u062f\u06cc\u06af\u0631 \u062f\u0648\u0628\u0627\u0631\u0647 \u062a\u0644\u0627\u0634 \u06a9\u0646\u06cc\u062f.";
    }
    return n.isEn()
      ? "Could not reach the ONYX service. Make sure it is running, then try again."
      : "\u062f\u0633\u062a\u0631\u0633\u06cc \u0628\u0647 \u0633\u0631\u0648\u06cc\u0633 ONYX \u0645\u0645\u06a9\u0646 \u0646\u0634\u062f. \u0645\u0637\u0645\u0626\u0646 \u0634\u0648\u06cc\u062f \u0633\u0631\u0648\u06cc\u0633 \u062f\u0631 \u062d\u0627\u0644 \u0627\u062c\u0631\u0627\u0633\u062a \u0648 \u062f\u0648\u0628\u0627\u0631\u0647 \u062a\u0644\u0627\u0634 \u06a9\u0646\u06cc\u062f.";
  };
  var fail = function(err){
    if (seq !== tgConnectSeq) { return; }
    tgConnectBusy = false; tgConnectQr = ""; tgConnectLink = ""; tgConnectBot = ""; tgConnectErr = msgFor(err); p();
  };
  var base = String(a.tgBackend || "http://127.0.0.1:8787").replace(/\/+$/, "");
  if (typeof fetch !== "function") { fail("net"); return; }
  var start = function(){
    if (seq !== tgConnectSeq) { return; }
    fetch(base + "/api/pairing", { method: "POST", mode: "cors", credentials: "omit", cache: "no-store" })
      .then(function(r){ return r.json().catch(function(){ return {}; }); })
      .then(function(j){
        if (seq !== tgConnectSeq) { return; }
        if (j && j.ok && j.qr && j.startCode) {
          tgConnectBusy = false; tgConnectQr = String(j.qr); tgConnectLink = j.link ? String(j.link) : ("https://t.me/" + String(j.bot || "") + "?start=" + String(j.startCode || "")); tgConnectBot = String(j.bot || ""); tgConnectErr = ""; p();
        } else {
          fail(j && j.error ? j.error : "net");
        }
      })
      .catch(function(){ fail("net"); });
  };
  if (tgDiscDone) {
    var started = false;
    var go = function(){ if (started) { return; } started = true; start(); };
    tgDiscDone.then(go, go);
    setTimeout(go, 12000);
  } else {
    start();
  }
}
n.on("tgSave", function(){
  var el = document.getElementById("onyxTgToken");
  var token = el ? String(el.value || "").trim() : "";
  if (!token) {
    tgOwnErr = n.isEn() ? "Enter your bot token first." : "\u0627\u0628\u062a\u062f\u0627 \u062a\u0648\u06a9\u0646 \u0631\u0628\u0627\u062a \u0631\u0627 \u0648\u0627\u0631\u062f \u06a9\u0646\u06cc\u062f.";
    p(); return;
  }
  tgOwnErr = ""; p();
  c({ action: "telegramConfig", value: { botToken: "", chatId: "" } });
  fetch(tgBase() + "/api/bot/config", {
    method: "POST", mode: "cors", credentials: "omit", cache: "no-store",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ token: token, pair: true })
  }).then(function(r){
    return r.json().catch(function(){ return {}; }).then(function(j){ return { r: r, j: j }; });
  }).then(function(o){
    if (o.r && o.r.ok && o.j && o.j.ok) {
      if (el) { el.value = ""; }
      tgCfg = { mode: "custom", bot: String(o.j.bot || "") };
      tgOwnOpen = false;
      p();
      tgCfgFetch();
      if (o.j.qr && o.j.startCode) {
        // Merged fast path: relay returned token validation AND a fresh pairing
        // QR in one response, so render it immediately instead of paying a
        // second /api/pairing round trip after "Save & Connect".
        tgConnectOpen = true;
        tgConnectSeq++;
        tgConnectBusy = false;
        tgConnectQr = String(o.j.qr);
        tgConnectLink = o.j.link ? String(o.j.link) : ("https://t.me/" + String(o.j.bot || "") + "?start=" + String(o.j.startCode || ""));
        tgConnectBot = String(o.j.bot || "");
        tgConnectErr = "";
        p();
      } else {
        tgConnectStart();
      }
      return;
    }
    tgOwnErr = tgOwnFailMsg(o.j && o.j.error);
    p();
  }).catch(function(){
    tgOwnErr = tgOwnFailMsg("net");
    tgCfgFail();
    p();
  });
});
n.on("tgPasteToken", function(){
  var el = document.getElementById("onyxTgToken");
  if (!el) { return; }
  if (!navigator.clipboard || !navigator.clipboard.readText) {
    tgOwnErr = n.isEn() ? "Clipboard paste is not available." : "\u0686\u0633\u0628\u0627\u0646\u062f\u0646 \u0627\u0632 \u06a9\u0644\u06cc\u067e\u200c\u0628\u0648\u0631\u062f \u062f\u0631 \u062f\u0633\u062a\u0631\u0633 \u0646\u06cc\u0633\u062a.";
    p(); return;
  }
  navigator.clipboard.readText().then(function(text){
    el.value = String(text || "").trim();
    el.dispatchEvent(new Event("input", { bubbles: true }));
    el.focus();
  }, function(){
    tgOwnErr = n.isEn() ? "Couldn't read the clipboard." : "\u062e\u0648\u0627\u0646\u062f\u0646 \u06a9\u0644\u06cc\u067e\u200c\u0628\u0648\u0631\u062f \u0645\u0645\u06a9\u0646 \u0646\u0634\u062f.";
    p();
  });
});
n.on("tgDisconnect", function(){ tgDiscMode = "unbind"; tgDiscConfirmOpen = true; p(); });
n.on("tgUnpair", function(){ tgDiscMode = "unbind"; tgDiscConfirmOpen = true; p(); });
n.on("tgRemoveBot", function(){ tgDiscMode = "remove"; tgDiscConfirmOpen = true; p(); });
n.on("tgDiscConfirmYes", function(){ tgDiscConfirmOpen = false; p(); tgDiscConfirmRun(); });
n.on("tgDiscConfirmNo", function(){ tgDiscConfirmOpen = false; p(); });
function tgDiscConfirmRun(){
  if (tgDiscMode === "remove") { tgRemoveBotRun(); return; }
  tgDisconnectRun();
}
function tgRemoveBotRun(){
  var wasBound = String(a.tgBoundChat || "");
  tgOwnOpen = true;
  tgOwnErr = "";
  c({ action: "telegramDisconnect" });
  c({ action: "telegramConfig", value: { botToken: "", chatId: "" } });
  tgCfg = { mode: "none", bot: "" };
  p();
  if (typeof fetch !== "function") { return; }
  var clear = function(){
    fetch(tgBase() + "/api/bot/config", {
      method: "POST", mode: "cors", credentials: "omit", cache: "no-store",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ token: "" })
    }).then(function(){ tgCfgFetch(); p(); })
      .catch(function(){ tgOwnErr = tgOwnFailMsg("net"); tgCfgFetch(); p(); });
  };
  if (wasBound) {
    fetch(tgBase() + "/api/unbind", {
      method: "POST", mode: "cors", credentials: "omit", cache: "no-store",
      headers: { "Content-Type": "application/x-www-form-urlencoded" },
      body: "chat=" + encodeURIComponent(wasBound)
    }).then(clear, clear);
  } else {
    clear();
  }
}
function tgDisconnectRun(){
  var chat = String(a.tgBoundChat || "");
  if (!chat) { return; }
  tgBackendErr = false;
    var base = String(a.tgBackend || "http://127.0.0.1:8787").replace(/\/+$/, "");
  var url = base + "/api/unbind";
  var formFallback = function(){
    if (document.getElementById("onyxTgDiscForm")) { return; }
    var fr = document.getElementById("onyxTgDiscFrame");
    if (!fr) {
      fr = document.createElement("iframe");
      fr.id = "onyxTgDiscFrame"; fr.name = "onyxTgDiscFrame";
      fr.style.display = "none";
      document.body.appendChild(fr);
    }
    fr.onload = tgDiscSettle;
    var f = document.createElement("form");
    f.id = "onyxTgDiscForm"; f.method = "POST"; f.action = url; f.target = "onyxTgDiscFrame";
    f.style.display = "none";
    var i = document.createElement("input");
    i.type = "hidden"; i.name = "chat"; i.value = chat;
    f.appendChild(i);
    document.body.appendChild(f);
    f.submit();
  };
  var giveUp = function(){
    if (!tgDiscPending) { return; }
    tgDiscPending = false;
    tgDiscSettle();
    tgBackendErr = true;
    p();
    var err = n.isEn()
      ? "Could not disconnect. Check that the ONYX service is running, then try again."
      : "\u0642\u0637\u0639 \u0627\u062a\u0635\u0627\u0644 \u0645\u0645\u06a9\u0646 \u0646\u0634\u062f. \u0628\u0647 \u0627\u062c\u0631\u0627 \u0633\u0631\u0648\u06cc\u0633 ONYX \u0631\u0627 \u0628\u0631\u0631\u0633\u06cc \u06a9\u0646\u06cc\u062f \u0648 \u062f\u0648\u0628\u0627\u0631\u0647 \u062a\u0644\u0627\u0634 \u06a9\u0646\u06cc\u062f.";
    if (typeof window.alert === "function") { window.alert(err); }
  };

  tgDiscPending = true;
  tgDiscArm();
  p();
  setTimeout(giveUp, 12000);

  if (typeof fetch !== "function") { formFallback(); return; }
  fetch(url, {
    method: "POST",
    mode: "cors",
    credentials: "omit",
    cache: "no-store",
    headers: { "Content-Type": "application/x-www-form-urlencoded" },
    body: "chat=" + encodeURIComponent(chat)
  }).then(function(r){
    if (!r.ok) { throw new Error("HTTP " + r.status); }
    return r.json().catch(function(){ return {}; });
  }).then(function(){
    tgDiscSettle();
  }).catch(function(){
    formFallback();
  });
}
tgCfgFetch();
})();
