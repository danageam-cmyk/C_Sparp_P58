using System;
using System.Collections.Generic;
using System.Text;
using TicTacToe;
using Morse;
using Library.Books;
using Library.Members;
using Library.Operations;

namespace C_Sharp_P58.Types
{
    internal class Homework4
    {
        public void Start()
        {
            Task1();
            //Task2();
            //Task3();
            //Task4();
            //Task5();
            //Task6();
        }

        #region Завдання 1

        private void Task1()
        {
            Game game = new();
            game.Play(true);
        }

        #endregion

        #region Завдання 2

        private void Task2()
        {
            Console.WriteLine("1 - гра з комп'ютером");
            Console.WriteLine("2 - гра з іншим гравцем");
            Console.Write("Ваш вибір: ");
            string? choice = Console.ReadLine();

            Game game = new();
            if (choice == "1")
            {
                game.Play(true);
            }
            else if (choice == "2")
            {
                game.Play(false);
            }
            else
            {
                Console.WriteLine("Невірний вибір");
            }
        }

        #endregion

        #region Завдання 3

        private void Task3()
        {
            Console.Write("Введіть текст (латиницею): ");
            string text = Console.ReadLine() ?? "";

            MorseCode morse = new();
            Console.WriteLine(morse.ToMorse(text));
        }

        #endregion

        #region Завдання 4

        private void Task4()
        {
            Console.WriteLine("1 - текст у азбуку Морзе");
            Console.WriteLine("2 - азбука Морзе у текст");
            Console.Write("Ваш вибір: ");
            string? choice = Console.ReadLine();

            MorseCode morse = new();
            if (choice == "1")
            {
                Console.Write("Введіть текст (латиницею): ");
                string text = Console.ReadLine() ?? "";
                Console.WriteLine(morse.ToMorse(text));
            }
            else if (choice == "2")
            {
                Console.WriteLine("Літери розділяйте пробілом, слова - символом /");
                Console.Write("Введіть код Морзе: ");
                string code = Console.ReadLine() ?? "";
                Console.WriteLine(morse.FromMorse(code));
            }
            else
            {
                Console.WriteLine("Невірний вибір");
            }
        }

        #endregion

        #region Завдання 5

        private void Task5()
        {
            LibraryService service = new();
            service.AddBook(new Book("Кобзар", "Тарас Шевченко", "Поезія"));
            service.AddBook(new Book("Лісова пісня", "Леся Українка", "Драма"));
            service.AddBook(new Book("Тіні забутих предків", "Михайло Коцюбинський", "Повість"));
            service.AddMember(new Member("Іван Петренко", 1001));
            service.AddMember(new Member("Олена Коваль", 1002));

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1 - додати книгу");
                Console.WriteLine("2 - додати читача");
                Console.WriteLine("3 - взяти книгу");
                Console.WriteLine("4 - повернути книгу");
                Console.WriteLine("5 - показати книги");
                Console.WriteLine("6 - показати читачів");
                Console.WriteLine("0 - вихід");
                Console.Write("Ваш вибір: ");

                try
                {
                    int choice = Convert.ToInt32(Console.ReadLine());
                    if (choice == 0)
                    {
                        break;
                    }

                    if (choice == 1)
                    {
                        Console.Write("Назва: ");
                        string title = Console.ReadLine() ?? "";
                        Console.Write("Автор: ");
                        string author = Console.ReadLine() ?? "";
                        Console.Write("Жанр: ");
                        string genre = Console.ReadLine() ?? "";
                        service.AddBook(new Book(title, author, genre));
                        Console.WriteLine("Книгу додано");
                    }
                    else if (choice == 2)
                    {
                        Console.Write("Ім'я: ");
                        string name = Console.ReadLine() ?? "";
                        Console.Write("Номер квитка: ");
                        int card = Convert.ToInt32(Console.ReadLine());
                        service.AddMember(new Member(name, card));
                        Console.WriteLine("Читача додано");
                    }
                    else if (choice == 3)
                    {
                        Console.Write("Номер квитка: ");
                        int card = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Назва книги: ");
                        string title = Console.ReadLine() ?? "";
                        service.BorrowBook(card, title);
                        Console.WriteLine("Книгу видано");
                    }
                    else if (choice == 4)
                    {
                        Console.Write("Номер квитка: ");
                        int card = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Назва книги: ");
                        string title = Console.ReadLine() ?? "";
                        service.ReturnBook(card, title);
                        Console.WriteLine("Книгу повернено");
                    }
                    else if (choice == 5)
                    {
                        service.ShowBooks();
                    }
                    else if (choice == 6)
                    {
                        service.ShowMembers();
                    }
                    else
                    {
                        Console.WriteLine("Невірний вибір");
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Помилка: некоректне число");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Помилка: занадто велике число");
                }
            }
        }

