using System;

namespace SmartDeliverySystem
{
    public abstract partial class Shipment
    {
        private string trackingStatus = "In Transit";

        public string TrackingStatus
        {
            get => trackingStatus;
            protected set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking status cannot be empty.");
                trackingStatus = value;
            }
        }

        public virtual string GetTrackingStatus() => trackingStatus;

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                throw new ArgumentException("Tracking status cannot be empty.");

            trackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}
