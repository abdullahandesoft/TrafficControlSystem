using System;
using System.Collections.Generic;

namespace TrafficControlSystem.Models;

public  class TrafficLog
{
    public int LogId { get; set; }

    public int PoleId { get; set; }

    public int CameraId { get; set; }

    public DateOnly RecordedDate { get; set; }

    public TimeOnly RecordedTime { get; set; }

    public int VehicleCount { get; set; }

    public int HeavyVehicleCount { get; set; }

    public string? CongestionLevel { get; set; }

    public  Camera Camera { get; set; } = null!;

    public  Pole Pole { get; set; } = null!;
}
