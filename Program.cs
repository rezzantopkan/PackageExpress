using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

        // Paket ağırlığı alınıyor
        Console.Write("Please enter the package weight: ");
        int weight = Convert.ToInt32(Console.ReadLine());
        if (weight > 50)
        {
            Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
            return;
        }

        // Paket boyutları alınıyor
        Console.Write("Please enter the package width: ");
        int width = Convert.ToInt32(Console.ReadLine());

        Console.Write("Please enter the package height: ");
        int height = Convert.ToInt32(Console.ReadLine());

        Console.Write("Please enter the package length: ");
        int length = Convert.ToInt32(Console.ReadLine());

        // Boyut kontrolü
        if (width + height + length > 50)
        {
            Console.WriteLine("Package too big to be shipped via Package Express.");
            return;
        }

        // Hesaplama
        int dimensions = width * height * length;       // (w*h*l)
        decimal quote = (dimensions * weight) / 100m;   // /100

        // Sonuç
        Console.WriteLine($"Your estimated total for shipping this package is: ${quote}");
        Console.WriteLine("Thank you!");
    }
}
