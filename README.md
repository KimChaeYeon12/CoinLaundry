<h1 align="center">🧺 CoinLaundry — 코인세탁 키오스크</h1>

<p align="center"><img alt="C#" src="https://img.shields.io/badge/C%23-239120?style=flat-square"> <img alt=".NET 8" src="https://img.shields.io/badge/.NET-8-512BD4?style=flat-square&amp;logo=dotnet&amp;logoColor=white"> <img alt="Windows Forms" src="https://img.shields.io/badge/UI-Windows%20Forms-0078D4?style=flat-square"> <img alt="Windows" src="https://img.shields.io/badge/Platform-Windows-0078D4?style=flat-square"></p>

<p align="center">세탁기와 건조기를 선택해 이용 요금을 결제하고, 기기별 남은 시간을 확인하는 Windows 키오스크입니다.</p>

> **개인 프로젝트**로 이용자 선택, 요금 계산, 회원권 관리, 기기별 타이머와 이용 현황 화면을 직접 구현했습니다.

---

## 📌 프로젝트 개요

세탁기 4대와 건조기 4대를 한 화면에서 관리합니다. 회원은 충전한 잔액으로 결제하고 비회원은 카드 결제 확인 절차를 거칩니다. 결제와 기기 작동은 프로그램 안에서 시뮬레이션합니다.

| 개발 기간 | 참여 형태 | 담당 범위 |
| --- | --- | --- |
| 2026.07.30 – 2026.07.31 | 개인 프로젝트 | 전체 설계 및 구현 |

---

## 🎥 시연

