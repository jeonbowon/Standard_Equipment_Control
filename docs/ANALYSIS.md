이 문서는 CLAUDE.md에서 @ 참조로 자동 로드됨

# SEM_Trimmer 아키텍처 분석
> 최초 작성: 2026-04-23 / **최종 갱신: 2026-05-03**  
> 목적: 반도체/산업용 장비 범용 Base Code 완성을 위한 정밀 분석  
> 요구사항: High-Speed / Non-stop / Reliability

---

## 1. 솔루션 구조

```
SEM_Trimmer/
├── SRC/                         ← 현재 개발 중인 메인 소스
│   ├── XCommonLib/              ← 범용 기반 라이브러리 (재사용 가능 Layer)
│   │   ├── Common/
│   │   │   ├── XSequence.cs     ← 시퀀스 엔진 (Thread + CancellationToken)
│   │   │   ├── XUnit.cs         ← 유닛 상태 기반 클래스 (RunMode/Status/Alarm)
│   │   │   ├── XLog.cs          ← 롤링 로그 (Text/CSV, 날짜별, 보존 정책)
│   │   │   ├── XCommon.cs       ← 전역 상수/열거형/유틸 + ZSingletonProvider
│   │   │   ├── XAlarmItem.cs    ← 알람 항목 데이터 구조
│   │   │   ├── XCellData.cs     ← 소재(Cell) 데이터 구조
│   │   │   ├── XTrayData.cs     ← 트레이 데이터 구조
│   │   │   ├── XTraceItem.cs    ← 추적 데이터 구조
│   │   │   ├── XIniFile.cs      ← INI 파일 Read/Write
│   │   │   ├── XRegistry.cs     ← 레지스트리 접근
│   │   │   └── XXml_Serialize.cs← XML 직렬화
│   │   ├── Drivers/
│   │   │   ├── XAjinMotionQI.cs     ← Ajin EtherCAT/SSCNET 모션 컨트롤러
│   │   │   ├── XAjinMotionQIItem.cs ← 개별 축 제어 (2ms 폴링 스레드 내장)
│   │   │   ├── XAjinDIO.cs          ← Ajin DIO 드라이버
│   │   │   ├── XAjinDIOItem.cs      ← 개별 DIO 포인트
│   │   │   ├── XSqlite.cs           ← SQLite DB 접근
│   │   │   └── XDriversCommon.cs    ← 드라이버 공통 베이스
│   │   ├── Forms/
│   │   │   ├── Show_Msg_Form            ← Modal 알림 다이얼로그
│   │   │   ├── Show_Msg_ModalessForm    ← Modaless 알림
│   │   │   ├── Confirm_Msg_Form         ← Modal 확인 다이얼로그 (Yes/No)
│   │   │   ├── Confirm_Msg_ModalessForm ← Modaless 확인
│   │   │   ├── Confirm_Msg2_Form        ← 커스텀 버튼 확인 다이얼로그
│   │   │   └── Login_Form               ← 사용자 로그인 (SQLite 기반)
│   │   └── AXLQI/               ← Ajin AXL 네이티브 C# P/Invoke 래퍼
│   │       ├── AXL.cs  AXA.cs  AXC.cs  AXD.cs
│   │       ├── AXDev.cs  AXHD.cs  AXHS.cs  AXM.cs
│   │
│   └── TrimControl/             ← 장비별 구현 Layer (프로젝트 의존)
│       ├── Common/
│       │   ├── ZMainController.cs   ← HW 초기화 진입점 (Singleton)
│       │   ├── ZMainData.cs         ← 전역 데이터 허브 (Singleton)
│       │   ├── ZEquipmentUnit.cs    ← 장비 유닛 (XUnit 상속, ManualCmdID)
│       │   ├── ZConfig.cs           ← 설정 데이터 (System/Drivers/Teaching)
│       │   ├── ZAlarm.cs            ← 알람 관리 (CSV맵 + SQLite 이력)
│       │   ├── ZRecipe.cs           ← 레시피 관리
│       │   ├── ZTeaching.cs         ← 티칭 데이터
│       │   ├── ZRecipeProcessLine.cs← 레시피 공정 라인
│       │   ├── ZOperators.cs        ← 운전원 정보
│       │   ├── ZMaterialData.cs     ← 소재 데이터
│       │   ├── TNBDefine.cs         ← 프로젝트 전역 상수/열거형/경로
│       │   ├── UnitLoadPicker.cs    ← 로드 픽커 유닛
│       │   └── UnitPreLoadPicker.cs ← 프리로드 픽커 유닛
│       ├── Sequence/
│       │   ├── ZMainSequence.cs         ← 최상위 시퀀스 (XSequence 상속)
│       │   ├── LoadPickerSequence.cs    ← 로드 픽커 서브 시퀀스
│       │   ├── PreLoadPickerSequence.cs ← 프리로드 픽커 서브 시퀀스
│       │   ├── PreBufferSequence.cs     ← 프리버퍼 서브 시퀀스
│       │   ├── TableSequence.cs         ← 테이블 서브 시퀀스
│       │   └── UnloadPickerSequence.cs  ← 언로드 픽커 서브 시퀀스
│       └── Forms/
│           ├── MainFrame.cs             ← 최상위 Frame (탭 네비게이션)
│           ├── AutoMainForm.cs          ← 자동 운전 화면
│           ├── MaintenanceForm.cs       ← 유지보수 화면
│           ├── MaintenanceDioForm.cs    ← DIO 수동 제어
│           ├── MaintenanceMotionForm.cs ← 모션 수동 제어
│           ├── RecipeForm.cs            ← 레시피 편집
│           ├── ConfigForm.cs            ← 설정 화면
│           ├── ConfigSystemForm.cs      ← 시스템 설정
│           ├── ConfigDriverForm.cs      ← 드라이버 설정
│           ├── ConfigMotionForm.cs      ← 모션 파라미터 설정
│           ├── ConfigTeachingForm.cs    ← 티칭 설정
│           ├── ConfigUserForm.cs        ← 사용자 관리
│           ├── HistoryForm.cs           ← 이력 조회
│           ├── HistoryAlarmForm.cs      ← 알람 이력
│           └── ZAlarmForm.cs            ← 현재 알람 표시
│
└── SRC_Native/                  ← C++ 네이티브 DLL 방식 버전 (동일 아키텍처)
    ├── XCommonLib/              ← SRC와 동일 구조 (API 이름 일부 다름)
    ├── TrimControl/             ← SRC와 동일 구조 (ZRobotStatus.cs 추가)
    ├── RckNative/               ← ★ C++로 직접 만든 Rockey4ND 래퍼 DLL
    │   ├── RckNative.cpp/h      ← Rockey4ND_X64.dll 호출 후 C API로 노출
    │   └── x64/Release/RckNative.dll
    └── XCore/                   ← ★ C++로 만든 네이티브 시퀀스 엔진 DLL
        ├── XCoreSeq.cpp/h       ← std::thread + std::atomic 기반 시퀀스 루프
        └── (XCore.dll 빌드 결과물)
```

