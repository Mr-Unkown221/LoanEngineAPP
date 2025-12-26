using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanEngine_DAL.DTOs
{
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string EmploymentType { get; set; }
        public decimal MonthlyIncome { get; set; }
        public int CityTier { get; set; }
        public decimal ExistingLoanObligation { get; set; }
    }
}
