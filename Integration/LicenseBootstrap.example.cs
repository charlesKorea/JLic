using System;
using System.Windows.Forms;
using JLic;

namespace YourApp
{
    // 기존 GetLicenseVerifiedUser / TripleDES / File.ReadAllLines("Lic\\jlab.lic") 를 이 호출로 교체하세요.
    //
    // 프로젝트 참조: 라이센스 코드/1. Latest Source Code/JLic.Core/JLic.Core.csproj
    // 배포 필수: YourApp.exe , JLic.Core.dll , Lic\jlab.lic
    // 배포 금지: JLicManager.exe , Keys\issuer.keys
    // 키를 재발급한 경우에만: JLic.client.keys 를 EXE 옆에
    internal static class LicenseBootstrap
    {
        public static LicenseResult Require(string appCode)
        {
            LicenseResult lic = LicenseApi.Verify(appCode);
            if (!lic.Success)
            {
                MessageBox.Show(lic.Error, "라이선스 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(0);
            }
            return lic;
        }

        // jBAM
        public static LicenseResult RequireBam()
        {
            LicenseResult lic = Require("BAM");
            if (!lic.HasGroup("Admin", "SCS", "SDS"))
            {
                MessageBox.Show("권한이 없습니다.", "라이선스 오류");
                Environment.Exit(0);
            }
            return lic;
        }

        // JPorter
        public static LicenseResult RequirePorter()
        {
            LicenseResult lic = LicenseApi.VerifyAnyApp(new[] { "AL", "JP" });
            if (!lic.Success)
            {
                MessageBox.Show(lic.Error, "라이센스 오류");
                Environment.Exit(0);
            }
            return lic;
        }

        // Scheduler.Platform
        public static LicenseResult RequireScheduler()
        {
            return RequireAny("AL", "SP", "JP");
        }

        // PocTrace Viewer / Web / 철거 / 노즐. 기존 AL 목록도 통과.
        public static LicenseResult RequirePocTrace()
        {
            return RequireAny("PT", "AL");
        }

        public static LicenseResult RequireAny(params string[] appCodes)
        {
            LicenseResult lic = LicenseApi.VerifyAnyApp(appCodes);
            if (!lic.Success)
            {
                MessageBox.Show(lic.Error, "라이선스 오류");
                Environment.Exit(0);
            }
            return lic;
        }
    }
}
