using System;
using System.Collections.Generic;

namespace LoanEngine_DAL.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public string? EmploymentType { get; set; }

    public decimal MonthlyIncome { get; set; }

    public int? CityTier { get; set; }

    public decimal? ExistingLoanObligation { get; set; }

    public virtual ICollection<LoanApplication> LoanApplications { get; set; } = new List<LoanApplication>();
}
