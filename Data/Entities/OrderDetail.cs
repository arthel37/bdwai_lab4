using System;
using System.Collections.Generic;

namespace lab4.Data.Entities;

public partial class OrderDetail
{
    public int Id { get; set; }

    public int? OrderId { get; set; }

    public int? PizzaId { get; set; }

    public decimal? UnitPrice { get; set; }

    public int? Quantity { get; set; }

    public int? Discount { get; set; }

    public string? Comments { get; set; }

    public virtual Order? Order { get; set; }

    public virtual Pizza? Pizza { get; set; }
}
