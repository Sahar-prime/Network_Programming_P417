using System.Text;
using System.Runtime.InteropServices;

namespace WinApiWindowAndSoundControl
{
    internal class Program
    {
        //Task_1
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

        const uint MB_OK = 0x00000000;
        const uint MB_ICONINFORMATION = 0x00000040;
        const uint MB_ICONQUESTION = 0x00000020;

        //Task_2
        [DllImport("user32.dll", SetLastError = true,
            CharSet = CharSet.Unicode)]
        static extern IntPtr FindWindow(string? lpClassName,
            string lpWindowName);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr SendMessage(IntPtr hWnd,
            uint Msg, IntPtr wParam, string lParam);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool PostMessage(IntPtr hWnd,
            uint Msg, IntPtr wParam, IntPtr lParam);

        const uint WM_SETTEXT = 0x000C;
        const uint WM_CLOSE = 0x0010;
        const uint WM_SYSCOMMAND = 0x0112;

        const int SC_MINIMIZE = 0xF020;
        const int SC_RESTORE = 0xF120;

        //Task_3
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool Beep(uint dwFreq, uint dwDuration);

        [DllImport("user32.dll")]
        static extern bool MessageBeep(uint uType);

        const uint MB_ICONASTERISK = 0x00000040;    // Звук информации
        const uint MB_ICONEXCLAMATION = 0x00000030; // Звук предупреждения
        const uint MB_ICONHAND = 0x00000010;        // Звук критической ошибки

        //Task_4
        [DllImport("user32.dll", SetLastError = true,
            CharSet = CharSet.Unicode)]
        static extern IntPtr FindWindowEx(IntPtr hwndParent,
            IntPtr hwndChildAfter, string? lpszClass, string lpszWindow);

