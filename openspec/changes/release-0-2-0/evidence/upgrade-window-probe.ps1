<#
One-off probe for release-0-2-0 (design decision 1, revised): in the window between installing 0.2.0 over 0.1.11 and the
one-time setup rerun, the provider hooks still run the published 0.1.11 per-hash ingress. Does that ingress reach a 0.2.0 tray?

Run from the repository root:  pwsh -NoProfile -File openspec/changes/release-0-2-0/evidence/upgrade-window-probe.ps1
Everything lives under artifacts/upgrade-probe/ (gitignored). The 0.1.11 ZIP and the 0.2.0 candidate ZIP are built or downloaded
there beforehand (gh release download v0.1.11; scripts/package.ps1 -OutputDirectory artifacts/upgrade-probe/candidate).
No setup is run, no scheduled task is created, the default data directory and the user's provider settings are not touched,
and the tray runs with a silent sink and muted configuration.
#>
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../../../..')).Path
$work = Join-Path $root 'artifacts/upgrade-probe'
$sb = Join-Path $work 'sandbox2'
$log = Join-Path $work 'probe2.log'
function Say($m) { $m | Tee-Object -FilePath $log -Append }
function Fail($m) { Say "STOP: $m"; exit 2 }
if (Test-Path $log) { Remove-Item $log }

$old = Join-Path $work 'dl/bell-tower-0.1.11-win-x64.zip'
$cand = Join-Path $work 'candidate/bell-tower-0.2.0-win-x64.zip'
$oldHash = (Get-FileHash $old).Hash.ToLower()
if ((Get-Content "$old.sha256" -Raw).Split(' ')[0].Trim().ToLower() -ne $oldHash) { Fail '0.1.11 hash does not match its .sha256' }
Say "0.1.11 zip sha256 $oldHash"
Say "0.2.0 candidate zip sha256 $((Get-FileHash $cand).Hash.ToLower())"

$real = @("$env:USERPROFILE\.claude\settings.json", "$env:USERPROFILE\.codex\hooks.json", "$env:USERPROFILE\.codex\config.toml")
function Snapshot { ($real | ForEach-Object { "$_|" + $(if (Test-Path $_) { (Get-FileHash $_).Hash } else { 'absent' }) }) -join "`n" }
$realBefore = Snapshot

if (Test-Path $sb) { Remove-Item $sb -Recurse -Force }
$dataNew = Join-Path $sb 'data-new'; $dataCmp = Join-Path $sb 'data-compare'
New-Item -ItemType Directory -Force $dataNew, $dataCmp | Out-Null
Expand-Archive $cand (Join-Path $sb 'install')
$install = Join-Path $sb 'install'
$cli = Join-Path $install 'bell-tower.exe'
# Json.Options is the Web profile (camelCase): AppConfig.Muted -> "muted", UpdateSettings.Enabled -> "updates.enabled".
foreach ($d in $dataNew, $dataCmp) { '{"muted":true,"updates":{"enabled":false}}' | Set-Content (Join-Path $d 'config.json') }

# The 0.1.11 ingress exactly as its ZIP ships it, placed in the per-hash layout the 0.1.11 setup used.
$extract = Join-Path $sb 'old'; Expand-Archive $old $extract
$oldIngress = Get-ChildItem $extract -Recurse -Filter bell-tower-ingress.exe | Select-Object -First 1
$hash = (Get-FileHash $oldIngress.FullName).Hash.ToLower()
$imageDir = Join-Path $dataNew "integrations/provider-ingress/1/$hash"
New-Item -ItemType Directory -Force $imageDir | Out-Null
Copy-Item $oldIngress.FullName $imageDir
$oldImage = Join-Path $imageDir 'bell-tower-ingress.exe'
Say "0.1.11 ingress sha256 $hash"
$newIngress = Get-ChildItem (Join-Path $install 'versions') -Recurse -Filter bell-tower-ingress.exe | Select-Object -First 1
Say "0.2.0 ingress sha256 $((Get-FileHash $newIngress.FullName).Hash.ToLower())"

