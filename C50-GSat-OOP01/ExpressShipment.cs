using C50_GSat_OOP01;
using System;

namespace C50_GSat_OOP01
{
    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }

        // constructor chaining: base(...) -> Shipment
        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override string ShipmentTypeName
        {
            get { return "Express Shipment"; }
        }

        // DeliveryFee + (Weight x 5) + ExtraFee
        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + ExtraFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentTypeName);
            Console.WriteLine();
            PrintLine("Tracking Code", TrackingCode);
            PrintLine("Description", Description);
            PrintLine("Weight", $"{Weight} KG");
            PrintLine("Delivery Fee", $"{DeliveryFee} EGP");
            PrintLine("Extra Fee", $"{ExtraFee} EGP");
            PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
        }
    }
}