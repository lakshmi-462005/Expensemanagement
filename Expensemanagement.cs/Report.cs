using System;
using System.Collections.Generic;
using System.Linq;

namespace Expensemanagement
{
    public class Report
    {
        // TOTAL EXPENSE
        public static void DisplayTotal(List<Expense> expenses)
        {
            decimal total = expenses.Sum(e => e.Amount);

            Console.WriteLine("\nTotal Expenses: Rs." + total);
        }

        // CATEGORY-WISE REPORT
        public static void DisplayCategoryReport(
            List<Expense> expenses)
        {
            Console.WriteLine("\nCATEGORY-WISE REPORT");

            var result = expenses.GroupBy(e => e.Category);

            foreach (var group in result)
            {
                Console.WriteLine(
                    group.Key + " : Rs." +
                    group.Sum(e => e.Amount)
                );
            }
        }

        // MONTHLY REPORT
        public static void DisplayMonthlyReport(
            List<Expense> expenses)
        {
            Console.WriteLine("\nMONTHLY REPORT");

            var result = expenses.GroupBy(
                e => new { e.Date.Year, e.Date.Month }
            );

            foreach (var group in result)
            {
                Console.WriteLine(
                    group.Key.Month + "/" +
                    group.Key.Year + " : Rs." +
                    group.Sum(e => e.Amount)
                );
            }
        }
    }
}
