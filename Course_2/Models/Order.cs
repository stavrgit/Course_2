using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class Order
{
    public int Id { get; set; }

    public int? IdWorker { get; set; }

    public int? IdClient { get; set; }

    public decimal? RepairCost { get; set; }

    public DateOnly? HireDate { get; set; }

    public DateOnly? IssueDate { get; set; }

    public float? RepairDuration { get; set; }

    public virtual ICollection<DefectOrder> DefectOrders { get; set; } = new List<DefectOrder>();

    public virtual Client? IdClientNavigation { get; set; }

    public virtual Worker? IdWorkerNavigation { get; set; }

    public virtual ICollection<InventoryLog> InventoryLogs { get; set; } = new List<InventoryLog>();

    public virtual ICollection<ProductOrder> ProductOrders { get; set; } = new List<ProductOrder>();

    public virtual ICollection<SpareOrder> SpareOrders { get; set; } = new List<SpareOrder>();
}
