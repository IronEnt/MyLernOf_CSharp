//Создайте систему для управления студентами университета.
bool quiet = false;
Console.WriteLine("Добро пожаловать в систему по управлению студентами");
List<Student> Students = new List<Student>();
while (quiet == false)
{
    Console.WriteLine("========================== \n" +
        "1. Добавить студента \n" +
        "2. Удалить студента \n" +
        "3. Вывести всех студентов \n" +
        "4. Выйти из программы \n" +
        "5. Добавить оценку студенту \n");
    Console.WriteLine("Введите цифру нужной комманды:");
    int command = int.Parse(Console.ReadLine());
    if (command == 0)
    {
        Console.WriteLine("Вы ввели 0 или не ввели команду");
    }
    else if (command == 1)
    {
        Console.WriteLine("Введите Имя студента: ");
        Student student = new Student();
        student.name = Console.ReadLine();
        Console.WriteLine("Введите полный возраст студента: ");
        student.age = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите курс студента (цифрой): ");
        student.course = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите оценки студента");
        student.mark = int.Parse(Console.ReadLine());
        Students.Add(student);
        Console.WriteLine("Вы успешно добавили студента!");
    }
    else if (command == 2)
    {

        Console.WriteLine("Какого студента вы хотите удалить?");
        for (int i = 0; i < Students.Count; i++)
        {
            Console.WriteLine($"{i}. Имя: {Students[i].name} " +
                $"Возраст: {Students[i].age} " +
                $"Курс: {Students[i].course} " +
                $"Оценки: {Students[i].mark} ");
        }
        Console.WriteLine("Напиши цифру: ");
        int num = int.Parse(Console.ReadLine());
        Students.RemoveAt(num);
        Console.WriteLine($"Студент под номером {num} был удален");
    }
    else if (command == 3)
    {
        Console.WriteLine("Вот список всех студентов: ");
        for (int i = 0; i <= Students.Count -1; i++)
        {
            Console.WriteLine($"{i}. Имя: {Students[i].name} " +
                $"Возраст: {Students[i].age} " +
                $"Курс: {Students[i].course} " +
                $"Оценки: {Students[i].mark} ");
        }
    }
    else if (command == 5)
    {
        if (Students.Count > 0)
        {
            Console.WriteLine("================= \n Какому студенту вы хотите добавить оценку? (введите цифру)");
            for (int i = 0; i <= Students.Count - 1; i++)
            {
                Console.WriteLine($"{i}. Имя: {Students[i].name} " +
                    $"Возраст: {Students[i].age} " +
                    $"Курс: {Students[i].course} " +
                    $"Оценки: {Students[i].mark} ");
            }
            int studentId = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите какие оценки нужно добавит  (писать цифры нужно слитно): ");
            int newMark = int.Parse(Console.ReadLine());
            Students[studentId].mark = newMark;
            Console.WriteLine($"Вы успешно добавили студенту {studentId} оценки {newMark}");
        }
        else
        {
            Console.WriteLine("В БД нет ни одного студента!");
        }
        
    }
    else if (command == 4)
    {
        Console.WriteLine("Досвидание");
        break;
    }
    else 
    {
        Console.WriteLine("Вы ввели несуществующую команду, введите цифру нужной комманды");
    }
}

public class Student
{
    public string name;
    public int age;
    public int course;
    public int mark; 
}