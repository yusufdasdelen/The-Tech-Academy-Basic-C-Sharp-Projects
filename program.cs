using System;

class FreightQuoteTool
{
    static void Main()
    {
        Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

        // Request for the shipment weight input
        Console.WriteLine("Please enter the package weight:");
        if (!double.TryParse(Console.ReadLine(), out double itemWeight))
        {
            Console.WriteLine("Invalid input detected. Please enter a valid number.");
            return;
        }

        // Abort process if the weight limit is surpassed
        if (itemWeight > 50)
        {
            Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
            return;
        }

        // Collect width data from the user
        Console.WriteLine("Please enter the package width:");
        if (!double.TryParse(Console.ReadLine(), out double dimX))
        {
            Console.WriteLine("Invalid input detected. Please enter a valid number.");
            return;
        }

        // Collect height data from the user
        Console.WriteLine("Please enter the package height:");
        if (!double.TryParse(Console.ReadLine(), out double dimY))
        {
            Console.WriteLine("Invalid input detected. Please enter a valid number.");
            return;
        }

        // Collect length data from the user
        Console.WriteLine("Please enter the package length:");
        if (!double.TryParse(Console.ReadLine(), out double dimZ))
        {
            Console.WriteLine("Invalid input detected. Please enter a valid number.");
            return;
        }

        // Evaluate if dimensions exceed permitted threshold
        double dimensionCheck = dimX + dimY + dimZ;
        if (dimensionCheck > 50)
        {
            Console.WriteLine("Package too big to be shipped via Package Express.");
            return;
        }

        // Core calculation for shipping cost based on input parameters
        double shippingEstimate = (dimX * dimY * dimZ * itemWeight) / 100;

        // Output the calculated result to the user
        Console.WriteLine("Your estimated total for shipping this package is: ${0:0.00}", shippingEstimate);
        Console.WriteLine("Thank you!");
    }
}
