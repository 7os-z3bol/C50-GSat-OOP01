namespace C50_GSat_OOP05
{
    #region Theory Answers
    // ============================================================
    //  ASSIGNMENT 04 - Part 01 : Theoretical Questions
    // ============================================================
    //
    // ------------------------------------------------------------
    // Q1  Abstraction
    // ------------------------------------------------------------
    // a) What is Abstraction in Object-Oriented Programming?
    //
    // Answer:
    //    Abstraction means exposing only WHAT an object does and hiding HOW it
    //    does it. We model the essential features (e.g. every shipment has an
    //    EstimatedCost and can be printed) and hide the implementation details
    //    inside each concrete class. In C# it is done with abstract classes and
    //    interfaces.
    //
    // b) Why is abstraction considered one of the four pillars of OOP?
    //
    // Answer:
    //    - It reduces complexity: the user of a class only deals with a simple
    //      contract, not the internal details.
    //    - It forces a common contract on all derived types, so new types
    //      (new shipment kinds) can be added without changing existing code.
    //    - It supports loose coupling, easier maintenance and polymorphism.
    //
    // ------------------------------------------------------------
    // Q2  Abstract Classes vs. Interfaces
    // ------------------------------------------------------------
    // a) What is the difference between an Abstract Class and an Interface?
    //
    // Answer:
    //    Abstract class                          | Interface
    //    ----------------------------------------+--------------------------------------
    //    Can have fields, constructors           | No fields / constructors
    //    Can mix abstract and implemented members| Defines a contract (members are
    //                                            |   implemented by the class)
    //    A class can inherit only ONE            | A class can implement MANY
    //    Models an "is-a" relationship           | Models a "can-do" capability
    //    Can use access modifiers on members     | Members are public by default
    //
    // b) When would you choose an Interface instead of an Abstract Class?
    //
    // Answer:
    //    - When unrelated classes must share a capability (ITrackable, IInsurable).
    //    - When a class needs more than one contract (multiple inheritance of type).
    //    - When there is no shared state or code to reuse, only a contract.
    //
    // c) Can a class inherit from multiple abstract classes? Can it implement
    //    multiple interfaces?
    //
    // Answer:
    //    - No: C# does not support multiple class inheritance, so a class can
    //      inherit from only ONE class (abstract or not).
    //    - Yes: a class can implement any number of interfaces, e.g.
    //      class StandardShipment : Shipment, ITrackable, IInsurable
    //
    internal static class TheoryAnswers
    {
    }
    #endregion
}