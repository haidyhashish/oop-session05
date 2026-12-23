using System;

namespace SmartDelivery
{
    public class DeliveryAddress
    {
        public string? City { get; set; }
        public string? Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress()
        {
        }

        public DeliveryAddress(string? city, string? street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            if (City == null && Street == null)
                return "Not specified";

            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    public abstract partial class Shipment
    {
        private static int TotalShipmentsCreated;

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public static int GetTotalShipmentsCreated() => TotalShipmentsCreated;

        private string trackingCode = "UNKNOWN";
        private string description = "Unknown";
        private decimal weight = 1;
        private decimal deliveryFee = 50;

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; } = new DeliveryAddress();

        public abstract decimal EstimatedCost { get; }

        protected decimal BaseCost => DeliveryFee + Weight * 5;

        public virtual string ShipmentType => "Shipment";

        protected Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            TotalShipmentsCreated++;
        }

        protected Shipment(string trackingCode, string description, decimal weight,
                        decimal deliveryFee, DeliveryAddress destination)
            : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0)
                Weight = newWeight + packingWeight;
        }

        public abstract void PrintShipment();

        public Shipment CopyShipment() => DeepCopy();

        public Shipment ShallowCopy() => (Shipment)MemberwiseClone();

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.Destination = new DeliveryAddress(
                Destination.City, Destination.Street, Destination.BuildingNumber);
            return copy;
        }

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }

        protected void PrintBaseDetails()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}");
            Console.WriteLine($"Weight         : {Weight} KG");
            Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP");
            Console.WriteLine($"Destination    : {Destination.GetFullAddress()}");
        }

        protected void PrintEstimatedCost()
        {
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        }
    }
}
