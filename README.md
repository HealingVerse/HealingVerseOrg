# 힐링벌스 (HealingVerse)

> **20·30대 번아웃 해소를 위한 VR 기반 맞춤형 힐링 서비스**  
> 제13회 K-해커톤 (2분과 수도권) 본선·결선 진출작 · 팀 코드부기 (한성대학교)

---

## 1. 프로젝트 소개

**힐링벌스(HealingVerse)**는 20·30대 160명 대상 설문조사에서 확인된 번아웃 문제에 대응하기 위해, **K-MBI-GS 척도**(출처: 대한중환자의학회) 기반 진단을 거쳐 개인 상태에 맞는 VR 힐링 콘텐츠(**명상 · AI 상담 · 성취형 게임**)를 제공하는 프로젝트입니다.

한성대학교 상담센터 인터뷰 및 자문을 바탕으로 정서 안정·자기 자각에 도움을 주는 명상/시각화 요소와 행동·실행 계획 수립 중심의 AI 상담 흐름을 보완했습니다.

- **개발 기간:** 2025.07 ~ 2025.10
- **주요 성과:** 2025 제13회 K-해커톤(2분과 수도권) 본선 및 결선 진출

---

## 2. 주요 기능

- **진단 및 메인 로비**
  - K-MBI-GS 척도 기반 설문 진단 및 결과·추천 콘텐츠 시각화
  - 명상 · AI 상담 · 성취형 게임 공간으로 이동하는 텔레포트 및 네비게이션 UI
  - Firebase 기반 사용자 인증 및 데이터 연동
- **명상 공간**
  - 원하는 명상 환경 선택 및 음성 명상 가이드
  - 명상 타이머 및 호흡 가이드 이펙트
- **AI 상담 공간**
  - 진단 점수 기반 맞춤형 AI 상담 흐름
  - 마이크 음성 입력(권한 처리 · 녹음 · WAV 변환 · Google STT) 및 GPT·TTS 응답 연동
- **성취형 게임 (카드 매칭)**
  - 단계별 난이도 선택 및 보드 동적 생성
  - 카드 매칭 판정, 게임 흐름 관리, 클리어/실패 UI 및 VR 레이캐스트(`VRClickCast`) 상호작용

---

## 3. 기술 스택

- **Engine / Language:** `Unity 6000.1.12f1` (URP `17.1.0`), `C#`
- **XR / Input:** `XR Interaction Toolkit 3.1.2`, `OpenXR 1.15.1`, `XR Hands 1.5.1`, `XR Plugin Management 4.5.1`, `Input System 1.14.0`
- **Data / External APIs:** `Firebase` (인증·사용자 데이터), `Newtonsoft.Json`, `Google STT`, `GPT` / `TTS`

---

## 4. 프로젝트 구조

```text
Assets/
├── Scenes/Scene/MainScene.unity   # 메인 통합 씬
├── Script/
│   ├── mj/                        # XR Origin 정렬, 이동/UI, 마이크·WAV·Google STT, CardGame(13종)
│   ├── ws/                        # Firebase 인증/데이터, NPC, 로비/설문/차트 UI, AI·TTS·사운드
│   └── yw/                        # 명상·호흡·텔레포트, GPT 나레이션/요청, 로그인·세션·가이드 UI
└── VRTemplateAssets/              # XR 템플릿 리소스
```

---

## 5. 팀원 및 담당 역할 (팀 코드부기, 3인)

| 이름 | GitHub | 담당 역할 |
| :--- | :--- | :--- |
| **김민재** | `@frost7419` | XR Origin HMD 정렬·안정화(`AlignXROriginToHMD`, `StabilizedHeadFollower`), 마이크 녹음·WAV 변환·Google STT 연동, 성취형 카드게임(`CardGame/`), VR 네비게이션/스크롤 UI, 메인 씬 통합 |
| **김완수** | `@okjunges` | Firebase 인증·사용자 데이터, NPC/AI·TTS 연동, 로비·설문·차트 UI, BGM/사운드 |
| **이용우** | `@LYWW0120` | 명상·호흡·텔레포트, GPT 나레이션/요청, 세션·로그인·가이드·가상 키보드 UI |

---

## 6. 실행 환경 및 참고

- **Unity 버전:** `6000.1.12f1` (열기 대상 메인 씬: `Assets/Scenes/Scene/MainScene.unity`)
- OpenXR 지원 VR 기기, 마이크 권한 및 Firebase/외부 API 설정이 필요합니다.