# Hooks run under a process named like the agent (a copy of cmd.exe), as in tools/BellTower.Smoke.
$agents = @{}
foreach ($p in 'claude', 'codex') { $agents[$p] = Join-Path $sb "$p.exe"; Copy-Item "$env:SystemRoot\System32\cmd.exe" $agents[$p] }
function RunHook($ingress, $provider, $data, $session, $event, [switch]$KeepAlive) {
    $payload = [ordered]@{ session_id = $session; hook_event_name = $event; cwd = $data } 
    if ($event -eq 'PermissionRequest') { $payload.tool_use_id = 'permission'; $payload.tool_name = 'Bash'; $payload.tool_input = @{ command = 'echo probe' } }
    if ($event -eq 'SessionStart') { $payload.source = 'startup' }
    $psi = [System.Diagnostics.ProcessStartInfo]::new($agents[$provider])
    # -KeepAlive: the agent-named process outlives the hook (ping keeps it up for ~90 s) so the tray sees a live agent; cleanup kills it by data dir.
    $outFile = Join-Path $sb "hook-$session-$event.txt"
    $tail = if ($KeepAlive) { " > `"$outFile`" 2>&1 && echo exit=0 >> `"$outFile`" || echo exit=nonzero >> `"$outFile`" & ping -n 90 127.0.0.1 >nul" } else { '' }
    $psi.Arguments = "/d /s /c `"`"$ingress`" --provider $provider --data-dir `"$data`"$tail`""
    $psi.UseShellExecute = $false; $psi.CreateNoWindow = $true
    $psi.RedirectStandardInput = $true; $psi.RedirectStandardOutput = $true; $psi.RedirectStandardError = $true
    $psi.Environment['BELLTOWER_ATTACHMENT'] = "fixture-$session"
    $proc = [System.Diagnostics.Process]::Start($psi)
    $out = $proc.StandardOutput.ReadToEndAsync(); $err = $proc.StandardError.ReadToEndAsync()
    $proc.StandardInput.Write(($payload | ConvertTo-Json -Compress)); $proc.StandardInput.Close()
    if ($KeepAlive) { Start-Sleep -Seconds 4; return "stdout and exit: [$((Get-Content $outFile -Raw -ErrorAction SilentlyContinue) -replace '\s+',' ')]" }
    if (!$proc.WaitForExit(15000)) { $proc.Kill($true) }
    "exit=$($proc.ExitCode) stdout=[$($out.Result.Trim())] stderr=[$($err.Result.Trim())]"
}
function Quiet($cmd) { $env:BELLTOWER_DATA_DIR = $null }

