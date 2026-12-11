using System;
using System.Collections.Generic;

namespace TrafficControlSystem.Models;

public  class Pole
{
    public int PoleId { get; set; }

    public string UniquePoleNumber { get; set; } = null!;

    public int RegionId { get; set; }

    public bool Status { get; set; }

    public  ICollection<Camera> Cameras { get; set; } = new List<Camera>();

    public  ICollection<Challan> Challans { get; set; } = new List<Challan>();

    public  ICollection<EmergencyOverride> EmergencyOverrides { get; set; } = new List<EmergencyOverride>();

    public  Region? Region { get; set; } = null!;

    public  ICollection<TrafficLog> TrafficLogs { get; set; } = new List<TrafficLog>();
}
