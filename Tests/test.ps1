param(
    [switch]$Live,
    [string]$FeedUrl = ""
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$outDir = Join-Path $root "Tests\bin"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$exe = Join-Path $outDir "TestAPOD.exe"
& $csc /nologo /target:exe /platform:anycpu /out:$exe `
    /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll `
    /reference:System.Xml.dll /reference:System.Xml.Linq.dll `
    (Join-Path $root "Source\APODDownloader.cs") `
    (Join-Path $root "Source\directions.cs") `
    (Join-Path $root "Tests\TestAPOD.cs")
if ($LASTEXITCODE -ne 0) { throw "Test compilation failed." }
if (-not $Live -and [string]::IsNullOrEmpty($FeedUrl)) {
    Write-Host "Compiled $exe. Run with -Live or -FeedUrl to exercise the downloader."
    exit 0
}
if ([string]::IsNullOrEmpty($FeedUrl)) {
    & $exe
} else {
    & $exe $FeedUrl
}
exit $LASTEXITCODE
