이 폴더는 **발급기가 아닙니다.** 라이선스는 `JLicManager.exe` 만으로 만듭니다. 관리 PC에 Python을 설치하지 마세요.

스크립트는 .NET Framework를 빌드할 수 없는 개발 환경에서 형식만 확인할 때 씁니다.

```
python3 jlic_selfcheck.py  # 선택. 발급 절차 아님
python3 gen_keys.py        # 사용하지 말 것. 키는 발급기 C#이 생성
```

자세한 내용은 `docs/NO-PYTHON.md` 를 보세요.
