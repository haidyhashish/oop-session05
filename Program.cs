using System;

namespace SmartDelivery
{
    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode) : base(trackingCode)
        {
        }

        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override string ShipmentType => "Standard Shipment";

        public override decimal EstimatedCost => BaseCost;

        public decimal CalculateInsurance() => EstimatedCost * 0.05m;

        public override void PrintShipment()
        {
            PrintBaseDetails();
            PrintEstimatedCost();
        }
    }

    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            TrackingStatus = "Out For Delivery";
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost => BaseCost + ExtraFee;

        public decimal CalculateInsurance() => EstimatedCost * 0.08m;

        public override string ShipmentType => "Express Shipment";

        public override void PrintShipment()
        {
            PrintBaseDetails();
            Console.WriteLine($"Extra Fee      : {ExtraFee} EGP");
            PrintEstimatedCost();
        }
    }

    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string destinationCountry = "Unknown";
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight,
                                     decimal deliveryFee, DeliveryAddress destination,
                                     string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            TrackingStatus = "Delivered";
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost => BaseCost + CustomsFee;

        public decimal CalculateInsurance() => EstimatedCost * 0.12m;

        public override string ShipmentType => "International Shipment";

        public override void PrintShipment()
        {
            PrintBaseDetails();
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee    : {CustomsFee} EGP");
            PrintEstimatedCost();
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report: {TrackingCode} to {DestinationCountry}, fee {CustomsFee} EGP");
        }
    }

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }

        public override string ShipmentType => "Priority International Shipment";

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine("Priority       : Yes");
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.Write("[PRIORITY] ");
            base.GenerateCustomsReport();
        }
    }

    public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            TrackingStatus = "Delivered";
        }

        public override string ShipmentType => "Completed Shipment";

        public override decimal EstimatedCost => BaseCost;

        public decimal CalculateInsurance() => EstimatedCost * 0.05m;

        public override void PrintShipment()
        {
            PrintBaseDetails();
            PrintEstimatedCost();
            Console.WriteLine("Status         : Completed");
        }
    }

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

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }

    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            string name = shipment is Shipment s ? s.ShipmentType : "Shipment";
            Console.WriteLine($"{name} Insurance : {shipment.CalculateInsurance():0.00} EGP");
        }
    }

    public static class DeliveryUtilities
    {
        public static void PrintSeparator(char symbol = '=')
        {
            Console.WriteLine(new string(symbol, 42));
        }

        public static void PrintSystemTitle(string title = "Smart Delivery Management System", char symbol = '=')
        {
            Console.WriteLine();
            PrintSeparator(symbol);
            Console.WriteLine(title);
            PrintSeparator(symbol);
        }
    }

    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string type = shipment.ShipmentType.Replace(" Shipment", "");
            return $"{shipment.TrackingCode} | {type} | {shipment.Weight} KG | {shipment.TrackingStatus}";
        }

        public static bool IsDelivered(this Shipment shipment) => shipment.TrackingStatus == "Delivered";
    }

    public class DeliveryCenter
    {
        private readonly Shipment?[] shipments = new Shipment?[20];
        private string centerName = "Unknown";

        public string CenterName
        {
            get { return centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    centerName = value;
            }
        }

        public Driver? Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= shipments.Length)
                    return default;

                return shipments[index];
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                int index = FindIndex(trackingCode);
                return index == -1 ? default : shipments[index];
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            int index = FindIndex(trackingCode);

            if (index == -1)
                return false;

            shipments[index] = null;
            return true;
        }

        public void PrintAllShipments()
        {
            foreach (Shipment? shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    DeliveryUtilities.PrintSeparator('-');
                }
            }
        }

        public void PrintTrackingStatuses()
        {
            foreach (Shipment? shipment in shipments)
            {
                if (shipment is ITrackable trackable)
                    Console.WriteLine(trackable.GetTrackingStatus());
            }
        }

        private int FindIndex(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (string.Equals(shipments[i]?.TrackingCode, trackingCode,
                                  StringComparison.OrdinalIgnoreCase)
                    && shipments[i] != null)
                    return i;
            }

            return -1;
        }
    }

    internal class Program
    {
        static void Main()
        {
            DeliveryUtilities.PrintSystemTitle();
            Console.WriteLine("Driver Data");
            Driver driver = new Driver(ReadBuildingNumber("Driver Id: "),
                ReadText("Full Name: "), ReadText("Phone Number: "));

            DeliveryCenter center = new DeliveryCenter(ReadText("\nEnter Delivery Center Name: "));
            center.Driver = driver;

            Console.WriteLine("\nStandard Shipment Data");
            var first = ReadShipmentData();

            Console.WriteLine("\nExpress Shipment Data");
            var second = ReadShipmentData();
            decimal extraFee = ReadDecimal("Extra Fee: ", true);

            Console.WriteLine("\nInternational Shipment Data");
            var third = ReadShipmentData();
            string country = ReadText("Destination Country: ");
            decimal customsFee = ReadDecimal("Customs Fee: ", true);

            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSystemTitle("Creating Shipments...");
            Shipment standard = new StandardShipment(first.Code, first.Description,
                first.Weight, first.Fee, first.Address);
            Console.WriteLine("Standard Shipment Created");
            Shipment express = new ExpressShipment(second.Code, second.Description,
                second.Weight, second.Fee, second.Address, extraFee);
            Console.WriteLine("Express Shipment Created");
            Shipment international = new InternationalShipment(third.Code, third.Description,
                third.Weight, third.Fee, third.Address, country, customsFee);
            Console.WriteLine("International Shipment Created");
            Console.WriteLine($"\nTotal Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            DemonstrateCopying(standard);

            DeliveryUtilities.PrintSystemTitle("Extension Methods");
            standard.UpdateTrackingStatus("In Transit");
            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());
            Console.WriteLine($"{standard.TrackingCode} Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine($"{international.TrackingCode} Is Delivered : {international.IsDelivered()}");

            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            standard.UpdateTrackingStatus("Out For Delivery");

            DeliveryUtilities.PrintSystemTitle("Static Utilities");
            DeliveryUtilities.PrintSystemTitle("Delivery Center", '-');
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSystemTitle("Partial Method");
            standard.UpdateTrackingStatus("Delivered");
            standard.UpdateTrackingStatus("Ready");

            Console.WriteLine();
            foreach (Shipment shipment in new[] { standard, express, international })
            {
                Console.WriteLine(center.AddShipment(shipment)
                    ? "Shipment Added Successfully."
                    : "Delivery center is full.");
            }

            DeliveryUtilities.PrintSystemTitle($"Delivery Center : {center.CenterName}");
            Console.WriteLine($"Driver : {center.Driver.FullName}");
            DeliveryUtilities.PrintSeparator('-');
            center.PrintAllShipments();

            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            center.PrintTrackingStatuses();

            DeliveryUtilities.PrintSystemTitle("Insurance");
            IInsurable[] insurables =
            {
                (IInsurable)standard, (IInsurable)express, (IInsurable)international
            };
            foreach (IInsurable item in insurables)
                DeliveryReport.PrintInsurance(item);

            DeliveryUtilities.PrintSystemTitle("Tracking Status Using ITrackable[]");
            ITrackable[] trackables =
            {
                (ITrackable)standard, (ITrackable)express, (ITrackable)international
            };
            foreach (ITrackable item in trackables)
                DeliveryReport.PrintShipment(item);

            DeliveryUtilities.PrintSystemTitle("Insurance Using IInsurable[]");
            foreach (IInsurable item in insurables)
                Console.WriteLine($"{item.CalculateInsurance():0.00} EGP");

            DeliveryUtilities.PrintSystemTitle("Interface Polymorphism Demonstrated Successfully.");

            DeliveryUtilities.PrintSystemTitle("Printing Using DeliveryHelper...");
            foreach (Shipment shipment in new[] { standard, express, international })
            {
                DeliveryHelper.PrintShipmentDetails(shipment);
                Console.WriteLine($"{shipment.ShipmentType} Printed Successfully.\n");
            }

            DeliveryUtilities.PrintSystemTitle("Updating Weight...");
            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            standard.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            standard.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");

            DeliveryUtilities.PrintSystemTitle("Printing Using Shipment[]...");
            Shipment[] mixed = { standard, express, international };
            foreach (Shipment shipment in mixed)
            {
                shipment.PrintShipment();
                Console.WriteLine();
            }

            DeliveryUtilities.PrintSystemTitle("Sealed Class and Sealed Method");
            DeliveryAddress address = new DeliveryAddress("Cairo", "Tahrir Street", 15);

            Shipment completed = new CompletedShipment("SH004", "Books", 1, 50, address);
            completed.PrintShipment();
            Console.WriteLine();

            InternationalShipment priority = new PriorityInternationalShipment(
                "SH005", "Documents", 1, 150, address, "France", 40);
            priority.GenerateCustomsReport();

            Shipment? found = center[ReadText("\nEnter Tracking Code to Search: ")];

            if (found != null)
            {
                Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}\n");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            string codeToRemove = ReadText("\nEnter Tracking Code to Remove: ");
            Console.WriteLine(center.RemoveShipment(codeToRemove)
                ? "Shipment Removed Successfully."
                : "Shipment not found.");

            DeliveryUtilities.PrintSystemTitle("Remaining Shipments");
            center.PrintAllShipments();

            DeliveryUtilities.PrintSystemTitle("Address Copy Test");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copy = new DeliveryAddress(
                original.City, original.Street, original.BuildingNumber);
            copy.Street = "Makram Ebeid Street";
            copy.BuildingNumber = 20;

            Console.WriteLine($"Original Address: {original.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");

            DeliveryUtilities.PrintSystemTitle("Assignment Completed");
        }

        static void DemonstrateCopying(Shipment original)
        {
            DeliveryUtilities.PrintSystemTitle("Object Copying");
            Shipment assigned = original;
            Console.WriteLine($"Original Shipment : {original.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assigned.TrackingCode}");
            Console.WriteLine($"Same Object : {ReferenceEquals(original, assigned)}");

            Shipment copied = original.CopyShipment();
            Console.WriteLine($"Same Object After CopyShipment() : {ReferenceEquals(original, copied)}");

            string? city = original.Destination.City;

            DeliveryUtilities.PrintSystemTitle("Shallow Copy", '-');
            ShowAddressChange(original, original.ShallowCopy());
            original.Destination.City = city;

            DeliveryUtilities.PrintSystemTitle("Deep Copy", '-');
            ShowAddressChange(original, original.DeepCopy());
        }

        static void ShowAddressChange(Shipment original, Shipment copy)
        {
            Console.WriteLine($"Same Shipment Object : {ReferenceEquals(original, copy)}");
            PrintCities(original, copy);
            Console.WriteLine("\nChanging copied shipment address...\n");
            copy.Destination.City = "Giza";
            PrintCities(original, copy);
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(original.Destination, copy.Destination)}");
        }

        static void PrintCities(Shipment original, Shipment copy)
        {
            Console.WriteLine($"Original Shipment Address : {original.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {copy.Destination.City}");
        }

        static (string Code, string Description, decimal Weight, decimal Fee,
                DeliveryAddress Address) ReadShipmentData()
        {
            string code = ReadText("Tracking Code: ");
            string description = ReadText("Description: ");
            decimal weight = ReadDecimal("Weight: ", false);
            decimal fee = ReadDecimal("Delivery Fee: ", false);
            string city = ReadText("City: ");
            string street = ReadText("Street: ");
            int building = ReadBuildingNumber("Building Number: ");

            return (code, description, weight, fee, new DeliveryAddress(city, street, building));
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";

                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.WriteLine("Value cannot be empty.");
            }
        }

        static decimal ReadDecimal(string prompt, bool allowZero)
        {
            while (true)
            {
                Console.Write(prompt);

                if (decimal.TryParse(Console.ReadLine(), out decimal value)
                    && (value > 0 || (allowZero && value == 0))
                    && value <= 1_000_000)
                    return value;

                Console.WriteLine(allowZero
                    ? "Enter a number from 0 to 1000000."
                    : "Enter a number greater than 0 and up to 1000000.");
            }
        }

        static int ReadBuildingNumber(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                    return value;

                Console.WriteLine("Enter a whole number greater than 0.");
            }
        }
    }
}
