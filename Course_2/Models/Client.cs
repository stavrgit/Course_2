using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class Client
{
    public int Id { get; set; }

    public int? IdCity { get; set; }

    public int? IdStreet { get; set; }

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? Patronymic { get; set; }

    public DateOnly? BirthDate { get; set; }

    public int? PassportSeries { get; set; }

    public int? PassportNumber { get; set; }

    public string? PassportIssuedBy { get; set; }

    public string NumberHome { get; set; } = null!;

    public virtual ICollection<DiscountCard> DiscountCards { get; set; } = new List<DiscountCard>();

    public virtual City? IdCityNavigation { get; set; }

    public virtual Street? IdStreetNavigation { get; set; }

    public virtual ICollection<Individual> Individuals { get; set; } = new List<Individual>();

    public virtual ICollection<LegalEntity> LegalEntities { get; set; } = new List<LegalEntity>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
