using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Linq;

public class FileUploadOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var hasFileUpload = context.ApiDescription.ParameterDescriptions
            .Any(p => p.Type == typeof(Microsoft.AspNetCore.Http.IFormFile));

        if (!hasFileUpload) return;

        operation.RequestBody = new OpenApiRequestBody
        {
            Content =
            {
                ["multipart/form-data"] = new OpenApiMediaType
                {
                    Schema = new OpenApiSchema
                    {
                        Type = "object",
                        Properties =
                        {
                            ["applicationId"] = new OpenApiSchema { Type = "integer" },
                            ["documentType"] = new OpenApiSchema { Type = "string" },
                            ["coverageMonths"] = new OpenApiSchema { Type = "integer" },
                            ["file"] = new OpenApiSchema
                            {
                                Type = "string",
                                Format = "binary"
                            }
                        },
                        Required = { "applicationId", "documentType", "coverageMonths", "file" }
                    }
                }
            }
        };
    }
}
