using C50_GSat_OOP05;
using System;

namespace C50_GSat_OOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region a, b, c - Create the shipments
            // a. Create one StandardShipment.
            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));

            // b. Create one ExpressShipment.
            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Giza", "Pyramids Road", 7), 30);

            // c. Create one InternationalShipment.
            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120, new DeliveryAddress("Alexandria", "Corniche Road", 3),
                "Germany", 100);
            #endregion

            #region d - Add all shipments to the DeliveryCenter
            DeliveryCenter center = new DeliveryCenter("Cairo Center");
            center.Driver = new Driver(1, "Ahmed Mohamed", "01012345678");

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);
            #endregion

            #region e - Print all shipment details
            PrintLine('=');
            Console.WriteLine("Delivery Center");
            PrintLine('=');
            center.PrintAllShipments();
            #endregion

            #region f - Print the tracking status of every shipment
            PrintLine('=');
            Console.WriteLine("Tracking Status");
            Console.WriteLine();
            center.PrintTrackingStatuses();
            #endregion

            #region g - Print the insurance cost of every shipment
            PrintLine('=');
            Console.WriteLine("Insurance");
            Console.WriteLine();
            DeliveryReport.PrintInsurance(standard);
            DeliveryReport.PrintInsurance(express);
            DeliveryReport.PrintInsurance(international);
            #endregion

            #region h - ITrackable[] array
            PrintLine('=');
            Console.WriteLine("ITrackable[] Array");
            Console.WriteLine();
            ITrackable[] trackables = { standard, express, international };
            foreach (ITrackable item in trackables)
                Console.WriteLine(item.GetTrackingStatus());      // interface polymorphism
            #endregion

            #region i - IInsurable[] array
            PrintLine('=');
            Console.WriteLine("IInsurable[] Array");
            Console.WriteLine();
            IInsurable[] insurables = { standard, express, international };
            foreach (IInsurable item in insurables)
                Console.WriteLine($"Insurance value: {item.CalculateInsurance():F2} EGP");
            #endregion

            #region Features from Assignment 03 (still working)
            PrintLine('=');
            Console.WriteLine("Assignment 03 features");
            Console.WriteLine();

            standard.UpdateWeight(5);
            standard.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");
            Console.WriteLine();

            new PriorityInternationalShipment("SH005", "Medicine", 1, 200,
                new DeliveryAddress("Cairo", "Zamalek", 4), "France", 50).GenerateCustomsReport();
            Console.WriteLine();

            // Shipment is abstract now, so this line would NOT compile:
            // Shipment s = new Shipment("SH999");   // error CS0144
            #endregion

            PrintLine('=');
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            Console.ReadKey();
        }

        private static void PrintLine(char c)
        {
            Console.WriteLine(new string(c, 42));
        }
    }
}