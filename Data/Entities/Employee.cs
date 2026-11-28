using System;
using System.Collections.Generic;

namespace lab4.Data.Entities;

public partial class Employee
{
    public int Id { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public int? JobPosition { get; set; }

    public decimal? Rate { get; set; }

    public decimal? Bonus { get; set; }

    public DateTime? HireDate { get; set; }

    public virtual ICollection<EmployeeSalaryHistory> EmployeeSalaryHistories { get; set; } = new List<EmployeeSalaryHistory>();

    public virtual JobPosition? JobPositionNavigation { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
