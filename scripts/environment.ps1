# Process-local tool and cache layout, shared by setup and development commands.
$ErrorActionPreference = 'Stop'
$repoRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$runtime = Join-Path $repoRoot '.runtime'
$scratch = Join-Path $repoRoot 'scratch'

# Refuse system volumes, paths outside the checkout, and junctions before writing.
function AssertProjectPath([string]$path)
{
    $fullPath = [IO.Path]::GetFullPath($path)
    $drive = [IO.Path]::GetPathRoot($fullPath)
    if ($drive -notmatch '^[A-Za-z]:\\$' -or $drive -eq 'C:\' -or $drive -eq "$env:SystemDrive\" -or
        ($fullPath -ne $repoRoot -and !$fullPath.StartsWith("$repoRoot\", [StringComparison]::OrdinalIgnoreCase)))
    {
        throw "Use a local, non-system project drive: $fullPath"
    }
    for ($item = $fullPath; $item; $item = Split-Path -Parent $item)
    {
        if ((Test-Path -LiteralPath $item) -and ((Get-Item -LiteralPath $item -Force).Attributes -band [IO.FileAttributes]::ReparsePoint))
        {
            throw "Linked installation/output paths are not allowed: $item"
        }
    }
}

AssertProjectPath $repoRoot
if (![Environment]::Is64BitProcess -or $env:OS -ne 'Windows_NT')
{
    throw 'Use 64-bit PowerShell on Windows x64.'
}

$profileDir = Join-Path $runtime 'profile'
$cache = Join-Path $runtime 'cache'
$tempDir = Join-Path $runtime 'tmp'
$locations = @{
    TEMP = $tempDir; TMP = $tempDir; TMPDIR = $tempDir
    USERPROFILE = $profileDir; HOME = $profileDir
    APPDATA = "$profileDir\Roaming"; LOCALAPPDATA = "$profileDir\Local"
    DOTNET_CLI_HOME = "$cache\dotnet-home"; DOTNET_BUNDLE_EXTRACT_BASE_DIR = "$cache\dotnet-bundles"
    NUGET_PACKAGES = "$cache\nuget-packages"; NUGET_HTTP_CACHE_PATH = "$cache\nuget-http"
    NUGET_PLUGINS_CACHE_PATH = "$cache\nuget-plugins"; NUGET_SCRATCH = "$tempDir\nuget"
}
foreach ($folder in (@($locations.Values) + @("$runtime\archives", "$runtime\tools", $scratch) | Sort-Object -Unique))
{
    AssertProjectPath $folder
    [void][IO.Directory]::CreateDirectory($folder)
}
foreach ($name in $locations.Keys)
{
    [Environment]::SetEnvironmentVariable($name, $locations[$name], 'Process')
}
$env:DOTNET_ROOT = "$runtime\tools\dotnet"
$env:DOTNET_ROOT_X64 = $env:DOTNET_ROOT
$env:DOTNET_MULTILEVEL_LOOKUP = '0'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_NOLOGO = '1'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = 'true'
$env:MSBUILDDISABLENODEREUSE = '1'
$env:RestoreConfigFile = Join-Path $repoRoot 'NuGet.Config'
$env:PATH = "$env:DOTNET_ROOT;$env:PATH"
$lock = Get-Content -Raw -Encoding UTF8 -LiteralPath (Join-Path $repoRoot 'config/toolchain-lock.json') | ConvertFrom-Json

# Use exact binaries, never the first dotnet/godot/python on the user's PATH.
function GetToolPath([string]$name)
{
    return Join-Path "$runtime\tools\$name" $lock.$name.entry
}

# Windows PowerShell does not automatically stop on a nonzero native exit.
function InvokeTool([string]$exe, [string[]]$arguments)
{
    & $exe @arguments
    if ($LASTEXITCODE -ne 0)
    {
        throw "$exe exited with code $LASTEXITCODE"
    }
}
