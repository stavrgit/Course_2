using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class DiscountCard
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int? IdClient { get; set; }

    public virtual Client? IdClientNavigation { get; set; }
}
