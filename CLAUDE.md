# SEM_Trimmer — Claude Code 프로젝트 컨텍스트

## 프로젝트 목적
반도체/산업용 장비의 특수성(High-Speed / Non-stop / Reliability)을 고려한
범용 장비 제어 표준 Base Code 개발.

## 필수 참조 문서 (모든 세션에서 자동 로드)
| 문서 | 경로 | 역할 |
|------|------|------|
| 설계 목표 명세 | @docs/ARCHITECTURE.md | 지향하는 표준 아키텍처 6대 구성 요소 (불변) |
| 코드 정밀 분석 | @docs/ANALYSIS.md | 현재 코드 상태, 위험 요소, 개선 로드맵 (수시 갱신) |

> 작업 시작 전 위 두 문서를 반드시 참조한다.
> 코드 분석 관련 정보는 항상 docs/ANALYSIS.md에서만 갱신한다 (CLAUDE.md에 중복 보관 금지).

## 폴더별 수정 권한 규칙 (필수 준수)

| 폴더 | 권한 | 비고 |
|------|------|------|
| SRC/TrimControl/ | ✅ 수정 가능 | 장비별 구현 영역 |
| SRC/XCommonLib/ | ⚠️ 수정 시 사용자 확인 필수 | 모든 프로젝트 공유 기반 (신중) |
| SRC_Backup/ | ❌ 수정 금지 | 백업 폴더 |
| Bin/ | ❌ 수정 금지 | 빌드 산출물 |
| Lib/ | ❌ 수정 금지 | 외부 라이브러리 |
| Config/ | ⚠️ 수정 시 사용자 확인 | 운전 중 설정 |
| Recipe/ | ⚠️ 수정 시 사용자 확인 | 공정 레시피 데이터 |
| Log/ | ❌ 수정 금지 | 실행 로그 (읽기만) |
| docs/ | ✅ 수정 가능 | 문서 |

## 새 장비 프로젝트 생성 절차 (표준)

새 장비 프로젝트는 TrimControl을 템플릿으로 복사하여 생성한다.
Visual Studio에서 새 프로젝트를 생성하지 않는다 — 결과물이 동일하고 복사 방식이 더 빠르고 안전하다.

### 단계별 절차

**1단계 — 폴더 복사**
```powershell
Copy-Item -Recurse SRC\TrimControl SRC\{NewProjectName}
```

**2단계 — 불필요한 폴더 삭제**
```powershell
Remove-Item -Recurse -Force SRC\{NewProjectName}\TrimControl\bin
Remove-Item -Recurse -Force SRC\{NewProjectName}\TrimControl\obj
Remove-Item -Recurse -Force SRC\{NewProjectName}\packages
```

**3단계 — 파일명 변경**
```powershell
Rename-Item SRC\{NewProjectName}\TrimControl.sln       {NewProjectName}.sln
Rename-Item SRC\{NewProjectName}\TrimControl           {NewProjectName}
Rename-Item SRC\{NewProjectName}\{NewProjectName}\TrimControl.csproj  {NewProjectName}.csproj
```

**4단계 — 텍스트 전체 치환** (모든 파일에서 "TrimControl" → "{NewProjectName}")
```powershell
Get-ChildItem -Recurse -File SRC\{NewProjectName} |
  Where-Object { $_.Extension -match '\.(cs|csproj|sln|config|resx|settings)$' } |
  ForEach-Object {
    (Get-Content $_.FullName -Raw) -replace 'TrimControl', '{NewProjectName}' |
    Set-Content $_.FullName -NoNewline
  }
```

**5단계 — GUID 교체** (3곳 모두 새 GUID로 교체)
```powershell
$newGuid1 = [System.Guid]::NewGuid().ToString("B").ToUpper()   # .csproj용
$newGuid2 = [System.Guid]::NewGuid().ToString("D").ToLower()   # AssemblyInfo용
$newGuid3 = [System.Guid]::NewGuid().ToString("B").ToUpper()   # .sln용
```
- `{NewProjectName}.csproj` → `<ProjectGuid>` 교체
- `Properties\AssemblyInfo.cs` → `[assembly: Guid(...)]` 교체
- `{NewProjectName}.sln` → `SolutionGuid` 교체

**6단계 — Visual Studio에서 빌드 확인**
솔루션 열고 빌드 실행 (packages 폴더가 복사와 함께 포함되므로 NuGet 복원 불필요)

### 주의사항
- GUID는 텍스트 치환으로 바뀌지 않으므로 반드시 수동 교체
- 두 프로젝트를 같은 솔루션에 넣을 일이 없더라도 GUID 교체를 권장
- 새 프로젝트 폴더 추가 시 CLAUDE.md 폴더 권한 표에도 추가할 것

---

## 코딩 규칙

- XCommonLib는 변경에 신중 — 모든 프로젝트의 공유 기반
- 새 장비 프로젝트 시작 시 위 절차대로 TrimControl을 복사하여 생성
- 상태값 읽기/쓰기는 반드시 lock(SyncLock) 또는 XUnit 프로퍼티 경유
- 알람 발생은 반드시 TnbDefine.SetAlarm(AlarmId) 경유 (직접 MessageBox 금지)
- 설정 경로는 TnbDefine.BasePath 기준으로 파생 (하드코딩 금지)
- 시퀀스 스레드 내에서는 절대 MessageBox 호출 금지

## 답변 시 필수 준수 사항

- **답을 하기 전에 그 답이 맞는지 항상 다시 분석하고 확인할 것** (틀린 답 방지)
- 추측이 아닌 근거 기반으로 답변할 것
- 모르는 것은 "모른다"고 명확히 말할 것 (가짜 답변 금지)
- 코드 수정 전 영향 범위를 먼저 분석하고 보고할 것
- 위험한 작업(파일 삭제, 일괄 변경)은 반드시 사용자 승인 후 실행
