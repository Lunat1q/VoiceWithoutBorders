# Builds the Microsoft Store package: publish\VoiceWithoutBorders-<version>.msix, version from the csproj.
# Unsigned on purpose: upload it to Partner Center, which signs it. (It will not install locally as it is.)
# Needs the Windows 10/11 SDK (makeappx, makepri). Usage, from the repo root: pwsh packaging\build-msix.ps1
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$sdk = Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin\10.*\x64\makeappx.exe" |
    Sort-Object { [version]$_.Directory.Parent.Name } | Select-Object -Last 1 -ExpandProperty DirectoryName
if (-not $sdk) { throw 'Windows SDK not found (makeappx.exe).' }

$version = (Select-Xml -Path "$root\VoiceWithoutBorders\VoiceWithoutBorders.csproj" -XPath '//Version').Node.InnerText
$manifest = (Get-Content "$PSScriptRoot\AppxManifest.xml" -Raw).Replace('Version="0.0.0.0"', "Version=""$version.0""")
if ($manifest.Contains('REPLACE')) { Write-Warning 'AppxManifest.xml still has placeholder identity values: Partner Center will refuse this package.' }

$out = "$root\publish"
$layout = "$out\msix\layout"
$pri = "$out\msix\pri"   # makepri indexes only the logos and Strings, not every dll in the layout
Remove-Item "$out\msix" -Recurse -Force -ErrorAction SilentlyContinue

# Not single-file: in a package the files are installed as they are, nothing to extract.
dotnet publish "$root\VoiceWithoutBorders\VoiceWithoutBorders.csproj" -c Release -r win-x64 --self-contained -p:DebugType=none -o $layout
if ($LASTEXITCODE) { throw "dotnet publish failed ($LASTEXITCODE)" }
Copy-Item "$root\LICENSE" $layout

New-Item -ItemType Directory $pri | Out-Null
Copy-Item "$PSScriptRoot\Images" "$pri\Images" -Recurse
Copy-Item "$PSScriptRoot\Strings" "$pri\Strings" -Recurse   # the description in each language (ms-resource:Description)
Set-Content "$pri\AppxManifest.xml" $manifest -Encoding utf8
& "$sdk\makepri.exe" createconfig /cf "$out\msix\priconfig.xml" /dq en-US /pv 10.0.0 /o
if ($LASTEXITCODE) { throw "makepri createconfig failed ($LASTEXITCODE)" }
# One resources.pri: the default splits scales out for resource packages, which a single .msix does not have.
$config = [xml](Get-Content "$out\msix\priconfig.xml")
[void]$config.resources.RemoveChild($config.resources.packaging)
$config.Save("$out\msix\priconfig.xml")
& "$sdk\makepri.exe" new /pr $pri /cf "$out\msix\priconfig.xml" /mn "$pri\AppxManifest.xml" /of "$layout\resources.pri" /o
if ($LASTEXITCODE) { throw "makepri new failed ($LASTEXITCODE)" }
Copy-Item "$pri\Images", "$pri\AppxManifest.xml" $layout -Recurse

$msix = "$out\VoiceWithoutBorders-$version.msix"
& "$sdk\makeappx.exe" pack /d $layout /p $msix /o
if ($LASTEXITCODE) { throw "makeappx failed ($LASTEXITCODE)" }
"Built $msix"
