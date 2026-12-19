using System;
using System.Collections.Generic;

namespace Expensemanagement
{
    public class Category
    {
        public static List<string> GetCategories()
        {
            return new List<string>()
            {
                "Food",
                "Travel",
                "Shopping",
                "Education",
                "Medical",
                "Others"
            };
        }

        public static string GetCategoryByChoice(int choice)
        {
            List<string> categories = GetCategories();

            if (choice >= 1 && choice <= categories.Count)
            {
                return categories[choice - 1];
            }

            return "";
        }

        public static void DisplayCategories()
        {
            List<string> categories = GetCategories();

            Console.WriteLine("\nEXPENSE CATEGORIES");

            for (int i = 0; i < categories.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {categories[i]}");
            }
        }
    }
}
