namespace C50_GSat_OOP05
{
    /// <summary>
    /// Driver is used in an AGGREGATION relationship with DeliveryCenter:
    /// it is created outside the center and can exist independently of it.
    /// </summary>
    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }
}