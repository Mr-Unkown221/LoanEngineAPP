using System;
using System.Collections.Generic;

namespace LoanEngine_DAL.Models;

public partial class Document
{
    public int DocumentId { get; set; }

    public int ApplicationId { get; set; }

    public string? DocumentType { get; set; }

    public DateTime? UploadedOn { get; set; }

    public string? Status { get; set; }

    public int? CoverageMonths { get; set; }

    public byte[] FileData { get; set; }

    public string ContentType { get; set; }

    public string FileName { get; set; }

    
    public virtual LoanApplication Application { get; set; } = null!;
}
