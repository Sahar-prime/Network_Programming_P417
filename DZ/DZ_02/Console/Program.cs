using System.Diagnostics;

namespace DZ_02
{
    internal class Programm
    {
        static void Main()
        {
            Console.WriteLine("Введите номер задания для исполнения: ");
            string? choice = Console.ReadLine();
            switch (int.Parse(choice))
            {
                case 1:
                    Task_1();
                    break;
                case 2:
                    Task_2();
                    break;
                case 3:
                    Task_3();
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
            Console.WriteLine("Запуск дочернего процесса...");

            using Process process = new Process();
            process.StartInfo.FileName = "notepad.exe";

            process.Start();
            Console.WriteLine("Ожидание завершения дочернего процесса...");

            process.WaitForExit();

            Console.WriteLine($"Процесс завершён. Код завершения: {process.ExitCode}");

        }
        static void Task_2() 
        {
            using Process process = new Process();
            process.StartInfo.FileName = "notepad.exe";
            process.Start();

            Console.WriteLine("Дочерний процесс запущен.");
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1 - Ожидать завершения процесса");
            Console.WriteLine("2 - Принудительно завершить процесс");
            Console.Write("Ваш выбор: ");

            string? choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.WriteLine("Ожидание...");
                process.WaitForExit();
                Console.
                    WriteLine($"Процесс завершён. Код завершения: {process.ExitCode}");
            }
            else if (choice == "2")
            {
                if (!process.HasExited)
                {
                    process.Kill();
                    process.WaitForExit();
                    Console.WriteLine("Процесс был принудительно завершён.");
                }
                else
                {
                    Console.WriteLine("Процесс уже успел завершиться самостоятельно.");
                }
            }
            else
            {
                Console.WriteLine("Неверный ввод.");
            }

        }
        static void Task_3() 
        {
            string childExePath = @"G:\P417\Network_Programming_Main\Network_Programming_P417\DZ\DZ_02\Console_Task_3\bin\Debug\net11.0\Console_Task_3";

            using Process process = new Process();
            process.StartInfo.FileName = childExePath;

            process.StartInfo.ArgumentList.Add("7");
            process.StartInfo.ArgumentList.Add("3");
            process.StartInfo.ArgumentList.Add("+");

            process.Start();
            process.WaitForExit();

        }
        static void Task_4() 
        {
            string childExePath = @"G:\P417\Network_Programming_Main\Network_Programming_P417\DZ\DZ_02\Console_Task_4\bin\Debug\net11.0\Console_Task_4";
            string targetFile = Path.Combine(Environment.
                        GetFolderPath(Environment.SpecialFolder.Desktop), "ttt.txt");
            string wordToFind = "Hi";

            using Process process = new Process();
            process.StartInfo.FileName = childExePath;

            process.StartInfo.ArgumentList.Add(targetFile);
            process.StartInfo.ArgumentList.Add(wordToFind);

            process.Start();
            process.WaitForExit();

        }
    }
}