param([ValidateSet('scan', 'overview', 'sequence', 'measure', 'verify', 'batch')][string]$action = 'scan', [string[]]$extra = @())
$ErrorActionPreference = 'Stop'
$projectRoot = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../..')).Path
. (Join-Path $projectRoot 'scripts/environment.ps1')
$scriptName = if ($action -eq 'scan') { 'scan_library.py' } else { 'extract_evidence.py' }
$arguments = @('-I', '-X', 'utf8', '-B', (Join-Path $PSScriptRoot $scriptName))
if ($action -ne 'scan')
{
    $arguments += $action
}
InvokeTool (GetToolPath 'python') ($arguments + $extra)
