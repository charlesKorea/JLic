using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;

namespace JLicManager
{
    public sealed class OpenExcelReadResult
    {
        public List<LicenseRecord> Records { get; set; }
        public string SourceLabel { get; set; }
    }

    /// <summary>
    /// 이미 열려 있는 Excel에서만 읽는다. 파일을 저장하거나 Excel을 종료하지 않는다.
    /// Interop 어셈블리 없이 실행 중인 Excel.Application 에 late-bind 한다.
    /// </summary>
    public static class OpenExcelWorkbookReader
    {
        public static bool TryGetRunningExcel(out object excel)
        {
            excel = null;
            try
            {
                excel = Marshal.GetActiveObject("Excel.Application");
                return excel != null;
            }
            catch (COMException)
            {
                return false;
            }
        }

        public static OpenExcelReadResult ReadActive()
        {
            object excel;
            if (!TryGetRunningExcel(out excel))
                throw new InvalidOperationException("열려 있는 Excel이 없습니다. 사용자 목록 통합문서를 연 뒤 다시 시도하세요.");

            var released = new List<object>();
            try
            {
                Keep(released, excel);
                object workbooks = Get(excel, "Workbooks");
                Keep(released, workbooks);
                int bookCount = Convert.ToInt32(Get(workbooks, "Count"), CultureInfo.InvariantCulture);
                if (bookCount < 1)
                    throw new InvalidOperationException("Excel은 실행 중이지만 열린 통합문서가 없습니다.");

                object activeBook = Get(excel, "ActiveWorkbook");
                if (activeBook != null)
                    Keep(released, activeBook);

                OpenExcelReadResult result = TryReadWorkbook(activeBook, released);
                if (result != null)
                    return result;

                for (int i = 1; i <= bookCount; i++)
                {
                    object book = GetItem(workbooks, i);
                    Keep(released, book);
                    if (activeBook != null && ReferenceEquals(book, activeBook))
                        continue;
                    result = TryReadWorkbook(book, released);
                    if (result != null)
                        return result;
                }

                throw new InvalidOperationException(
                    "열린 엑셀에서 MAC/이름/권한/앱 열을 찾지 못했습니다.\n첫 행에 MACAddress, UserName, AuthorizedGroup, AccessApps, ExpireDate 헤더를 두세요.");
            }
            finally
            {
                for (int i = released.Count - 1; i >= 0; i--)
                    Release(released[i]);
            }
        }

        private static OpenExcelReadResult TryReadWorkbook(object workbook, List<object> released)
        {
            if (workbook == null)
                return null;

            object sheets = Get(workbook, "Worksheets");
            if (sheets == null)
                return null;
            Keep(released, sheets);

            object activeSheet = null;
            try
            {
                activeSheet = Get(workbook, "ActiveSheet");
                if (activeSheet != null)
                    Keep(released, activeSheet);
            }
            catch (TargetInvocationException)
            {
                activeSheet = null;
            }

            OpenExcelReadResult fromActive = TryReadSheet(workbook, activeSheet, released);
            if (fromActive != null)
                return fromActive;

            int sheetCount = Convert.ToInt32(Get(sheets, "Count"), CultureInfo.InvariantCulture);
            for (int i = 1; i <= sheetCount; i++)
            {
                object sheet = GetItem(sheets, i);
                Keep(released, sheet);
                OpenExcelReadResult result = TryReadSheet(workbook, sheet, released);
                if (result != null)
                    return result;
            }
            return null;
        }

        private static OpenExcelReadResult TryReadSheet(object workbook, object sheet, List<object> released)
        {
            if (sheet == null)
                return null;

            object used;
            try
            {
                used = Get(sheet, "UsedRange");
            }
            catch (TargetInvocationException)
            {
                return null;
            }
            if (used == null)
                return null;
            Keep(released, used);

            object values = Get(used, "Value2");
            List<string[]> rows = ToRows(values);
            if (rows.Count < 2)
                return null;
            if (LicenseUserFileReader.FindHeaderMap(rows[0]) == null)
                return null;

            List<LicenseRecord> records = LicenseUserFileReader.FromRows(rows);
            if (records.Count == 0)
                return null;

            string bookName = Convert.ToString(Get(workbook, "Name"));
            string sheetName = Convert.ToString(Get(sheet, "Name"));
            return new OpenExcelReadResult
            {
                Records = records,
                SourceLabel = "열린 엑셀: " + bookName + " / " + sheetName
            };
        }

        private static List<string[]> ToRows(object values)
        {
            var rows = new List<string[]>();
            if (values == null || values == DBNull.Value)
                return rows;

            var matrix = values as object[,];
            if (matrix == null)
            {
                rows.Add(new[] { CellText(values) });
                return rows;
            }

            int rowMin = matrix.GetLowerBound(0);
            int rowMax = matrix.GetUpperBound(0);
            int colMin = matrix.GetLowerBound(1);
            int colMax = matrix.GetUpperBound(1);
            int width = colMax - colMin + 1;

            for (int r = rowMin; r <= rowMax; r++)
            {
                var row = new string[width];
                bool empty = true;
                for (int c = colMin; c <= colMax; c++)
                {
                    string text = CellText(matrix[r, c]);
                    row[c - colMin] = text;
                    if (text.Length > 0)
                        empty = false;
                }
                if (!empty)
                    rows.Add(row);
            }
            return rows;
        }

        internal static string CellText(object value)
        {
            if (value == null || value == DBNull.Value)
                return "";
            if (value is DateTime)
                return ((DateTime)value).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            if (value is double)
            {
                double number = (double)value;
                if (number >= 100000000000d && number < 1000000000000d)
                    return Math.Round(number).ToString("F0", CultureInfo.InvariantCulture);
                return Convert.ToString(number, CultureInfo.InvariantCulture);
            }
            return Convert.ToString(value, CultureInfo.CurrentCulture).Trim();
        }

        private static object Get(object target, string name)
        {
            return target.GetType().InvokeMember(name, BindingFlags.GetProperty, null, target, null);
        }

        private static object GetItem(object target, int index)
        {
            return target.GetType().InvokeMember("Item", BindingFlags.GetProperty, null, target, new object[] { index });
        }

        private static void Keep(List<object> released, object com)
        {
            if (com != null && Marshal.IsComObject(com))
                released.Add(com);
        }

        private static void Release(object com)
        {
            if (com == null || !Marshal.IsComObject(com))
                return;
            try
            {
                Marshal.FinalReleaseComObject(com);
            }
            catch (COMException)
            {
            }
        }
    }
}
