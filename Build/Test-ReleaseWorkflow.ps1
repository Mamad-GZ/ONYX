# Local validation for the Release workflow helpers added in Build\ReleaseHelpers.ps1.
# Run from the repository root:
#   powershell -NoProfile -ExecutionPolicy Bypass -File Build\Test-ReleaseWorkflow.ps1
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'ReleaseHelpers.ps1')

$pass = 0
$fail = 0
function Check([string]$Name, [bool]$Ok) {
    if ($Ok) { $script:pass++; Write-Host "PASS $Name" } else { $script:fail++; Write-Host "FAIL $Name" }
}

$root = Join-Path $env:TEMP ('onyx-release-test-' + [Guid]::NewGuid().ToString('N'))
New-Item $root -ItemType Directory -Force | Out-Null
try {
    $rsa = [System.Security.Cryptography.RSA]::Create(2048)
    $publicKeyXml = $rsa.ToXmlString($false)
    $body = '{"schema":"onyx-release-manifest/1","version":"1.0.0","sequence":42,"key_id":"feed-1","assets":[]}'
    $bytes = (New-Object System.Text.UTF8Encoding($false)).GetBytes($body)
    $sig = $rsa.SignData($bytes, [System.Security.Cryptography.HashAlgorithmName]::SHA256, [System.Security.Cryptography.RSASignaturePadding]::Pkcs1)
    $valid = $body.Substring(0, $body.Length - 1) + ',"signature":"' + [Convert]::ToBase64String($sig) + '"}'

    Check 'valid signature accepted' (Test-ManifestSignature $valid $publicKeyXml)
    $tampered = $valid.Replace('"sequence":42', '"sequence":43')
    Check 'invalid signature rejected' (-not (Test-ManifestSignature $tampered $publicKeyXml))
    Check 'malformed manifest rejected' (-not (Test-ManifestSignature '{"signature":"AAAA"' $publicKeyXml))
    Check 'missing signature rejected' (-not (Test-ManifestSignature $body $publicKeyXml))
    $other = [System.Security.Cryptography.RSA]::Create(2048)
    Check 'wrong public key rejected' (-not (Test-ManifestSignature $valid $other.ToXmlString($false)))

    $repoManifest = Join-Path (Split-Path -Parent $PSScriptRoot) 'updates\latest.json'
    if (Test-Path -LiteralPath $repoManifest) {
        $compiledKey = Get-CompiledPublicKeyXml
        Check 'checked-in manifest signature valid' (Test-ManifestSignature (Get-Content $repoManifest -Raw) $compiledKey)
    }

    # Retry helper: transient failure succeeds on attempt 2.
    $script:attempts = 0
    $transientOk = $false
    try {
        Invoke-WithRetry 'transient test' 3 @(0, 0) {
            $script:attempts++
            if ($script:attempts -eq 1) { Write-Host 'connection timed out'; $global:LASTEXITCODE = 1 } else { Write-Host 'ok'; $global:LASTEXITCODE = 0 }
        }
        $transientOk = ($script:attempts -eq 2)
    } catch { $transientOk = $false }
    Check 'transient failure retried and recovered' $transientOk

    # Retry helper: authentication failure is permanent and not retried.
    $script:attempts = 0
    $permanentThrew = $false
    try {
        Invoke-WithRetry 'permanent test' 3 @(0, 0) {
            $script:attempts++
            Write-Host 'authentication failed'
            $global:LASTEXITCODE = 1
        }
    } catch { $permanentThrew = $true }
    Check 'permanent failure not retried' ($permanentThrew -and $script:attempts -eq 1)

    # Retry helper: bounded retries stop at the configured maximum.
    $script:attempts = 0
    $boundedThrew = $false
    try {
        Invoke-WithRetry 'bounded test' 3 @(0, 0) {
            $script:attempts++
            Write-Host 'network error'
            $global:LASTEXITCODE = 1
        }
    } catch { $boundedThrew = $true }
    Check 'transient retries are bounded' ($boundedThrew -and $script:attempts -eq 3)

    # Checkout behavior from a tag-triggered workflow.
    $remote = Join-Path $root 'remote.git'
    $work = Join-Path $root 'work'
    $previousEap = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    & git init --bare $remote 2>&1 | Out-Null
    & git clone $remote $work 2>&1 | Out-Null
    Push-Location $work
    try {
        & git config user.email test@example.invalid | Out-Null
        & git config user.name Test | Out-Null
        & git checkout -b main 2>&1 | Out-Null
        Set-Content -LiteralPath 'marker.txt' -Value 'main'
        & git add marker.txt | Out-Null
        & git commit -m 'main state' 2>$null | Out-Null
        & git push -u origin main 2>$null | Out-Null
        & git tag v1.0.0 | Out-Null
        & git checkout --detach v1.0.0 2>$null | Out-Null
        Set-Content -LiteralPath 'marker.txt' -Value 'tag-only'
        & git add marker.txt | Out-Null
        & git commit -m 'tag divergence' 2>$null | Out-Null
        & git fetch --no-tags origin +refs/heads/main:refs/remotes/origin/main 2>$null | Out-Null
        & git checkout -B main origin/main 2>$null | Out-Null
        $branch = (& git rev-parse --abbrev-ref HEAD 2>$null).Trim()
        $content = (Get-Content -LiteralPath 'marker.txt' -Raw).Trim()
        Check 'checkout -B main origin/main selects main' ($branch -eq 'main')
        Check 'checkout -B main origin/main restores main content' ($content -eq 'main')
    } finally {
        Pop-Location
        $ErrorActionPreference = $previousEap
    }

    # Static guard: the workflow must use the helper and explicit main checkout.
    $repoRoot = Split-Path -Parent $PSScriptRoot
    $wf = Get-Content (Join-Path $repoRoot '.github\workflows\release.yml') -Raw
    $ci = Get-Content (Join-Path $repoRoot '.github\workflows\ci.yml') -Raw
    Check 'workflow dot-sources release helpers' ($wf -match '\.\s+\.\\Build\\ReleaseHelpers\.ps1')
    Check 'workflow verifies generated manifest signature' ($wf -match 'Generated manifest signature does not match')
    Check 'workflow verifies existing manifest signature' ($wf -match 'existing manifest signature is invalid')
    Check 'workflow uses explicit main checkout' ($wf -match 'checkout -B main origin/main')
    Check 'workflow retries release operations' (([regex]::Matches($wf, 'Invoke-WithRetry')).Count -ge 3)

    # Static guards for published-asset verification: the signed manifest must be
    # generated from bytes that actually match the published release assets.
    Check 'workflow downloads published assets to a temp dir' (($wf -match 'gh release download') -and ($wf -match '--dir \$tmp'))
    Check 'workflow compares published asset SHA-256' ($wf -match 'SHA-256 mismatch')
    Check 'workflow compares published asset exact size' ($wf -match 'size mismatch')
    $verifyIdx = $wf.IndexOf('name: Verify published release assets match local build')
    $manifestIdx = $wf.IndexOf('name: Generate and commit signed update manifest')
    Check 'asset verification gates manifest generation' ($verifyIdx -ge 0 -and $manifestIdx -ge 0 -and $verifyIdx -lt $manifestIdx)
    Check 'workflow cleans up temporary downloaded assets' ($wf -match 'Remove-Item -LiteralPath \$tmp -Recurse -Force')
    Check 'workflow never deletes release assets' (-not ($wf -match 'gh release delete'))
    $uploadLines = @($wf -split "`r?`n" | Where-Object { $_ -match 'gh release upload' })
    Check 'release uploads never overwrite existing assets' (-not @($uploadLines | Where-Object { $_ -match '--clobber' }))

    # Static guards for Installer/update workflow synchronization.
    Check 'CI builds full installer distribution' (-not $ci.Contains('-NoInstaller'))
    Check 'CI runs release workflow helper tests' ($ci -match 'Test-ReleaseWorkflow\.ps1')
    Check 'CI runs updater selftest' ($ci -match '--selftest')
    Check 'release workflow runs helper tests' ($wf -match 'Test-ReleaseWorkflow\.ps1')
    Check 'release workflow runs updater selftest' ($wf -match '--selftest')
    Check 'release workflow checks installer ProductVersion' ($wf -match 'installer ProductVersion .* does not match tag')
    $bp = Get-Content (Join-Path $repoRoot 'Build\build.ps1') -Raw
    Check 'build passes four-part installer version' ($bp.Contains('/DAppVersion4='))
    $iss = Get-Content (Join-Path $repoRoot 'Build\packaging\onyx.iss') -Raw
    Check 'installer metadata uses build version defines' ($iss.Contains('VersionInfoVersion={#AppVersion4}') -and $iss.Contains('VersionInfoProductVersion={#AppVersion}'))
} finally {
    $rsa.Dispose()
    Remove-Item $root -Recurse -Force -ErrorAction SilentlyContinue
}

Write-Host "TOTAL pass=$pass fail=$fail"
if ($fail -gt 0) { exit 1 }
