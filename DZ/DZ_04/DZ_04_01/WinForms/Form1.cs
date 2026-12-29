using System.Diagnostics;
using System.Runtime.InteropServices;

namespace WinFormsApp
{
    public partial class Form1 : Form
    {
        private Process? _proc;
        private readonly string _path = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            @"..\..\..\..\TestWindow\bin\Debug\net11.0-windows\TestWindow.exe"));

        public const uint MB_YESNO = 0x00000004;
        public const uint MB_ICONQUESTION = 0x00000020;
        public const int IDYES = 6;
        public const uint WM_CLOSE = 0x0010;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int MessageBox(IntPtr hWnd,
            string text, string caption, uint type);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr FindWindow(string? lpClassName, 
            string lpWindowName);

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd,
            uint msg, IntPtr wParam, IntPtr lParam);

        public Form1()
        {
            InitializeComponent();
            txtTitle.Text = "Тестовое окно";
        }

        private void btnStartTest_Click(object sender, EventArgs e)
        {
            _proc = Process.Start(_path);
            _proc?.WaitForInputIdle(2000);
            lblStatus.Text = "Тестовое окно запущено.";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            string title = string.IsNullOrWhiteSpace(txtTitle.Text)
                ? "Тестовое окно" : txtTitle.Text.Trim();

            IntPtr hwnd = FindWindow(null, title);
            if (hwnd == IntPtr.Zero)
            {
                lblStatus.Text = $"Окно «{title}» не найдено.";
                return;
            }

            lblStatus.Text = $"Окно найдено. Дескриптор: 0x{hwnd.ToInt64():X}";

            int answer = MessageBox(this.Handle,
                "Отправить сообщение WM_CLOSE тестовому окну?",
                "Подтверждение закрытия",
                MB_YESNO | MB_ICONQUESTION);

            if (answer == IDYES)
            {
                SendMessage(hwnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                lblStatus.Text = "WM_CLOSE отправлен. Окно закрыто.";
            }
            else
            {
                lblStatus.Text = "Отменено пользователем.";
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string filter = txtFilter.Text.Trim();
            dgvProcesses.Rows.Clear();

            if (string.IsNullOrEmpty(filter))
            {
                lblCount.Text = "Подстрока не задана.";
                return;
            }

            int found = 0;

            foreach (Process p in Process.GetProcesses())
            {
                try
                {
                    if (p.ProcessName.Contains(filter,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        dgvProcesses.Rows.Add(p.ProcessName, p.Id);
                        found++;
                    }
                }
                catch { }
                finally { p.Dispose(); }
            }

            lblCount.Text = $"Всего найдено процессов: {found}";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_proc != null && !_proc.HasExited)
            {
                _proc.Kill();
                _proc.Dispose();
            }
            base.OnFormClosing(e);
        }
    }
}