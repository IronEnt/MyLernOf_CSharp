List<Book> books = new List<Book>
{
    new Book
    {
        Id = "book",
        Title = "Война и мир",
        Year = 1869,
        IsAvailable = true,
        Author = "Лев Толстой",
        ISBN = 978517120,
        PageCount = 1225
    },
    new Book
    {
        Id = "book",
        Title = "Преступление и наказание",
        Year = 1866,
        IsAvailable = false,
        Author = "Фёдор Достоевский",
        ISBN = 97851708,
        PageCount = 608
    },
    new Book
    {
        Id = "book",
        Title = "Мастер и Маргарита",
        Year = 1967,
        IsAvailable = true,
        Author = "Михаил Булгаков",
        ISBN = 978517099,
        PageCount = 480
    }
};
List<Magazine> magazines = new List<Magazine>
{
    new Magazine
    {
        Id = "magazine",
        Title = "National Geographic",
        Year = 2024,
        IsAvailable = true,
        Issue = "Январь 2024",
        Publisher = "National Geographic Society"
    },
    new Magazine
    {
        Id = "magazine",
        Title = "Forbes",
        Year = 2023,
        IsAvailable = false,
        Issue = "Декабрь 2023",
        Publisher = "Forbes Media"
    },
    new Magazine
    {
        Id = "magazine",
        Title = "Космополитан",
        Year = 2024,
        IsAvailable = true,
        Issue = "Февраль 2024",
        Publisher = "Hearst Communications"
    }
};
List<DVD> dvds = new List<DVD>
{
    new DVD
    {
        Id = "dvd",
        Title = "Начало",
        Year = 2010,
        IsAvailable = true,
        Director = "Кристофер Нолан",
        Duration = 2.28,
        FilmGenre = "фантастика"
    },
    new DVD
    {
        Id = "dvd",
        Title = "Крестный отец",
        Year = 1972,
        IsAvailable = false,
        Director = "Фрэнсис Форд Коппола",
        Duration = 2.55,
        FilmGenre = "криминал"
    },
    new DVD
    {
        Id = "dvd",
        Title = "Побег из Шоушенка",
        Year = 1994,
        IsAvailable = true,
        Director = "Фрэнк Дарабонт",
        Duration = 2.22,
        FilmGenre = "драма"
    }
};
while (true)
{
    Console.WriteLine("Добро пожаловать в нашу библиотеку, выбирете нужную команду: \n" +
        "1. Добавить/удалить предмет из библиотеки \n" +
        "2. Поиск по названию и автору \n" +
        "3. Показать все доступные предметы \n" +
        "4. Выдать/вернуть предмет \n" +
        "5. Выйти \n" +
        "-----------------------------");
    Console.WriteLine("Напишите цифру:");
    int a = int.Parse(Console.ReadLine());
    if (a == 1)
    {
        Console.WriteLine("Добавить(1) Удалить(2) предмет:");
        int b = int.Parse(Console.ReadLine());
        if (b == 1)
        {
            Console.WriteLine("Введите тип предмета \n" +
                "1. Книга \n" +
                "2. Журнал \n" +
                "3. Диск \n" +
                "Введите цифру:");
            int c = int.Parse(Console.ReadLine());
            if (c == 1)
            {
                Book book = new Book();
                book.Id = "book";
                Console.WriteLine("Напишите Название книги: ");
                book.Title = Console.ReadLine();
                Console.WriteLine("Напишите Автора Книги: ");
                book.Author = Console.ReadLine();
                Console.WriteLine("Год выпуска книги: ");
                book.Year = int.Parse(Console.ReadLine());
                Console.WriteLine("Уникальный номер (ISBN): ");
                book.ISBN = int.Parse(Console.ReadLine());
                Console.WriteLine("Колличество страниц книги: ");
                book.PageCount = int.Parse(Console.ReadLine());
                Console.WriteLine("Книга есть в наличие? (да/нет): ");
                string d = Console.ReadLine();
                if (d == "да")
                {
                    book.IsAvailable = true;
                }
                else if (d == "нет")
                {
                    book.IsAvailable = false;
                }
                books.Add(book);
                Console.WriteLine("Новая книга добавлена в каталог библиотеки!");
            }
            else if (c == 2)
            {
                Magazine magazine = new Magazine();
                magazine.Id = "magazine";
                Console.WriteLine("Напишите Название журнала: ");
                magazine.Title = Console.ReadLine();
                Console.WriteLine("Напишите издателя журнала: ");
                magazine.Issue = Console.ReadLine();
                Console.WriteLine("Год выпуска журнала: ");
                magazine.Year = int.Parse(Console.ReadLine());
                Console.WriteLine("Кто публицист этого журнала?: ");
                magazine.Publisher = Console.ReadLine();
                Console.WriteLine("Журнал есть в наличие? (да/нет): ");
                string d = Console.ReadLine();
                if (d == "да")
                {
                    magazine.IsAvailable = true;
                }
                else if (d == "нет")
                {
                    magazine.IsAvailable = false;
                }
                magazines.Add(magazine);
                Console.WriteLine("Новый журнал добавлен в каталог библиотеки!");
            }
            else if (c == 3)
            {
                DVD dvd = new DVD();
                dvd.Id = "dvd";
                Console.WriteLine("Напишите Название диска: ");
                dvd.Title = Console.ReadLine();
                Console.WriteLine("Напишите Режисер диска: ");
                dvd.Director = Console.ReadLine();
                Console.WriteLine("Год выпуска диска: ");
                dvd.Year = int.Parse(Console.ReadLine());
                Console.WriteLine("Сколько длится фильм?: ");
                dvd.Duration = double.Parse(Console.ReadLine());
                Console.WriteLine("Диск есть в наличие? (да/нет): ");
                string d = Console.ReadLine();
                if (d == "да")
                {
                    dvd.IsAvailable = true;
                }
                else if (d == "нет")
                {
                    dvd.IsAvailable = false;
                }
                dvds.Add(dvd);
                Console.WriteLine("Новый диск добавлен в каталог библиотеки!");
            }
            else
            {
                Console.WriteLine("Неизвестная команда");
            }
        }
        else if (b == 2)
        {
            Console.WriteLine("Напишите тип предмета, который вы хотите удалить из библиотеки(book/magazine/dvd): ");
            string c = Console.ReadLine();
            if (c == "book")
            {
                Console.WriteLine("Введите название книги для удаления: ");
                string d = Console.ReadLine();
                RemoveItem(c, d);
            }
            else if (c == "magazine")
            {
                Console.WriteLine("Введите название журнала для удаления: ");
                string d = Console.ReadLine();
                RemoveItem(c, d);
            }
            else if (c == "dvd")
            {
                Console.WriteLine("Введите название диска для удаления: ");
                string d = Console.ReadLine();
                RemoveItem(c, d);
            }
            else
            {
                Console.WriteLine("Вы ввели что-то не то");
            }
            void RemoveItem(string id, string title)
            {
                if (id == "book")
                {
                    Book ItemForRemove = books.FirstOrDefault(book => book.Title.Equals(title));
                    if (ItemForRemove != null)
                    {
                        books.Remove(ItemForRemove);
                        Console.WriteLine("Книга упешно удалена из библиотеки \n" +
                            "");
                    }
                    else
                    {
                        Console.WriteLine($"По такому названию - {title} в {id} ничего не найдено\n" +
                            "");
                    }
                }
                else if (id == "magazine")
                {
                    Magazine ItemForRemove = magazines.FirstOrDefault(magazine => magazine.Title.Equals(title));
                    if (ItemForRemove != null)
                    {
                        magazines.Remove(ItemForRemove);
                        Console.WriteLine("Журнал упешно удален из библиотеки \n" +
                            "");
                    }
                    else
                    {
                        Console.WriteLine($"По такому названию - {title} в {id} ничего не найдено \n" +
                            "");
                    }
                }
                else if (id == "dvd")
                {
                    DVD ItemForRemove = dvds.FirstOrDefault(dvd => dvd.Title.Equals(title));
                    if (ItemForRemove != null)
                    {
                        dvds.Remove(ItemForRemove);
                        Console.WriteLine("Диск упешно удален из библиотеки \n" +
                            "");
                    }
                    else
                    {
                        Console.WriteLine($"По такому названию - {title} в {id} ничего не найдено \n" +
                            "");
                    }
                }
            }
        }
        else
        {
            Console.WriteLine("Неизвестная команда");
        }
    }
    else if (a == 2)
    {
        Console.WriteLine("Напишите название того, что вы хотите найти: ");
        string something = Console.ReadLine();
        Book ItemForSearch = books.FirstOrDefault(book => book.Title.Equals(something));
        Magazine ItemForSearch2 = magazines.FirstOrDefault(magazine => magazine.Title.Equals(something));
        DVD ItemForSearch3 = dvds.FirstOrDefault(dvd => dvd.Title.Equals(something));
        if (ItemForSearch != null)
        {
            Console.WriteLine($"С таким названием есть книга: \n" +
                $"Название: {ItemForSearch.Title} \n" +
                $"Автор: {ItemForSearch.Author} \n" +
                $"Уникальный номер: {ItemForSearch.ISBN} \n" +
                $"наличие: {ItemForSearch.IsAvailable} \n" +
                $"кол-во страниц: {ItemForSearch.PageCount}  \n" +
                $"Год выпуска: {ItemForSearch.Year} \n");

        }
        else if (ItemForSearch2 != null)
        {
            Console.WriteLine($"С таким названием есть журнал: \n" +
                $"Название: {ItemForSearch2.Title} \n" +
                $"Публицист: {ItemForSearch2.Publisher} \n" +
                $"Издатель: {ItemForSearch2.Issue} \n" +
                $"Наличие: {ItemForSearch2.IsAvailable} \n" +
                $"Год выпуска: {ItemForSearch2.Year} \n");
        }
        else if (ItemForSearch3 != null)
        {
            Console.WriteLine($"С таким названием есть диск: {ItemForSearch3}");
        }
        else
        {
            Console.WriteLine("Ничего не найдено");
        }
    }
    else if (a == 3)
    {
        Console.WriteLine("Список всех книг: \n" +
                $" ");
        for (int i = 0; i <= books.Count - 1; i++)
        {
            if (books[i].IsAvailable == true)
            {
                Console.WriteLine($"Название: {books[i].Title} \n" +
                $"Год издания: {books[i].Year} \n" +
                $"Наличие: {books[i].IsAvailable} \n" +
                $"Автор: {books[i].Author} \n" +
                $"isbn: {books[i].ISBN} \n" +
                $"Кол-во страниц: {books[i].PageCount} \n" +
                $" ");
            }
        }
        Console.WriteLine("--------------------");
        Console.WriteLine("Список всех доступных журналов: \n" +
                $" ");
        for (int i = 0; i <= magazines.Count - 1; i++)
        {
            if (magazines[i].IsAvailable == true)
            {
                Console.WriteLine($"Название: {magazines[i].Title} \n" +
               $"Год издания: {magazines[i].Year} \n" +
               $"Наличие: {magazines[i].IsAvailable} \n" +
               $"Издатель: {magazines[i].Issue} \n" +
               $"Публицист: {magazines[i].Publisher} \n" +
               $" ");
            }
        }
        Console.WriteLine("--------------------");
        Console.WriteLine("Список всех доступных дисков: \n" +
                $" ");
        for (int i = 0; i <= dvds.Count - 1; i++)
        {
            if (dvds[i].IsAvailable == true)
            {
                Console.WriteLine($"Название: {dvds[i].Title} \n" +
                                $"Год издания: {dvds[i].Year} \n" +
                                $"Наличие: {dvds[i].IsAvailable} \n" +
                                $"Режисер: {dvds[i].Director} \n" +
                                $"Длительность: {dvds[i].Duration} \n" +
                                $"Жанр фильма: {dvds[i].FilmGenre} \n" +
                                $" ");
            }
        }
    }
    else if (a == 4)
    {
        Console.WriteLine("Что вы хотите сделать? (1)Получить/(2)Вернуть предмет в библиотеку");
        int comm = int.Parse(Console.ReadLine());
        if (comm == 1)
        {
            Console.WriteLine("Введите тип предмета \n" +
                "1. Книга \n" +
                "2. Журнал \n" +
                "3. Диск \n" +
                "Введите цифру:");
            int c = int.Parse(Console.ReadLine());
            if (c == 1)
            {
                Console.WriteLine("Напиши название книги, которую хотите получить.");
                string nameOfBook = Console.ReadLine();
                Book searcingOfBook = books.FirstOrDefault(book => book.Title.Equals(nameOfBook));
                if (searcingOfBook != null)
                {
                    Book isValid = books.FirstOrDefault(book => book.IsAvailable == true);
                    if (isValid != null)
                    {
                        searcingOfBook.IsAvailable = false;
                        Console.WriteLine("Вот ваша книги, приятного чтения");
                    }
                }
            }
            else if (c == 2)
            {

            }
            else if (c == 3)
            {

            }
            else
            {
                Console.WriteLine("Вы ввели что-то не то. Попробуйте еще раз");
            }
        }
        else if (comm == 2)
        {

        }
        else
        {
            Console.WriteLine("Вы ввели не 1 и не 2, попробуйте еще раз");
        }
    }
    else if (a == 5)
    {
        Console.WriteLine("До свидание");
        break;
    }
    else
    {
        Console.WriteLine("\n" +
            "----------------------------- \n" +
            "неизвестная команда, попробуйте еще раз \n" +
            "----------------------------- \n" +
            "\n");
    }
}

