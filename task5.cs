Console.Write("Введите температуру: ");
double temp = double.Parse(Console.ReadLine());
Console.WriteLine("1 - Фаренгейт - Цельсий");
Console.WriteLine("2 - Цельсий - Фаренгейт");
Console.Write("Выберите действие: ");
int choice = int.Parse(Console.ReadLine());
if (choice == 1)
{
    double celsius = (temp - 32) * 5 / 9;
    Console.WriteLine($"Температура в Цельсиях: {celsius}");
}
else if (choice == 2)
{
    double fahrenheit = temp * 9 / 5 + 32;
    Console.WriteLine($"Температура в Фаренгейтах: {fahrenheit}");
}
else
{
    Console.WriteLine("Неверный выбор.");
}