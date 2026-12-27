#requires -Version 7.4
[CmdletBinding()]
param([Parameter(Mandatory)][string]$Ffmpeg)
$ErrorActionPreference = 'Stop'
Push-Location -LiteralPath (Split-Path -Parent $PSScriptRoot)
try {
    if (-not [IO.Path]::IsPathFullyQualified($Ffmpeg) -or -not (Test-Path -LiteralPath $Ffmpeg -PathType Leaf)) {throw 'FFmpeg is needed only to encode this optional preview.'}
    if ([IO.Path]::GetFileName($Ffmpeg) -ne 'ffmpeg.exe') {throw 'Expected a trusted ffmpeg.exe path.'}
    & '.\tools\build.ps1' -VerifyOnly -Preview
    if ($LASTEXITCODE -ne 0) { throw 'Preview compile failed' }
    $tempMovie = 'tests\out\Dapple-preview.mp4'
    # Keep attribution with the film when it is downloaded separately.
    $notices = Get-Content -LiteralPath '.\NOTICE' -Encoding utf8
    $required = @($notices | Where-Object { $_.StartsWith('Required Notice:') })
    if ($required.Count -lt 3) { throw 'Missing required notices.' }
    $credits = (@('PolyForm Noncommercial 1.0.0 https://polyformproject.org/licenses/noncommercial/1.0.0') +
        $required + @('https://github.com/Bin-H-17/dapple-for-codex/blob/v0.5.0/desktop/ART.md',
        'Rendered locally in C#. AI assisted with code and text.')) -join "`n"
    & '.\tests\out\Preview.exe' --reel | & $Ffmpeg -hide_banner -loglevel error -nostdin -f rawvideo -pix_fmt bgra -video_size 1280x720 -framerate 20 -i pipe:0 -an -c:v libx264 -threads 2 -filter_threads 1 -preset veryfast -force_key_frames "expr:gte(t,n_forced*12)" -crf 14 -pix_fmt yuv420p -movflags +faststart -metadata "title=Dapple 0.5.0" -metadata "artist=H.Bin" -metadata "comment=$credits" -y $tempMovie
    if ($LASTEXITCODE -ne 0) {throw 'Encoder error'}
    # Verify by decoding every frame. This also works with a standalone FFmpeg build.
    $stats = & $Ffmpeg -hide_banner -nostdin -xerror -v error -nostats -threads 2 -i $tempMovie -map 0:v:0 -progress pipe:1 -f null -
    if ($LASTEXITCODE -ne 0) {throw 'Decoding the preview failed'}
    $frames = ($stats | Where-Object { $_ -match '^frame=' } | Select-Object -Last 1) -replace 'frame=',''
    if ($frames -ne '2160' -or $stats[-1] -ne 'progress=end') { throw "Incomplete movie ($frames)" }
    Copy-Item -LiteralPath $tempMovie -Destination 'docs\Dapple.mp4' -Force
    $stats | Select-String -Pattern '^(frame=|out_time=|progress=)' | Select-Object -Last 3 | ForEach-Object { $_.Line }
    Get-Item -LiteralPath 'docs\Dapple.mp4' | Select-Object Name,Length
} finally {
    Pop-Location
}
