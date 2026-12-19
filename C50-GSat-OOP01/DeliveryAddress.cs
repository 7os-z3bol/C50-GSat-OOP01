namespace C50_GSat_OOP01
{
    /// <summary>DeliveryAddress (struct) - COMPOSITION: each Shipment owns exactly one address.</summary>
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        // Constructor that initializes all fields
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        // Returns the complete address as one string
        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }
}
