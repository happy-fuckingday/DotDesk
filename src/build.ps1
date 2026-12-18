$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$speech = Get-ChildItem "$env:WINDIR\Microsoft.NET\assembly\GAC_MSIL\System.Speech" -Filter System.Speech.dll -Recurse | Select-Object -First 1
if (!$speech) {throw "System.Speech is missing"}
Push-Location -LiteralPath $root
try {
    & "$framework\csc.exe" /nologo /target:winexe /platform:x64 /codepage:65001 /optimize+ /out:DotDesk.exe /resource:src\pill.js,pill.js /resource:assets\lab-dot-atlas.png,lab-dot-atlas.png /resource:assets\lab-dot-cross.png,lab-dot-cross.png "/r:$framework\WPF\WindowsBase.dll" "/r:$framework\WPF\PresentationFramework.dll" "/r:$framework\WPF\PresentationCore.dll" "/r:$framework\System.Xaml.dll" "/r:$($speech.FullName)" /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Web.Extensions.dll /r:Microsoft.Web.WebView2.Core.dll /r:Microsoft.Web.WebView2.Wpf.dll src\Pet.cs src\Motion.cs src\Tray.cs src\Setup.cs src\Roam.cs src\Checks.cs
    if ($LASTEXITCODE -ne 0) {throw "Build failed"}
} finally { Pop-Location }
