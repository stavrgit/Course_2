using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class Qualification
{
    public int Id { get; set; }

    public string Level { get; set; } = null!;

    public virtual ICollection<EmploymentRecord> EmploymentRecords { get; set; } = new List<EmploymentRecord>();
}
