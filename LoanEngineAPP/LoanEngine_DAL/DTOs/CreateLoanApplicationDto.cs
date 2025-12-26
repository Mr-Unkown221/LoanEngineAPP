using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanEngine_DAL.DTOs
{
    public class CreateLoanApplicationDto
    {
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public decimal AppliedAmount { get; set; }
        public int TenureMonths { get; set; }
    }
}