---

## 2. 핵심 클래스 관계도

```
MainFrame (WinForm 진입점)
  ├── ZMainSequence (XSequence 상속) ─── Thread로 10~11ms 주기 실행
  │     └── Sequence() override
  │           ├── CheckInterlock()          [비어있음 - 구현 필요]
  │           ├── RUN_MODE.AUTO     → Auto 시퀀스 [미구현]
  │           ├── RUN_MODE.INITIALIZE_START → 초기화 [미구현]
  │           └── RUN_MODE.MANUAL   → Sequence_Manual()
  │
  ├── ZMainController (Singleton)
  │     ├── XAjinMotionQI (_motion)  ← EtherCAT/SSCNET 모션
  │     └── XAjinDIO (_dio)          ← 디지털 I/O
  │
  └── ZMainData (Singleton)          ← 전체 데이터 허브
        ├── ZEquipmentUnit (XUnit)   ← 장비 전체 상태
        ├── UnitLoadPicker (XUnit)   ← 로드픽커 유닛 상태
        └── UnitPreLoadPicker (XUnit)← 프리로드픽커 유닛 상태

ZAlarm (Singleton)
  ├── Dictionary<int, XAlarmItem> (CSV 로드)
  └── AddAlarm(id) → Level 판단 → ZMainData 등록 + SQLite + UI Invoke

ZConfig (Singleton)
  ├── ZSystem      → INI Read/Write (Config.cfg)
  ├── ZDrivers     → 드라이버 연결 설정 (TCP/IP, RS232)
  └── ZTeaching    → 티칭 좌표 데이터
```

---

## 3. 상태 열거형 정의 (XCommon.cs)

