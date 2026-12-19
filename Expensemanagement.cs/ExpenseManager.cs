
using System;
using System.Collections.Generic;
using System.Linq;

namespace Expensemanagement
{
    public class ExpenseManager
    {
        private List<Expense> expenses;

        public ExpenseManager()
        {
            expenses = FileManager.LoadExpenses();
        }

        // CREATE
        public void AddExpense(Expense expense)
        {
            expense.Id = expenses.Count == 0
                ? 1
                : expenses.Max(e => e.Id) + 1;

            expenses.Add(expense);

            FileManager.SaveExpenses(expenses);

            Console.WriteLine("Expense added successfully!");
        }

        // READ
        public List<Expense> GetAllExpenses()
        {
            return expenses;
        }

        // SEARCH
        public Expense FindExpense(int id)
        {
            return expenses.FirstOrDefault(e => e.Id == id);
        }

        // UPDATE
        public bool UpdateExpense(
            int id,
            string title,
            decimal amount,
            string category,
            DateTime date)
        {
            Expense expense = FindExpense(id);

            if (expense == null)
            {
                return false;
            }

            expense.Title = title;
            expense.Amount = amount;
            expense.Category = category;
            expense.Date = date;

            FileManager.SaveExpenses(expenses);

            return true;
        }

        // DELETE
        public bool DeleteExpense(int id)
        {
            Expense expense = FindExpense(id);

            if (expense == null)
            {
                return false;
            }

            expenses.Remove(expense);

            FileManager.SaveExpenses(expenses);

            return true;
        }
    }
}
