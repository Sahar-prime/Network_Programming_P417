namespace ConsoleApp 
{
    class Program 
    {
        static void Main() 
        {
            Console.WriteLine("Выберите задание (1-5):");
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
                case "4":
                    Task_04();
                    break;
                case "5":
                    Task_05();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неверный ввод!");
                    break;
            }
        }

        static void Task_01() 
        {
            Task task1 = new (() => ShowDateTime("Метод Start"));
            task1.Start();

            Task task2 = Task.Factory.StartNew(() 
                => ShowDateTime("Task.Factory.StartNew"));

            Task task3 = Task.Run(() => ShowDateTime("Task.Run"));

            Task.WaitAll(task1, task2, task3);

            Console.WriteLine("\nВсе задачи завершены.");
        }
        static void ShowDateTime(string method)
        {
            Console.WriteLine($"[{method}] Текущие дата и время: {DateTime.Now}");
        }

        static void Task_02() 
        {
            Task primeTask = Task.Run(() =>
            {
                Console.WriteLine("Простые числа от 0 до 1000:");
                for (int i = 0; i <= 1000; i++)
                {
                    if (IsPrime(i))
                    {
                        Console.Write(i + " ");
                    }
                }
                Console.WriteLine();
            });

            primeTask.Wait();

            Console.WriteLine("\nПоиск завершен.");
        }
        static bool IsPrime(int number)
        {
            if (number < 2) return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        static void Task_03() 
        {
            int start = 10;
            int end = 200;

            Task<int> primeCountTask = Task.Run(() 
                => CountAndPrintPrimes(start, end));

            primeCountTask.Wait();

            Console.WriteLine($"\n\nКоличество простых чисел в диапазоне [{start}; {end}]: {primeCountTask.Result}");
        }
        static int CountAndPrintPrimes(int min, int max)
        {
            int count = 0;
            Console.WriteLine($"Простые числа от {min} до {max}:");
            for (int i = min; i <= max; i++)
            {
                if (IsPrime(i))
                {
                    Console.Write(i + " ");
                    count++;
                }
            }
            return count;
        }

        static void Task_04()
        {
            int[] numbers = { 15, 42, 7, 89, 23, 4, 61, 30, 95, 12 };
            Console.WriteLine("Массив: " + 
                string.Join(", ", numbers) + "\n");

            int min = 0, max = 0, sum = 0;
            double avg = 0;

            Task[] tasks =
            [
                new Task(() => min = numbers.Min()),
                new Task(() => max = numbers.Max()),
                new Task(() => avg = numbers.Average()),
                new Task(() => sum = numbers.Sum())
            ];

            foreach (var task in tasks)
            {
                task.Start();
            }

            Task.WaitAll(tasks);

            Console.WriteLine($"Минимум: {min}");
            Console.WriteLine($"Максимум: {max}");
            Console.WriteLine($"Среднее арифметическое: {avg:F2}");
            Console.WriteLine($"Сумма: {sum}");
        }

        static void Task_05() 
        {
            int[] initialArray = { 45, 12, 89, 12, 34, 7, 45, 90, 23, 7 };
            int targetValue = 34;

            Console.WriteLine("Исходный массив: " 
                + string.Join(", ", initialArray));
            Console.WriteLine($"Искомое число: {targetValue}\n");

            Task<int[]> removeDuplicatesTask = Task.Run(() =>
            {
                int[] distinctArray = initialArray.
                Distinct().ToArray();
                Console.WriteLine("[Шаг 1] Дубликаты удалены: " 
                    + string.Join(", ", distinctArray));
                return distinctArray;
            });

            Task<int[]> sortTask = removeDuplicatesTask.
                ContinueWith(prevTask =>
            {
                int[] arrayToSort = prevTask.Result;
                Array.Sort(arrayToSort);
                Console.WriteLine("[Шаг 2] Массив отсортирован: "
                    + string.Join(", ", arrayToSort));
                return arrayToSort;
            });

            Task searchTask = sortTask.ContinueWith(prevTask =>
            {
                int[] sortedArray = prevTask.Result;
                int index = Array.BinarySearch(sortedArray, targetValue);

                if (index >= 0)
                {
                    Console.WriteLine($"[Шаг 3] Число {targetValue} НАЙДЕНО на индексе {index}.");
                }
                else
                {
                    Console.WriteLine($"[Шаг 3] Число {targetValue} НЕ найдено.");
                }
            });

            searchTask.Wait();
        }
    }
}