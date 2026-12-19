using C50_GSat_OOP01;
using System;

namespace C50_GSat_OOP01
{
    public class DeliveryCenter
    {
        private const int Capacity = 20;
        private readonly Shipment[] _shipments = new Shipment[Capacity];
        private string _centerName = "Unnamed Center";

        public string CenterName
        {
            get { return _centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _centerName = value;
            }
        }

        // AGGREGATION: the Driver is created outside and only assigned to the center.
        // It can exist independently of the DeliveryCenter.
        public Driver Driver { get; set; }

        public DeliveryCenter()
        {
        }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        // ---- integer indexer ----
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

        // ---- string indexer ----
        public Shipment this[string trackingCode]
        {
            get
            {
                int position = FindPosition(trackingCode);
                return position >= 0 ? _shipments[position] : null;
            }
        }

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

        // Dynamic binding: just call PrintShipment() - no manual type-checking.
        public void PrintAllShipments()
        {
            foreach (Shipment shipment in _shipments)
            {
                if (shipment == null)
                    continue;

                Console.WriteLine(new string('-', 42));
                Console.WriteLine();
                shipment.PrintShipment();
                Console.WriteLine();
            }
        }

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
    }
}