
using System;
using System.Collections.Generic;

namespace Expensemanagement
{
    public class ExpenseService
    {
        private ExpenseManager manager;

        public ExpenseService(ExpenseManager manager)
        {
            this.manager = manager;
        }

        // ADD EXPENSE
        public void AddExpense()
        {
            string title = InputHelper.ReadString("Enter title: ");

            decimal amount = InputHelper.ReadDecimal("Enter amount: ");

            Category.DisplayCategories();

            int choice;
            string category;

            do
            {
                choice = InputHelper.ReadInt("Select category: ");

                category = Category.GetCategoryByChoice(choice);

                if (string.IsNullOrEmpty(category))
                {
                    Console.WriteLine("Invalid category choice!");
                }

            } while (string.IsNullOrEmpty(category));

            DateTime date = InputHelper.ReadDate(
                "Enter date (dd/MM/yyyy): ");

            if (!ExpenseValidator.IsValidTitle(title) ||
                !ExpenseValidator.IsValidAmount(amount) ||
                !ExpenseValidator.IsValidDate(date) ||
                !ExpenseValidator.IsValidCategory(category))
            {
                Console.WriteLine("Invalid expense details!");
                return;
            }

            Expense expense = new Expense(
                0, title, amount, category, date);

            manager.AddExpense(expense);
        }

        // VIEW EXPENSES
        public void ViewExpenses()
        {
            List<Expense> expenses = manager.GetAllExpenses();

            Console.WriteLine("\nALL EXPENSES");

            if (expenses.Count == 0)
            {
                Console.WriteLine("No expenses found!");
                return;
            }

            foreach (Expense e in expenses)
            {
                Console.WriteLine(
                    $"ID: {e.Id} | Title: {e.Title} | " +
                    $"Amount: Rs.{e.Amount} | " +
                    $"Category: {e.Category} | " +
                    $"Date: {e.Date:dd/MM/yyyy}");
            }
        }

        // UPDATE EXPENSE
        public void UpdateExpense()
        {
            int id = InputHelper.ReadInt("Enter expense ID: ");

            Expense existing = manager.FindExpense(id);

            if (existing == null)
            {
                Console.WriteLine("Expense not found!");
                return;
            }

            string title = InputHelper.ReadString("Enter new title: ");

            decimal amount = InputHelper.ReadDecimal(
                "Enter new amount: ");

            Category.DisplayCategories();

            int choice;
            string category;

            do
            {
                choice = InputHelper.ReadInt("Select new category: ");

                category = Category.GetCategoryByChoice(choice);

                if (string.IsNullOrEmpty(category))
                {
                    Console.WriteLine("Invalid category!");
                }

            } while (string.IsNullOrEmpty(category));

            DateTime date = InputHelper.ReadDate("Enter new date: ");

            bool result = manager.UpdateExpense(
                id, title, amount, category, date);

            Console.WriteLine(result
                ? "Expense updated successfully!"
                : "Update failed!");
        }

        // DELETE EXPENSE
        public void DeleteExpense()
        {
            int id = InputHelper.ReadInt("Enter expense ID: ");

            bool result = manager.DeleteExpense(id);

            Console.WriteLine(result
                ? "Expense deleted successfully!"
                : "Expense not found!");
        }

        // SEARCH EXPENSE
        public void SearchExpense()
        {
            int id = InputHelper.ReadInt("Enter expense ID: ");

            Expense expense = manager.FindExpense(id);

            if (expense == null)
            {
                Console.WriteLine("Expense not found!");
            }
            else
            {
                Console.WriteLine(
                    $"ID: {expense.Id}\n" +
                    $"Title: {expense.Title}\n" +
                    $"Amount: Rs.{expense.Amount}\n" +
                    $"Category: {expense.Category}\n" +
                    $"Date: {expense.Date:dd/MM/yyyy}");
            }
        }

        // REPORTS
        public void ShowReports()
        {
            List<Expense> expenses = manager.GetAllExpenses();

            Report.DisplayTotal(expenses);

            Report.DisplayCategoryReport(expenses);

            Report.DisplayMonthlyReport(expenses);
        }

        // GET EXPENSES
        public List<Expense> GetExpenses()
        {
            return manager.GetAllExpenses();
        }
    }
}
