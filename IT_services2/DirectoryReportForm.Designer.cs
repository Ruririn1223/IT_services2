namespace IT_services2
{
    partial class DirectoryReportForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.chkOrg = new System.Windows.Forms.CheckBox();
            this.chkEmp = new System.Windows.Forms.CheckBox();
            this.chkSys = new System.Windows.Forms.CheckBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // chkOrg
            this.chkOrg.AutoSize = true;
            this.chkOrg.Location = new System.Drawing.Point(12, 12);
            this.chkOrg.Name = "chkOrg";
            this.chkOrg.Size = new System.Drawing.Size(95, 24);
            this.chkOrg.TabIndex = 0;
            this.chkOrg.Text = "Организации";
            this.chkOrg.UseVisualStyleBackColor = true;

            // chkEmp
            this.chkEmp.AutoSize = true;
            this.chkEmp.Location = new System.Drawing.Point(12, 42);
            this.chkEmp.Name = "chkEmp";
            this.chkEmp.TabIndex = 1;
            this.chkEmp.Text = "Сотрудники";
            this.chkEmp.UseVisualStyleBackColor = true;

            // chkSys
            this.chkSys.AutoSize = true;
            this.chkSys.Location = new System.Drawing.Point(12, 72);
            this.chkSys.Name = "chkSys";
            this.chkSys.TabIndex = 2;
            this.chkSys.Text = "ИТ-системы";
            this.chkSys.UseVisualStyleBackColor = true;

            // btnGenerate
            this.btnGenerate.Location = new System.Drawing.Point(12, 110);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(200, 30);
            this.btnGenerate.TabIndex = 3;
            this.btnGenerate.Text = "Сформировать отчет";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);

            // DirectoryReportForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8f, 20f);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(350, 160);
            this.Controls.Add(this.chkOrg);
            this.Controls.Add(this.chkEmp);
            this.Controls.Add(this.chkSys);
            this.Controls.Add(this.btnGenerate);
            this.Name = "DirectoryReportForm";
            this.Text = "Отчет по справочникам";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.CheckBox chkOrg;
        private System.Windows.Forms.CheckBox chkEmp;
        private System.Windows.Forms.CheckBox chkSys;
        private System.Windows.Forms.Button btnGenerate;
    }
}