using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace INTERNSHIPCHANCE
{
    internal class FileStorage
    {
        private readonly string transactionsFilePath;
        private readonly string budgetsFilePath;

        public FileStorage()
        {
            string folder = AppDomain.CurrentDomain.BaseDirectory;
            transactionsFilePath = Path.Combine(folder, "transactions.csv");
            budgetsFilePath = Path.Combine(folder, "budgets.csv");
        }

        public List<Transaction> LoadTransactions()
        {
            List<Transaction> transactions = new List<Transaction>();

            if (!File.Exists(transactionsFilePath))
            {
                return transactions;
            }

            try
            {
                foreach (string line in File.ReadAllLines(transactionsFilePath))
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    try
                    {
                        string[] fields = line.Split('|');

                        if (fields.Length != 7)
                        {
                            continue;
                        }

                        int id;
                        decimal amount;
                        DateTime date;

                        if (!int.TryParse(fields[0], out id) ||
                            !decimal.TryParse(
                                fields[2],
                                NumberStyles.Number,
                                CultureInfo.InvariantCulture,
                                out amount) ||
                            !DateTime.TryParseExact(
                                fields[4],
                                "yyyy-MM-dd",
                                CultureInfo.InvariantCulture,
                                DateTimeStyles.None,
                                out date))
                        {
                            continue;
                        }

                        transactions.Add(new Transaction(
                            id,
                            Decode(fields[1]),
                            amount,
                            Decode(fields[3]),
                            date,
                            Decode(fields[5]),
                            Decode(fields[6])));
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Skipped an invalid transaction record.");
                    }
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine("Could not load transactions: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Cannot access the transaction file: " + ex.Message);
            }

            return transactions;
        }

        public void SaveTransactions(List<Transaction> transactions)
        {
            try
            {
                List<string> lines = new List<string>();

                foreach (Transaction transaction in transactions)
                {
                    lines.Add(
                        transaction.Id + "|" +
                        Encode(transaction.Type) + "|" +
                        transaction.Amount.ToString(CultureInfo.InvariantCulture) + "|" +
                        Encode(transaction.Category) + "|" +
                        transaction.Date.ToString("yyyy-MM-dd") + "|" +
                        Encode(transaction.Description) + "|" +
                        Encode(transaction.PaymentMethod));
                }

                File.WriteAllLines(transactionsFilePath, lines);
            }
            catch (IOException ex)
            {
                Console.WriteLine("Could not save transactions: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Cannot access the transaction file: " + ex.Message);
            }
        }

        public Dictionary<string, decimal> LoadBudgets()
        {
            Dictionary<string, decimal> budgets =
                new Dictionary<string, decimal>();

            if (!File.Exists(budgetsFilePath))
            {
                return budgets;
            }

            try
            {
                foreach (string line in File.ReadAllLines(budgetsFilePath))
                {
                    string[] fields = line.Split('|');

                    if (fields.Length != 2)
                    {
                        continue;
                    }

                    try
                    {
                        string month = Decode(fields[0]);
                        decimal amount;

                        if (decimal.TryParse(
                                fields[1],
                                NumberStyles.Number,
                                CultureInfo.InvariantCulture,
                                out amount) &&
                            amount > 0)
                        {
                            budgets[month] = amount;
                        }
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Skipped an invalid budget record.");
                    }
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine("Could not load budgets: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Cannot access the budget file: " + ex.Message);
            }

            return budgets;
        }

        public void SaveBudgets(Dictionary<string, decimal> budgets)
        {
            try
            {
                List<string> lines = budgets
                    .Select(budget =>
                        Encode(budget.Key) + "|" +
                        budget.Value.ToString(CultureInfo.InvariantCulture))
                    .ToList();

                File.WriteAllLines(budgetsFilePath, lines);
            }
            catch (IOException ex)
            {
                Console.WriteLine("Could not save budgets: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Cannot access the budget file: " + ex.Message);
            }
        }

        private string Encode(string value)
        {
            return Convert.ToBase64String(
                Encoding.UTF8.GetBytes(value ?? ""));
        }

        private string Decode(string value)
        {
            return Encoding.UTF8.GetString(
                Convert.FromBase64String(value));
        }
    }
}