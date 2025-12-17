using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class Worker
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public int? IdCity { get; set; }

    public int? IdStreet { get; set; }

    public string LastName { get; set; } = null!;

    public string? Patronymic { get; set; }

    public string HouseNumber { get; set; } = null!;

    public float? Experience { get; set; }

    public DateOnly? BirthDate { get; set; }

    public virtual ICollection<EmploymentRecord> EmploymentRecords { get; set; } = new List<EmploymentRecord>();

    public virtual City? IdCityNavigation { get; set; }

    public virtual Street? IdStreetNavigation { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
