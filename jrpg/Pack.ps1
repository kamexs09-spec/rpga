$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression,System.IO.Compression.FileSystem
$root = $PSScriptRoot
$target = Join-Path (Split-Path -Parent $root) ("Miren-Home-" + (Get-Date -Format 'yyyyMMdd-HHmmss') + '.zip')
$pack = [IO.Compression.ZipFile]::Open($target,[IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($entry in 'Assets','ProjectSettings','Packages','Tests','docs','Preview','Build\Windows','NEXT.md','REQUESTS.md','README.md','Pack.ps1','.gitignore') {
        $item = Join-Path $root $entry
        if (!(Test-Path -LiteralPath $item)) {continue}
        Get-ChildItem -LiteralPath $item -Recurse -Force -File | Where-Object {
            $_.Extension -notin '.log','.sav','.pdb' -and $_.FullName -notlike '*\Preview\*.png' -and
            ($_.Extension -ne '.exe' -or $_.FullName -like '*\Build\Windows\*' -or $_.FullName -like '*\Preview\Miren.exe')
        } | ForEach-Object {
            $name = 'jrpg/' + $_.FullName.Substring($root.Length+1).Replace('\','/')
            [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($pack,$_.FullName,$name)
        }
    }
} finally { $pack.Dispose() }
Get-Item -LiteralPath $target | Select-Object FullName,Length
