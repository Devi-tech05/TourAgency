using Microsoft.AspNetCore.Authentication.Cookies;
using TourAgency.Repositories.DI;
using TourAgency.Services.DI;

var builder = WebApplication.CreateBuilder(args);

// Register MVC controllers so attribute-routed API endpoints work
builder.Services.AddControllers();
// Register OpenAPI document generation (powers the Swagger UI)
builder.Services.AddOpenApi();

// Register the DbContext and repositories (data access layer)
builder.Services.AddTourAgencyRepositories(builder.Configuration.GetConnectionString("DefaultConnection")!);
// Register the business/service layer
builder.Services.AddTourAgencyServices();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "TourAgency.Auth";
        options.Cookie.HttpOnly = true;          // JS can never read it -> immune to XSS token theft
        options.Cookie.SameSite = SameSiteMode.None;   // required: client & api are different origins
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // SameSite=None requires Secure
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;

        // This is a JSON API - don't let the cookie middleware 302-redirect
        // to a nonexistent "/Account/Login" page on 401/403, just return the status code.
        options.Events.OnRedirectToLogin = ctx =>
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = ctx =>
        {
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

// Define a CORS policy allowing the Blazor client origins to call this API
builder.Services.AddCors(options =>
{
    options.AddPolicy("Client", policy => policy
        .WithOrigins("http://localhost:5179", "https://localhost:7227")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());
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