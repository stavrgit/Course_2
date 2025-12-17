using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class Defect
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<DefectOrder> DefectOrders { get; set; } = new List<DefectOrder>();
}
