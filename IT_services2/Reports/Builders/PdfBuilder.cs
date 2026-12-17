using MigraDocCore.Rendering;
using MigraDocCore.DocumentObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MigraDocCore.DocumentObjectModel.Shapes.Charts;

namespace IT_services2.Reports.Builders
{
    public class PdfBuilder : IReportBuilder
    {
        private Document _document;
        private Section _section;

        public void Create(string filePath = null)
        {
            _document = new Document();

            // Настройка для кириллицы
            _document.Info.Title = "Отчет";
            _document.Info.Author = "IT_services2";

            var style = _document.Styles["Normal"];
            style.Font.Name = "Arial"; // Поддерживает кириллицу

            _section = _document.AddSection();
        }

        public void AddHeader(string text)
        {
            var paragraph = _section.AddParagraph(text);
            paragraph.Style = "Heading1";
            paragraph.Format.Font.Bold = true;
            paragraph.Format.Font.Size = 14;
        }

        public void AddText(string text)
        {
            _section.AddParagraph(text);
        }

        public void AddTable(string[] headers, List<string[]> rows)
        {
            var table = _section.AddTable();
            table.Borders.Width = 0.5;

            // Колонки
            headers.ToList().ForEach(h => table.AddColumn().Width = "3cm");

            // Заголовок
            var headerRow = table.AddRow();
            headerRow.HeadingFormat = true;
            headerRow.Shading.Color = Colors.LightBlue;
            for (int i = 0; i < headers.Length; i++)
            {
                headerRow.Cells[i].AddParagraph(headers[i]);
                headerRow.Cells[i].Format.Font.Bold = true;
            }

            // Данные
            rows.Select(r => r).ToList().ForEach(r =>
            {
                var row = table.AddRow();
                for (int i = 0; i < r.Length; i++)
                    row.Cells[i].AddParagraph(r[i] ?? "");
            });
        }

        public void AddPieChart(Dictionary<string, double> data, string title)
        {
            // MigraDoc не имеет встроенных диаграмм в базовой версии,
            // но можно использовать Chart из MigraDoc.DocumentObjectModel.Charts
            var chart = _section.AddChart(ChartType.Pie2D);
            chart.Width = "10cm";
            chart.Height = "8cm";

            var series = chart.SeriesCollection.AddSeries();
            series.Name = title;

            var xValues = chart.XValues.AddXSeries();
            var values = new List<double>();

            int i = 0;
            foreach (var item in data)
            {
                xValues.Add(item.Key);
                values.Add(item.Value);
                i++;
            }
            series.Add(values.ToArray());
        }

        public void Save(string filePath)
        {
            var renderer = new PdfDocumentRenderer
            {
                Document = _document
            };
            renderer.RenderDocument();
            renderer.PdfDocument.Save(filePath);
        }
    }
}
