using System;

namespace SmartDelivery
{
    public abstract partial class Shipment
    {
        public string TrackingStatus { get; protected set; } = "Ready";

        public string GetTrackingStatus()
        {
            string verb = TrackingStatus == "Delivered" ? "has been" : "is";
            return $"Shipment {TrackingCode} {verb} {TrackingStatus}.";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                return;

            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}
