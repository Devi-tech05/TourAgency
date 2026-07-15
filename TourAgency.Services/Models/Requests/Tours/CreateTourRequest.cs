using TourAgency.Entities;
using TourAgency.Entities.Entities;

namespace TourAgency.Services.Models.Requests.Tours;

public record CreateTourRequest
{
    public string Code { get; init; } = null!;
    public string Title { get; init; } = null!;
    public string Description { get; init; } = null!;
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    public decimal Price { get; init; }

    public List<CreateTourDetailRequest> Details { get; init; } = [];
}

public record CreateTourDetailRequest
{
    public int Days { get; init; }
    public int Sequence { get; init; }
    public City City { get; init; } = null!;
    public Hotel? Hotel { get; init; }
}
