using C50_GSat_OOP05;

namespace C50_GSat_OOP05
{   
    /// <summary>Sealed class from Assignment 03 - now also implements the abstract members and interfaces.</summary>
    public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
    {
        #region Constructors
        public CompletedShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        #endregion

        #region Shipment Implementation
        public override string ShipmentTypeName
        {
            get { return "Completed Shipment"; }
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
            PrintLine("Status", "Delivered");
        }
        #endregion

        #region ITrackable Implementation
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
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