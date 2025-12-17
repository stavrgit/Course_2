using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class BrandSpare
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Spare> Spares { get; set; } = new List<Spare>();
}
