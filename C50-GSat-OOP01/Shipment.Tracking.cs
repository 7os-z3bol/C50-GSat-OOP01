using System;

namespace C50_GSat_OOP05
{
    /// <summary>Tracking part of the partial Shipment class. Every shipment type is ITrackable through it.</summary>
    public abstract partial class Shipment : ITrackable
    {
        #region Tracking Status
        // Every new shipment starts as "Ready".
        public string TrackingStatus { get; private set; } = "Ready";

        // Lets a child class set its starting status without raising the "changed" message.
        protected void InitializeTrackingStatus(string status)
        {
            if (IsValidText(status))
                TrackingStatus = status;
        }
        #endregion

        #region Partial Method Declaration
        partial void OnTrackingStatusChanged(string newStatus);
        #endregion

        #region ITrackable Implementation
        public string GetTrackingStatus()
        {
            if (string.Equals(TrackingStatus, "Delivered", StringComparison.OrdinalIgnoreCase))
                return $"Shipment {TrackingCode} has been Delivered.";

            return $"Shipment {TrackingCode} is {TrackingStatus}.";
        }
        #endregion

        #region Update Tracking Status
        public void UpdateTrackingStatus(string newStatus)
        {
            if (!IsValidText(newStatus))
                return;

            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);      // calls the implementation in Shipment.cs
        }
        #endregion
    }
}