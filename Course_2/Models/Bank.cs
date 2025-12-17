using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class Bank
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<LegalEntity> LegalEntities { get; set; } = new List<LegalEntity>();
}
