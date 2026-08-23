using Microsoft.JSInterop;

namespace TourAgency.Client.Services;

public class 
    AuthState
{
    private readonly IJSRuntime _jsRuntime;

    public int Id { get; private set; }
    public string? Token { get; private set; }
    public string? Username { get; private set; }

    public AuthState(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task InitializeAsync()
    {
        Token = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", "authToken");
        Username = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", "authUsername");

        var idText = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", "authId");

        Id = int.TryParse(idText, out var id) ? id : 0;
    }

    public async Task SetSession(int id, string token, string username)
    {
        Id = id;
        Token = token;
        Username = username;

        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "authId", id.ToString());
        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "authToken", token);
        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "authUsername", username);
    }

    public async Task Clear()
    {
        Id = 0;
        Token = null;
        Username = null;


        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "authId");
        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "authToken");
        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "authUsername");
    }

    public bool IsLoggedIn => !string.IsNullOrEmpty(Token);
}