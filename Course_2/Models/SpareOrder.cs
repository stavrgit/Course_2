using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class SpareOrder
{
    public int Id { get; set; }

    public int? IdSpare { get; set; }

    public int? IdOrders { get; set; }

    public decimal? Quantity { get; set; }

    public virtual Order? IdOrdersNavigation { get; set; }

    public virtual Spare? IdSpareNavigation { get; set; }
}