```csharp
enum RUN_MODE  { ONE, INITIALIZE_START, INITIALIZE_STOP, INITIALIZE_END, RECOVERY, AUTO, MANUAL }
enum RUN_STATUS { IDLE, RUN, WARNING, DOWN, STOP }
enum PROC_STATUS { NONE, IDLE, SCRAP, PROCESSING, END }
enum LOT_STATUS  { NONE, IDLE, PROCESSING, END, ABORT, CANCEL }
enum INTERFACE_STATUS { NONE, SAFETY_POS, BUSY,
                        LOADING_READY, LOADING, LOADING_COMPLETE,
                        UNLOAD_POS, UNLOADING_READY, UNLOADING, UNLOADING_COMPLETE,
                        GRIP_OPEN, GRIP_CLOSE }
```

---

## 4. XSequence 시퀀스 엔진 동작

```csharp
// 생성 시 스레드 생성 (아직 미시작)
public XSequence(bool bLoop = true)
{
    Rck.TryOpenOnce();  // 라이선스 동글 체크 (Rockey4ND)
    seqThread = new Thread(bLoop ? ThreadPool : ThreadOnePool);
}

// Start() 호출 시 스레드 시작
private void ThreadPool()
{
    Initialize();
    while (!cancellationToken.IsCancellationRequested)
    {
        Rck.CheckNow();   // 매 루프마다 동글 체크
        Sequence();        // override된 실제 시퀀스
        Thread.Sleep(1);  // 1ms 기본 Sleep
    }
}

// ZMainSequence.Sequence() 마지막에 추가 Sleep(10) 존재 → 실제 11ms 주기
```

---

## 5. 하드웨어 드라이버 구조

### XAjinMotionQI (모션 컨트롤러)
- INI 파일: `Config\Motion\Motion_Config.ini`
- 섹션: `[Common]` AxisCount, SimulationMode / `[Axis0]` ~ `[AxisN]` 파라미터
- EtherCAT: `_Open_EtherCAT()` → AxlOpenNoReset(7) → 축수 검증
- SSCNET: `_Open_SSCNET()` → 링크 단절 시 SIIIH(0x74) 재스캔 후 10초 대기 재오픈
- 축별 파라미터: EncoderType, HomeLogic, PLimitLogic, NLimitLogic, AlarmLogic,
  HomeDir, HomeMode, HomeVel/Acc/Dec, JogVel, ManualVel, RunVel, SW인터록, MaxPos/MinPos
- **XAjinMotionQIItem**: 개별 축 (2ms 폴링 스레드 내장, ServOn/Home/Move/Stop)

### XAjinDIO
- INI 파일: `Config\IO\IO_Config.ini` (추정)
- XCommon.Simulation_Ajin = true 시 실제 보드 미오픈

### DIO 신호 맵 (TNBDefine.DioIndex)
- Input: X000~X09F (160점) — Emergency, Door, Vacuum, Sensor 등
- Output: Y000~Y07F (128점) — Lamp, Buzzer, TowerLamp, Solenoid, Heater 등

### 모션 축 맵 (TNBDefine.MotionId)
```
LoaderPnpX, UnloaderPnpX,
LFrontPressZ, RFrontPressZ, LRearPressZ, RRearPressZ,
LPressY, RPressY,
LTableY, RTableY, LTableT, RTableT,
LTableCamLeftX, RTableCamLeftX, LTableCamRightX, RTableCamRightX,
PreLoaderPnpY
```

---

## 6. 설정/데이터 파일 경로

