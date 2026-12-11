using System;
using System.Collections.Generic;

namespace TrafficControlSystem.Models;

public  class ApiClient
{
    public int ClientId { get; set; }

    public string AppName { get; set; } = null!;

    public string ApiKey { get; set; } = null!;

    public int RateLimitPerMin { get; set; }

    public bool IsActive { get; set; }
}
