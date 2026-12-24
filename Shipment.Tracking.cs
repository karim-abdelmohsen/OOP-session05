using System;

namespace SmartDeliverySystem;

// Part of Shipment: tracking members
public abstract partial class Shipment
{
    private string trackingStatus = "Pending";

    // Declaration only, the implementation is in Shipment.Notifications.cs
    partial void OnTrackingStatusChanged(string newStatus);

    public string GetTrackingStatus()
    {
        return trackingStatus;
    }

    public void UpdateTrackingStatus(string newStatus)
    {
        if (string.IsNullOrWhiteSpace(newStatus) || newStatus == trackingStatus)
            return;

        trackingStatus = newStatus;
        OnTrackingStatusChanged(newStatus);
    }
}
