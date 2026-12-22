' Hidden launcher for the ONYX Telegram pairing relay (no console window).
Set sh = CreateObject("WScript.Shell")
dir = Left(WScript.ScriptFullName, InStrRev(WScript.ScriptFullName, "\"))
sh.CurrentDirectory = dir
sh.Run """" & dir & "OnyxTelegramRelay.exe""", 0, False
