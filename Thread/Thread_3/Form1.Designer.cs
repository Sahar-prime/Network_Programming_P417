namespace Thread_3 // Замените на пространство имен вашего проекта
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label lblMin;
        private System.Windows.Forms.Label lblMax;
        private System.Windows.Forms.Label lblAvg;
        private System.Windows.Forms.Label lblStatus;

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
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lblMin = new System.Windows.Forms.Label();
            this.lblMax = new System.Windows.Forms.Label();
            this.lblAvg = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(25, 20);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(240, 38);
            this.btnCalculate.TabIndex = 0;
            this.btnCalculate.Text = "Сгенерировать и вычислить";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // lblMin
            // 
            this.lblMin.AutoSize = true;
            this.lblMin.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMin.Location = new System.Drawing.Point(25, 75);
            this.lblMin.Name = "lblMin";
            this.lblMin.Size = new System.Drawing.Size(79, 19);
            this.lblMin.TabIndex = 1;
            this.lblMin.Text = "Минимум: -";
            // 
            // lblMax
            // 
            this.lblMax.AutoSize = true;
            this.lblMax.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMax.Location = new System.Drawing.Point(25, 105);
            this.lblMax.Name = "lblMax";
            this.lblMax.Size = new System.Drawing.Size(81, 19);
            this.lblMax.TabIndex = 2;
            this.lblMax.Text = "Максимум: -";
            // 
            // lblAvg
            // 
            this.lblAvg.AutoSize = true;
            this.lblAvg.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAvg.Location = new System.Drawing.Point(25, 135);
            this.lblAvg.Name = "lblAvg";
            this.lblAvg.Size = new System.Drawing.Size(71, 19);
            this.lblAvg.TabIndex = 3;
            this.lblAvg.Text = "Среднее: -";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblStatus.Location = new System.Drawing.Point(25, 175);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(113, 15);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Ожидание запуска";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(294, 215);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblAvg);
            this.Controls.Add(this.lblMax);
            this.Controls.Add(this.lblMin);
            this.Controls.Add(this.btnCalculate);
            this.Name = "Form1";
            this.Text = "Задание 7";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
