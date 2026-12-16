param(
    [ValidateSet('open','ui-check','convert','check')][string]$Command = 'check',
    [string]$Recipe = 'recipes'
)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\..\scripts\environment.ps1')
$godot = GetToolPath 'godot'
[void][IO.Directory]::CreateDirectory((Join-Path $PSScriptRoot 'exports'))

if ($Command -eq 'open')
{
    & $godot --path $PSScriptRoot --resolution 1440x720
    return
}

if ($Command -eq 'ui-check')
{
    $previewOut = Join-Path $PSScriptRoot 'exports\workbench_preview.png'
    if (Test-Path $previewOut)
    {
        Remove-Item -Force $previewOut
    }
    $ErrorActionPreference = 'Continue'
    $log = @(& $godot --path $PSScriptRoot --resolution 1440x720 --disable-vsync -- --ui-check $previewOut 2>&1)
    $ErrorActionPreference = 'Stop'
    $log | ForEach-Object { "$_" }
    if ($LASTEXITCODE -ne 0 -or ($log -match 'SCRIPT ERROR|Parse Error|Assertion failed') -or -not ($log -like 'WORKBENCH_UI_OK *') -or -not (Test-Path $previewOut))
    {
        throw '工作台界面自检失败'
    }
    return
}

if ($Command -eq 'check')
{
    $Recipe = 'recipes'
}
$target = if ([IO.Path]::IsPathRooted($Recipe)) { $Recipe } else { Join-Path $PSScriptRoot $Recipe }
$ErrorActionPreference = 'Continue'
$log = @(& $godot --headless --path $PSScriptRoot --script res://scripts/cli_convert.gd -- $target 2>&1)
$ErrorActionPreference = 'Stop'
$log | ForEach-Object { "$_" }
if ($LASTEXITCODE -ne 0 -or ($log -match 'SCRIPT ERROR|Parse Error|Assertion failed'))
{
    throw '无头转换失败'
}
if ($Command -eq 'check')
{
    foreach ($id in @('attack2h01','combatidle2h01'))
    {
        if (-not ($log -like "WORKBENCH_CONVERT_OK $id *"))
        {
            throw "缺少转换成功标记: $id"
        }
        $text = Get-Content -Raw -Encoding UTF8 (Join-Path $PSScriptRoot "exports/$id.motion.json")
        $asset = $text | ConvertFrom-Json
        if ($asset.frames.Count -le 0 -or $asset.frame_count -ne $asset.frames.Count -or $text -match '\b(NaN|Infinity)\b')
        {
            throw "输出校验失败: $id"
        }
        "WORKBENCH_CHECK_OK $id frames=$($asset.frames.Count)"
    }
}