        // Чтение и запись стиля элемента
        [DllImport("user32.dll", SetLastError = true)]
        static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", SetLastError = true)]
        static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        // Обновление внешнего вида элемента после смены стиля
        [DllImport("user32.dll", SetLastError = true)]
        static extern bool SetWindowPos(IntPtr hWnd,
            IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        const int GWL_STYLE = -16;

        const int WS_DISABLED = 0x08000000; // Сделать элемент неактивным
        const int ES_UPPERCASE = 0x0008;    // Ввод только ЗАГЛАВНЫМИ буквами

        const uint SWP_FLAGS = 0x0001 | 0x0002 | 0x0004 | 0x0020;

        static void Main(string[] args)
        {
            Console.WriteLine("Выберите задание: ");
            string? choice = Console.ReadLine();
            switch (int.Parse(choice))
            {
                case 1:
                    Task_1();
                    Console.WriteLine();
                    break;
                case 2:
                    Task_2();
                    Console.WriteLine();
                    break;
                case 3:
                    Task_3();
                    Console.WriteLine();
                    break;
                case 4:
                    Task_4();
                    break;
                default:
                    Console.WriteLine("Неверный ввод.");
                    break;
            }
        }
        static void Task_1()
        {
            MessageBox(IntPtr.Zero, "Курбано Сахрутдин", "Информация о студенте (1/3)",
                    MB_OK | MB_ICONINFORMATION);
            MessageBox(IntPtr.Zero, "Группа: П417\nКурс: Системное программирование",
                "Информация о студенте (2/3)", MB_OK | MB_ICONQUESTION);
            MessageBox(IntPtr.Zero, "Хобби: Роботехника и программирование",
                "Информация о студенте (3/3)", MB_OK | MB_ICONINFORMATION);
        }
        static void Task_2()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            string currentTitle = "TargetWindow2";

            while (true)
            {
                Console.WriteLine($"\nПоиск окна с заголовком '{currentTitle}'...");
                IntPtr hWnd = FindWindow(null, currentTitle);

                if (hWnd == IntPtr.Zero)
                {
                    Console.WriteLine("Окно не найдено! Запустите проект Task2_TargetWindow и нажмите Enter.");
                    Console.ReadLine();
                    continue;
                }

                Console.WriteLine($"Окно найдено! HWND: {hWnd}");
                Console.WriteLine("1 - Изменить заголовок окна");
                Console.WriteLine("2 - Закрыть окно");
                Console.WriteLine("3 - Свернуть окно");
                Console.WriteLine("4 - Восстановить/развернуть окно");
                Console.WriteLine("0 - Выход");
                Console.Write("Выберите действие: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.Write("Введите новый заголовок: ");
                        string? newTitle = Console.ReadLine();
                        SendMessage(hWnd, WM_SETTEXT, IntPtr.Zero, newTitle);
                        currentTitle = newTitle;
                        Console.WriteLine("Заголовок изменен!");
                        break;

                    case "2":
                        PostMessage(hWnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                        Console.WriteLine("Команда закрытия отправлена!");
                        return;

                    case "3":
                        PostMessage(hWnd, WM_SYSCOMMAND, (IntPtr)SC_MINIMIZE, IntPtr.Zero);
                        Console.WriteLine("Команда сворачивания отправлена!");
                        break;

                    case "4":
                        PostMessage(hWnd, WM_SYSCOMMAND, (IntPtr)SC_RESTORE, IntPtr.Zero);
                        Console.WriteLine("Команда восстановления отправлена!");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Неверный ввод.");
                        break;
                }
            }
        }
        static void Task_3()
        {
            Console.WriteLine("Воспроизведение мелодии через Beep (kernel32.dll)...");

            // Частота в Гц, длительность в мс
            uint[] frequencies = { 523, 587, 659, 698, 784, 880, 987, 1046 };
            foreach (uint freq in frequencies)
            {
                Beep(freq, 250);
                Thread.Sleep(100);
            }

            Thread.Sleep(1000);
            Console.WriteLine("Воспроизведение системных звуков через MessageBeep (user32.dll)...");

            MessageBeep(MB_ICONASTERISK);
            Thread.Sleep(1200);

            MessageBeep(MB_ICONEXCLAMATION);
            Thread.Sleep(1200);

            MessageBeep(MB_ICONHAND);
            Console.WriteLine("Готово!");
        }
        static void Task_4()
        {
            Console.OutputEncoding = Encoding.UTF8;

            IntPtr mainHwnd = FindWindow(null, "TargetWindow4");
            if (mainHwnd == IntPtr.Zero)
            {
                Console.WriteLine("Окно 'TargetWindow4' не найдено! Запустите сначала Task4_ControlsWindow.");
                Console.ReadLine();
                return;
            }

            IntPtr textBoxHwnd = FindWindowEx(mainHwnd, IntPtr.Zero, null,
                "Обычный текст");
            IntPtr buttonHwnd = FindWindowEx(mainHwnd, IntPtr.Zero, null,
                "Активная кнопка");

            if (textBoxHwnd != IntPtr.Zero)
            {
                int style = GetWindowLong(textBoxHwnd, GWL_STYLE);
                SetWindowLong(textBoxHwnd,
                    GWL_STYLE, style | ES_UPPERCASE);
                SetWindowPos(textBoxHwnd,
                    IntPtr.Zero, 0, 0, 0, 0, SWP_FLAGS);
                Console.WriteLine("Ввод теперь только ЗАГЛАВНЫМИ буквами.");
            }

            if (buttonHwnd != IntPtr.Zero)
            {
                int style = GetWindowLong(buttonHwnd, GWL_STYLE);
                SetWindowLong(buttonHwnd,
                    GWL_STYLE, style | WS_DISABLED);
                SetWindowPos(buttonHwnd,
                    IntPtr.Zero, 0, 0, 0, 0, SWP_FLAGS);
                Console.WriteLine("Кнопка заблокирована.");
            }

            Console.WriteLine("\nГотово! Проверьте окно TargetWindow4. Нажмите Enter...");
            Console.ReadLine();
        }
    }
}