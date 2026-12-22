# Generates and signs the update manifest published at
# https://raw.githubusercontent.com/Mamad-GZ/ONYX/main/updates/latest.json
#
# Output is latest.json: a JSON object containing the manifest fields
# (schema, version, sequence, key_id, assets) plus a "signature" field
# (RSA PKCS#1 v1.5 / SHA-256 signature over the manifest bytes WITHOUT the
# signature field, base64-encoded). The client verifies the signature before
# parsing anything; asset hashes come ONLY from the signed manifest.
#
# The private key is read from -PrivateKeyPath and must live OUTSIDE the
# repository (GitHub secret UPDATE_FEED_PRIVATE_KEY_XML).
#
# Example:
#   powershell -ExecutionPolicy Bypass -File Build\New-ReleaseManifest.ps1 `
#     -Version 1.0.0 -Sequence 42 -ReleaseTag v1.0.0 `
#     -SetupPath Artifacts\ONYX-Installer-x64.exe `
#     -PrivateKeyPath <outside-the-repo>\feed-private.xml -KeyId feed-1 `
#     -OutPath <repo>\updates\latest.json
param (
    [Parameter(Mandatory)][string]$Version,
    [Parameter(Mandatory)][long]$Sequence,
    [Parameter(Mandatory)][string]$ReleaseTag,
    [Parameter(Mandatory)][string]$SetupPath,
    [Parameter(Mandatory)][string]$PrivateKeyPath,
    [Parameter(Mandatory)][string]$KeyId,
    [Parameter(Mandatory)][string]$OutPath
)

$ErrorActionPreference = 'Stop'

if ($Version -notmatch '^\d+\.\d+\.\d+(\.\d+)?$') { throw "bad version: $Version" }
if ($Sequence -le 0) { throw 'sequence must be > 0' }
if ($ReleaseTag -notmatch [regex]::Escape($Version)) { throw "release tag must contain version $Version" }
if ($KeyId -notmatch '^[A-Za-z0-9._-]{1,32}$') { throw "bad key id: $KeyId" }
foreach ($f in $SetupPath, $PrivateKeyPath) {
    if (-not (Test-Path -LiteralPath $f -PathType Leaf)) { throw "missing file: $f" }
}

$setupName = 'ONYX-Installer-x64.exe'
if ((Split-Path $SetupPath -Leaf) -ne $setupName) { throw "setup must be named $setupName" }

$repoBase = 'https://github.com/Mamad-GZ/ONYX/releases/download/'

function New-Asset([string]$path, [string]$name) {
    $item = Get-Item -LiteralPath $path
    [ordered]@{
        name   = $name
        url    = $repoBase + $ReleaseTag + '/' + $name
        size   = [long]$item.Length
        sha256 = (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash.ToLowerInvariant()
    }
}

$setup = New-Asset $SetupPath $setupName

# Manifest without signature - these exact bytes are what gets signed.
$manifest = [ordered]@{
    schema   = 'onyx-release-manifest/1'
    version  = $Version
    sequence = $Sequence
    key_id   = $KeyId
    assets   = @($setup)
}
$manifestJson = $manifest | ConvertTo-Json -Depth 5 -Compress
$manifestBytes = (New-Object System.Text.UTF8Encoding($false)).GetBytes($manifestJson)

# RSACryptoServiceProvider: available in Windows PowerShell 5.1 (.NET Framework).
$rsa = New-Object System.Security.Cryptography.RSACryptoServiceProvider
try {
    $rsa.FromXmlString([IO.File]::ReadAllText((Resolve-Path -LiteralPath $PrivateKeyPath)))
    $sig = $rsa.SignData($manifestBytes, 'SHA256')
    $sigB64 = [Convert]::ToBase64String($sig)
} finally { $rsa.Dispose() }

# Build final JSON: manifest JSON with signature appended before the closing brace.
$finalJson = $manifestJson.Substring(0, $manifestJson.Length - 1) + ',"signature":"' + $sigB64 + '"}'
$finalBytes = (New-Object System.Text.UTF8Encoding($false)).GetBytes($finalJson)

$outDir = Split-Path -Parent $OutPath
if ($outDir) { New-Item $outDir -ItemType Directory -Force | Out-Null }
[IO.File]::WriteAllBytes($OutPath, $finalBytes)
Write-Host "Update manifest written: $OutPath (version=$Version sequence=$Sequence key=$KeyId)"
