using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanEngine_DAL.DTOs
{
    public class UpdateDocumentStatusDto
    {
        public int DocumentId { get; set; }
        public string Status { get; set; }
    }
}
