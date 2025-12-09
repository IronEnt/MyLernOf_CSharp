bool corect = true;
int now = DateTime.Now.Year;
while (corect == true)
{
    Console.Write("Напишите ваше имя: ");
    string name = Console.ReadLine();
    Console.Write("Напишите год вашего рождения: ");
    string inputYear = Console.ReadLine();
    if (int.TryParse(inputYear, out int userYear))
    {
        if (userYear <= 1900 || userYear >= now + 1)
        {
            Console.WriteLine("Неверный год рождения. Попробуйте снова.");
            continue;
        }
    }
    int age = CalculateYears(userYear);
    if (age == -1)
    {
        continue;
    }
    else
    {
        Console.WriteLine($"Здравствуйте {name} вам {age}");
        break;
    }
}
int CalculateYears(int birthYear)
{
    int result = now - birthYear;
    if (result < 0 || result >= 120)
    {
        Console.WriteLine("Проверьте правильность введенных данных");
        return -1;
    }
    else
    {
        return result;
    }
}
