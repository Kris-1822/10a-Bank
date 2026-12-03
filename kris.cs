using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static Dictionary<string, string> owners = new Dictionary<string, string>();
    static Dictionary<string, decimal> balances = new Dictionary<string, decimal>();

    static int count = 1;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.Unicode;

        LoadSampleData();

        while (true)
        {
            Console.WriteLine("\n=== Банков симулатор ===");
            Console.WriteLine("1. Откриване на сметка");
            Console.WriteLine("2. Внасяне");
            Console.WriteLine("3. Теглене");
            Console.WriteLine("4. Закриване");
            Console.WriteLine("5. Всички сметки");
            Console.WriteLine("0. Изход");
            Console.Write("Избор: ");

            switch (Console.ReadLine())
            {
                case "1": OpenAccount(); break;
                case "2": Deposit(); break;
                case "3": Withdraw(); break;
                case "4": CloseAccount(); break;
                case "5": ShowAll(); break;
                case "0": return;
                default:
                    Console.WriteLine("Грешен избор!");
                    break;
            }
        }
    }

    static void LoadSampleData()
    {
        owners.Add("BG001", "Иван");
        owners.Add("BG002", "Мария");
        owners.Add("BG003", "Георги");
        owners.Add("BG004", "Елена");
        owners.Add("BG005", "Петър");

        balances.Add("BG001", 100);
        balances.Add("BG002", 200);
        balances.Add("BG003", 300);
        balances.Add("BG004", 400);
        balances.Add("BG005", 0);

        count = 6;
    }

    static void OpenAccount()
    {
        Console.Write("Име: ");
        string name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Въведи име!");
            return;
        }

        string number = "BG" + count.ToString("D3");

        owners.Add(number, name);
        balances.Add(number, 0);

        count++;

        Console.WriteLine("Създадена сметка: " + number);
    }

    static void Deposit()
    {
        Console.Write("Номер на сметка: ");
        string number = Console.ReadLine();

        if (!balances.ContainsKey(number))
        {
            Console.WriteLine("Няма такава сметка!");
            return;
        }

        Console.Write("Сума: ");

        if (decimal.TryParse(Console.ReadLine(), out decimal sum)
            && sum > 0 && sum <= decimal.MaxValue - balances[number])
        {
            balances[number] += sum;
            Console.WriteLine("Успешно внасяне!");
        }
        else
        {
            Console.WriteLine("Невалидна сума!");
        }
    }

    static void Withdraw()
    {
        Console.Write("Номер на сметка: ");
        string number = Console.ReadLine();

        if (!balances.ContainsKey(number))
        {
            Console.WriteLine("Няма такава сметка!");
            return;
        }

        Console.Write("Сума: ");

        if (decimal.TryParse(Console.ReadLine(), out decimal sum)
            && sum > 0 && sum <= balances[number])
        {
            balances[number] -= sum;
            Console.WriteLine("Успешно теглене!");
        }
        else
        {
            Console.WriteLine("Невалидна сума или недостатъчна наличност!");
        }
    }

    static void CloseAccount()
    {
        Console.Write("Номер на сметка: ");
        string number = Console.ReadLine();

        if (!balances.ContainsKey(number))
        {
            Console.WriteLine("Няма такава сметка!");
            return;
        }

        if (balances[number] == 0)
        {
            owners.Remove(number);
            balances.Remove(number);

            Console.WriteLine("Сметката е закрита!");
        }
        else
        {
            Console.WriteLine("Сметката има наличност!");
        }
    }

    static void ShowAll()
    {
        if (owners.Count == 0)
        {
            Console.WriteLine("Няма сметки!");
            return;
        }

        foreach (string number in owners.Keys)
        {
            Console.WriteLine(number + " - " + owners[number]
                + " - " + balances[number] + " евро");
        }
    }
}