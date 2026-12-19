using C50_GSat_OOP01;
using System;

namespace C50_GSat_OOP01
{
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        #region Constructors
        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        #endregion

        #region Shipment Implementation
        public override string ShipmentTypeName
        {
            get { return "Standard Shipment"; }
        }

        public override decimal EstimatedCost
        {
            get { return CalculateBaseCost(); }
        }

        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentTypeName);
            Console.WriteLine();
            PrintLine("Tracking Code", TrackingCode);
            PrintLine("Description", Description);
            PrintLine("Weight", $"{Weight} KG");
            PrintLine("Delivery Fee", $"{DeliveryFee} EGP");
            PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
        }
        #endregion

        #region ITrackable Implementation
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }
        #endregion

        #region IInsurable Implementation
        // 5% of EstimatedCost
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
        #endregion
    }
}