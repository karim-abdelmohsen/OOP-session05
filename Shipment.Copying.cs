using System;

namespace SmartDeliverySystem;

// Part of Shipment: static members and copying
public abstract partial class Shipment
{
    // Shared between all shipment objects
    private static int TotalShipmentsCreated;

    // Runs automatically once, before the first use of the class
    static Shipment()
    {
        TotalShipmentsCreated = 0;
        Console.WriteLine("Shipment System Initialized");
    }

    public static int GetTotalShipmentsCreated()
    {
        return TotalShipmentsCreated++;
    }

    // New object, but reference members (Destination) are shared
    public Shipment ShallowCopy()
    {
        return (Shipment)MemberwiseClone();
    }

    // New Shipment and new DeliveryAddress
    public Shipment DeepCopy()
    {
        Shipment copy = (Shipment)MemberwiseClone();
        copy.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
        return copy;
    }

    public Shipment CopyShipment()
    {
        return DeepCopy();
    }
}
