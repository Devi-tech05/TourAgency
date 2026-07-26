using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace TourAgency.Api.OpenApi;

public sealed class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Paste the token you got from POST /api/auth/login."
        };

        var bearerReference = new OpenApiSecuritySchemeReference("Bearer", document, null);
        var requirement = new OpenApiSecurityRequirement { [bearerReference] = new List<string>() };

        foreach (var group in context.DescriptionGroups)
        {
            foreach (var apiDescription in group.Items)
            {
                if (apiDescription.ActionDescriptor is not ControllerActionDescriptor descriptor)
                    continue;

                var requiresAuth = descriptor.EndpointMetadata.OfType<IAuthorizeData>().Any();
                if (!requiresAuth)
                    continue;

                var path = "/" + apiDescription.RelativePath?.TrimStart('/');
                if (string.IsNullOrEmpty(apiDescription.HttpMethod) || !document.Paths.TryGetValue(path, out var pathItem))
                    continue;

                var method = new HttpMethod(apiDescription.HttpMethod);
                if (pathItem.Operations!.TryGetValue(method, out var operation))
                    operation.Security = new List<OpenApiSecurityRequirement> { requirement };
            }
        }

        return Task.CompletedTask;
    }
}