        #endregion

        #region Завдання 6

        private void Task6()
        {
            ToDo.TaskManager manager = new();
            manager.Add(new ToDo.Task("Купити продукти", "Молоко, хліб, яйця"));
            manager.Add(new ToDo.Task("Зробити домашнє завдання", "Вивчити простори імен"));
            manager.Add(new ToDo.Task("Записатися до лікаря", "Подзвонити в поліклініку"));

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1 - додати завдання");
                Console.WriteLine("2 - змінити статус завдання");
                Console.WriteLine("3 - показати завдання за статусом");
                Console.WriteLine("4 - показати всі завдання");
                Console.WriteLine("0 - вихід");
                Console.Write("Ваш вибір: ");

                try
                {
                    int choice = Convert.ToInt32(Console.ReadLine());
                    if (choice == 0)
                    {
                        break;
                    }

                    if (choice == 1)
                    {
                        Console.Write("Назва: ");
                        string title = Console.ReadLine() ?? "";
                        Console.Write("Опис: ");
                        string description = Console.ReadLine() ?? "";
                        manager.Add(new ToDo.Task(title, description));
                        Console.WriteLine("Завдання додано");
                    }
                    else if (choice == 2)
                    {
                        manager.ShowAll();
                        Console.Write("Номер завдання: ");
                        int number = Convert.ToInt32(Console.ReadLine());
                        ToDo.TaskStatus status = ReadStatus();
                        manager.ChangeStatus(number, status);
                        Console.WriteLine("Статус змінено");
                    }
                    else if (choice == 3)
                    {
                        ToDo.TaskStatus status = ReadStatus();
                        manager.ShowByStatus(status);
                    }
                    else if (choice == 4)
                    {
                        manager.ShowAll();
                    }
                    else
                    {
                        Console.WriteLine("Невірний вибір");
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Помилка: некоректне число");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Помилка: занадто велике число");
                }
            }
        }

        private ToDo.TaskStatus ReadStatus()
        {
            Console.WriteLine("1 - NotStarted");
            Console.WriteLine("2 - InProgress");
            Console.WriteLine("3 - Completed");
            Console.WriteLine("4 - Deferred");
            Console.Write("Статус: ");
            int number = Convert.ToInt32(Console.ReadLine());
            if (number < 1 || number > 4)
            {
                throw new ArgumentException("Такого статусу немає");
            }
            return (ToDo.TaskStatus)(number - 1);
        }

        #endregion
    }
}

#region Простір імен TicTacToe

namespace TicTacToe
{
    internal class Board
    {
        private char[] cells = new char[9];

        public Board()
        {
            for (int i = 0; i < 9; i++)
            {
                cells[i] = ' ';
            }
        }

        public bool IsFree(int index)
        {
            return cells[index] == ' ';
        }

        public void Set(int index, char symbol)
        {
            cells[index] = symbol;
        }

        public void Clear(int index)
        {
            cells[index] = ' ';
        }

        public bool IsFull()
        {
            for (int i = 0; i < 9; i++)
            {
                if (cells[i] == ' ')
                {
                    return false;
                }
            }
            return true;
        }

        public bool HasWon(char symbol)
        {
            int[,] lines =
            {
                { 0, 1, 2 }, { 3, 4, 5 }, { 6, 7, 8 },
                { 0, 3, 6 }, { 1, 4, 7 }, { 2, 5, 8 },
                { 0, 4, 8 }, { 2, 4, 6 }
            };

            for (int i = 0; i < 8; i++)
            {
                if (cells[lines[i, 0]] == symbol && cells[lines[i, 1]] == symbol && cells[lines[i, 2]] == symbol)
                {
                    return true;
                }
            }
            return false;
        }

        public void Show()
        {
            Console.WriteLine();
            for (int row = 0; row < 3; row++)
            {
                Console.WriteLine($" {Cell(row * 3)} | {Cell(row * 3 + 1)} | {Cell(row * 3 + 2)}");
                if (row < 2)
                {
                    Console.WriteLine("---+---+---");
                }
            }
            Console.WriteLine();
        }

        private char Cell(int index)
        {
            if (cells[index] == ' ')
            {
                return (char)('1' + index);
            }
            return cells[index];
        }
    }

    internal class Game
    {
        private Random rnd = new();

        public void Play(bool vsComputer)
        {
            Board board = new();
            char current = rnd.Next(2) == 0 ? 'X' : 'O';
            Console.WriteLine($"Першим ходить: {GetName(current, vsComputer)}");

            while (true)
            {
                board.Show();

                int cell;
                if (vsComputer && current == 'O')
                {
                    cell = ComputerMove(board);
                    Console.WriteLine($"Комп'ютер ходить на клітинку {cell + 1}");
                }
                else
                {
                    cell = AskMove(board, GetName(current, vsComputer));
                }
                board.Set(cell, current);

                if (board.HasWon(current))
                {
                    board.Show();
                    Console.WriteLine($"Переміг {GetName(current, vsComputer)}!");
                    break;
                }
                if (board.IsFull())
                {
                    board.Show();
                    Console.WriteLine("Нічия!");
                    break;
                }

                current = current == 'X' ? 'O' : 'X';
            }
        }

