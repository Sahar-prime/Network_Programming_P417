namespace TargetControlsApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox textBoxSample;
        private Button buttonSample;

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
            textBoxSample = new TextBox();
            buttonSample = new Button();
            SuspendLayout();
            // 
            // textBoxSample
            // 
            textBoxSample.Location = new Point(50, 44);
            textBoxSample.Name = "textBoxSample";
            textBoxSample.Size = new Size(250, 23);
            textBoxSample.TabIndex = 0;
            textBoxSample.Text = "Обычный текст";
            // 
            // buttonSample
            // 
            buttonSample.Location = new Point(50, 90);
            buttonSample.Name = "buttonSample";
            buttonSample.Size = new Size(250, 40);
            buttonSample.TabIndex = 1;
            buttonSample.Text = "Нажми меня";
            buttonSample.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(360, 180);
            Controls.Add(buttonSample);
            Controls.Add(textBoxSample);
            Name = "Form1";
            Text = "TargetControlsWindow";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
