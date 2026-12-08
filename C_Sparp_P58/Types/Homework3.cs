using System;
using System.Globalization;

namespace C_Sharp_P58.Types
{
    internal class Homework3
    {
        public void Start()
        {
            Task1();
            //Task2();
            //Task3();
            //Task4();
            //Task5();
        }

        #region Завдання 1

        private void Task1()
        {
            Console.WriteLine("1 - з десяткової у двійкову");
            Console.WriteLine("2 - з двійкової у десяткову");
            Console.WriteLine("3 - з десяткової у вісімкову");
            Console.WriteLine("4 - з вісімкової у десяткову");
            Console.WriteLine("5 - з десяткової у шістнадцяткову");
            Console.WriteLine("6 - з шістнадцяткової у десяткову");
            Console.Write("Ваш вибір: ");

            int choice;
            if (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 6)
            {
                Console.WriteLine("Невірний вибір");
                return;
            }

            int fromBase = 10;
            int toBase = 10;
            switch (choice)
            {
                case 1: fromBase = 10; toBase = 2; break;
                case 2: fromBase = 2; toBase = 10; break;
                case 3: fromBase = 10; toBase = 8; break;
                case 4: fromBase = 8; toBase = 10; break;
                case 5: fromBase = 10; toBase = 16; break;
                case 6: fromBase = 16; toBase = 10; break;
            }

            Console.Write("Введіть число: ");
            string text = (Console.ReadLine() ?? "").Trim();

            try
            {
                int value = Convert.ToInt32(text, fromBase);
                string result = Convert.ToString(value, toBase).ToUpper();
                Console.WriteLine($"Результат: {result}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Неправильне введення: число містить недопустимі символи");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Число виходить за межі діапазону int");
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Неправильне введення");
            }
        }

        #endregion

        #region Завдання 2

