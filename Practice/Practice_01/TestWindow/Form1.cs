using System;
using System.Windows.Forms;

namespace TestWindow;
public partial class TestWindowForm : Form
{
    public TestWindowForm()
    {
        InitializeComponent();
    }

    private void btnInfo_Click(object sender, EventArgs e)
    {
        MessageBox.Show(
            "Заголовок: " + Text + Environment.NewLine +
            "Дескриптор: " + Handle,
            "Тестовое окно",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}