[**키오스크 화면 재현 · 37초**](https://github.com/KimChaeYeon12/CoinLaundry/releases/download/demo/CoinLaundry.mp4)　·　[소스 코드](src/)

[![키오스크 화면 재현 · 37초 미리보기](docs/demo/preview.gif)](https://github.com/KimChaeYeon12/CoinLaundry/releases/download/demo/CoinLaundry.mp4)

원본 WinForms 화면을 테스트 환경에서 실행해 만든 재현 영상입니다. 회원 번호와 결제 응답은 테스트 값이며 마지막 장면은 타이머를 앞당겨 확인했습니다.

---

## ✨ 주요 기능

| 구분 | 기능 |
| --- | --- |
| 이용자 선택 | 세탁·건조 선택 후 회원 번호 입력 또는 비회원 이용 |
| 회원권 관리 | 1만·3만·5만·10만 원 충전, 결제 금액 차감, 2% 마일리지 적립 |
| 요금 계산 | 세탁 코스 3종과 건조 시간 3종의 이용 요금 계산 |
| 이용 현황 | 기기별 사용 여부와 남은 시간 표시, 종료 시 이용 가능 상태로 전환 |

---

## 👩‍💻 담당 역할 — 전체 설계 및 구현

| 담당 영역 | 구현 내용 | 주요 코드 |
| --- | --- | --- |
| 회원권 충전 | 회원 번호를 확인하고 선택한 금액을 잔액에 더한 뒤 충전 메뉴를 닫습니다. | [MainForm.cs](src/MainForm.cs#L111) |
| 회원·비회원 분기 | 회원 번호가 비어 있으면 안내하고 선택한 이용자 유형을 기기 선택 화면에 전달합니다. | [UserTypeForm.cs](src/UserTypeForm.cs#L18) |
| 기기 선택 | 사용 중인 기기의 남은 시간을 안내하고 세탁과 건조에 맞는 옵션을 표시합니다. | [MachineForm.cs](src/MachineForm.cs#L78) |
| 결제 처리 | 미선택·잔액 부족·결제 취소를 처리하고 결제 완료 후 이용 시간을 설정합니다. | [MachineForm.cs](src/MachineForm.cs#L152) |
| 시간 관리 | 1초마다 각 기기의 남은 시간을 줄이고 종료 시 사용 상태를 해제합니다. | [MainForm.cs](src/MainForm.cs#L29) |
| 현황 표시 | 8대의 상태와 남은 시간을 분·초로 표시합니다. | [StatusForm.cs](src/StatusForm.cs#L32) |

---

## 🔄 이용 흐름

이용자 선택 → 기기와 옵션 선택 → 결제 확인 → 타이머 시작 → 이용 종료

---

## 🧾 요금과 이용 시간

| 기기 | 선택 옵션 | 동작 |
| --- | --- | --- |
| 세탁기 | 표준 4,000원 · 강력 5,000원 · 섬세 6,000원 | 코스와 관계없이 30분 동안 동작합니다. |
| 건조기 | 30분 3,000원 · 40분 4,000원 · 50분 5,000원 | 선택한 시간만큼 타이머를 설정합니다. |

회원 결제 금액의 2%를 마일리지로 적립합니다. 결제와 기기 동작은 WinForms 프로그램 안에서 시뮬레이션합니다.

---

## 💡 핵심 구현

### 결제 금액과 기기 상태를 함께 갱신하는 과정

회원이 10,000원을 충전하고 표준 세탁을 선택하면 4,000원을 차감하고 80P를 적립합니다. 결제 후 잔액은 6,000원이며 세탁기 타이머는 30분에서 시작합니다.

```text
결제 후 잔액 = 충전 잔액 − 선택한 옵션의 요금
적립 포인트 = 결제 금액 × 2 ÷ 100
```

### 기기별로 독립된 타이머

`MainForm`이 세탁기와 건조기의 남은 시간을 두 배열로 관리합니다. 기기 선택 화면과 이용 현황 화면은 같은 값을 읽습니다. 30분 세탁과 40분 건조를 동시에 시작하면 세탁이 끝난 시점에 건조 시간은 10분이 남습니다.

---

## 🖥️ 기능별 화면

### 1. 충전과 이용자 선택

회원 번호 입력 후 1만·3만·5만·10만 원 가운데 충전할 금액을 선택합니다. 번호 입력을 취소하거나 비워 두면 충전 메뉴를 닫습니다.

| 메인 화면 | 충전 금액 네 가지 |
| :---: | :---: |
| ![메인 화면](docs/demo/home.png) | ![충전 금액 네 가지](docs/demo/charge.png) |

| 1만 원 충전 후 잔액 | 회원과 비회원 선택 |
| :---: | :---: |
| ![1만 원 충전 후 잔액](docs/demo/balance.png) | ![회원과 비회원 선택](docs/demo/user.png) |

### 2. 요금 계산과 결제

사용 중인 기기를 선택하면 남은 시간을 표시합니다. 새로 이용할 때는 기기와 옵션이 선택됐는지 확인합니다. 잔액이 부족하면 차감 전에 중단하고 비회원이 카드 결제를 취소하면 타이머를 시작하지 않습니다. 회원 결제 예시에서는 1만 원에서 4천 원을 차감하고 80P를 적립합니다.

| 세탁기 1번 · 표준 세탁 | 결제 후 30분 시작 |
| :---: | :---: |
| ![세탁기 1번 · 표준 세탁](docs/demo/wash.png) | ![결제 후 30분 시작](docs/demo/running.png) |

| 사용 중인 기기의 남은 시간 | 비회원 · 건조기 3번 40분 선택 |
| :---: | :---: |
| ![사용 중인 기기의 남은 시간](docs/demo/busy.png) | ![비회원 · 건조기 3번 40분 선택](docs/demo/dry.png) |

### 3. 타이머와 기기 상태

세탁과 건조의 남은 시간을 기기별로 관리합니다. 오른쪽 화면은 테스트에서 30분에 해당하는 타이머 처리를 한 뒤의 결과입니다.

| 세탁과 건조 동시 이용 | 세탁 종료 · 건조 10분 남음 |
| :---: | :---: |
| ![세탁과 건조 동시 이용](docs/demo/status.png) | ![세탁 종료 · 건조 10분 남음](docs/demo/done.png) |

---

## 🛠️ 기술 스택

| 구분 | 사용 기술 |
| --- | --- |
| 개발 환경 | C# · .NET 8 · Windows Forms |
| 화면과 상태 관리 | WinForms 이벤트 · Timer · 기기별 상태 배열 |

---

## 📁 저장소 구조

```text
CoinLaundry/
├── src/
│   ├── CoinLaundry.sln        Visual Studio 솔루션
│   ├── MainForm.cs            회원권 충전과 시간 관리
│   ├── UserTypeForm.cs        이용자 유형 선택
│   ├── MachineForm.cs         기기·요금 선택과 결제
│   └── StatusForm.cs          전체 기기 현황
├── docs/demo/                  기능별 이미지와 시연 미리보기
└── README.md
```

---

## 🔧 빌드 및 실행

Windows에서 .NET 8 SDK와 Visual Studio의 .NET 데스크톱 개발 도구를 설치하고 [CoinLaundry.sln](src/CoinLaundry.sln)을 엽니다. 또는 저장소의 최상위 폴더에서 다음 명령을 실행합니다.

```powershell
dotnet run --project src/CoinLaundry.csproj
```

표준 세탁을 시작한 뒤 같은 기기를 다시 선택해 보세요. 진행 중인 기기를 중복 선택할 수 없는지, 이용 현황 화면에서 해당 기기의 남은 시간이 감소하는지 확인할 수 있습니다.
