using System;

namespace Day04part02
{
    internal class Program
    {
        enum DayOfWeek
        {
            Monday = 1,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday,
            Sunday
        }
        static void Main(string[] args)
        {
            Console.Write("Enter a number (1-7) to get the day of the week: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int dayNumber) && dayNumber >= 1 && dayNumber <= 7)
            {
                DayOfWeek day = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), dayNumber.ToString());

                Console.WriteLine($"The day is: {day}");
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter a number between 1 and 7.");
            }
        }
    }
}
