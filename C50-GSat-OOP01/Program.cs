using Microsoft.VisualBasic;
using System;
using System.IO;
using System.Security.Cryptography;
using static System.Net.Mime.MediaTypeNames;

class prog
{
    static void Main(string[] args)
    {
        #region Q3 practical
        // Q3 Practical
        // Create one DeliveryAddress value, copy it into a second variable, modify the copy, and print both values to prove that 
        // the original did not change.

        //DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        //DeliveryAddress address2 = address1;

        //address2.City = "Alexandria";
        //address2.Street = "Makram Ebeid Street";
        //address2.BuildingNumber = 20;

        //Console.WriteLine("Original: " + address1.GetFullAddress());
        //Console.WriteLine("Copy: " + address2.GetFullAddress()); 
        #endregion

        #region 6. In Main, build a Console Application
        // Create Delivery Center
        DeliveryCenter center = new DeliveryCenter();

        // Read 3 Shipments
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"\nEnter Shipment {i + 1} Data");

            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string description = Console.ReadLine();

            Console.Write("Weight: ");
            double weight = Convert.ToDouble(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal deliveryFee = Convert.ToDecimal(Console.ReadLine());

            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            Console.Write("Building Number: ");
            int buildingNumber = Convert.ToInt32(Console.ReadLine());

            // Create Address
            DeliveryAddress address =
                new DeliveryAddress(city, street, buildingNumber);

            // Create Shipment
            Shipment shipment = new Shipment(
                trackingCode,
                description,
                weight,
                deliveryFee,
                address
            );

            // Add Shipment
            bool added = center.AddShipment(shipment);

            if (added)
            {
                Console.WriteLine("Shipment added successfully.");
            }
            else
            {
                Console.WriteLine("Delivery Center is full.");
            }
        }

        // Print All Shipments
        Console.WriteLine("\n===== All Shipments =====");

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"\nShipment {i + 1}");

            center[i].PrintShipment();
        }

        // Search Using Tracking Code
        Console.Write("\nEnter a tracking code to search: ");

        string searchCode = Console.ReadLine();

        Shipment found = center[searchCode];

        if (!string.IsNullOrWhiteSpace(found.TrackingCode))
        {
            Console.WriteLine("\nShipment Found:");

            found.PrintShipment();
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

        // Struct Copy Test
        Console.WriteLine("\n===== Struct Copy Test =====");

        DeliveryAddress original =
            new DeliveryAddress("Cairo", "Tahrir Street", 15);

        DeliveryAddress copied = original;

        copied.City = "Cairo";
        copied.Street = "Makram Ebeid Street";
        copied.BuildingNumber = 20;

        Console.WriteLine("Original Address: " +
            original.GetFullAddress());

        Console.WriteLine("Copied Address: " +
            copied.GetFullAddress());
    } 
    #endregion
}




    #region Q1
    // Question 1
    //public struct DeliveryAddress
    //{
    //    public string City;
    //    public string Street;
    //}

    //public class Customer
    //{
    //    public string Name;
    //}

    //// a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
    //// DeliveryAddress is a struct, which is a value type. When we copy a struct variable, a new independent copy is created.
    ////Modifying the copied variable does not affect the original variable.

    //// b) What happens when a Customer variable is copied into another variable and one variable modifies the object?
    //// Customer is a class, which is a reference type. When we copy a class variable, we copy the reference, not the actual object.
    //// Both variables refer to the same object, so modifying the object through one variable affects the other.

    #endregion

    #region Q2
    //public struct Shipment
    //{
    //    public string Description;
    //    public double Weight;
    //    public decimal DeliveryFee;
    //}

    //// a) Identify at least three problems with this design from an encapsulation perspective.
    ////1. All fields are public, so anyone can access and modify them directly.
    ////2. There is no validation to prevent invalid values.
    ////3. The internal data is not protected.
    ////4. The design does not control how the data is modified.

    //// b) How can private fields and public properties improve this design?
    ////    We can use private fields to protect the internal data and public properties to control access.
    #endregion


    #region Q3 Practical
    /*
    Smart Delivery Management System User Story: You are building a simple Smart Delivery Management System for a delivery company.The system
    man-ages shipment data, delivery addresses, prices, and shipment searching.Build it as a Console Application that
    reads data from the user and prints shipment information.
    What you need to build : 
    1. Create a DeliveryAddress struct with :
    • City of type string. 
    • Street of type string. 
    • BuildingNumber of type int. 
    • A constructor that initializes all fields.
    • A GetFullAddress() method that returns the complete address as one string. 
    
    */

    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    #endregion

    #region 2.Ceate a Shipment struct 
    public struct Shipment
    {
        // Private Fields
        private string _trackingCode;
        private string _description;
        private double _weight;

        // Properties
        public string TrackingCode
        {
            get { return _trackingCode; }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }

        public double Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }

        public decimal DeliveryFee { get; private set; }

        public DeliveryAddress Destination { get; set; }

        // Calculated Property
        public decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5m); }
        }

        // Constructor 1
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50m, default)
        {
        }

        // Constructor 2
        public Shipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid Tracking Code");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Invalid Description");

            if (weight <= 0)
                throw new ArgumentException("Weight must be greater than 0");

            if (deliveryFee <= 0)
                throw new ArgumentException("Delivery Fee must be greater than 0");

            _trackingCode = trackingCode;
            _description = description;
            _weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // Update Delivery Fee
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        // Print Shipment
        public void PrintShipment()
        {
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight + " KG");
            Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
            Console.WriteLine("Destination: " + Destination.GetFullAddress());
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }
    }

    #endregion

    #region 5. Create a DeliveryCenter struct 
    public struct DeliveryCenter
    {
        private Shipment[] _shipments;

        // Constructor
        public DeliveryCenter()
        {
            _shipments = new Shipment[10];
        }

        // Integer Indexer
        public Shipment this[int index]
        {
            get
            {
                if (_shipments != null &&
                    index >= 0 && index < _shipments.Length)
                {
                    return _shipments[index];
                }

                return default;
            }

            set
            {
                if (_shipments != null &&
                    index >= 0 && index < _shipments.Length)
                {
                    _shipments[index] = value;
                }
            }
        }

        // String Indexer
        public Shipment this[string trackingCode]
        {
            get
            {
                if (_shipments == null)
                    return default;

                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i].TrackingCode == trackingCode)
                    {
                        return _shipments[i];
                    }
                }

                return default;
            }
        }

        // Add Shipment
        public bool AddShipment(Shipment shipment)
        {
            if (_shipments == null)
            {
                _shipments = new Shipment[10];
            }

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(_shipments[i].TrackingCode))
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }
    }

    #endregion