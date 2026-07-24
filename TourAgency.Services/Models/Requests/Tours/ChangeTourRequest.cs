using TourAgency.Entities;
using TourAgency.Entities.Entities;

namespace TourAgency.Services.Models.Requests.Tours;

public sealed record ChangeTourRequest : CreateTourRequest
{
    public int Id { get; init; }
}
