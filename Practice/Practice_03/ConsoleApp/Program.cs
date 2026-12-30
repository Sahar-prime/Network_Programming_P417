namespace ConsoleApp
{
    class SearchParams
    {
        public required int[] Array { get; set; }
        public int TargetNumber { get; set; }
    }

    class Programm
    {
        static readonly int[] numbers = new int[1000];
        private static readonly ManualResetEventSlim dataReadyEvent
            = new (false);

        static readonly object fileLocker = new();
        static bool isCountingDone = false;

        static readonly object arrayLocker = new();
        static bool isSorted = false;

        static void Main()
        {
            Console.WriteLine("Выберите задание (1-3):");
            string choice = Console.ReadLine()!;
            Console.WriteLine();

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
                case "0":
                    return;
                default: Console.WriteLine("Неверный ввод!");
                    break;
            }
        }
        static void Task_01()
        {
            Thread generatorThread = new(GenerateNumbers);
            Thread maxThread = new (FindMax);
            Thread minThread = new (FindMin);
            Thread avgThread = new (CalculateAverage);

            maxThread.Start();
            minThread.Start();
            avgThread.Start();
            generatorThread.Start();

            generatorThread.Join();
            maxThread.Join();
            minThread.Join();
            avgThread.Join();

            Console.WriteLine("\nВсе задачи выполнены.");
        }
        static void GenerateNumbers()
        {
            Console.WriteLine("[Генератор] Начинаю генерацию 1000 чисел...");
            Random rnd = new Random();
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = rnd.Next(0, 5001);
            }
            Console.WriteLine("[Генератор] Генерация завершена! Подаю сигнал потокам.\n");

            dataReadyEvent.Set();
        }
        static void FindMax()
        {
            dataReadyEvent.Wait();
            int max = numbers.Max();
            Console.WriteLine($"[Максимум] Максимальное число: {max}");
        }
        static void FindMin()
        {
            dataReadyEvent.Wait();
            int min = numbers.Min();
            Console.WriteLine($"[Минимум] Минимальное число: {min}");
        }
        static void CalculateAverage()
        {
            dataReadyEvent.Wait();
            double avg = numbers.Average();
            Console.WriteLine($"[Среднее] Среднее арифметическое: {avg:F2}");
        }

        static void Task_02()
        {
            string filePath = "test.txt";

            File.WriteAllText(filePath, "Привет мир! Как дела? Это тестовый файл! Проверка связи!");
            Console.WriteLine($"Исходный текст файла:\n{File.ReadAllText(filePath)}\n");

            Thread countThread = new (CountSentences);
            Thread modifyThread = new (ModifyFile);

            countThread.Start(filePath);
            modifyThread.Start(filePath);

            countThread.Join();
            modifyThread.Join();

            Console.WriteLine($"\nИтоговый текст файла:\n{File.ReadAllText(filePath)}");
        }
        static void CountSentences(object? obj)
        {
            if (obj is not string path) return;

            lock (fileLocker)
            {
                Console.WriteLine("[Поток 1] Вход в критическую секцию. Читаю файл...");
                string content = File.ReadAllText(path);

                char[] sentenceEndings = ['.', '!', '?'];
                string[] sentences = content.Split(sentenceEndings, 
                    StringSplitOptions.RemoveEmptyEntries);

                Console.WriteLine($"[Поток 1] Количество предложений в файле: {sentences.Length}");

                isCountingDone = true;
                Monitor.Pulse(fileLocker);
                Console.WriteLine("[Поток 1] Выход из критической секции.");
            }
        }
        static void ModifyFile(object? obj)
        {
            if (obj is not string path) return;

            lock (fileLocker)
            {
                while (!isCountingDone)
                {
                    Monitor.Wait(fileLocker);
                }

                Console.WriteLine("[Поток 2] Вход в критическую секцию. Модифицирую файл...");
                string content = File.ReadAllText(path);
                string modifiedContent = content.Replace('!', '#');
                File.WriteAllText(path, modifiedContent);

                Console.WriteLine("[Поток 2] Все символы '!' заменены на '#'. Выход из секции.");
            }
        }

        static void Task_03()
        {
            int[] data = [42, 7, 19, 85, 3, 56, 12, 91, 24, 60];
            int numberToFind = 56;

            Console.WriteLine("Исходный массив: " 
                + string.Join(", ", data));
            Console.WriteLine($"Искомое число: {numberToFind}\n");

            Thread sortThread = new (SortArray);
            Thread searchThread = new (SearchNumber);

            sortThread.Start(data);

            searchThread.Start(new SearchParams 
            { Array = data, TargetNumber = numberToFind });

            sortThread.Join();
            searchThread.Join();
        }
        static void SortArray(object? obj)
        {
            if (obj is not int[] arr) return;

            lock (arrayLocker)
            {
                Console.WriteLine("[Поток сортировки] Сортирую массив по возрастанию...");
                Array.Sort(arr);
                Console.WriteLine("[Поток сортировки] Массив отсортирован: " 
                    + string.Join(", ", arr));

                isSorted = true;
                Monitor.Pulse(arrayLocker);
            }
        }
        static void SearchNumber(object? obj)
        {
            if (obj is not SearchParams parameters) return;

            lock (arrayLocker)
            {
                while (!isSorted)
                {
                    Monitor.Wait(arrayLocker);
                }

                Console.WriteLine($"[Поток поиска] Ищу число {parameters.TargetNumber} в отсортированном массиве...");

                int index = Array.BinarySearch(parameters.Array, parameters.TargetNumber);

                if (index >= 0)
                {
                    Console.WriteLine($"[Поток поиска] Число {parameters.TargetNumber} НАЙДЕНО на позиции {index}.");
                }
                else
                {
                    Console.WriteLine($"[Поток поиска] Число {parameters.TargetNumber} НЕ найдено в массиве.");
                }
            }
        }
    }
}