using C50_GSat_OOP05;
using System;

namespace C50_GSat_OOP05
{
    /// <summary>Static helper class that demonstrates dynamic binding.</summary>
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            // The override that matches the object's REAL type runs automatically.
            shipment.PrintShipment();
            Console.WriteLine();
            Console.WriteLine($"{shipment.ShipmentTypeName} Printed Successfully.");
        }
    }
}