using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace TechnicalAssesment.Api.Filter
{
    public class SwaggerAuthorizationFilter : IOperationFilter
    {
        public void Apply(
            OpenApiOperation operation,
            OperationFilterContext context)
        {
            var metadata = context.ApiDescription
                .ActionDescriptor.EndpointMetadata;

            var allowsAnonymous = metadata
                .OfType<AllowAnonymousAttribute>()
                .Any();

            var requiresAuthorization = metadata
                .OfType<AuthorizeAttribute>()
                .Any();

            if (allowsAnonymous || !requiresAuthorization)
            {
                return;
            }

            operation.Security.Add(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        }
    }
}
