using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class Street
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Client> Clients { get; set; } = new List<Client>();

    public virtual ICollection<Worker> Workers { get; set; } = new List<Worker>();
}
