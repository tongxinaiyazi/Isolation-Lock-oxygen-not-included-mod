param(
    [Parameter(Mandatory = $true)]
    [string] $AnimPath,
    [Parameter(Mandatory = $true)]
    [int] $ElementCount,
    [Parameter(Mandatory = $true)]
    [int] $FrameCount
)

$ErrorActionPreference = 'Stop'
$target = [IO.Path]::GetFullPath($AnimPath)
$bytes = [IO.File]::ReadAllBytes($target)
if ($bytes.Length -lt 20 -or [Text.Encoding]::ASCII.GetString($bytes, 0, 4) -ne 'ANIM') {
    throw "Not a KAnim animation file: $target"
}

[BitConverter]::GetBytes($ElementCount).CopyTo($bytes, 8)
[BitConverter]::GetBytes($FrameCount).CopyTo($bytes, 12)
[IO.File]::WriteAllBytes($target, $bytes)
Write-Output $target
