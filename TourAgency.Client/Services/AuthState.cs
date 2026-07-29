namespace TourAgency.Client.Services;

public class AuthState
{
    public int Id { get; private set; }
    public string? Token { get; private set; }
    public string? Username { get; private set; }

    public void SetSession(int id, string token, string username)
    {
        Id = id;
        Token = token;
        Username = username;
    }

    public void Clear()
    {
        Id = 0;
        Token = null;
        Username = null;
    }

    public bool IsLoggedIn => !string.IsNullOrEmpty(Token);
}