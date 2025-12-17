using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class Contract
{
    public int Id { get; set; }

    public int? IdBrand { get; set; }

    public int? IdLegalEntity { get; set; }

    public string Name { get; set; } = null!;

    public string? ContractNume { get; set; }

    public string? DepartamentPhone { get; set; }

    public virtual Brand? IdBrandNavigation { get; set; }

    public virtual LegalEntity? IdLegalEntityNavigation { get; set; }
}
