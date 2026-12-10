# 발급 키

- `issuer.keys` : AES 마스터, HMAC pepper, RSA 개인키/공개키. **관리 PC의 발급기에만** 둡니다.
- 클라이언트 공개 재료는 `JLic.Core/Embedded/client.keys`에 들어가며, 앱에는 RSA 개인키가 없습니다.

키 파일은 발급기(`JLicManager`)가 C#으로 읽고 만듭니다. Python은 필요 없습니다. 파일이 없으면 실행 시 `Keys\issuer.keys` 와 `JLic.client.keys` 를 새로 씁니다.

키를 바꾼 뒤에는 `JLic.Core`를 다시 빌드하거나 앱 옆에 `JLic.client.keys`를 두고, `jlab.lic`를 재발급하세요.
