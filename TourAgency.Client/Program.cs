using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TourAgency.Client;
using TourAgency.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services
    .AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) })
    .AddScoped<AuthState>()
    .AddScoped<CookieAuthStateProvider>()
    .AddScoped<AuthenticationStateProvider>(provider => provider.GetRequiredService<CookieAuthStateProvider>())
    .AddTransient<CredentialHandler>()
    .AddAuthorizationCore();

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

builder.Services.AddHttpClient<UserApiClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5115/");
})
    .AddHttpMessageHandler<CredentialHandler>();

builder.Services.AddHttpClient<OrdersApiClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5115/");
})
    .AddHttpMessageHandler<CredentialHandler>();

builder.Services.AddHttpClient<CustomersApiClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5115/");
})
    .AddHttpMessageHandler<CredentialHandler>();

builder.Services.AddHttpClient<AgentsApiClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5115/");
})
    .AddHttpMessageHandler<CredentialHandler>();

await builder.Build().RunAsync();
