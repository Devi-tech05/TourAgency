using System.Text.Json.Nodes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using TourAgency.Services.Models.Requests.Users;

namespace TourAgency.Api.OpenApi
{
    public sealed class UserRegisterRequestExampleTransformer : IOpenApiSchemaTransformer
    {
        public Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)
        {
            if (context.JsonTypeInfo.Type == typeof(UserRegisterRequest))
            {
                schema.Example = new JsonObject
                {
                    ["username"] = "nino123",
                    ["password"] = "P@ssw0rd!",
                    ["firstName"] = "Nino",
                    ["lastName"] = "Beridze",
                    ["personalId"] = "01001012345",
                    ["doB"] = "2000-05-14",
                    ["email"] = "nino@example.com",
                    ["phone"] = "+995500123456",
                    ["address"] = "Tbilisi, Georgia"
                };
            }

            return Task.CompletedTask;
        }
    }
}
