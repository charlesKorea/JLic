using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace JLicManager
{
    public sealed class LicenseWriteResult
    {
        public string OutputPath { get; set; }
        public string BackupPath { get; set; }
        public int Count { get; set; }
    }

    public static class LicenseFileWriter
    {
        public static LicenseWriteResult Write(IEnumerable<LicenseRecord> records, string outputPath)
        {
            if (records == null)
                throw new ArgumentNullException("records");
            if (string.IsNullOrWhiteSpace(outputPath))
                throw new ArgumentException("출력 경로가 비어 있습니다.");

            var valid = records.Where(r => r != null && r.IsValid).ToList();
            if (valid.Count == 0)
                throw new InvalidOperationException("유효한 라이선스 행이 없습니다.");

            LicenseIssuerKeys keys = LicenseKeyStore.LoadOrCreate();
            byte[] blob = LicenseIssuer.Issue(valid, keys);

            string directory = Path.GetDirectoryName(outputPath);
            if (string.IsNullOrEmpty(directory))
                directory = Environment.CurrentDirectory;
            Directory.CreateDirectory(directory);

            string tempPath = Path.Combine(directory, Path.GetFileName(outputPath) + "." + Guid.NewGuid().ToString("N") + ".tmp");
            File.WriteAllBytes(tempPath, blob);

            string backupPath = null;
            if (File.Exists(outputPath))
            {
                backupPath = Path.Combine(directory, "backup", DateTime.Now.ToString("yyyyMMdd_HHmmss"), Path.GetFileName(outputPath));
                Directory.CreateDirectory(Path.GetDirectoryName(backupPath));
                File.Copy(outputPath, backupPath, false);
            }

            if (File.Exists(outputPath))
                File.Replace(tempPath, outputPath, null);
            else
                File.Move(tempPath, outputPath);

            return new LicenseWriteResult
            {
                OutputPath = outputPath,
                BackupPath = backupPath,
                Count = valid.Count
            };
        }
    }
}
