# Local release, faster than the release workflow: tests, builds the single-file exe, the installer, its .sha256
# (the in-app updater's feed), the portable zip and the notes, then publishes the GitHub release and its tag
# v<Version> on the pushed HEAD. Unsigned, like the workflow while signing is off.
#   pwsh tools/release.ps1           # bump <Version> and add the CHANGELOG section, commit and push first
#   pwsh tools/release.ps1 -DryRun   # build everything into publish/, publish nothing
param([switch]$DryRun)
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot)
(Get-Process -Id $PID).PriorityClass = 'Idle'   # keep the PC usable while compiling; children inherit it

# Called after each native command (passing them through a function's @args mangles -p:Name=value).
function Assert-Exit([string]$what) { if ($LASTEXITCODE) { throw "$what failed ($LASTEXITCODE)" } }

$version = (Select-Xml -Path VoiceWithoutBorders/VoiceWithoutBorders.csproj -XPath '//Version' | Select-Object -First 1).Node.InnerText
$tag = "v$version"
$setup = "VoiceWithoutBorders-Setup-$version.exe"
$zipName = "VoiceWithoutBorders-$version-win-x64.zip"

$section = [regex]::Match((Get-Content CHANGELOG.md -Raw), "(?ms)^## $([regex]::Escape($version)) [^\n]*\n(.*?)(?=^## |\z)")
if (-not $section.Success) { throw "CHANGELOG.md has no '## $version — date' section." }

if (-not $DryRun) {
    if (git status --porcelain) { throw 'Uncommitted changes: commit and push first.' }
    git fetch -q origin; Assert-Exit git
    if ((git rev-parse HEAD) -ne (git rev-parse origin/main)) { throw 'HEAD is not origin/main: push first.' }
    gh release view $tag *> $null
    if ($LASTEXITCODE -eq 0) { throw "Release $tag already exists." }
}

dotnet test VoiceWithoutBorders.slnx -c Release; Assert-Exit tests
dotnet publish VoiceWithoutBorders/VoiceWithoutBorders.csproj -c Release -r win-x64 --self-contained `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true `
    -p:DebugType=none -o publish/win-x64
Assert-Exit publish

$iscc = @("$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe", "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
          "$env:ProgramFiles\Inno Setup 6\ISCC.exe") | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) { throw 'Inno Setup 6 (ISCC.exe) not found.' }
& $iscc /Q installer\VoiceWithoutBorders.iss; Assert-Exit ISCC

$zip = "publish/$zipName"
Compress-Archive -Path publish/win-x64/VoiceWithoutBorders.exe, LICENSE -DestinationPath $zip -CompressionLevel Optimal -Force
$sha = (Get-FileHash $zip -Algorithm SHA256).Hash.ToLower()
$setupSha = (Get-FileHash "publish/$setup" -Algorithm SHA256).Hash.ToLower()
# The updater refuses a release without this file.
Set-Content -Path "publish/$setup.sha256" -Value "$setupSha  $setup" -NoNewline

(Get-Content .github/release-template.md -Raw).
    Replace('{{VERSION}}', $version).
    Replace('{{ZIP}}', $zipName).
    Replace('{{SETUP}}', $setup).
    Replace('{{SETUP_SHA256}}', $setupSha).
    Replace('{{SIGNING_NOTE}}', 'It is not code-signed yet, so SmartScreen may ask: **More info → Run anyway**.').
    Replace('{{CHANGES}}', $section.Groups[1].Value.Trim()).
    Replace('{{SHA256}}', $sha) | Set-Content publish/release-notes.md

if ($DryRun) { "Dry run: publish/$setup, publish/$setup.sha256, $zip, publish/release-notes.md"; return }

gh release create $tag "publish/$setup" "publish/$setup.sha256" $zip --target (git rev-parse HEAD) `
    --title "Voice Without Borders $version" --notes-file publish/release-notes.md
Assert-Exit 'gh release create'
git fetch -q --tags origin
