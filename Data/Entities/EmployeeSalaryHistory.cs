using System;
using System.Collections.Generic;

namespace lab4.Data.Entities;

public partial class EmployeeSalaryHistory
{
    public int Id { get; set; }

    public int? EmployeeId { get; set; }

    public decimal? OldRate { get; set; }

    public decimal? NewRate { get; set; }

    public DateTime? ChangeDate { get; set; }

    public virtual Employee? Employee { get; set; }
}
