namespace TourAgency.Services.Models.Users
{
    public class UserLoginRequest : UserPasswordRequest
    {
        public required string Username { get; set; }
    }
}
