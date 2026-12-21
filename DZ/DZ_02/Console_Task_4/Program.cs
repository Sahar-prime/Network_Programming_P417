using System.Text.RegularExpressions;

if (args.Length < 2)
{
    Console.WriteLine("Ошибка: укажите путь к файлу и слово для поиска.");
    return;
}

string filePath = args[0];
string searchWord = args[1];

if (!File.Exists(filePath))
{
    Console.WriteLine($"Файл не найден: {filePath}");
    return;
}

string text = File.ReadAllText(filePath);

string pattern = $@"\b{Regex.Escape(searchWord)}\b";
int count = Regex.Matches(text, pattern, RegexOptions.IgnoreCase).Count;

Console.WriteLine($"Слово \"{searchWord}\" встречается в файле {count} раз(а).");
