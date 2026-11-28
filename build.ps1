<#
.SYNOPSIS
    Builds, tests, publishes and tags a StellarisAssistant release.

.DESCRIPTION
    Version = <StellarisVersion>.<build>, e.g. 4.6.0.1.
      - StellarisVersion comes from Directory.Build.props.
      - The build number comes from git tags: one higher than the highest v<StellarisVersion>.N tag.
        If HEAD already carries a tag for this StellarisVersion, that version is rebuilt as-is.

    Steps: check git state, build, test, publish the App to artifacts\, optionally copy to a
    deploy folder, then tag the commit (local tag only; push it yourself).

    A build from a working tree with uncommitted changes is allowed but is versioned
    <StellarisVersion>.0-dev and is never tagged.

.PARAMETER DeployPath
    Optional folder to copy the published app into (e.g. E:\Apps\StellarisAssistant).

.PARAMETER Configuration
    Build configuration. Default: Release.

.PARAMETER SkipTests
    Skip dotnet test.

.PARAMETER NoTag
    Build and publish without creating the git tag.

.EXAMPLE
    .\build.ps1
.EXAMPLE
    .\build.ps1 -DeployPath E:\Apps\StellarisAssistant
#>
[CmdletBinding()]
param(
    [string]$DeployPath,
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release',
    [switch]$SkipTests,
    [switch]$NoTag
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
Set-Location $PSScriptRoot

$Solution   = Join-Path $PSScriptRoot 'StellarisAssistant.slnx'
$AppProject = Join-Path $PSScriptRoot 'StellarisAssistant.App\StellarisAssistant.App.csproj'
$AppExeName = 'StellarisAssistant.App.exe'

function Write-Step([string]$Message) {
    Write-Host ""
    Write-Host "==> $Message" -ForegroundColor Cyan
}

function Invoke-Native {
    param([string]$File, [string[]]$Arguments)
    & $File @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "'$File $($Arguments -join ' ')' failed with exit code $LASTEXITCODE."
    }
}

# --- Versions ---------------------------------------------------------------

Write-Step 'Working out the version'

[xml]$props = Get-Content (Join-Path $PSScriptRoot 'Directory.Build.props')
$node = $props.SelectSingleNode('//StellarisVersion')
$stellarisVersion = if ($node) { $node.InnerText.Trim() } else { $null }
if (-not $stellarisVersion -or $stellarisVersion -notmatch '^\d+\.\d+\.\d+$') {
    throw "StellarisVersion in Directory.Build.props must look like 4.6.0 (found '$stellarisVersion')."
}

# Windows PowerShell 5.1 turns native stderr into errors under 'Stop', so relax it for these probes.
$ErrorActionPreference = 'Continue'
git rev-parse --is-inside-work-tree 2>&1 | Out-Null
$isRepo = $LASTEXITCODE -eq 0
git rev-parse --verify HEAD 2>&1 | Out-Null
$hasCommits = $LASTEXITCODE -eq 0
$ErrorActionPreference = 'Stop'

if (-not $isRepo)     { throw 'Not a git repository.' }
if (-not $hasCommits) { throw 'The repository has no commits yet. Commit first so the build can be tagged.' }

$commit = (git rev-parse --short HEAD).Trim()
$dirty  = [bool](git status --porcelain)

$tagPattern = "v$stellarisVersion.*"
$escaped    = [regex]::Escape("v$stellarisVersion.")

# Highest existing build number for this StellarisVersion.
$builds = @(git tag --list $tagPattern |
    Where-Object { $_ -match "^$escaped(\d+)$" } |
    ForEach-Object { [int]$Matches[1] })
$highest = if ($builds.Count -gt 0) { ($builds | Measure-Object -Maximum).Maximum } else { 0 }

# Is HEAD already tagged for this StellarisVersion?
$headTag = @(git tag --points-at HEAD --list $tagPattern |
    Where-Object { $_ -match "^$escaped(\d+)$" }) | Select-Object -First 1

$createTag = $false
if ($dirty) {
    $version       = "$stellarisVersion.0"
    $informational = "$stellarisVersion.0-dev+$commit"
    Write-Warning 'Uncommitted changes: building a -dev version that will not be tagged.'
}
elseif ($headTag) {
    $version       = $headTag.Substring(1)
    $informational = "$version+$commit"
    Write-Host "HEAD is already tagged $headTag; rebuilding that version."
}
else {
    $version       = "$stellarisVersion.$($highest + 1)"
    $informational = "$version+$commit"
    $createTag     = -not $NoTag
}

Write-Host "Stellaris version : $stellarisVersion"
Write-Host "Assistant version : $version ($informational)"

$msbuildVersionArgs = @(
    "-p:Version=$version",
    "-p:InformationalVersion=$informational",
    '-p:IncludeSourceRevisionInInformationalVersion=false'
)

# --- Build and test -----------------------------------------------------------

Write-Step "Restoring and building ($Configuration)"
Invoke-Native dotnet (@('build', $Solution, '-c', $Configuration, '-nologo') + $msbuildVersionArgs)

if (-not $SkipTests) {
    Write-Step 'Running tests'
    Invoke-Native dotnet (@('test', $Solution, '-c', $Configuration, '--no-build', '-nologo') + $msbuildVersionArgs)
}
else {
    Write-Warning 'Skipping tests.'
}

# --- Publish ------------------------------------------------------------------

$publishDir = Join-Path $PSScriptRoot "artifacts\StellarisAssistant-$version"
Write-Step "Publishing to $publishDir"
if (Test-Path $publishDir) { Remove-Item $publishDir -Recurse -Force }

Invoke-Native dotnet (@(
    'publish', $AppProject,
    '-c', $Configuration,
    '-r', 'win-x64',
    '--self-contained', 'false',
    '-o', $publishDir,
    '-nologo'
) + $msbuildVersionArgs)

# --- Deploy -------------------------------------------------------------------

if ($DeployPath) {
    Write-Step "Deploying to $DeployPath"

    $deployFull = [IO.Path]::GetFullPath($DeployPath)
    $running = @(Get-Process -Name ([IO.Path]::GetFileNameWithoutExtension($AppExeName)) -ErrorAction SilentlyContinue |
        Where-Object { $_.Path -and $_.Path.StartsWith($deployFull, [StringComparison]::OrdinalIgnoreCase) })
    if ($running.Count -gt 0) {
        throw "Stellaris Assistant is running from $DeployPath. Close it and run the build again."
    }

    New-Item -ItemType Directory -Path $DeployPath -Force | Out-Null
    Copy-Item -Path (Join-Path $publishDir '*') -Destination $DeployPath -Recurse -Force
    Write-Host "Copied $version to $DeployPath"
}

# --- Tag ----------------------------------------------------------------------

if ($createTag) {
    Write-Step "Tagging $commit as v$version"
    Invoke-Native git @('tag', '-a', "v$version", '-m', "StellarisAssistant $version (Stellaris $stellarisVersion)")
    Write-Host "Created local tag v$version. Push it with: git push origin v$version"
}
elseif ($NoTag -and -not $dirty -and -not $headTag) {
    Write-Host 'Skipped tagging (-NoTag).'
}

Write-Step "Done: StellarisAssistant $version"
