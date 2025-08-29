namespace AspectTC
{
    partial class ConnectionSet
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblResult = new Label();
            btnstatus = new Button();
            btncon = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            Password = new TextBox();
            Login = new TextBox();
            NameBD = new TextBox();
            NameSer = new TextBox();
            SuspendLayout();
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(12, 295);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(141, 20);
            lblResult.TabIndex = 21;
            lblResult.Text = "Проверки не было";
            // 
            // btnstatus
            // 
            btnstatus.Location = new Point(8, 263);
            btnstatus.Name = "btnstatus";
            btnstatus.Size = new Size(279, 29);
            btnstatus.TabIndex = 20;
            btnstatus.Text = "Проверить";
            btnstatus.UseVisualStyleBackColor = true;
            btnstatus.Click += btnstatus_Click;
            // 
            // btncon
            // 
            btncon.Location = new Point(8, 228);
            btncon.Name = "btncon";
            btncon.Size = new Size(279, 29);
            btncon.TabIndex = 19;
            btncon.Text = "Подключиться";
            btncon.UseVisualStyleBackColor = true;
            btncon.Click += btncon_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 172);
            label4.Name = "label4";
            label4.Size = new Size(62, 20);
            label4.TabIndex = 18;
            label4.Text = "Пароль";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 119);
            label3.Name = "label3";
            label3.Size = new Size(52, 20);
            label3.TabIndex = 17;
            label3.Text = "Логин";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 66);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 16;
            label2.Text = "Имя БД";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 9);
            label1.Name = "label1";
            label1.Size = new Size(100, 20);
            label1.TabIndex = 15;
            label1.Text = "Имя сервера";
            // 
            // Password
            // 
            Password.Location = new Point(12, 195);
            Password.Name = "Password";
            Password.PasswordChar = '*';
            Password.Size = new Size(275, 27);
            Password.TabIndex = 14;
            // 
            // Login
            // 
            Login.Location = new Point(12, 142);
            Login.Name = "Login";
            Login.Size = new Size(275, 27);
            Login.TabIndex = 13;
            // 
            // NameBD
            // 
            NameBD.Location = new Point(12, 89);
            NameBD.Name = "NameBD";
            NameBD.Size = new Size(275, 27);
            NameBD.TabIndex = 12;
            // 
            // NameSer
            // 
            NameSer.Location = new Point(12, 36);
            NameSer.Name = "NameSer";
            NameSer.Size = new Size(275, 27);
            NameSer.TabIndex = 11;
            // 
            // ConnectionSet
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(311, 334);
            Controls.Add(lblResult);
            Controls.Add(btnstatus);
            Controls.Add(btncon);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Password);
            Controls.Add(Login);
            Controls.Add(NameBD);
            Controls.Add(NameSer);
            MaximizeBox = false;
            MaximumSize = new Size(329, 381);
            MdiChildrenMinimizedAnchorBottom = false;
            MinimizeBox = false;
            MinimumSize = new Size(329, 381);
            Name = "ConnectionSet";
            Text = "настройки подключения";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblResult;
        private Button btnstatus;
        private Button btncon;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox Password;
        private TextBox Login;
        private TextBox NameBD;
        private TextBox NameSer;
    }
}
