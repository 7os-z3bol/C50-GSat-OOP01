using C50_GSat_OOP01;
using System;

namespace C50_GSat_OOP01
{
    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        #region Fields
        private string _destinationCountry = "Unknown";
        private decimal _customsFee;
        #endregion

        #region Properties
        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (IsValidText(value))
                    _destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                    _customsFee = value;
            }
        }
        #endregion

        #region Constructors
        public InternationalShipment(string trackingCode, string description, decimal weight,
                                     decimal deliveryFee, DeliveryAddress destination,
                                     string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        #endregion

        #region Shipment Implementation
        public override string ShipmentTypeName
        {
            get { return "International Shipment"; }
        }

        // DeliveryFee + (Weight x 5) + CustomsFee
        public override decimal EstimatedCost
        {
            get { return CalculateBaseCost() + CustomsFee; }
        }

        public override void PrintShipment()
        {
            const int w = 19;
            Console.WriteLine(ShipmentTypeName);
            Console.WriteLine();
            PrintLine("Tracking Code", TrackingCode, w);
            PrintLine("Description", Description, w);
            PrintLine("Weight", $"{Weight} KG", w);
            PrintLine("Delivery Fee", $"{DeliveryFee} EGP", w);
            PrintLine("Destination Country", DestinationCountry, w);
            PrintLine("Customs Fee", $"{CustomsFee} EGP", w);
            PrintLine("Estimated Cost", $"{EstimatedCost} EGP", w);
        }
        #endregion

        #region Customs Report (virtual - from Assignment 03)
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report - {TrackingCode}");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            Console.WriteLine("Status              : Standard customs processing");
        }
        #endregion

        #region ITrackable Implementation
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }
        #endregion

        #region IInsurable Implementation
        // 12% of EstimatedCost
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
        #endregion
    }
}