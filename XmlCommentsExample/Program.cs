using XmlCommentsExample.classes;

//задание 1
decimal balance = 0;

BankAccount bankAccount = new BankAccount(balance);
BankAccount bankAccount2 = new BankAccount(balance);
Console.WriteLine($"Счет1:{bankAccount.GetBalance()}");
Console.WriteLine($"Счет2:{bankAccount2.GetBalance()}");

bankAccount.Deposit(312);
Console.WriteLine($"Счет1:{bankAccount.GetBalance()}");
Console.WriteLine($"Счет2:{bankAccount2.GetBalance()}");

bankAccount.Transfer(310, bankAccount2);
Console.WriteLine($"Счет1:{bankAccount.GetBalance()}");
Console.WriteLine($"Счет2:{bankAccount2.GetBalance()}");

////Задание 2
//DataStore<int> dataStoreInt = new DataStore<int>();
//dataStoreInt.Add(1);
//dataStoreInt.Add(2);
//Console.WriteLine($"Хранилище чисел:");
//dataStoreInt.ShowAll();

//Console.WriteLine();

//DataStore<string> dataStoreString = new DataStore<string>();
//dataStoreString.Add("строка");
//dataStoreString.Add("строка2");
//Console.WriteLine($"Хранилище строк:");
//dataStoreString.ShowAll();

////индивидуальное

//DateHelper.StringToDate("12/12/2025");
//DateTime date1 = new DateTime(2025, 10, 12);
//DateTime date2 = new DateTime(2024, 12, 12);
//Console.WriteLine($"Разница между 12.10.2025 и 12.12.2024 = {DateHelper.FindDifference(date1, date2)} дней");