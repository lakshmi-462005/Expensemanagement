using System;

namespace Expensemanagement
{
    public class ExpenseValidator
    {
        public static bool IsValidTitle(string title)
        {
            return !string.IsNullOrWhiteSpace(title);
        }

        public static bool IsValidAmount(decimal amount)
        {
            return amount > 0;
        }

        public static bool IsValidDate(DateTime date)
        {
            return date.Date <= DateTime.Today;
        }

        public static bool IsValidCategory(string category)
        {
            return Category.GetCategories().Contains(category);
        }
    }
}
