# Creates the "ONYX Telegram Relay" logon task. Run elevated (setup does this).
# Self-locating: expects tg-relay-launch.vbs next to this script.
# -NoStart: register only, do not start the task (the app starts the relay itself).
param([switch]$NoStart)
$ErrorActionPreference = "Stop"
try {
  $vbs = Join-Path $PSScriptRoot "tg-relay-launch.vbs"
  if (-not (Test-Path $vbs)) { Write-Output "vbs missing: $vbs"; exit 1 }
  $action = New-ScheduledTaskAction -Execute "wscript.exe" -Argument ('"' + $vbs + '"')
  $trigger = New-ScheduledTaskTrigger -AtLogOn
  $settings = New-ScheduledTaskSettingsSet -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -StartWhenAvailable -ExecutionTimeLimit ([TimeSpan]::Zero) -Hidden
  Register-ScheduledTask -TaskName "ONYX Telegram Relay" -Action $action -Trigger $trigger -Settings $settings -Force | Out-Null
  if (-not $NoStart) {
    # start it right away
    Start-ScheduledTask -TaskName "ONYX Telegram Relay"
  }
  Write-Output "relay task registered"
} catch {
  Write-Output ("relay task FAILED: " + $_.Exception.Message)
  exit 1
}
