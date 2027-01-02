#region Theoretical Questions
/*
=====================================================================
ASSIGNMENT 05 — Part 01: Theoretical Questions
=====================================================================

Q1: Object Copying
a) What happens when you assign one object variable to another object variable?
   For reference types (classes), assigning one variable to another copies only the memory reference (address), so both variables point to the exact same object on the heap.

b) Does assigning one object to another create a new object? Explain.
   No. No new object is allocated on the heap; both variables refer to the same instance, so modifying a property through one variable is visible through the other.

c) What is the difference between copying an object and copying its reference?
   - Copying a reference creates another variable pointing to the same existing object in memory.
   - Copying an object creates a separate new instance in memory with the copied data so the two variables refer to distinct objects.

Q2: Shallow Copy vs Deep Copy
a) What is a Shallow Copy?
   A shallow copy creates a new top-level object and copies all field values directly: value-type fields are duplicated, while reference-type fields copy only their references.

b) What is a Deep Copy?
   A deep copy creates a new top-level object and also recursively creates new copies of all reference-type objects it contains, making the copy completely independent.

c) What happens to reference-type members when a Shallow Copy is created?
   Both the original object and the shallow copy hold references to the exact same nested reference-type object, so changing it through one affects the other.

d) What happens to reference-type members when a Deep Copy is created?
   New instances of the reference-type members are created for the copy, so modifying a nested object in the copy does not affect the original.

e) Give one situation where Deep Copy would be safer than Shallow Copy.
   Cloning a Shipment (or an Order/Invoice template) to change the copied shipment's DeliveryAddress without accidentally overwriting the original shipment's address.

Q3: Static Members
a) What is a static field, and how is it different from an instance field?
   A static field belongs to the class itself rather than any individual object. There is only one shared copy across all instances, whereas each instance gets its own separate copy of an instance field.

b) What is a static method? Can a static method directly access instance members?
   A static method belongs to the class and is called using the class name without creating an object. It cannot directly access instance members because it has no `this` reference (it would need an explicit object instance).

c) What is a static constructor, and when is it executed?
   A static constructor initializes static data for a class. It is executed automatically by the CLR once, before the first instance is created or any static member of the class is accessed, and cannot be called manually.

d) What is a static class? Can you create an object from a static class?
   A static class is a class declared with the `static` keyword that can contain only static members and is implicitly sealed. You cannot create an object (instantiate) from a static class.

Q4: Extension Methods
a) What is an Extension Method?
   An extension method lets you add new methods to an existing type without modifying its source code, recompiling it, or deriving a subclass from it.

b) What keyword must be used in the first parameter of an extension method?
   The `this` keyword before the first parameter's type (e.g., `this Shipment shipment`).

c) Where must an extension method be declared?
   As a `static` method inside a non-generic, top-level `static` class.

d) Can an extension method access private members of the class it extends?
   No. Extension methods are external static methods and can only access accessible (public/internal) members of the extended type.

Q5: Partial Classes and Partial Methods
a) What is a Partial Class?
   A partial class splits the definition of a single class (or struct/interface) across two or more source files using the `partial` keyword; the compiler combines them into one class at compile time.

b) Why would a developer split one class into multiple files?
   To organize large classes by responsibility, allow multiple developers to work on the same class simultaneously without merge conflicts, and separate auto-generated code from hand-written code.

c) What is a Partial Method?
   A partial method has its signature declared in one part of a partial class and its optional implementation defined in another part of the same partial class.

d) What happens if a declared partial method has no implementation?
   If a partial method (returning void with no accessibility modifier) has no implementation, the compiler completely removes both its declaration and all calls to it, incurring zero runtime overhead.
*/
#endregion

using System;

namespace SmartDeliverySystem
{
    #region Delivery Address Class
    public class DeliveryAddress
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

