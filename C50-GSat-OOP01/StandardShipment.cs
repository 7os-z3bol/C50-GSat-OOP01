namespace C50_GSat_OOP01
{
    public class StandardShipment : Shipment
    {
        // constructor chaining: base(...) -> Shipment
        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        // EstimatedCost is NOT overridden: it uses the inherited calculation.

        public override string ShipmentTypeName
        {
            get { return "Standard Shipment"; }
        }

        public override void PrintShipment()
        {
            // Standard prints exactly the base set of fields under its own title.
            base.PrintShipment();
        }
    }
}