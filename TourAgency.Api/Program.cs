using TourAgency.Api.OpenApi;
using TourAgency.Repositories.DI;
using TourAgency.Services.DI;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddTourAgencyRepositories(
    builder.Configuration.GetConnectionString("DefaultConnection")!);
builder.Services.AddTourAgencyServices();

builder.Services.AddOpenApi(options =>
{
    options.AddSchemaTransformer<UserRegisterRequestExampleTransformer>();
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

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();