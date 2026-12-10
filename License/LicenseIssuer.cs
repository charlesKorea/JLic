using System;
using System.Collections.Generic;
using System.Linq;
using JLic;

namespace JLicManager
{
    public static class LicenseIssuer
    {
        public static byte[] Issue(IEnumerable<LicenseRecord> records, LicenseIssuerKeys keys)
        {
            if (records == null)
                throw new ArgumentNullException("records");
            if (keys == null)
                throw new ArgumentNullException("keys");

            var users = records.Select(r => ToEntry(r, keys.Client.HmacPepper)).ToArray();
            if (users.Length == 0)
                throw new InvalidOperationException("발급할 사용자가 없습니다.");

            LicenseDocument document = LicenseDocument.Create(users);
            SealedLicense sealedLicense = LicenseContainer.Seal(document, keys.Client);
            byte[] signature = LicenseKeyStore.Sign(sealedLicense.SignInput, keys.RsaPrivateXml);
            return LicenseContainer.AttachSignature(sealedLicense.UnsignedFile, signature);
        }

        private static LicenseUserEntry ToEntry(LicenseRecord record, byte[] pepper)
        {
            return new LicenseUserEntry
            {
                MacHash = LicenseBinding.HashMac(pepper, record.MacAddress),
                UserName = (record.UserName ?? "").Trim(),
                Group = (record.AuthorizedGroup ?? "").Trim(),
                Apps = LicenseCatalog.NormalizeAppArray(record.AccessApps),
                ExpireDate = record.ExpireDate.HasValue ? record.ExpireDate.Value.ToString("yyyyMMdd") : null
            };
        }
    }
}
