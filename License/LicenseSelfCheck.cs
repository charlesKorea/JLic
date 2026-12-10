using System;
using System.IO;
using JLic;

namespace JLicManager
{
    public static class LicenseSelfCheck
    {
        public static void Run()
        {
            string[] macVariants = { "AA-BB-CC-DD-EE-FF", "AA:BB:CC:DD:EE:FF", "AABBCCDDEEFF", "aa bb cc dd ee ff", "AA_BB.CC-DD:EE FF" };
            foreach (var variant in macVariants)
            {
                if (LicenseBinding.NormalizeMac(variant) != "AABBCCDDEEFF")
                    throw new InvalidOperationException("MAC 정규화가 구분자 차이를 무시하지 않습니다: " + variant);
            }
            if (OpenExcelWorkbookReader.CellText(112233445566d) != "112233445566")
                throw new InvalidOperationException("엑셀 숫자 MAC 셀을 12자리로 읽지 못했습니다.");

            var mixedRows = new System.Collections.Generic.List<string[]>
            {
                new[] { "맥주소", "이름", "권한", "앱", "만료일" },
                new[] { "AA-BB-CC-DD-EE-FF", "홍길동", "SDS", "BAM|AL", "2026-12-31" },
                new[] { "11:22:33:44:55:66", "김관리", "Admin", "AL|JP", "2026-12-31" }
            };
            var parsed = LicenseUserFileReader.FromRows(mixedRows);
            if (parsed.Count != 2 || parsed[0].MacAddress != "AABBCCDDEEFF" || parsed[1].MacAddress != "112233445566")
                throw new InvalidOperationException("샘플 입력 MAC/한글 헤더 파싱이 실패했습니다.");

            var record = new LicenseRecord
            {
                MacAddress = "AA-BB-CC-DD-EE-FF",
                UserName = "tester",
                AuthorizedGroup = "SDS",
                AccessApps = "BAM,AL",
                ExpireDate = new DateTime(2026, 12, 31)
            };
            LicenseValidator.ValidateOne(record);
            if (!record.IsValid)
                throw new InvalidOperationException("자체 검사 실패: " + record.ValidationMessage);

            LicenseIssuerKeys generated = LicenseKeyStore.CreateNew();
            byte[] generatedBlob = LicenseIssuer.Issue(new[] { record }, generated);
            LicenseErrorCode genCode;
            string genError;
            if (LicenseContainer.TryOpen(generatedBlob, generated.Client, out genCode, out genError) == null)
                throw new InvalidOperationException("C# 키 생성 라운드트립 실패: " + genError);

            LicenseIssuerKeys keys = LicenseKeyStore.LoadOrCreate();

            byte[] blob = LicenseIssuer.Issue(new[] { record }, keys);
            if (blob.Length < 4 || blob[0] != (byte)'J' || blob[1] != (byte)'L' || blob[2] != (byte)'I' || blob[3] != (byte)'C')
                throw new InvalidOperationException("발급 결과가 JLIC 바이너리가 아닙니다.");

            string temp = Path.Combine(Path.GetTempPath(), "jlic-selfcheck-" + Guid.NewGuid().ToString("N") + ".lic");
            File.WriteAllBytes(temp, blob);
            try
            {
                LicenseResult ok = LicenseApi.VerifyForMacs(new[] { "AA-BB-CC-DD-EE-FF" }, new[] { "BAM" }, temp);
                if (!ok.Success)
                    throw new InvalidOperationException("검증 DLL 라운드트립 실패: " + ok.Error);
                if (ok.UserName != "tester" || !ok.HasGroup("SDS") || !ok.HasAnyApp("BAM", "AL"))
                    throw new InvalidOperationException("검증 결과가 원본과 다릅니다.");

                LicenseResult denied = LicenseApi.VerifyForMacs(new[] { "AABBCCDDEEFF" }, new[] { "JP" }, temp);
                if (denied.Success || denied.ErrorCode != LicenseErrorCode.AppDenied)
                    throw new InvalidOperationException("앱 토큰 거절이 동작하지 않습니다.");

                LicenseResult unknown = LicenseApi.VerifyForMacs(new[] { "000011112222" }, null, temp);
                if (unknown.Success || unknown.ErrorCode != LicenseErrorCode.MachineNotLicensed)
                    throw new InvalidOperationException("미등록 MAC 거절이 동작하지 않습니다.");

                LicenseResult alCompat = LicenseApi.VerifyForMacs(new[] { "AABBCCDDEEFF" }, new[] { "PT", "AL" }, temp);
                if (!alCompat.Success)
                    throw new InvalidOperationException("PocTrace AL 호환 검증이 실패했습니다: " + alCompat.Error);

                var ptRecord = new LicenseRecord
                {
                    MacAddress = "AA-BB-CC-DD-EE-FF",
                    UserName = "ptuser",
                    AuthorizedGroup = "SDS",
                    AccessApps = "PT",
                    ExpireDate = new DateTime(2026, 12, 31)
                };
                ptRecord.IsValid = true;
                File.WriteAllBytes(temp, LicenseIssuer.Issue(new[] { ptRecord }, keys));
                LicenseResult ptOk = LicenseApi.VerifyForMacs(new[] { "AABBCCDDEEFF" }, new[] { "PT", "AL" }, temp);
                if (!ptOk.Success || !ptOk.HasAnyApp("PT"))
                    throw new InvalidOperationException("PocTrace PT 검증이 실패했습니다: " + ptOk.Error);
                LicenseResult bamOnPt = LicenseApi.VerifyForMacs(new[] { "AABBCCDDEEFF" }, new[] { "BAM" }, temp);
                if (bamOnPt.Success || bamOnPt.ErrorCode != LicenseErrorCode.AppDenied)
                    throw new InvalidOperationException("PT 전용 라이선스가 BAM을 통과하면 안 됩니다.");

                var expired = new LicenseRecord
                {
                    MacAddress = "AABBCCDDEEFF",
                    UserName = "old",
                    AuthorizedGroup = "SDS",
                    AccessApps = "BAM",
                    ExpireDate = DateTime.Today.AddDays(-1)
                };
                expired.IsValid = true;
                File.WriteAllBytes(temp, LicenseIssuer.Issue(new[] { expired }, keys));
                LicenseResult expiredResult = LicenseApi.VerifyForMacs(new[] { "AABBCCDDEEFF" }, new[] { "BAM" }, temp);
                if (expiredResult.Success || expiredResult.ErrorCode != LicenseErrorCode.Expired)
                    throw new InvalidOperationException("만료일 거절이 동작하지 않습니다.");

                blob[50] ^= 0x5A;
                File.WriteAllBytes(temp, blob);
                LicenseResult tampered = LicenseApi.VerifyForMacs(new[] { "AABBCCDDEEFF" }, null, temp);
                if (tampered.Success)
                    throw new InvalidOperationException("변조된 파일은 실패해야 합니다.");
            }
            finally
            {
                try { File.Delete(temp); } catch (IOException) { }
            }
        }
    }
}
