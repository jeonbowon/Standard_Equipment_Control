# 범용 장비 제어 표준 아키텍처
# Standard Equipment Control Architecture

반도체 및 산업용 장비의 특수성(High-Speed, Non-stop, Reliability)을 고려하여,
어떤 프로젝트에서도 즉시 현장 투입이 가능한 범용 장비 제어 표준 아키텍처 명세서이다.

---

## 1. 통합 Base Code 핵심 구성 요소 (Full Stack)

### ① Framework Core (기반 기술)

- **Dependency Injection (DI) 컨테이너**: 하드웨어 드라이버와 로직을 분리하여, 실제 장비 없이도 시뮬레이션 드라이버를 즉시 교체 주입할 수 있는 구조.
- **Multi-Threading & Sync**: 장비 제어(Real-time성)와 UI/DB 작업을 분리하기 위한 Thread 관리 및 자원 동기화(Mutex, Semaphore) 모듈.
- **Global Exception Handler**: 프로그램 비정상 종료를 방지하고, Crash 발생 시 덤프 파일이나 로그를 남기는 장치.

### ② Base Sequence (공정 제어)

- **State Machine (FSM)**: Initial, Idle, Run, Pause, Stop, Error, Aborting 등 장비 표준 상태 정의.
- **Unit/Module Sequence**: 장비를 구성하는 각 유닛별 독립 시퀀스 제어 및 상호 인터로크(Interlock) 관리.
- **Dry Run Mode**: 하드웨어 I/O를 가상화하여 로직만 테스트할 수 있는 모드 내장.

### ③ Interface Driver (연동 확장성)

- **Standard Interface Class**: 모든 드라이버의 부모가 되는 추상 클래스(Open, Close, Send, Receive 정의).
- **기본 탑재 드라이버**:
  - **TCP/IP & Serial (UART)**: 상위 호스트 및 각종 센서 통신용.
  - **PLC/IO Link**: CC-Link, EtherCAT 등 산업용 프로토콜 라이브러리 인터페이스.
  - **Vision System Link**: 검사기와의 데이터 송수신 및 결과 매칭 모듈.
  - **Motion**: 모션 컨트롤러 연동.

### ④ Data & Recipe Management (데이터 관리)

- **Database (SQLite/PostgreSQL)**: 검사 결과, 제품 정보, 통계 데이터 저장용.
- **Recipe System**: 공정 파라미터를 모델별로 관리하고, 변경 이력(Audit Trail)을 추적하는 기능.
- **Config (System Setup)**: 장비 고유 사정(Offset, IP 주소, 모터 파라미터 등)을 관리하는 파일/DB.

### ⑤ Alarm & Logging (신뢰성)

- **Alarm Manager**: 에러 발생 시 UI 팝업, 타워램프 제어, 시퀀스 정지 여부를 결정하는 등급별 관리.
- **Structured Logging**:
  - **System Log**: 프로그램 구동 관련.
  - **Sequence Log**: 장비 동작 순서 및 타임아웃 기록.
  - **Communication Log**: 외부 장비와의 Raw Data 송수신 기록.

### ⑥ UI/UX Base (사용자 인터페이스)

- **Authority Management**: 로그인 레벨(Operator, Engineer, Maker)에 따른 메뉴 접근 제한.
- **Localization**: 다국어 지원(한국어, 영어, 중국어 등)을 위한 리소스 관리 체계.
- **Real-time Dashboard**: I/O 상태, 모터 위치, 공정 진행률을 실시간 시각화하는 위젯 세트.
