using System.Text.Json.Nodes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using TourAgency.Services.Models.Requests.Users;

namespace TourAgency.Api.OpenApi
{
    public class UserLoginRequestExampleTransormer : IOpenApiSchemaTransformer
    {
        public Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)
        {
            if (context.JsonTypeInfo.Type == typeof(UserLoginRequest))
            {
                schema.Example = new JsonObject
                {
                    ["username"] = "nino123",
                    ["password"] = "P@ssw0rd!"
                };
            }
            return Task.CompletedTask;
        }
    }
}
