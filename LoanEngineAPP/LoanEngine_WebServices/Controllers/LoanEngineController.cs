using LoanEngine_DAL;
using LoanEngine_DAL.Models;
using LoanEngine_DAL.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using LoanEngine_WebServices.DTOs;
namespace LoanEngine_WebServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanEngineController : ControllerBase
    {
        public Repository repo { get; set; }

        public LoanEngineController()
        {
            repo = new Repository(new LoanEngineDbContext());
        }


        [HttpGet]
        [Route("Index")]
        [AllowAnonymous]
        public IActionResult Index()
        {
            return Ok("LoanEngine Web API is running");
        }

        [HttpGet]
        [Route("GetCustomers")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public IActionResult GetCustomers()
        {
            try
            {
                return Ok(repo.GetAllCustomers());
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetCustomerById")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult GetCustomerById(int customerId)
        {
            try
            {
                if (customerId <= 0)
                    return BadRequest("Customer ID must be greater than 0");

                var customer = repo.GetCustomerById(customerId);
                if (customer == null)
                    return NotFound("Customer not found");

                return Ok(customer);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPut]
        [Route("UpdateCustomerIncome")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateCustomerIncome(int customerId, decimal income)
        {
            try
            {
                repo.UpdateCustomerIncome(customerId, income);
                return Ok("Customer income updated successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetRejectedApplicationsCount")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult GetRejectedApplicationsCount(int customerId, int lastMonths)
        {
            try
            {
                int count = repo.GetRejectedApplicationsCount(customerId, lastMonths);
                return Ok(count);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetLoanProducts")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public IActionResult GetLoanProducts()
        {
            try
            {
                return Ok(repo.GetAllLoanProducts());
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetLoanProductById")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public IActionResult GetLoanProductById(int productId)
        {
            try
            {
                if (productId <= 0)
                    return BadRequest("Product ID must be greater than 0");

                var product = repo.GetLoanProductById(productId);
                if (product == null)
                    return NotFound("Loan product not found");

                return Ok(product);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        [Route("CreateLoanApplication")]
        [Authorize(Roles = "Customer,LoanOfficer")]
        public IActionResult CreateLoanApplication([FromBody] CreateLoanApplicationDto dto)
        {
            try
            {
                int applicationId = repo.CreateLoanApplication(dto);
                return Ok(new { ApplicationId = applicationId });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetLoanApplications")]
        [Authorize(Roles = "Admin,LoanOfficer,Compliance")]
        public IActionResult GetLoanApplications()
        {
            try
            {
                return Ok(repo.GetAllLoanApplications());
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetLoanApplicationById")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer,Compliance")]
        public IActionResult GetLoanApplicationById(int applicationId)
        {
            try
            {
                var application = repo.GetApplicationById(applicationId);
                if (application == null)
                    return NotFound("Loan application not found");

                return Ok(application);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPut]
        [Route("UpdateLoanDecision")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult UpdateLoanDecision(int applicationId, string status,decimal? finalInterestRate,string rejectionReason)
        {
            try
            {
                repo.UpdateApplicationDecision(
                    applicationId, status, finalInterestRate, rejectionReason);

                return Ok("Loan decision updated successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost]
        [Route("AddDocument")]
        [Authorize(Roles = "Customer,LoanOfficer")]
        [Consumes("multipart/form-data")]
        public IActionResult AddDocument([FromForm] AddDocumentDto dto,[FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is required");

            byte[] fileBytes;
            using (var ms = new MemoryStream())
            {
                file.CopyTo(ms);
                fileBytes = ms.ToArray();
            }

            repo.AddDocument(dto, fileBytes, file.ContentType, file.FileName);

            return Ok("Document uploaded successfully");
        }

        [HttpGet]
        [Route("GetLoanApplicationsByCustomer")]
        [Authorize(Roles = "Customer")]
        public IActionResult GetLoanApplicationsByCustomer(int customerId)
        {
            try
            {
                if (customerId <= 0)
                    return BadRequest("Customer ID must be greater than 0");

                var applications = repo.GetLoanApplicationsByCustomer(customerId);
                return Ok(applications);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetDocumentsByApplication")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public IActionResult GetDocumentsByApplication(int applicationId)
        {
            try
            {
                return Ok(repo.GetDocumentsByApplication(applicationId));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetAllDocuments")]
        [Authorize(Roles = "LoanOfficer")]
        public IActionResult GetAllDocuments()
        {
            try
            {
                return Ok(repo.GetAllDocuments());
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPut]
        [Route("UpdateDocumentStatus")]
        [Authorize(Roles = "LoanOfficer")]
        public IActionResult UpdateDocumentStatus([FromBody] UpdateDocumentStatusDto dto)
        {
            try
            {
                repo.UpdateDocumentStatus(dto);
                return Ok("Document status updated successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("DownloadDocument/{documentId}")]
        [Authorize(Roles = "Admin,LoanOfficer,Customer")]
        public IActionResult DownloadDocument(int documentId)
        {
            try
            {
                var document = repo.GetDocumentFile(documentId);
                if (document == null)
                    return NotFound("Document not found");

                return File(
                    document.FileBytes,
                    document.ContentType,
                    document.FileName
                );
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetRuleAudits")]
        [Authorize(Roles = "Admin,Compliance")]
        public IActionResult GetRuleAudits(int applicationId)
        {
            try
            {
                return Ok(repo.GetRuleAudits(applicationId));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpDelete]
        [Route("ClearRuleAudits")]
        [Authorize(Roles = "Admin")]
        public IActionResult ClearRuleAudits(int applicationId)
        {
            try
            {
                repo.ClearRuleAudits(applicationId);
                return Ok("Rule audits cleared successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }


    }
}
