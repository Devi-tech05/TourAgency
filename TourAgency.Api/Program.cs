using System.Text;
using TourAgency.Api.OpenApi;
using TourAgency.Services.DI;
using TourAgency.Repositories.DI;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using TourAgency.Api.Authentication;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddTourAgencyRepositories(
    builder.Configuration.GetConnectionString("DefaultConnection")!);
builder.Services.AddTourAgencyServices();

builder.Services.AddOpenApi(options =>
{
    options.AddSchemaTransformer<UserRegisterRequestExampleTransformer>();
    options.AddSchemaTransformer<UserLoginRequestExampleTransormer>();
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});

var jwtSettings = builder.Configuration.GetSection("Jwt");
var signingKey = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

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

builder.Services.AddSingleton<JwtTokenGenerator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "TourAgency API v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();