using System.Diagnostics;
using System.Runtime.InteropServices;

class Program
{
    // Task_1
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]

    private static extern int MessageBox(IntPtr hWnd,
        string text, string caption, uint Type);

    private const uint MB_OK = 0x00000000;

    //Task_2
    // Константы кнопок
    const uint MB_YESNOCANCEL = 0x00000003;
    const uint MB_YESNO = 0x00000004;

    // Коды возврата нажатых кнопок
    const int IDCANCEL = 2;
    const int IDYES = 6;
    const int IDNO = 7;

    //Task_3
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern IntPtr FindWindow(string lpClassName,
        string? lpWindowName);

    [DllImport("user32.dll")]
    public static extern IntPtr SendMessage(IntPtr hWnd,
        uint Msg, IntPtr wParam, IntPtr lParam);

    const uint W_Close = 0x0010;

    //Task_4
    const uint WM_SETTEXT = 0x000C;
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]

    public static extern IntPtr SendMessage(IntPtr hWnd,
       uint Msg, IntPtr wParam, string lParam);


    static void Main()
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
                Console.WriteLine();
                break;
            default:
                Console.WriteLine("Неверный ввод.");
                break;
        }
    }
    static void Task_1()
    {
        int result = MessageBox(IntPtr.Zero, "Hello world!", "Zagolovok", MB_OK);
        Console.WriteLine($"{result}");
    }
    static void Task_2()
    {
        bool playAgain = true;

        while (playAgain)
        {
            MessageBox(IntPtr.Zero,
                "Загадайте целое число от 0 до 100 и нажмите ОК.",
                "Угадай число", MB_OK);

            int min = 0;
            int max = 100;
            int attempts = 0;
            bool canceled = false;

            while (min < max)
            {
                int mid = (min + max) / 2;
                attempts++;

                int result = MessageBox(
                    IntPtr.Zero,
                    $"Ваше число БОЛЬШЕ {mid}?",
                    $"Попытка №{attempts}",
                    MB_YESNOCANCEL
                );

                if (result == IDYES)
                {
                    min = mid + 1;
                }
                else if (result == IDNO)
                {
                    max = mid;
                }
                else if (result == IDCANCEL)
                {
                    canceled = true;
                    break;
                }
            }

            if (!canceled)
            {
                MessageBox(
                    IntPtr.Zero,
                    $"Ваше число: {min}!\nУгадано за {attempts} попыток.",
                    "Победа!",
                    MB_OK
                );
            }

            int replay = MessageBox(
                IntPtr.Zero,
                "Хотите сыграть еще раз?",
                "Повторная игра",
                MB_YESNO
            );

            playAgain = (replay == IDYES);
        }
    }
    static void Task_3()
    {
        IntPtr hwnd = FindWindow("Notepad", null);

        if (hwnd != IntPtr.Zero)
        {
            foreach (Process process in Process.GetProcessesByName("notepad"))
            {
                using (process)
                {
                    if (process.MainWindowHandle != IntPtr.Zero)
                    {
                        hwnd = process.MainWindowHandle;
                        break;
                    }
                }
            }
        }
        if (hwnd != IntPtr.Zero)
        {
            Console.WriteLine("OK!");
            SendMessage(hwnd, W_Close, IntPtr.Zero, IntPtr.Zero);
            Console.WriteLine("Notepad is closed");
        }
        else
        {
            Console.WriteLine("Notepad not founded");
        }
    }
    static void Task_4()
    {
        IntPtr hwnd = FindWindow("Notepad", null);

        if (hwnd == IntPtr.Zero)
        {
            foreach (Process process in Process.GetProcessesByName("notepad"))
            {
                using (process)
                {
                    if (process.MainWindowHandle != IntPtr.Zero)
                    {
                        hwnd = process.MainWindowHandle;
                        break;
                    }
                }
            }
        }

        if (hwnd != IntPtr.Zero)
        {
            Console.WriteLine("OK! Обновление заголовка запущено. Нажмите любую клавишу для выхода...");

            while (!Console.KeyAvailable)
            {
                string currentTime = DateTime.Now.ToString("HH:mm:ss");
                SendMessage(hwnd,
                    WM_SETTEXT, IntPtr.Zero, currentTime);
                Thread.Sleep(1000);
            }
            Console.ReadKey(true);
        }
        else
        {
            Console.WriteLine("Notepad not found");
        }
    }
}