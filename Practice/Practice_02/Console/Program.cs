namespace ConsoleApp
{
    class ArrayData
    {
        public int[]? Array { get; set; }
        public int MaxValue { get; set; }
    }

    class Program
    {
        static Mutex mutex = new Mutex();
        static Semaphore semaphore = new Semaphore(3, 3);

        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.Write("Выберите номер задания: ");

                string choice = Console.ReadLine()!;
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        Task_01();
                        break;
                    case "2":
                        Task_02();
                        break;
                    case "3":
                        Task_03();
                        break;
                    case "4":
                        Task_04();
                        break;
                    case "5":
                        Task_05();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный ввод.");
                        break;
                }

                Console.WriteLine("\nНажмите Enter, чтобы вернуться в меню...");
                Console.ReadLine();
            }
        }

        static void Task_01()
        {
            Thread t1 = new Thread(() =>
            {
                mutex.WaitOne();
                try
                {
                    Console.WriteLine("Поток 1 (от 0 до 20):");
                    for (int i = 0; i <= 20; i++)
                    {
                        Console.Write(i + " ");
                        Thread.Sleep(30);
                    }
                    Console.WriteLine("\n");
                }
                finally { mutex.ReleaseMutex(); }
            });

            Thread t2 = new Thread(() =>
            {
                mutex.WaitOne();
                try
                {
                    Console.WriteLine("Поток 2 (от 10 до 0):");
                    for (int i = 10; i >= 0; i--)
                    {
                        Console.Write(i + " ");
                        Thread.Sleep(30);
                    }
                    Console.WriteLine();
                }
                finally { mutex.ReleaseMutex(); }
            });

            t1.Start();
            Thread.Sleep(50);
            t2.Start();

            t1.Join();
            t2.Join();
        }
        static void Task_02()
        {
            int[] numbers = { 10, 25, 5, 40, 15 };
            Console.WriteLine("Исходный массив: " + string.Join(", ", numbers));

            Thread t1 = new Thread(() =>
            {
                Random rnd = new Random();
                mutex.WaitOne();
                try
                {
                    for (int i = 0; i < numbers.Length; i++)
                        numbers[i] += rnd.Next(1, 20);
                    Console.WriteLine("Поток 1 завершил модификацию массива.");
                }
                finally { mutex.ReleaseMutex(); }
            });

            Thread t2 = new Thread(() =>
            {
                mutex.WaitOne();
                try
                {
                    int max = numbers.Max();
                    Console.WriteLine("Модифицированный массив: " 
                        + string.Join(", ", numbers));
                    Console.WriteLine("Максимальное значение: " + max);
                }
                finally { mutex.ReleaseMutex(); }
            });

            t1.Start();
            Thread.Sleep(50);
            t2.Start();

            t1.Join();
            t2.Join();
        }
        static void Task_03()
        {
            ArrayData data = new ArrayData {
                Array = new int[] { 10, 25, 5, 40, 15 } };
            Console.WriteLine("Исходный массив: " 
                + string.Join(", ", data.Array));

            Thread t1 = new Thread(() =>
            {
                Random rnd = new Random();
                mutex.WaitOne();
                try
                {
                    for (int i = 0; i < data.Array.Length; i++)
                        data.Array[i] += rnd.Next(1, 20);
                }
                finally { mutex.ReleaseMutex(); }
            });

            Thread t2 = new Thread(() =>
            {
                mutex.WaitOne();
                try
                {
                    data.MaxValue = data.Array.Max();
                }
                finally { mutex.ReleaseMutex(); }
            });

            t1.Start();
            Thread.Sleep(50);
            t2.Start();

            t1.Join();
            t2.Join();

            Console.WriteLine("Модифицированный массив: " 
                + string.Join(", ", data.Array));
            Console.WriteLine("Максимальное значение: " 
                + data.MaxValue);
        }
        static void Task_04()
        {
            string mutexName = "Global\\MyUniqueSystemProgrammingAppMutex";

            using (Mutex singleInstanceMutex = new
                Mutex(true, mutexName, out bool createdNew))
            {
                if (!createdNew)
                {
                    Console.WriteLine("ОШИБКА: Приложение уже запущено в этом режиме! Вторая копия будет закрыта через 3 секунды...");
                    Thread.Sleep(3000);
                    Environment.Exit(0);
                }

                Console.WriteLine("Режим одиночной копии активирован.");
                Console.WriteLine("Сейчас вы можете запустить второй .exe файл из папки bin\\Debug, чтобы проверить блокировку.");
                Console.WriteLine("Нажмите Enter, чтобы освободить мьютекс и выйти из режима...");
                Console.ReadLine();
            }
        }
        static void Task_05()
        {
            Console.WriteLine("--- Задание 5 ---");
            Thread[] threads = new Thread[10];

            for (int i = 0; i < 10; i++)
            {
                threads[i] = new Thread(() =>
                {
                    int threadId = Thread.CurrentThread.ManagedThreadId;
                    Console.WriteLine($"Поток [ID: {threadId}] ожидает в очереди...");

                    semaphore.WaitOne();
                    try
                    {
                        Random rnd = new Random(Guid.NewGuid().GetHashCode());
                        int[] randomNumbers = new int[5];
                        for (int j = 0; j < randomNumbers.Length; j++)
                            randomNumbers[j] = rnd.Next(1, 100);

                        Console.
                            WriteLine($"---> Поток [ID: {threadId}] выполняется. Числа: {string.Join(", ", randomNumbers)}");
                        Thread.Sleep(2000);
                    }
                    finally
                    {
                        Console.WriteLine($"<--- Поток [ID: {threadId}] завершил работу.");
                        semaphore.Release();
                    }
                });
                threads[i].Start();
            }

            foreach (var t in threads)
                t.Join();
        }
    }
}