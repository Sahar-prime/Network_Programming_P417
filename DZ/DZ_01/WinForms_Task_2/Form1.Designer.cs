namespace Task_2
{
    partial class Form1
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
            lblInfo = new Label();
            SuspendLayout();
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Font = new Font("Segoe UI", 11F);
            lblInfo.Location = new Point(35, 55);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(274, 40);
            lblInfo.TabIndex = 0;
            lblInfo.Text = "Целевое окно для Задания 2.\nОжидает команд через SendMessage...";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(340, 160);
            Controls.Add(lblInfo);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            Name = "Form1";
            Text = "TargetWindow2";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblInfo;
    }
}
