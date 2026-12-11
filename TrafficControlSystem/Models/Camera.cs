using System;
using System.Collections.Generic;

namespace TrafficControlSystem.Models;

public  class Camera
{
    public int CameraId { get; set; }

    public int PoleId { get; set; }

    public string? InstalledDirection { get; set; }

    public string StreamUrl { get; set; } = null!;

    public virtual ICollection<Challan> Challans { get; set; } = new List<Challan>();

    public virtual Pole? Pole { get; set; }

    public virtual ICollection<TrafficLog> TrafficLogs { get; set; } = new List<TrafficLog>();
}
