using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using ONYX.App.Services;

namespace ONYX.App.Testing;

// Exercises the live GitHub update pipeline's pure validation logic without
// network access, a release, or any modification to an installed application.
internal static class GitHubUpdateSelftest
{
    public static int Run(string? reportPath = null)
    {
        List<string> lines = new List<string>();
        int pass = 0;
        int fail = 0;
        Action<string, bool> check = delegate(string name, bool ok)
        {
            string line = (ok ? "PASS " : "FAIL ") + name;
            lines.Add(line);
            Console.WriteLine(line);
            if (ok) pass++; else fail++;
        };

        try
        {
            check("version parse v-prefix", GitHubUpdates.ParseVersion("v9.9.9")?.ToString() == "9.9.9");
            check("version parse plain", GitHubUpdates.ParseVersion("10.2.1")?.ToString() == "10.2.1");
            check("version parse rejects junk", GitHubUpdates.ParseVersion("latest") == null);
            check("version compare ignores revision", GitHubUpdates.Compare(new Version(1, 2, 3), new Version(1, 2, 3, 9)) == 0);
            check("version compare detects rollback", GitHubUpdates.Compare(new Version(1, 2, 2), new Version(1, 2, 3)) < 0);
            check("network error classification", GitHubUpdates.IsNetworkError(new System.Net.Http.HttpRequestException("x")) &&
                !GitHubUpdates.IsNetworkError(new InvalidOperationException("x")));
            check("asset URL prefix enforced", GitHubUpdates.IsAllowedAssetUrl(
                "https://github.com/Mamad-GZ/ONYX/releases/download/v9.9.9/ONYX-Installer-x64.exe", "ONYX-Installer-x64.exe"));
            check("asset URL rejects other host", !GitHubUpdates.IsAllowedAssetUrl(
                "https://example.com/ONYX-Installer-x64.exe", "ONYX-Installer-x64.exe"));
            check("sanitized file name", GitHubUpdates.SanitizeFileName("..\\bad/name") == ".._bad_name");
            check("sha hex match", GitHubUpdates.HexMatches(new string('a', 64), Convert.FromBase64String(
                Convert.ToBase64String(EnumerableRepeat(0xaa, 32)))));

            // Cached-download lifecycle: reuse only a completed file whose
            // size and SHA-256 match the signed feed; never reuse .part files.
            string cacheRoot = Path.Combine(Path.GetTempPath(), "ONYXCacheSelftest-" + Guid.NewGuid().ToString("N"));
            string versionDir = Path.Combine(cacheRoot, "9.9.9");
            Directory.CreateDirectory(versionDir);
            try
            {
                byte[] payload = Encoding.UTF8.GetBytes("completed-cached-asset");
                string payloadHash = Convert.ToHexString(SHA256.HashData(payload)).ToLowerInvariant();
                string cachedName = "ONYX-Installer-x64.exe";
                string legacyName = "ONYX-Installer-legacy-cache.exe";
                File.WriteAllBytes(Path.Combine(versionDir, cachedName), payload);

                bool hit = GitHubUpdates.TryGetValidCachedAsset(cacheRoot, "9.9.9", cachedName,
                    payload.Length, payloadHash, out string hitPath, out string hitReason, out byte[] hitHash);
                check("verified cached download reused", hit &&
                    string.Equals(hitPath, Path.Combine(versionDir, cachedName), StringComparison.Ordinal) &&
                    new FileInfo(hitPath).Length == payload.Length &&
                    string.Equals(Convert.ToHexString(hitHash).ToLowerInvariant(), payloadHash, StringComparison.Ordinal));

                // Legacy root-level staging is still a valid cache source.
                File.WriteAllBytes(Path.Combine(cacheRoot, legacyName), payload);
                bool legacyHit = GitHubUpdates.TryGetValidCachedAsset(cacheRoot, "9.9.9", legacyName,
                    payload.Length, payloadHash, out string legacyPath, out string legacyReason, out byte[] legacyHash);
                check("legacy root cache reused", legacyHit &&
                    string.Equals(legacyPath, Path.Combine(cacheRoot, legacyName), StringComparison.Ordinal));

                // Wrong hash and .part files must never be reused.
                File.Delete(Path.Combine(cacheRoot, legacyName)); // remove the valid legacy candidate first
                File.WriteAllBytes(Path.Combine(versionDir, legacyName), Encoding.UTF8.GetBytes("corrupt"));
                bool corruptHit = GitHubUpdates.TryGetValidCachedAsset(cacheRoot, "9.9.9", legacyName,
                    payload.Length, payloadHash, out string corruptPath, out string corruptReason, out byte[] corruptHash);
                check("wrong-hash cache rejected", !corruptHit);
                File.Delete(Path.Combine(versionDir, cachedName));
                File.WriteAllBytes(Path.Combine(versionDir, cachedName + ".part"), payload);
                bool partHit = GitHubUpdates.TryGetValidCachedAsset(cacheRoot, "9.9.9", cachedName,
                    payload.Length, payloadHash, out string partPath, out string partReason, out byte[] partHash);
                check("partial .part cache never reused", !partHit);
            }
            finally
            {
                try { Directory.Delete(cacheRoot, true); }
                catch { }
            }

            CheckDownloadFinalization(check);

            using RSA rsa = RSA.Create(2048);
            string key = rsa.ToXmlString(false);
            string hash = new string('b', 64);
            string body = "{\"schema\":\"onyx-release-manifest/1\",\"version\":\"9.9.9\",\"sequence\":42,\"key_id\":\"selftest\",\"assets\":[" +
                "{\"name\":\"ONYX-Installer-x64.exe\",\"url\":\"https://github.com/Mamad-GZ/ONYX/releases/download/v9.9.9/ONYX-Installer-x64.exe\",\"size\":123,\"sha256\":\"" + hash + "\"}]}";
            byte[] sig = rsa.SignData(Encoding.UTF8.GetBytes(body), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            string full = body.Substring(0, body.Length - 1) + ",\"signature\":\"" + Convert.ToBase64String(sig) + "\"}";

            check("signature extracted from feed", UpdateFeed.TryExtractSignature(full, out byte[] extracted, out string? reason));
            check("manifest bytes reconstructed", Encoding.UTF8.GetString(UpdateFeed.ReconstructManifestBytes(full)) == body);
            check("valid signature accepted", UpdateFeed.VerifySignature(Encoding.UTF8.GetBytes(body), extracted, key));
            check("tampered signature rejected", !UpdateFeed.VerifySignature(Encoding.UTF8.GetBytes(body.Replace("42", "43")), extracted, key));

            UpdateFeed.Feed? feed = UpdateFeed.ParseReleaseManifest(Encoding.UTF8.GetBytes(body), 41, out reason);
            check("signed feed parsed", feed != null && feed.Version == "9.9.9" && feed.Sequence == 42 &&
                feed.Setup.Name == "ONYX-Installer-x64.exe");
            check("rollback sequence rejected", UpdateFeed.ParseReleaseManifest(Encoding.UTF8.GetBytes(body), 43, out reason) == null);
            check("untrusted key rejected", !UpdateFeed.VerifySignature(Encoding.UTF8.GetBytes(body), extracted,
                "<RSAKeyValue><Modulus>" + new string('A', 8) + "</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>"));
        }
        catch (Exception ex)
        {
            string line = "ERROR " + ex.GetType().Name + ": " + ex.Message;
            lines.Add(line);
            Console.WriteLine(line);
            fail++;
        }

        string total = "TOTAL pass=" + pass + " fail=" + fail;
        lines.Add(total);
        Console.WriteLine(total);
        try
        {
            if (!string.IsNullOrWhiteSpace(reportPath))
            {
                File.WriteAllLines(reportPath, lines.ToArray());
            }
        }
        catch
        {
        }
        return fail == 0 ? 0 : 1;
    }

    // Regression test for the production download path. It drives the real
    // GitHubUpdates.DownloadToFileAsync against a real loopback HTTP endpoint:
    //  - a good download is finalized, published and leaves no .part;
    //  - a wrong SHA-256 is rejected and nothing is published;
    //  - a truncated transfer is rejected and nothing is published.
    private static void CheckDownloadFinalization(Action<string, bool> check)
    {
        string root = Path.Combine(Path.GetTempPath(), "ONYXDownloadSelftest-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            byte[] payload = new byte[256 * 1024 + 17];
            new Random(1234).NextBytes(payload);
            string goodHash = Convert.ToHexString(SHA256.HashData(payload)).ToLowerInvariant();
            using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(60));

            using (LocalHttpServer server = new LocalHttpServer(payload, payload.Length))
            {
                string dest = Path.Combine(root, "asset-good.bin");
                byte[] hash = GitHubUpdates.DownloadToFileAsync(server.Url, dest, payload.Length, goodHash, cts.Token)
                    .GetAwaiter().GetResult();
                check("download finalized and published", File.Exists(dest) &&
                    File.ReadAllBytes(dest).SequenceEqual(payload) &&
                    Convert.ToHexString(hash).ToLowerInvariant() == goodHash &&
                    !File.Exists(dest + ".part"));
            }

            using (LocalHttpServer server = new LocalHttpServer(payload, payload.Length))
            {
                string dest = Path.Combine(root, "asset-wrong-hash.bin");
                bool rejected = false;
                try
                {
                    GitHubUpdates.DownloadToFileAsync(server.Url, dest, payload.Length, new string('0', 64), cts.Token)
                        .GetAwaiter().GetResult();
                }
                catch (InvalidDataException)
                {
                    rejected = true;
                }
                check("download with wrong sha256 is not published",
                    rejected && !File.Exists(dest) && !File.Exists(dest + ".part"));
            }

            using (LocalHttpServer server = new LocalHttpServer(payload, payload.Length, payload.Length - 7))
            {
                string dest = Path.Combine(root, "asset-truncated.bin");
                Exception? failure = null;
                try
                {
                    GitHubUpdates.DownloadToFileAsync(server.Url, dest, payload.Length, goodHash, cts.Token)
                        .GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    failure = ex;
                }
                check("truncated download is not published",
                    (failure is InvalidDataException || failure is IOException) &&
                    !File.Exists(dest) && !File.Exists(dest + ".part"));
            }
        }
        finally
        {
            try { Directory.Delete(root, true); }
            catch { }
        }
    }

