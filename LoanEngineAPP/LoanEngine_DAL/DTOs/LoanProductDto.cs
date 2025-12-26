using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanEngine_DAL.DTOs
{
    public class LoanProductDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal MinAmount { get; set; }
        public decimal MaxAmount { get; set; }
        public decimal BaseInterestRate { get; set; }
        public int MaxTenureMonths { get; set; }
        public string Segment { get; set; }
    }
}
