$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression,System.IO.Compression.FileSystem
$root = $PSScriptRoot
$parent = 'C:\workspace\Miren-Backups'
[void][IO.Directory]::CreateDirectory($parent)
$now = Get-Date
$stamp = $now.ToString('yyyyMMdd-HHmmss')
$cutoff = $now.Date.AddDays(-6).ToString('yyyyMMdd-HHmmss')
$target = Join-Path $parent "Miren-Home-$stamp.zip"
$partial = "$target.partial"

function Test-MirenArchive([string]$path, [switch]$FullRead) {
    $zip = [IO.Compression.ZipFile]::OpenRead($path)
    try {
        foreach ($name in 'jrpg/NEXT.md','jrpg/Assets/Scripts/Chronicle.cs','jrpg/ProjectSettings/ProjectVersion.txt','jrpg/Packages/manifest.json','jrpg/Assets/Scenes/Miren.unity') {
            if ($zip.GetEntry($name).Length -le 0) { return $false }
        }
        if ($FullRead) {
            foreach ($entry in $zip.Entries) {
                $stream = $entry.Open()
                try { $stream.CopyTo([IO.Stream]::Null) } finally { $stream.Dispose() }
            }
        }
        return $true
    } finally { $zip.Dispose() }
}

$previous = @(Get-ChildItem -LiteralPath $parent -File | Where-Object {
    $_.Name -match '^Miren-Home-[0-9]{8}-[0-9]{6}\.zip$' -and
    -not ($_.Attributes -band [IO.FileAttributes]::ReparsePoint)
} | Sort-Object { $_.BaseName.Substring($_.BaseName.Length-15) } -Descending)
if ($previous.Count -and $previous[0].BaseName.Substring($previous[0].BaseName.Length-15) -ge $stamp) {
    throw 'Backup timestamp must be newer than the last archive.'
}

$zip = [IO.Compression.ZipFile]::Open($partial,[IO.Compression.ZipArchiveMode]::Create)
try {
    try {
        foreach ($item in 'Assets','ProjectSettings','Packages','Tests','docs','Preview','NEXT.md','REQUESTS.md','README.md','Pack.ps1','.gitignore') {
            $path = Join-Path $root $item
            Get-ChildItem -LiteralPath $path -Recurse -Force -File | Where-Object {
                $_.Extension -notin '.log','.sav','.pdb' -and $_.FullName -notlike '*\Preview\*.png' -and
                $_.Extension -ne '.exe'
            } | ForEach-Object {
                $name = 'jrpg/' + $_.FullName.Substring($root.Length+1).Replace('\','/')
                [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,$_.FullName,$name)
            }
        }
    } finally { $zip.Dispose() }
    if (!(Test-MirenArchive $partial -FullRead)) { throw 'New backup failed validation.' }
    [IO.File]::Move($partial,$target)
} finally {
    if (Test-Path -LiteralPath $partial) { Remove-Item -LiteralPath $partial }
}
if ($previous.Count) {
    if (!(Test-MirenArchive $previous[0].FullName -FullRead)) { throw 'Previous backup failed validation. Cleanup skipped.' }
    foreach ($file in ($previous | Where-Object { $_.BaseName.Substring(11) -lt $cutoff })) {
        if (Test-MirenArchive $file.FullName) {
            Remove-Item -LiteralPath $file.FullName
            Write-Output "Removed $($file.Name)"
        }
    }
}
Get-Item -LiteralPath $target | Select-Object FullName,Length
