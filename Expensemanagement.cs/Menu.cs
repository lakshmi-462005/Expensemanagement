using Expensemanagement;
using System;

namespace ExpenseManagementSystem
{
    public class Menu
    {
        private ExpenseService service;

        public Menu(ExpenseService service)
        {
            this.service = service;
        }

        public void Run()
        {
            bool running = true;

            while (running)
            {
                try
                {
                    Console.WriteLine("\n================================");
                    Console.WriteLine("     EXPENSE MANAGEMENT SYSTEM");
                    Console.WriteLine("================================");
                    Console.WriteLine("1. Add Expense");
                    Console.WriteLine("2. View Expenses");
                    Console.WriteLine("3. Update Expense");
                    Console.WriteLine("4. Delete Expense");
                    Console.WriteLine("5. Search Expense");
                    Console.WriteLine("6. Total Expense");
                    Console.WriteLine("7. Expense Reports");
                    Console.WriteLine("8. Exit");
                    Console.WriteLine("================================");

                    int choice = InputHelper.ReadInt("Enter choice: ");

                    switch (choice)
                    {
                        case 1:
                            service.AddExpense();
                            break;

                        case 2:
                            service.ViewExpenses();
                            break;

                        case 3:
                            service.UpdateExpense();
                            break;

                        case 4:
                            service.DeleteExpense();
                            break;

                        case 5:
                            service.SearchExpense();
                            break;

                        case 6:
                            Report.DisplayTotal(
                                serviceManagerExpenses());

                            break;

                        case 7:
                            service.ShowReports();
                            break;

                        case 8:
                            running = false;
                            Console.WriteLine("Thank you!");
                            break;

                        default:
                            Console.WriteLine("Invalid choice!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        "An error occurred: " + ex.Message);
                }
            }
        }

        private System.Collections.Generic.List<Expense>
            serviceManagerExpenses()
        {
            return service.GetExpenses();
        }
    }
}
