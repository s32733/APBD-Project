using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace RevenueRecognition.Api.Auth;

public class AuthorizeOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var hasAuthorize = context.MethodInfo.DeclaringType?
                               .GetCustomAttributes(true)
                               .OfType<AuthorizeAttribute>()
                               .Any() == true
                           || context.MethodInfo
                               .GetCustomAttributes(true)
                               .OfType<AuthorizeAttribute>()
                               .Any();

        if (!hasAuthorize) return;
        
        operation.Security ??= new List<OpenApiSecurityRequirement>();
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecuritySchemeReference("Bearer"),
                new List<string>()
            }
        });
    }
}


public class BearerSecurityDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        foreach (var path in swaggerDoc.Paths.Values)
        {
            if (path.Operations is null) continue;

            foreach (var operation in path.Operations.Values)
            {
                if (operation.Security is not { Count: > 0 }) continue;

                operation.Security = new List<OpenApiSecurityRequirement>
                {
                    new()
                    {
                        {
                            new OpenApiSecuritySchemeReference("Bearer", swaggerDoc),
                            new List<string>()
                        }
                    }
                };
            }
        }
    }
}
