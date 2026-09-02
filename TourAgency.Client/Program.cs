using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TourAgency.Client;
using TourAgency.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<AuthState>();
builder.Services.AddTransient<CredentialHandler>();

builder.Services.AddHttpClient<AuthApiClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5115/");
})
    .AddHttpMessageHandler<CredentialHandler>();

builder.Services.AddHttpClient<EmployeesApiClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5115/");
})
    .AddHttpMessageHandler<CredentialHandler>();

builder.Services.AddHttpClient<ToursApiClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5115/");
})
    .AddHttpMessageHandler<CredentialHandler>();

await builder.Build().RunAsync();
