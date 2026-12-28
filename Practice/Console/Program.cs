using System.Diagnostics;
using System.Runtime.InteropServices;

class Program
{
    private static Process? _proc;
    public static string path = Path.GetFullPath(Path.Combine(
    AppContext.BaseDirectory,
    @"..\..\..\..\TestWindow\bin\Debug\net11.0-windows\TestWindow.exe"));

    public const uint MB_OK = 0x00000000;
    public const uint MB_YESNO = 0x00000004;
    public const uint MB_ICONINFORMATION = 0x00000040;
    public const uint MB_ICONQUESTION = 0x00000020;

    public const int IDYES = 6;
    public const int IDNO = 7;

    public const uint WM_SETTEXT = 0x000C;
    public const uint WM_CLOSE = 0x0010;

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern int MessageBox(IntPtr hWnd,
        string text, string caption, uint type);

    [DllImport("user32.dll", CharSet = CharSet.Unicode,
        SetLastError = true)]
    public static extern IntPtr FindWindow(string? lpClassName,
        string lpWindowName);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern IntPtr SendMessage(IntPtr hWnd, uint msg,
        IntPtr wParam, string lParam);

    [DllImport("user32.dll")]
    public static extern IntPtr SendMessage(IntPtr hWnd, uint msg,
        IntPtr wParam, IntPtr lParam);

    static void Main()
    {
        Console.WriteLine("Выберите задание (1-10): ");
        string? choice = Console.ReadLine()!;
        switch (int.Parse(choice))
        {
            case 1:
                Task01();
                break;
            case 2:
                Task02();
                break;
            case 3:
                StartTestWindow();
                Task03();
                StopTestWindow();
                break;
            case 4:
                StartTestWindow();
                Task04();
                StopTestWindow();
                break;
            case 5:
                StartTestWindow();
                Task05();
                StopTestWindow();
                break;
            case 6:
                Task06();
                break;
            case 7:
                Task07();
                break;
            case 8:
                Task08();
                break;
            case 9:
                Task09();
                break;
            case 10:
                Task10();
                break;
            default:
                Console.WriteLine("Неверный ввод!");
                break;
        }
    }