        private string GetName(char symbol, bool vsComputer)
        {
            if (symbol == 'X')
            {
                return "Гравець 1 (X)";
            }
            if (vsComputer)
            {
                return "Комп'ютер (O)";
            }
            return "Гравець 2 (O)";
        }

        private int AskMove(Board board, string name)
        {
            while (true)
            {
                Console.Write($"{name}, ваш хід (1-9): ");
                int number;
                if (int.TryParse(Console.ReadLine(), out number) && number >= 1 && number <= 9 && board.IsFree(number - 1))
                {
                    return number - 1;
                }
                Console.WriteLine("Невірний хід, спробуйте ще раз");
            }
        }

        private int ComputerMove(Board board)
        {
            int move = FindWinningMove(board, 'O');
            if (move != -1)
            {
                return move;
            }

            move = FindWinningMove(board, 'X');
            if (move != -1)
            {
                return move;
            }

            if (board.IsFree(4))
            {
                return 4;
            }

            do
            {
                move = rnd.Next(9);
            } while (!board.IsFree(move));
            return move;
        }

        private int FindWinningMove(Board board, char symbol)
        {
            for (int i = 0; i < 9; i++)
            {
                if (board.IsFree(i))
                {
                    board.Set(i, symbol);
                    bool wins = board.HasWon(symbol);
                    board.Clear(i);
                    if (wins)
                    {
                        return i;
                    }
                }
            }
            return -1;
        }
    }
}

#endregion

#region Простір імен Morse

namespace Morse
{
    internal class MorseCode
    {
        private string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789.,?";

        private string[] codes =
        {
            ".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---", "-.-", ".-..", "--",
            "-.", "---", ".--.", "--.-", ".-.", "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--..",
            "-----", ".----", "..---", "...--", "....-", ".....", "-....", "--...", "---..", "----.",
            ".-.-.-", "--..--", "..--.."
        };

        public string ToMorse(string text)
        {
            StringBuilder sb = new();
            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            for (int w = 0; w < words.Length; w++)
            {
                if (w > 0)
                {
                    sb.Append(" / ");
                }

                string word = words[w].ToUpper();
                for (int i = 0; i < word.Length; i++)
                {
                    if (i > 0)
                    {
                        sb.Append(' ');
                    }
                    int index = letters.IndexOf(word[i]);
                    if (index == -1)
                    {
                        sb.Append('?');
                    }
                    else
                    {
                        sb.Append(codes[index]);
                    }
                }
            }

            return sb.ToString();
        }

        public string FromMorse(string morse)
        {
            StringBuilder sb = new();
            string[] words = morse.Split('/');

            for (int w = 0; w < words.Length; w++)
            {
                string[] symbols = words[w].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (symbols.Length == 0)
                {
                    continue;
                }

                if (sb.Length > 0)
                {
                    sb.Append(' ');
                }

                foreach (string symbol in symbols)
                {
                    int index = Array.IndexOf(codes, symbol);
                    if (index == -1)
                    {
                        sb.Append('?');
                    }
                    else
                    {
                        sb.Append(letters[index]);
                    }
                }
            }

            return sb.ToString();
        }
    }
}

#endregion

#region Простори імен Library

namespace Library
{
    namespace Books
    {
        internal class Book
        {
            public string Title { get; }
            public string Author { get; }
            public string Genre { get; }
            public bool IsAvailable { get; set; } = true;

            public Book(string title, string author, string genre)
            {
                if (string.IsNullOrWhiteSpace(title))
                {
                    throw new ArgumentException("Не вказано назву книги");
                }
                if (string.IsNullOrWhiteSpace(author))
                {
                    throw new ArgumentException("Не вказано автора книги");
                }
                Title = title.Trim();
                Author = author.Trim();
                Genre = genre.Trim();
            }

            public override string ToString()
            {
                string state = IsAvailable ? "в наявності" : "видана";
                return $"{Title} - {Author} ({Genre}) [{state}]";
            }
        }
    }

    namespace Members
    {
        using Library.Books;

        internal class Member
        {
            public string Name { get; }
            public int CardNumber { get; }
            public List<Book> BorrowedBooks { get; } = new();

            public Member(string name, int cardNumber)
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ArgumentException("Не вказано ім'я читача");
                }
                if (cardNumber <= 0)
                {
                    throw new ArgumentException("Номер квитка має бути додатним");
                }
                Name = name.Trim();
                CardNumber = cardNumber;
            }

