namespace LoanEngine_WebServices.DTOs
{
    public class AddDocumentFormDto
    {
        public int ApplicationId { get; set; }
        public string DocumentType { get; set; }
        public int CoverageMonths { get; set; }
        public IFormFile File { get; set; }
    }
}
