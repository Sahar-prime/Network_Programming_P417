namespace ConsoleApp
{
    class Program
    {
        private static readonly Mutex _mutex1 = new Mutex();
        private static readonly Mutex _mutex2 = new Mutex();
        private static readonly Mutex _mutex3 = new Mutex();

        private const string FileAll = "numbers.txt";
        private const string FilePrimes = "primes.txt";
        private const string FilePrimes7 = "primes_ending_7.txt";
        private const string FileReport = "files_report.txt";

        private static readonly Semaphore _tableSemaphore = new Semaphore(5, 5);
        private static readonly object _casinoLock = new object();
        private static readonly List<string> _casinoReport = new List<string>();

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n=== Модуль 4. Синхронизация (Мьютексы и Семафоры) ===");
                Console.WriteLine("4-5. Цепочка потоков с мьютексами и отчетом по файлам");
                Console.WriteLine("6.   Симуляция стола казино (семафор на 5 мест)");
                Console.WriteLine("0.   Выход");
                Console.Write("Выберите задание: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "4":
                    case "5":
                        Task04_05();
                        break;
                    case "6":
                        Task06();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный ввод!");
                        break;
                }
            }
        }

        private static void Task04_05()
        {
            Thread t1 = new Thread(GenerateNumbers);
            Thread t2 = new Thread(FilterPrimes);
            Thread t3 = new Thread(FilterPrimesEndingIn7);
            Thread t4 = new Thread(CreateFilesReport);

            t1.Start();
            Thread.Sleep(50);
            t2.Start();
            Thread.Sleep(50);
            t3.Start();
            Thread.Sleep(50);
            t4.Start();

            t4.Join();
            Console.WriteLine($"\nГотово! Итоговый отчет сохранен в файл: {Path.GetFullPath(FileReport)}");
        }

        private static void GenerateNumbers()
        {
            _mutex1.WaitOne();
            try
            {
                Console.WriteLine("[Поток 1] Генерация случайных чисел...");
                var numbers = Enumerable.Range(0, 100).Select(_ => Random.Shared.Next(1, 500).ToString());
                File.WriteAllLines(FileAll, numbers);
                Console.WriteLine("[Поток 1] Запись в первый файл завершена.");
            }
            finally
            {
                _mutex1.ReleaseMutex();
            }
        }

        private static void FilterPrimes()
        {
            _mutex1.WaitOne();
            _mutex2.WaitOne();
            try
            {
                Console.WriteLine("[Поток 2] Отбор простых чисел...");
                var primes = File.ReadAllLines(FileAll)
                    .Select(int.Parse)
                    .Where(IsPrime)
                    .Select(n => n.ToString());

                File.WriteAllLines(FilePrimes, primes);
                Console.WriteLine("[Поток 2] Простые числа записаны во второй файл.");
            }
            finally
            {
                _mutex2.ReleaseMutex();
                _mutex1.ReleaseMutex();
            }
        }

        private static void FilterPrimesEndingIn7()
        {
            _mutex2.WaitOne();
            _mutex3.WaitOne();
            try
            {
                Console.WriteLine("[Поток 3] Отбор простых чисел, оканчивающихся на 7...");
                var primes7 = File.ReadAllLines(FilePrimes)
                    .Select(int.Parse)
                    .Where(n => n % 10 == 7)
                    .Select(n => n.ToString());

                File.WriteAllLines(FilePrimes7, primes7);
                Console.WriteLine("[Поток 3] Числа на 7 записаны в третий файл.");
            }
            finally
            {
                _mutex3.ReleaseMutex();
                _mutex2.ReleaseMutex();
            }
        }

        private static void CreateFilesReport()
        {
            _mutex3.WaitOne();
            try
            {
                Console.WriteLine("[Поток 4] Формирование итогового отчета...");
                string[] files = { FileAll, FilePrimes, FilePrimes7 };
                using StreamWriter sw = new StreamWriter(FileReport);

                foreach (string file in files)
                {
                    FileInfo fi = new FileInfo(file);
                    string[] lines = File.ReadAllLines(file);

                    sw.WriteLine($"Файл: {file}");
                    sw.WriteLine($"Количество чисел: {lines.Length}");
                    sw.WriteLine($"Размер в байтах: {fi.Length}");
                    sw.WriteLine($"Содержимое: {string.Join(", ", lines)}");
                    sw.WriteLine(new string('-', 40));
                }
            }
            finally
            {
                _mutex3.ReleaseMutex();
            }
        }

        private static bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i * i <= n; i++)
                if (n % i == 0) return false;
            return true;
        }

        private static void Task06()
        {
            _casinoReport.Clear();
            int totalPlayers = Random.Shared.Next(20, 101);
            Console.WriteLine($"\nКазино открыто. Ожидается игроков за день: {totalPlayers}");

            Thread[] players = new Thread[totalPlayers];
            for (int i = 0; i < totalPlayers; i++)
            {
                int playerId = i + 1;
                players[i] = new Thread(() => PlayAtCasinoTable(playerId));
                players[i].Start();
            }

            foreach (Thread p in players)
                p.Join();

            var sortedReport = _casinoReport
                .OrderBy(line => int.Parse(line.Split(' ')[0].Replace("Игрок", "")))
                .ToList();

            string reportPath = "casino_report.txt";
            File.WriteAllLines(reportPath, sortedReport);

            Console.WriteLine($"День завершен! Все {totalPlayers} игроков сыграли.");
            Console.WriteLine($"Отчет сохранен в: {Path.GetFullPath(reportPath)}");
        }

        private static void PlayAtCasinoTable(int playerId)
        {
            _tableSemaphore.WaitOne();

            int initialMoney = Random.Shared.Next(100, 1001);
            int currentMoney = initialMoney;
            int maxRounds = Random.Shared.Next(1, 15);

            try
            {
                int rounds = 0;
                while (currentMoney > 0 && rounds < maxRounds)
                {
                    int betAmount = Random.Shared.Next(1, currentMoney + 1);
                    int playerNumber = Random.Shared.Next(0, 37);
                    int rouletteNumber = Random.Shared.Next(0, 37);

                    if (playerNumber == rouletteNumber)
                        currentMoney += betAmount;
                    else
                        currentMoney -= betAmount;

                    rounds++;
                    Thread.Sleep(15);
                }
            }
            finally
            {
                lock (_casinoLock)
                {
                    _casinoReport.Add($"Игрок{playerId} [{initialMoney}] [{currentMoney}]");
                }

                _tableSemaphore.Release();
            }
        }
    }
}