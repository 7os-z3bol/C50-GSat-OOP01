using System;

namespace C50_GSat_OOP01
{
    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        #region Fields
        private decimal _extraFee;
        #endregion

        #region Properties
        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }
        #endregion

        #region Constructors
        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        #endregion

        #region Shipment Implementation
        public override string ShipmentTypeName
        {
            get { return "Express Shipment"; }
        }

        // DeliveryFee + (Weight x 5) + ExtraFee
        public override decimal EstimatedCost
        {
            get { return CalculateBaseCost() + ExtraFee; }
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
        #endregion

        #region ITrackable Implementation
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }
        #endregion

        #region IInsurable Implementation
        // 8% of EstimatedCost
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
        #endregion
    }
}