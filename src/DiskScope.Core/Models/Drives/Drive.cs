using System;
using System.Collections.Generic;
using System.Text;

namespace DiskScope.Core.Models.Drives;

public class Drive
{
    public required string Letter { get; set; }
    public string? Label { get; set; }
    public required double Capacity { get; set; }
    public required double Used { get; set; }
    public float PercentageFull
    {
        get => Capacity > 0 ? (float)(Used / Capacity * 100) : 0;
    }
}
