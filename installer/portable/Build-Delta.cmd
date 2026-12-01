@echo off
setlocal
"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:exe /platform:x64 /optimize+ /codepage:65001 /r:System.IO.Compression.dll /out:"%~1\DeltaTool.exe" "%~dp0DeltaPatch.cs" "%~dp0DeltaTool.cs"
exit /b %errorlevel%