            public override string ToString()
            {
                return $"{Name}, квиток №{CardNumber}, книг на руках: {BorrowedBooks.Count}";
            }
        }
    }

    namespace Operations
    {
        using Library.Books;
        using Library.Members;

        internal class LibraryService
        {
            private const int MaxBooks = 3;
            private List<Book> books = new();
            private List<Member> members = new();

            public void AddBook(Book book)
            {
                foreach (Book item in books)
                {
                    if (item.Title.ToLower() == book.Title.ToLower())
                    {
                        throw new InvalidOperationException("Така книга вже є в бібліотеці");
                    }
                }
                books.Add(book);
            }

            public void AddMember(Member member)
            {
                foreach (Member item in members)
                {
                    if (item.CardNumber == member.CardNumber)
                    {
                        throw new InvalidOperationException("Читач з таким номером квитка вже існує");
                    }
                }
                members.Add(member);
            }

            public void BorrowBook(int cardNumber, string title)
            {
                Member member = FindMember(cardNumber);
                Book book = FindBook(title);

                if (!book.IsAvailable)
                {
                    throw new InvalidOperationException("Ця книга вже видана іншому читачеві");
                }
                if (member.BorrowedBooks.Count >= MaxBooks)
                {
                    throw new InvalidOperationException($"Не можна брати більше {MaxBooks} книг");
                }

                book.IsAvailable = false;
                member.BorrowedBooks.Add(book);
            }

            public void ReturnBook(int cardNumber, string title)
            {
                Member member = FindMember(cardNumber);

                for (int i = 0; i < member.BorrowedBooks.Count; i++)
                {
                    Book book = member.BorrowedBooks[i];
                    if (book.Title.ToLower() == title.Trim().ToLower())
                    {
                        book.IsAvailable = true;
                        member.BorrowedBooks.RemoveAt(i);
                        return;
                    }
                }

                throw new InvalidOperationException("У цього читача немає такої книги");
            }

            public void ShowBooks()
            {
                if (books.Count == 0)
                {
                    Console.WriteLine("Книг немає");
                    return;
                }
                foreach (Book book in books)
                {
                    Console.WriteLine(book);
                }
            }

            public void ShowMembers()
            {
                if (members.Count == 0)
                {
                    Console.WriteLine("Читачів немає");
                    return;
                }
                foreach (Member member in members)
                {
                    Console.WriteLine(member);
                    foreach (Book book in member.BorrowedBooks)
                    {
                        Console.WriteLine($"    - {book.Title}");
                    }
                }
            }

            private Member FindMember(int cardNumber)
            {
                foreach (Member member in members)
                {
                    if (member.CardNumber == cardNumber)
                    {
                        return member;
                    }
                }
                throw new InvalidOperationException("Читача з таким номером квитка не знайдено");
            }

            private Book FindBook(string title)
            {
                foreach (Book book in books)
                {
                    if (book.Title.ToLower() == title.Trim().ToLower())
                    {
                        return book;
                    }
                }
                throw new InvalidOperationException("Книгу з такою назвою не знайдено");
            }
        }
    }
}

#endregion

#region Простір імен ToDo

namespace ToDo
{
    internal enum TaskStatus
    {
        NotStarted,
        InProgress,
        Completed,
        Deferred
    }

    internal class Task
    {
        public string Title { get; }
        public string Description { get; }
        public TaskStatus Status { get; private set; }

        public Task(string title, string description)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Не вказано назву завдання");
            }
            Title = title.Trim();
            Description = description.Trim();
            Status = TaskStatus.NotStarted;
        }

        public void ChangeStatus(TaskStatus newStatus)
        {
            Status = newStatus;
        }

        public override string ToString()
        {
            return $"{Title} - {Description} [{Status}]";
        }
    }

    internal class TaskManager
    {
        private List<Task> tasks = new();

        public void Add(Task task)
        {
            tasks.Add(task);
        }

        public void ChangeStatus(int number, TaskStatus newStatus)
        {
            if (number < 1 || number > tasks.Count)
            {
                throw new ArgumentException("Завдання з таким номером немає");
            }
            tasks[number - 1].ChangeStatus(newStatus);
        }

        public void ShowAll()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("Завдань немає");
                return;
            }
            for (int i = 0; i < tasks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {tasks[i]}");
            }
        }

        public void ShowByStatus(TaskStatus status)
        {
            bool found = false;
            for (int i = 0; i < tasks.Count; i++)
            {
                if (tasks[i].Status == status)
                {
                    Console.WriteLine($"{i + 1}. {tasks[i]}");
                    found = true;
                }
            }
            if (!found)
            {
                Console.WriteLine($"Завдань зі статусом {status} немає");
            }
        }
    }
}

#endregion