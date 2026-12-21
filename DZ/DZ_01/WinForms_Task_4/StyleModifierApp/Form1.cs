using System.Runtime.InteropServices;
using System.Text;

namespace StyleModifierApp
{
    public partial class Form1 : Form
    {
        public delegate bool EnumWindowProc(IntPtr hwnd, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern IntPtr FindWindow(string? lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool EnumChildWindows(IntPtr hwndParent, EnumWindowProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtr")]
        static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtr")]
        static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern int SendMessage(IntPtr hWnd, uint Msg, int wParam, StringBuilder lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, string lParam);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool SetWindowPos(IntPtr hWnd, 
            IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        const int GWL_STYLE = -16;
        const int WS_DISABLED = 0x08000000;
        const int ES_UPPERCASE = 0x0008;

        const uint WM_GETTEXT = 0x000D;
        const uint WM_GETTEXTLENGTH = 0x000E;
        const uint WM_SETTEXT = 0x000C;

        const uint SWP_NOMOVE = 0x0002;
        const uint SWP_NOSIZE = 0x0001;
        const uint SWP_NOZORDER = 0x0004;
        const uint SWP_FRAMECHANGED = 0x0020;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnApplyStyles_Click(object sender, EventArgs e)
        {
            IntPtr parentHwnd = FindWindow(null, "TargetControlsWindow");

            if (parentHwnd == IntPtr.Zero)
            {
                lblStatus.Text = "Статус: окно TargetControlsWindow не найдено!";
                return;
            }

            EnumChildWindows(parentHwnd, (childHwnd, lParam) =>
            {
                StringBuilder className = new StringBuilder(256);
                GetClassName(childHwnd, className, className.Capacity);
                string cls = className.ToString();

                if (cls.Contains("EDIT", StringComparison.OrdinalIgnoreCase))
                {
                    long style = GetWindowLongPtr(childHwnd, GWL_STYLE).ToInt64();

                    if (chkUppercaseStyle.Checked)
                    {
                        style |= ES_UPPERCASE;

                        int length = (int)SendMessage(childHwnd,
                            WM_GETTEXTLENGTH, IntPtr.Zero, null!);
                        if (length > 0)
                        {
                            StringBuilder sb = new StringBuilder(length + 1);
                            SendMessage(childHwnd, WM_GETTEXT,
                                sb.Capacity, sb);
                            SendMessage(childHwnd, WM_SETTEXT, 
                                IntPtr.Zero, sb.ToString().ToUpper());
                        }
                    }
                    else
                    {
                        style &= ~ES_UPPERCASE;
                    }

                    SetWindowLongPtr(childHwnd, GWL_STYLE, (IntPtr)style);
                    RefreshControl(childHwnd);
                }
                else if (cls.Contains("BUTTON", StringComparison.OrdinalIgnoreCase))
                {
                    long style = GetWindowLongPtr(childHwnd, GWL_STYLE).ToInt64();

                    if (chkDisableButton.Checked)
                        style |= WS_DISABLED;
                    else
                        style &= ~WS_DISABLED;

                    SetWindowLongPtr(childHwnd, GWL_STYLE, (IntPtr)style);
                    RefreshControl(childHwnd);
                }

                return true;
            }, IntPtr.Zero);

            lblStatus.Text = "Статус: стили успешно обновлены!";
        }

        private void RefreshControl(IntPtr hWnd)
        {
            SetWindowPos(hWnd, IntPtr.Zero, 0, 0, 0, 0,
                SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_FRAMECHANGED);
        }
    }
}