using System;
using System.Collections.Generic;

namespace MasterPolAPI.Models;

public partial class Partner
{
    public int Id { get; set; }

    public int PartnerTypeId { get; set; }

    public string Name { get; set; } = null!;

    public string DirectorLastName { get; set; } = null!;

    public string DirectorFirstName { get; set; } = null!;

    public string? DirectorMiddleName { get; set; }

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string PostalCode { get; set; } = null!;

    public string Region { get; set; } = null!;

    public string City { get; set; } = null!;

    public string Street { get; set; } = null!;

    public string House { get; set; } = null!;

    public string Inn { get; set; } = null!;

    public int Rating { get; set; }

    public virtual ICollection<PartnerProduct> PartnerProducts { get; set; } = new List<PartnerProduct>();

    public virtual PartnerType PartnerType { get; set; } = null!;
}
