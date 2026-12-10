# 라이선스 생성기 / 검증 DLL

SVDI 공용 폴더에서 허가되지 않은 실행을 막고, 권한·앱·사용자별 만료를 나누기 위한 구조입니다.

입력 예제와 배포 목록은 아래를 보세요.

- `docs/UPDATE-2026-10.md` — 이번 변경 요약 (발급기 분리, 암호, 열린 엑셀, DLL 검증)
- `docs/SAMPLE-INPUT.md` — 엑셀/CSV 샘플, MAC `-` 유무
- `docs/DEPLOY-AND-VERIFY.md` — 각 앱이 `jlab.lic` 를 검증하는 방법, 같이 배포할 DLL
- `docs/NO-PYTHON.md` — 발급에 Python 불필요. `JLicManager.exe` 만 사용

## 역할 분리

```
관리 PC                         SVDI 공용 폴더
─────────                       ──────────────
JLicManager.exe                 App.exe
Keys/issuer.keys      → 발급 →  JLic.Core.dll     ← 앱과 꼭 같이 배포
열린 엑셀 / CSV                 Lic/jlab.lic      ← 앱과 꼭 같이 배포
```

기본 취합은 **이미 열려 있는 Excel** 입니다. 사업장에서 파일을 저장하지 않고도 활성 시트를 읽습니다.

- 발급기만 RSA 개인키로 서명합니다.
- 각 앱은 `JLic.Core`의 `LicenseApi.Verify("BAM")`만 호출합니다.
- 구형 TripleDES 한 줄짜리 `jlab.lic`는 더 이상 쓰지 않습니다. 앱을 DLL 연동으로 바꾼 뒤 재발급하세요.

## jlab.lic v1

바이너리 한 파일입니다. 텍스트로 열어도 사용자/MAC이 보이지 않습니다.

1. `JLIC` 매직, 버전, salt, IV
2. AES-256-CBC(PKCS7) 암호문 — 내용은 JSON 사용자 목록
3. HMAC-SHA256 — 위조·절단 탐지
4. RSA-2048 SHA-256 서명 — 발급기만 만들 수 있음

파일마다 salt로 AES/HMAC 키를 HKDF-SHA256으로 다시 만듭니다.

JSON에는 원문 MAC이 없습니다. `HMAC-SHA256(pepper, "MAC|" + 정규화MAC)` 만 들어 있습니다. 검증 때는 이 PC의 **루프백이 아닌 모든 물리 MAC**을 모아 하나라도 맞으면 통과합니다. VPN/NIC 순서에 덜 흔들립니다.

사용자별 `expireDate`(yyyyMMdd)가 있으면 앱 전역 만료보다 이 값을 씁니다.

## 앱 연동

최소 코드는 `Integration/LicenseBootstrap.example.cs`, 콘솔 예는 `JLic.SampleHost`입니다.

권한 그룹: `Admin` / `SDS` / `SCS` / `2차`  
앱 코드: `AL` / `JP` / `SP` / `BAM` / `PT`

## 확인

발급·검증은 Windows에서 `JLicManager.sln` / `JLicManager.exe` 로 합니다. 시작 시 C# `LicenseSelfCheck`가 라운드트립을 합니다. **Python은 발급 경로가 아닙니다.**

이 저장소의 Linux 검토 환경에만 WinForms 빌드가 없어 `tools/jlic_selfcheck.py` 로 형식을 보조 확인했습니다. 관리 PC에 Python을 설치하지 마세요. (`docs/NO-PYTHON.md`)


이 저장소는 `charlesKorea/jcs-codes-260718`의 `라이센스 코드/1. Latest Source Code`에서 복사한 독립 소스입니다.
