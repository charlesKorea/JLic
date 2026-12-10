# jlab.lic 검증과 함께 배포할 DLL

라이선스 파일은 `jlab.lic` 입니다. `.lib` 가 아닙니다. 각 프로그램은 이 파일을 `JLic.Core.dll` 이 읽습니다.

## 공용 폴더에 꼭 같이 둘 것

앱 실행 파일 옆에 이것만 있으면 됩니다.

```
AppFolder\
  YourApp.exe
  JLic.Core.dll          ← 검증 DLL. 필수
  Lic\
    jlab.lic             ← 발급기가 만든 라이선스. 필수
```

`LicenseApi.Verify` 는 아래 순서로 `jlab.lic` 를 찾습니다.

1. 호출할 때 경로를 넘긴 경우 그 경로
2. 앱 폴더 `Lic\jlab.lic`
3. 앱 폴더 `jlab.lic`
4. `JLic.Core.dll` 옆의 같은 상대 경로

### 함께 배포하지 말 것

| 파일 | 이유 |
|---|---|
| `JLicManager.exe` | 발급기. 관리 PC 전용 |
| `Keys\issuer.keys` | RSA 개인키. 유출되면 위조 가능 |
| `MaterialSkin.dll` 등 발급기 UI | Costura로 발급 EXE에 들어감. 앱에는 불필요 |
| `JLic.SampleHost.exe` | 예제 콘솔 |

### 키가 바뀐 경우만 추가

기본 검증 키는 `JLic.Core.dll` 안에 들어 있습니다. 키를 발급기에서 다시 만든 경우에만 앱 폴더에 `JLic.client.keys` 를 같이 둡니다. 있으면 임베드 키보다 우선합니다. Python은 쓰지 않습니다.

Costura.Fody 로 `JLic.Core.dll` 을 앱 EXE에 넣어도 됩니다. 그때는 디스크의 `JLic.Core.dll` 이 없어도 되지만, `Lic\jlab.lic` 는 여전히 필요합니다.

## 프로그램이 lic 를 읽고 검증하는 방법

모든 앱의 공통 흐름입니다.

```csharp
using JLic;

// 1) JLic.Core.dll 이 같은 프로세스에 로드되어 있어야 함 (프로젝트 참조 또는 복사)
// 2) DLL이 Lic\jlab.lic 를 열고 서명/HMAC/복호화를 함
// 3) 이 PC의 물리 MAC을 정규화(하이픈 유무 무관)한 뒤 해시로 목록과 비교
// 4) 앱 코드·만료일을 확인

LicenseResult lic = LicenseApi.Verify("BAM"); // 이 앱의 코드
if (!lic.Success)
{
    MessageBox.Show(lic.Error, "라이선스 오류");
    Environment.Exit(0); // 실패 시 폼을 그리지 말고 종료
}

string user = lic.UserName;
string group = lic.Group;          // Admin / SDS / SCS / 2차
bool canAdmin = lic.HasGroup("Admin");
bool canPorter = lic.HasAnyApp("JP");
```

프로젝트 참조:

```
라이센스 코드/1. Latest Source Code/JLic.Core/JLic.Core.csproj
```

빌드 후 `JLic.Core\bin\Release\JLic.Core.dll` 을 앱 출력 폴더로 복사하세요 (`Copy Local = True` 가 기본).

콘솔로 확인:

```
JLic.SampleHost.exe BAM
JLic.SampleHost.exe JP C:\path\jlab.lic
```

## 앱별 예제

기존 TripleDES / `GetLicenseVerifiedUser` 블록을 아래로 교체합니다.

### jBAM — 앱 코드 `BAM`

위치: https://github.com/charlesKorea/jBAM — `MainForm.cs` 생성자

```csharp
var lic = LicenseApi.Verify("BAM");
if (!lic.Success)
{
    MessageBox.Show(lic.Error);
    Environment.Exit(0);
}
if (!lic.HasGroup("Admin", "SCS", "SDS"))
{
    MessageBox.Show("권한이 없습니다.");
    Environment.Exit(0);
}
```

배포: `jBAM.exe` + `JLic.Core.dll` + `Lic\jlab.lic`

### JPorter (legacy Scheduler) — 앱 코드 `JP` 또는 `AL`

위치: `Scheduler/legacy/JPorter/MainForm.cs` 생성자