| 파일 | 경로 | 용도 |
|------|------|------|
| Config.cfg | `Config\Config.cfg` | 시스템 설정 INI (ZSystem, ZDrivers) |
| Teaching.cfg | `Config\Teaching.cfg` | 티칭 좌표 데이터 |
| AlarmMap.csv | `Config\AlarmMap.csv` | 알람 코드 맵 (Code,Level,Unit,Define,Msg,Solution) |
| Trimming.db | `Config\Trimming.db` | SQLite DB (알람이력, 사용자, 공정이력) |
| Animation.cfg | `Config\Animation.cfg` | UI 애니메이션 설정 |
| Motion_Config.ini | `Config\Motion\Motion_Config.ini` | 모션 파라미터 |
| Recipe/*.rcp | `Recipe\` | 레시피 파일 |
| Log/*.log | `Log\` | 텍스트 로그 (일자별 롤링) |
| Log/*.csv | `Log\` | CSV 로그 (공정 추적) |

---

## 7. 강점 (잘 설계된 부분)

### 7-1. Thread-safe Lazy Singleton
```csharp
class ZSingletonCreator { internal static readonly T instance = new T(); }
```
- CLR 정적 초기화 보장 → 진정한 Thread-safe, 이중 잠금 불필요
- 전체 Singleton 클래스에 일관 적용: ZMainController, ZMainData, ZConfig, ZAlarm, ZRecipe

### 7-2. CancellationToken 기반 스레드 종료
- `Exit()`: Cancel 신호 후 2초 Join (정상 종료 대기)
- Abort는 예외 처리 실패 시 최후 수단으로만 사용 (문제 있음 → 아래 참조)

### 7-3. XUnit lock 패턴
- RunMode, RunStatus, IsInitialized: `lock(SyncLock)` 으로 원자적 읽기/쓰기
- 다중 시퀀스 스레드가 동시에 상태 접근해도 안전

### 7-4. XLog 롤링 로그
- 날짜별 파일 자동 전환 + N일 보존 정책 (기본 30일)
- Text / CSV 이중 포맷
- `lock(_lock)` 다중 스레드 안전
- Mirror Copy 옵션 (감시 폴더 동기화)
- IDisposable 구현 (리소스 안전 해제)

### 7-5. 계층적 레이어 분리
- XCommonLib: 어떤 장비에도 재사용 가능한 기반 (변경 금지)
- TrimControl: 장비별 커스터마이징 영역
- 의존 방향: TrimControl → XCommonLib (역방향 없음)

### 7-6. 알람 코드 외부화
- CSV 파일로 알람 맵 관리 → 리컴파일 없이 알람 메시지 수정 가능
- Level "S"(Stop) vs "W"(Warning) 분류

### 7-7. EtherCAT/SSCNET 자동 복구
- SSCNET 링크 단절 시 SIIIH(0x74) 재스캔 명령 자동 발사 후 재연결

---

## 8. 위험 요소 및 개선 필요 항목

### [위험-1] Thread.Abort() — Non-stop 장비에서 가장 위험
**위치:** `XSequence.Exit()` (XSequence.cs:66)
```csharp
seqThread.Abort();  // ThreadAbortException → finally 미실행 가능
```
**위험:** 모션 이동 중 Abort 시 서보 상태 불확정, HW 자원 미해제  
**해결:**
```csharp
// cancellationToken.Cancel() 후 Join만 사용
// Sequence() 내부에서 cancellationToken.IsCancellationRequested 주기적 확인
if (!seqThread.Join(3000))
    /* 로그 기록 후 프로그램 종료 처리 (Abort 대신) */;
