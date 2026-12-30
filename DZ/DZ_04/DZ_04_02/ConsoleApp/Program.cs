namespace ConsoleApp
{
    class Program
    {
        private static readonly ManualResetEvent generationComplete = new(false);
        private static readonly string numbersFile = "numbers.txt";
        private static readonly string sumsFile = "sums.txt";
        private static readonly string productsFile = "products.txt";

        static int peopleAtStop = 0;
        private static readonly Lock locker = new();
        readonly static AutoResetEvent passengersWaitingEvent = new(false);
        static volatile bool dayIsOver = false;

        const int BUS_NUMBER = 175;
        const int BUS_CAPACITY = 20;
        const int BUS_COUNT = 3;

        static readonly int[] routes = [175, 42, 101];
        static readonly Dictionary<int, int> stopQueues = new()
        {
            { 175, 0 },
            { 42, 0 },
            { 101, 0 }
        };
        static readonly Dictionary<int, AutoResetEvent> routeEvents = new()
        {
            { 175, new AutoResetEvent(false) },
            { 42, new AutoResetEvent(false) },
            { 101, new AutoResetEvent(false) }
        };

        static void Main()
        {
            Console.WriteLine("Выберите задание (1-4):");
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
                    Task_03_and_04(isTerminalStop: true); 
                    break;
                case "4":
                    Task_03_and_04(isTerminalStop: false);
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
            Thread generatorThread = new Thread(GenerateNumbers);
            Thread sumThread = new Thread(CalculateSums);
            Thread productThread = new Thread(CalculateProducts);

            sumThread.Start();
            productThread.Start();
            generatorThread.Start();

            generatorThread.Join();
            sumThread.Join();
            productThread.Join();

            Console.WriteLine("Все операции успешно завершены!");
        }
        static void GenerateNumbers()
        {
            Console.WriteLine("[Генератор] Начинаю генерацию пар чисел...");
            Random rand = new Random();
            using (StreamWriter writer = new(numbersFile))
            {
                for (int i = 0; i < 10; i++)
                {
                    int a = rand.Next(1, 50);
                    int b = rand.Next(1, 50);
                    writer.WriteLine($"{a} {b}");
                }
            }
            Console.WriteLine("[Генератор] Генерация завершена. Подаю сигнал.");

            generationComplete.Set();
        }
        static void CalculateSums()
        {
            Console.WriteLine("[Сумма] Ожидаю завершения генерации...");
            generationComplete.WaitOne();

            Console.WriteLine("[Сумма] Начинаю подсчёт сумм...");
            string[] lines = File.ReadAllLines(numbersFile);
            using (StreamWriter writer = new(sumsFile))
            {
                foreach (string line in lines)
                {
                    string[] parts = line.Split(' ');
                    int sum = int.Parse(parts[0])
                        + int.Parse(parts[1]);
                    writer.WriteLine($"{parts[0]} + {parts[1]} = {sum}");
                }
            }
            Console.WriteLine("[Сумма] Подсчёт завершён.");
        }
        static void CalculateProducts()
        {
            Console.WriteLine("[Произведение] Ожидаю завершения генерации...");
            generationComplete.WaitOne();

            Console.WriteLine("[Произведение] Начинаю подсчёт произведений...");
            string[] lines = File.ReadAllLines(numbersFile);
            using (StreamWriter writer =
                new(productsFile))
            {
                foreach (string line in lines)
                {
                    string[] parts = line.Split(' ');
                    int prod = int.Parse(parts[0])
                        * int.Parse(parts[1]);
                    writer.WriteLine($"{parts[0]} * {parts[1]} = {prod}");
                }
            }
            Console.WriteLine("[Произведение] Подсчёт завершён.");
        }

        static void Task_02()
        {
            dayIsOver = false;
            peopleAtStop = 0;

            Thread passengersThread = new(GeneratePassengers);
            Thread[] buses = new Thread[BUS_COUNT];

            for (int i = 0; i < BUS_COUNT; i++)
            {
                int busId = i + 1;
                buses[i] = new Thread(() => BusWorker(busId));
                buses[i].Start();
            }

            passengersThread.Start();

            Thread.Sleep(15000);
            dayIsOver = true;

            for (int i = 0; i < BUS_COUNT; i++)
            {
                passengersWaitingEvent.Set();
            }

            passengersThread.Join();
            foreach (var bus in buses) bus.Join();

            Console.WriteLine("Рабочий день окончен.");
        }
        static void GeneratePassengers()
        {
            Random rand = new();
            while (!dayIsOver)
            {
                Thread.Sleep(1500);
                if (dayIsOver) break;

                int newPeople = rand.Next(5, 16);
                lock (locker)
                {
                    peopleAtStop += newPeople;
                    Console.WriteLine($"[Остановка] Пришло {newPeople} чел. Всего ждут: {peopleAtStop}");
                }

                passengersWaitingEvent.Set();
            }
        }
        static void BusWorker(int busId)
        {
            Random rand = new(Guid.NewGuid().GetHashCode());
            while (!dayIsOver)
            {
                passengersWaitingEvent.WaitOne();
                if (dayIsOver) break;

                Thread.Sleep(rand.Next(1000, 2500));

                lock (locker)
                {
                    if (peopleAtStop > 0)
                    {
                        int boarded = Math.Min(peopleAtStop, BUS_CAPACITY);
                        peopleAtStop -= boarded;
                        Console.WriteLine($"---> [Автобус №{BUS_NUMBER} (борт #{busId})] Забрал {boarded}/{BUS_CAPACITY} пасс. Осталось ждать: {peopleAtStop}");

                        if (peopleAtStop > 0)
                        {
                            passengersWaitingEvent.Set();
                        }
                    }
                }

                Thread.Sleep(rand.Next(2000, 4000));
            }
        }

        static void Task_03_and_04(bool isTerminalStop)
        {
            dayIsOver = false;
            Thread passengersThread = new(GeneratePassengersMultiRoute);

            List<Thread> buses = [];
            foreach (int route in routes)
            {
                int capacity = route == 175 ? 25 : (route == 42 ? 20 : 30);
                buses.Add(new Thread(()
                    => RunBusMultiRoute(route, 1, capacity, isTerminalStop)));
                buses.Add(new Thread(() 
                    => RunBusMultiRoute(route, 2, capacity, isTerminalStop)));
            }
            passengersThread.Start();
            foreach (var bus in buses) bus.Start();

            Thread.Sleep(20000);
            dayIsOver = true;

            foreach (var route in routes)
            {
                routeEvents[route].Set();
                routeEvents[route].Set();
            }

            passengersThread.Join();
            foreach (var bus in buses) bus.Join();

            Console.WriteLine("Симуляция завершена.");
        }
        static void GeneratePassengersMultiRoute()
        {
            Random rand = new();
            while (!dayIsOver)
            {
                Thread.Sleep(1000);
                if (dayIsOver) break;

                int route = routes[rand.Next(routes.Length)];
                int count = rand.Next(3, 10);

                lock (locker)
                {
                    stopQueues[route] += count;
                    Console.WriteLine($"[Пассажиры] +{count} чел. на маршрут №{route}. " +
                        $"Очереди: {string.Join(", ", stopQueues.Select(kv => $"№{kv.Key}: {kv.Value}"))}");
                }

                routeEvents[route].Set();
            }
        }
        static void RunBusMultiRoute(int routeNumber, 
            int busId, int maxCapacity, bool isTerminalStop)
        {
            Random rand = new(Guid.NewGuid().GetHashCode());
            while (!dayIsOver)
            {
                routeEvents[routeNumber].WaitOne();
                if (dayIsOver) break;

                Thread.Sleep(rand.Next(1000, 2500));

                lock (locker)
                {
                    int waiting = stopQueues[routeNumber];
                    if (waiting > 0)
                    {
                        int onBoard = isTerminalStop ? 0 : 
                            rand.Next(0, maxCapacity);
                        int freeSeats = maxCapacity - onBoard;

                        int boarded = Math.Min(waiting, freeSeats);
                        stopQueues[routeNumber] -= boarded;
                        int totalInBus = onBoard + boarded;

                        string status = isTerminalStop
                            ? $"Село: {boarded}/{maxCapacity}"
                            : $"Было: {onBoard}, село: {boarded}, стало: {totalInBus}/{maxCapacity}";

                        Console.WriteLine($"---> [Автобус №{routeNumber} (борт #{busId})] {status}. Осталось ждать №{routeNumber}: {stopQueues[routeNumber]}");
                        
                        if (stopQueues[routeNumber] > 0)
                        {
                            routeEvents[routeNumber].Set();
                        }
                    }
                }

                Thread.Sleep(rand.Next(2500, 4500));
            }
        }
    }
}