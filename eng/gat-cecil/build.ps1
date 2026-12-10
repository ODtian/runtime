param(
    [string]$CecilSource,
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'
$runtimeRoot = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$buildRoot = Join-Path $runtimeRoot 'artifacts/obj/gat-cecil'
$feed = Join-Path $runtimeRoot 'artifacts/packages/gat-feed'
$revision = 'db6328285d32bd5904c91f8025f2a57684bac697'
$originalVersion = '0.11.5-preview.26568.119'
$patch = Join-Path $PSScriptRoot 'type-rules.patch'
New-Item -ItemType Directory -Path $buildRoot, $feed -Force | Out-Null

if (-not $CecilSource) {
    $patchHash = (Get-FileHash -LiteralPath $patch -Algorithm SHA256).Hash.Substring(0, 12)
    $CecilSource = Join-Path $buildRoot "source-$patchHash"
}

if (-not (Test-Path -LiteralPath (Join-Path $CecilSource '.git'))) {
    git init --quiet $CecilSource
    if ($LASTEXITCODE) { throw 'Could not initialize the Cecil source checkout.' }
    git -C $CecilSource fetch --quiet --no-tags --depth 1 https://github.com/dotnet/cecil.git $revision
    if ($LASTEXITCODE) { throw 'Could not fetch the pinned Cecil revision.' }
    git -C $CecilSource checkout --quiet --detach FETCH_HEAD
    if ($LASTEXITCODE) { throw 'Could not check out the pinned Cecil revision.' }
}

$CecilSource = (Resolve-Path -LiteralPath $CecilSource).Path
if ((git -C $CecilSource rev-parse HEAD) -ne $revision) {
    throw "The Cecil checkout must use revision $revision."
}

git -C $CecilSource apply --reverse --check $patch 2>$null
if ($LASTEXITCODE) {
    git -C $CecilSource apply --check $patch
    if ($LASTEXITCODE) { throw 'The Cecil checkout does not accept the TypeRule patch.' }
    git -C $CecilSource apply $patch
    if ($LASTEXITCODE) { throw 'Could not apply the TypeRule patch.' }
}

$nugetCache = (dotnet nuget locals global-packages --list | Select-Object -First 1) -replace '^.*?:\s+', ''
if ($LASTEXITCODE) { throw 'Could not locate the NuGet package cache.' }
$original = Join-Path $nugetCache "microsoft.dotnet.cecil/$originalVersion"
if (-not (Test-Path -LiteralPath (Join-Path $original 'lib/netstandard2.0/Mono.Cecil.Rocks.dll'))) {
    $bootstrap = Join-Path $buildRoot 'DownloadCecil.csproj'
    @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>netstandard2.0</TargetFramework></PropertyGroup>
  <ItemGroup><PackageReference Include="Microsoft.DotNet.Cecil" Version="$originalVersion" /></ItemGroup>
</Project>
"@ | Set-Content -LiteralPath $bootstrap -Encoding UTF8
    $cache = Join-Path $buildRoot 'packages'
    dotnet restore $bootstrap --packages $cache --configfile (Join-Path $runtimeRoot 'NuGet.config') -p:ImportDirectoryBuildProps=false -p:ImportDirectoryBuildTargets=false -p:NuGetAudit=false
    if ($LASTEXITCODE) { throw 'Could not restore the companion Cecil assemblies.' }
    $original = Join-Path $cache "microsoft.dotnet.cecil/$originalVersion"
}

$packArguments = @(
    (Join-Path $PSScriptRoot 'GatCecil.csproj'), '-c', $Configuration, '-o', $feed,
    "-p:CecilSourceRoot=$CecilSource", "-p:CecilOriginalPackage=$original",
    "-p:BaseOutputPath=$buildRoot/bin/", "-p:BaseIntermediateOutputPath=$buildRoot/obj/",
    '-p:ImportDirectoryBuildProps=false', '-p:ImportDirectoryBuildTargets=false', '-p:NuGetAudit=false'
)
dotnet pack @packArguments
if ($LASTEXITCODE) { throw 'Could not pack the TypeRule-aware Cecil assembly.' }
