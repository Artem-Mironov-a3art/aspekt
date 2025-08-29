namespace AspectTC
{
    partial class EmployeesForm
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
            dgvEmployees = new DataGridView();
            cmbStatusFilter = new ComboBox();
            cmbDepartmentFilter = new ComboBox();
            cmbPostFilter = new ComboBox();
            txtLastNameFilter = new TextBox();
            btnApplyFilter = new Button();
            btnClearFilter = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            cmbSortField = new ComboBox();
            cmbSortDirection = new ComboBox();
            label6 = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvEmployees
            // 
            dgvEmployees.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployees.Location = new Point(16, 185);
            dgvEmployees.Margin = new Padding(4, 5, 4, 5);
            dgvEmployees.Name = "dgvEmployees";
            dgvEmployees.RowHeadersWidth = 51;
            dgvEmployees.Size = new Size(1280, 615);
            dgvEmployees.TabIndex = 0;
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.FormattingEnabled = true;
            cmbStatusFilter.Location = new Point(93, 15);
            cmbStatusFilter.Margin = new Padding(4, 5, 4, 5);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(199, 28);
            cmbStatusFilter.TabIndex = 1;
            // 
            // cmbDepartmentFilter
            // 
            cmbDepartmentFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartmentFilter.FormattingEnabled = true;
            cmbDepartmentFilter.Location = new Point(93, 62);
            cmbDepartmentFilter.Margin = new Padding(4, 5, 4, 5);
            cmbDepartmentFilter.Name = "cmbDepartmentFilter";
            cmbDepartmentFilter.Size = new Size(199, 28);
            cmbDepartmentFilter.TabIndex = 2;
            // 
            // cmbPostFilter
            // 
            cmbPostFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPostFilter.FormattingEnabled = true;
            cmbPostFilter.Location = new Point(93, 108);
            cmbPostFilter.Margin = new Padding(4, 5, 4, 5);
            cmbPostFilter.Name = "cmbPostFilter";
            cmbPostFilter.Size = new Size(199, 28);
            cmbPostFilter.TabIndex = 3;
            // 
            // txtLastNameFilter
            // 
            txtLastNameFilter.Location = new Point(441, 62);
            txtLastNameFilter.Margin = new Padding(4, 5, 4, 5);
            txtLastNameFilter.Name = "txtLastNameFilter";
            txtLastNameFilter.Size = new Size(199, 27);
            txtLastNameFilter.TabIndex = 4;
            // 
            // btnApplyFilter
            // 
            btnApplyFilter.Location = new Point(667, 15);
            btnApplyFilter.Margin = new Padding(4, 5, 4, 5);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new Size(133, 46);
            btnApplyFilter.TabIndex = 5;
            btnApplyFilter.Text = "Применить";
            btnApplyFilter.UseVisualStyleBackColor = true;
            btnApplyFilter.Click += btnApplyFilter_Click;
            // 
            // btnClearFilter
            // 
            btnClearFilter.Location = new Point(667, 77);
            btnClearFilter.Margin = new Padding(4, 5, 4, 5);
            btnClearFilter.Name = "btnClearFilter";
            btnClearFilter.Size = new Size(133, 46);
            btnClearFilter.TabIndex = 6;
            btnClearFilter.Text = "Сбросить";
            btnClearFilter.UseVisualStyleBackColor = true;
            btnClearFilter.Click += btnClearFilter_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 20);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 7;
            label1.Text = "Статус";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 66);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 8;
            label2.Text = "Отдел";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 112);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(86, 20);
            label3.TabIndex = 9;
            label3.Text = "Должность";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(320, 66);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(73, 20);
            label4.TabIndex = 10;
            label4.Text = "Фамилия";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(320, 20);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(92, 20);
            label5.TabIndex = 13;
            label5.Text = "Сортировка";
            // 
            // cmbSortField
            // 
            cmbSortField.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSortField.FormattingEnabled = true;
            cmbSortField.Location = new Point(441, 15);
            cmbSortField.Margin = new Padding(4, 5, 4, 5);
            cmbSortField.Name = "cmbSortField";
            cmbSortField.Size = new Size(199, 28);
            cmbSortField.TabIndex = 11;
            cmbSortField.SelectedIndexChanged += cmbSortField_SelectedIndexChanged;
            // 
            // cmbSortDirection
            // 
            cmbSortDirection.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSortDirection.FormattingEnabled = true;
            cmbSortDirection.Location = new Point(441, 109);
            cmbSortDirection.Margin = new Padding(4, 5, 4, 5);
            cmbSortDirection.Name = "cmbSortDirection";
            cmbSortDirection.Size = new Size(199, 28);
            cmbSortDirection.TabIndex = 12;
            cmbSortDirection.SelectedIndexChanged += cmbSortDirection_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(320, 112);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(104, 20);
            label6.TabIndex = 14;
            label6.Text = "Направление";
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(cmbStatusFilter);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(cmbDepartmentFilter);
            panel1.Controls.Add(cmbSortDirection);
            panel1.Controls.Add(cmbPostFilter);
            panel1.Controls.Add(cmbSortField);
            panel1.Controls.Add(txtLastNameFilter);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(btnApplyFilter);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnClearFilter);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(16, 18);
            panel1.Margin = new Padding(4, 5, 4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(1280, 154);
            panel1.TabIndex = 15;
            // 
            // EmployeesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1312, 817);
            Controls.Add(panel1);
            Controls.Add(dgvEmployees);
            Margin = new Padding(4, 5, 4, 5);
            Name = "EmployeesForm";
            Text = "Список сотрудников";
            Load += EmployeesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dgvEmployees;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.ComboBox cmbDepartmentFilter;
        private System.Windows.Forms.ComboBox cmbPostFilter;
        private System.Windows.Forms.TextBox txtLastNameFilter;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.Button btnClearFilter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbSortField;
        private System.Windows.Forms.ComboBox cmbSortDirection;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel1;
    }
}