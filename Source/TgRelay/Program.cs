using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Web;
using ONYX.App.Services;
using QRCoder;

// ONYX Telegram Relay — local loopback backend for the app's "official bot"
// Telegram pairing, implementing the /api contract the ONYX client expects
// (register / bot / pairing / updates / rpc / document / unbind) and bridging
// it to the Telegram Bot API with the bot token from tg-relay.json.

internal static class Program
{
    private static readonly object Lk = new();
    private static readonly object StateIoLk = new();
    private static readonly Dictionary<string, Installation> Installs = new(StringComparer.Ordinal);
    private static readonly List<string> StartOrder = new();
    private static string _dataDir = "";
    private static string _logPath = "";
    private static Config _cfg = new();
    private static long _tgOffset;
    private static string _botUsername = "";
    private static DateTime _lastGetMeUtc = DateTime.MinValue;
    private static int _getMeFailed;
    private static long _updateSeq = 1;
    private static int _port = 8787;
    private static string _botTokenOverride = "";

    // The active bridge token: a user-supplied custom bot wins over the
    // shipped official bot token (spec 5: official/custom bot modes).
    private static string EffToken => _botTokenOverride.Length > 0 ? _botTokenOverride : _cfg.Token;

    private sealed class Config
    {
        public string Token { get; set; } = "";
        public string ApiBase { get; set; } = "https://api.telegram.org";
        public int Port { get; set; } = 8787;
        public string DataDir { get; set; } = "";
        // Telegram proxy fallback when the app has not pushed a live config:
        // ProxyMode = system|none|socks5|http|mtproto
        public string ProxyMode { get; set; } = "system";
        public string ProxyHost { get; set; } = "";
        public int ProxyPort { get; set; }
        public string ProxyUser { get; set; } = "";
        public string ProxyPass { get; set; } = "";
        public string ProxySecret { get; set; } = "";
    }

    private sealed class Installation
    {
        public string Id { get; set; } = "";
        public string Secret { get; set; } = "";
        public string StartCode { get; set; } = "";
        public string ChatId { get; set; } = "";
        public long SeenOffset;
        public List<JsonNode> Queue = new();
    }

    private static async Task<int> Main(string[] args)
    {
        Console.Title = "ONYX Telegram Relay";
        _dataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "ONYX");
        Directory.CreateDirectory(_dataDir);
        _logPath = Path.Combine(_dataDir, "tg-relay.log");
        string cfgPath = args.Length > 0 ? args[0] : Path.Combine(_dataDir, "tg-relay.json");
        LoadConfig(cfgPath);
        if (_cfg.DataDir.Length > 0)
        {
            _dataDir = _cfg.DataDir;
            Directory.CreateDirectory(_dataDir);
            _logPath = Path.Combine(_dataDir, "tg-relay.log");
        }
        LoadState();
        _port = _cfg.Port > 0 ? _cfg.Port : 8787;
        // Telegram-only Windows system-proxy failover (read-only detection; direct first,
        // then the HTTP/HTTPS or SOCKS5 proxy from Windows Settings when direct keeps failing).
        Onyx.Net.TelegramProxyTransport.Log = static (string msg) => Log("net: " + msg);
        ApplyProxyFromState();

