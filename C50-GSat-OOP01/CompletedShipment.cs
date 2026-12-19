using C50_GSat_OOP01;
using System;

namespace C50_GSat_OOP01
{
    /// <summary>SEALED CLASS: no other class can inherit from CompletedShipment.</summary>
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override string ShipmentTypeName
        {
            get { return "Completed Shipment"; }
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            PrintLine("Status", "Delivered");
        }
    }
}