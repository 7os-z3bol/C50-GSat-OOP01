using C50_GSat_OOP01;

namespace C50_GSat_OOP01
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        // constructor chaining: base(...) -> InternationalShipment -> Shipment
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight,
                                             decimal deliveryFee, DeliveryAddress destination,
                                             string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination,
                   destinationCountry, customsFee)
        {
        }

        // SEALED METHOD: this override cannot be overridden again by any child class.
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"Priority Customs Report - {TrackingCode}");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            Console.WriteLine("Status              : Priority clearance (fast track)");
        }
    }
}