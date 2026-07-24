# Vision / Align Mark 모듈 설계 문서

> 이 문서는 비전(정렬 마크 검출) 모듈을 이 장비 플랫폼(C#)에 도입하기 위한 **설계 결정과 근거**를 정리한 것이다.
> 별도 분석 세션에서 기존 할콘(Halcon) 기반 C++ 장비코드(`D:\Applications\FITO_NSMT`)를 참고자료로 분석한 결과를 바탕으로 한다.
> 작업 시작 전 이 문서의 "핵심 결정"과 "미결 사항"을 먼저 확인한다.

최종 갱신: 2026-07-23

---

## 1. 목표 및 범위

- **목표**: 이 장비(C#)에 넣을 **Align Mark 검출 모듈**을 신규 개발한다.
- **주 대상**: **십자(＋) 마크**, **모서리(코너) 마크**. 좌·우 2개 마크로 위치 + 회전을 정렬한다.
- **산출물**: 카메라/그래버로 취득한 이미지에서 마크의 서브픽셀 위치·각도를 구해 스테이지 보정값을 반환하는 C# 모듈.
- **현 단계**: 프레임그래버·카메라 **미정**. 저장된 이미지 기준으로 **처리 알고리즘부터** 개발한다(취득은 나중에 결합).

---

## 2. 핵심 결정 사항

### 결정: 정렬 처리 라이브러리 = **OpenCvSharp** (직접 구현)

| 항목 | 결정 |
|------|------|
| 처리 라이브러리 | **OpenCvSharp** (NuGet: `OpenCvSharp4` + `OpenCvSharp4.runtime.win`) |
| 라이선스 | Apache-2.0 (OpenCV도 Apache-2.0) — **상용 무료, 대당 비용 0** |
| 언어 | C# 단일 (장비코드와 통일) |
| 상용(할콘/MIL/Euresys) | **미채택** — 십자 얼라인엔 오버스펙 + 대당 라이선스 비용 |

### 근거

1. **십자·코너 얼라인은 머신비전에서 가장 표준적인 작업**이다. 상용이 빛나는 "임의 형상 매칭·복잡한 결함검사·딥러닝"이 필요 없다.
2. OpenCvSharp의 계산은 **네이티브 OpenCV(C++)에서 실행**되므로 성능은 C/C++과 사실상 동일하다. "C로 짜야 빠르다"는 이 경우 성립하지 않는다(계산을 쓰는 언어 ≠ 실행되는 언어).
3. **양산 원가**: 상용은 장비 대당 런타임/모듈 라이선스가 붙는다. OpenCvSharp는 대수 무관 0원 — 출하량이 많을수록 격차가 커진다.
4. **하드웨어 미정 단계에서 락인 없음**: 특정 그래버/상용 라이브러리에 지금 묶이지 않는다.

### 미래 대비 — 인터페이스로 분리

나중에 상용으로 갈아탈 여지를 남기기 위해, 정렬 구현을 인터페이스 뒤에 둔다.

```csharp
public interface IAlignFinder
{
    AlignResult Find(FrameData frame, MarkConfig config);
}
// 지금: OpenCvAlignFinder   →   필요시: EuresysAlignFinder / MilAlignFinder 로 교체
```

---

## 3. 상용 라이브러리 비교 (참고)

| | OpenCvSharp | 할콘 (현 FITO 코드) | MIL (Matrox) | Euresys Open eVision |
|---|---|---|---|---|
| 성격 | 오픈소스 범용 | 종합 상용 | 종합 상용(할콘급) | 모듈형 상용 |
| 정렬/계측 | 함수 조합해 직접 구현 | 강력 | 강력(Metrology, Model Finder) | 강력(**EasyGauge**, EasyFind) |
| 형상매칭 | 약함(직접 구현) | 매우 강함 | 매우 강함 | 강함 |
| C#/.NET API | ✅ | ✅ | ✅ | ✅ |
| 개발 비용 | 무료 | 유료 | 평가 무료 | 평가 무료 |
| **배포(대당)** | **0원** | 대당 유료 | 대당 유료 | 대당 모듈 유료 |

- **MIL ≈ Euresys**: 같은 상용 카테고리. MIL은 포괄적·패턴매칭 강함(할콘급), Euresys는 모듈형·경량.
- 상용 과금(Euresys 기준): **모듈별 × 배포 대수**. 라이선스는 소프트웨어 라이선스 / USB 동글 / Euresys 그래버 호스팅 중 하나에 담김. **개발은 평가판 무료**, 배포 시 유료.
- **상용을 재고할 시점**: 정밀도가 극한(±0.05px 미만)·조명 열악, 턴키+기술지원 필요, 또는 정렬을 넘어 복잡한 결함검사·딥러닝까지 한 라이브러리로 통합할 때. → 십자 얼라인만이면 해당 없음.

---

## 4. 아키텍처 — 취득(Acquisition)과 처리(Processing) 분리

```
[카메라] → [그래버/네트워크] → [취득 SDK]  → 이미지(FrameData) → [처리: OpenCvSharp 정렬] → 보정값
             (CXP/GigE/USB3)     (eGrabber 등)                     (IAlignFinder 구현)
```

- **취득과 처리는 독립적으로 선택**한다. 취득 방식이 바뀌어도 처리 코드는 그대로 둔다.
- 취득 계층이 카메라별 차이(픽셀 포맷·stride)를 흡수해서, 처리 계층에는 **정규화된 `FrameData`**만 넘긴다.

### 취득 하드웨어/방식 (참고)

| 방식 | 연결 | 그래버 | 표준 |
|---|---|---|---|
| CoaXPress (CXP) | 동축케이블 + PCIe 그래버 카드 | 필요 | Euresys **Coaxlink** |
| Camera Link | 전용 케이블 + 그래버 | 필요 | Euresys **Grablink** |
| GigE Vision | LAN 선 (PC NIC) | 불필요 | GigE Vision |
| USB3 Vision | USB3 케이블 | 불필요 | USB3 Vision |

- **eGrabber**: Euresys 취득 SDK(하드웨어 아님). Coaxlink/Grablink 구동 + GigE/USB3도 GenTL 프로듀서로 지원. **eGrabber Studio**는 라이브 영상·속성(노출/게인/화이트밸런스=GenICam features) 설정용 GUI.
- **GenICam / GenTL 표준** 덕에 특정 벤더에 영구 종속되지 않는다.
- ⚠️ eGrabber는 **취득까지**만. 정렬 등 처리는 별도(OpenCvSharp / Open eVision).

---

## 5. Align Mark 검출 알고리즘

### 원칙 — "이진화 비교"가 아니라 "에지 기하"로 푼다

- 하드 이진화(threshold)는 조명 변화에 취약해 마크 중심이 밀린다 → 정밀 정렬에 부적합.
- 십자·코너는 **직선들의 교점**이라는 기하 구조가 명확하므로 에지-그래디언트 기반으로 푼다.
- 실무는 2단계: **① 대략 위치(템플릿/이진화 허용) → ② 정밀(에지 기하로 서브픽셀 확정)**. 정밀도는 ②에서 나온다.

### 십자(＋) 마크 파이프라인

```
1. 마크 ROI 잘라내기 (좌·우 각각)
2. 에지 검출                Cv2.Canny            ← 하드 이진화 지양
3. 두 방향 직선 검출·피팅    Cv2.HoughLinesP → 최소자승 직선 피팅
4. 두 직선 교점 = 마크 중심  (서브픽셀)
5. 직선 기울기 = 각도 참고
```

### 코너(모서리) 마크

```
1. 대략 위치 잡기
2. Cv2.CornerSubPix         ← 그래디언트로 코너를 서브픽셀 보정
   (또는 두 에지 직선 피팅 → 교점)
```

### 좌·우 2마크 → 위치 + 회전 (핵심)

- **마크 1개** = 위치(X,Y)만. **마크 2개(좌·우)** = 긴 기준선(baseline)으로 회전까지 정확.
- **각도 정밀도 ≈ (마크 중심 오차) ÷ (두 마크 간 거리)** → 마크가 멀수록(지렛대 효과) 각도가 정밀. 그래서 마크를 양 끝단에 배치.
- 두 마크는 "회전을 푸는 구조", 각 중심 서브픽셀은 "입력 품질" — 둘 다 필요(상충 아님).

```csharp
// 기준(설계) 좌표 → 측정(현재) 좌표, 각각 좌·우
Point2f[] refPts = { L_ref, R_ref };
Point2f[] curPts = { L_meas, R_meas };   // 각각 서브픽셀

Mat M = Cv2.EstimateAffinePartial2D(refPts, curPts);  // 이동+회전(+균일스케일)
// 직접 계산: angle = Atan2(R.Y-L.Y, R.X-L.X) - Atan2(Rref.Y-Lref.Y, Rref.X-Lref.X)
```

- 마크 3개 이상이면 완전 어파인(비직교 왜곡)·오검출 제거까지 가능.

### 데이터 구조(초안)

```csharp
public struct AlignResult {
    public bool     Found;
    public Point2f  Left, Right;    // 두 마크 서브픽셀 중심
    public double   AngleDeg;       // 회전
    public double   OffsetX, OffsetY;  // 이동
    public double   Scale;          // (선택)
    public double   Score;
}

public struct MarkConfig {
    public Rect   LeftRoi, RightRoi;
    public Point2f LeftRef, RightRef;   // 기준 좌표
    public bool   DarkMarkOnBright;     // 마크 극성 (미확정 — 아래 미결 참조)
    public MarkType Type;               // Cross / Corner
    // Canny 임계, 직선 검출 파라미터 등
}
```

---

## 6. 취득 → 처리 데이터 핸드오프

- grab한 데이터는 결국 **바이트 버퍼(`IntPtr`/`byte[]`)** 이지만, **버퍼 하나만으론 부족**하다. 함께 필요: **Width, Height, PixelFormat, Stride(line pitch)**.
- **카메라마다 다른 것 = 픽셀 포맷과 pitch**. 취득 API 호출은 SDK별로 다르나, 받아오는 정보 구조는 표준(GenTL)이라 동일.

| 픽셀 포맷 | 구조 | 처리 |
|---|---|---|
| Mono8 | 1바이트/픽셀 | `CV_8UC1` 그대로 |
| Mono10/12/16 | 2바이트/픽셀 | `CV_16UC1` |
| BayerRG8 등 | 베이어 원본 | **디베이어** 필요 |
| RGB8/BGR8 | 3바이트/픽셀 | 채널 순서 주의 |

```csharp
// Mono8 → Mat 래핑 (복사 없음)
using var mat = new Mat(height, width, MatType.CV_8UC1, ptr, stride);
var work = mat.Clone();   // grab 버퍼는 곧 반환되므로 필요시 복사

// 베이어 컬러:
Cv2.CvtColor(bayer, bgr, ColorConversionCodes.BayerRG2BGR);
```

- ⚠️ **버퍼 수명**: grab 버퍼는 grabber 소유(DMA)라 곧 반환. 처리에 시간이 걸리면 `Clone()` 또는 반환 전 처리.

```csharp
// 취득 계층이 카메라별 차이를 흡수해 넘기는 정규화 구조
public struct FrameData {
    public IntPtr Ptr;         // 또는 byte[]
    public int    Width, Height, Stride;
    public PixelFormat Format; // Mono8, BayerRG8, BGR8...
}
```

---

## 7. 정밀도 검증 방침

- 정렬의 핵심 품질 지표 = **위치 반복정밀도(repeatability)**.
- OpenCvSharp의 `Moments` 중심 / `MinEnclosingCircle` / `CornerSubPix` / 직선피팅은 서브픽셀을 준다.
- **실제 마크 이미지 여러 장으로 ±몇 px 반복되는지 측정**해 요구사양 충족 여부만 확인한다. 대부분의 얼라인 용도엔 OpenCV로 충분하다.
- 요구 정밀도가 극한이면(±0.05px 미만) 그때 상용(EasyGauge 등) 재검토.

---

## 8. 참고 코드 (FITO_NSMT) 평가

경로: `D:\Applications\FITO_NSMT` (C++/MFC/할콘, **읽기 전용 참고자료**).

- **할콘 사용처**: 주로 `InspectionManager.cpp`. 활성 할콘 연산 약 272곳. 형상매칭(`FindShapeModel`)은 **홀 패턴 정렬**에 사용(별도 align mark 없음 — 홀 배열 자체를 기준삼음).
- **자체 라이브러리 `CIprocess`**(`Iprocess.cpp`, 약 7,175줄): 할콘 없이 순수 C++로 작성된 영상처리. **기초 연산(이진화·라벨링·모폴로지·Blob·기하·워프·프로파일·Canny·원피팅)은 실사용 중이며 쓸만함.** 단 **형상매칭 함수(`Find_Pyramid_Match` 등)는 스텁/하드코딩 실험 코드로 사용 불가**.
- **십자 얼라인 관점 참고가치**: **낮음.** FITO의 정렬은 "홀 패턴 형상매칭"이라 깔끔한 십자·코너 정렬과 방식이 다름. 십자 얼라인은 표준 기법이라 OpenCV 문서만으로 충분.
- **다시 필요해지는 시점**: 정렬을 넘어 이 장비의 **결함검사 로직까지 재현·확장**할 때 레시피·파라미터 참고용.
- **결론**: 이 C++ 코드는 **컴파일/포팅/DLL화 불필요.** 정렬 모듈은 C#로 새로 시작.

> 참고: FITO 코드를 VS2022에서 열면 v140 툴셋 리타겟 안내가 뜬다 → **취소(빌드 불필요, 읽기만).** 확인을 누르면 참고 원본이 변조되고 오류만 발생.

---

## 9. 미결 사항 / 다음 단계

### 미결 (사용자 확인 필요)

1. **마크 극성**: 밝은 배경의 어두운 마크인가, 어두운 배경의 밝은 마크인가? → Canny·직선 검출 파라미터 결정에 필요.
2. **마크 형상**: 십자(＋) 확정인가, 코너도 함께인가?
3. **요구 위치 정밀도**: ±몇 px(또는 ±µm + 픽셀분해능)? → OpenCV 충분성 판단.
4. **카메라 종류**: 흑백(Mono, 권장) vs 컬러(베이어). 얼라인은 보통 흑백 유리.

### 다음 단계

1. 대상 C# 프로젝트에 **OpenCvSharp4 NuGet 설치**.
2. `IAlignFinder` / `AlignResult` / `MarkConfig` / `FrameData` 골격 작성.
3. `OpenCvAlignFinder` **프로토타입** 작성 (십자=에지→직선교점, 좌·우 2마크→`EstimateAffinePartial2D`).
4. **실제 마크 이미지로 정밀도 검증** → 파라미터 튜닝.
5. 장비 시퀀스에 통합 (스테이지 보정값 연동).

---

## 10. 용어 정리

| 용어 | 의미 |
|---|---|
| **Align Mark** | 정렬 기준 마크(십자·코너 등). 부품 위치·각도를 잡는 기준 |
| **형상매칭(Shape Matching)** | 미리 가르친 형상을 이미지에서 위치+각도로 찾는 기술(할콘 FindShapeModel 등) |
| **서브픽셀(sub-pixel)** | 정수 픽셀보다 세밀한 소수 단위 위치 정밀도 |
| **베이스라인(baseline)** | 두 마크 중심을 잇는 거리. 길수록 각도 정밀 |
| **디베이어(demosaic)** | 베이어 원본을 RGB로 복원 |
| **stride / line pitch** | 이미지 한 줄의 실제 바이트 수(패딩 포함) |
| **GenICam / GenTL** | 머신비전 카메라·SDK 표준. 벤더 종속을 줄임 |
| **eGrabber** | Euresys 취득 SDK (Coaxlink/Grablink 구동). 처리 기능 없음 |
| **Open eVision** | Euresys 처리 라이브러리 (EasyGauge 등). 유료 모듈 |
