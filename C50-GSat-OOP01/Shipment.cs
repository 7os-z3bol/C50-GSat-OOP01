using C50_GSat_OOP05;
using System;

namespace C50_GSat_OOP05
{
    /// <summary>
    /// Main part of the partial abstract Shipment class.
    /// The tracking members live in Shipment.Tracking.cs.
    /// </summary>
    public abstract partial class Shipment
    {
        #region Static Members
        // Shared by ALL shipment objects.
        private static int TotalShipmentsCreated;

        // Static constructor: runs automatically once, before the first use of Shipment.
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
        #endregion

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

        // DeliveryAddress is a reference type now (class).
        public DeliveryAddress Destination { get; set; }

        public virtual string ShipmentTypeName
        {
            get { return "Shipment"; }
        }
        #endregion

        #region Abstract Members
        public abstract decimal EstimatedCost { get; }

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
            Destination = destination ?? new DeliveryAddress("Unknown", "Unknown", 0);

            // Every time a shipment is created, increment the shared counter.
            TotalShipmentsCreated++;
        }
        #endregion

        #region Public Methods (Assignments 01 - 04)
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (extraPackingWeight < 0)
                return;

            Weight = newWeight + extraPackingWeight;
        }
        #endregion

        #region Object Copying
        // Creates a real, independent copy of the current shipment (deep copy).
        public Shipment CopyShipment()
        {
            return DeepCopy();
        }

        // SHALLOW COPY: new Shipment object, but Destination still points to the SAME DeliveryAddress.
        // (MemberwiseClone does not run a constructor, so the static counter is not incremented.)
        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        // DEEP COPY: new Shipment object AND a new DeliveryAddress object.
        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
            return copy;
        }
        #endregion

        #region Partial Method Implementation
        // The declaration is in Shipment.Tracking.cs; the implementation is here.
        // Both belong to the same Shipment class.
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
        #endregion

        #region Protected Helpers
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