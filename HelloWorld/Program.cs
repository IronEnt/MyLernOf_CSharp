using System.Linq;

bool exit = false;
List<Friend> friends = new List<Friend>();
while (exit == false)
{
    Console.WriteLine("Добро пожаловать в консольное приложение учета друзей, выбирите функцию (напишите цифру)\n" +
        "1. Добавить друзей\n" +
        "2. Поиск самого страшего и младшего друга\n" +
        "3. Средний возраст всех друзей\n" +
        "4. Выведение друзей старше определенного возраста\n" +
        "5. Выйти\n");
    string rawCommand = Console.ReadLine();
    if (!int.TryParse(rawCommand, out int command))
    {
        Console.WriteLine("Вы написали некоректную комманду");
        continue;
    }
    switch(command)
    {
        case 1:
            Console.Write("Сколько вы хотите иметь друзей? напишите цифру: ");
            string rawCount = Console.ReadLine();
            if (!int.TryParse(rawCount, out int friendsCount))
            {
                Console.WriteLine("Вы ввели не число, попробуйте еще раз");
                continue;
            }
            for (int i = 0; i <= friendsCount - 1; i++)
            {
                Console.Write("теперь введите имя друга: ");
                Friend friend = new Friend();
                friend.name = Console.ReadLine();
                Console.Write("теперь введите возраст друга: ");
                string rawAge = Console.ReadLine();
                if (!int.TryParse(rawAge, out int trueAge))
                {
                    Console.WriteLine("Серьезная ошибка - вы ввели не число в возраст друга, критическая ошибка");
                    continue;
                }
                friend.age = trueAge;
                friends.Add(friend);
            }
            for (int i = 0; i <= friends.Count - 1; i++)
            {

                Console.WriteLine($"{i + 1}. Имя - {friends[i].name} Возраст - {friends[i].age}");
            }
            break;
        case 2:
            var max = friends.OrderByDescending(f => f.age).First();
            var min = friends.OrderBy(f => f.age).First();
            Console.WriteLine($"Самый старший друг: {max.name} с возрастом {max.age}\n" +
                $"Самый младший: {min.name} с возрастом {min.age}\n");
            break;
        case 3:
            if (friends.Count == 0)
            {
                Console.WriteLine("В масиве друзей нет ни одного друга!");
                break;
            }
            else
            {
                var mid = friends.Average(n => n.age);
                Console.WriteLine($"Средний возраст ваших дурзей: {mid}");
            }
            break;
        case 4:
            Console.WriteLine("Напишите старше какого возраста вы ищите друзей: ");
            string rawNumber = Console.ReadLine();
            if (!int.TryParse (rawNumber, out int countFriends)) { Console.WriteLine("Вы написали не цифру"); break; }
            
            var filtr = friends.Where(n => n.age > countFriends).ToList();
            foreach (var friend in filtr)
            {
                Console.WriteLine($"Имя - {friend.name} Возраст - {friend.age}");
            }
            break;
    }
    
}

public class Friend
{
    public string name;
    public int age;
}