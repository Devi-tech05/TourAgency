using TourAgency.Entities;
using TourAgency.Entities.Entities;

namespace TourAgency.Services.Services.DTOs;

public sealed class CreateTourRequest
{
    public string Code { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Price { get; set; }

    public List<CreateTourDetailRequest> Details { get; set; } = [];
}

public sealed class CreateTourDetailRequest
{
    public int Days { get; set; }
    public int Sequence { get; set; }
    public City City { get; set; } = null!;
    public Hotel? Hotel { get; set; }
}