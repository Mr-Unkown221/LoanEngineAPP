using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanEngine_DAL.DTOs
{
    public class LoanApplicationDto
    {
        public int ApplicationId { get; set; }
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public decimal AppliedAmount { get; set; }
        public int TenureMonths { get; set; }
        public DateTime RequestedOn { get; set; }
        public string Status { get; set; }
        public decimal? FinalInterestRate { get; set; }
        public string RejectionReason { get; set; }

        public CustomerDto Customer { get; set; }
        public LoanProductDto Product { get; set; }

        public List<DocumentDto> Documents { get; set; }
        public List<RuleAuditDto> RuleAudits { get; set; }
    }
}