    private static void Task01()
    {
        Console.Write("Введите имя пользователя: ");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name)) name = "Пользователь";

        int result = MessageBox(IntPtr.Zero, $"Привет, {name}!",
            "Приветствие:)",
            MB_OK | MB_ICONINFORMATION);
        Console.WriteLine(result);
    }
    private static void Task02()
    {
        int result = MessageBox(IntPtr.Zero,
            "Вы подтверждаете выполнение действия?",
            "Подтверждение",
            MB_YESNO | MB_ICONQUESTION);

        Console.WriteLine("Пользователь выбрал: "
            + (result == IDYES ? "Да" : "Нет"));
    }
    private static void Task03()
    {
        string title = AskTitle();

        IntPtr hwnd = FindWindow(null, title);

        if (hwnd != IntPtr.Zero)
            Console.WriteLine($"Окно найдено. Дескриптор: 0x{hwnd.ToInt64():X}");
        else
            Console.WriteLine($"Окно с заголовком \"{title}\" не найдено.");
    }
    private static void Task04()
    {
        string title = AskTitle();

        IntPtr hwnd = FindWindow(null, title);
        if (hwnd == IntPtr.Zero)
        {
            Console.WriteLine("Тестовое окно не найдено. Сначала запустите его.");
            return;
        }

        Console.WriteLine("Обновление заголовка");

        for (int i = 0; i < 5; i++)
        {
            string newTitle = $"Текущие дата и время: {DateTime.Now:dd.MM.yyyy HH:mm:ss}";
            SendMessage(hwnd, WM_SETTEXT, IntPtr.Zero, newTitle);
            Console.WriteLine($"[{i + 1}/5] {newTitle}");

            if (i < 5) Thread.Sleep(2000);
        }

        SendMessage(hwnd, WM_SETTEXT, IntPtr.Zero, title);
        Console.WriteLine("Исходный заголовок восстановлен.");
        Console.ReadKey();
    }
    private static void Task05()
    {
        string title = AskTitle();

        IntPtr hwnd = FindWindow(null, title);
        if (hwnd == IntPtr.Zero)
        {
            Console.WriteLine("Тестовое окно не найдено. Сначала запустите его.");
            return;
        }

        Console.WriteLine($"Окно найдено. Дескриптор: 0x{hwnd.ToInt64():X}");

        int answer = MessageBox(IntPtr.Zero,
            "Отправить сообщение WM_CLOSE тестовому окну?",
            "Подтверждение закрытия",
            MB_YESNO | MB_ICONQUESTION);

        if (answer == IDYES)
        {
            SendMessage(hwnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
            Console.WriteLine("WM_CLOSE отправлен. Окно закрыто.");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("Отменено пользователем.");
            Console.ReadKey();
        }
    }
    private static void Task06()
    {
        Console.Write("Введите подстроку для поиска процессов: ");
        string filter = (Console.ReadLine() ?? "").Trim();
        if (string.IsNullOrEmpty(filter))
        {
            Console.WriteLine("Подстрока не задана.");
            return;
        }

        int found = 0;
        Console.WriteLine($"{"Имя процесса",-40} PID");
        Console.WriteLine(new string('-', 55));

        foreach (Process p in Process.GetProcesses())
        {
            try
            {
                if (p.ProcessName.Contains(filter,
                    StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"{p.ProcessName,-40} {p.Id}");
                    found++;
                }
            }
            catch { }
            finally { p.Dispose(); }
        }

        Console.WriteLine($"Всего найдено процессов: {found}");
    }
    private static void Task07()
    {
        Console.WriteLine("Запускаю Блокнот...");

        Process? notepad = Process.Start(
            new ProcessStartInfo("notepad.exe") { UseShellExecute = true });

        if (notepad == null)
        {
            Console.WriteLine("Не удалось запустить Блокнот.");
            return;
        }

        Console.WriteLine($"Блокнот запущен. PID: {notepad.Id}");
        Console.WriteLine("Ожидаю завершение работы с Блокнотом...");

        notepad.WaitForExit();
        Console.WriteLine($"Блокнот завершён. Код выхода: {notepad.ExitCode}");
        notepad.Dispose();
    }
    private static void Task08()
    {
        Console.Write("Введите PID процесса: ");
        if (!int.TryParse(Console.ReadLine(), out int pid))
        {
            Console.WriteLine("Некорректный PID.");
            return;
        }

        Process process;
        try
        {
            process = Process.GetProcessById(pid);
        }
        catch (ArgumentException)
        {
            Console.WriteLine($"Процесс с PID {pid} не найден.");
            return;
        }

        using (process)
        {
            Console.WriteLine($"Имя процесса: {process.ProcessName}");
            Console.WriteLine($"Состояние: {(process.Responding
                ? "отвечает" : "не отвечает")}");

            if (process.MainWindowHandle != IntPtr.Zero)
            {
                Console.WriteLine($"Главное окно: 0x{process.MainWindowHandle.ToInt64():X}");

                Console.Write("Закрыть главное окно через CloseMainWindow()?: ");
                string answer = (Console.ReadLine() ?? "").Trim();

                if (answer.Equals("да", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(process.CloseMainWindow()
                        ? "Запрос на закрытие окна отправлен."
                        : "Не удалось отправить запрос на закрытие.");
                }
            }
            else
            {
                Console.WriteLine("У процесса нет главного окна.");
            }
        }
    }
    private static void Task09()
    {
        Console.WriteLine("Запускаю поток вывода чётных чисел...");

        var thread = new Thread(() =>
        {
            for (int i = 2; i <= 40; i += 2)
            {
                Console.WriteLine($"Чётное число: {i}");
                Thread.Sleep(100);
            }
            Console.WriteLine("Поток чётных чисел завершён.");
        });
        thread.Name = "EvenNumbersThread";

        thread.Start();
        thread.Join();
    }
    private static void Task10()
    {
        var forward = new Thread(() =>
        {
            string? name = Thread.CurrentThread.Name;
            for (int i = 1; i <= 30; i++)
            {
                Console.WriteLine($"{name}: {i}");
                Thread.Sleep(20);
            }
        });
        forward.Name = "Поток-1 (прямой порядок)";

        var backward = new Thread(() =>
        {
            string? name = Thread.CurrentThread.Name;
            for (int i = 30; i >= 1; i--)
            {
                Console.WriteLine($"{name}: {i}");
                Thread.Sleep(20);
            }
        });
        backward.Name = "Поток-2 (обратный порядок)";

        Console.WriteLine("Запускаю два потока...");
        forward.Start();
        backward.Start();

        forward.Join();
        backward.Join();

        Console.WriteLine("Оба потока завершены.");
    }

    private static void StartTestWindow()
    {
        _proc = Process.Start(path);
        _proc?.WaitForInputIdle(2000);
    }
    private static void StopTestWindow()
    {
        _proc?.Kill();
        _proc?.Dispose();
    }
    private static string AskTitle()
    {
        Console.Write("Введите заголовок окна (по умолчанию: 'Тестовое окно'): ");
        string? title = Console.ReadLine();
        return string.IsNullOrWhiteSpace(title)
            ? "Тестовое окно" : title;
    }
}