using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class ProductOrder
{
    public int Id { get; set; }

    public int? IdProduct { get; set; }

    public int? IdOrders { get; set; }

    public int? Quantity { get; set; }

    public virtual Order? IdOrdersNavigation { get; set; }

    public virtual Product? IdProductNavigation { get; set; }
}
