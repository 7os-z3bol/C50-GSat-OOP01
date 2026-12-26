using C50_GSat_OOP05;
using System;

namespace C50_GSat_OOP05
{
    /// <summary>Static report class that works with the interfaces, not the concrete classes.</summary>
    public static class DeliveryReport
    {
        #region Tracking Report
        // Prints the tracking status of any shipment.
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }
        #endregion

        #region Insurance Report
        // Prints the insurance cost of any shipment.
        public static void PrintInsurance(IInsurable shipment)
        {
            string name = shipment is Shipment s ? s.ShipmentTypeName : "Shipment";
            Console.WriteLine($"{name} Insurance : {shipment.CalculateInsurance():F2} EGP");
        }
        #endregion
    }
}