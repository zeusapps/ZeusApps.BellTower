#Requires -Version 7.4
<#
.SYNOPSIS
Installs a local Bell Tower development build, or selects an installed version, through the product's own update commands.

.DESCRIPTION
  Switch  (default) Takes the newest package under artifacts/dev-builds/ (or -Package), refuses a stale build, and runs `bell-tower update --from <zip>`.
  Use     Runs `bell-tower use <Version>` to select any installed version, newer or older. It is also how you return to the stable release after a Switch.

Both commands wait for the transaction to finish, print its outcome and fail unless the version is active. The transaction stops only the Bell Tower tray, never agent
sessions, and does not touch provider configuration. Older payloads are removed by the tray's automatic cleanup. The selected version's own bell-tower runs these commands,
so it must already support `update --from` and `use`.
Defaults point at the real per-user installation: run Switch and Use there only with the maintainer's explicit authorization.
#>
param(
    [ValidateSet('Switch', 'Use')][string]$Action = 'Switch',
    [string]$Package,
    [string]$Version,
    [string]$InstallationRoot = (Join-Path $env:LOCALAPPDATA 'Programs\ZeusApps.BellTower'),
    [string]$DataDirectory = (Join-Path $env:LOCALAPPDATA 'ZeusApps.BellTower'),
    [switch]$AllowStaleBuild
)
$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$launcher = Join-Path $InstallationRoot 'bell-tower.exe'
if (!(Test-Path -LiteralPath $launcher)) { throw "No installation at $InstallationRoot." }

# The restarted tray inherits this command's output handles, so they go to files: a pipe would stay open until the tray exits.
function Invoke-BellTower([string[]]$Arguments) {
    $out = New-TemporaryFile
    $err = New-TemporaryFile
    try {
        $quoted = (@('--data-dir', $DataDirectory) + $Arguments | ForEach-Object { '"' + $_ + '"' }) -join ' '
        $process = Start-Process -FilePath $launcher -ArgumentList $quoted -NoNewWindow -PassThru -RedirectStandardOutput $out -RedirectStandardError $err
        $null = $process.Handle
        $process.WaitForExit()
        Get-Content -LiteralPath $out
        if ($process.ExitCode -ne 0) { throw "bell-tower $($Arguments -join ' ') failed (exit $($process.ExitCode)): $(Get-Content -LiteralPath $err -Raw)" }
    } finally { Remove-Item -LiteralPath $out, $err -ErrorAction SilentlyContinue }
}

switch ($Action) {
    'Switch' {
        if (!$Package) {
            $newest = Get-ChildItem -LiteralPath (Join-Path $repo 'artifacts/dev-builds') -Filter 'bell-tower-*-win-x64.zip' -File -ErrorAction SilentlyContinue | Sort-Object LastWriteTimeUtc -Descending | Select-Object -First 1
            if (!$newest) { throw 'No dev package found under artifacts/dev-builds/. Run scripts/package.ps1 -Dev first.' }
            $Package = $newest.FullName
        }
        $Package = [IO.Path]::GetFullPath($Package)
        $build = (Get-Content -Raw -LiteralPath ($Package.Substring(0, $Package.Length - 4) + '.release.json') | ConvertFrom-Json).contract.build
        if ($build.channel -ne 'dev') { throw "$Package is not a dev build. Build it with scripts/package.ps1 -Dev." }
        if (!$AllowStaleBuild) {
            $head = (git -C $repo rev-parse HEAD).Trim()
            if ($LASTEXITCODE -ne 0 -or !$head.StartsWith($build.commit, [StringComparison]::OrdinalIgnoreCase)) { throw "Stale build: the package was built from $($build.commit), but HEAD is $($head.Substring(0, 7)). Rebuild the package, or pass -AllowStaleBuild." }
            $built = (Get-Item -LiteralPath $Package).LastWriteTimeUtc
            $newer = Get-ChildItem -LiteralPath (Join-Path $repo 'src') -Recurse -File -Include '*.cs', '*.csproj' | Where-Object { $_.FullName -notmatch '[\\/](bin|obj)[\\/]' -and $_.LastWriteTimeUtc -gt $built } | Select-Object -First 1
            if ($newer) { throw "Stale build: $($newer.FullName) is newer than the package. Rebuild the package, or pass -AllowStaleBuild." }
        }
        Invoke-BellTower @('update', '--from', $Package)
    }
    'Use' {
        if (!$Version) { throw 'Use needs -Version.' }
        Invoke-BellTower @('use', $Version)
    }
}
