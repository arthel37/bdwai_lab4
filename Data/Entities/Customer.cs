using System;
using System.Collections.Generic;

namespace lab4.Data.Entities;

public partial class Customer
{
    public int Id { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? City { get; set; }

    public string? Street { get; set; }

    public string? PhoneNumber { get; set; }

    public string? PostCode { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
