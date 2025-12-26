using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanEngine_DAL.DTOs
{
    public class RuleAuditDto
    {
        public int RuleAuditId { get; set; }
        public int ApplicationId { get; set; }
        public string RuleName { get; set; }
        public string Outcome { get; set; }
        public string Message { get; set; }
        public DateTime? EvaluatedOn { get; set; }
    }
}
