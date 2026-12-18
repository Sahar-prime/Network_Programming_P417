namespace Thread_2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.Label lblThreads;
        private System.Windows.Forms.TextBox txtStart;
        private System.Windows.Forms.TextBox txtEnd;
        private System.Windows.Forms.TextBox txtThreads;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.ListBox listBoxOutput;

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
            lblStart = new Label();
            lblEnd = new Label();
            lblThreads = new Label();
            txtStart = new TextBox();
            txtEnd = new TextBox();
            txtThreads = new TextBox();
            btnStart = new Button();
            listBoxOutput = new ListBox();
            SuspendLayout();
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.Location = new Point(20, 20);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(52, 15);
            lblStart.TabIndex = 0;
            lblStart.Text = "Начало:";
            // 
            // lblEnd
            // 
            lblEnd.AutoSize = true;
            lblEnd.Location = new Point(20, 55);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(44, 15);
            lblEnd.TabIndex = 2;
            lblEnd.Text = "Конец:";
            // 
            // lblThreads
            // 
            lblThreads.AutoSize = true;
            lblThreads.Location = new Point(20, 90);
            lblThreads.Name = "lblThreads";
            lblThreads.Size = new Size(97, 15);
            lblThreads.TabIndex = 4;
            lblThreads.Text = "Кол-во потоков:";
            // 
            // txtStart
            // 
            txtStart.Location = new Point(130, 17);
            txtStart.Name = "txtStart";
            txtStart.Size = new Size(120, 23);
            txtStart.TabIndex = 1;
            txtStart.Text = "0";
            // 
            // txtEnd
            // 
            txtEnd.Location = new Point(130, 52);
            txtEnd.Name = "txtEnd";
            txtEnd.Size = new Size(120, 23);
            txtEnd.TabIndex = 3;
            txtEnd.Text = "50";
            // 
            // txtThreads
            // 
            txtThreads.Location = new Point(130, 87);
            txtThreads.Name = "txtThreads";
            txtThreads.Size = new Size(120, 23);
            txtThreads.TabIndex = 5;
            txtThreads.Text = "3";
            // 
            // btnStart
            // 
            btnStart.Location = new Point(20, 132);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(230, 32);
            btnStart.TabIndex = 6;
            btnStart.Text = "Запустить потоки";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // listBoxOutput
            // 
            listBoxOutput.FormattingEnabled = true;
            listBoxOutput.Location = new Point(20, 170);
            listBoxOutput.Name = "listBoxOutput";
            listBoxOutput.Size = new Size(230, 214);
            listBoxOutput.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(272, 405);
            Controls.Add(listBoxOutput);
            Controls.Add(btnStart);
            Controls.Add(txtThreads);
            Controls.Add(lblThreads);
            Controls.Add(txtEnd);
            Controls.Add(lblEnd);
            Controls.Add(txtStart);
            Controls.Add(lblStart);
            Name = "Form1";
            Text = "Задание 6";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
