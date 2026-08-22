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

   
}