        private void Task2()
        {
            string[] words = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            Console.Write("Введіть цифру словом (zero - nine): ");
            string input = (Console.ReadLine() ?? "").Trim().ToLower();

            bool found = false;
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i] == input)
                {
                    Console.WriteLine(i);
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("Невідоме слово");
            }
        }

        #endregion

        #region Завдання 3

        private void Task3()
        {
            try
            {
                Console.Write("Номер паспорта (наприклад, FH123456): ");
                string number = Console.ReadLine() ?? "";
                Console.Write("ПІБ власника: ");
                string fullName = Console.ReadLine() ?? "";
                Console.Write("Дата видачі (дд.мм.рррр): ");
                DateTime issueDate = ReadDate();
                Console.Write("Дійсний до (дд.мм.рррр): ");
                DateTime expiryDate = ReadDate();
                Console.Write("Орган, що видав: ");
                string issuedBy = Console.ReadLine() ?? "";

                ForeignPassport passport = new(number, fullName, issueDate, expiryDate, issuedBy);
                Console.WriteLine();
                passport.Show();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Помилка: дату потрібно вводити у форматі дд.мм.рррр");
            }
        }

        private DateTime ReadDate()
        {
            string text = (Console.ReadLine() ?? "").Trim();
            return DateTime.ParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture);
        }

        #endregion

        #region Завдання 4

        private void Task4()
        {
            Console.Write("Введіть логічний вираз (наприклад, 3>2): ");
            string expression = (Console.ReadLine() ?? "").Replace(" ", "");

            try
            {
                bool result = Evaluate(expression);
                Console.WriteLine(result ? "true" : "false");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Помилка: число виходить за межі діапазону int");
            }
        }

        private bool Evaluate(string expression)
        {
            int opIndex = -1;
            for (int i = 0; i < expression.Length; i++)
            {
                char c = expression[i];
                if (c == '<' || c == '>' || c == '=' || c == '!')
                {
                    opIndex = i;
                    break;
                }
            }

            if (opIndex == -1)
            {
                throw new FormatException("не знайдено оператор порівняння");
            }

            string op;
            if (opIndex + 1 < expression.Length && expression[opIndex + 1] == '=')
            {
                op = expression.Substring(opIndex, 2);
            }
            else
            {
                op = expression.Substring(opIndex, 1);
            }

            if (op != "<" && op != ">" && op != "<=" && op != ">=" && op != "==" && op != "!=")
            {
                throw new FormatException($"невідомий оператор '{op}'");
            }

            string leftText = expression.Substring(0, opIndex);
            string rightText = expression.Substring(opIndex + op.Length);

            if (leftText == "" || rightText == "")
            {
                throw new FormatException("з обох боків від оператора має бути число");
            }

            int left;
            int right;
            try
            {
                left = Convert.ToInt32(leftText);
                right = Convert.ToInt32(rightText);
            }
            catch (FormatException)
            {
                throw new FormatException("у виразі мають бути тільки цілі числа й один оператор");
            }

            switch (op)
            {
                case "<": return left < right;
                case ">": return left > right;
                case "<=": return left <= right;
                case ">=": return left >= right;
                case "==": return left == right;
                default: return left != right;
            }
        }

        #endregion

        #region Завдання 5

        private void Task5()
        {
            BankAccount account;
            try
            {
                Console.Write("Власник рахунку: ");
                string owner = Console.ReadLine() ?? "";
                Console.Write("Початковий баланс: ");
                decimal balance = ReadDecimal();
                account = new BankAccount(owner, balance);
                Console.WriteLine("Рахунок відкрито");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
                return;
            }
            catch (FormatException)
            {
                Console.WriteLine("Помилка: некоректне число");
                return;
            }

            while (true)
            {
                Console.Write("1 - внести, 2 - зняти, 3 - баланс, 0 - вихід: ");
                try
                {
                    int choice = Convert.ToInt32(Console.ReadLine());
                    if (choice == 0)
                    {
                        break;
                    }

                    if (choice == 1)
                    {
                        Console.Write("Сума: ");
                        account.Deposit(ReadDecimal());
                        Console.WriteLine("Кошти внесено");
                    }
                    else if (choice == 2)
                    {
                        Console.Write("Сума: ");
                        account.Withdraw(ReadDecimal());
                        Console.WriteLine("Кошти знято");
                    }
                    else if (choice == 3)
                    {
                        account.Show();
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
            }
        }

        private decimal ReadDecimal()
        {
            string text = (Console.ReadLine() ?? "").Replace(',', '.');
            return decimal.Parse(text, CultureInfo.InvariantCulture);
        }

        #endregion
    }

    #region Клас ForeignPassport

    internal class ForeignPassport
    {
        public string Number { get; }
        public string FullName { get; }
        public DateTime IssueDate { get; }
        public DateTime ExpiryDate { get; }
        public string IssuedBy { get; }

        public ForeignPassport(string number, string fullName, DateTime issueDate, DateTime expiryDate, string issuedBy)
        {
            number = number.Trim().ToUpper();
            if (!IsValidNumber(number))
            {
                throw new ArgumentException("Номер паспорта має складатися з двох латинських літер і шести цифр, наприклад FH123456");
            }

            fullName = fullName.Trim();
            if (!IsValidName(fullName))
            {
                throw new ArgumentException("ПІБ має містити щонайменше два слова, що складаються з літер");
            }

            if (issueDate > DateTime.Today)
            {
                throw new ArgumentException("Дата видачі не може бути в майбутньому");
            }

            if (expiryDate <= issueDate)
            {
                throw new ArgumentException("Дата закінчення дії має бути пізніше за дату видачі");
            }

            if (string.IsNullOrWhiteSpace(issuedBy))
            {
                throw new ArgumentException("Не вказано орган, що видав паспорт");
            }

            Number = number;
            FullName = fullName;
            IssueDate = issueDate;
            ExpiryDate = expiryDate;
            IssuedBy = issuedBy.Trim();
        }

        private static bool IsValidNumber(string number)
        {
            if (number.Length != 8)
            {
                return false;
            }
            for (int i = 0; i < 2; i++)
            {
                if (number[i] < 'A' || number[i] > 'Z')
                {
                    return false;
                }
            }
            for (int i = 2; i < 8; i++)
            {
                if (number[i] < '0' || number[i] > '9')
                {
                    return false;
                }
            }
            return true;
        }

        private static bool IsValidName(string fullName)
        {
            string[] parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
            {
                return false;
            }
            foreach (char c in fullName)
            {
                if (!char.IsLetter(c) && c != ' ' && c != '-' && c != '\'')
                {
                    return false;
                }
            }
            return true;
        }

        public void Show()
        {
            Console.WriteLine("Закордонний паспорт");
            Console.WriteLine($"Номер: {Number}");
            Console.WriteLine($"Власник: {FullName}");
            Console.WriteLine($"Дата видачі: {IssueDate:dd.MM.yyyy}");
            Console.WriteLine($"Дійсний до: {ExpiryDate:dd.MM.yyyy}");
            Console.WriteLine($"Орган, що видав: {IssuedBy}");
        }
    }

    #endregion

    #region Клас BankAccount

    internal class BankAccount
    {
        private string owner;
        private decimal balance;

        public BankAccount(string owner, decimal initialBalance)
        {
            if (string.IsNullOrWhiteSpace(owner))
            {
                throw new ArgumentException("Не вказано власника рахунку");
            }
            if (initialBalance < 0)
            {
                throw new ArgumentException("Початковий баланс не може бути від'ємним");
            }
            this.owner = owner.Trim();
            balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Сума внеску має бути додатною");
            }
            balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Сума зняття має бути додатною");
            }
            if (amount > balance)
            {
                throw new InvalidOperationException($"Недостатньо коштів: на рахунку {balance}");
            }
            balance -= amount;
        }

        public void Show()
        {
            Console.WriteLine($"Власник: {owner}, баланс: {balance}");
        }
    }

    #endregion
}