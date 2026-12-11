using System;
using System.Collections.Generic;

namespace TrafficControlSystem.Models;

public class Region
{
    public int RegionId { get; set; }

    public string? StateName { get; set; }

    public string? RegionName { get; set; }

    public  ICollection<Pole> Poles { get; set; } = new List<Pole>();

    public  ICollection<TrafficRoute> TrafficRoutes { get; set; } = new List<TrafficRoute>();
}
