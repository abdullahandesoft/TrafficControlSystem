using System;
using System.Collections.Generic;

namespace TrafficControlSystem.Models;

public  class TrafficRoute
{
    public int RouteId { get; set; }

    public string RouteName { get; set; } = null!;

    public string StartingPoint { get; set; } = null!;

    public string EndingPoint { get; set; } = null!;

    public int RegionId { get; set; }

    public  ICollection<EmergencyOverride> EmergencyOverrides { get; set; } = new List<EmergencyOverride>();

    public  Region Region { get; set; } = null!;
}
