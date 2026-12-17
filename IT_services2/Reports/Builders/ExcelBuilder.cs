using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT_services2.Reports.Builders
{
    public class ExcelBuilder : IReportBuilder
    {
        private SpreadsheetDocument _document;
        private WorksheetPart _worksheetPart;
        private SheetData _sheetData;
        private SharedStringTablePart _sharedStringsPart;
        private List<string> _sharedStrings = new List<string>();

        public void Create(string filePath)
        {
            _document = SpreadsheetDocument.Create(filePath,
                SpreadsheetDocumentType.Workbook);

            var workbookPart = _document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            _sharedStringsPart = workbookPart.AddNewPart<SharedStringTablePart>();
            _sharedStringsPart.SharedStringTable = new SharedStringTable();

            _worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            _worksheetPart.Worksheet = new Worksheet(new SheetData());
            _sheetData = _worksheetPart.Worksheet.GetFirstChild<SheetData>();

            var sheets = workbookPart.Workbook.AppendChild(new Sheets());
            var sheet = new Sheet
            {
                Id = workbookPart.GetIdOfPart(_worksheetPart),
                SheetId = 1,
                Name = "Отчет"
            };
            sheets.Append(sheet);
        }

        public void AddHeader(string text)
        {
            AddRow(new[] { text }, bold: true);
        }

        public void AddText(string text)
        {
            AddRow(new[] { text });
        }

        public void AddTable(string[] headers, List<string[]> rows)
        {
            // Валидация колонок
            if (headers == null || headers.Length == 0)
                throw new System.ArgumentException("Заголовки не заданы");

            AddRow(headers, bold: true);

            rows.Select(r => r).ToList().ForEach(r => AddRow(r));
        }

        public void AddTotalRow(string[] totals)
        {
            AddRow(totals, bold: true);
        }

        private void AddRow(string[] values, bool bold = false)
        {
            var row = new Row();
            for (int i = 0; i < values.Length; i++)
            {
                var cell = new Cell();
                var index = GetSharedStringIndex(values[i]);
                cell.DataType = CellValues.SharedString;
                cell.CellValue = new CellValue(index.ToString());
                cell.CellReference = GetCellReference(i + 1, row.RowIndex ?? (uint)(_sheetData.ChildElements.Count + 1));
                row.Append(cell);
            }
            _sheetData.Append(row);
        }

        private uint GetSharedStringIndex(string value)
        {
            var index = _sharedStrings.IndexOf(value);
            if (index < 0)
            {
                _sharedStrings.Add(value);
                index = _sharedStrings.Count - 1;
            }
            return (uint)index;
        }

        private string GetCellReference(int colIndex, uint rowIndex)
        {
            string colLetter = "";
            int c = colIndex;
            while (c > 0)
            {
                c--;
                colLetter = (char)('A' + c % 26) + colLetter;
                c /= 26;
            }
            return $"{colLetter}{rowIndex}";
        }

        public void Save(string filePath)
        {
            // Сохраняем общие строки
            _sharedStringsPart.SharedStringTable.Save();
            _worksheetPart.Worksheet.Save();
            _document.WorkbookPart.Workbook.Save();
            _document.Dispose();
        }
    }
}
