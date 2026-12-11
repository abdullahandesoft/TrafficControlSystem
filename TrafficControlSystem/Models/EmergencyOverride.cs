using System;
using System.Collections.Generic;

namespace TrafficControlSystem.Models;

public  class EmergencyOverride
{
    public int OverrideId { get; set; }

    public int PoleId { get; set; }

    public int RouteId { get; set; }

    public string? EmergencyType { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int TriggeredByUserId { get; set; }

    public  Pole Pole { get; set; } = null!;

    public  TrafficRoute Route { get; set; } = null!;

    public  User TriggeredByUser { get; set; } = null!;
}
