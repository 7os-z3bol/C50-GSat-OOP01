namespace C50_GSat_OOP05
{
    #region DeliveryAddress
    /// <summary>
    /// DeliveryAddress is a CLASS from Assignment 05 on (it was a struct before),
    /// because shallow copy vs deep copy only makes sense with a reference type.
    /// </summary>
    public class DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }
    #endregion
}