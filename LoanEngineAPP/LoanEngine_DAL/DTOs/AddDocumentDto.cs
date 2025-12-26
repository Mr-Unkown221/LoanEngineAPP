using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanEngine_DAL.DTOs
{
    public class AddDocumentDto
    {
        public int ApplicationId { get; set; }
        public string DocumentType { get; set; }
        public int CoverageMonths { get; set; }   
      
    }
}
