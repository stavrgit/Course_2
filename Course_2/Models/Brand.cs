using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class Brand
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
