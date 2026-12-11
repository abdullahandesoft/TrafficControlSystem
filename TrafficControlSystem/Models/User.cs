using System;
using System.Collections.Generic;

namespace TrafficControlSystem.Models;

public  class User
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Role { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public bool IsActive { get; set; }

    public  ICollection<EmergencyOverride> EmergencyOverrides { get; set; } = new List<EmergencyOverride>();
}
