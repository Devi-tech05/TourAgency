using System.Text;
using TourAgency.Api.OpenApi;
using TourAgency.Services.DI;
using TourAgency.Repositories.DI;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using TourAgency.Api.Authentication;

var builder = WebApplication.CreateBuilder(args);

// Register MVC controllers so attribute-routed API endpoints work
builder.Services.AddControllers();
// Register OpenAPI document generation (powers the Swagger UI)
builder.Services.AddOpenApi();

// Register the DbContext and repositories (data access layer)
builder.Services.AddTourAgencyRepositories(builder.Configuration.GetConnectionString("DefaultConnection")!);
// Register the business/service layer
builder.Services.AddTourAgencyServices();

// Add a "Bearer" auth option to the OpenAPI doc so Swagger UI can send a JWT
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});

var jwtSettings = builder.Configuration.GetSection("Jwt");
var signingKey = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

// Configure JWT bearer authentication as the default auth scheme
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(signingKey)
    };
});

// Register the JWT token generator as a singleton
builder.Services.AddSingleton<JwtTokenGenerator>();

// Define a CORS policy allowing the Blazor client origins to call this API
builder.Services.AddCors(options =>
{
    options.AddPolicy("Client", policy => policy
        .WithOrigins("http://localhost:5179", "https://localhost:7227")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "TourAgency API v1");
    });
}
else
{
    app.UseHttpsRedirection();
}

app.UseCors("Client");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();