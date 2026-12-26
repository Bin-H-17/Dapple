[CmdletBinding()]
param([switch]$Test, [switch]$Preview, [switch]$VerifyOnly, [switch]$Candidate, [ValidateRange(0,300)][int]$ObserveSeconds=0)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Push-Location -LiteralPath $root
try {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    if (-not (Test-Path -LiteralPath $compiler -PathType Leaf)) { throw 'Requires .NET Framework 4.8, Windows x64.' }
    $options = @('/nologo', '/codepage:65001', '/platform:x64', '/optimize+', '/warnaserror+', '/reference:System.Drawing.dll', '/reference:System.Windows.Forms.dll')
    $sources = @('src\Garden.cs', 'src\Botany.cs', 'src\Ink.cs', 'src\Screens.cs', 'src\Light.cs', 'src\Breeze.cs', 'src\Native.cs', 'src\Target.cs', 'src\MenuText.cs', 'src\App.cs')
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
    if ($Preview) {
        Invoke-CompilerChecked /main:Preview /out:tests\out\Preview.exe @sources tests\Preview.cs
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
        & '.\tests\out\Observe.exe' $ObserveSeconds
        if ($LASTEXITCODE -ne 0) { throw 'Live observation failed.' }
    }
} finally {
    Pop-Location
}
