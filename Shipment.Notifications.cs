using System;

namespace SmartDeliverySystem;

public abstract partial class Shipment
{
    partial void OnTrackingStatusChanged(string newStatus)
    {
        Console.WriteLine($"Tracking status changed to: {newStatus}");
    }
}