try {
    # 2. The 0.2.0 tray on the sandbox data dir, muted, silent sink.
    & $cli start --silent --data-dir $dataNew | Out-Null
    $presence = Join-Path $dataNew 'updates/tray.json'
    $deadline = (Get-Date).AddSeconds(60)
    while (!(Test-Path $presence) -and (Get-Date) -lt $deadline) { Start-Sleep -Milliseconds 500 }
    if (!(Test-Path $presence)) { Fail '0.2.0 tray did not become ready' }
    Say '0.2.0 tray ready on the sandbox data dir'

    # 3. The 0.1.11 ingress with a Claude Code and a Codex permission payload.
    $r = @{}
    $r.claude = RunHook $oldImage 'claude' $dataNew 'probe-claude' 'PermissionRequest' -KeepAlive
    $r.codex = RunHook $oldImage 'codex' $dataNew 'probe-codex' 'PermissionRequest' -KeepAlive
    Say "old ingress claude PermissionRequest: $($r.claude)"
    Say "old ingress codex PermissionRequest: $($r.codex)"

    # 4. Did each wait arrive?
    $arrived = @{ claude = $false; codex = $false }; $list = ''
    $deadline = (Get-Date).AddSeconds(30)
    while ((Get-Date) -lt $deadline -and !($arrived.claude -and $arrived.codex)) {
        $list = & $cli list --data-dir $dataNew | Out-String
        $arrived.claude = $list -match 'probe-claude'; $arrived.codex = $list -match 'probe-codex'
        if (!($arrived.claude -and $arrived.codex)) { Start-Sleep -Seconds 1 }
    }
    Say "list output (keys and activity): $(($list | ConvertFrom-Json | ForEach-Object { $_.key + ' activity=' + $_.activity + ' health=' + $_.attachmentHealth }) -join '; ')"
    Say "wait arrived: claude=$($arrived.claude) codex=$($arrived.codex)"
    $state = Get-Content (Join-Path $dataNew 'state.json') -Raw -ErrorAction SilentlyContinue
        Say ("doctor (hookStart and ingress parts): " + ((& $cli doctor --data-dir $dataNew | Out-String) -split "`n" | Where-Object { $_ -match '(?i)ingress|hookStart' } | Out-String))

    # 5. Same Claude payloads through the 0.2.0 stable ingress, on a second data dir, to see what the old ingress lacks.
    $stable = Join-Path $dataCmp 'bell-tower-ingress.exe'
    Copy-Item $newIngress.FullName $stable
    & $cli start --silent --data-dir $dataCmp | Out-Null
    $deadline = (Get-Date).AddSeconds(60)
    while (!(Test-Path (Join-Path $dataCmp 'updates/tray.json')) -and (Get-Date) -lt $deadline) { Start-Sleep -Milliseconds 500 }
    $null = RunHook $stable 'claude' $dataCmp 'cmp-claude' 'SessionStart' -KeepAlive   # lets the tray learn the session
    Start-Sleep -Seconds 3
    # A manual name gives the session a desired native title, which the 0.2.0 ingress returns as hookSpecificOutput.sessionTitle.
    Say "rename: $(& $cli rename --session 'claude:cmp-claude' --name 'probe-title' --data-dir $dataCmp 2>&1 | Out-String)"
    Start-Sleep -Seconds 8   # tray refresh publishes the presentation snapshot
    foreach ($ev in 'SessionStart', 'UserPromptSubmit') {
        Say "old ingress claude ${ev}: $(RunHook $oldImage 'claude' $dataCmp 'cmp-claude' $ev)"
        Say "0.2.0 ingress claude ${ev}: $(RunHook $stable 'claude' $dataCmp 'cmp-claude' $ev)"
    }
    # Same permission payload through the 0.2.0 ingress, to compare the recorded wait with the old ingress's.
    $null = RunHook $stable 'claude' $dataCmp 'cmp-claude-perm' 'PermissionRequest' -KeepAlive
    Start-Sleep -Seconds 6
    $cs = Get-Content (Join-Path $dataCmp 'state.json') -Raw | ConvertFrom-Json
    $w = $cs.sessions.'claude:cmp-claude-perm'.waits
    Say "0.2.0 ingress PermissionRequest wait: reason=$($w[0].reason) confirmation=$($w[0].confirmation)"
    $ns = Get-Content (Join-Path $dataNew 'state.json') -Raw | ConvertFrom-Json
    foreach ($p in 'claude', 'codex') { $w = $ns.sessions."${p}:probe-$p".waits; Say "old ingress $p wait in 0.2.0 state: ended=$($ns.sessions."${p}:probe-$p".ended) reason=$($w[0].reason) operationId=$($w[0].operationId) confirmation=$($w[0].confirmation)" }
}
finally {
    foreach ($d in $dataNew, $dataCmp) { & $cli exit --data-dir $d 2>$null | Out-Null }
    Start-Sleep -Seconds 2
    Get-CimInstance Win32_Process | Where-Object { $_.CommandLine -and ($_.CommandLine -like "*$dataNew*" -or $_.CommandLine -like "*$dataCmp*") } |
        ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }
    Say ("real provider settings unchanged: " + ((Snapshot) -eq $realBefore))
}
