param(
    [switch] $Install,
    [string] $OniManagedDir = 'E:\steam\steamapps\common\OxygenNotIncluded\OxygenNotIncluded_Data\Managed',
    [string] $InstallDir = 'C:\Users\ASUS\Documents\Klei\OxygenNotIncluded\mods\Dev\IsolationLock'
)

$ErrorActionPreference = 'Stop'
$projectRoot = [IO.Path]::GetFullPath((Split-Path -Parent $PSScriptRoot))
$stageRoot = [IO.Path]::GetFullPath((Join-Path $projectRoot 'build\package\IsolationLock'))
$distRoot = [IO.Path]::GetFullPath((Join-Path $projectRoot 'dist'))
$zipPath = [IO.Path]::GetFullPath((Join-Path $distRoot 'IsolationLock.zip'))

if (-not $stageRoot.StartsWith($projectRoot, [StringComparison]::OrdinalIgnoreCase)) {
    throw "Unsafe staging path: $stageRoot"
}

dotnet run --project (Join-Path $projectRoot 'tests\IsolationLock.Tests\IsolationLock.Tests.csproj') -c Release
dotnet build (Join-Path $projectRoot 'src\IsolationLock\IsolationLock.csproj') -c Release -p:OniManagedDir="$OniManagedDir"

if (Test-Path -LiteralPath $stageRoot) {
    Remove-Item -LiteralPath $stageRoot -Recurse -Force
}
[IO.Directory]::CreateDirectory($stageRoot) | Out-Null
[IO.Directory]::CreateDirectory($distRoot) | Out-Null

Copy-Item -LiteralPath (Join-Path $projectRoot 'src\IsolationLock\bin\Release\netstandard2.1\IsolationLock.dll') -Destination $stageRoot
Copy-Item -LiteralPath (Join-Path $projectRoot 'mod\mod.yaml') -Destination $stageRoot
Copy-Item -LiteralPath (Join-Path $projectRoot 'mod\mod_info.yaml') -Destination $stageRoot
Copy-Item -LiteralPath (Join-Path $projectRoot 'README.md') -Destination $stageRoot
Copy-Item -LiteralPath (Join-Path $projectRoot 'LICENSE') -Destination $stageRoot
Copy-Item -LiteralPath (Join-Path $projectRoot 'THIRD_PARTY_NOTICES.md') -Destination $stageRoot
Copy-Item -LiteralPath (Join-Path $projectRoot 'assets\preview.png') -Destination $stageRoot
Copy-Item -LiteralPath (Join-Path $projectRoot 'docs\RELEASE_NOTES_0.1.0.md') -Destination $stageRoot

$translationTarget = Join-Path $stageRoot 'translations'
$animationTarget = Join-Path $stageRoot 'anim\assets\isolockx'
[IO.Directory]::CreateDirectory($translationTarget) | Out-Null
[IO.Directory]::CreateDirectory($animationTarget) | Out-Null
Copy-Item -LiteralPath (Join-Path $projectRoot 'mod\translations\en.po') -Destination $translationTarget
Copy-Item -LiteralPath (Join-Path $projectRoot 'mod\translations\zh.po') -Destination $translationTarget
Copy-Item -LiteralPath (Join-Path $projectRoot 'mod\translations\zh_klei.po') -Destination $translationTarget
Copy-Item -LiteralPath (Join-Path $projectRoot 'assets\generated\isolockx_anim.bytes') -Destination $animationTarget
Copy-Item -LiteralPath (Join-Path $projectRoot 'assets\generated\isolockx_build.bytes') -Destination $animationTarget
Copy-Item -LiteralPath (Join-Path $projectRoot 'assets\generated\isolockx.png') -Destination $animationTarget

$forbiddenAssemblies = @(
    '0Harmony.dll',
    'Assembly-CSharp.dll',
    'Assembly-CSharp-firstpass.dll',
    'UnityEngine.dll',
    'UnityEngine.CoreModule.dll',
    'UnityEngine.UI.dll'
)
foreach ($assemblyName in $forbiddenAssemblies) {
    if (Test-Path -LiteralPath (Join-Path $stageRoot $assemblyName)) {
        throw "Game/runtime assembly must not be bundled: $assemblyName"
    }
}
Write-Output 'Verified: no game or runtime assemblies are bundled.'

if (Test-Path -LiteralPath $zipPath) {
    Remove-Item -LiteralPath $zipPath -Force
}
Compress-Archive -Path (Join-Path $stageRoot '*') -DestinationPath $zipPath -CompressionLevel Optimal

if ($Install) {
    $resolvedInstall = [IO.Path]::GetFullPath($InstallDir)
    $modsRoot = [IO.Path]::GetFullPath('C:\Users\ASUS\Documents\Klei\OxygenNotIncluded\mods')
    if (-not $resolvedInstall.StartsWith($modsRoot, [StringComparison]::OrdinalIgnoreCase)) {
        throw "Unsafe install path: $resolvedInstall"
    }
    if (Test-Path -LiteralPath $resolvedInstall) {
        Remove-Item -LiteralPath $resolvedInstall -Recurse -Force
    }
    [IO.Directory]::CreateDirectory($resolvedInstall) | Out-Null
    Copy-Item -Path (Join-Path $stageRoot '*') -Destination $resolvedInstall -Recurse
    Write-Output "Installed: $resolvedInstall"
}

Write-Output "Package: $zipPath"
