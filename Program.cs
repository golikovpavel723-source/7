//try
//{
//    Console.WriteLine("1. З 10 у 2");
//    Console.WriteLine("2. З 2 у 10");
//    Console.WriteLine("3. З 10 у 16");
//    Console.WriteLine("4. З 16 у 10");
//    Console.Write("Вибір: ");
//    string choice = Console.ReadLine();

//    Console.Write("Введіть число: ");
//    string input = Console.ReadLine();

//    if (choice == "1")
//    {
//        int num = int.Parse(input);
//        Console.WriteLine(Convert.ToString(num, 2));
//    }
//    else if (choice == "2")
//    {
//        int num = Convert.ToInt32(input, 2);
//        Console.WriteLine(num);
//    }
//    else if (choice == "3")
//    {
//        int num = int.Parse(input);
//        Console.WriteLine(Convert.ToString(num, 16).ToUpper());
//    }
//    else if (choice == "4")
//    {
//        int num = Convert.ToInt32(input, 16);
//        Console.WriteLine(num);
//    }
//    else
//    {
//        throw new Exception("Невірний пункт меню.");
//    }
//}
//catch (OverflowException)
//{
//    Console.WriteLine("Помилка: вихід за межі типу int.");
//}
//catch (FormatException)
//{
//    Console.WriteLine("Помилка: неправильне введення.");
//}
//catch (Exception ex)
//{
//    Console.WriteLine("Помилка: " + ex.Message);
//}








//Console.Write("Введіть цифру словом (zero - nine): ");
//string word = Console.ReadLine().ToLower().Trim();

//switch (word)
//{
//    case "zero": Console.WriteLine(0); break;
//    case "one": Console.WriteLine(1); break;
//    case "two": Console.WriteLine(2); break;
//    case "three": Console.WriteLine(3); break;
//    case "four": Console.WriteLine(4); break;
//    case "five": Console.WriteLine(5); break;
//    case "six": Console.WriteLine(6); break;
//    case "seven": Console.WriteLine(7); break;
//    case "eight": Console.WriteLine(8); break;
//    case "nine": Console.WriteLine(9); break;
//    default: Console.WriteLine("Неправильне слово."); break;
//}




//try
//{
//    ForeignPassport passport = new ForeignPassport("AB123456", "Іванов Іван Іванович", new DateTime(2023, 5, 10));
//    passport.Print();
//}
//catch (Exception ex)
//{
//    Console.WriteLine("Помилка: " + ex.Message);
//}

//class ForeignPassport
//{
//    public string Number { get; set; }
//    public string FullName { get; set; }
//    public DateTime IssueDate { get; set; }

//    public ForeignPassport(string number, string fullName, DateTime issueDate)
//    {
//        if (string.IsNullOrWhiteSpace(number) || number.Length < 6)
//            throw new ArgumentException("Невірний номер паспорта.");
//        if (string.IsNullOrWhiteSpace(fullName))
//            throw new ArgumentException("ПІБ не може бути порожнім.");
//        if (issueDate > DateTime.Now)
//            throw new ArgumentException("Дата видачі не може бути у майбутньому.");

//        Number = number;
//        FullName = fullName;
//        IssueDate = issueDate;
//    }

//    public void Print()
//    {
//        Console.WriteLine($"Номер: {Number}, ПІБ: {FullName}, Дата видачі: {IssueDate.ToShortDateString()}");
//    }
//}






//try
//{
//    Console.Write("Введіть вираз (наприклад, 3>2): ");
//    string input = Console.ReadLine().Replace(" ", "");

//    string[] ops = { "<=", ">=", "==", "!=", "<", ">" };
//    string op = null;

//    foreach (string o in ops)
//    {
//        if (input.Contains(o))
//        {
//            op = o;
//            break;
//        }
//    }

//    if (op == null)
//        throw new Exception("Невідомий оператор.");

//    string[] parts = input.Split(new string[] { op }, StringSplitOptions.None);
//    if (parts.Length != 2)
//        throw new Exception("Неправильний формат виразу.");

//    int a = int.Parse(parts[0]);
//    int b = int.Parse(parts[1]);

//    bool result = op switch
//    {
//        "<" => a < b,
//        ">" => a > b,
//        "<=" => a <= b,
//        ">=" => a >= b,
//        "==" => a == b,
//        "!=" => a != b,
//        _ => throw new Exception("Помилка оператора.")
//    };

//    Console.WriteLine(result);
//}
//catch (Exception ex)
//{
//    Console.WriteLine("Помилка: " + ex.Message);
//}






//try
//{
//    BankAccount account = new BankAccount();
//    account.Open(1000);
//    account.Deposit(500);
//    account.Withdraw(300);
//    Console.WriteLine("Баланс: " + account.Balance);
//    account.Withdraw(2000);
//}
//catch (Exception ex)
//{
//    Console.WriteLine("Помилка: " + ex.Message);
//}

//class BankAccount
//{
//    public decimal Balance { get; private set; }
//    private bool isOpen = false;

//    public void Open(decimal initialBalance)
//    {
//        if (isOpen)
//            throw new InvalidOperationException("Рахунок вже відкрито.");
//        if (initialBalance < 0)
//            throw new ArgumentException("Початковий баланс не може бути від'ємним.");

//        Balance = initialBalance;
//        isOpen = true;
//    }

//    public void Deposit(decimal amount)
//    {
//        if (!isOpen)
//            throw new InvalidOperationException("Рахунок не відкрито.");
//        if (amount <= 0)
//            throw new ArgumentException("Сума поповнення має бути більшою за 0.");

//        Balance += amount;
//    }

//    public void Withdraw(decimal amount)
//    {
//        if (!isOpen)
//            throw new InvalidOperationException("Рахунок не відкрито.");
//        if (amount <= 0)
//            throw new ArgumentException("Сума зняття має бути більшою за 0.");
//        if (amount > Balance)
//            throw new InvalidOperationException("Недостатньо коштів на рахунку.");

//        Balance -= amount;
//    }
//}