using System;
using System.Collections.Generic;

namespace lab4.Data.Entities;

public partial class VwEmployeesWithPosition
{
    public int Id { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Title { get; set; }

    public decimal? Rate { get; set; }
}
