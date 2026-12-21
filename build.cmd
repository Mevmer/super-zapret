@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /codepage:65001 /win32icon:bolt.ico /out:super-zapret.exe gui.cs core.cs hashes.cs
exit /b %errorlevel%
