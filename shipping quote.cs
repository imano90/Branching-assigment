using System;

namespace PackageExpress
{
    class Program
    {
        static void Main(string[] args)
        {
            // The first line of the program must be a specific welcome message
            Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

            // Prompt the user for the package weight
            Console.WriteLine("Please enter the package weight:");
            decimal weight = Convert.ToDecimal(Console.ReadLine());

            // Requirement: If weight is greater than 50, display error and terminate
            if (weight > 50)
            {
                Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
            }
            else
            {
                // Prompt user for the three dimensions
                Console.WriteLine("Please enter the package width:");
                decimal width = Convert.ToDecimal(Console.ReadLine());

                Console.WriteLine("Please enter the package height:");
                decimal height = Convert.ToDecimal(Console.ReadLine());

                Console.WriteLine("Please enter the package length:");
                decimal length = Convert.ToDecimal(Console.ReadLine());

                // Requirement: If dimensions total (sum) is greater than 50, display error and terminate
                if ((width + height + length) > 50)
                {
                    Console.WriteLine("Package too big to be shipped via Package Express.");
                }
                else
                {
                    // Calculation: (Width * Height * Length * Weight) / 100
                    decimal volume = width * height * length;
                    decimal quote = (volume * weight) / 100;

                    // Display the final quote formatted as a dollar amount
                    // The :F2 format specifier ensures two decimal places
                    Console.WriteLine($"Your estimated total for shipping this package is: ${quote:F2}");
                    Console.WriteLine("Thank you!");
                }
            }

            // Optional: Keeps the console window open until a key is pressed
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}

