<#
.SYNOPSIS
    프로젝트 폴더 안의 이름을 일괄 변경합니다.

.EXAMPLE
    .\RenameProject.ps1 -Path "D:\Projects\LaserControl" -From TrimControl -To LaserControl
    .\RenameProject.ps1 -Path "C:\Works\MyEquip"         -From OldName     -To NewName
#>

param(
    [Parameter(Mandatory = $true)]
    [string]$Path,

    [Parameter(Mandatory = $true)]
    [string]$From,

    [Parameter(Mandatory = $true)]
    [string]$To
)

$ErrorActionPreference = "Stop"

# ── 사전 검증 ──────────────────────────────────────────────────────────────────

if (-not (Test-Path $Path)) {
    Write-Error "폴더가 존재하지 않습니다: $Path"
    exit 1
}

if ($To -notmatch '^[A-Za-z][A-Za-z0-9_]*$') {
    Write-Error "이름은 영문자로 시작하고 영문자/숫자/밑줄만 사용 가능합니다: '$To'"
    exit 1
}

# ── 시작 ───────────────────────────────────────────────────────────────────────

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  이름 변경: $From  →  $To"              -ForegroundColor Cyan
Write-Host "  위치: $Path"                           -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# ── 1단계: 파일 내용 치환 ─────────────────────────────────────────────────────

Write-Host "[1/2] 파일 내용 치환 중 ($From → $To)..." -ForegroundColor Yellow

$extensions   = '*.cs', '*.sln', '*.csproj', '*.resx', '*.config', '*.settings'
$changedCount = 0

Get-ChildItem -Path $Path -Include $extensions -Recurse | ForEach-Object {
    $bytes  = [System.IO.File]::ReadAllBytes($_.FullName)
    $hasBom = ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF)
    $enc    = if ($hasBom) { New-Object System.Text.UTF8Encoding($true) }
              else         { New-Object System.Text.UTF8Encoding($false) }
    $text   = $enc.GetString($bytes)

    if ($text.Contains($From)) {
        $newText = $text.Replace($From, $To)
        [System.IO.File]::WriteAllBytes($_.FullName, $enc.GetBytes($newText))
        Write-Host "    치환: $($_.Name)" -ForegroundColor DarkGray
        $changedCount++
    }
}

Write-Host "    총 $changedCount 개 파일 치환 완료" -ForegroundColor DarkGray

# ── 2단계: 파일명 / 폴더명 변경 ──────────────────────────────────────────────

Write-Host "[2/2] 파일명·폴더명 변경 중..." -ForegroundColor Yellow

# 폴더명 변경 (깊은 곳부터)
Get-ChildItem -Path $Path -Recurse -Directory |
    Where-Object { $_.Name -like "*$From*" } |
    Sort-Object { $_.FullName.Length } -Descending |
    ForEach-Object {
        $newName = $_.Name -replace [regex]::Escape($From), $To
        Rename-Item $_.FullName $newName
        Write-Host "    폴더: $($_.Name) → $newName" -ForegroundColor DarkGray
    }

# 파일명 변경
Get-ChildItem -Path $Path -Recurse -File |
    Where-Object { $_.Name -like "*$From*" } |
    ForEach-Object {
        $newName = $_.Name -replace [regex]::Escape($From), $To
        Rename-Item $_.FullName $newName
        Write-Host "    파일: $($_.Name) → $newName" -ForegroundColor DarkGray
    }

# ── 완료 ───────────────────────────────────────────────────────────────────────

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  완료!"                                 -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
