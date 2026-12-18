param()
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$version = '1.0.4402.50'
$cache = Join-Path $root '.deps'
$null = New-Item -ItemType Directory -Path $cache -Force
$archive = Join-Path $cache "microsoft.web.webview2.$version.nupkg"
$url = "https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/$version/microsoft.web.webview2.$version.nupkg"
Invoke-WebRequest -UseBasicParsing -Uri $url -OutFile $archive
Add-Type -AssemblyName System.IO.Compression.FileSystem
$z = [IO.Compression.ZipFile]::OpenRead($archive)
try {
    foreach ($name in @('Microsoft.Web.WebView2.Core.dll','Microsoft.Web.WebView2.Wpf.dll','WebView2Loader.dll')) {
        $entryPath = if ($name -eq 'WebView2Loader.dll') { "runtimes/win-x64/native/$name" } else { "lib/net462/$name" }
        $entry = $z.GetEntry($entryPath)
        if (!$entry) { throw "Missing NuGet entry: $entryPath" }
        [IO.Compression.ZipFileExtensions]::ExtractToFile($entry,(Join-Path $root $name),$true)
    }
} finally { $z.Dispose() }
& (Join-Path $PSScriptRoot 'build.ps1')
