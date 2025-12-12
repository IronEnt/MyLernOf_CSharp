// Задание: Напишите алгоритм для нахождения среднего арифметического.
int[] numbers = {1, 17, 56, 42, 100, 10, 43, 78};

decimal average;
int sum = 0;

for (int i = 0; i < numbers.Length; i++)
{
    sum = numbers[i] + sum;
}

average = sum / numbers.Length;
Console.WriteLine($"Среднее арифмитическое - {average}");