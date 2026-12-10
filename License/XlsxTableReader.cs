using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml.Linq;

namespace JLicManager
{
    public static class XlsxTableReader
    {
        public static List<string[]> ReadFirstSheet(string path)
        {
            using (var zip = ZipFile.OpenRead(path))
            {
                var shared = ReadSharedStrings(zip);
                var sheetEntry = FindFirstWorksheet(zip);
                if (sheetEntry == null)
                    throw new InvalidDataException("xlsx 워크시트를 찾을 수 없습니다.");

                using (var stream = sheetEntry.Open())
                {
                    var doc = XDocument.Load(stream);
                    return ParseSheet(doc, shared);
                }
            }
        }

        private static ZipArchiveEntry FindFirstWorksheet(ZipArchive zip)
        {
            var workbook = zip.GetEntry("xl/workbook.xml");
            if (workbook != null)
            {
                using (var stream = workbook.Open())
                {
                    var doc = XDocument.Load(stream);
                    XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
                    XNamespace r = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
                    var firstSheet = doc.Root != null
                        ? doc.Root.Descendants(ns + "sheet").FirstOrDefault()
                        : null;
                    var relId = firstSheet != null ? (string)firstSheet.Attribute(r + "id") : null;
                    if (!string.IsNullOrEmpty(relId))
                    {
                        var rels = zip.GetEntry("xl/_rels/workbook.xml.rels");
                        if (rels != null)
                        {
                            using (var relStream = rels.Open())
                            {
                                var relDoc = XDocument.Load(relStream);
                                XNamespace relNs = "http://schemas.openxmlformats.org/package/2006/relationships";
                                var target = relDoc.Root.Elements(relNs + "Relationship")
                                    .Where(x => (string)x.Attribute("Id") == relId)
                                    .Select(x => (string)x.Attribute("Target"))
                                    .FirstOrDefault();
                                if (!string.IsNullOrEmpty(target))
                                {
                                    var entryName = target.Replace('\\', '/');
                                    if (!entryName.StartsWith("xl/", StringComparison.OrdinalIgnoreCase))
                                        entryName = "xl/" + entryName.TrimStart('/');
                                    var found = zip.GetEntry(entryName);
                                    if (found != null)
                                        return found;
                                }
                            }
                        }
                    }
                }
            }

            return zip.Entries.FirstOrDefault(e =>
                e.FullName.StartsWith("xl/worksheets/sheet", StringComparison.OrdinalIgnoreCase)
                && e.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase));
        }

        private static List<string> ReadSharedStrings(ZipArchive zip)
        {
            var list = new List<string>();
            var entry = zip.GetEntry("xl/sharedStrings.xml");
            if (entry == null)
                return list;

            using (var stream = entry.Open())
            {
                var doc = XDocument.Load(stream);
                XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
                foreach (var si in doc.Root.Elements(ns + "si"))
                {
                    var texts = si.Descendants(ns + "t").Select(t => (string)t);
                    list.Add(string.Concat(texts));
                }
            }
            return list;
        }

        private static List<string[]> ParseSheet(XDocument doc, List<string> shared)
        {
            XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
            var rows = new List<string[]>();
            int maxCol = 0;
            var parsedRows = new List<Dictionary<int, string>>();

            foreach (var row in doc.Root.Descendants(ns + "sheetData").Elements(ns + "row"))
            {
                var map = new Dictionary<int, string>();
                foreach (var cell in row.Elements(ns + "c"))
                {
                    var reference = (string)cell.Attribute("r");
                    int col = ColumnIndex(reference);
                    if (col < 0)
                        continue;
                    map[col] = ReadCell(cell, shared, ns);
                    if (col > maxCol)
                        maxCol = col;
                }
                parsedRows.Add(map);
            }

            foreach (var map in parsedRows)
            {
                var values = new string[maxCol + 1];
                for (int i = 0; i <= maxCol; i++)
                    values[i] = map.ContainsKey(i) ? map[i] : "";
                if (values.Any(v => !string.IsNullOrWhiteSpace(v)))
                    rows.Add(values);
            }

            return rows;
        }

        private static string ReadCell(XElement cell, List<string> shared, XNamespace ns)
        {
            var type = (string)cell.Attribute("t");
            var value = (string)cell.Element(ns + "v");
            var inline = cell.Element(ns + "is");
            if (inline != null)
                return string.Concat(inline.Descendants(ns + "t").Select(t => (string)t));

            if (string.IsNullOrEmpty(value))
                return "";

            if (type == "s")
            {
                int index;
                if (int.TryParse(value, out index) && index >= 0 && index < shared.Count)
                    return shared[index];
                return "";
            }

            if (type == "b")
                return value == "1" ? "TRUE" : "FALSE";

            if (type == "str" || type == "inlineStr")
                return value;

            return value;
        }

        private static int ColumnIndex(string reference)
        {
            if (string.IsNullOrEmpty(reference))
                return -1;

            int index = 0;
            foreach (char c in reference)
            {
                if (c < 'A' || c > 'Z')
                    break;
                index = index * 26 + (c - 'A' + 1);
            }
            return index - 1;
        }

        public static string NormalizeExcelDateCell(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return "";

            double oa;
            if (double.TryParse(raw.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out oa)
                && oa > 20000 && oa < 80000)
            {
                try
                {
                    return DateTime.FromOADate(oa).ToString("yyyy-MM-dd");
                }
                catch (ArgumentException)
                {
                    return raw.Trim();
                }
            }
            return raw.Trim();
        }
    }
}
