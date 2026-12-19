
using System;
using System.Collections.Generic;
using System.IO;

namespace Expensemanagement
{
    public class FileManager
    {
        private static string filePath = "expenses.txt";

        public static void SaveExpenses(List<Expense> expenses)
        {
            try
            {
                List<string> lines = new List<string>();

                foreach (Expense e in expenses)
                {
                    string line = e.Id + "|" +
                                  e.Title + "|" +
                                  e.Amount + "|" +
                                  e.Category + "|" +
                                  e.Date.ToString("dd/MM/yyyy");

                    lines.Add(line);
                }

                File.WriteAllLines(filePath, lines);

                Console.WriteLine("Data saved successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Saving Error: " + ex.Message);
            }
        }

        public static List<Expense> LoadExpenses()
        {
            List<Expense> expenses = new List<Expense>();

            try
            {
                if (File.Exists(filePath))
                {
                    string[] lines = File.ReadAllLines(filePath);

                    foreach (string line in lines)
                    {
                        string[] data = line.Split('|');

                        if (data.Length == 5)
                        {
                            Expense e = new Expense();

                            e.Id = int.Parse(data[0]);
                            e.Title = data[1];
                            e.Amount = decimal.Parse(data[2]);
                            e.Category = data[3];
                            e.Date = DateTime.ParseExact(
                                data[4],
                                "dd/MM/yyyy",
                                System.Globalization.CultureInfo.InvariantCulture
                            );

                            expenses.Add(e);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Loading Error: " + ex.Message);
            }

            return expenses;
        }
    }
}
