using System;
using System.Globalization;

// Define the class that contains the shipping quote application.
class Program
{
    // Start the console application and execute the shipping quote workflow.
    static void Main(string[] args)
    {
        // Display the welcome message.
        Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

        // Ask the user to enter the package weight.
        Console.WriteLine("Please enter the package weight:");
        decimal weight = decimal.Parse(Console.ReadLine());

        // Check if the package weight is greater than 50.
        if (weight > 50)
        {
            Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
            return;
        }

        // Ask the user to enter the package width.
        Console.WriteLine("Please enter the package width:");
        decimal width = decimal.Parse(Console.ReadLine());

        // Ask the user to enter the package height.
        Console.WriteLine("Please enter the package height:");
        decimal height = decimal.Parse(Console.ReadLine());

        // Ask the user to enter the package length.
        Console.WriteLine("Please enter the package length:");
        decimal length = decimal.Parse(Console.ReadLine());

        // Calculate the total dimensions of the package.
        decimal totalDimensions = width + height + length;

        // Check if the total dimensions are greater than 50.
        if (totalDimensions > 50)
        {
            Console.WriteLine("Package too big to be shipped via Package Express.");
            return;
        }

        // Calculate the shipping quote.
        decimal quote = (width * height * length * weight) / 100;

        // Display the shipping quote in dollar currency format.
        Console.WriteLine("Your estimated total for shipping this package is: " +
            quote.ToString("C2", CultureInfo.GetCultureInfo("en-US")));

        // Display the thank-you message.
        Console.WriteLine("Thank you!");
    }
}
