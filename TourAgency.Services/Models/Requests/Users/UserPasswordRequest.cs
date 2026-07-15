namespace TourAgency.Services.Models.Requests.Users
{
    public record UserPasswordRequest
    {
        public required byte[] PasswordHash { get; init; } // Todo: ეს აქ როგორ მოხდება?
    }
}
