using C50_GSat_OOP05;
using System;

namespace C50_GSat_OOP05
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        #region Constructors
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight,
                                             decimal deliveryFee, DeliveryAddress destination,
                                             string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination,
                   destinationCountry, customsFee)
        {
        }
        #endregion

        #region Sealed Method
        // The override is sealed: no child class can override it again.
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"Priority Customs Report - {TrackingCode}");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            Console.WriteLine("Status              : Priority clearance (fast track)");
        }
        #endregion
    }
}