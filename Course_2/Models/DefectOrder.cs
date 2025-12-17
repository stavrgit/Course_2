using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class DefectOrder
{
    public int Id { get; set; }

    public int? IdDefect { get; set; }

    public int? IdOrders { get; set; }

    public decimal? Quantity { get; set; }

    public virtual Defect? IdDefectNavigation { get; set; }

    public virtual Order? IdOrdersNavigation { get; set; }
}
