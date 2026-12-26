using C50_GSat_OOP05;
using System;

namespace C50_GSat_OOP05
{
    #region ShipmentExtensions (static class)
    public static class ShipmentExtensions
    {
        // SH001 | Standard | 3 KG | In Transit
        public static string GetSummary(this Shipment shipment)
        {
            string type = shipment.ShipmentTypeName.Replace(" Shipment", "");
            return $"{shipment.TrackingCode} | {type} | {shipment.Weight} KG | {shipment.TrackingStatus}";
        }

        // true only when the tracking status is Delivered
        public static bool IsDelivered(this Shipment shipment)
        {
            return string.Equals(shipment.TrackingStatus, "Delivered", StringComparison.OrdinalIgnoreCase);
        }
    }
    #endregion
}