namespace TestWindow;

partial class TestWindowForm
{
    /// <summary>
    /// Обязательная переменная designer.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Освободить используемые ресурсы.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Код, автоматически созданный конструктором форм Windows

    private Button btnInfo;

    /// <summary>
    /// Требуемый метод для поддержки конструктора — не изменяйте
    /// содержимое этого метода редактором кода.
    /// </summary>
    private void InitializeComponent()
    {
        btnInfo = new Button();
        SuspendLayout();
        // 
        // btnInfo
        // 
        btnInfo.Location = new Point(12, 12);
        btnInfo.Name = "btnInfo";
        btnInfo.Size = new Size(200, 30);
        btnInfo.TabIndex = 0;
        btnInfo.Text = "Показать информацию";
        btnInfo.UseVisualStyleBackColor = true;
        btnInfo.Click += btnInfo_Click;
        // 
        // TestWindowForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(224, 64);
        Controls.Add(btnInfo);
        FormBorderStyle = FormBorderStyle.Fixed3D;
        MaximizeBox = false;
        Name = "TestWindowForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Тестовое окно";
        ResumeLayout(false);
    }

    #endregion
}