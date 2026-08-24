using System.Net.Http.Json;

namespace TourAgency.Client.Services;

public class EmployeesApiClient
{
    private readonly HttpClient _http;

    public EmployeesApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task RegisterAdministratorAsync(CreateEmployeeRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/employees/administrators", request);
        response.EnsureSuccessStatusCode();
    }

    public async Task RegisterTravelAgentAsync(CreateEmployeeRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/employees/travel-agents", request);
        response.EnsureSuccessStatusCode();
    }
}

public record CreateEmployeeRequest(
    string Username,
    string Password,
    string FirstName,
    string LastName,
    char Gender,
    string Specialty,
    string? Department,
    string Email,
    string? Phone,
    string? Address);
