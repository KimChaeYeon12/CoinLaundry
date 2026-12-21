<div align="center">

# CoinLaundry

### 코인세탁 키오스크

<img alt="C#" src="https://img.shields.io/badge/C%23-239120?style=flat-square"> <img alt=".NET 8" src="https://img.shields.io/badge/.NET-8-512BD4?style=flat-square"> <img alt="Windows Forms" src="https://img.shields.io/badge/UI-Windows%20Forms-0078D4?style=flat-square"> <img alt="Windows" src="https://img.shields.io/badge/Platform-Windows-0078D4?style=flat-square">

[**키오스크 화면 재현 · 37초**](https://github.com/KimChaeYeon12/CoinLaundry/releases/download/demo/CoinLaundry.mp4) · [소스 코드](CoinLaundry/src/)

</div>

## 프로젝트 개요

세탁이나 건조를 선택하면 기기 번호별로 남은 시간이 표시됩니다. 비어 있는 기기를 골라 세탁 코스나 건조 시간을 정하면 결제할 금액이 나옵니다.

회원은 충전한 잔액에서 요금을 내고 결제 금액의 2%를 마일리지로 적립합니다. 비회원은 카드 결제 확인 창을 거칩니다. 결제와 기기 작동은 모두 프로그램 안에서 재현했습니다.

| 항목 | 내용 |
| --- | --- |
| 프로젝트명 | 코인세탁 키오스크 |
| 개발 기간 | 2026.07.30 ~ 2026.07.31 |
| 개발 인원 | 1명 (개인 프로젝트) |
| 관리 대상 | 세탁기 4대, 건조기 4대 |
| 담당 업무 | 이용자 선택, 회원권 충전, 요금 계산, 결제, 기기별 시간 관리 |

## 개발 환경 / 기술 스택

| 구분 | 사용 기술 |
| --- | --- |
| 개발 언어 | C# |
| 개발 환경 | Windows, Visual Studio, .NET 8 |
| 화면 구성 | Windows Forms |
| 시간 관리 | System.Windows.Forms.Timer, 기기별 잔여 시간 배열 |

## 시연 영상

[![키오스크 화면 재현 · 37초 미리보기](CoinLaundry/docs/demo/preview.gif)](https://github.com/KimChaeYeon12/CoinLaundry/releases/download/demo/CoinLaundry.mp4)

원본 WinForms 화면을 테스트 환경에서 실행해 만든 재현 영상입니다. 회원 번호와 결제 응답은 테스트 값이며 마지막 장면은 타이머를 앞당겨 확인했습니다.

## 요금과 이용 시간

| 기기 | 선택 옵션 | 동작 |
| --- | --- | --- |
| 세탁기 | 표준 4,000원 · 강력 5,000원 · 섬세 6,000원 | 코스와 관계없이 30분 동안 동작합니다. |
| 건조기 | 30분 3,000원 · 40분 4,000원 · 50분 5,000원 | 선택한 시간만큼 타이머를 설정합니다. |

## 구현 기능

| 담당 영역 | 구현 내용 | 주요 코드 |
| --- | --- | --- |
| 회원권 충전 | 회원 번호를 확인하고 선택한 금액을 잔액에 더한 뒤 충전 메뉴를 닫습니다. | [MainForm.cs](CoinLaundry/src/MainForm.cs#L111) |
| 회원·비회원 분기 | 회원 번호가 비어 있으면 안내하고 선택한 이용자 유형을 기기 선택 화면에 전달합니다. | [UserTypeForm.cs](CoinLaundry/src/UserTypeForm.cs#L18) |
| 기기 선택 | 사용 중인 기기의 남은 시간을 안내하고 세탁과 건조에 맞는 옵션을 표시합니다. | [MachineForm.cs](CoinLaundry/src/MachineForm.cs#L78) |
| 결제 처리 | 미선택·잔액 부족·결제 취소를 처리하고 결제 완료 후 이용 시간을 설정합니다. | [MachineForm.cs](CoinLaundry/src/MachineForm.cs#L152) |
| 시간 관리 | 1초마다 각 기기의 남은 시간을 줄이고 종료 시 사용 상태를 해제합니다. | [MainForm.cs](CoinLaundry/src/MainForm.cs#L29) |
| 현황 표시 | 8대의 상태와 남은 시간을 분·초로 표시합니다. | [StatusForm.cs](CoinLaundry/src/StatusForm.cs#L32) |

## 기능별 화면

<details open>
<summary><strong>1. 충전과 이용자 선택</strong></summary>

충전 금액은 1만 원, 3만 원, 5만 원, 10만 원 중에서 선택합니다.

| 메인 화면 | 충전 금액 네 가지 |
| :---: | :---: |
| ![메인 화면](CoinLaundry/docs/demo/home.png) | ![충전 금액 네 가지](CoinLaundry/docs/demo/charge.png) |

| 1만 원 충전 후 잔액 | 회원과 비회원 선택 |
| :---: | :---: |
| ![1만 원 충전 후 잔액](CoinLaundry/docs/demo/balance.png) | ![회원과 비회원 선택](CoinLaundry/docs/demo/user.png) |

</details>

<details>
<summary><strong>2. 요금 계산과 결제</strong></summary>

왼쪽은 기기와 옵션을 고르는 화면이고 오른쪽은 결제 후 남은 시간입니다.

| 세탁기 1번 · 표준 세탁 | 결제 후 30분 시작 |
| :---: | :---: |
| ![세탁기 1번 · 표준 세탁](CoinLaundry/docs/demo/wash.png) | ![결제 후 30분 시작](CoinLaundry/docs/demo/running.png) |

| 사용 중인 기기의 남은 시간 | 비회원 · 건조기 3번 40분 선택 |
| :---: | :---: |
| ![사용 중인 기기의 남은 시간](CoinLaundry/docs/demo/busy.png) | ![비회원 · 건조기 3번 40분 선택](CoinLaundry/docs/demo/dry.png) |

</details>

<details>
<summary><strong>3. 타이머와 기기 상태</strong></summary>

테스트에서 타이머를 30분 앞당겨 세탁이 끝난 뒤 건조 시간만 남는지 확인했습니다.

| 세탁과 건조 동시 이용 | 세탁 종료 · 건조 10분 남음 |
| :---: | :---: |
| ![세탁과 건조 동시 이용](CoinLaundry/docs/demo/status.png) | ![세탁 종료 · 건조 10분 남음](CoinLaundry/docs/demo/done.png) |

</details>

## 프로젝트 구조

아래 경로는 [`CoinLaundry/`](CoinLaundry/) 폴더를 기준으로 합니다.

| 경로 | 설명 |
| --- | --- |
| [`src/CoinLaundry.sln`](CoinLaundry/src/CoinLaundry.sln) | 키오스크 솔루션 |
| [`src/Program.cs`](CoinLaundry/src/Program.cs) | 프로그램 시작 및 메인 화면 호출 |
| [`src/MainForm.cs`](CoinLaundry/src/MainForm.cs) | 회원권 잔액과 마일리지, 세탁기 및 건조기 이용 시간 관리 |
| [`src/UserTypeForm.cs`](CoinLaundry/src/UserTypeForm.cs) | 회원 번호 입력과 비회원 이용 선택 |
| [`src/MachineForm.cs`](CoinLaundry/src/MachineForm.cs) | 기기 선택, 코스별 요금 계산, 결제 처리 |
| [`src/StatusForm.cs`](CoinLaundry/src/StatusForm.cs) | 기기 8대의 사용 여부와 남은 시간 표시 |
| [`docs/demo/`](CoinLaundry/docs/demo/) | 기능별 화면과 시연 영상 미리보기 |

## 주요 코드 구성

### 회원 결제와 비회원 결제

[btnStart_Click](CoinLaundry/src/MachineForm.cs#L152)은 기기 번호와 옵션을 먼저 확인합니다. 회원 잔액이 부족하거나 비회원이 카드 결제를 취소하면 이용 시간을 등록하기 전에 처리를 끝냅니다.

회원이 10,000원을 충전하고 표준 세탁을 선택한 경우입니다.

| 항목 | 결제 전 | 결제 후 |
| --- | ---: | ---: |
| 회원권 잔액 | 10,000원 | 6,000원 |
| 마일리지 | 0P | 80P |
| 세탁기 남은 시간 | 0분 | 30분 |

### 기기별 남은 시간

[MainTimer_Tick](CoinLaundry/src/MainForm.cs#L29)은 1초마다 세탁기와 건조기의 잔여 시간 배열을 확인합니다. 사용 중인 기기의 값만 1초씩 줄입니다. [UpdateStatus](CoinLaundry/src/StatusForm.cs#L32)는 같은 배열을 읽어 각 기기의 남은 시간을 분과 초로 표시합니다.

세탁 30분과 건조 40분을 동시에 시작하면 30분 뒤 세탁기는 다시 선택할 수 있고 건조기에는 10분이 남습니다.

회원 번호는 입력 여부만 확인합니다. 잔액과 마일리지는 프로그램을 실행하는 동안 메모리에 보관하며 회원 번호별로 따로 저장하지 않습니다.
