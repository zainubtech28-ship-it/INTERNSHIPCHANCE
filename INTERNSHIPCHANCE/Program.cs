using System;

namespace INTERNSHIPCHANCE
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            ExpenseService service = new ExpenseService();
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine("     EXPENSE MANAGEMENT SYSTEM");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Add expense");
                Console.WriteLine("2. View all records");
                Console.WriteLine("3. Search/filter records");
                Console.WriteLine("4. Edit record");
                Console.WriteLine("5. Delete record");
                Console.WriteLine("6. Monthly summary and largest expense");
                Console.WriteLine("7. Set monthly budget");
                Console.WriteLine("8. Sort records");
                Console.WriteLine("9. Add income");
                Console.WriteLine("10. Export monthly report");
                Console.WriteLine("11. Save and exit");
                Console.WriteLine("====================================");
                Console.Write("Choose an option (1-11): ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        service.AddExpense();
                        break;
                    case "2":
                        service.ViewAllTransactions();
                        break;
                    case "3":
                        service.SearchAndFilterTransactions();
                        break;
                    case "4":
                        service.EditTransaction();
                        break;
                    case "5":
                        service.DeleteTransaction();
                        break;
                    case "6":
                        service.ShowSummary();
                        break;
                    case "7":
                        service.SetMonthlyBudget();
                        break;
                    case "8":
                        service.SortTransactions();
                        break;
                    case "9":
                        service.AddIncome();
                        break;
                    case "10":
                        service.ExportReport();
                        break;
                    case "11":
                        service.SaveChanges();
                        Console.WriteLine("Data saved. Goodbye!");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Enter a number from 1 to 11.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine();
                    Console.WriteLine("Press any key to return to the menu.");
                    Console.ReadKey();
                }
            }
        }
    }
}