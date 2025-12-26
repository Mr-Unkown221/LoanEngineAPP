using LoanEngine_DAL.DTOs;
using LoanEngine_DAL.Models;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace LoanEngine_DAL
{
    public class Repository
    {
        private readonly LoanEngineDbContext _context;

        public Repository(LoanEngineDbContext context)
        {
            _context = context;
        }

        public User ValidateUser(LoginDto dto)
        {
            return _context.Users.FirstOrDefault(u =>
                u.Username == dto.Username &&
                u.Password == dto.Password &&
                u.IsActive == true
            );
        }

        public List<CustomerDto> GetAllCustomers()
        {
            return _context.Customers
                .Select(c => new CustomerDto
                {
                    CustomerId = c.CustomerId,
                    Name = c.Name,
                    DateOfBirth = c.DateOfBirth.ToDateTime(TimeOnly.MinValue),
                    EmploymentType = c.EmploymentType,
                    MonthlyIncome = c.MonthlyIncome,
                    CityTier = c.CityTier.GetValueOrDefault(),
                    ExistingLoanObligation = c.ExistingLoanObligation.GetValueOrDefault()
                })
                .ToList();
        }

        public CustomerDto GetCustomerById(int customerId)
        {
            return _context.Customers
                .Where(c => c.CustomerId == customerId)
                .Select(c => new CustomerDto
                {
                    CustomerId = c.CustomerId,
                    Name = c.Name,
                    DateOfBirth = c.DateOfBirth.ToDateTime(TimeOnly.MinValue),
                    EmploymentType = c.EmploymentType,
                    MonthlyIncome = c.MonthlyIncome,
                    CityTier = c.CityTier.GetValueOrDefault(),
                    ExistingLoanObligation = c.ExistingLoanObligation.GetValueOrDefault()
                })
                .FirstOrDefault();
        }

        public void UpdateCustomerIncome(int customerId, decimal income)
        {
            var customer = _context.Customers.Find(customerId);
            if (customer == null) return;

            customer.MonthlyIncome = income;
            _context.SaveChanges();
        }

        public int GetRejectedApplicationsCount(int customerId, int lastMonths)
        {
            var fromDate = DateTime.Now.AddMonths(-lastMonths);

            return _context.LoanApplications.Count(a =>
                a.CustomerId == customerId &&
                a.Status == "Rejected" &&
                a.RequestedOn.HasValue &&
                a.RequestedOn.Value >= fromDate);
        }

        public List<LoanProductDto> GetAllLoanProducts()
        {
            return _context.LoanProducts
                .Select(p => new LoanProductDto
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    MinAmount = p.MinAmount,
                    MaxAmount = p.MaxAmount,
                    BaseInterestRate = p.BaseInterestRate,
                    MaxTenureMonths = p.MaxTenureMonths,
                    Segment = p.Segment
                })
                .ToList();
        }

        public LoanProductDto GetLoanProductById(int productId)
        {
            return _context.LoanProducts
                .Where(p => p.ProductId == productId)
                .Select(p => new LoanProductDto
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    MinAmount = p.MinAmount,
                    MaxAmount = p.MaxAmount,
                    BaseInterestRate = p.BaseInterestRate,
                    MaxTenureMonths = p.MaxTenureMonths,
                    Segment = p.Segment
                })
                .FirstOrDefault();
        }

        public int CreateLoanApplication(CreateLoanApplicationDto dto)
        {
            var app = new LoanApplication
            {
                CustomerId = dto.CustomerId,
                ProductId = dto.ProductId,
                AppliedAmount = dto.AppliedAmount,
                TenureMonths = dto.TenureMonths,
                Status = "New"
            };

            _context.LoanApplications.Add(app);
            _context.SaveChanges();

            return app.ApplicationId;
        }

        public List<LoanApplicationDto> GetAllLoanApplications()
        {
            return _context.LoanApplications
                .OrderByDescending(a => a.RequestedOn)
                .Select(a => new LoanApplicationDto
                {
                    ApplicationId = a.ApplicationId,
                    CustomerId = a.CustomerId,
                    ProductId = a.ProductId,
                    AppliedAmount = a.AppliedAmount,
                    TenureMonths = a.TenureMonths,
                    RequestedOn = a.RequestedOn ?? DateTime.MinValue,
                    Status = a.Status,
                    FinalInterestRate = a.FinalInterestRate,
                    RejectionReason = a.RejectionReason
                })
                .ToList();
        }

        public LoanApplicationDto GetApplicationById(int applicationId)
        {
            return _context.LoanApplications
                .Include(a => a.Customer)
                .Include(a => a.Product)
                .Include(a => a.Documents)
                .Include(a => a.RuleAudits)
                .Where(a => a.ApplicationId == applicationId)
                .Select(a => new LoanApplicationDto
                {
                    ApplicationId = a.ApplicationId,
                    CustomerId = a.CustomerId,
                    ProductId = a.ProductId,
                    AppliedAmount = a.AppliedAmount,
                    TenureMonths = a.TenureMonths,
                    RequestedOn = a.RequestedOn ?? DateTime.MinValue,
                    Status = a.Status,
                    FinalInterestRate = a.FinalInterestRate,
                    RejectionReason = a.RejectionReason,

                    Documents = a.Documents.Select(d => new DocumentDto
                    {
                        DocumentId = d.DocumentId,
                        ApplicationId = d.ApplicationId,
                        DocumentType = d.DocumentType,
                        UploadedOn = d.UploadedOn ?? DateTime.MinValue,
                        Status = d.Status,
                        CoverageMonths = d.CoverageMonths
                    }).ToList()
                })
                .FirstOrDefault();
        }

        public void UpdateApplicationDecision(int applicationId,string status,decimal? finalInterestRate,string rejectionReason)
        {
            var app = _context.LoanApplications.Find(applicationId);
            if (app == null) return;

            app.Status = status;
            app.FinalInterestRate = finalInterestRate;
            app.RejectionReason = rejectionReason;

            _context.SaveChanges();
        }

        public void AddDocument(AddDocumentDto dto,byte[] fileData,string contentType,string fileName)
        {
            var doc = new Document
            {
                ApplicationId = dto.ApplicationId,
                DocumentType = dto.DocumentType,
                CoverageMonths = dto.CoverageMonths,
                Status = "Pending",
                UploadedOn = DateTime.Now,

                // ✅ FILE STORAGE
                FileData = fileData,
                ContentType = contentType,
                FileName = fileName
            };

            _context.Documents.Add(doc);
            _context.SaveChanges();
        }

        public List<DocumentDto> GetDocumentsByApplication(int applicationId)
        {
            return _context.Documents
                .Where(d => d.ApplicationId == applicationId)
                .Select(d => new DocumentDto
                {
                    DocumentId = d.DocumentId,
                    ApplicationId = d.ApplicationId,
                    DocumentType = d.DocumentType,
                    UploadedOn = d.UploadedOn ?? DateTime.MinValue,
                    Status = d.Status,
                    CoverageMonths = d.CoverageMonths
                })
                .ToList();
        }

        public void UpdateDocumentStatus(UpdateDocumentStatusDto dto)
        {
            var doc = _context.Documents.Find(dto.DocumentId);
            if (doc == null) return;

            doc.Status = dto.Status;
            _context.SaveChanges();
        }

        public List<DocumentDto> GetAllDocuments()
        {
            return _context.Documents
                .Select(d => new DocumentDto
                {
                    DocumentId = d.DocumentId,
                    ApplicationId = d.ApplicationId,
                    DocumentType = d.DocumentType,
                    Status = d.Status,
                    CoverageMonths = d.CoverageMonths,
                    UploadedOn = d.UploadedOn
                })
                .ToList();
        }

        public DocumentFileDto GetDocumentFile(int documentId)
        {
            return _context.Documents
                .Where(d => d.DocumentId == documentId)
                .Select(d => new DocumentFileDto
                {
                    FileBytes = d.FileData,
                    ContentType = d.ContentType,
                    FileName = d.FileName
                })
                .FirstOrDefault();
        }

        public void AddRuleAudit(RuleAuditDto dto)
        {
            var audit = new RuleAudit
            {
                ApplicationId = dto.ApplicationId,
                RuleName = dto.RuleName,
                Outcome = dto.Outcome,
                Message = dto.Message
            };

            _context.RuleAudits.Add(audit);
            _context.SaveChanges();
        }

        public List<RuleAuditDto> GetRuleAudits(int applicationId)
        {
            return _context.RuleAudits
                .Where(r => r.ApplicationId == applicationId)
                .OrderBy(r => r.EvaluatedOn)
                .Select(r => new RuleAuditDto
                {
                    RuleAuditId = r.RuleAuditId,
                    ApplicationId = r.ApplicationId,
                    RuleName = r.RuleName,
                    Outcome = r.Outcome,
                    Message = r.Message,
                    EvaluatedOn = r.EvaluatedOn
                })
                .ToList();
        }

        public void ClearRuleAudits(int applicationId)
        {
            var audits = _context.RuleAudits
                .Where(r => r.ApplicationId == applicationId);

            _context.RuleAudits.RemoveRange(audits);
            _context.SaveChanges();
        }

        public List<LoanApplicationDto> GetLoanApplicationsByCustomer(int customerId)
        {
            return _context.LoanApplications
                .Where(a => a.CustomerId == customerId)
                .Select(a => new LoanApplicationDto
                {
                    ApplicationId = a.ApplicationId,
                    CustomerId = a.CustomerId,
                    ProductId = a.ProductId,
                    AppliedAmount = a.AppliedAmount,
                    TenureMonths = a.TenureMonths,
                    Status = a.Status
                })
                .ToList();
        }

    }
}
