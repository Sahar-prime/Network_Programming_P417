using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace DZ_03_01
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpPrimes;
        private System.Windows.Forms.Label lblPrimeMin;
        private System.Windows.Forms.Label lblPrimeMax;
        private System.Windows.Forms.TextBox txtPrimeMin;
        private System.Windows.Forms.TextBox txtPrimeMax;
        private System.Windows.Forms.ListBox lstPrimes;
        private System.Windows.Forms.Button btnPrimeStart;
        private System.Windows.Forms.Button btnPrimePause;
        private System.Windows.Forms.Button btnPrimeResume;
        private System.Windows.Forms.Button btnPrimeStop;
        private System.Windows.Forms.GroupBox grpFib;
        private System.Windows.Forms.Label lblFibMin;
        private System.Windows.Forms.Label lblFibMax;
        private System.Windows.Forms.TextBox txtFibMin;
        private System.Windows.Forms.TextBox txtFibMax;
        private System.Windows.Forms.ListBox lstFib;
        private System.Windows.Forms.Button btnFibStart;
        private System.Windows.Forms.Button btnFibPause;
        private System.Windows.Forms.Button btnFibResume;
        private System.Windows.Forms.Button btnFibStop;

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
            grpPrimes = new GroupBox();
            lblPrimeMin = new Label();
            txtPrimeMin = new TextBox();
            lblPrimeMax = new Label();
            txtPrimeMax = new TextBox();
            lstPrimes = new ListBox();
            btnPrimeStart = new Button();
            btnPrimePause = new Button();
            btnPrimeResume = new Button();
            btnPrimeStop = new Button();
            grpFib = new GroupBox();
            lblFibMin = new Label();
            txtFibMin = new TextBox();
            lblFibMax = new Label();
            txtFibMax = new TextBox();
            lstFib = new ListBox();
            btnFibStart = new Button();
            btnFibPause = new Button();
            btnFibResume = new Button();
            btnFibStop = new Button();
            grpPrimes.SuspendLayout();
            grpFib.SuspendLayout();
            SuspendLayout();
            // 
            // grpPrimes
            // 
            grpPrimes.Controls.Add(lblPrimeMin);
            grpPrimes.Controls.Add(txtPrimeMin);
            grpPrimes.Controls.Add(lblPrimeMax);
            grpPrimes.Controls.Add(txtPrimeMax);
            grpPrimes.Controls.Add(lstPrimes);
            grpPrimes.Controls.Add(btnPrimeStart);
            grpPrimes.Controls.Add(btnPrimePause);
            grpPrimes.Controls.Add(btnPrimeResume);
            grpPrimes.Controls.Add(btnPrimeStop);
            grpPrimes.Location = new Point(12, 12);
            grpPrimes.Name = "grpPrimes";
            grpPrimes.Size = new Size(340, 410);
            grpPrimes.TabIndex = 0;
            grpPrimes.TabStop = false;
            grpPrimes.Text = "Простые числа";
            // 
            // lblPrimeMin
            // 
            lblPrimeMin.AutoSize = true;
            lblPrimeMin.Location = new Point(15, 28);
            lblPrimeMin.Name = "lblPrimeMin";
            lblPrimeMin.Size = new Size(24, 15);
            lblPrimeMin.TabIndex = 0;
            lblPrimeMin.Text = "От:";
            // 
            // txtPrimeMin
            // 
            txtPrimeMin.Location = new Point(45, 25);
            txtPrimeMin.Name = "txtPrimeMin";
            txtPrimeMin.Size = new Size(100, 23);
            txtPrimeMin.TabIndex = 0;
            // 
            // lblPrimeMax
            // 
            lblPrimeMax.AutoSize = true;
            lblPrimeMax.Location = new Point(175, 28);
            lblPrimeMax.Name = "lblPrimeMax";
            lblPrimeMax.Size = new Size(25, 15);
            lblPrimeMax.TabIndex = 1;
            lblPrimeMax.Text = "До:";
            // 
            // txtPrimeMax
            // 
            txtPrimeMax.Location = new Point(207, 25);
            txtPrimeMax.Name = "txtPrimeMax";
            txtPrimeMax.Size = new Size(115, 23);
            txtPrimeMax.TabIndex = 1;
            // 
            // lstPrimes
            // 
            lstPrimes.FormattingEnabled = true;
            lstPrimes.Location = new Point(15, 60);
            lstPrimes.Name = "lstPrimes";
            lstPrimes.Size = new Size(307, 244);
            lstPrimes.TabIndex = 2;
            // 
            // btnPrimeStart
            // 
            btnPrimeStart.Location = new Point(15, 318);
            btnPrimeStart.Name = "btnPrimeStart";
            btnPrimeStart.Size = new Size(148, 32);
            btnPrimeStart.TabIndex = 3;
            btnPrimeStart.Text = "Старт / Рестарт";
            btnPrimeStart.UseVisualStyleBackColor = true;
            btnPrimeStart.Click += btnPrimeStart_Click;
            // 
            // btnPrimePause
            // 
            btnPrimePause.Location = new Point(15, 360);
            btnPrimePause.Name = "btnPrimePause";
            btnPrimePause.Size = new Size(148, 32);
            btnPrimePause.TabIndex = 5;
            btnPrimePause.Text = "Пауза";
            btnPrimePause.UseVisualStyleBackColor = true;
            btnPrimePause.Click += btnPrimePause_Click;
            // 
            // btnPrimeResume
            // 
            btnPrimeResume.Location = new Point(174, 360);
            btnPrimeResume.Name = "btnPrimeResume";
            btnPrimeResume.Size = new Size(148, 32);
            btnPrimeResume.TabIndex = 6;
            btnPrimeResume.Text = "Продолжить";
            btnPrimeResume.UseVisualStyleBackColor = true;
            btnPrimeResume.Click += btnPrimeResume_Click;
            // 
            // btnPrimeStop
            // 
            btnPrimeStop.Location = new Point(174, 318);
            btnPrimeStop.Name = "btnPrimeStop";
            btnPrimeStop.Size = new Size(148, 32);
            btnPrimeStop.TabIndex = 4;
            btnPrimeStop.Text = "Стоп";
            btnPrimeStop.UseVisualStyleBackColor = true;
            btnPrimeStop.Click += btnPrimeStop_Click;
            // 
            // grpFib
            // 
            grpFib.Controls.Add(lblFibMin);
            grpFib.Controls.Add(txtFibMin);
            grpFib.Controls.Add(lblFibMax);
            grpFib.Controls.Add(txtFibMax);
            grpFib.Controls.Add(lstFib);
            grpFib.Controls.Add(btnFibStart);
            grpFib.Controls.Add(btnFibPause);
            grpFib.Controls.Add(btnFibResume);
            grpFib.Controls.Add(btnFibStop);
            grpFib.Location = new Point(368, 12);
            grpFib.Name = "grpFib";
            grpFib.Size = new Size(340, 410);
            grpFib.TabIndex = 1;
            grpFib.TabStop = false;
            grpFib.Text = "Числа Фибоначчи";
            // 
            // lblFibMin
            // 
            lblFibMin.AutoSize = true;
            lblFibMin.Location = new Point(15, 28);
            lblFibMin.Name = "lblFibMin";
            lblFibMin.Size = new Size(24, 15);
            lblFibMin.TabIndex = 0;
            lblFibMin.Text = "От:";
            // 
            // txtFibMin
            // 
            txtFibMin.Location = new Point(48, 25);
            txtFibMin.Name = "txtFibMin";
            txtFibMin.Size = new Size(100, 23);
            txtFibMin.TabIndex = 0;
            // 
            // lblFibMax
            // 
            lblFibMax.AutoSize = true;
            lblFibMax.Location = new Point(175, 28);
            lblFibMax.Name = "lblFibMax";
            lblFibMax.Size = new Size(25, 15);
            lblFibMax.TabIndex = 1;
            lblFibMax.Text = "До:";
            // 
            // txtFibMax
            // 
            txtFibMax.Location = new Point(207, 25);
            txtFibMax.Name = "txtFibMax";
            txtFibMax.Size = new Size(115, 23);
            txtFibMax.TabIndex = 1;
            // 
            // lstFib
            // 
            lstFib.FormattingEnabled = true;
            lstFib.Location = new Point(15, 60);
            lstFib.Name = "lstFib";
            lstFib.Size = new Size(307, 244);
            lstFib.TabIndex = 2;
            // 
            // btnFibStart
            // 
            btnFibStart.Location = new Point(15, 318);
            btnFibStart.Name = "btnFibStart";
            btnFibStart.Size = new Size(148, 32);
            btnFibStart.TabIndex = 3;
            btnFibStart.Text = "Старт / Рестарт";
            btnFibStart.UseVisualStyleBackColor = true;
            btnFibStart.Click += btnFibStart_Click;
            // 
            // btnFibPause
            // 
            btnFibPause.Location = new Point(15, 360);
            btnFibPause.Name = "btnFibPause";
            btnFibPause.Size = new Size(148, 32);
            btnFibPause.TabIndex = 5;
            btnFibPause.Text = "Пауза";
            btnFibPause.UseVisualStyleBackColor = true;
            btnFibPause.Click += btnFibPause_Click;
            // 
            // btnFibResume
            // 
            btnFibResume.Location = new Point(174, 360);
            btnFibResume.Name = "btnFibResume";
            btnFibResume.Size = new Size(148, 32);
            btnFibResume.TabIndex = 6;
            btnFibResume.Text = "Продолжить";
            btnFibResume.UseVisualStyleBackColor = true;
            btnFibResume.Click += btnFibResume_Click;
            // 
            // btnFibStop
            // 
            btnFibStop.Location = new Point(174, 318);
            btnFibStop.Name = "btnFibStop";
            btnFibStop.Size = new Size(148, 32);
            btnFibStop.TabIndex = 4;
            btnFibStop.Text = "Стоп";
            btnFibStop.UseVisualStyleBackColor = true;
            btnFibStop.Click += btnFibStop_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(720, 434);
            Controls.Add(grpFib);
            Controls.Add(grpPrimes);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Многопоточность — Генерация чисел";
            grpPrimes.ResumeLayout(false);
            grpPrimes.PerformLayout();
            grpFib.ResumeLayout(false);
            grpFib.PerformLayout();
            ResumeLayout(false);
        }
    }
}