using TourAgency.Repositories.DI;
using TourAgency.Services.DI;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddTourAgencyRepositories(
    builder.Configuration.GetConnectionString("DefaultConnection")!);
builder.Services.AddTourAgencyServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();