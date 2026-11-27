# Install verified portable archives only; a second run needs no network.
. (Join-Path $PSScriptRoot 'environment.ps1')
$ProgressPreference = 'SilentlyContinue'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

foreach ($tool in $lock.PSObject.Properties)
{
    $name = $tool.Name
    $spec = $tool.Value
    $archive = Join-Path "$runtime\archives" ([Uri]$spec.url).Segments[-1]
    $target = Join-Path "$runtime\tools" $name
    $marker = Join-Path $target '.installed-hash'
    foreach ($path in @($archive, "$archive.part", $marker, (GetToolPath $name)))
    {
        AssertProjectPath $path
    }
    $hasArchive = Test-Path -LiteralPath $archive
    $inputFile = $archive
    if (!$hasArchive)
    {
        $inputFile = "$archive.part"
        Write-Host "Downloading $name -> $inputFile"
        Invoke-WebRequest -UseBasicParsing -Uri $spec.url -OutFile $inputFile -TimeoutSec 900
    }
    if ((Get-FileHash -Algorithm $spec.algorithm -LiteralPath $inputFile).Hash -ne $spec.hash)
    {
        throw "Digest mismatch; refusing to extract $inputFile"
    }
    if (!$hasArchive)
    {
        Move-Item -LiteralPath $inputFile -Destination $archive
    }
    if ((Test-Path -LiteralPath $marker) -and (Get-Content -Raw -LiteralPath $marker) -eq $spec.hash -and (Test-Path -LiteralPath (GetToolPath $name)))
    {
        Write-Host "Verified, already installed: $name"
        continue
    }
    if (Test-Path -LiteralPath $marker)
    {
        throw "Mismatched/incomplete installation. Move $target aside and rerun setup."
    }
    [void][IO.Directory]::CreateDirectory($target)
    & tar.exe -xf $archive -C $target
    if ($LASTEXITCODE -ne 0 -or !(Test-Path -LiteralPath (GetToolPath $name)))
    {
        throw "Extraction failed: $archive -> $target"
    }
    [IO.File]::WriteAllText($marker, $spec.hash)
    Write-Host "Installed $name -> $target"
}

# Godot editor data stays alongside the executable; user:// uses project APPDATA.
$godotMarker = Join-Path (Split-Path (GetToolPath 'godot')) '_sc_'
AssertProjectPath $godotMarker
if (!(Test-Path -LiteralPath $godotMarker))
{
    [IO.File]::WriteAllText($godotMarker, '')
}
# The embeddable interpreter ignores site-packages. Expose just the locked wheel.
$pth = Join-Path "$runtime\tools\python" 'python314._pth'
AssertProjectPath $pth
if ('../pyyaml' -notin (Get-Content -LiteralPath $pth))
{
    [IO.File]::AppendAllText($pth, [Environment]::NewLine + '../pyyaml' + [Environment]::NewLine)
}
Write-Host "Ready: $runtime"