    // Minimal one-shot HTTP/1.1 server on loopback. It can declare a
    // Content-Length different from the bytes it actually sends, which is how an
    // interrupted transfer is simulated.
    private sealed class LocalHttpServer : IDisposable
    {
        private readonly TcpListener _listener;
        private readonly Thread _thread;
        private readonly byte[] _body;
        private readonly int _declaredLength;
        private readonly int _sendLength;

        public string Url { get; }

        public LocalHttpServer(byte[] body, int declaredLength, int sendLength = -1)
        {
            _body = body;
            _declaredLength = declaredLength;
            _sendLength = sendLength < 0 ? Math.Min(body.Length, declaredLength) : sendLength;
            _listener = new TcpListener(IPAddress.Loopback, 0);
            _listener.Start();
            Url = "http://127.0.0.1:" + ((IPEndPoint)_listener.LocalEndpoint).Port + "/asset.bin";
            _thread = new Thread(Serve) { IsBackground = true };
            _thread.Start();
        }

        private void Serve()
        {
            try
            {
                using TcpClient client = _listener.AcceptTcpClient();
                using NetworkStream stream = client.GetStream();
                byte[] buffer = new byte[4096];
                StringBuilder head = new StringBuilder();
                while (!head.ToString().Contains("\r\n\r\n"))
                {
                    int n = stream.Read(buffer, 0, buffer.Length);
                    if (n <= 0) return;
                    head.Append(Encoding.ASCII.GetString(buffer, 0, n));
                }
                byte[] headers = Encoding.ASCII.GetBytes(
                    "HTTP/1.1 200 OK\r\nContent-Type: application/octet-stream\r\nContent-Length: " +
                    _declaredLength + "\r\nConnection: close\r\n\r\n");
                stream.Write(headers, 0, headers.Length);
                int offset = 0;
                int remaining = Math.Min(_sendLength, _body.Length);
                while (remaining > 0)
                {
                    int chunk = Math.Min(remaining, 65536);
                    stream.Write(_body, offset, chunk);
                    offset += chunk;
                    remaining -= chunk;
                }
                stream.Flush();
            }
            catch
            {
            }
        }

        public void Dispose()
        {
            try { _listener.Stop(); } catch { }
            try { _thread.Join(2000); } catch { }
        }
    }

    private static byte[] EnumerableRepeat(byte value, int count)
    {
        byte[] result = new byte[count];
        for (int i = 0; i < count; i++) result[i] = value;
        return result;
    }
}
