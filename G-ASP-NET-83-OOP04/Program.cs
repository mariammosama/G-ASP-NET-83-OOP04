#region Theoretical Questions
/*
 * 
Q1: Abstraction
a) What is Abstraction in Object-Oriented Programming?
Hiding complex internal details and only showing the essential features (like driving a car by using the steering wheel without needing to understand the engine).

b) Why is abstraction considered one of the four pillars of OOP?
It helps manage code complexity, keeps code modular, and prevents different parts of a system from being tightly coupled to low-level implementation details.

Q2: Abstract Classes vs. Interfaces
a) What is the difference between an Abstract Class and an Interface?

Abstract Class: Can have both implemented methods and abstract ones, and holds state/fields ("is-a" relationship).

Interface: Just a contract of method signatures with no implementation code ("can-do" capability).

b) When would you choose an Interface instead of an Abstract Class?
When you want to define shared behaviors across totally unrelated classes or want to bypass single-inheritance limitations.

c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?

Abstract classes: No, a class can only inherit from one abstract class.

Interfaces: Yes, a class can implement multiple interfaces.
 */
#endregion 
using System;

namespace SmartDeliverySystem
{
    #region Value Objects
    public struct DeliveryAddress
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string ZipCode { get; set; }

        public DeliveryAddress(string street, string city, string zipCode)
        {
            Street = street;
            City = city;
            ZipCode = zipCode;
        }

        public override string ToString() => $"{Street}, {City} - {ZipCode}";
    }
    #endregion

    #region Interfaces
    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }
    #endregion

    #region Abstract Base Shipment Class
    public abstract class Shipment : ITrackable, IInsurable
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;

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
            set => destination = value;
        }

        public abstract decimal EstimatedCost { get; }

        protected Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public abstract void PrintShipment();
        public abstract string GetTrackingStatus();
        public abstract decimal CalculateInsurance();
    }
    #endregion

    #region Derived Shipment Types
    public class StandardShipment : Shipment
    {
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------");
        }

        public override string GetTrackingStatus() => $"Shipment {TrackingCode} is Ready.";

        public override decimal CalculateInsurance() => EstimatedCost * 0.05m;
    }

    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get => extraFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Extra fee must be greater than or equal to 0.");
                extraFee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------");
        }

        public override string GetTrackingStatus() => $"Shipment {TrackingCode} is Out for Delivery.";

        public override decimal CalculateInsurance() => EstimatedCost * 0.08m;
    }

    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get => destinationCountry;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Destination country cannot be null, empty, or whitespace.");
                destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get => customsFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Customs fee must be greater than or equal to 0.");
                customsFee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Estimated Cost     : {EstimatedCost} EGP");
        }

        public override string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";

        public override decimal CalculateInsurance() => EstimatedCost * 0.12m;
    }
    #endregion

    #region Delivery Report Class
    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            if (shipment is StandardShipment)
                Console.WriteLine($"Standard Shipment Insurance : {shipment.CalculateInsurance():0.00} EGP");
            else if (shipment is ExpressShipment)
                Console.WriteLine($"Express Shipment Insurance : {shipment.CalculateInsurance():0.00} EGP");
            else if (shipment is InternationalShipment)
                Console.WriteLine($"International Shipment Insurance : {shipment.CalculateInsurance():0.00} EGP");
        }
    }
    #endregion

    #region Delivery Center Class
    public class DeliveryCenter
    {
        public string CenterName { get; set; }
        private Shipment[] shipments = new Shipment[20];
        private int count = 0;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public bool AddShipment(Shipment shipment)
        {
            if (count >= 20) return false;
            shipments[count++] = shipment;
            return true;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==================================================");
            Console.WriteLine();

            for (int i = 0; i < count; i++)
            {
                shipments[i].PrintShipment();
            }
        }

        public void PrintTrackingStatuses()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine();
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(shipments[i].GetTrackingStatus());
            }
            Console.WriteLine("==================================================");
        }

        public void PrintInsuranceValues()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("Insurance");
            Console.WriteLine();
            for (int i = 0; i < count; i++)
            {
                DeliveryReport.PrintInsurance(shipments[i]);
            }
            Console.WriteLine("==================================================");
        }
    }
    #endregion


    #region Program 
    class Program
    {
        static void Main(string[] args)
        {
            DeliveryAddress addr = new DeliveryAddress("123 Street", "Cairo", "12345");

            StandardShipment std = new StandardShipment("SH001", "Laptop", 3m, 80m, addr);
            ExpressShipment exp = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, addr, 30m);
            InternationalShipment intl = new InternationalShipment("SH003", "Television", 8m, 120m, addr, "Germany", 100m);

            DeliveryCenter center = new DeliveryCenter("Main Delivery Center");
            center.AddShipment(std);
            center.AddShipment(exp);
            center.AddShipment(intl);

            center.PrintAllShipments();
            center.PrintTrackingStatuses();
            center.PrintInsuranceValues();

            Console.WriteLine();
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            ITrackable[] trackables = { std, exp, intl };
            IInsurable[] insurables = { std, exp, intl };
        }
    }
    #endregion
}

