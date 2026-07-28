namespace TourAgency.Client.Services;

public class AuthState
{
    public string? Token { get; private set; }
    public string? Username { get; private set; }

    public void SetSession(string token, string username)
    {
        Token = token;
        Username = username;
    }

    public void Clear()
    {
        Token = null;
        Username = null;
    }

    public bool IsLoggedIn => !string.IsNullOrEmpty(Token);
}