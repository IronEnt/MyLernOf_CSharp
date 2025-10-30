Random random = new Random();
int[] arr = Enumerable.Range(1, 100).ToArray();
int number = random.Next(arr.Length);

while (true)
{
    Console.WriteLine("Угадай число, которое загадал компьютер! напиши число от 1 до 100");
    int player = int.Parse(Console.ReadLine());

    if (player > number)
    {
        Console.WriteLine("Загаданное число меньше");
    }
    else if (player < number)
    {
        Console.WriteLine("Загаданное число больше");
    }
    else
    {
        Console.WriteLine($"Вы угадали, было загадано чилсо {number}");
        break;
    }
}