using System;
using System.Globalization;
using JLic;

namespace JLicManager
{
    public static class LicensePayload
    {
        public const char FieldSeparator = '_';

        public static string NormalizeMac(string mac)
        {
            return LicenseBinding.NormalizeMac(mac);
        }

        public static bool IsNormalizedMac(string mac)
        {
            return LicenseBinding.IsNormalizedMac(mac);
        }

        public static string ToPlainText(LicenseRecord record)
        {
            if (record == null)
                throw new ArgumentNullException("record");

            string mac = NormalizeMac(record.MacAddress);
            string user = (record.UserName ?? "").Trim();
            string group = (record.AuthorizedGroup ?? "").Trim();
            string apps = (record.AccessApps ?? "").Trim();

            if (record.ExpireDate.HasValue)
                return string.Format("{0}_{1}_{2}_{3}_{4}", mac, user, group, apps, record.ExpireDate.Value.ToString("yyyyMMdd"));

            return string.Format("{0}_{1}_{2}_{3}", mac, user, group, apps);
        }

        public static LicenseRecord Parse(string plainText)
        {
            if (string.IsNullOrWhiteSpace(plainText))
                throw new ArgumentException("라이선스 본문이 비어 있습니다.");

            var parts = plainText.Split(FieldSeparator);
            if (parts.Length < 4)
                throw new FormatException("라이선스 필드가 부족합니다. MAC_이름_권한_앱[_만료일] 형식이어야 합니다.");

            var record = new LicenseRecord
            {
                MacAddress = NormalizeMac(parts[0]),
                UserName = parts[1].Trim(),
                AuthorizedGroup = parts[2].Trim(),
                AccessApps = parts[3].Trim()
            };

            if (parts.Length >= 5 && !string.IsNullOrWhiteSpace(parts[4]))
            {
                DateTime expire;
                if (!DateTime.TryParseExact(parts[4].Trim(), new[] { "yyyyMMdd", "yyyy-MM-dd" },
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out expire))
                    throw new FormatException("만료일 형식이 올바르지 않습니다. yyyyMMdd 를 사용하세요.");
                record.ExpireDate = expire.Date;
            }

            return record;
        }

        public static DateTime? ParseExpireDate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            value = value.Trim();
            DateTime parsed;
            string[] formats = { "yyyy-MM-dd", "yyyyMMdd", "yyyy/MM/dd", "yyyy.MM.dd", "M/d/yyyy", "d/M/yyyy" };
            if (DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                return parsed.Date;

            double oa;
            if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out oa)
                && oa > 20000 && oa < 80000)
            {
                try
                {
                    return DateTime.FromOADate(oa).Date;
                }
                catch (ArgumentException)
                {
                    return null;
                }
            }

            if (DateTime.TryParse(value, CultureInfo.CurrentCulture, DateTimeStyles.None, out parsed))
                return parsed.Date;

            return null;
        }
    }
}
