using System;
using System.Collections.Generic;
using System.Linq;
using JLic;

namespace JLicManager
{
    public static class LicenseValidator
    {
        public static void ValidateAll(IList<LicenseRecord> records)
        {
            if (records == null)
                throw new ArgumentNullException("records");

            var macCounts = records
                .Select(r => LicenseBinding.NormalizeMac(r.MacAddress))
                .Where(mac => mac.Length > 0)
                .GroupBy(mac => mac)
                .ToDictionary(g => g.Key, g => g.Count());

            foreach (var record in records)
                ValidateOne(record, macCounts);
        }

        public static void ValidateOne(LicenseRecord record, IDictionary<string, int> macCounts = null)
        {
            var errors = new List<string>();
            var warnings = new List<string>();

            string mac = LicenseBinding.NormalizeMac(record.MacAddress);
            record.MacAddress = mac;

            if (!LicenseBinding.IsNormalizedMac(mac))
                errors.Add("MAC은 12자리 16진수여야 합니다.");
            else if (LicenseBinding.IsReservedMac(mac))
                errors.Add("000000000000 / FFFFFFFFFFFF MAC은 사용할 수 없습니다.");

            record.UserName = (record.UserName ?? "").Trim();
            record.AuthorizedGroup = (record.AuthorizedGroup ?? "").Trim();
            record.AccessApps = LicenseCatalog.NormalizeApps(record.AccessApps);

            if (string.IsNullOrWhiteSpace(record.UserName))
                errors.Add("사용자 이름이 비어 있습니다.");
            if (string.IsNullOrWhiteSpace(record.AuthorizedGroup))
                errors.Add("권한 그룹이 비어 있습니다.");
            if (string.IsNullOrWhiteSpace(record.AccessApps))
                errors.Add("앱 권한이 비어 있습니다.");

            if (!string.IsNullOrWhiteSpace(record.AuthorizedGroup) && !LicenseCatalog.IsKnownGroup(record.AuthorizedGroup))
                warnings.Add("권한 그룹 확인 필요: " + record.AuthorizedGroup);

            var unknownApps = LicenseCatalog.SplitApps(record.AccessApps)
                .Where(app => !LicenseCatalog.KnownApps.Contains(app, StringComparer.OrdinalIgnoreCase))
                .ToList();
            if (unknownApps.Count > 0)
                warnings.Add("앱 코드 확인 필요: " + string.Join(",", unknownApps));

            if (record.ExpireDate.HasValue && record.ExpireDate.Value.Date < DateTime.Today)
                errors.Add("만료일이 이미 지났습니다.");

            if (macCounts != null && LicenseBinding.IsNormalizedMac(mac) && macCounts[mac] > 1)
                errors.Add("동일한 MAC이 중복되어 있습니다.");

            record.IsValid = errors.Count == 0;
            if (errors.Count > 0)
                record.ValidationMessage = string.Join(" / ", errors);
            else if (warnings.Count > 0)
                record.ValidationMessage = "OK (" + string.Join(" / ", warnings) + ")";
            else
                record.ValidationMessage = "OK";
        }
    }
}
