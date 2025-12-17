using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class Spare
{
    public int Id { get; set; }

    public int? IdBrandSpare { get; set; }

    public string Name { get; set; } = null!;

    public decimal? Price { get; set; }

    public virtual BrandSpare? IdBrandSpareNavigation { get; set; }

    public virtual ICollection<InventoryLog> InventoryLogs { get; set; } = new List<InventoryLog>();

    public virtual ICollection<SpareOrder> SpareOrders { get; set; } = new List<SpareOrder>();
}
