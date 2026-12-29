namespace WinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageTask6;
        private System.Windows.Forms.Button btnStartTask6;
        private System.Windows.Forms.ListBox listBoxTask6;
        private System.Windows.Forms.TabPage tabPageTask7;
        private System.Windows.Forms.Button btnRunTask7;
        private System.Windows.Forms.TextBox txtResultTask7;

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
            tabControl1 = new TabControl();
            tabPageTask6 = new TabPage();
            listBoxTask6 = new ListBox();
            btnStartTask6 = new Button();
            tabPageTask7 = new TabPage();
            txtResultTask7 = new TextBox();
            btnRunTask7 = new Button();
            tabControl1.SuspendLayout();
            tabPageTask6.SuspendLayout();
            tabPageTask7.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPageTask6);
            tabControl1.Controls.Add(tabPageTask7);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Font = new Font("Segoe UI", 9.75F);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(484, 411);
            tabControl1.TabIndex = 0;
            // 
            // tabPageTask6
            // 
            tabPageTask6.Controls.Add(listBoxTask6);
            tabPageTask6.Controls.Add(btnStartTask6);
            tabPageTask6.Location = new Point(4, 26);
            tabPageTask6.Name = "tabPageTask6";
            tabPageTask6.Padding = new Padding(3);
            tabPageTask6.Size = new Size(476, 381);
            tabPageTask6.TabIndex = 0;
            tabPageTask6.Text = "Задание 6 (Числа)";
            tabPageTask6.UseVisualStyleBackColor = true;
            // 
            // listBoxTask6
            // 
            listBoxTask6.Font = new Font("Consolas", 10F);
            listBoxTask6.FormattingEnabled = true;
            listBoxTask6.Location = new Point(12, 58);
            listBoxTask6.Name = "listBoxTask6";
            listBoxTask6.Size = new Size(452, 304);
            listBoxTask6.TabIndex = 1;
            // 
            // btnStartTask6
            // 
            btnStartTask6.Location = new Point(12, 12);
            btnStartTask6.Name = "btnStartTask6";
            btnStartTask6.Size = new Size(452, 40);
            btnStartTask6.TabIndex = 0;
            btnStartTask6.Text = "Запустить потоки (0..20 и 10..0)";
            btnStartTask6.UseVisualStyleBackColor = true;
            btnStartTask6.Click += btnStartTask6_Click;
            // 
            // tabPageTask7
            // 
            tabPageTask7.Controls.Add(txtResultTask7);
            tabPageTask7.Controls.Add(btnRunTask7);
            tabPageTask7.Location = new Point(4, 26);
            tabPageTask7.Name = "tabPageTask7";
            tabPageTask7.Padding = new Padding(3);
            tabPageTask7.Size = new Size(476, 381);
            tabPageTask7.TabIndex = 1;
            tabPageTask7.Text = "Задание 7 (Массив)";
            tabPageTask7.UseVisualStyleBackColor = true;
            // 
            // txtResultTask7
            // 
            txtResultTask7.Font = new Font("Consolas", 10.5F);
            txtResultTask7.Location = new Point(12, 58);
            txtResultTask7.Multiline = true;
            txtResultTask7.Name = "txtResultTask7";
            txtResultTask7.ReadOnly = true;
            txtResultTask7.ScrollBars = ScrollBars.Vertical;
            txtResultTask7.Size = new Size(452, 308);
            txtResultTask7.TabIndex = 1;
            // 
            // btnRunTask7
            // 
            btnRunTask7.Location = new Point(12, 12);
            btnRunTask7.Name = "btnRunTask7";
            btnRunTask7.Size = new Size(452, 40);
            btnRunTask7.TabIndex = 0;
            btnRunTask7.Text = "Обработать массив и найти максимум";
            btnRunTask7.UseVisualStyleBackColor = true;
            btnRunTask7.Click += btnRunTask7_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 411);
            Controls.Add(tabControl1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Практическое задание (Задания 6 и 7)";
            tabControl1.ResumeLayout(false);
            tabPageTask6.ResumeLayout(false);
            tabPageTask7.ResumeLayout(false);
            tabPageTask7.PerformLayout();
            ResumeLayout(false);
        }
    }
}
