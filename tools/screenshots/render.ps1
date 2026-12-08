# Renders the Microsoft Store slides (publish\store-screenshots\<lang>\) and the README/docs tabs (docs\screenshots\).
# Builds tools\screenshots, which shows the app's real tabs in an off-screen window with fake services:
# no audio device, socket or settings file is touched. Slide text: tools\screenshots\text.json.
$ErrorActionPreference = 'Stop'
$root = Split-Path (Split-Path $PSScriptRoot)
dotnet build "$PSScriptRoot\Shots.csproj" -c Release -v q -nologo -o "$root\publish\shots-tool"
if ($LASTEXITCODE) { throw "build failed ($LASTEXITCODE)" }
$exe = "$root\publish\shots-tool\Shots.exe"
foreach ($lang in 'en', 'ar', 'zh-Hans', 'fr', 'ru', 'es') {
    & $exe $lang "$root\publish\store-screenshots\$lang" store
    if ($LASTEXITCODE) { throw "$lang failed" }
}
$docs = "$root\publish\shots-docs"
& $exe en $docs docs
if ($LASTEXITCODE) { throw 'docs failed' }
foreach ($name in 'stream-tab', 'connection-tab', 'devices-tab', 'hotkeys-tab', 'overlay') { Copy-Item "$docs\$name.png" "$root\docs\screenshots\" }
