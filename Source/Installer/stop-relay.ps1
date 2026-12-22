$ErrorActionPreference = "SilentlyContinue"
# Stop the Telegram relay before an install/upgrade so its files are not locked
Stop-ScheduledTask -TaskName 'ONYX Telegram Relay'
Disable-ScheduledTask -TaskName 'ONYX Telegram Relay'
Get-Process OnyxTelegramRelay | Stop-Process -Force
Get-CimInstance Win32_Process -Filter "Name='wscript.exe'" |
  Where-Object { $_.CommandLine -match 'tg-relay-launch' } |
  ForEach-Object { Stop-Process -Id $_.ProcessId -Force }
Start-Sleep -Milliseconds 800
