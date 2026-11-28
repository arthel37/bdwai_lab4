using System;
using System.Collections.Generic;

namespace lab4.Data.Entities;

public partial class JobPosition
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public decimal? RateFrom { get; set; }

    public decimal? RateTo { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
