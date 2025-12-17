using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class InventoryLog
{
    public int Id { get; set; }

    public int? IdSpare { get; set; }

    public int? IdOrder { get; set; }

    public int Quantity { get; set; }

    public string? OperationType { get; set; }

    public DateTime? OperationDate { get; set; }

    public virtual Order? IdOrderNavigation { get; set; }

    public virtual Spare? IdSpareNavigation { get; set; }
}
