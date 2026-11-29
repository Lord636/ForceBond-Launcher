<#
Scans files or folders with Windows Defender's command-line scanner, without
removing anything it finds, and prints one result line per path.

Usage: powershell -NoProfile -File tools/defender_scan.ps1 <path> [<path> ...]

A detection makes the script exit with code 2; a missing path or scanner
error exits with code 1. Defender's cloud verdicts for
files downloaded from the internet (the "!ml" detections) are tied to the exact
file hash, so a clean local scan of a rebuilt file does not prove a published
download is clean.
#>
param([Parameter(Mandatory = $true, ValueFromRemainingArguments = $true)][string[]]$Paths)
$scanner = Join-Path $env:ProgramFiles 'Windows Defender\MpCmdRun.exe'
if (-not (Test-Path $scanner)) { Write-Error "MpCmdRun.exe was not found at $scanner"; exit 1 }
$found = $false
$failed = $false
foreach ($path in $Paths) {
    # Real-time protection may already have quarantined a detected file.
    if (-not (Test-Path -LiteralPath $path)) { $failed = $true; Write-Output "MISSING $path (deleted or quarantined?)"; continue }
    $full = (Resolve-Path -LiteralPath $path).Path
    $output = & $scanner -Scan -ScanType 3 -File $full -DisableRemediation 2>&1 | Out-String
    $code = $LASTEXITCODE
    if ($code -eq 2 -or $output -match 'Threat\s*:') { $found = $true; Write-Output "THREAT  $full"; Write-Output $output.Trim() }
    elseif ($code -eq 0 -and $output -match 'found no threats') { Write-Output "clean   $full" }
    else { $failed = $true; Write-Output "ERROR   $full (MpCmdRun exit $code)"; Write-Output $output.Trim() }
}
if ($found) { exit 2 }
if ($failed) { exit 1 }
