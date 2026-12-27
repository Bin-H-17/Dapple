[CmdletBinding()]
param([switch]$Test, [switch]$Preview, [switch]$Reading, [switch]$VerifyOnly, [switch]$Candidate,
      [ValidateRange(0,300)][int]$ObserveSeconds=0, [switch]$AlsoWorkBuddy, [switch]$AlsoClaude)
$ErrorActionPreference = 'Stop'
if ($Candidate -and $VerifyOnly) { throw 'Select either -Candidate or -VerifyOnly.' }
if ($VerifyOnly -and -not ($Test -or $Preview -or $Reading -or $ObserveSeconds)) { $Test = $true }
if (($AlsoWorkBuddy -or $AlsoClaude) -and -not $ObserveSeconds) { throw 'Optional targets apply to -ObserveSeconds only.' }
$root = Split-Path -Parent $PSScriptRoot
Push-Location -LiteralPath $root
try {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    if (-not (Test-Path -LiteralPath $compiler -PathType Leaf)) { throw 'Requires .NET Framework 4.8, Windows x64.' }
    $options = @('/nologo', '/codepage:65001', '/platform:x64', '/optimize+', '/warnaserror+', '/reference:System.Drawing.dll', '/reference:System.Windows.Forms.dll')
    $sources = @('src\Garden.cs', 'src\Botany.cs', 'src\Ink.cs', 'src\Screens.cs', 'src\Light.cs', 'src\Breeze.cs', 'src\Canopy.cs', 'src\Sparrow.cs', 'src\Native.cs', 'src\Target.cs', 'src\MenuText.cs', 'src\App.cs')
    # Check each parent before walking it. Do not compile through a junction,
    # follow linked outputs or overwrite another file through a hard link.
    function Assert-LocalBuildFolder([string]$relative) {
        $folder = Join-Path $root $relative
        if (-not (Test-Path -LiteralPath $folder)) { return }
        $dir = Get-Item -Force -LiteralPath $folder
        if (-not $dir.PSIsContainer -or ($dir.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
            throw "Unexpected build directory: $relative"
        }
        foreach ($item in (Get-ChildItem -LiteralPath $folder -Force -ErrorAction Stop)) {
            if (($item.Attributes -band [IO.FileAttributes]::ReparsePoint) -or
                (-not $item.PSIsContainer -and $item.LinkType -eq 'HardLink')) {
                throw "Linked build input or output in $relative"
            }
        }
    }
    foreach ($folder in @('src','tools','tests','tests\out','tests\out\album','desktop','docs')) {
        Assert-LocalBuildFolder $folder
    }
    $out = Join-Path $root 'tests\out'
    [void][System.IO.Directory]::CreateDirectory($out)
    function Invoke-CompilerChecked {
        & $compiler @options @args
        if ($LASTEXITCODE -ne 0) { throw "C# compile failed ($LASTEXITCODE)" }
    }
    if (-not $VerifyOnly) {
        Invoke-CompilerChecked /out:tests\out\Icon.exe tools\Icon.cs
        & '.\tests\out\Icon.exe' 'tests\out\leaf.ico'
        if ($LASTEXITCODE -ne 0) { throw 'Icon build failed.' }
        $program = if ($Candidate) { 'tests\out\Dapple.exe' } else { 'desktop\Dapple.exe' }
        Invoke-CompilerChecked /target:winexe /win32icon:tests\out\leaf.ico /win32manifest:src\app.manifest "/out:$program" @sources
        Get-Item -LiteralPath $program | Select-Object Name,Length
    }
    if ($Preview -or $Reading) {
        Invoke-CompilerChecked /main:Preview /out:tests\out\Preview.exe @sources tests\Preview.cs
        if ($Reading) {
            & '.\tests\out\Preview.exe' --reading
            if ($LASTEXITCODE -ne 0) { throw 'Reading preview failed.' }
        }
    }
    if ($Preview) {
        & '.\tests\out\Preview.exe' docs
        if ($LASTEXITCODE -ne 0) { throw 'Preview failed.' }
    }
    if ($Test) {
        Invoke-CompilerChecked /target:exe /main:Checks /win32manifest:src\app.manifest /out:tests\out\Checks.exe @sources tests\Checks.cs
        & '.\tests\out\Checks.exe'
        if ($LASTEXITCODE -ne 0) { throw 'Verification failed.' }
    }
    if ($ObserveSeconds -gt 0) {
        Invoke-CompilerChecked /target:exe /main:Observe /win32manifest:src\app.manifest /out:tests\out\Observe.exe @sources tests\Observe.cs
        $observeArgs = @($ObserveSeconds)
        if ($AlsoWorkBuddy) { $observeArgs += '--workbuddy' }
        if ($AlsoClaude) { $observeArgs += '--claude' }
        & '.\tests\out\Observe.exe' @observeArgs
        if ($LASTEXITCODE -eq 7) { throw 'Observation inconclusive. No visible target hits.' }
        if ($LASTEXITCODE -ne 0) { throw 'Live observation failed.' }
    }
} finally {
    Pop-Location
}
