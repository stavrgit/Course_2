using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class Individual
{
    public int Id { get; set; }

    public string? NumberPhone { get; set; }

    public int? IdClient { get; set; }

    public virtual Client? IdClientNavigation { get; set; }
}
