using System;
using System.Collections.Generic;

namespace TrafficControlSystem.Models;

public  class Challan
{
    public int ChallanId { get; set; }

    public string ChallanNumber { get; set; } = null!;

    public int PoleId { get; set; }

    public int CameraId { get; set; }

    public string VehiclePlateNo { get; set; } = null!;

    public bool IsHeavyVehicle { get; set; }

    public string ViolationType { get; set; } = null!;

    public int FineAmount { get; set; }

    public DateTime IssuedAt { get; set; }

    public string PaymentStatus { get; set; } = null!;

    public virtual Camera Camera { get; set; } = null!;

    public virtual Pole Pole { get; set; } = null!;
}
