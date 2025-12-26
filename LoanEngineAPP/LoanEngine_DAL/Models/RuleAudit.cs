using System;
using System.Collections.Generic;

namespace LoanEngine_DAL.Models;

public partial class RuleAudit
{
    public int RuleAuditId { get; set; }

    public int ApplicationId { get; set; }

    public string RuleName { get; set; } = null!;

    public string? Outcome { get; set; }

    public string Message { get; set; } = null!;

    public DateTime? EvaluatedOn { get; set; }

    public virtual LoanApplication Application { get; set; } = null!;
}
