using System;

namespace C50_GSat_OOP01
{
    /// <summary>
    /// Base class. Polymorphic members: ShipmentTypeName, EstimatedCost, PrintShipment().
    /// COMPOSITION: a Shipment owns exactly one DeliveryAddress (Destination);
    /// the address is a struct stored inside the shipment, so it cannot outlive it.
    /// </summary>
    public class Shipment
    {
        // ---- private fields ----
        private string _trackingCode = "UNKNOWN";
        private string _description = "Unknown";
        private decimal _weight = 1;
        private decimal _deliveryFee = 50;

        // ---- properties ----
        public string TrackingCode
        {
            get { return _trackingCode; }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (IsValidText(value))
                    _description = value;
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        // virtual: each child class can calculate its own cost
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        // virtual: the name shown in the printed output
        public virtual string ShipmentTypeName
        {
            get { return "Shipment"; }
        }

        // ---- constructors (overloading) ----
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        public Shipment(string trackingCode, string description, decimal weight,
                        decimal deliveryFee, DeliveryAddress destination)
        {
            if (IsValidText(trackingCode))
                _trackingCode = trackingCode;

            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // ---- methods ----
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        // ---- Method Overloading: two versions of the weight-update method ----

        // 1) Updates the shipment weight.
        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        // 2) Updates the shipment weight after adding the extra packing weight.
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (extraPackingWeight < 0)
                return;                                  // invalid => keep previous value

            Weight = newWeight + extraPackingWeight;
        }

        // virtual: every child class overrides it
        public virtual void PrintShipment()
        {
            Console.WriteLine(ShipmentTypeName);
            Console.WriteLine();
            PrintLine("Tracking Code", TrackingCode);
            PrintLine("Description", Description);
            PrintLine("Weight", $"{Weight} KG");
            PrintLine("Delivery Fee", $"{DeliveryFee} EGP");
            PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
        }

        // ---- helpers shared with the child classes ----
        protected static bool IsValidText(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        protected static void PrintLine(string label, object value, int width = 14)
        {
            Console.WriteLine($"{label.PadRight(width)}: {value}");
        }
    }
}