using System;

namespace JLicManager
{
    public sealed class LicenseRecord
    {
        public int SourceRow { get; set; }
        public string MacAddress { get; set; } = "";
        public string UserName { get; set; } = "";
        public string AuthorizedGroup { get; set; } = "";
        public string AccessApps { get; set; } = "";
        public DateTime? ExpireDate { get; set; }
        public string ValidationMessage { get; set; } = "";
        public bool IsValid { get; set; }

        public string ExpireDateText
        {
            get { return ExpireDate.HasValue ? ExpireDate.Value.ToString("yyyy-MM-dd") : ""; }
        }
    }
}
