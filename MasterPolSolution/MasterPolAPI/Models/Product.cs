using System;
using System.Collections.Generic;

namespace MasterPolAPI.Models;

public partial class Product
{
    public int Id { get; set; }

    public int ProductTypeId { get; set; }

    public string Name { get; set; } = null!;

    public int Article { get; set; }

    public decimal MinPartnerPrice { get; set; }

    public virtual ICollection<PartnerProduct> PartnerProducts { get; set; } = new List<PartnerProduct>();

    public virtual ProductType ProductType { get; set; } = null!;
}
