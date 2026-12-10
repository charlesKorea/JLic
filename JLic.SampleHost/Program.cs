using System;
using JLic;

namespace JLic.SampleHost
{
    /// <summary>
    /// 각 앱에서 쓰는 최소 연동 예.
    /// 실제 앱은 MessageBox 후 Environment.Exit(0) 로 실패 시 종료하면 됩니다.
    /// </summary>
    internal static class Program
    {
        private static int Main(string[] args)
        {
            string app = args.Length > 0 ? args[0] : "BAM";
            string path = args.Length > 1 ? args[1] : null;

            LicenseResult lic = LicenseApi.Verify(app, path);
            if (!lic.Success)
            {
                Console.Error.WriteLine("LICENSE_FAIL " + lic.ErrorCode + " " + lic.Error);
                return 2;
            }

            Console.WriteLine("LICENSE_OK user=" + lic.UserName
                + " group=" + lic.Group
                + " apps=" + string.Join("|", lic.Apps)
                + " expire=" + (lic.ExpireDate.HasValue ? lic.ExpireDate.Value.ToString("yyyy-MM-dd") : "-"));
            Console.WriteLine("admin=" + lic.HasGroup("Admin") + " canBam=" + lic.HasAnyApp("BAM"));
            return 0;
        }
    }
}
