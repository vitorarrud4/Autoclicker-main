@echo off
echo Compilando GSAutoClicker.cs usando o compilador nativo do Windows...
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /win32icon:icon.ico /out:GSAutoClicker.exe /optimize+ GSAutoClicker.cs
if %ERRORLEVEL% EQU 0 (
    echo Compilado com sucesso! Arquivo gerado: GSAutoClicker.exe
) else (
    echo Erro ao compilar.
)
pause
