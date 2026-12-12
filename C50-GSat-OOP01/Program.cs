using System.IO;

class prog
{
    static void Main(string[] args)
    {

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
    public struct Shipment
    {
        public string Description;
        public double Weight;
        public decimal DeliveryFee;
    }

    // a) Identify at least three problems with this design from an encapsulation perspective.
    //1. All fields are public, so anyone can access and modify them directly.
    //2. There is no validation to prevent invalid values.
    //3. The internal data is not protected.
    //4. The design does not control how the data is modified.

    // b) How can private fields and public properties improve this design?
    //    We can use private fields to protect the internal data and public properties to control access.
    #endregion

}