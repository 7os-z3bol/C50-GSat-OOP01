using C50_GSat_OOP05;
using System;

namespace C50_GSat_OOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Title + Static Constructor
            DeliveryUtilities.PrintSystemTitle();
            Console.WriteLine();

            // Accessing a static member makes the CLR run the static constructor automatically
            // ("Shipment System Initialized" is printed before the next line).
            Console.WriteLine($"Shipments before creation : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();
            #endregion

            #region Create Shipments + Static Counter
            DeliveryUtilities.PrintTitle("Creating Shipments...");
            Console.WriteLine();

            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));
            Console.WriteLine("Standard Shipment Created");

            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Giza", "Pyramids Road", 7), 30);
            Console.WriteLine("Express Shipment Created");

            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120, new DeliveryAddress("Alexandria", "Corniche Road", 3),
                "Germany", 100);
            Console.WriteLine("International Shipment Created");

            // Static method: called with the class name, no object needed.
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();
            #endregion

            #region Object Copying (reference assignment)
            DeliveryUtilities.PrintTitle("Object Copying");
            Console.WriteLine();

            Shipment shipment1 = standard;
            Shipment shipment2 = shipment1;               // copies the REFERENCE only

            Console.WriteLine($"Original Shipment  : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment  : {shipment2.TrackingCode}");
            Console.WriteLine();
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");

            Shipment realCopy = shipment1.CopyShipment(); // a real copy: a NEW object
            Console.WriteLine($"Same Object (after CopyShipment) : {ReferenceEquals(shipment1, realCopy)}");
            Console.WriteLine();
            #endregion

            #region Shallow Copy
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine("Shallow Copy");
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine();

            Shipment shallow = standard.ShallowCopy();
            Console.WriteLine($"Different Shipment objects : {!ReferenceEquals(standard, shallow)}");
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            shallow.Destination.City = "Giza";
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.Destination, shallow.Destination)}");
            Console.WriteLine();

            standard.Destination.City = "Cairo";          // restore the original address
            #endregion

            #region Deep Copy
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine("Deep Copy");
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine();

            Shipment deep = standard.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            deep.Destination.City = "Giza";
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.Destination, deep.Destination)}");
            Console.WriteLine();
            #endregion

            #region Tracking Status (partial method is called from UpdateTrackingStatus)
            DeliveryUtilities.PrintTitle("Tracking Status");
            Console.WriteLine();

            standard.UpdateTrackingStatus("In Transit");
            express.UpdateTrackingStatus("Out For Delivery");
            international.UpdateTrackingStatus("Delivered");
            Console.WriteLine();
            #endregion

            #region Extension Methods
            DeliveryUtilities.PrintTitle("Extension Methods");
            Console.WriteLine();

            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());
            Console.WriteLine();
            Console.WriteLine($"SH001 Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered : {international.IsDelivered()}");
            Console.WriteLine();
            #endregion

            #region Static Utilities
            DeliveryUtilities.PrintTitle("Static Utilities");
            Console.WriteLine();
            DeliveryUtilities.PrintTitle("Delivery Center", '-');
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();
            #endregion

            #region Partial Method
            DeliveryUtilities.PrintTitle("Partial Method");
            Console.WriteLine();

            // Declaration: Shipment.Tracking.cs | Implementation: Shipment.cs | Same class: Shipment
            standard.UpdateTrackingStatus("Delivered");
            Console.WriteLine($"SH001 Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine();
            #endregion

            #region Assignment 04 features (still working)
            DeliveryUtilities.PrintTitle("Assignment 04 Features");
            Console.WriteLine();

            DeliveryCenter center = new DeliveryCenter("Cairo Center");
            center.Driver = new Driver(1, "Ahmed Mohamed", "01012345678");
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            center.PrintAllShipments();

            Console.WriteLine("Tracking Status");
            center.PrintTrackingStatuses();
            Console.WriteLine();

            Console.WriteLine("Insurance");
            DeliveryReport.PrintInsurance(standard);
            DeliveryReport.PrintInsurance(express);
            DeliveryReport.PrintInsurance(international);
            Console.WriteLine();

            ITrackable[] trackables = { standard, express, international };
            foreach (ITrackable item in trackables)
                Console.WriteLine(item.GetTrackingStatus());

            IInsurable[] insurables = { standard, express, international };
            foreach (IInsurable item in insurables)
                Console.WriteLine($"Insurance value: {item.CalculateInsurance():F2} EGP");
            Console.WriteLine();
            #endregion

            DeliveryUtilities.PrintTitle("Assignment Completed");

            Console.ReadKey();
        }
    }
}