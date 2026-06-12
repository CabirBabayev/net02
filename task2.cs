Console.Write("Введите число: ");
double number = double.Parse(Console.ReadLine());
Console.Write("Введите процент: ");
double percent = double.Parse(Console.ReadLine());
double result = number * percent / 100;
Console.WriteLine($"{percent}% от {number} = {result}");