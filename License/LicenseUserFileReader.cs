using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace JLicManager
{
    public static class LicenseUserFileReader
    {
        public static List<LicenseRecord> Read(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                throw new FileNotFoundException("사용자 목록 파일을 찾을 수 없습니다.", path);

            string ext = Path.GetExtension(path);
            List<string[]> rows;
            if (ext.Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                rows = XlsxTableReader.ReadFirstSheet(path);
            else if (ext.Equals(".csv", StringComparison.OrdinalIgnoreCase)
                     || ext.Equals(".tsv", StringComparison.OrdinalIgnoreCase)
                     || ext.Equals(".txt", StringComparison.OrdinalIgnoreCase))
                rows = ReadDelimited(path);
            else
                throw new NotSupportedException("csv, tsv, txt, xlsx 파일만 지원합니다.");

            return ToRecords(rows);
        }

        public static void WriteTemplate(string path)
        {
            File.WriteAllText(path, SampleCsv(), new UTF8Encoding(true));
        }

        public static string SampleCsv()
        {
            var csv = new StringBuilder();
            csv.AppendLine("MACAddress,UserName,AuthorizedGroup,AccessApps,ExpireDate");
            csv.AppendLine("AA-BB-CC-DD-EE-FF,홍길동,SDS,BAM|AL,2026-12-31");
            csv.AppendLine("11:22:33:44:55:66,김관리,Admin,AL|JP|SP|BAM,2026-12-31");
            csv.AppendLine("CCDDEEFF0011,박협력,2차,JP,2026-06-30");
            csv.AppendLine("ff ee dd cc bb aa,이SCS,SCS,SP|AL,");
            return csv.ToString();
        }

        public static List<LicenseRecord> FromRows(List<string[]> rows)
        {
            return ToRecords(rows);
        }

        public static Dictionary<string, int> FindHeaderMap(string[] header)
        {
            return MapHeaders(header);
        }

        private static List<string[]> ReadDelimited(string path)
        {
            var lines = File.ReadAllLines(path, DetectEncoding(path))
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .ToList();
            if (lines.Count == 0)
                return new List<string[]>();

            char delimiter = DetectDelimiter(lines[0]);
            return lines.Select(line => SplitDelimitedLine(line, delimiter)).ToList();
        }

        private static Encoding DetectEncoding(string path)
        {
            var bom = new byte[3];
            using (var fs = File.OpenRead(path))
            {
                fs.Read(bom, 0, 3);
            }
            if (bom[0] == 0xEF && bom[1] == 0xBB && bom[2] == 0xBF)
                return new UTF8Encoding(true);
            return Encoding.Default;
        }

        private static char DetectDelimiter(string header)
        {
            if (header.Count(c => c == '\t') > header.Count(c => c == ','))
                return '\t';
            return ',';
        }

        private static string[] SplitDelimitedLine(string line, char delimiter)
        {
            var values = new List<string>();
            var current = new StringBuilder();
            bool quoted = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (quoted && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        quoted = !quoted;
                    }
                }
                else if (c == delimiter && !quoted)
                {
                    values.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }
            values.Add(current.ToString());
            return values.ToArray();
        }

        private static List<LicenseRecord> ToRecords(List<string[]> rows)
        {
            var records = new List<LicenseRecord>();
            if (rows == null || rows.Count == 0)
                return records;

            int start = 0;
            var map = MapHeaders(rows[0]);
            if (map != null)
                start = 1;

            for (int i = start; i < rows.Count; i++)
            {
                var row = rows[i];
                var record = map != null
                    ? FromMappedRow(row, map, i + 1)
                    : FromPositionalRow(row, i + 1);
                if (IsEmpty(record))
                    continue;
                records.Add(record);
            }

            LicenseValidator.ValidateAll(records);
            return records;
        }

        private static LicenseRecord FromMappedRow(string[] row, Dictionary<string, int> map, int sourceRow)
        {
            return new LicenseRecord
            {
                SourceRow = sourceRow,
                MacAddress = Cell(row, map, "mac"),
                UserName = Cell(row, map, "name"),
                AuthorizedGroup = Cell(row, map, "group"),
                AccessApps = Cell(row, map, "apps"),
                ExpireDate = LicensePayload.ParseExpireDate(NormalizeExpireCell(Cell(row, map, "expire")))
            };
        }

        private static LicenseRecord FromPositionalRow(string[] row, int sourceRow)
        {
            return new LicenseRecord
            {
                SourceRow = sourceRow,
                MacAddress = Cell(row, 0),
                UserName = Cell(row, 1),
                AuthorizedGroup = Cell(row, 2),
                AccessApps = Cell(row, 3),
                ExpireDate = LicensePayload.ParseExpireDate(NormalizeExpireCell(Cell(row, 4)))
            };
        }

        private static Dictionary<string, int> MapHeaders(string[] header)
        {
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < header.Length; i++)
            {
                string key = NormalizeHeader(header[i]);
                if (key != null && !map.ContainsKey(key))
                    map[key] = i;
            }
            return map.ContainsKey("mac") ? map : null;
        }

        private static string NormalizeHeader(string header)
        {
            if (string.IsNullOrWhiteSpace(header))
                return null;

            string h = header.Trim();
            int cut = h.IndexOfAny(new[] { '(', '[' });
            if (cut > 0)
                h = h.Substring(0, cut);
            h = h.Replace(" ", "").Replace("_", "").Replace("-", "").Replace(":", "").ToLowerInvariant();

            if (h == "mac" || h == "macaddress" || h == "맥" || h == "맥주소" || h.Contains("맥주소")
                || h.Contains("macaddress") || h == "물리주소" || h == "physicaladdress")
                return "mac";
            if (h == "username" || h == "name" || h == "사용자" || h == "이름" || h == "성명")
                return "name";
            if (h == "authorizedgroup" || h == "group" || h == "권한" || h == "권한그룹" || h == "그룹")
                return "group";
            if (h == "accessapps" || h == "apps" || h == "앱" || h == "앱권한" || h == "프로그램")
                return "apps";
            if (h == "expiredate" || h == "expiry" || h == "expireddate" || h == "만료" || h == "만료일")
                return "expire";
            return null;
        }

        private static string Cell(string[] row, Dictionary<string, int> map, string key)
        {
            int index;
            if (!map.TryGetValue(key, out index))
                return "";
            return Cell(row, index);
        }

        private static string Cell(string[] row, int index)
        {
            if (row == null || index < 0 || index >= row.Length || row[index] == null)
                return "";
            return row[index].Trim();
        }

        private static string NormalizeExpireCell(string value)
        {
            return XlsxTableReader.NormalizeExcelDateCell(value);
        }

        private static bool IsEmpty(LicenseRecord record)
        {
            return string.IsNullOrWhiteSpace(record.MacAddress)
                   && string.IsNullOrWhiteSpace(record.UserName)
                   && string.IsNullOrWhiteSpace(record.AuthorizedGroup)
                   && string.IsNullOrWhiteSpace(record.AccessApps)
                   && !record.ExpireDate.HasValue;
        }
    }
}
