# 샘플 입력

사업장에서 목록을 파일로 저장하기 어렵다면, Excel에 아래 표를 붙여 둔 채로 JLicManager를 실행하세요. 시작 시 열린 엑셀을 자동 취합하고, [열린 엑셀 취합]으로 다시 읽을 수 있습니다. Excel을 저장하거나 닫지 않습니다.

## 엑셀에 그대로 붙여 넣을 표

| MACAddress | UserName | AuthorizedGroup | AccessApps | ExpireDate |
|---|---|---|---|---|
| AA-BB-CC-DD-EE-FF | 홍길동 | SDS | BAM\|AL\|PT | 2026-12-31 |
| 11:22:33:44:55:66 | 김관리 | Admin | AL\|JP\|SP\|BAM\|PT | 2026-12-31 |
| CCDDEEFF0011 | 박협력 | 2차 | JP\|PT | 2026-06-30 |
| ff ee dd cc bb aa | 이SCS | SCS | SP\|AL\|PT | |

한글 헤더도 됩니다.

| 맥주소 | 이름 | 권한 | 앱 | 만료일 |
|---|---|---|---|---|
| AA-BB-CC-DD-EE-FF | 홍길동 | SDS | BAM\|AL\|PT | 2026-12-31 |

같은 내용의 파일:

- `Templates/license-users.csv`
- `Templates/license-users.ko.csv`

## MAC 열

아래는 모두 `AABBCCDDEEFF` 로 읽습니다.

- `AA-BB-CC-DD-EE-FF`
- `AA:BB:CC:DD:EE:FF`
- `AABBCCDDEEFF`
- `aa-bb-cc-dd-ee-ff`
- `AA BB CC DD EE FF`
- `AA_BB.CC-DD:EE FF`

엑셀이 `112233445566` 을 숫자/지수로 바꿔도 12자리 정수로 복원합니다. 가능하면 셀 서식을 텍스트로 두거나 `-` 를 넣으세요.

## 열 이름

| 의미 | 인정하는 헤더 |
|---|---|
| MAC | MAC, MACAddress, 맥, 맥주소, 물리주소, PhysicalAddress |
| 이름 | UserName, Name, 사용자, 이름, 성명 |
| 권한 | AuthorizedGroup, Group, 권한, 권한그룹, 그룹 |
| 앱 | AccessApps, Apps, 앱, 앱권한, 프로그램 |
| 만료 | ExpireDate, Expiry, 만료, 만료일 |

헤더에 `(필수)` 같은 접미사는 무시합니다. 헤더가 없으면 왼쪽부터 MAC / 이름 / 권한 / 앱 / 만료일 순으로 읽습니다.

## 권한 · 앱 값

- 권한: `Admin`, `SDS`, `SCS`, `2차`
- 앱: `AL` `JP` `SP` `BAM` `PT` 를 `|` `/` `,` `;` 로 구분 (`BAM|AL|PT`, `BAM,AL,PT`)
- `PT` 는 PocTrace Viewer / Web / 철거 / 노즐. 기존 목록의 `AL` 도 PocTrace를 통과시킨다
- 권한 `2차` 는 배관 Trace만 되고, 철거검수·노즐추적은 막힌다
- 만료: `2026-12-31` 또는 `20261231`. 비우면 사용자별 만료 없음
