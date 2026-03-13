using System;
using System.Collections.Generic;

namespace Managing.Models;

public partial class Salary
{
    public int SalaryId { get; set; }

    public int? UserId { get; set; }

    public decimal? BaseSalary { get; set; }

    public decimal? Bonus { get; set; }

    public decimal? Deductions { get; set; }

    public decimal? NetSalary { get; set; }

    public string? SalaryMonth { get; set; }

    public int? SalaryYear { get; set; }

    public DateOnly? PaidDate { get; set; }

    public virtual User? User { get; set; }
}
