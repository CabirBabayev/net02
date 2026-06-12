Console.Write("Введите шестизначное число: ");
int number = int.Parse(Console.ReadLine());
if (number < 100000 || number > 999999)
{
    Console.WriteLine("Ошибка! Нужно ввести шестизначное число.");
    return;
}
Console.Write("Введите первый разряд: ");
int pos1 = int.Parse(Console.ReadLine());
Console.Write("Введите второй разряд: ");
int pos2 = int.Parse(Console.ReadLine());
int[] digits = new int[6];
digits[0] = number / 100000;
digits[1] = number / 10000 % 10;
digits[2] = number / 1000 % 10;
digits[3] = number / 100 % 10;
digits[4] = number / 10 % 10;
digits[5] = number % 10;
int temp = digits[pos1 - 1];
digits[pos1 - 1] = digits[pos2 - 1];
digits[pos2 - 1] = temp;
int result = digits[0] * 100000 + digits[1] * 10000 + digits[2] * 1000 + digits[3] * 100 + digits[4] * 10 + digits[5];
Console.WriteLine($"Результат: {result}");