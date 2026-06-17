using System;
using System.Collections.Generic;

namespace MasterPolAPI.Models;

public partial class MaterialType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal DefectPercentage { get; set; }
}
