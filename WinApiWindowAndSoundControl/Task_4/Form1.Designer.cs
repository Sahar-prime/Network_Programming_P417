namespace Task_4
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
            txtSample = new TextBox();
            btnSample = new Button();
            SuspendLayout();
            // 
            // txtSample
            // 
            txtSample.Location = new Point(30, 35);
            txtSample.Name = "txtSample";
            txtSample.Size = new Size(260, 23);
            txtSample.TabIndex = 0;
            txtSample.Text = "Обычный текст";
            // 
            // btnSample
            // 
            btnSample.Location = new Point(30, 82);
            btnSample.Name = "btnSample";
            btnSample.Size = new Size(260, 35);
            btnSample.TabIndex = 1;
            btnSample.Text = "Активная кнопка";
            btnSample.UseVisualStyleBackColor = true;
            btnSample.Click += btnSample_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 165);
            Controls.Add(btnSample);
            Controls.Add(txtSample);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            Name = "Form1";
            Text = "TargetWindow4";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TextBox txtSample;
        private System.Windows.Forms.Button btnSample;
    }
}
