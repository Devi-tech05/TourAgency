using TourAgency.Entities.Entities;

using TourAgency.Entities.ComplexTypes;

namespace TourAgency.Entities.Builders;

public sealed class TourBuilder : ITourBuilder
{
    private readonly Tour _tour;

    public TourBuilder()
    {
        _tour = new Tour
        {
            TourDetails = new List<TourDetails>(),
            Orders = new List<Order>()
        };
    }

    public TourBuilder(Tour? tour)
    {
        _tour = tour == null ? new Tour() : tour;
    }

    public ITourBuilder SetCode(string code)
    {
        _tour.Code = code;
        return this;
    }

    public ITourBuilder SetTitle(string title)
    {
        _tour.Title = title;
        return this;
    }

    public ITourBuilder SetDescription(string description)
    {
        _tour.Description = description;
        return this;
    }

    public ITourBuilder SetDates(DateTime startDate, DateTime endDate)
    {
        _tour.StartDate = startDate;
        _tour.EndDate = endDate;
        return this;
    }

    public ITourBuilder SetPrice(decimal price)
    {
        _tour.Price = price;
        return this;
    }

    public ITourBuilder AddDetail(int days, int sequence, City city, Hotel? hotel)
    {
        if (city == null)
            throw new InvalidOperationException("City is required for each tour detail.");

        _tour.TourDetails.Add(new TourDetails
        {
            Days = days,
            Sequence = sequence,
            City = city,
            Hotel = hotel,
            Tour = _tour
        });
        return this;
    }

    public Tour Build()
    {
        if (string.IsNullOrWhiteSpace(_tour.Code))
            throw new InvalidOperationException("Tour code is required.");
        if (string.IsNullOrWhiteSpace(_tour.Title))
            throw new InvalidOperationException("Tour title is required.");
        if (_tour.EndDate < _tour.StartDate)
            throw new InvalidOperationException("End date must be after start date.");
        if (_tour.TourDetails.Count == 0)
            throw new InvalidOperationException("Tour must have at least one detail (city/day).");

        return _tour;
    }
}
