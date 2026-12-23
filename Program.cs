using System;

namespace SmartDeliverySystem;

public static class Assignment05
{
    public static void Run()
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
        a) A new object whose fields are copied as they are from the original.
         b) A new object where the referenced objects are also copied.
         c) Only their references are copied, so both objects share them.
         d) New objects are created for them, so each copy is independent.
            (Immutable types like string can be shared safely.)
         e) Duplicating a shipment to send it to another city: changing the new
            address must not change the original shipment's address.
        #endregion





    }

} 
