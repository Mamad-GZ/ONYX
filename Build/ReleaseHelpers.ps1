# Shared helpers for .github/workflows/release.yml.
# This file is source, not generated. It contains no secret values and logs no key material.

function Get-CompiledPublicKeyXml {
    param([string]$Path = 'Source\Application\ONYX.App\AppInfo.cs')
    if (-not (Test-Path -LiteralPath $Path)) { throw "Public key source not found: $Path" }
    $text = Get-Content -LiteralPath $Path -Raw
    $match = [regex]::Match($text, 'UpdateManifestPublicKeyXml\s*=\s*"(<RSAKeyValue>.*?</RSAKeyValue>)"', 'Singleline')
    if (-not $match.Success) { throw 'Compiled public key not found in AppInfo.cs' }
    return $match.Groups[1].Value
}

function Test-ManifestSignature {
    param(
        [string]$Raw,
        [string]$PublicKeyXml
    )
    try {
        if ([string]::IsNullOrWhiteSpace($Raw) -or [string]::IsNullOrWhiteSpace($PublicKeyXml)) { return $false }
        $signatureMatch = [regex]::Match($Raw, '"signature"\s*:\s*"([^"]+)"')
        if (-not $signatureMatch.Success) { return $false }
        $signature = [Convert]::FromBase64String($signatureMatch.Groups[1].Value)

        # New-ReleaseManifest.ps1 appends the signature as the final property.
        # Remove exactly that suffix; the remaining UTF-8 bytes are what was signed.
        $signedBody = [regex]::Replace($Raw, ',"signature"\s*:\s*"[^"]+"\s*\}\s*$', '}')
        if ($signedBody -eq $Raw) { return $false }
        $null = $signedBody | ConvertFrom-Json
        $bodyBytes = (New-Object System.Text.UTF8Encoding($false)).GetBytes($signedBody)

        $rsa = [System.Security.Cryptography.RSA]::Create()
        try {
            $rsa.FromXmlString($PublicKeyXml)
            return $rsa.VerifyData($bodyBytes, $signature, [System.Security.Cryptography.HashAlgorithmName]::SHA256, [System.Security.Cryptography.RSASignaturePadding]::Pkcs1)
        } finally {
            $rsa.Dispose()
        }
    } catch {
        return $false
    }
}

function ConvertTo-SafeLogText {
    param([string]$Text)
    if ($null -eq $Text) { return '' }
    $safe = [string]$Text
    foreach ($name in @('GH_TOKEN', 'ONYX_CODESIGN_PASSWORD', 'ONYX_CODESIGN_PFX')) {
        $secret = [Environment]::GetEnvironmentVariable($name)
        if (-not [string]::IsNullOrWhiteSpace($secret)) { $safe = $safe.Replace($secret, '***') }
    }
    if ($safe.Length -gt 2000) { $safe = $safe.Substring($safe.Length - 2000) }
    return $safe
}

function Test-IsTransientFailure {
    param([string]$Text)
    if ([string]::IsNullOrWhiteSpace($Text)) { return $false }
    # Authentication/validation/permanent git failures must never be retried.
    if ($Text -match '(?i)(authentication failed|bad credentials|permission denied|protected branch|non-fast-forward|could not read username|fatal:\s*.*not a git repository)') { return $false }
    if ($Text -match '(?i)(401\b|403\b)') {
        # GitHub 403 rate limits are transient; other 403/401 responses are not.
        if ($Text -match '(?i)(rate limit|abuse detection)') { return $true }
        return $false
    }
    return $Text -match '(?i)(timed?\s*out|timeout|temporar|transient|connection|network|could not resolve|socket|eof|rate limit|429\b|50[234]\b|bad gateway|service unavailable|gateway timeout|unexpected disconnect|connection reset)'
}

function Invoke-WithRetry {
    param(
        [Parameter(Mandatory)][string]$Description,
        [int]$MaxAttempts = 3,
        [int[]]$DelaySeconds = @(5, 10),
        [Parameter(Mandatory)][scriptblock]$Action
    )
    if ($MaxAttempts -lt 1) { throw 'MaxAttempts must be at least 1' }
    for ($attempt = 1; $attempt -le $MaxAttempts; $attempt++) {
        $output = ''
        $code = 0
        try {
            $output = (& $Action *>&1 | Out-String)
            $code = $LASTEXITCODE
        } catch {
            $output = $_.Exception.Message
            $code = -1
        }
        $safe = ConvertTo-SafeLogText $output
        if ($code -eq 0) {
            if (-not [string]::IsNullOrWhiteSpace($safe)) { Write-Host $safe.TrimEnd() }
            return
        }
        if (-not (Test-IsTransientFailure $safe)) {
            throw "$Description failed permanently (exit $code): $($safe.TrimEnd())"
        }
        if ($attempt -eq $MaxAttempts) {
            throw "$Description failed after $MaxAttempts attempts (exit $code): $($safe.TrimEnd())"
        }
        $delay = 0
        if ($attempt -le $DelaySeconds.Count) { $delay = $DelaySeconds[$attempt - 1] }
        Write-Host "$Description transient failure on attempt $attempt/$MaxAttempts; retrying in $delay s"
        if ($delay -gt 0) { Start-Sleep -Seconds $delay }
    }
}
