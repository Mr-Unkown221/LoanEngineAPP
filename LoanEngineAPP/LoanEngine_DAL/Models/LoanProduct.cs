using System;
using System.Collections.Generic;

namespace LoanEngine_DAL.Models;

public partial class LoanProduct
{
    public int ProductId { get; set; }

    public string Name { get; set; } = null!;

    public decimal MinAmount { get; set; }

    public decimal MaxAmount { get; set; }

    public decimal BaseInterestRate { get; set; }

    public int MaxTenureMonths { get; set; }

    public string? Segment { get; set; }

    public virtual ICollection<LoanApplication> LoanApplications { get; set; } = new List<LoanApplication>();
}
