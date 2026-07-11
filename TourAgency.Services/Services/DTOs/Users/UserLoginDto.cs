namespace TourAgency.Services.Services.DTOs.Users
{
    public class UserLoginDto : UserPasswordDto
    {
        public required string Username { get; set; }
    }
}
