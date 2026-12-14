# kiosk-client

카페 매장용 주문 키오스크의 고객 화면 (WPF)

## 소개

- 손님이 직접 매장/포장을 고르고, 메뉴를 장바구니에 담아 주문하는 세로형 키오스크 화면
- 주문하면 서버에서 주문번호를 받아 진동벨 번호와 함께 보여줌
- 메뉴와 주문은 서버(ASP.NET Core Web API)와 HTTP로 주고받음

주요 기능

| 화면 | 기능 |
|---|---|
| 시작 | 매장에서 먹기 / 포장하기 선택 |
| 메뉴 | 카테고리 탭, 메뉴 카드(3열), 품절 표시, 장바구니(수량 변경, 합계) |
| 진동벨 | 숫자 키패드로 진동벨 번호 입력 (최대 3자리) |
| 주문 완료 | 서버 주문번호, 진동벨 번호, 합계 표시 후 10초 뒤 처음 화면 |
| 공통 | 60초 무입력 시 처음 화면, 안내 토스트 (품절, 서버 연결 실패 등) |

## 기술 스택

| 구분 | 사용 |
|---|---|
| 언어·런타임 | C#, .NET 9 (`net9.0-windows`) |
| UI | WPF, MVVM |
| 라이브러리 | CommunityToolkit.Mvvm 8.4.2 |
| 서버 통신 | HttpClient, System.Net.Http.Json (.NET 기본) |
| 화면 크기 | 1080 x 1920 세로 기준, Viewbox로 창 크기에 맞춰 축소 |
| 개발 도구 | Visual Studio 2022 |

- DI 컨테이너, UI 라이브러리는 쓰지 않음 (객체 생성은 `MainViewModel`에서 직접)

## 실행 방법

### 준비

- Windows
- .NET 9 SDK (Visual Studio 2022의 ".NET 데스크톱 개발" 워크로드)
- 서버: 메뉴를 보려면 서버가 `http://localhost:5000`에서 실행 중이어야 함

### 실행

```powershell
git clone https://github.com/nile27/kiosk-client.git
cd kiosk-client
git switch dev
dotnet run --project Kiosk_Client
```

- Visual Studio: `Kiosk_Client.sln` 열기 → F5
- 서버가 꺼져 있으면 메뉴 화면 대신 처음 화면에 "메뉴를 불러오지 못했어요" 안내가 뜸
- 서버 주소는 `Kiosk_Client/ViewModels/MainViewModel.cs`의 `ServerUrl`에서 바꿈

### 배포

```powershell
dotnet build -c Release
```

- `Kiosk_Client/bin/Release/net9.0-windows/` 폴더를 통째로 복사해서 `Kiosk_Client.exe` 실행
- 실행할 PC에 .NET 9 Desktop Runtime 필요
