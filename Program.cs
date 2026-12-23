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
        a) The reference is copied, so both variables point to the same object.
        b) No.No new object is created on the heap, we only get a second variable
            for the same object, so a change through one is seen through the other.
         c) Copying an object creates a new, separate object with the same data.
            Copying a reference only copies the address of the existing object.
        #endregion

    }
     
} 
