namespace SmartDeliverySystem;

public class Program
{
    public static void Main(string[] args)
    {

        #region Question(1)
        /* Part 01 - Theoretical - Q1 Object Copying
           a) What happens when you assign one object variable to another?
           b) Does assigning one object to another create a new object?
           c) What is the difference between copying an object and copying its reference?
        */
        //a) The reference is copied, so both variables point to the same object.
        //b) No.No new object is created on the heap, we only get a second variable
        //    for the same object, so a change through one is seen through the other.
        // c) Copying an object creates a new, separate object with the same data.
        //    Copying a reference only copies the address of the existing object.
        #endregion
        #region Question(2)
        /* Part 01 - Theoretical - Q2 Shallow Copy vs Deep Copy
           a) What is a Shallow Copy?
           b) What is a Deep Copy?
           c) What happens to reference-type members in a Shallow Copy?
           d) What happens to reference-type members in a Deep Copy?
           e) Give one situation where Deep Copy would be safer.
        */
        //a) A new object whose fields are copied as they are from the original.
        // b) A new object where the referenced objects are also copied.
        // c) Only their references are copied, so both objects share them.
        // d) New objects are created for them, so each copy is independent.
        //    (Immutable types like string can be shared safely.)
        // e) Duplicating a shipment to send it to another city: changing the new
        //    address must not change the original shipment's address.
        #endregion
        #region Question(3)
        /* Part 01 - Theoretical - Q3 Static Members
           a) What is a static field, and how is it different from an instance field?
           b) What is a static method? Can it directly access instance members?
           c) What is a static constructor, and when is it executed?
           d) What is a static class? Can you create an object from it?
        */
        //a) A static field belongs to the class: one value shared by all objects.
        //   An instance field has a separate value in every object.

        //b) A method that belongs to the class and is called by the class name.
        //    It can NOT access instance members directly, it needs an object reference.
        // c) A constructor that initializes static data.It runs automatically, once,
        //    before the first object is created or any static member is used.
        // d) A class that contains only static members.NO, you can't create an object.
        #endregion
        #region Question(4)
        /* Part 01 - Theoretical - Q4 Extension Methods
           a) What is an Extension Method?
           b) What keyword must be used in the first parameter?
           c) Where must it be declared?
           d) Can it access private members of the class it extends?
        */
        //a) A static method that is called as if it were an instance method of a type,
        //    without changing that type's source code.
        // b) this
        // c) Inside a non - generic, non-nested static class.
        // d) No.It can only use the members that are accessible from outside the class.
        #endregion
        #region Question(5)
        /* Part 01 - Theoretical - Q5 Partial Classes and Partial Methods
           a) What is a Partial Class?
           b) Why would a developer split one class into multiple files?
           c) What is a Partial Method?
           d) What happens if a declared partial method has no implementation?
        */
        //a) A class whose definition is split into parts that the compiler merges.
        //b) To organize a large class by responsibility, let team members work on
        //   different files, and separate generated code from handwritten code.
        //c) A method declared in one part of a partial class and optionally
        //   implemented in another part.
        //d) For a classic partial method(void, no access modifier), the compiler
        //    removes the declaration and all calls to it, with no error.
        //    Partial methods with an access modifier must have an implementation.
        #endregion
        DeliveryUtilities.PrintSystemTitle();
        // First use of Shipment -> the static constructor runs automatically here
        Shipment.GetTotalShipmentsCreated();
        #region Question(6)
        /* Part 02 - Practical - 4, 5, 6. Static Field, Static Constructor, Static Method
           Count every created shipment in TotalShipmentsCreated, initialize it in a
           static constructor, and read it using GetTotalShipmentsCreated().
        */
        DeliveryUtilities.PrintSystemTitle("Creating Shipments...");
        Shipment shipment1 = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));
        Console.WriteLine("Standard Shipment Created");
        Shipment express = new ExpressShipment("SH002", "Phone", 2, 60, new DeliveryAddress("Cairo", "Tahrir Street", 15), 30);
        Console.WriteLine("Express Shipment Created");
        // Check: match these arguments with your InternationalShipment constructor
        Shipment international = new InternationalShipment("SH003", "Camera", 8, 120, new DeliveryAddress("Cairo", "Tahrir Street", 15), "Germany", 50);
        Console.WriteLine("International Shipment Created");
        // Copies made by MemberwiseClone don't call a constructor, so they are not counted
        Console.WriteLine($"\nTotal Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
        #endregion
        #region Question(7)
        /* Part 02 - Practical - 1. Object Copying
           Create CopyShipment() and demonstrate the difference between assigning
           one object variable to another and creating an actual copy.
        */
        DeliveryUtilities.PrintSystemTitle("Object Copying");
        Shipment shipment2 = shipment1;
        Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
        Console.WriteLine($"Assigned Shipment : {shipment2.TrackingCode}");
        Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");
        Shipment actualCopy = shipment1.CopyShipment();
        Console.WriteLine($"Actual Copy Is Same Object : {ReferenceEquals(shipment1, actualCopy)}");
        #endregion
        #region Question(8)
        /* Part 02 - Practical - 2. Shallow Copy
           Use MemberwiseClone(). The shipments are different objects but they share
           the same DeliveryAddress.
        */
        DeliveryUtilities.PrintSystemTitle("Shallow Copy");
        Shipment shallow = shipment1.ShallowCopy();
        Console.WriteLine($"Same Shipment Object : {ReferenceEquals(shipment1, shallow)}");
        PrintAddresses(shipment1, shallow);
        Console.WriteLine("Changing copied shipment address...");
        shallow.Destination.City = "Giza";
        PrintAddresses(shipment1, shallow);
        Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, shallow.Destination)}");
        #endregion
        #region Question(9)
        /* Part 02 - Practical - 3. Deep Copy
           Create a new Shipment and a new DeliveryAddress, so changing the copy
           does not change the original.
        */
        DeliveryUtilities.PrintSystemTitle("Deep Copy");
        shipment1.Destination.City = "Cairo";   // reset after the shallow copy demo
        Shipment deep = shipment1.DeepCopy();
        PrintAddresses(shipment1, deep);
        Console.WriteLine("Changing copied shipment address...");
        deep.Destination.City = "Giza";
        PrintAddresses(shipment1, deep);
        Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, deep.Destination)}");
        #endregion
        #region Question(10)
        /* Part 02 - Practical - 9, 10. Partial Class and Partial Method
           Shipment is split into several files. OnTrackingStatusChanged is declared in
           Shipment.Tracking.cs and implemented in Shipment.Notifications.cs.
        */
        DeliveryUtilities.PrintSystemTitle("Tracking Status");
        shipment1.UpdateTrackingStatus("In Transit");
        express.UpdateTrackingStatus("Out For Delivery");
        international.UpdateTrackingStatus("Delivered");
        #endregion
        #region Question(11)
        /* Part 02 - Practical - 8. Extension Methods
           Add GetSummary() and IsDelivered() in the static class ShipmentExtensions.
        */
        DeliveryUtilities.PrintSystemTitle("Extension Methods");
        Console.WriteLine(shipment1.GetSummary());
        Console.WriteLine(express.GetSummary());
        Console.WriteLine(international.GetSummary());
        Console.WriteLine($"\n{shipment1.TrackingCode} Is Delivered : {shipment1.IsDelivered()}");
        Console.WriteLine($"{international.TrackingCode} Is Delivered : {international.IsDelivered()}");
        #endregion
        #region Question(12)
        /* Part 02 - Practical - 7. Static Class
           Use DeliveryUtilities instead of repeating the separator and title code.
        */
        DeliveryUtilities.PrintSystemTitle("Static Utilities");
        DeliveryUtilities.PrintSeparator('-');
        Console.WriteLine("Delivery Center");
        DeliveryUtilities.PrintSeparator('-');
        Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
        #endregion
        DeliveryUtilities.PrintSystemTitle("Assignment Completed");
    }
    private static void PrintAddresses(Shipment original, Shipment copy)
    {
        Console.WriteLine($"Original Shipment Address : {original.Destination.City}");
        Console.WriteLine($"Copied Shipment Address   : {copy.Destination.City}\n");
    }
} 
