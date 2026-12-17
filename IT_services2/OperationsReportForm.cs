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
    public partial class OperationsReportForm : Form
    {
        private readonly OperationsReport _report;

        public OperationsReportForm(OperationsReport report)
        {
            InitializeComponent();
            _report = report;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            // Валидация диапазона дат
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("Дата начала не может быть позже даты окончания.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel документы (*.xlsx)|*.xlsx";
                sfd.FileName = $"Operations_{dtpFrom.Value:yyyyMMdd}_{dtpTo.Value:yyyyMMdd}.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Log.Information("Запрос отчета по операциям: с {From:d} по {To:d}",
                            dtpFrom.Value.Date, dtpTo.Value.Date);

                        _report.Generate(sfd.FileName, dtpFrom.Value.Date, dtpTo.Value.Date);
                        MessageBox.Show("Отчет сформирован!", "Готово",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Сбой формирования отчета по операциям");
                        MessageBox.Show("Ошибка формирования отчета: " + ex.Message,
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }

}
