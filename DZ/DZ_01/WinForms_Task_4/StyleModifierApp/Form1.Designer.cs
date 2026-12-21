namespace StyleModifierApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnApplyStyles;
        private CheckBox chkUppercaseStyle;
        private CheckBox chkDisableButton;
        private Label lblStatus;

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
            btnApplyStyles = new Button();
            chkUppercaseStyle = new CheckBox();
            chkDisableButton = new CheckBox();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // btnApplyStyles
            // 
            btnApplyStyles.Location = new Point(30, 102);
            btnApplyStyles.Name = "btnApplyStyles";
            btnApplyStyles.Size = new Size(280, 35);
            btnApplyStyles.TabIndex = 2;
            btnApplyStyles.Text = "Применить стили к TargetControlsWindow";
            btnApplyStyles.Click += btnApplyStyles_Click;
            // 
            // chkUppercaseStyle
            // 
            chkUppercaseStyle.AutoSize = true;
            chkUppercaseStyle.Checked = true;
            chkUppercaseStyle.CheckState = CheckState.Checked;
            chkUppercaseStyle.Location = new Point(30, 30);
            chkUppercaseStyle.Name = "chkUppercaseStyle";
            chkUppercaseStyle.Size = new Size(277, 19);
            chkUppercaseStyle.TabIndex = 0;
            chkUppercaseStyle.Text = "Все буквы TextBox заглавные (ES_UPPERCASE)";
            // 
            // chkDisableButton
            // 
            chkDisableButton.AutoSize = true;
            chkDisableButton.Checked = true;
            chkDisableButton.CheckState = CheckState.Checked;
            chkDisableButton.Location = new Point(30, 65);
            chkDisableButton.Name = "chkDisableButton";
            chkDisableButton.Size = new Size(237, 19);
            chkDisableButton.TabIndex = 1;
            chkDisableButton.Text = "Заблокировать кнопку (WS_DISABLED)";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(30, 155);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(113, 15);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Статус: ожидание...";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(350, 200);
            Controls.Add(lblStatus);
            Controls.Add(btnApplyStyles);
            Controls.Add(chkDisableButton);
            Controls.Add(chkUppercaseStyle);
            Name = "Form1";
            Text = "Style Modifier";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
