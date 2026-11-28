using System;
using System.Collections.Generic;

namespace lab4.Data.Entities;

public partial class Pizza
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public decimal? Price { get; set; }

    public string? Ingredients { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
