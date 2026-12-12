using Microsoft.VisualBasic;
using System;
using System.IO;
using System.Security.Cryptography;
using static System.Net.Mime.MediaTypeNames;

class prog
{
    static void Main(string[] args)
    {
        // Q3 Practical
        // Create one DeliveryAddress value, copy it into a second variable, modify the copy, and print both values to prove that 
        // the original did not change.

        DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        DeliveryAddress address2 = address1;

        address2.City = "Alexandria";
        address2.Street = "Makram Ebeid Street";
        address2.BuildingNumber = 20;

        Console.WriteLine("Original: " + address1.GetFullAddress());
        Console.WriteLine("Copy: " + address2.GetFullAddress());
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
    Create one DeliveryAddress value, copy it into a second variable, modify the copy, and print both values to prove that
    original did not change.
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
}