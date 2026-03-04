// See https://aka.ms/new-console-template for more information

using Humanizer;

Console.WriteLine("Quantities:");
HumanizeQuantities();

Console.WriteLine("\nDate/Time Manipulation:");
HumanizeDates();

static void HumanizeQuantities()
{
    Console.WriteLine("case".ToQuantity(0));
    Console.WriteLine("case".ToQuantity(1));
    Console.WriteLine("case".ToQuantity(5));
}

static void HumanizeDates()
{
    Console.WriteLine(DateTime.UtcNow.AddHours(-24).Humanize());
    Console.WriteLine(DateTime.UtcNow.AddHours(-2).Humanize());
    Console.WriteLine(TimeSpan.FromDays(1).Humanize());
    Console.WriteLine(TimeSpan.FromDays(16).Humanize());
}



string englishStringHeader = "View English output:";
string russianStringHeader = "Посмотреть русский вывод:";

string projectName = "ACME";

string russianMessage = "\u041f\u043e\u0441\u043c\u043e\u0442\u0440\u0435\u0442\u044c \u0440\u0443\u0441\u0441\u043a\u0438\u0439 \u0432\u044b\u0432\u043e\u0434";

Console.WriteLine($@"{englishStringHeader}:
    C:\Exercise\{projectName}\data.txt");
Console.Write($@"   C:\Exercise\{projectName}\data.txt");
Console.Write($@"c:\Exercise\{russianMessage}\ru-RU\data.txt");

Console.Write($"{russianMessage}:\n\t");
Console.WriteLine($@"c:\Execersice\{projectName}\ru-Ru\data.txt");
