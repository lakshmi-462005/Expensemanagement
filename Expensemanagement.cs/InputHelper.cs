using System;

namespace Expensemanagement
{
    public class InputHelper
    {
        public static string ReadString(string message)
        {
            string value;

            do
            {
                Console.Write(message);
                value = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Input cannot be empty!");
                }

            } while (string.IsNullOrWhiteSpace(value));

            return value.Trim();
        }

        public static int ReadInt(string message)
        {
            int value;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out value))
                {
                    return value;
                }

                Console.WriteLine("Enter a valid number!");
            }
        }

        public static decimal ReadDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value)
                    && value > 0)
                {
                    return value;
                }

                Console.WriteLine("Enter a valid positive amount!");
            }
        }

        public static DateTime ReadDate(string message)
        {
            DateTime date;

            while (true)
            {
                Console.Write(message);

                if (DateTime.TryParse(Console.ReadLine(), out date)
                    && date.Date <= DateTime.Today)
                {
                    return date;
                }

                Console.WriteLine("Enter a valid date!");
            }
        }
    }
}
