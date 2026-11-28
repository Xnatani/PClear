@echo off
setlocal
cd /d "%~dp0"

set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe

set RES=
if exist qr.png (set RES=%RES% /resource:qr.png,qr.png) else (echo [aviso] qr.png nao encontrado - o QR do suporte nao vai aparecer.)
if exist logo.png (set RES=%RES% /resource:logo.png,logo.png) else (echo [aviso] logo.png nao encontrado - a imagem do rodape nao vai aparecer.)

set ICO=
if exist icone.ico (set ICO=/win32icon:icone.ico) else (echo [aviso] icone.ico nao encontrado - o exe usara o icone padrao.)

"%CSC%" /nologo /codepage:65001 /platform:anycpu /target:winexe /out:LimpaImpressoras.exe /win32manifest:admin.manifest %ICO% /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.ServiceProcess.dll /r:System.Management.dll %RES% LimpaImpressoras.cs

echo.
if exist LimpaImpressoras.exe (echo LimpaImpressoras.exe criado com sucesso!) else (echo Falha na compilacao. Copie a mensagem de erro acima.)
pause