```

### [위험-2] Sequence 스레드 내 MessageBox.Show()
**위치:** `ZMainSequence.Sequence()` catch, `ZMainController.Initialize()`
```csharp
catch (Exception e) { MessageBox.Show(e.ToString()); }
```
**위험:** Non-stop 장비에서 운전자가 확인할 때까지 모든 제어 완전 정지  
**해결:** `TnbDefine.SetAlarm(알람ID)` + `m_zMainLog.TextOut()` 로 대체

### [위험-3] ~~XCommon.BasePath 하드코딩~~ — ✅ **2026-05-03 해결 완료**
**해결 방식:** `XCommon.cs:271` `FindPlatformRoot()` 구현 — 실행 파일 상위 폴더를 타고 올라가며 `Bin/`+`Lib/` 폴더가 동시에 존재하는 위치를 플랫폼 루트로 결정. 어떤 PC/경로에서도 자동 탐지.  
**추가:** `XCommon.SetLogPath(string)` 추가, `MainFrame.cs:65`에서 `ZConfig.Instance.System.LogPath`로 로그 경로 동적 주입하는 패턴 완성.

### [위험-4] 알람 발생마다 SQLite 연결 생성/해제
**위치:** `ZAlarm.AddAlarm()` (ZAlarm.cs)
```csharp
var zSqlite = new XSqlite();
zSqlite.Open(dbPath);      // 매 알람마다 연결
zSqlite.InsertAlarm(...);
zSqlite.Close();            // 매 알람마다 해제
```
**위험:** 연결 실패 시 알람 이력 유실, 연속 알람 시 성능 저하  
**해결:** 싱글톤 DB 연결 유지 또는 ConcurrentQueue 기반 비동기 기록

### [위험-5] CheckInterlock() 미구현
**위치:** `ZMainSequence.Sequence()` (ZMainSequence.cs:93)
```csharp
private void CheckInterlock() { /* 비어있음 */ }
```
**위험:** E-STOP, 도어 오픈, 에어 압력 등 안전 인터록 무시  
**필요 구현:**
```csharp
private void CheckInterlock()
{
    // Emergency 확인 → 전축 즉시 정지 + 알람
    // Door Open 확인
    // Air Pressure 확인
    // Safety Curtain 확인
}
```

### [위험-6] Thread.Sleep(10) 중복 — 실제 11ms 주기
**위치:** `ZMainSequence.Sequence()` 마지막 + `XSequence.ThreadPool()` Sleep(1)
```csharp
// ZMainSequence.Sequence() 끝:
Thread.Sleep(10);
// XSequence.ThreadPool() 에도:
Thread.Sleep(1);
```
**위험:** 실제 11ms 스캔 → 고속 공정 응답성 저하  
**해결:** Sequence() 내 Sleep 제거, Stopwatch로 실제 경과시간 기반 가변 Sleep 적용

### [주의-7] Rck 동글 예외 처리 없음
**위치:** `XSequence.cs` (생성자, ThreadPool)
```csharp
Rck.TryOpenOnce();  // 동글 미연결 시 예외 → 생성자에서 throw
Rck.CheckNow();     // 매 루프 → 동글 분리 시 스레드 비정상 종료
```
**해결:** try-catch 추가 + 동글 에러 시 알람 코드로 전환

### [주의-8] CheckInitialEnd() 루프 버그
**위치:** `ZMainSequence.cs:73`
```csharp
// ZSUB_UNIT_ID.MAX = 1 이면 루프 미실행 → 항상 즉시 초기화 완료 처리
for(int i=1; i < (int)TnbDefine.ZSUB_UNIT_ID.MAX; i++)
```
**해결:** 실제 서브유닛 추가 시 ZSUB_UNIT_ID.MAX 값과 unitList 인덱스 일치 확인

### [주의-9] GetSubUnit() 인덱스 범위 검사 없음
**위치:** `ZMainData.cs:48`
```csharp
return _unitList[(int)nID];  // 범위 초과 시 IndexOutOfRangeException
```

---

## 9. 현재 진행 현황 (2026-05-03 코드 직접 분석)

### 9-1. 레이어별 완성도 요약

| 레이어 | 완성도 | 비고 |
|--------|--------|------|
| XCommonLib (기반) | **85%** | 핵심 기능 완성, 일부 버그 잔존 |
| TrimControl/Common | **70%** | 데이터/설정 구조 완성, 시퀀스 연결 미흡 |
| TrimControl/Sequence | **35%** | 서브 시퀀스 2개만 실질 구현, ZMainSequence 미연결 |
| TrimControl/Forms | **30%** | MaintenanceDioForm만 완성, AutoMainForm 빈 폼 |

---

### 9-2. 완성된 파일별 상세

#### XCommonLib
| 파일 | 상태 | 비고 |
|------|------|------|
| `XCommon.cs` | ✅ 완성 | `FindPlatformRoot()` 동적 경로, `SetLogPath()` 추가됨 |
| `XSequence.cs` | ⚠️ 골격 완성 | CancellationToken 구조 있음, `Thread.Abort()` 잔존 |
| `XUnit.cs` | ✅ 완성 | lock 패턴 정상 |
| `XLog.cs` | ✅ 완성 | 롤링, Mirror, IDisposable 모두 구현 |
| `XAjinMotionQI/Item` | ✅ 완성 | EtherCAT/SSCNET, 2ms 폴링 스레드 |
| `XAjinDIO/Item` | ✅ 완성 | |
| `XSqlite.cs` | ✅ 완성 | |
| Forms (6개) | ✅ 완성 | Modal/Modaless 다이얼로그 |

#### TrimControl/Common
| 파일 | 상태 | 비고 |
|------|------|------|
| `TNBDefine.cs` | ✅ 완성 | DioIndex 288점, MotionId 17축, AlarmId, 경로 모두 정의 |
| `ZConfig.cs` | ✅ 완성 | ZSystem/ZDrivers(HEATER,VISION_SW)/ZTeaching INI R/W |
| `ZMainData.cs` | ⚠️ 미흡 | `_unitList`에 PreLoadPicker 미등록 (아래 주의-10 참조) |
| `ZMainController.cs` | ⚠️ 미흡 | DIO/모션 초기화 연결됨, `MessageBox` 잔존 |
| `ZAlarm.cs` | ⚠️ 미흡 | CSV 로드/Level 분류 정상, 매 알람 SQLite 연결 잔존 |
| `ZEquipmentUnit.cs` | ✅ 완성 | `MANUAL_CMD_ID` 정의 |
| `ZTeaching.cs` | ⚠️ 부분 완성 | LoadPicker 3좌표만 구현, UnloadPicker/Stage Save 미구현 |
| `UnitLoadPicker.cs` | ✅ 완성 | |
| `UnitPreLoadPicker.cs` | ✅ 완성 | |

#### TrimControl/Sequence
| 파일 | 상태 | 비고 |
|------|------|------|
| `ZMainSequence.cs` | ❌ 골격만 | AUTO/INITIALIZE 블록 비어있음, 서브 시퀀스 인스턴스 없음 |
| `LoadPickerSequence.cs` | ⚠️ 상당부분 구현 | Auto step 0~800 구현, step 900 미완성, Initialize 미완성 |
| `PreLoadPickerSequence.cs` | ⚠️ 상당부분 구현 | LoadPickerSequence와 거의 동일한 코드 (중복 문제) |
| `TableSequence.cs` | ❌ 빈 클래스 | 클래스 선언만 |
| `PreBufferSequence.cs` | ❌ 빈 클래스 | 클래스 선언만 |
| `UnloadPickerSequence.cs` | ❌ 빈 클래스 | 클래스 선언만 |

#### TrimControl/Forms
| 파일 | 상태 | 비고 |
|------|------|------|
| `MainFrame.cs` | ✅ 완성 | 탭 네비게이션, 자식 폼 관리, 시퀀스 시작/종료, 로그 경로 주입 |
| `MaintenanceDioForm.cs` | ✅ 완성 | 32점 페이지 단위 표시, Output 클릭 토글, 타이머 실시간 갱신 |
| `AutoMainForm.cs` | ❌ 빈 폼 | `InitializeComponent()` 호출만 있음 |
| 나머지 Forms (12개) | 🔍 미확인 | Config/History/Maintenance 계열 — 내용 추가 확인 필요 |

---

### 9-3. 신규 발견 문제

#### [신규-10] ZMainSequence가 서브 시퀀스를 호출하지 않음 — **가장 큰 구조적 공백**
`LoadPickerSequence`, `PreLoadPickerSequence`가 구현되어 있지만 `ZMainSequence.Sequence()` 내부에 인스턴스 생성 및 호출 코드가 없어 **런타임에서 실행되지 않는 상태**.

```csharp
// ZMainSequence에 아래와 같은 연결 코드가 없음
private LoadPickerSequence _ldPickerSeq;
private PreLoadPickerSequence _preLdPickerSeq;
// → Sequence() 내에서 호출되어야 함
```

#### [신규-11] LoadPickerSequence ↔ PreLoadPickerSequence 코드 중복
두 파일의 내용이 거의 동일 (복사 수준). 공통 베이스 클래스 또는 헬퍼 메서드로 추출해야 유지보수 가능.

#### [신규-12] ZMainData._unitList에 PreLoadPicker 미등록
`ZMainData._Initialize()` (ZMainData.cs:40~46) 에서 `_unitList.Add(_unitPreLoadPicker)` 코드가 없음.  
→ `CheckInitialEnd()` 루프 검사에서 PreLoadPicker 초기화 완료가 무시됨.

#### [신규-13] ZTeaching ReadFileData/WriteFileData 불완전
`ReadFileData()`는 LoadPicker 3좌표만 읽음. UnloadPicker/Stage 좌표는 Read/Write 모두 미구현.

---

### 9-4. Base Code 완성을 위한 미구현 항목 (갱신)

| 항목 | 현재 상태 | 우선순위 | 비고 |
|------|----------|----------|------|
| **서브 시퀀스 연결** | `ZMainSequence`에 인스턴스 없음 | **최우선** | 실행 흐름 자체가 없음 |
| **E-STOP / Interlock** | `CheckInterlock()` 비어있음 | **최우선** | 안전 필수 |
| **Auto 시퀀스** | `RUN_MODE.AUTO` 블록 비어있음 | 높음 | 실제 공정 |
| **Initialize 시퀀스** | `INITIALIZE_START` 블록 비어있음 | 높음 | 원점 복귀 |
| **LoadPickerSeq.Initialize()** | `SeqPickerZHome()` 주석처리됨 | 높음 | 원점복귀 시퀀스 미구현 |
| **ZMainData 유닛 등록** | PreLoadPicker 누락 | 높음 | 초기화 완료 판단 오류 원인 |
| **Recovery 모드** | `RUN_MODE.RECOVERY` 정의만 | 중간 | 에러 복구 |
| **WatchDog** | 없음 | 중간 | 시퀀스 생존 감시 |
| **DIO 초기화** | `InitDIO()` 비어있음 | 중간 | 출력 초기 상태 |
| **ZTeaching 나머지 좌표** | UnloadPicker/Stage R/W 미구현 | 중간 | |
| **Lot 추적** | 데이터 구조만 존재 | 중간 | MES 연동 준비 |
| **AutoMainForm UI** | 빈 폼 | 중간 | 자동 운전 화면 없음 |
| **PreBuffer/Table/Unload 시퀀스** | 빈 클래스 3개 | 낮음 | |
| **Host Communication** | 없음 | 낮음 | SECS/GEM 등 |

---

## 10. SRC vs SRC_Native 비교 (참고 전용 - SRC_Native는 수정 금지)

### 핵심 결론
> **상위 아키텍처(TrimControl + XCommonLib 구조)는 동일하다.**  
> 차이는 오직 최하단 DLL 레이어 — Rockey4ND 동글에 접근하는 방식만 다르다.

### DLL 레이어 구조 비교

```
┌──────────────────────────────────────────────────────┐
│           TrimControl (Application Layer)             │
│   ZMainSequence / ZMainData / ZConfig / ZAlarm ...   │  ← 양쪽 동일
├──────────────────────────────────────────────────────┤
│                   XCommonLib                          │
│       XSequence / XLog / XUnit / XAjinMotionQI       │  ← 양쪽 동일
├───────────────────────┬──────────────────────────────┤
│         SRC           │         SRC_Native            │
│                       │                              │
│   Systems.Bwon.dll    │   RckNative.dll  (C++ 빌드)  │
│   (C# 관리형 DLL)     │   XCore.dll      (C++ 빌드)  │
│                       │                              │
│  using Systems.Bwon;  │  [DllImport("RckNative.dll")]│
│  Rck.TryOpenOnce()    │  NativeWatch.Rck_TryOpenOnce │
│  Rck.CheckNow()       │  NativeWatch.Rck_CheckNow    │
├───────────────────────┴──────────────────────────────┤
│              Rockey4ND_X64.dll  (공통, 변경 없음)     │
│              Ajin AXL — EtherCAT / SSCNET            │
└──────────────────────────────────────────────────────┘
```

### SRC_Native의 C++ DLL 2개 상세

#### `RckNative.dll` — 라이선스 동글 C++ 래퍼
- `Rockey4ND_X64.dll`을 C++에서 직접 호출하여 C API로 재노출
- C#에서 `[DllImport("RckNative.dll", CallingConvention.Cdecl)]`로 P/Invoke
- 노출 함수: `Rck_Initialize`, `Rck_TryOpenOnce`, `Rck_CheckNow`, `Rck_SetGraceMinutes`, `Rck_GetRemainingGraceSeconds`, `Rck_GetLastError`

#### `XCore.dll` (`XCoreSeq`) — 네이티브 시퀀스 엔진
- C# `Thread` 클래스 대신 `std::thread` + `std::atomic<bool>` 사용 → CLR 오버헤드 없음
- `Thread.Abort()` 문제 원천 차단: `cancel.store(true)` → `worker.join()` 으로 완전 종료
- 콜백 방식: `XSeq_SetCallbacks(init_cb, seq_cb, userData)` → C#에서 함수 포인터 전달
- API: `XSeq_Create` / `XSeq_Start` / `XSeq_Exit` / `XSeq_IsRunning` / `XSeq_SetSleepMillis`
- 예외 삼킴(swallow)으로 워커 스레드 크래시 방지

### XSequence 동글 처리 방식 비교

| 항목 | SRC | SRC_Native |
|------|-----|-----------|
| 접근 방식 | C# 관리형 DLL (`Systems.Bwon`) | C++ 네이티브 DLL (`RckNative`) |
| WatchDog | 없음 (매 루프 단순 체크) | **구현됨** — 15초 주기, 그레이스 30분 |
| 동글 실패 시 | 예외 처리 없어 스레드 크래시 가능 | `OnWatchdogExpired()` virtual → `Application.Exit()` |
| DLL 부재 처리 | 없음 | `DllNotFoundException` / `BadImageFormatException` catch |

### 파일 존재 차이

| 구분 | 파일 목록 |
|------|----------|
| **SRC에만 있음** | `UnitLoadPicker.cs`, `UnitPreLoadPicker.cs` |
| (TrimControl) | `ConfigTeachingForm.cs` |
| | `LoadPickerSequence.cs`, `PreLoadPickerSequence.cs` |
| | `PreBufferSequence.cs`, `TableSequence.cs`, `UnloadPickerSequence.cs` |
| | `XAjinDIO.cs`, `XAjinDIOItem.cs`, `XDriversCommon.cs` |
| **SRC_Native에만 있음** | `ZRobotStatus.cs` |
| (TrimControl) | `RckNative/` (C++ 프로젝트), `XCore/` (C++ 프로젝트) |

### 나머지 코드 차이 (아키텍처 차이 아님)
아래 차이들은 두 버전이 **서로 다른 실제 장비 프로젝트에 각자 적용되면서 갈라진 것**이며, 설계 차이가 아니다.

| 항목 | SRC | SRC_Native | 비고 |
|------|-----|-----------|------|
| SimulationMode | `true` | `false` | 개발 vs 실장비 |
| ZConfig 드라이버 | 2개 (HEATER, VISION_SW) | 10개 (LASER, TRIGGER, POWERMETER×2, BCR, DUST_COLLECTOR, THERMO-CON, WEB×2, VISION_SW) | 실장비 반영 |
| 네이밍 스타일 | C# Auto-property, `_camelCase` | private field + property, `m_z` prefix | 스타일 차이 |
| XLog API | `OpenText()` / `OpenCsv()` / `CsvOut()` | `OpenFile()` / `OpenFile2()` / `TextOut2()` | SRC가 리팩토링 버전 |
| MotionId / DioIndex | 17축 / 288점 정의 | 미정의 | SRC에 실장비 I/O 맵 반영 |

### SRC_Native에서 SRC로 가져올 가치가 있는 것

| 항목 | 이유 |
|------|------|
| XSequence WatchDog 구조 | `EnsureWatchdog()` + `OnWatchdogExpired()` virtual 패턴이 훨씬 견고 |
| ZConfig 드라이버 10개 목록 | 실제 장비에서 사용된 드라이버 종류 참고용 |
| `ZRobotStatus.cs` | 로봇 상태 관리 클래스 — Base Code 포함 검토 |
| XCore.dll 아이디어 | 고성능이 필요한 경우 네이티브 시퀀스 엔진 옵션으로 보존 |

---

## 11. 개선 우선순위 로드맵 (진행 현황 갱신)

```
Phase 1 - 즉시 수정 (Reliability 위협 제거)
  ① Thread.Abort() → CancellationToken 자발 종료로 교체       ❌ 미완
  ② Sequence 스레드 내 MessageBox.Show() 제거                 ❌ 미완
  ③ XCommon.BasePath 하드코딩 → 동적 경로 주입               ✅ 완료 (2026-05-03)
  ④ CheckInterlock() 기본 구현 (E-STOP 최소)                  ❌ 미완
  ⑤ Rck 동글 try-catch 추가                                   ❌ 미완

Phase 1-추가 - 실행 흐름 복구 (신규 발견)
  ⑭ ZMainSequence에 서브 시퀀스 인스턴스 연결                 ❌ 미완
  ⑮ ZMainData._unitList에 PreLoadPicker 등록                  ❌ 미완

Phase 2 - 핵심 기능 구현 (Base Code 완성)
  ⑥ Initialize 시퀀스 구현 (원점복귀 + 완료 판단)             ❌ 미완
  ⑦ Auto 시퀀스 뼈대 구현                                     ❌ 미완
  ⑧ Recovery 모드 구현                                        ❌ 미완
  ⑨ WatchDog 구현                                             ❌ 미완

Phase 3 - 안정화 (Non-stop 최적화)
  ⑩ SQLite 연결 싱글톤화                                      ❌ 미완
  ⑪ 스캔 타임 최적화 (Stopwatch 기반 가변 Sleep)              ❌ 미완
  ⑫ GetSubUnit() 범위 검사 추가                               ❌ 미완
  ⑬ CheckInitialEnd() 루프 버그 수정                          ❌ 미완
  ⑯ LoadPickerSeq / PreLoadPickerSeq 코드 중복 제거           ❌ 미완
  ⑰ ZTeaching UnloadPicker/Stage R/W 완성                    ❌ 미완
```

---

*최초 작성: 2026-04-23 / 최종 갱신: 2026-05-03 (코드 직접 분석 반영)*
