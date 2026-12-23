using System;

namespace SmartDeliverySystem;

public static class DeliveryUtilities
{
    public static void PrintSeparator(char symbol = '=')
    {
        Console.WriteLine(new string(symbol, 42));
    }

    public static void PrintSystemTitle(string title = "Smart Delivery Management System")
    {
        Console.WriteLine();
        PrintSeparator();
        Console.WriteLine(title);
        PrintSeparator();
        Console.WriteLine();
    }
}
