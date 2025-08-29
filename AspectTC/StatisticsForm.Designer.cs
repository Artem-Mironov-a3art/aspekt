namespace AspectTC
{
    partial class StatisticsForm
    {
        private System.ComponentModel.IContainer components = null;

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
            cmbStatus = new ComboBox();
            dtpStartDate = new DateTimePicker();
            dtpEndDate = new DateTimePicker();
            rbHired = new RadioButton();
            rbFired = new RadioButton();
            btnShowStatistics = new Button();
            dgvStatistics = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvStatistics).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(120, 25);
            cmbStatus.Margin = new Padding(3, 4, 3, 4);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(200, 28);
            cmbStatus.TabIndex = 0;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(120, 75);
            dtpStartDate.Margin = new Padding(3, 4, 3, 4);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(200, 27);
            dtpStartDate.TabIndex = 1;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Location = new Point(120, 125);
            dtpEndDate.Margin = new Padding(3, 4, 3, 4);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(200, 27);
            dtpEndDate.TabIndex = 2;
            // 
            // rbHired
            // 
            rbHired.AutoSize = true;
            rbHired.Checked = true;
            rbHired.Location = new Point(20, 31);
            rbHired.Margin = new Padding(3, 4, 3, 4);
            rbHired.Name = "rbHired";
            rbHired.Size = new Size(101, 24);
            rbHired.TabIndex = 3;
            rbHired.TabStop = true;
            rbHired.Text = "Принятые";
            rbHired.UseVisualStyleBackColor = true;
            // 
            // rbFired
            // 
            rbFired.AutoSize = true;
            rbFired.Location = new Point(150, 31);
            rbFired.Margin = new Padding(3, 4, 3, 4);
            rbFired.Name = "rbFired";
            rbFired.Size = new Size(109, 24);
            rbFired.TabIndex = 4;
            rbFired.Text = "Уволенные";
            rbFired.UseVisualStyleBackColor = true;
            // 
            // btnShowStatistics
            // 
            btnShowStatistics.Location = new Point(120, 242);
            btnShowStatistics.Margin = new Padding(3, 4, 3, 4);
            btnShowStatistics.Name = "btnShowStatistics";
            btnShowStatistics.Size = new Size(200, 38);
            btnShowStatistics.TabIndex = 5;
            btnShowStatistics.Text = "Показать статистику";
            btnShowStatistics.UseVisualStyleBackColor = true;
            btnShowStatistics.Click += btnShowStatistics_Click;
            // 
            // dgvStatistics
            // 
            dgvStatistics.AllowUserToAddRows = false;
            dgvStatistics.AllowUserToDeleteRows = false;
            dgvStatistics.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStatistics.Location = new Point(20, 288);
            dgvStatistics.Margin = new Padding(3, 4, 3, 4);
            dgvStatistics.Name = "dgvStatistics";
            dgvStatistics.ReadOnly = true;
            dgvStatistics.RowHeadersWidth = 51;
            dgvStatistics.RowTemplate.Height = 24;
            dgvStatistics.Size = new Size(560, 375);
            dgvStatistics.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 29);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 7;
            label1.Text = "Статус:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 79);
            label2.Name = "label2";
            label2.Size = new Size(97, 20);
            label2.TabIndex = 8;
            label2.Text = "Дата начала:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 129);
            label3.Name = "label3";
            label3.Size = new Size(90, 20);
            label3.TabIndex = 9;
            label3.Text = "Дата конца:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbFired);
            groupBox1.Controls.Add(rbHired);
            groupBox1.Location = new Point(120, 162);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(280, 75);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Тип статистики:";
            // 
            // StatisticsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 688);
            Controls.Add(groupBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvStatistics);
            Controls.Add(btnShowStatistics);
            Controls.Add(dtpEndDate);
            Controls.Add(dtpStartDate);
            Controls.Add(cmbStatus);
            Margin = new Padding(3, 4, 3, 4);
            Name = "StatisticsForm";
            Text = "Статистика сотрудников";
            Load += StatisticsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStatistics).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.RadioButton rbHired;
        private System.Windows.Forms.RadioButton rbFired;
        private System.Windows.Forms.Button btnShowStatistics;
        private System.Windows.Forms.DataGridView dgvStatistics;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}