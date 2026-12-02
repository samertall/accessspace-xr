# Prepares an isolated copy of the official OS 6 template. No installs, licensing or emulator changes.
[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Destination
)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$destinationFull = [System.IO.Path]::GetFullPath($Destination)
if (Test-Path -LiteralPath $destinationFull) { throw 'Destination must not already exist. Choose a new empty project path.' }
if (-not (Get-Command git -ErrorAction SilentlyContinue)) { throw 'Git is required.' }
$templateRevision = 'efae9a630179730a8b3bd52aaa3e569f7b19a23d'
$temp = Join-Path ([System.IO.Path]::GetTempPath()) ("accessspace-template-" + [Guid]::NewGuid().ToString('N'))
function Run-Git {
    & git @args
    if ($LASTEXITCODE -ne 0) { throw "Git failed (exit $LASTEXITCODE)" }
}
try {
    Run-Git clone --no-checkout https://github.com/Pico-Developer/PICO-Unity-Project-Templates.git $temp
    Run-Git -C $temp checkout --detach $templateRevision
    $template = Join-Path $temp 'PICOXR'
    foreach ($path in @('Assets/Scenes/SampleScene.unity','Packages/manifest.json','ProjectSettings/EditorBuildSettings.asset')) {
        if (-not (Test-Path (Join-Path $template $path))) { throw "Expected official template file missing: $path" }
    }
    $manifest = Get-Content (Join-Path $template 'Packages/manifest.json') -Raw | ConvertFrom-Json
    if (-not $manifest.dependencies.'com.bytedance.pico.xr') { throw 'OS 6 XR dependency missing.' }
    if ($manifest.dependencies.'com.unity.xr.picoxr') { throw 'Legacy SDK detected.' }
    New-Item -ItemType Directory -Path $destinationFull | Out-Null
    foreach ($folder in @('Assets','Packages','ProjectSettings')) {
        Copy-Item -LiteralPath (Join-Path $template $folder) -Destination $destinationFull -Recurse
    }
    $overlay = Join-Path $destinationFull 'Assets/AccessSpace'
    if (Test-Path -LiteralPath $overlay) { throw 'Overlay destination unexpectedly exists.' }
    Copy-Item -LiteralPath (Join-Path $root 'unity/Assets/AccessSpace') -Destination $overlay -Recurse
    @{
        template='https://github.com/Pico-Developer/PICO-Unity-Project-Templates'
        templateRevision=$templateRevision
        scene='Assets/Scenes/SampleScene.unity'
        nativeValidation='NOT RUN'
    } | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $destinationFull 'accessspace-source.json') -Encoding UTF8
    Write-Host "Prepared project: $destinationFull"
    Write-Host 'Open with the officially resolved compatible Unity Editor (program guide specifies 6000.6), import/upgrade, test SDK template, then build the AccessSpace scene.'
} finally {
    if (Test-Path -LiteralPath $temp) { Remove-Item -LiteralPath $temp -Recurse -Force }
}
