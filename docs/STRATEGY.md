# Base Code 개발 전략
> 작성일: 2026-04-23  
> 목적: 범용 장비 제어 Base Code 개발 방향 및 의사결정 기록

---

## 1. 전체 개발 전략: 폴더 복사 방식 템플릿

### 결정 내용
새 장비 프로젝트를 시작할 때 TrimControl 폴더를 통째로 복사하여 커스터마이징하는 방식을 채택한다.

### 근거
- 산업용 장비는 시퀀스·UI가 장비마다 너무 달라 하나로 추상화하기 어렵다.
- 비슷한 장비끼리 이름을 유사하게 묶어 `Applications#` 폴더 안에서 관리한다.
- XCommonLib는 이미 DLL로 분리되어 모든 프로젝트에서 공유된다.

### 기각된 대안: XCommonLib 추상 클래스 방식
ZMainSequenceBase, ZMainControllerBase 등을 XCommonLib에 추상 클래스로 올리는 방안을 검토했으나 기각.  
**이유:** 시퀀스와 UI는 장비마다 차이가 커서 추상화 레이어가 오히려 제약이 된다.

---

## 2. 프로젝트 구조

```
Applications#/
├── XCommonLib/          ← 모든 프로젝트 공유 DLL (수정 시 전체 영향)
│
├── SEM_Trimmer/         ← [현재] Base Code 원본 — 여기서 완성도를 높인다
│   ├── SRC/
│   │   ├── XCommonLib/ ← DLL 참조
│   │   └── TrimControl/← 장비별 구현 (복사 대상)
│   └── ...
│
├── SEM_XXX/             ← 새 장비 프로젝트 (TrimControl 복사 후 커스터마이징)
├── SEM_YYY/
└── ...
```

### 레이어 역할

| 레이어 | 위치 | 역할 | 변경 주체 |
|--------|------|------|----------|
| XCommonLib.dll | 공유 | 범용 기반 라이브러리 (Thread, Log, Driver, Alarm 등) | 신중하게, 전체 영향 |
| TrimControl | 장비별 | 장비 고유 시퀀스·UI·설정 | 프로젝트마다 자유롭게 |

---

## 3. 복사 전 Base Code 완성 조건

> **핵심 원칙:** 복사 시점의 Base 품질 = 모든 파생 프로젝트의 출발 품질  
> 버그는 나중에 Base에서 고쳐도 이미 복사된 프로젝트에는 수동 반영이 필요하다.  
> 따라서 첫 복사 전에 아래 항목을 반드시 해결한다.

### Phase 1 — 즉시 수정 (복사 전 필수)

| 순서 | 항목 | 위치 | 위험 |
|------|------|------|------|
| ① | `BasePath` 하드코딩 제거 | `XCommon.cs:58` | 복사 즉시 경로 오류 |
| ② | `Thread.Abort()` 제거 | `XSequence.Exit()` | 모션 중 서보 상태 불확정 |
| ③ | 시퀀스 스레드 내 `MessageBox.Show()` 제거 | `ZMainSequence`, `ZMainController` | 장비 전체 정지 |
| ④ | `CheckInterlock()` 최소 구현 (E-STOP) | `ZMainSequence.cs:93` | 비상정지 미작동 |
| ⑤ | Rck 동글 예외 처리 추가 | `XSequence` 생성자/ThreadPool | 스레드 비정상 종료 |

### Phase 2 — 핵심 뼈대 구현 (Base Code 완성)

| 순서 | 항목 | 비고 |
|------|------|------|
| ⑥ | Initialize 시퀀스 뼈대 | 원점복귀 흐름 + 완료 판단 |
| ⑦ | Auto 시퀀스 뼈대 | 공정 흐름 골격 |
| ⑧ | Recovery 모드 뼈대 | 에러 복구 흐름 |
| ⑨ | WatchDog 구현 | 시퀀스 생존 감시 (SRC_Native 참고) |

### Phase 3 — 안정화

| 순서 | 항목 |
|------|------|
| ⑩ | SQLite 연결 싱글톤화 |
| ⑪ | 스캔타임 최적화 (Stopwatch 기반 가변 Sleep) |
| ⑫ | `GetSubUnit()` 범위 검사 추가 |
| ⑬ | `CheckInitialEnd()` 루프 버그 수정 |

---

## 4. 새 프로젝트 시작 절차 (완성 후 기준)

```
1. TrimControl 폴더 전체 복사
2. 프로젝트 파일(.csproj) 에서 네임스페이스·어셈블리명 변경
3. TNBDefine.cs — DIO 맵, 모션 축 맵, 경로 상수 재정의
4. ZConfig.cs — 드라이버 목록 재정의
5. ZAlarm.cs + AlarmMap.csv — 장비별 알람 코드 작성
6. ZMainController.cs — 장비별 HW 초기화 구현
7. ZMainSequence.cs — 장비별 시퀀스 구현
8. Forms — 장비별 UI 구현
```

---

*이 문서는 2026-04-23 대화에서 결정된 전략을 기록한 것임*
