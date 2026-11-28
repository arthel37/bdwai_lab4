using System;
using System.Collections.Generic;

namespace lab4.Data.Entities;

public partial class VwOrderSummary
{
    public int Id { get; set; }

    public DateTime? OrderDate { get; set; }

    public string? CustomerFirstName { get; set; }

    public string? CustomerLastName { get; set; }

    public string? EmployeeFirstName { get; set; }

    public string? EmployeeLastName { get; set; }

    public decimal FullPrice { get; set; }
}
