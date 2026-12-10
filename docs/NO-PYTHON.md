# 발급에 Python이 필요한가

**아닙니다. 발급기 PC에 Python을 설치할 필요가 없고, Python으로 라이선스를 만들지도 않습니다.**

## 결론

| 작업 | 쓰는 프로그램 | Python |
|---|---|---|
| 사용자 목록 취합 (열린 엑셀/CSV) | `JLicManager.exe` | 불필요 |
| `jlab.lic` 발급·서명 | `JLicManager.exe` | 불필요 |
| 앱에서 검증 | `JLic.Core.dll` + `LicenseApi.Verify` | 불필요 |
| 키가 없을 때 새로 만들기 | `JLicManager` 안의 C# (`LicenseKeyStore`) | 불필요 |
| `tools/*.py` | 이 저장소를 Linux에서 형식만 확인할 때 | **선택** |

발급기 소스(`License/*.cs`, `MainForm.cs`)는 Python을 실행하지 않습니다. `Process.Start("python")` 같은 호출이 없습니다.

실제 발급 경로:

1. `JLicManager.exe` 실행 (Windows, .NET Framework 4.7.2)
2. 열린 엑셀 또는 파일에서 목록 읽기
3. `[라이선스 생성]` → C#이 AES/HMAC/RSA로 `jlab.lic` 기록
4. 앱 폴더에 `JLic.Core.dll` + `Lic\jlab.lic` 만 복사

시작 시 `LicenseSelfCheck`도 C#으로 같은 검사를 합니다.

## `tools/*.py` 가 있는 이유

이 Cloud Agent 환경에는 .NET Framework WinForms 빌드가 없어, 형식·서명만 따로 확인하려고 넣어 둔 **개발용 스크립트**입니다.

- `jlic_selfcheck.py` — CI/리뷰용. 발급 절차가 아님
- `gen_keys.py` — 예전에 키 XML을 만들 때 쓴 보조 스크립트. **지금은 발급기가 C#으로 키를 만듭니다**

관리 PC, SVDI 공용 폴더, 사용자 PC 어디에도 Python을 두지 마세요.

## 키

기본 `Keys/issuer.keys` 는 이미 저장소/발급기 출력에 들어 있습니다. 없으면 발급기가 `LicenseKeyStore.LoadOrCreate` 로 RSA-2048 + AES-256 + HMAC pepper를 직접 만들고 `Keys\issuer.keys` 와 `JLic.client.keys` 를 씁니다.

키를 바꾼 뒤에는 기존 `jlab.lic` 를 다시 발급하고, 앱에는 새 `JLic.client.keys` 를 같이 두거나 `JLic.Core` 를 다시 빌드해야 합니다. 이 과정도 Python 없이 됩니다.
