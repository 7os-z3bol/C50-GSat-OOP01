using C50_GSat_OOP01;
using System;

namespace Assignment03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // a. Create a Driver.
            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");

            // b. Create a DeliveryCenter.
            DeliveryCenter center = new DeliveryCenter("Cairo Center");

            // c. Assign the Driver to the DeliveryCenter (aggregation).
            center.Driver = driver;

            // d. Create one StandardShipment.
            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));

            // e. Create one ExpressShipment.
            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Giza", "Pyramids Road", 7), 30);

            // f. Create one InternationalShipment.
            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120, new DeliveryAddress("Alexandria", "Corniche Road", 3),
                "Germany", 100);

            // g. Add all shipments to the DeliveryCenter.
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // h. Print all shipments using PrintAllShipments().
            PrintLine('=');
            Console.WriteLine("Delivery Center");
            PrintLine('=');
            Console.WriteLine();
            Console.WriteLine($"Driver : {center.Driver?.FullName ?? "Not assigned"}");
            Console.WriteLine();
            center.PrintAllShipments();

            // i. Call DeliveryHelper.PrintShipmentDetails() for each shipment.
            PrintLine('=');
            Console.WriteLine("Printing Using DeliveryHelper...");
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine();

            // j. Demonstrate both versions of UpdateWeight() (method overloading).
            PrintLine('=');
            Console.WriteLine("Updating Weight...");
            Console.WriteLine();
            Console.WriteLine($"Original Weight : {standard.Weight} KG");

            standard.UpdateWeight(5);                       // version 1
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");

            standard.UpdateWeight(5, 0.5m);                 // version 2 (5 + 0.5 packing)
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");

            // k. Build a Shipment[] holding mixed types and print all of them in a loop.
            PrintLine('=');
            Console.WriteLine("Printing Using Shipment[]...");
            Console.WriteLine();
            Shipment[] shipments = { standard, express, international };
            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();               // dynamic binding
                Console.WriteLine();
            }
            PrintLine('=');

            // l. Demonstrate the sealed class and the sealed method.
            Console.WriteLine("Sealed Class & Sealed Method Demo");
            Console.WriteLine();

            CompletedShipment completed = new CompletedShipment(
                "SH004", "Books", 2, 40, new DeliveryAddress("Cairo", "Nasr City", 9));
            completed.PrintShipment();
            Console.WriteLine();

            PriorityInternationalShipment priority = new PriorityInternationalShipment(
                "SH005", "Medicine", 1, 200, new DeliveryAddress("Cairo", "Zamalek", 4), "France", 50);
            priority.GenerateCustomsReport();               // sealed override runs
            Console.WriteLine();

            // --- Uncommenting any of the following gives a COMPILE ERROR: ---
            //
            // 1) A sealed class cannot be inherited:
            //    public class SpecialCompleted : CompletedShipment { }
            //    // error CS0509: cannot derive from sealed type 'CompletedShipment'
            //
            // 2) A sealed method cannot be overridden again:
            //    public class SuperPriority : PriorityInternationalShipment
            //    {
            //        public override void GenerateCustomsReport() { }
            //        // error CS0239: cannot override inherited member because it is sealed
            //    }

            Console.ReadKey();
        }

        private static void PrintLine(char c)
        {
            Console.WriteLine(new string(c, 42));
        }
    }
}