public abstract class LibraryItem
{
    public string Id { get; set; }
    public string Title { get; set; }
    public int Year { get; set; }
    public bool IsAvailable { get; set; }

    public abstract string DisplayInfo();
    public abstract string Borrow();
}

public class Book : LibraryItem
{
    public string Author { get; set; }
    public int ISBN { get; set; }
    public int PageCount { get; set; }

    public override string DisplayInfo()
    {
        return $"Вот вся информация о Книге: \n" +
          $"Автор: {Author} \n" +
          $"Название: {Title}\n" +
          $"Год выпуска: {Year} \n" +
          $"Уникальный номер: {ISBN} \n" +
          $"Количество страниц: {PageCount} \n" +
          $"Есть в наличии - {IsAvailable}";
    }

    public override string Borrow()
    {
        if (IsAvailable == true)
        {
            return "Вы получили книгу!";
        }
        else
        {
            return "Этой книги сейчас нет в наличие";
        }
    }
}

public class Magazine : LibraryItem
{
    public string Issue { get; set; }
    public string Publisher { get; set; }

    public override string DisplayInfo()
    {
        return "Вот информация о этом журнале:" +
            $"Название: {Title}\n" +
            $"Год выпуска: {Year} \n" +
            $"Издатель: {Issue}\n" +
            $"Публицист: {Publisher}\n" +
            $"Есть в наличие - {IsAvailable}";
    }
    public override string Borrow()
    {
        if (IsAvailable == true)
        {
            return "Вы получили журнал!";
        }
        else
        {
            return "Этого журнала сейчас нет в наличие";
        }
    }
}

public class DVD : LibraryItem
{
    public string Director { get; set; }
    public double Duration { get; set; }
    public string FilmGenre { get; set; }

    public override string DisplayInfo()
    {
        return $"Информация о диске: \n" +
            $"Название: {Title}\n" +
            $"Год выпуска: {Year} \n" +
            $"Режисер: {Director}\n" +
            $"Длительность: {Duration}\n" +
            $"Жанр: {FilmGenre}" +
            $"Есть в наличие - {IsAvailable}";
    }
    public override string Borrow()
    {
        if (IsAvailable == true)
        {
            return "Вы получили диск, приятного просмотра!";
        }
        else
        {
            return "В данный момент диска нет в наличие";
        }
    }
}