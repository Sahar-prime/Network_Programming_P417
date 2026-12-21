if (args.Length < 3)
{
    Console.WriteLine("Ошибка: передано недостаточно аргументов.");
    return;
}

Console.WriteLine($"Полученные аргументы: {args[0]}, {args[1]}, {args[2]}");

if (!double.TryParse(args[0], out double num1) 
    || !double.TryParse(args[1], out double num2))
{
    Console.WriteLine("Ошибка: первые два аргумента должны быть числами.");
    return;
}

string operation = args[2];
double result = 0;

switch (operation)
{
    case "+": result = num1 + num2; break;
    case "-": result = num1 - num2; break;
    case "*": result = num1 * num2; break;
    case "/":
        if (num2 == 0)
        {
            Console.WriteLine("Ошибка: деление на ноль.");
            return;
        }
        result = num1 / num2;
        break;
    default:
        Console.WriteLine("Неизвестная операция.");
        return;
}

Console.WriteLine($"Результат: {result}");
