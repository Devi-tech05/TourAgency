namespace TourAgency.Services.Models.Users
{
    public class UserLoginDto : UserPasswordDto
    {
        public required string Username { get; set; }
    }
}