```csharp
var lic = LicenseApi.VerifyAnyApp(new[] { "AL", "JP" });
if (!lic.Success)
{
    MessageBox.Show(lic.Error, "라이센스 오류");
    Environment.Exit(0);
}
if (lic.HasGroup("2차"))
    tbMenu.TabPages.RemoveByKey("tabScheduler");
```

배포: `JPorter.exe` + `JLic.Core.dll` + `Lic\jlab.lic`

### Scheduler.Platform — 앱 코드 `AL` / `SP` / `JP`

위치: `Scheduler/Scheduler.Platform/src/Scheduler.Platform.Infrastructure/Licensing/LicenseService.cs`

`TryValidate` 본문을 DLL 호출로 바꿉니다.

```csharp
public static bool TryValidate(out LicenseUser user, params string[] requiredAppCodes)
{
    user = null;
    var codes = (requiredAppCodes != null && requiredAppCodes.Length > 0)
        ? requiredAppCodes
        : new[] { "AL", "SP", "JP" };
    var lic = LicenseApi.VerifyAnyApp(codes);
    if (!lic.Success)
        return false;
    user = new LicenseUser
    {
        UserName = lic.UserName,
        AuthorizedGroup = lic.Group,
        AccessApps = string.Join("|", lic.Apps)
    };
    return true;
}
```

배포: Host/Worker 실행 폴더에 `JLic.Core.dll` + `Lic\jlab.lic`

### PocTrace — 앱 코드 `PT` (기존 `AL` 도 통과)

위치: `PocTraceSystem/PocTrace.Core/Licensing/PocTraceLicense.cs`

Viewer / Web / 철거 / 노즐 / Admin 이 같은 검증을 씁니다.

```csharp
var lic = PocTraceLicense.Verify(); // LicenseApi.VerifyAnyApp(["PT", "AL"])
if (!lic.Success)
{
    MessageBox.Show(lic.Error, "PocTrace 라이선스");
    return; // Web은 Environment.Exit(2)
}

// Admin 만
var admin = PocTraceLicense.VerifyAdmin();

// 철거·노즐 exe, Web 탭/API
if (!PocTraceLicense.CanUseExtraTools(lic)) // 그룹이 2차 이면 false
    return;
```

| 프로그램 | 실패 시 | 추가 제한 |
|---|---|---|
| `PocTrace.UI.exe` (Viewer) | 시작 차단 | 없음. 배관 Trace |
| `PocTrace.Web.exe` | 시작 차단 (exit 2) | `GET /api/license`. 철거·노즐 API는 2차면 403. 탭 숨김 |
| `PocTrace.Demolition.exe` | 시작 차단 | 2차 차단 |
| `PocTrace.NozzleTrace.exe` | 시작 차단 | 2차 차단 |
| `PocTrace.Admin.exe` | 시작 차단 | Admin 그룹만 |

배포 (앱 폴더마다, 또는 같은 폴더를 쓸 때 한 벌):

```
PocTrace.UI.exe
PocTrace.Web.exe + wwwroot\
PocTrace.Demolition.exe
PocTrace.NozzleTrace.exe
PocTrace.Admin.exe
JLic.Core.dll
Lic\jlab.lic
```

Web은 Viewer와 **별도 폴더**에 두는 구성이 기본입니다. 그때도 `JLic.Core.dll` + `Lic\jlab.lic` 를 Web 폴더에 같이 복사하세요.

## 발급기 쪽 (공용 폴더에 올리지 않음)

관리 PC에 필요한 것: `JLicManager.exe` 와 (있으면) `Keys\issuer.keys`. **Python은 설치하지 않습니다.** 키가 없으면 발급기가 C#으로 만듭니다. 설명은 `docs/NO-PYTHON.md`.

```
JLicManager.exe
Keys\issuer.keys
```

1. 엑셀에 사용자 목록을 연다 (저장 불필요)
2. JLicManager 실행 → 열린 엑셀 자동 취합, 또는 [열린 엑셀 취합]
3. [라이선스 생성] → `output\jlab.lic`
4. 각 앱 폴더의 `Lic\jlab.lic` 만 교체

입력 형식은 `docs/SAMPLE-INPUT.md` 를 보세요.

## 확인

Windows에서 `JLicManager.sln` 을 열면 시작 시 C# `LicenseSelfCheck`가 MAC 구분자·한글 헤더·서명 라운드트립을 검사합니다. `tools/*.py` 는 발급 절차가 아닙니다.
