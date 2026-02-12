using System;
using System.Collections.Generic;
using static System.Console;

namespace StarRating
{
    public class Program
    {
        public static List<string> GetStarRating(double rating)
        {
            rating = Math.Max(0, Math.Min(5, rating));

            List<string> stars = new List<string>();

            int full = (int)rating;
            double decimalValue = rating - full;

            for (int i = 0; i < full; i++)
            {
                stars.Add("full");
            }

            if (decimalValue > 0 && stars.Count < 5)
            {
                stars.Add("half");
            }

            while (stars.Count < 5)
            {
                stars.Add("empty");
            }

            return stars;
        }


        static void Main()
        {
            Write("Enter your rating between 0 and 5 (ensure you use the ',' and not the '.' for the decimal values): ");
            string input = ReadLine();

            if (double.TryParse(input, out double rating))
            {
                List<string> stars = GetStarRating(rating);
                WriteLine(string.Join(" ", stars));
            }
            else
            {
                WriteLine("Invalid input. Please enter a numeric value.");
            }
        }
    }
}