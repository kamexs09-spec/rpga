param([string] $Compiler)
$ErrorActionPreference = 'Stop'

if (-not $Compiler) {
    $Compiler = Get-ChildItem -File -Path "$env:ProgramFiles\JetBrains\JetBrains Rider*\tools\MSBuild\Current\Bin\Roslyn\csc.exe" |
        Sort-Object LastWriteTime -Descending | Select-Object -First 1 -ExpandProperty FullName
}
if (-not $Compiler) { throw 'Specify the Roslyn compiler path with -Compiler C:\path\to\csc.exe' }

$assets = Join-Path $PSScriptRoot '..\Assets'
$output = Join-Path $PSScriptRoot 'Miren.exe'
$sources = Get-ChildItem -LiteralPath (Join-Path $assets 'Scripts') -File -Filter '*.cs' |
    Where-Object Name -ne 'ChronicleHost.cs' | Select-Object -ExpandProperty FullName
$images = Get-ChildItem -LiteralPath (Join-Path $assets 'Resources') -File -Filter '*.png' |
    ForEach-Object { "/resource:$($_.FullName),$($_.Name)" }
if (-not $images) { throw 'No PNG backgrounds found in Assets/Resources.' }

$flags = '/nologo', '/langversion:7.3', '/codepage:65001', '/target:winexe', '/optimize+', '/platform:x64',
    '/deterministic', '/r:System.Windows.Forms.dll', '/r:System.Drawing.dll', '/main:WindowsHost', "/out:$output"
& $Compiler @flags (Join-Path $PSScriptRoot 'WindowsHost.cs') @sources @images
if ($LASTEXITCODE -ne 0) { throw "Preview compilation failed ($LASTEXITCODE)." }
Write-Output $output
