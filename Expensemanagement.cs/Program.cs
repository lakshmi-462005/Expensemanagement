using Expensemanagement;
using System;

namespace ExpenseManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                ExpenseManager manager = new ExpenseManager();

                ExpenseService service =
                    new ExpenseService(manager);

                Menu menu = new Menu(service);

                menu.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Application Error: " + ex.Message);
            }
        }
    }
}