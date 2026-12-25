using C50_GSat_OOP05;
using System;

namespace C50_GSat_OOP05
{
    /// <summary>
    /// Abstract base class: it cannot be instantiated directly.
    /// Each shipment type must implement EstimatedCost and PrintShipment().
    /// </summary>
    public abstract class Shipment
    {
        #region Fields
        private string _trackingCode = "UNKNOWN";
        private string _description = "Unknown";
        private decimal _weight = 1;
        private decimal _deliveryFee = 50;
        #endregion

        #region Properties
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

        public virtual string ShipmentTypeName
        {
            get { return "Shipment"; }
        }
        #endregion

        #region Abstract Members
        // Each shipment type calculates its own estimated cost.
        public abstract decimal EstimatedCost { get; }

        // Each shipment type prints its own information.
        public abstract void PrintShipment();
        #endregion

        #region Constructors
        protected Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        protected Shipment(string trackingCode, string description, decimal weight,
                           decimal deliveryFee, DeliveryAddress destination)
        {
            if (IsValidText(trackingCode))
                _trackingCode = trackingCode;

            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }
        #endregion

        #region Public Methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        // Overload 1: updates the weight.
        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        // Overload 2: updates the weight after adding the extra packing weight.
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (extraPackingWeight < 0)
                return;

            Weight = newWeight + extraPackingWeight;
        }
        #endregion

        #region Protected Helpers
        // DeliveryFee + (Weight x 5): reused by the child classes.
        protected decimal CalculateBaseCost()
        {
            return DeliveryFee + (Weight * 5);
        }

        protected static bool IsValidText(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        protected static void PrintLine(string label, object value, int width = 14)
        {
            Console.WriteLine($"{label.PadRight(width)}: {value}");
        }
        #endregion
    }
}