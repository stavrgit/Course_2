using System;
using System.Collections.Generic;

namespace Course_2.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public float? ServiceLife { get; set; }

    public string? Pfoto { get; set; }

    public int? IdBrand { get; set; }

    public int? IdCountry { get; set; }

    public int? IdProductType { get; set; }

    public int? IdManufacturer { get; set; }

    public virtual Brand? IdBrandNavigation { get; set; }

    public virtual Country? IdCountryNavigation { get; set; }

    public virtual Manufacturer? IdManufacturerNavigation { get; set; }

    public virtual ProductType? IdProductTypeNavigation { get; set; }

    public virtual ICollection<ProductOrder> ProductOrders { get; set; } = new List<ProductOrder>();
}
