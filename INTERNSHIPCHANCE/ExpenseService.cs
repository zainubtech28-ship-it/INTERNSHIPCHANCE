using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace INTERNSHIPCHANCE
{
    internal class ExpenseService
    {
        private readonly List<Transaction> transactions;
        private readonly Dictionary<string, decimal> monthlyBudgets;
        private readonly FileStorage storage;
        private int nextId;

        public ExpenseService()
        {
            storage = new FileStorage();
            transactions = storage.LoadTransactions();
            monthlyBudgets = storage.LoadBudgets();

            nextId = transactions.Count == 0
                ? 1
                : transactions.Max(t => t.Id) + 1;
        }

        public void AddExpense()
        {
            AddTransaction("Expense");
        }

        public void AddIncome()
        {
            AddTransaction("Income");
        }

        private void AddTransaction(string type)
        {
            Console.WriteLine("--- Add " + type + " ---");

            decimal amount = ReadAmount("Amount: ");
            string category = ReadRequiredText("Category: ");
            DateTime date = ReadDate("Date (yyyy-MM-dd): ");
            string description = ReadRequiredText("Description: ");
            string paymentMethod =
                ReadRequiredText("Payment method (cash/card/bank/other): ");

            Transaction transaction = new Transaction(
                nextId,
                type,
                amount,
                category,
                date,
                description,
                paymentMethod);

            nextId++;
            transactions.Add(transaction);
            SaveChanges();

            Console.WriteLine(type + " added successfully.");

            if (type == "Expense")
            {
                ShowBudgetStatus(date.ToString("yyyy-MM"));
            }
        }

        public void ViewAllTransactions()
        {
            DisplayTransactions(transactions);
        }

        public void SearchAndFilterTransactions()
        {
            Console.WriteLine("1. Filter by month");
            Console.WriteLine("2. Search by category");
            Console.WriteLine("3. Filter by date range");

            int choice = ReadInt("Choose (1-3): ", 1, 3);
            List<Transaction> results;

            if (choice == 1)
            {
                string month = ReadMonth();
                results = transactions
                    .Where(t => t.Date.ToString("yyyy-MM") == month)
                    .ToList();
            }
            else if (choice == 2)
            {
                string category = ReadRequiredText("Category to search for: ");
                results = transactions
                    .Where(t => t.Category.IndexOf(
                        category, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            }
            else
            {
                DateTime start = ReadDate("Start date (yyyy-MM-dd): ");
                DateTime end = ReadDate("End date (yyyy-MM-dd): ");

                if (end < start)
                {
                    Console.WriteLine("End date cannot be before start date.");
                    return;
                }

                results = transactions
                    .Where(t => t.Date.Date >= start.Date &&
                                t.Date.Date <= end.Date)
                    .ToList();
            }

            DisplayTransactions(results);
        }

        public void SortTransactions()
        {
            Console.WriteLine("1. Sort by date");
            Console.WriteLine("2. Sort by amount");
            Console.WriteLine("3. Sort by category");

            int choice = ReadInt("Choose (1-3): ", 1, 3);
            IEnumerable<Transaction> sorted;

            if (choice == 1)
            {
                sorted = transactions.OrderBy(t => t.Date);
            }
            else if (choice == 2)
            {
                sorted = transactions.OrderByDescending(t => t.Amount);
            }
            else
            {
                sorted = transactions.OrderBy(
                    t => t.Category, StringComparer.OrdinalIgnoreCase);
            }

            DisplayTransactions(sorted);
        }

        public void EditTransaction()
        {
            if (transactions.Count == 0)
            {
                Console.WriteLine("There are no records to edit.");
                return;
            }

            DisplayTransactions(transactions);
            int id = ReadInt("Enter ID to edit: ", 1, int.MaxValue);
            Transaction transaction = transactions.FirstOrDefault(t => t.Id == id);

            if (transaction == null)
            {
                Console.WriteLine("Record not found.");
                return;
            }

            Console.WriteLine("Press Enter to keep the current value.");

            transaction.Amount = ReadOptionalAmount(
                "Amount (" + transaction.Amount.ToString("F2") + "): ",
                transaction.Amount);

            transaction.Category = ReadOptionalText(
                "Category (" + transaction.Category + "): ",
                transaction.Category);

            transaction.Date = ReadOptionalDate(
                "Date (" + transaction.Date.ToString("yyyy-MM-dd") + "): ",
                transaction.Date);

            transaction.Description = ReadOptionalText(
                "Description (" + transaction.Description + "): ",
                transaction.Description);

            transaction.PaymentMethod = ReadOptionalText(
                "Payment method (" + transaction.PaymentMethod + "): ",
                transaction.PaymentMethod);

            SaveChanges();
            Console.WriteLine("Record updated.");
        }

        public void DeleteTransaction()
        {
            if (transactions.Count == 0)
            {
                Console.WriteLine("There are no records to delete.");
                return;
            }

            DisplayTransactions(transactions);
            int id = ReadInt("Enter ID to delete: ", 1, int.MaxValue);
            Transaction transaction = transactions.FirstOrDefault(t => t.Id == id);

            if (transaction == null)
            {
                Console.WriteLine("Record not found.");
                return;
            }

            Console.Write("Delete this record? (y/n): ");
            string answer = Console.ReadLine() ?? "";

            if (answer.Trim().Equals("y", StringComparison.OrdinalIgnoreCase))
            {
                transactions.Remove(transaction);
                SaveChanges();
                Console.WriteLine("Record deleted.");
            }
            else
            {
                Console.WriteLine("Delete cancelled.");
            }
        }

        public void SetMonthlyBudget()
        {
            string month = ReadMonth();
            decimal budget = ReadAmount("Enter budget for " + month + ": ");

            monthlyBudgets[month] = budget;
            storage.SaveBudgets(monthlyBudgets);
            Console.WriteLine("Budget saved.");
            ShowBudgetStatus(month);
        }

        public void ShowSummary()
        {
            string month = ReadMonth();
            List<Transaction> monthRecords = transactions
                .Where(t => t.Date.ToString("yyyy-MM") == month)
                .ToList();

            decimal expenses = monthRecords
                .Where(t => t.Type == "Expense")
                .Sum(t => t.Amount);

            decimal income = monthRecords
                .Where(t => t.Type == "Income")
                .Sum(t => t.Amount);

            Console.WriteLine("--- Summary for " + month + " ---");
            Console.WriteLine("Income: " + income.ToString("F2"));
            Console.WriteLine("Expenses: " + expenses.ToString("F2"));
            Console.WriteLine(
                "Remaining balance: " + (income - expenses).ToString("F2"));

            ShowBudgetStatus(month);

            List<Transaction> monthExpenses = monthRecords
                .Where(t => t.Type == "Expense")
                .ToList();

            if (monthExpenses.Count > 0)
            {
                Transaction largest = monthExpenses
                    .OrderByDescending(t => t.Amount)
                    .First();

                Console.WriteLine(
                    "Largest expense: " + largest.Amount.ToString("F2") +
                    " — " + largest.Category + " (" +
                    largest.Description + ")");
            }

            Console.WriteLine("Expense totals by category:");

            foreach (var group in monthExpenses
                         .GroupBy(t => t.Category)
                         .OrderBy(g => g.Key))
            {
                Console.WriteLine(
                    group.Key + ": " +
                    group.Sum(t => t.Amount).ToString("F2"));
            }
        }

        public void ExportReport()
        {
            string month = ReadMonth();
            List<Transaction> records = transactions
                .Where(t => t.Date.ToString("yyyy-MM") == month)
                .OrderBy(t => t.Date)
                .ToList();

            string path = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "report-" + month + ".csv");

            try
            {
                List<string> lines = new List<string>
                {
                    "Id,Type,Amount,Category,Date,Description,PaymentMethod"
                };

                foreach (Transaction transaction in records)
                {
                    lines.Add(string.Join(",",
                        transaction.Id.ToString(),
                        transaction.Type,
                        transaction.Amount.ToString(CultureInfo.InvariantCulture),
                        Csv(transaction.Category),
                        transaction.Date.ToString("yyyy-MM-dd"),
                        Csv(transaction.Description),
                        Csv(transaction.PaymentMethod)));
                }

                File.WriteAllLines(path, lines);
                Console.WriteLine("Report exported to: " + path);
            }
            catch (IOException ex)
            {
                Console.WriteLine("Could not export report: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Cannot write the report file: " + ex.Message);
            }
        }

        public void SaveChanges()
        {
            storage.SaveTransactions(transactions);
            storage.SaveBudgets(monthlyBudgets);
        }

        private void ShowBudgetStatus(string month)
        {
            if (!monthlyBudgets.ContainsKey(month))
            {
                return;
            }

            decimal spent = transactions
                .Where(t => t.Type == "Expense" &&
                            t.Date.ToString("yyyy-MM") == month)
                .Sum(t => t.Amount);

            decimal budget = monthlyBudgets[month];
            decimal remaining = budget - spent;

            Console.WriteLine(
                "Budget: " + budget.ToString("F2") +
                " | Spent: " + spent.ToString("F2") +
                " | Remaining: " + remaining.ToString("F2"));

            if (spent >= budget)
            {
                Console.WriteLine("Warning: monthly budget reached or exceeded.");
            }
            else if (spent >= budget * 0.8m)
            {
                Console.WriteLine(
                    "Warning: you have used at least 80% of the budget.");
            }
        }

        private void DisplayTransactions(IEnumerable<Transaction> items)
        {
            List<Transaction> list = items.OrderBy(t => t.Date).ToList();

            if (list.Count == 0)
            {
                Console.WriteLine("No records found.");
                return;
            }

            Console.WriteLine(
                "{0,-5} {1,-9} {2,-12} {3,-12} {4,-14} {5,-12} {6}",
                "ID", "Type", "Date", "Amount", "Category",
                "Payment", "Description");

            Console.WriteLine(new string('-', 95));

            foreach (Transaction transaction in list)
            {
                Console.WriteLine(
                    "{0,-5} {1,-9} {2,-12} {3,-12} {4,-14} {5,-12} {6}",
                    transaction.Id,
                    transaction.Type,
                    transaction.Date.ToString("yyyy-MM-dd"),
                    transaction.Amount.ToString("F2"),
                    Shorten(transaction.Category, 14),
                    Shorten(transaction.PaymentMethod, 12),
                    transaction.Description);
            }
        }

        private string Shorten(string text, int maxLength)
        {
            if (text.Length <= maxLength)
            {
                return text;
            }

            return text.Substring(0, maxLength - 3) + "...";
        }

        private string Csv(string value)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private int ReadInt(string prompt, int minimum, int maximum)
        {
            while (true)
            {
                Console.Write(prompt);
                int value;

                if (int.TryParse(Console.ReadLine() ?? "", out value) &&
                    value >= minimum &&
                    value <= maximum)
                {
                    return value;
                }

                Console.WriteLine(
                    "Enter a whole number from " + minimum +
                    " to " + maximum + ".");
            }
        }

        private decimal ReadAmount(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                decimal amount;

                if (decimal.TryParse(
                        Console.ReadLine() ?? "",
                        NumberStyles.Number,
                        CultureInfo.CurrentCulture,
                        out amount) &&
                    amount > 0)
                {
                    return amount;
                }

                Console.WriteLine("Enter a valid amount greater than zero.");
            }
        }

        private DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                DateTime date;

                if (DateTime.TryParseExact(
                        Console.ReadLine() ?? "",
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out date))
                {
                    return date;
                }

                Console.WriteLine("Enter a valid date in yyyy-MM-dd format.");
            }
        }

        private DateTime ReadOptionalDate(string prompt, DateTime current)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    return current;
                }

                DateTime date;

                if (DateTime.TryParseExact(
                        input.Trim(),
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out date))
                {
                    return date;
                }

                Console.WriteLine(
                    "Enter a valid yyyy-MM-dd date, or press Enter.");
            }
        }

        private decimal ReadOptionalAmount(string prompt, decimal current)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    return current;
                }

                decimal amount;

                if (decimal.TryParse(
                        input,
                        NumberStyles.Number,
                        CultureInfo.CurrentCulture,
                        out amount) &&
                    amount > 0)
                {
                    return amount;
                }

                Console.WriteLine(
                    "Enter an amount greater than zero, or press Enter.");
            }
        }

        private string ReadRequiredText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("This field cannot be empty.");
            }
        }

        private string ReadOptionalText(string prompt, string current)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";

            return string.IsNullOrWhiteSpace(input)
                ? current
                : input.Trim();
        }

        private string ReadMonth()
        {
            while (true)
            {
                Console.Write("Enter month (yyyy-MM): ");
                string input = Console.ReadLine() ?? "";
                DateTime month;

                if (DateTime.TryParseExact(
                        input.Trim() + "-01",
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out month))
                {
                    return month.ToString("yyyy-MM");
                }

                Console.WriteLine("Enter a valid month, for example 2026-12.");
            }
        }
    }
}