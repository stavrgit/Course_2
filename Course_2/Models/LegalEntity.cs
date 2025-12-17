using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class LegalEntity
{
    public int Id { get; set; }

    public int? IdClient { get; set; }

    public int? IdBank { get; set; }

    public string Name { get; set; } = null!;

    public string? CodeOk { get; set; }

    public string? Abbreviation { get; set; }

    public string? BankAccountNum { get; set; }

    public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();

    public virtual Bank? IdBankNavigation { get; set; }

    public virtual Client? IdClientNavigation { get; set; }
}
