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

        const uint MB_ICONASTERISK = 0x00000040;   
        const uint MB_ICONEXCLAMATION = 0x00000030; 
        const uint MB_ICONHAND = 0x00000010;     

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
    }
}