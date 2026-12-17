using IT_services2.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Serilog;

namespace IT_services2
{
    public partial class ChartReportForm : Form
    {
        private readonly ChartReport _report;

        public ChartReportForm(ChartReport report)
        {
            InitializeComponent();
            _report = report;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF документы (*.pdf)|*.pdf";
                sfd.FileName = $"Chart_{dtpDate.Value:yyyyMMdd}.pdf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Log.Information("Запрос отчета-диаграммы на {Date:d}", dtpDate.Value.Date);

                        _report.Generate(sfd.FileName, dtpDate.Value.Date);
                        MessageBox.Show("Отчет с диаграммой сформирован!", "Готово",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Сбой формирования отчета-диаграммы");
                        MessageBox.Show("Ошибка формирования отчета: " + ex.Message,
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
