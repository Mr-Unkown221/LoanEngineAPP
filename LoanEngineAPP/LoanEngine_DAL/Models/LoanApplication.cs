using System;
using System.Collections.Generic;

namespace LoanEngine_DAL.Models;

public partial class LoanApplication
{
    public int ApplicationId { get; set; }

    public int CustomerId { get; set; }

    public int ProductId { get; set; }

    public decimal AppliedAmount { get; set; }

    public int TenureMonths { get; set; }

    public DateTime? RequestedOn { get; set; }

    public string? Status { get; set; }

    public decimal? FinalInterestRate { get; set; }

    public string? RejectionReason { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    public virtual LoanProduct Product { get; set; } = null!;

    public virtual ICollection<RuleAudit> RuleAudits { get; set; } = new List<RuleAudit>();
}
