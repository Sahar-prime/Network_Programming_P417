namespace Program
{
    class Program
    {
        static int[] numbers = new int[10000];
        static int minVal, maxVal;
        static double avgVal;

        static void Main(string[] args)
        {
            Console.WriteLine("Выберите задание: ");
            string? choise = Console.ReadLine();
            switch (int.Parse(choise))
            {
                case 1:
                    Task1();
                    Console.WriteLine();
                    break;
                case 2:
                    Task2();
                    Console.WriteLine();
                    break;
                case 3:
                    Task3();
                    Console.WriteLine();
                    break;
                case 4:
                    Task4();
                    Console.WriteLine();
                    break;
                case 5:
                    Task5();
                    Console.WriteLine();
                    break;
                default:
                    Console.WriteLine("Неверный ввод");
                    break;
            }
        }
        static void Task1()
        {
            Thread thread = new Thread(PrintNumbers);
            thread.Start();
            thread.Join();
            Console.WriteLine("Thread end");
        }
        static void PrintNumbers()
        {
            for (int i = 0; i <= 50; i++)
            {
                Console.WriteLine(i);
                Thread.Sleep(10);
            }
        }

        static void Task2()
        {
            Console.Write("Введите начало диапазона: ");
            int start = int.Parse(Console.ReadLine());

            Console.Write("Введите конец диапазона: ");
            int end = int.Parse(Console.ReadLine());

            Thread thread = new Thread(()
                => PrintRange(start, end));
            thread.Start();
            thread.Join();
        }
        static void PrintRange(int start, int end)
        {
            for (int i = start; i <= end; i++)
            {
                Console.WriteLine(i);
                Thread.Sleep(30);
            }
        }

        static void Task3()
        {
            Console.Write("Введите начало диапазона: ");
            int start = int.Parse(Console.ReadLine());

            Console.Write("Введите конец диапазона: ");
            int end = int.Parse(Console.ReadLine());

            Console.Write("Введите количество потоков: ");
            int threadCount = int.Parse(Console.ReadLine());

            Thread[] threads = new Thread[threadCount];

            for (int i = 0; i < threadCount; i++)
            {
                int threadId = i + 1;
                threads[i] = new Thread(()
                    => PrintRange_2(start, end, threadId));
                threads[i].Start();
            }

            foreach (var t in threads)
            {
                t.Join();
            }
        }
        static void PrintRange_2(int start, int end, int id)
        {
            for (int i = start; i <= end; i++)
            {
                Console.WriteLine($"Поток #{id}: {i}");
                Thread.Sleep(20);
            }
        }

        static void Task4()
        {
            Random rand = new Random();
            for (int i = 0; i < numbers.Length; i++)
                numbers[i] = rand.Next(1, 100000);

            Thread tMin = new Thread(() => minVal = numbers.Min());
            Thread tMax = new Thread(() => maxVal = numbers.Max());
            Thread tAvg = new Thread(() => avgVal = numbers.Average());

            tMin.Start();
            tMax.Start();
            tAvg.Start();

            tMin.Join();
            tMax.Join();
            tAvg.Join();

            Console.WriteLine($"Минимум: {minVal}");
            Console.WriteLine($"Максимум: {maxVal}");
            Console.WriteLine($"Среднее: {avgVal:F2}");

        }
        static void Task5()
        {
            Random rand = new Random();
            for (int i = 0; i < numbers.Length; i++)
                numbers[i] = rand.Next(1, 100000);

            Thread tMin = new Thread(() => minVal = numbers.Min());
            Thread tMax = new Thread(() => maxVal = numbers.Max());
            Thread tAvg = new Thread(() => avgVal = numbers.Average());

            tMin.Start();
            tMax.Start();
            tAvg.Start();

            tMin.Join();
            tMax.Join();
            tAvg.Join();

            Console.WriteLine($"Минимум: {minVal}");
            Console.WriteLine($"Максимум: {maxVal}");
            Console.WriteLine($"Среднее: {avgVal:F2}");

            // Задание 5
            Thread tFile = new Thread(SaveToFile);
            tFile.Start();
            tFile.Join();

            Console.WriteLine("Данные успешно записаны в файл result.txt");

        }
        static void SaveToFile()
        {
            string path = Path.Combine(Environment.
                GetFolderPath(Environment.SpecialFolder.Desktop), "result.txt");
            using (StreamWriter sw = new StreamWriter(path))
            {
                sw.WriteLine($"Минимум: {minVal}");
                sw.WriteLine($"Максимум: {maxVal}");
                sw.WriteLine($"Среднее: {avgVal:F2}");
                sw.WriteLine("Сгенерированный массив:");
                sw.WriteLine(string.Join(", ", numbers));
            }
        }
    }
}