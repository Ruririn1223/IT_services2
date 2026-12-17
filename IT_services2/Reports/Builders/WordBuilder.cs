using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT_services2.Reports.Builders
{
    public class WordBuilder : IReportBuilder
    {
        private WordprocessingDocument _document;
        private Body _body;

        public void Create(string filePath)
        {
            _document = WordprocessingDocument.Create(filePath,
                WordprocessingDocumentType.Document);
            var mainPart = _document.AddMainDocumentPart();
            mainPart.Document = new Document();
            _body = mainPart.Document.AppendChild(new Body());
        }

        public void AddHeader(string text)
        {
            // Параграф с жирным шрифтом
            var paragraph = new Paragraph(
                new Run(
                    new RunProperties(new Bold()),
                    new Text(text)
                )
            );
            _body.Append(paragraph);
        }

        public void AddText(string text)
        {
            var paragraph = new Paragraph(new Run(new Text(text)));
            _body.Append(paragraph);
        }

        public void AddTable(string[] headers, List<string[]> rows)
        {
            var table = new Table();

            // Свойства таблицы с границами
            var tableProps = new TableProperties(
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 4 },
                    new BottomBorder { Val = BorderValues.Single, Size = 4 },
                    new LeftBorder { Val = BorderValues.Single, Size = 4 },
                    new RightBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }
                )
            );
            table.AppendChild(tableProps);

            // Сетка таблицы
            var grid = new TableGrid();
            headers.ToList().ForEach(_ => grid.AppendChild(new GridColumn()));
            table.AppendChild(grid);

            // Заголовок
            var headerRow = new TableRow();
            headers.ToList().ForEach(h =>
            {
                var cell = new TableCell(new Paragraph(new Run(new Text(h))));
                cell.AppendChild(new TableCellProperties(
                    new Shading { Fill = "D9E2F3" }));
                headerRow.Append(cell);
            });
            table.Append(headerRow);

            // Данные (используем LINQ)
            rows.Select(row =>
            {
                var tr = new TableRow();
                row.ToList().ForEach(cellText =>
                {
                    tr.Append(new TableCell(
                        new Paragraph(new Run(new Text(cellText ?? "")))));
                });
                return tr;
            }).ToList().ForEach(r => table.Append(r));

            _body.Append(table);
        }

        public void Save(string filePath)
        {
            _document.Save();
            _document.Dispose();
        }
    }
}
