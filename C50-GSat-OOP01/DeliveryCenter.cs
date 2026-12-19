using C50_GSat_OOP01;
using System;

namespace C50_GSat_OOP01
{
    public class DeliveryCenter
    {
        #region Fields
        private const int Capacity = 20;
        private readonly Shipment[] _shipments = new Shipment[Capacity];
        private string _centerName = "Unnamed Center";
        #endregion

        #region Properties
        public string CenterName
        {
            get { return _centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _centerName = value;
            }
        }

        // Aggregation: the Driver exists independently of the center.
        public Driver Driver { get; set; }
        #endregion

        #region Constructors
        public DeliveryCenter()
        {
        }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }
        #endregion

        #region Indexers
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= Capacity)
                    return null;

                return _shipments[index];
            }
            set
            {
                if (index < 0 || index >= Capacity)
                    return;

                _shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                int position = FindPosition(trackingCode);
                return position >= 0 ? _shipments[position] : null;
            }
        }
        #endregion

        #region Add / Remove
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < Capacity; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            int position = FindPosition(trackingCode);
            if (position < 0)
                return false;

            _shipments[position] = null;
            return true;
        }
        #endregion

        #region Printing
        public void PrintAllShipments()
        {
            foreach (Shipment shipment in _shipments)
            {
                if (shipment == null)
                    continue;

                Console.WriteLine();
                shipment.PrintShipment();
                Console.WriteLine();
                Console.WriteLine(new string('-', 42));
            }
        }

        // Loops through all shipments and prints their status using ITrackable.
        public void PrintTrackingStatuses()
        {
            foreach (Shipment shipment in _shipments)
            {
                if (shipment is ITrackable trackable)
                    DeliveryReport.PrintShipment(trackable);
            }
        }
        #endregion

        #region Private Helpers
        private int FindPosition(string trackingCode)
        {
            for (int i = 0; i < Capacity; i++)
            {
                if (_shipments[i] != null &&
                    string.Equals(_shipments[i].TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }
        #endregion
    }
}