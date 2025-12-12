// Задание Алгоритм нахождения максимума/минимума в массиве:
int[] numbers = { 10, 25, 1, 88, 56, 42, 33, 74, 15, 18, 20 };
int max = numbers[0];
int min = numbers[0];

for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] > max)
    {
        max = numbers[i];
    }
    if (numbers[i] < min)
    {
        min = numbers[i];
    }
}

Console.WriteLine($"Максимальное число - {max} Минимальное - {min}");
