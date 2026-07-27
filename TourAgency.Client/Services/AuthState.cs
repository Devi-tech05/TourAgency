namespace TourAgency.Client.Services;

public class AuthState
{
    public string? Token { get; private set; }

    public void SetToken(string token) => Token = token;
    public void Clear() => Token = null;

    public bool IsLoggedIn => !string.IsNullOrEmpty(Token);
}