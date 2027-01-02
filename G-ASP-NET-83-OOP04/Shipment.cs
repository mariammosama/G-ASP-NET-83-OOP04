using System;

namespace SmartDeliverySystem
{
    public abstract partial class Shipment : ITrackable, IInsurable
    {
        public static int TotalShipmentsCreated;

        private string trackingCode = string.Empty;
        private string description = string.Empty;
        private decimal weight;
        private decimal deliveryFee;
        private DeliveryAddress destination = null!;

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        public string TrackingCode
        {
            get => trackingCode;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cannot be empty.");
                trackingCode = value;
            }
        }

        public string Description
        {
            get => description;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be empty.");
                description = value;
            }
        }

        public decimal Weight
        {
            get => weight;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than zero.");
                weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => deliveryFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery fee cannot be negative.");
                deliveryFee = value;
            }
        }

        public DeliveryAddress Destination
        {
            get => destination;
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(Destination), "Destination address cannot be null.");
                destination = value;
            }
        }

        public abstract decimal EstimatedCost { get; }

        protected Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            TotalShipmentsCreated++;
        }

        public Shipment CopyShipment()
        {
            return DeepCopy();
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            Shipment copiedShipment = (Shipment)MemberwiseClone();
            copiedShipment.destination = new DeliveryAddress(
                destination.Street,
                destination.City,
                destination.ZipCode
            );
            return copiedShipment;
        }

        public abstract void PrintShipment();
        public abstract decimal CalculateInsurance();

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}