    #region Derived Shipment Types
    public class StandardShipment : Shipment
    {
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            TrackingStatus = "In Transit";
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine();
            DeliveryUtilities.PrintSubSeparator();
        }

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
            TrackingStatus = "Out For Delivery";
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine();
            DeliveryUtilities.PrintSubSeparator();
        }

        public override decimal CalculateInsurance() => EstimatedCost * 0.08m;
    }

    public class InternationalShipment : Shipment
    {
        private string destinationCountry = string.Empty;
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
            TrackingStatus = "Delivered";
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Estimated Cost     : {EstimatedCost} EGP");
        }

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
            DeliveryUtilities.PrintSystemTitle("Delivery Center");
            Console.WriteLine();

            for (int i = 0; i < count; i++)
            {
                shipments[i].PrintShipment();
            }
        }

        public void PrintTrackingStatuses()
        {
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Status");
            Console.WriteLine();
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{shipments[i].TrackingCode}: {shipments[i].GetTrackingStatus()}");
            }
            DeliveryUtilities.PrintSeparator();
        }

        public void PrintInsuranceValues()
        {
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Insurance");
            Console.WriteLine();
            for (int i = 0; i < count; i++)
            {
                DeliveryReport.PrintInsurance(shipments[i]);
            }
            DeliveryUtilities.PrintSeparator();
        }
    }
    #endregion

    #region Program
    class Program
    {
        static void Main(string[] args)
        {
            // 1. System Title (Static Class: DeliveryUtilities)
            DeliveryUtilities.PrintSystemTitle();
            Console.WriteLine();

            // 2. Creating Shipments (automatically triggers Shipment static constructor & static counter)
            DeliveryUtilities.PrintSystemTitle("Creating Shipments...");
            Console.WriteLine();

            StandardShipment std = new StandardShipment("SH001", "Laptop", 3m, 80m, new DeliveryAddress("123 Street", "Cairo", "12345"));
            Console.WriteLine("Standard Shipment Created");

            ExpressShipment exp = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, new DeliveryAddress("45 Nile Ave", "Alexandria", "21500"), 30m);
            Console.WriteLine("Express Shipment Created");

            InternationalShipment intl = new InternationalShipment("SH003", "Television", 8m, 120m, new DeliveryAddress("10 Ring Rd", "Cairo", "11765"), "Germany", 100m);
            Console.WriteLine("International Shipment Created");

            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            // 3. Object Copying (Reference Assignment vs CopyShipment)
            DeliveryUtilities.PrintSystemTitle("Object Copying");
            Console.WriteLine();

            Shipment assignedShipment = std;
            Console.WriteLine($"Original Shipment : {std.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}");
            Console.WriteLine($"Same Object : {ReferenceEquals(std, assignedShipment)}");
            Console.WriteLine();

            Shipment actualCopy = std.CopyShipment();
            Console.WriteLine($"Original Shipment : {std.TrackingCode}");
            Console.WriteLine($"Copied Shipment   : {actualCopy.TrackingCode}");
            Console.WriteLine($"Same Object (CopyShipment) : {ReferenceEquals(std, actualCopy)}");
            Console.WriteLine();

            // 4. Shallow Copy
            DeliveryUtilities.PrintSubTitle("Shallow Copy");
            Console.WriteLine();

            Shipment shallowCopy = std.ShallowCopy();
            Console.WriteLine($"Same Shipment Object : {ReferenceEquals(std, shallowCopy)}");
            Console.WriteLine($"Original Shipment Address : {std.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            shallowCopy.Destination.City = "Giza";
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {std.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(std.Destination, shallowCopy.Destination)}");
            Console.WriteLine();

            // Restore original city before demonstrating Deep Copy
            std.Destination.City = "Cairo";

            // 5. Deep Copy
            DeliveryUtilities.PrintSubTitle("Deep Copy");
            Console.WriteLine();

            Shipment deepCopy = std.DeepCopy();
            Console.WriteLine($"Same Shipment Object : {ReferenceEquals(std, deepCopy)}");
            Console.WriteLine($"Original Shipment Address : {std.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            deepCopy.Destination.City = "Giza";
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {std.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(std.Destination, deepCopy.Destination)}");
            Console.WriteLine();

            // 6. Extension Methods
            DeliveryUtilities.PrintSystemTitle("Extension Methods");
            Console.WriteLine();

            Console.WriteLine(std.GetSummary());
            Console.WriteLine(exp.GetSummary());
            Console.WriteLine(intl.GetSummary());
            Console.WriteLine();
            Console.WriteLine($"{std.TrackingCode} Is Delivered : {std.IsDelivered()}");
            Console.WriteLine($"{intl.TrackingCode} Is Delivered : {intl.IsDelivered()}");
            Console.WriteLine();

            // 7. Tracking Status (Partial Class: Shipment.Tracking.cs + Partial Method)
            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            Console.WriteLine();
            std.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();

            // 8. Static Utilities & Static Method
            DeliveryUtilities.PrintSystemTitle("Static Utilities");
            Console.WriteLine();
            DeliveryUtilities.PrintSubTitle("Delivery Center");
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            // 9. Partial Method Demonstration
            DeliveryUtilities.PrintSystemTitle("Partial Method");
            Console.WriteLine();
            std.UpdateTrackingStatus("Delivered");
            Console.WriteLine($"{std.TrackingCode} Is Delivered : {std.IsDelivered()}");
            Console.WriteLine();

            // 10. Assignment 04 Existing Functionality (DeliveryCenter, DeliveryReport & Interface Polymorphism)
            DeliveryCenter center = new DeliveryCenter("Main Delivery Center");
            center.AddShipment(std);
            center.AddShipment(exp);
            center.AddShipment(intl);

            center.PrintAllShipments();
            center.PrintTrackingStatuses();
            center.PrintInsuranceValues();

            Console.WriteLine();
            ITrackable[] trackables = { std, exp, intl };
            IInsurable[] insurables = { std, exp, intl };
            foreach (ITrackable trackable in trackables)
            {
                DeliveryReport.PrintShipment(trackable);
            }
            Console.WriteLine($"Total Insurable Shipments : {insurables.Length}");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Assignment Completed");
        }
    }
    #endregion
}