        var listener = new HttpListener();
        listener.Prefixes.Add($"http://127.0.0.1:{_port}/");
        try
        {
            listener.Start();
        }
        catch (Exception ex)
        {
            Log("listener start failed: " + ex.Message);
            Console.WriteLine("Relay could not bind 127.0.0.1:" + _port + " — is another relay instance running?");
            Thread.Sleep(4000);
            return 1;
        }
        Log($"relay listening on 127.0.0.1:{_port} (api={_cfg.ApiBase}, token={(_cfg.Token.Length > 0 ? "set" : "MISSING")})");
        _ = Task.Run(PollTelegramAsync);
        _ = Task.Run(AppLivenessWatchdog);
        while (listener.IsListening)
        {
            HttpListenerContext ctx;
            try { ctx = await listener.GetContextAsync(); }
            catch { break; }
            _ = Task.Run(() => HandleAsync(ctx));
        }
        return 0;
    }

    // The relay is an app-owned background process and must not outlive ONYX.
    // Covers every app exit path (tray quit, Task Manager end task, crash): once
    // no ONYX.exe is left, the relay shuts itself down. Starting the app again
    // brings it back (the app auto-starts this relay when the port is silent).
    private static void AppLivenessWatchdog()
    {
        var startedUtc = DateTime.UtcNow;
        int misses = 0;
        while (true)
        {
            Thread.Sleep(15000);
            bool appRunning = false;
            try
            {
                var procs = Process.GetProcessesByName("ONYX");
                appRunning = procs.Length > 0;
                foreach (var p in procs) p.Dispose();
            }
            catch { appRunning = true; } // on doubt, stay alive
            if (appRunning) { misses = 0; continue; }
            if ((DateTime.UtcNow - startedUtc).TotalSeconds < 30) continue;
            misses++;
            if (misses >= 3)
            {
                Log("relay: no ONYX app running, shutting down");
                Environment.Exit(0);
            }
        }
    }

    // ---------------- config & state ----------------

    private static void LoadConfig(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                _cfg = JsonSerializer.Deserialize<Config>(File.ReadAllText(path)) ?? new Config();
            }
            else
            {
                _cfg = new Config();
                File.WriteAllText(path, JsonSerializer.Serialize(_cfg, new JsonSerializerOptions { WriteIndented = true }));
                Log("wrote template config: " + path + " (put your @BotFather token into \"Token\")");
            }
        }
        catch (Exception ex) { Log("config load: " + ex.Message); }
    }

    private static string StatePath => Path.Combine(_dataDir, "tg-relay-state.json");

    private static void LoadState()
    {
        try
        {
            if (!File.Exists(StatePath)) return;
            using var doc = JsonDocument.Parse(File.ReadAllText(StatePath));
            var root = doc.RootElement;
            if (root.TryGetProperty("offset", out var o) && o.TryGetInt64(out var ov)) _tgOffset = ov;
            if (root.TryGetProperty("botToken", out var bt)) _botTokenOverride = bt.GetString() ?? "";
            if (root.TryGetProperty("proxy", out var px) && px.ValueKind == JsonValueKind.Object)
                _proxyFromState = new TgProxyConfig
                {
                    Mode = px.TryGetProperty("mode", out var pm) ? pm.GetString() ?? "system" : "system",
                    Host = px.TryGetProperty("host", out var ph) ? ph.GetString() ?? "" : "",
                    Port = px.TryGetProperty("port", out var pp) && pp.TryGetInt32(out var ppi) ? ppi : 0,
                    User = px.TryGetProperty("user", out var pu) ? pu.GetString() ?? "" : "",
                    Pass = px.TryGetProperty("pass", out var pw) ? pw.GetString() ?? "" : "",
                    Secret = px.TryGetProperty("secret", out var ps) ? ps.GetString() ?? "" : ""
                };
            if (root.TryGetProperty("installs", out var arr))
                foreach (var el in arr.EnumerateArray())
                {
                    var inst = new Installation
                    {
                        Id = el.GetProperty("id").GetString() ?? "",
                        Secret = el.GetProperty("secret").GetString() ?? "",
                        StartCode = el.TryGetProperty("startCode", out var sc) ? sc.GetString() ?? "" : "",
                        ChatId = el.TryGetProperty("chatId", out var ci) ? ci.GetString() ?? "" : "",
                    };
                    if (inst.Id.Length == 0) continue;
                    Installs[inst.Id] = inst;
                    StartOrder.Add(inst.Id);
                }
        }
        catch (Exception ex) { Log("state load: " + ex.Message); }
    }

    private static void SaveState()
    {
        try
        {
            var arr = new JsonArray();
            lock (Lk)
            {
                foreach (string id in StartOrder)
                {
                    if (!Installs.TryGetValue(id, out var i)) continue;
                    arr.Add((JsonNode)new JsonObject
                    {
                        ["id"] = i.Id, ["secret"] = i.Secret, ["startCode"] = i.StartCode, ["chatId"] = i.ChatId,
                    });
                }
            }
            var root = new JsonObject { ["offset"] = _tgOffset, ["installs"] = arr, ["botToken"] = _botTokenOverride };
            if (_proxyFromState != null)
                root["proxy"] = new JsonObject
                {
                    ["mode"] = _proxyFromState.Mode, ["host"] = _proxyFromState.Host,
                    ["port"] = _proxyFromState.Port, ["user"] = _proxyFromState.User,
                    ["pass"] = _proxyFromState.Pass, ["secret"] = _proxyFromState.Secret
                };
            string json = root.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
            lock (StateIoLk) // concurrent requests (e.g. unbind json+form) used to hit
            {                // "file in use" IOExceptions writing the same path
                for (int attempt = 0; ; attempt++)
                {
                    try { File.WriteAllText(StatePath, json); break; }
                    catch (IOException) when (attempt < 2) { Thread.Sleep(60 * (attempt + 1)); }
                }
            }
        }
        catch (Exception ex) { Log("state save: " + ex.Message); }
    }

    private static void Log(string msg)
    {
        string line = $"{DateTimeOffset.Now:yyyy-MM-dd HH:mm:sszzz} {msg}";
        Console.WriteLine(line);
        try { File.AppendAllText(_logPath, line + Environment.NewLine); } catch { }
    }

    private static string Hex(int bytes)
    {
        var buf = new byte[bytes];
        System.Security.Cryptography.RandomNumberGenerator.Fill(buf);
        return Convert.ToHexString(buf).ToLowerInvariant();
    }

    // ---------------- Telegram bridge ----------------

    // All api.telegram.org traffic goes through this client: for "system" mode it
    // prefers a direct connection and automatically falls back to the Windows
    // system proxy (HTTP/HTTPS or SOCKS5) when direct keeps failing; an explicit
    // SOCKS5 / HTTP / MTProto config rebuilds it through that route instead.
    private static HttpClient Tg = TgProxy.CreateClient(null, TimeSpan.FromSeconds(60));
    private static TgProxyConfig _proxy = TgProxyConfig.SystemDefault();
    private static TgProxyConfig? _proxyFromState;

    private static void ApplyProxyFromState()
    {
        TgProxyConfig cfg = _proxyFromState ?? new TgProxyConfig
        {
            Mode = string.IsNullOrWhiteSpace(_cfg.ProxyMode) ? "system" : _cfg.ProxyMode,
            Host = _cfg.ProxyHost ?? "",
            Port = _cfg.ProxyPort,
            User = _cfg.ProxyUser ?? "",
            Pass = _cfg.ProxyPass ?? "",
            Secret = _cfg.ProxySecret ?? ""
        };
        if (cfg.IsExplicit && cfg.Validate() != null)
        {
            Log("proxy config rejected (" + cfg.Validate() + "); falling back to system detection");
            cfg = TgProxyConfig.SystemDefault();
        }
        _proxy = cfg;
        Tg = TgProxy.CreateClient(cfg, TimeSpan.FromSeconds(60));
        Log("telegram route: " + cfg.Describe());
    }

    // Applies a pushed proxy config, persists it in the state file and reconnects.
    private static string ApplyProxy(JsonNode? body)
    {
        var cfg = new TgProxyConfig
        {
            Mode = body?["mode"]?.GetValue<string>() ?? "system",
            Host = (body?["host"]?.GetValue<string>() ?? "").Trim(),
            User = (body?["user"]?.GetValue<string>() ?? "").Trim(),
            Pass = body?["pass"]?.GetValue<string>() ?? "",
            Secret = (body?["secret"]?.GetValue<string>() ?? "").Trim()
        };
        string portRaw = null;
        try { portRaw = body?["port"]?.GetValue<string>(); } catch { try { portRaw = body?["port"]?.GetValue<int>().ToString(); } catch { } }
        int.TryParse(portRaw ?? "", out var port);
        cfg.Port = port;
        if (cfg.Mode != "system" && cfg.Mode != "none" && cfg.Mode != "socks5" && cfg.Mode != "http" && cfg.Mode != "mtproto")
        {
            return "bad_mode";
        }
        string problem = cfg.IsExplicit ? cfg.Validate() : null;
        if (problem != null)
        {
            return "bad_config: " + problem;
        }
        _proxy = cfg;
        _proxyFromState = cfg.Clone();
        Tg = TgProxy.CreateClient(cfg, TimeSpan.FromSeconds(60));
        SaveState();
        Log("proxy updated by app: " + cfg.Describe());
        return null;
    }

    // Real connectivity probe: any HTTP answer from api.telegram.org counts.
    private static async Task ApiPing(HttpListenerResponse res)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        string probe = _cfg.ApiBase.TrimEnd('/') + "/bot" + TgProxy.TokenProbe(EffToken) + "/getMe";
        try
        {
            using var resp = await Tg.GetAsync(probe);
            sw.Stop();
            string bodyTxt = "";
            try { bodyTxt = await resp.Content.ReadAsStringAsync(); } catch { }
            string detail = "telegram answered HTTP " + (int)resp.StatusCode;
            try
            {
                var nj = JsonNode.Parse(bodyTxt);
                bool ok = nj?["ok"]?.GetValue<bool>() == true;
                string desc = nj?["description"]?.GetValue<string>() ?? "";
                detail = ok ? "getMe ok · bot live" : (detail + " · " + desc);
            }
            catch { }
            await WriteJson(res, 200, new JsonObject
            {
                ["ok"] = true,
                ["latencyMs"] = sw.ElapsedMilliseconds,
                ["detail"] = detail,
                ["proxy"] = _proxy.Describe()
            });
        }
        catch (Exception ex)
        {
            sw.Stop();
            await WriteJson(res, 200, new JsonObject
            {
                ["ok"] = false,
                ["latencyMs"] = sw.ElapsedMilliseconds,
                ["error"] = TgProxy.ClassifyPingError(ex),
                ["proxy"] = _proxy.Describe()
            });
        }
    }

    private static Task<JsonNode?> TgCallAsync(string method, FormUrlEncodedContent content)
        => TgCallWithAsync(EffToken, method, content);

    private static async Task<JsonNode?> TgCallWithAsync(string token, string method, FormUrlEncodedContent content)
    {
        if (token.Length == 0) return null;
        try
        {
            using var resp = await Tg.PostAsync($"{_cfg.ApiBase.TrimEnd('/')}/bot{token}/{method}", content);
            string body = await resp.Content.ReadAsStringAsync();
            return JsonNode.Parse(body);
        }
        catch (Exception ex)
        {
            Log($"tg {method}: {ex.GetType().Name} {ex.Message}");
            return null;
        }
    }

    private static async Task EnsureBotNameAsync()
    {
        if (EffToken.Length == 0) { _botUsername = ""; return; }
        if (DateTime.UtcNow - _lastGetMeUtc < TimeSpan.FromMinutes(1)) return;
        _lastGetMeUtc = DateTime.UtcNow;
        var r = await TgCallAsync("getMe", new FormUrlEncodedContent(new Dictionary<string, string>()));
        if (r?["ok"]?.GetValue<bool>() == true)
        {
            _botUsername = r["result"]?["username"]?.GetValue<string>() ?? "";
            _getMeFailed = 0;
        }
        else
        {
            _getMeFailed++;
            _botUsername = "";
        }
    }

    private static readonly Dictionary<string, DateTime> _lastNudgeUtc = new();
    private static Installation? LatestInstall()
    {
        lock (Lk)
        {
            for (int i = StartOrder.Count - 1; i >= 0; i--)
                if (Installs.TryGetValue(StartOrder[i], out var inst)) return inst;
        }
        return null;
    }

    private static DateTime? _lastConflictLog;
    private static async Task PollTelegramAsync()
    {
        while (true)
        {
            try
            {
                if (EffToken.Length == 0) { await Task.Delay(15000); continue; }
                await EnsureBotNameAsync();
                var form = new Dictionary<string, string> { ["timeout"] = "25" };
                if (_tgOffset > 0) form["offset"] = (_tgOffset + 1).ToString();
                var r = await TgCallAsync("getUpdates", new FormUrlEncodedContent(form));
                if (r == null) { await Task.Delay(5000); continue; }
                if (r["ok"]?.GetValue<bool>() != true)
                {
                    string desc = r["description"]?.GetValue<string>() ?? "?";
                    if (desc.Contains("webhook", StringComparison.OrdinalIgnoreCase))
                    {
                        // A webhook holds the update queue: delete it once, then keep polling.
                        Log("getUpdates: webhook active, deleting and retrying");
                        await TgCallAsync("deleteWebhook", new FormUrlEncodedContent(new Dictionary<string, string> { ["drop_pending_connections"] = "false" }));
                        await Task.Delay(2000);
                        continue;
                    }
                    if (desc.Contains("conflict", StringComparison.OrdinalIgnoreCase))
                    {
                        // Another poller (a second relay/app instance) owns the queue.
                        // Back off gently; never reset the offset or spam deleteWebhook.
                        if (_lastConflictLog == null || DateTime.UtcNow - _lastConflictLog.Value > TimeSpan.FromSeconds(60))
                        {
                            _lastConflictLog = DateTime.UtcNow;
                            Log("getUpdates: conflict (another poller is active) — backing off 30s");
                        }
                        await Task.Delay(30000);
                        continue;
                    }
                    Log("getUpdates not ok: " + desc);
                    await Task.Delay(5000);
                    continue;
                }
                var arr = r["result"]?.AsArray();
                if (arr == null) continue;
                foreach (var up in arr)
                {
                    long uid = up?["update_id"]?.GetValue<long>() ?? 0;
                    if (uid > _tgOffset) _tgOffset = uid;
                    RouteUpdate(up!);
                }
                if (arr.Count > 0) SaveState();
            }
            catch (Exception ex) { Log("poll loop: " + ex.Message); await Task.Delay(5000); }
        }
    }

    private static string IdOf(JsonNode node)
    {
        if (node == null) return null;
        try
        {
            if (node is JsonValue v)
            {
                if (v.TryGetValue(out string s)) return s;
                if (v.TryGetValue(out long l)) return l.ToString(System.Globalization.CultureInfo.InvariantCulture);
                if (v.TryGetValue(out double d)) return ((long)d).ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
        }
        catch { }
        return null;
    }

    private static void RouteUpdate(JsonNode up)
    {
        var msg = up?["message"] ?? up?["callback_query"]?["message"];
        string chatId = IdOf(msg?["chat"]?["id"]);
        if (string.IsNullOrEmpty(chatId)) { chatId = IdOf(up?["my_chat_member"]?["chat"]?["id"]); }
        string text = (msg?["text"] ?? up?["callback_query"]?["data"])?.GetValue<string>() ?? "";
        if (string.IsNullOrEmpty(chatId)) return;

        // /start <paircode> → bind the matching installation, swallow the update.
        if (text.StartsWith("/start", StringComparison.OrdinalIgnoreCase))
        {
            string arg = text.Length > 7 ? text.Substring(7).Trim() : "";
            bool paired = false;
            lock (Lk)
            {
                foreach (var inst in Installs.Values)
                {
                    if (arg.Length > 0 && string.Equals(inst.StartCode, arg, StringComparison.Ordinal))
                    {
                        inst.ChatId = chatId!;
                        // one-time QR: the start code is consumed by the first successful
                        // connection and can never bind a second chat/device. A fresh code
                        // is issued only through POST /api/pairing (new QR in settings).
                        inst.StartCode = "";
                        paired = true;
                        Monitor.PulseAll(Lk); // wake long-poll waiters instantly (was 200 ms polling)
                        break;
                    }
                }
            }
            if (paired)
            {
                Log("telegram: chat " + chatId + " paired (start code consumed)");
                SaveState();
                _ = SendTemporaryAsync(chatId!, "Connection established", 5);
                return; // consumed by the relay
            }
        }

        // forward to the installation bound to this chat
        lock (Lk)
        {
            foreach (var inst in Installs.Values)
            {
                if (string.Equals(inst.ChatId, chatId, StringComparison.Ordinal))
                {
                    inst.Queue.Add(up!.DeepClone());
                    while (inst.Queue.Count > 200) inst.Queue.RemoveAt(0);
                    Monitor.PulseAll(Lk);
                    return;
                }
            }
        }
        // unbound chat that messes with the bot: nudge it (max one nudge per chat per 5 min
        // so a burst of old updates can never turn into a reply storm).
        if (text.Length > 0 && !text.StartsWith("/"))
        {
            bool send = false;
            lock (Lk)
            {
                if (!_lastNudgeUtc.TryGetValue(chatId!, out var last) || DateTime.UtcNow - last > TimeSpan.FromMinutes(5))
                {
                    _lastNudgeUtc[chatId!] = DateTime.UtcNow;
                    send = true;
                }
            }
            if (send) _ = SendTextAsync(chatId!, "ONYX relay: این گفتگو به رایانه‌ای متصل نیست. کد QR را در تنظیمات ONYX اسکن کنید.");
        }
    }

    private static Task SendTextAsync(string chatId, string text)
    {
        var form = new Dictionary<string, string> { ["chat_id"] = chatId, ["text"] = text };
        return TgCallAsync("sendMessage", new FormUrlEncodedContent(form));
    }

    // Sends a chat message that deletes itself after the given number of seconds.
    private static async Task SendTemporaryAsync(string chatId, string text, int seconds)
    {
        var form = new Dictionary<string, string> { ["chat_id"] = chatId, ["text"] = text };
        var r = await TgCallAsync("sendMessage", new FormUrlEncodedContent(form));
        JsonNode? midNode = r?["result"]?["message_id"];
        string mid = midNode == null ? "" : IdOf(midNode);
        if (mid.Length == 0) return;
        await Task.Delay(TimeSpan.FromSeconds(seconds));
        var del = new Dictionary<string, string> { ["chat_id"] = chatId, ["message_id"] = mid };
        await TgCallAsync("deleteMessage", new FormUrlEncodedContent(del));
    }

    // ---------------- HTTP surface ----------------

    private static async Task HandleAsync(HttpListenerContext ctx)
    {
        var req = ctx.Request;
        var res = ctx.Response;
        try
        {
            res.AddHeader("Access-Control-Allow-Origin", "*");
            res.AddHeader("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
            res.AddHeader("Access-Control-Allow-Headers", "Content-Type, X-Install-Id, X-Install-Secret");
            string path = req.Url?.AbsolutePath ?? "/";
            if (req.HttpMethod == "OPTIONS") { res.StatusCode = 204; res.Close(); return; }
            if (req.HttpMethod == "GET" && path == "/api/bot") { await ApiBot(res); return; }
            if (path == "/api/bot/config")
            {
                if (req.HttpMethod == "POST") { await ApiBotConfigSet(req, res); }
                else { await ApiBotConfigGet(res); }
                return;
            }
            if (req.HttpMethod == "POST" && path == "/api/register") { await ApiRegister(req, res); return; }
            if (req.HttpMethod == "POST" && path == "/api/pairing") { await ApiPairing(res); return; }
            if (req.HttpMethod == "POST" && path == "/api/unbind") { await ApiUnbind(req, res); return; }
            if (path == "/api/proxy")
            {
                if (req.HttpMethod == "POST")
                {
                    string rawPx = await new StreamReader(req.InputStream, req.ContentEncoding).ReadToEndAsync();
                    JsonNode? pxBody;
                    try { pxBody = JsonNode.Parse(rawPx); } catch { pxBody = null; }
                    string perr = ApplyProxy(pxBody);
                    await WriteJson(res, 200, perr == null
                        ? (JsonNode)new JsonObject { ["ok"] = true, ["proxy"] = _proxy.Describe() }
                        : new JsonObject { ["ok"] = false, ["error"] = perr });
                    return;
                }
                await WriteJson(res, 200, new JsonObject
                {
                    ["ok"] = true,
                    ["mode"] = _proxy.Mode,
                    ["host"] = _proxy.Host,
                    ["port"] = _proxy.Port,
                    ["user"] = _proxy.User,
                    ["hasPass"] = _proxy.Pass.Length > 0,
                    ["hasSecret"] = _proxy.Secret.Length > 0
                });
                return;
            }
            if (req.HttpMethod == "GET" && path == "/api/ping") { await ApiPing(res); return; }
            if (req.HttpMethod == "GET" && path == "/api/rgb/wait") { await ApiRgbWait(req, res); return; }
            if (req.HttpMethod == "POST" && path == "/api/rgb/cmd") { await ApiRgbCmd(req, res); return; }
            bool authorized = Authorize(req, out string installId, out string err);
            if (req.HttpMethod == "GET" && path == "/api/updates") { await ApiUpdates(req, res, authorized, installId, err); return; }
            if (req.HttpMethod == "POST" && path == "/api/rpc") { await ApiRpc(req, res, authorized, installId, err); return; }
            if (req.HttpMethod == "POST" && path == "/api/document") { await ApiDocument(req, res, authorized, installId, err); return; }
            await WriteJson(res, 404, new JsonObject { ["ok"] = false, ["error"] = "not_found" });
        }
        catch (Exception ex)
        {
            Log("handler: " + ex.Message);
            try { await WriteJson(res, 500, new JsonObject { ["ok"] = false, ["error"] = "relay_error" }); } catch { }
        }
        finally
        {
            try { res.Close(); } catch { }
        }
    }

    private static bool Authorize(HttpListenerRequest req, out string installId, out string err)
    {
        installId = req.Headers["X-Install-Id"] ?? "";
        string secret = req.Headers["X-Install-Secret"] ?? "";
        err = "";
        lock (Lk)
        {
            if (Installs.TryGetValue(installId, out var inst) && inst.Secret.Length > 0 && inst.Secret == secret)
                return true;
        }
        err = "unauthorized";
        return false;
    }

    private static async Task WriteJson(HttpListenerResponse res, int code, JsonNode body)
    {
        byte[] data = Encoding.UTF8.GetBytes(body.ToJsonString());
        res.StatusCode = code;
        res.ContentType = "application/json";
        res.ContentLength64 = data.Length;
        await res.OutputStream.WriteAsync(data);
    }

    private static async Task ApiBot(HttpListenerResponse res)
    {
        await EnsureBotNameAsync();
        if (_botUsername.Length == 0)
        {
            await WriteJson(res, 503, new JsonObject { ["ok"] = false, ["error"] = EffToken.Length == 0 ? "token_missing" : "bot_unreachable" });
            return;
        }
        await WriteJson(res, 200, new JsonObject { ["ok"] = true, ["username"] = _botUsername });
    }

    private static async Task ApiBotConfigGet(HttpListenerResponse res)
    {
        await EnsureBotNameAsync();
        await WriteJson(res, 200, new JsonObject
        {
            ["ok"] = true,
            ["mode"] = EffToken.Length > 0 ? "custom" : "none",
            ["bot"] = _botUsername,
        });
    }

    private static async Task ApiBotConfigSet(HttpListenerRequest req, HttpListenerResponse res)
    {
        string raw = await new StreamReader(req.InputStream, req.ContentEncoding).ReadToEndAsync();
        string token = "";
        bool pair = false;
        try { var nj = JsonNode.Parse(raw); token = nj?["token"]?.GetValue<string>() ?? ""; pair = nj?["pair"]?.GetValue<bool>() == true; } catch { }
        token = token.Trim();
        if (token.Length == 0)
        {
            lock (Lk) { _botTokenOverride = ""; }
            _lastGetMeUtc = DateTime.MinValue;
            _tgOffset = 0;
            SaveState();
            await EnsureBotNameAsync();
            Log("bot config: bot token cleared; telegram disabled until a new token is set");
            await WriteJson(res, 200, new JsonObject { ["ok"] = true, ["mode"] = "none", ["bot"] = _botUsername });
            return;
        }
        if (!token.Contains(':'))
        {
            await WriteJson(res, 200, new JsonObject { ["ok"] = false, ["error"] = "bad_token" });
            return;
        }
        var r = await TgCallWithAsync(token, "getMe", new FormUrlEncodedContent(new Dictionary<string, string>()));
        if (r?["ok"]?.GetValue<bool>() != true)
        {
            await WriteJson(res, 200, new JsonObject
            {
                ["ok"] = false,
                ["error"] = "token_rejected",
                ["description"] = r?["description"]?.GetValue<string>() ?? "telegram unreachable",
            });
            return;
        }
        lock (Lk) { _botTokenOverride = token; }
        _tgOffset = 0; // update ids are per-bot: restart the cursor for the new token
        // Reuse the username from the validation getMe we just paid for: the old
        // MinValue reset made EnsureBotNameAsync fire a second round trip, adding
        // ~1 s to the click-to-QR path. Only fall back to a fresh getMe when the
        // validation result somehow carried no username.
        string uname = r?["result"]?["username"]?.GetValue<string>() ?? "";
        lock (Lk)
        {
            if (uname.Length > 0) { _botUsername = uname; _lastGetMeUtc = DateTime.UtcNow; _getMeFailed = 0; }
            else { _lastGetMeUtc = DateTime.MinValue; }
        }
        SaveState();
        await EnsureBotNameAsync();
        var resp = new JsonObject { ["ok"] = true, ["mode"] = "custom", ["bot"] = _botUsername };
        if (pair)
        {
            // Merged fast path: hand back a fresh pairing code + QR PNG in this
            // very response so the settings UI renders the QR without a second
            // local round trip (halves click-to-QR time).
            var inst = LatestInstall();
            if (inst != null && _botUsername.Length > 0)
            {
                string start;
                lock (Lk) { inst.StartCode = Hex(8); start = inst.StartCode; inst.ChatId = ""; }
                SaveState();
                string link2 = "https://t.me/" + _botUsername + "?start=" + start;
                resp["startCode"] = start;
                resp["link"] = link2;
                resp["qr"] = MakeQrPng(link2);
            }
        }
        Log("bot config: custom bot @" + _botUsername + " active" + (pair ? " (+pairing)" : ""));
        await WriteJson(res, 200, resp);
    }

    // Shared QR builder for /api/pairing and the merged /api/bot/config fast path.
    private static string MakeQrPng(string link)
    {
        try
        {
            using var gen = new QRCodeGenerator();
            using var data = gen.CreateQrCode(link, QRCodeGenerator.ECCLevel.M);
            using var png = new PngByteQRCode(data);
            return "data:image/png;base64," + Convert.ToBase64String(png.GetGraphic(6));
        }
        catch (Exception ex) { Log("qr: " + ex.Message); return ""; }
    }

    private static async Task ApiRegister(HttpListenerRequest req, HttpListenerResponse res)
    {
        string raw = await new StreamReader(req.InputStream, req.ContentEncoding).ReadToEndAsync();
        JsonNode? body;
        try { body = JsonNode.Parse(raw) ?? new JsonObject(); } catch { body = new JsonObject(); }
        string id = body["installationId"]?.GetValue<string>() ?? "";
        string secret = body["secret"]?.GetValue<string>() ?? "";
        if (id.Length == 0)
        {
            await WriteJson(res, 400, new JsonObject { ["ok"] = false, ["error"] = "bad_request" });
            return;
        }
        lock (Lk)
        {
            if (Installs.TryGetValue(id, out var inst))
            {
                if (secret.Length > 0 && secret != inst.Secret)
                {
                    WriteJson(res, 409, new JsonObject { ["ok"] = false, ["error"] = "conflict" }).Wait();
                    return;
                }
                body = new JsonObject { ["ok"] = true, ["secret"] = inst.Secret, ["startCode"] = inst.StartCode, ["botUsername"] = _botUsername };
                WriteJson(res, 200, body).Wait();
                return;
            }
            var fresh = new Installation { Id = id, Secret = Hex(32), StartCode = Hex(8) };
            Installs[id] = fresh;
            StartOrder.Add(id);
            body = new JsonObject { ["ok"] = true, ["secret"] = fresh.Secret, ["startCode"] = fresh.StartCode, ["botUsername"] = _botUsername };
            WriteJson(res, 200, body).Wait();
        }
        SaveState();
        Log("register: installation " + id.Substring(0, Math.Min(8, id.Length)) + "…");
    }

    private static async Task ApiPairing(HttpListenerResponse res)
    {
        var inst = LatestInstall();
        if (inst == null)
        {
            await WriteJson(res, 400, new JsonObject { ["ok"] = false, ["error"] = "app_offline" });
            return;
        }
        await EnsureBotNameAsync();
        string start;
        lock (Lk)
        {
            inst.StartCode = Hex(8);
            start = inst.StartCode;
            inst.ChatId = ""; // a fresh pairing starts unbound
        }
        SaveState();
        string link = "https://t.me/" + _botUsername + "?start=" + start;
        string qr = "";
        if (_botUsername.Length > 0)
        {
            qr = MakeQrPng(link);
        }
        await WriteJson(res, 200, new JsonObject
        {
            ["ok"] = qr.Length > 0,
            ["startCode"] = start,
            ["bot"] = _botUsername,
            ["qr"] = qr,
            ["error"] = qr.Length > 0 ? null : (inst == null ? "app_offline" : "bot_unreachable"),
        });
        Log("pairing: new start code issued");
    }

    private static async Task ApiUnbind(HttpListenerRequest req, HttpListenerResponse res)
    {
        string chat = "";
        string via = "json";
        if (req.ContentType != null && req.ContentType.Contains("x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase))
        {
            string formRaw = await new StreamReader(req.InputStream, req.ContentEncoding).ReadToEndAsync();
            var fv = System.Web.HttpUtility.ParseQueryString(formRaw);
            chat = fv["chat"] ?? "";
            via = "form";
        }
        if (string.IsNullOrEmpty(chat))
        {
            try
            {
                string raw = await new StreamReader(req.InputStream, req.ContentEncoding).ReadToEndAsync();
                var j = JsonNode.Parse(raw);
                chat = j?["chat"]?.GetValue<string>() ?? "";
            }
            catch { }
        }
        bool done = false;
        lock (Lk)
        {
            foreach (var inst in Installs.Values)
            {
                if ((chat.Length > 0 && inst.ChatId == chat) || chat.Length == 0)
                {
                    inst.ChatId = "";
                    done = true;
                }
            }
            Monitor.PulseAll(Lk);
        }
        SaveState();
        Log("unbind via=" + via + ": chat=" + (chat.Length > 0 ? chat : "(all)") + " done=" + done);
        await WriteJson(res, 200, new JsonObject { ["ok"] = done, ["error"] = done ? null : "stale" });
    }

    // RGB bridge: the web UI long-polls /api/rgb/wait for remote actions
    // (currently "toggle" = the RGB master switch). Commands can be injected
    // with POST /api/rgb/cmd {"action":"toggle"}.
    private static readonly List<string> RgbCmdQueue = new();

    private static async Task ApiRgbWait(HttpListenerRequest req, HttpListenerResponse res)
    {
        int waitSec = 15;
        var m = System.Text.RegularExpressions.Regex.Match(req.Url?.Query ?? "", @"wait=(\d+)");
        if (m.Success && int.TryParse(m.Groups[1].Value, out var ws)) waitSec = Math.Clamp(ws, 0, 60);
        var deadline = DateTime.UtcNow.AddSeconds(waitSec);
        while (true)
        {
            string? action = null;
            lock (Lk)
            {
                if (RgbCmdQueue.Count > 0) { action = RgbCmdQueue[0]; RgbCmdQueue.RemoveAt(0); }
                else
                {
                    var rem = deadline - DateTime.UtcNow;
                    if (rem > TimeSpan.Zero) Monitor.Wait(Lk, (int)Math.Min(rem.TotalMilliseconds, 5000));
                }
            }
            if (action != null || DateTime.UtcNow >= deadline)
            {
                await WriteJson(res, 200, action != null
                    ? (JsonNode)new JsonObject { ["ok"] = true, ["action"] = action }
                    : new JsonObject { ["ok"] = true });
                return;
            }
            await Task.CompletedTask;
        }
    }

    private static async Task ApiRgbCmd(HttpListenerRequest req, HttpListenerResponse res)
    {
        string raw = await new StreamReader(req.InputStream, req.ContentEncoding).ReadToEndAsync();
        string action = "";
        try { action = JsonNode.Parse(raw)?["action"]?.GetValue<string>() ?? ""; } catch { }
        if (action != "toggle")
        {
            await WriteJson(res, 400, new JsonObject { ["ok"] = false, ["error"] = "bad_action" });
            return;
        }
        lock (Lk) { RgbCmdQueue.Add("toggle"); Monitor.PulseAll(Lk); }
        await WriteJson(res, 200, new JsonObject { ["ok"] = true });
    }

    private static async Task ApiUpdates(HttpListenerRequest req, HttpListenerResponse res, bool authorized, string installId, string authErr)
    {
        if (!authorized)
        {
            await WriteJson(res, 401, new JsonObject { ["ok"] = false, ["error"] = authErr });
            return;
        }
        int waitSec = 25;
        string? q = req.Url?.Query;
        var m = System.Text.RegularExpressions.Regex.Match(q ?? "", @"wait=(\d+)");
        if (m.Success && int.TryParse(m.Groups[1].Value, out var ws)) waitSec = Math.Clamp(ws, 0, 40);
        var deadline = DateTime.UtcNow.AddSeconds(waitSec);
        string chatSnap;
        lock (Lk) { chatSnap = Installs.TryGetValue(installId, out var i0) ? i0.ChatId : ""; }
        while (true)
        {
            lock (Lk)
            {
                Installation inst = Installs[installId];
                // Wake immediately when the queue has work OR the binding changed
                // (pair/unbind) so the app syncs chat state in milliseconds, not on
                // the long-poll deadline — the settings UI settles its disconnect
                // spinner inside a 12 s budget.
                if (inst.Queue.Count > 0 || inst.ChatId != chatSnap || DateTime.UtcNow >= deadline)
                {
                    var items = inst.Queue.GetRange(0, Math.Min(inst.Queue.Count, 50));
                    inst.Queue.RemoveRange(0, items.Count);
                    var arr = new JsonArray();
                    foreach (var n in items) arr.Add(n.DeepClone());
                    WriteJson(res, 200, new JsonObject { ["ok"] = true, ["chatId"] = inst.ChatId, ["updates"] = arr }).Wait();
                    return;
                }
                var remU = deadline - DateTime.UtcNow;
                if (remU > TimeSpan.Zero) Monitor.Wait(Lk, (int)Math.Min(remU.TotalMilliseconds, 5000));
            }
        }
    }

    private static async Task ApiRpc(HttpListenerRequest req, HttpListenerResponse res, bool authorized, string installId, string authErr)
    {
        if (!authorized)
        {
            await WriteJson(res, 401, new JsonObject { ["ok"] = false, ["error"] = authErr });
            return;
        }
        string raw = await new StreamReader(req.InputStream, req.ContentEncoding).ReadToEndAsync();
        JsonNode? body;
        try { body = JsonNode.Parse(raw); } catch { body = null; }
        string method = body?["method"]?.GetValue<string>() ?? "";
        var fields = new Dictionary<string, string>();
        if (body?["fields"] is JsonObject fo)
        {
            foreach (var kv in fo)
            {
                if (kv.Value != null && kv.Value.GetValueKind() != JsonValueKind.Null)
                    fields[kv.Key] = kv.Value is JsonValue jv && jv.TryGetValue(out string? sv) ? sv! : kv.Value.ToJsonString();
            }
        }
        // Chat-less Bot API methods act on the bot itself (persistent Menu button),
        // not on a conversation: they carry no chat_id and must not be rewritten
        // to the install's bound chat by the routing guard below.
        bool chatless = method is "setChatMenuButton" or "getChatMenuButton"
            or "setMyCommands" or "getMyCommands";
        fields.TryGetValue("chat_id", out string? chatId);
        if (method.Length == 0 || method.Contains('/') || (!chatless && string.IsNullOrEmpty(chatId)))
        {
            await WriteJson(res, 400, new JsonObject { ["ok"] = false, ["error"] = "bad_method" });
            return;
        }
        if (chatless)
        {
            fields.Remove("chat_id");
        }
        else
        {
            lock (Lk)
            {
                if (Installs.TryGetValue(installId, out var inst) && inst.ChatId.Length > 0 && chatId != inst.ChatId)
                {
                    fields["chat_id"] = inst.ChatId; // the app may address the last known chat; bind authoritative
                }
            }
        }
        if (EffToken.Length == 0)
        {
            await WriteJson(res, 502, new JsonObject { ["ok"] = false, ["error"] = "token_missing" });
            return;
        }
        var r = await TgCallAsync(method, new FormUrlEncodedContent(fields));
        if (r == null)
        {
            Log("rpc: " + method + " → unreachable");
            await WriteJson(res, 502, new JsonObject { ["ok"] = false, ["error"] = "telegram_unreachable" });
            return;
        }
        if (r["ok"]?.GetValue<bool>() != true)
        {
            Log("rpc: " + method + " → FAILED " + (r["description"]?.GetValue<string>() ?? "?"));
        }
        await WriteJson(res, 200, r);
    }

    private static async Task ApiDocument(HttpListenerRequest req, HttpListenerResponse res, bool authorized, string installId, string authErr)
    {
        if (!authorized)
        {
            await WriteJson(res, 401, new JsonObject { ["ok"] = false, ["error"] = authErr });
            return;
        }
        if (EffToken.Length == 0)
        {
            await WriteJson(res, 502, new JsonObject { ["ok"] = false, ["error"] = "token_missing" });
            return;
        }
        string chatId;
        lock (Lk) { chatId = Installs.TryGetValue(installId, out var inst) ? inst.ChatId : ""; }
        if (chatId.Length == 0)
        {
            await WriteJson(res, 400, new JsonObject { ["ok"] = false, ["error"] = "no chat bound" });
            return;
        }
        string ct = req.ContentType ?? "";
        var bmMatch = System.Text.RegularExpressions.Regex.Match(ct, @"boundary=(?:""([^""]+)""|([^;]+))");
        if (!bmMatch.Success)
        {
            await WriteJson(res, 400, new JsonObject { ["ok"] = false, ["error"] = "bad_multipart" });
            return;
        }
        string boundary = "--" + (bmMatch.Groups[1].Success ? bmMatch.Groups[1].Value : bmMatch.Groups[2].Value);
        byte[] all;
        using (var ms = new MemoryStream())
        {
            await req.InputStream.CopyToAsync(ms);
            all = ms.ToArray();
        }
        var parts = SplitMultipart(all, Encoding.ASCII.GetBytes(boundary));
        using var form = new MultipartFormDataContent();
        string? caption = null;
        foreach (var (name, filename, content) in parts)
        {
            if (name == "caption") { caption = Encoding.UTF8.GetString(content); continue; }
            var sc = new ByteArrayContent(content);
            sc.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
            form.Add(sc, "document", string.IsNullOrEmpty(filename) ? "file.bin" : filename!);
        }
        form.Add(new StringContent(chatId), "chat_id");
        if (!string.IsNullOrEmpty(caption)) form.Add(new StringContent(caption), "caption");
        try
        {
            using var resp = await Tg.PostAsync($"{_cfg.ApiBase.TrimEnd('/')}/bot{EffToken}/sendDocument", form);
            string bodyTxt = await resp.Content.ReadAsStringAsync();
            var node = JsonNode.Parse(bodyTxt) ?? (JsonNode)new JsonObject { ["ok"] = resp.IsSuccessStatusCode };
            await WriteJson(res, 200, node);
        }
        catch (Exception ex)
        {
            await WriteJson(res, 502, new JsonObject { ["ok"] = false, ["error"] = ex.GetType().Name });
        }
    }

    private static List<(string? Name, string? Filename, byte[] Content)> SplitMultipart(byte[] all, byte[] boundary)
    {
        var list = new List<(string?, string?, byte[])>();
        int idx = IndexOf(all, boundary, 0);
        while (idx >= 0)
        {
            int start = idx + boundary.Length;
            if (start + 1 < all.Length && all[start] == '-' && all[start + 1] == '-') break;
            int next = IndexOf(all, boundary, start);
            if (next < 0) break;
            int segEnd = next;
            if (segEnd >= 2 && all[segEnd - 2] == '\r' && all[segEnd - 1] == '\n') segEnd -= 2;
            int headerEnd = IndexOf(all, new byte[] { 13, 10, 13, 10 }, start);
            if (headerEnd >= 0 && headerEnd < segEnd)
            {
                string headers = Encoding.UTF8.GetString(all, start, headerEnd - start);
                string? name = null, filename = null;
                foreach (var line in headers.Split("\r\n"))
                {
                    if (line.StartsWith("Content-Disposition", StringComparison.OrdinalIgnoreCase))
                    {
                        var nm = System.Text.RegularExpressions.Regex.Match(line, "name=(?:\"([^\"]*)\"|([^\\s;\"]+))");
                        var fn = System.Text.RegularExpressions.Regex.Match(line, "filename=(?:\"([^\"]*)\"|([^\\s;\"]+))");
                        if (nm.Success) name = string.IsNullOrEmpty(nm.Groups[1].Value) ? nm.Groups[2].Value : nm.Groups[1].Value;
                        if (fn.Success) filename = string.IsNullOrEmpty(fn.Groups[1].Value) ? fn.Groups[2].Value : fn.Groups[1].Value;
                    }
                }
                int contentStart = headerEnd + 4;
                var content = new byte[Math.Max(0, segEnd - contentStart)];
                Array.Copy(all, contentStart, content, 0, content.Length);
                list.Add((name, filename, content));
            }
            idx = next;
        }
        return list;
    }

    private static int IndexOf(byte[] hay, byte[] needle, int from)
    {
        for (int i = from; i <= hay.Length - needle.Length; i++)
        {
            bool ok = true;
            for (int j = 0; j < needle.Length; j++)
                if (hay[i + j] != needle[j]) { ok = false; break; }
            if (ok) return i;
        }
        return -1;
    }
}
