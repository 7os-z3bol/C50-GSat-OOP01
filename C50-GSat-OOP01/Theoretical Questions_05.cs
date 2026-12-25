using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C50_GSat_OOP05
{
    internal class Theoretical_Questions_05
    {
      
    {
        #region Theory Answers
        
        //  ASSIGNMENT 05 - Part 01 : Theoretical Questions
        // ============================================================
        //
        // ------------------------------------------------------------
        // Q1  Object Copying
        // ------------------------------------------------------------
        // a) What happens when you assign one object variable to another object variable?
        //  Only the REFERENCE is copied. Both variables point to the same object
        //  in memory.   Shipment s2 = s1;   // s1 and s2 -> same object
        //
        // b) Does assigning one object to another create a new object? Explain.
        //  No. No new object is created and no constructor runs. There is still
        //  one object with two references, so a change made through s2 is also
        //  visible through s1.
        //
        // c) What is the difference between copying an object and copying its reference?
        //  Copying the reference gives another name for the SAME object.
        //  Copying the object creates a NEW object in memory with its own data
        //  (copies of the field values), so the two objects are independent
        //  (as far as the copy goes: see shallow vs deep copy).
        //
        // ------------------------------------------------------------
        // Q2  Shallow Copy vs Deep Copy
        // ------------------------------------------------------------
        // a) What is a Shallow Copy?
        //  A new object whose fields are copied one by one from the original
        //  (in C#: MemberwiseClone()). Value-type fields are copied by value,
        //  reference-type fields are copied as references.
        //
        // b) What is a Deep Copy?
        //  A new object AND new copies of all the objects it references, so the
        //  copy shares no mutable object with the original.
        //
        // c) What happens to reference-type members when a Shallow Copy is created?
        //  Only the reference is copied, so the original and the copy point to
        //  the SAME inner object (e.g. the same DeliveryAddress).
        //
        // d) What happens to reference-type members when a Deep Copy is created?
        //  Each reference-type member is cloned too, so the copy gets its own
        //  independent inner object (a new DeliveryAddress).
        //
        // e) Give one situation where Deep Copy would be safer than Shallow Copy.
        //  When you copy a shipment to edit it (e.g. change its destination for a
        //  re-delivery) without changing the original shipment. With a shallow
        //  copy, changing the copy's address would also change the original's.
        //
        // ------------------------------------------------------------
        // Q3  Static Members
        // ------------------------------------------------------------
        // a) What is a static field, and how is it different from an instance field?
        //  A static field belongs to the TYPE and exists once, shared by all
        //  objects (e.g. TotalShipmentsCreated). An instance field belongs to
        //  each object, so every object has its own copy.
        //
        // b) What is a static method? Can a static method directly access instance members?
        //  A method that belongs to the type and is called with the type name
        //  (Shipment.GetTotalShipmentsCreated()) without creating an object.
        //  It cannot directly access instance members because there is no
        //  "this" object; it needs an object reference to use them.
        //
        // c) What is a static constructor, and when is it executed?
        //  A parameterless constructor with no access modifier that initializes
        //  static members. It runs automatically ONCE, before the first object
        //  is created or the first static member is accessed. It cannot be
        //  called manually.
        //
        // d) What is a static class? Can you create an object from a static class?
        //  A class marked static that contains only static members (e.g.
        //  DeliveryUtilities). It is sealed and cannot be instantiated, so
        //  you cannot create an object from it.
        //
        // ------------------------------------------------------------
        // Q4  Extension Methods
        // ------------------------------------------------------------
        // a) What is an Extension Method?
        //  A static method that appears as if it were an instance method of an
        //  existing type, so you can add behavior without modifying or
        //  inheriting from that type.
        //
        // b) What keyword must be used in the first parameter of an extension method?
        //  The "this" keyword:  GetSummary(this Shipment shipment)
        //
        // c) Where must an extension method be declared?
        //  Inside a static, non-generic, top-level class (e.g. ShipmentExtensions),
        //  and the method itself must be static.
        //
        // d) Can an extension method access private members of the class it extends?
        // No. It only has access to the public (and internal) members, because
        // it is declared outside the class.
        //
        // ------------------------------------------------------------
        // Q5  Partial Classes and Partial Methods
        // ------------------------------------------------------------
        // a) What is a Partial Class?
        //  A class whose definition is split over two or more files using the
        //  partial keyword. The compiler merges them into a single class.
        //
        // b) Why would a developer split one class into multiple files?
        // To organize a large class by responsibility (main members / tracking),
        // to let several developers work on it, or to separate generated code
        // from hand-written code.
        //
        // c) What is a Partial Method?
        //  A method declared in one part of a partial class (partial void Name();)
        //  and optionally implemented in another part. It is a hook that lets one
        //  part react to events happening in the other part.
        //
        // d) What happens if a declared partial method has no implementation?
        // The compiler removes the method and every call to it, so there is no
        // error and no runtime cost (this applies to the classic partial void
        // methods without access modifiers, like the one used here).
        
      
        #endregion
    }
}
}
