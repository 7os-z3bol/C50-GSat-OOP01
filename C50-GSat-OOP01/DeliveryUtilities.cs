using System;

namespace C50_GSat_OOP05
{
    #region DeliveryUtilities (static class)
    /// <summary>Static class: cannot be instantiated; only static members.</summary>
    public static class DeliveryUtilities
    {
        public static void PrintSeparator(char symbol = '=')
        {
            Console.WriteLine(new string(symbol, 42));
        }

        // Prints: separator / title / separator
        public static void PrintTitle(string title, char symbol = '=')
        {
            PrintSeparator(symbol);
            Console.WriteLine(title);
            PrintSeparator(symbol);
        }

        public static void PrintSystemTitle()
        {
            PrintTitle("Smart Delivery Management System");
        }
    }
    #endregion
}