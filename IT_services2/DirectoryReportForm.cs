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

namespace IT_services2
{
    public partial class DirectoryReportForm : Form
    {
        private readonly DirectoryReport _report;

        public DirectoryReportForm(DirectoryReport report)
        {
            InitializeComponent();
            _report = report;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Word документы|*.docx";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    _report.Generate(sfd.FileName,
                        chkOrg.Checked, chkEmp.Checked, chkSys.Checked);
                    MessageBox.Show("Отчет сформирован!");
                }
            }
        }
    }
}
