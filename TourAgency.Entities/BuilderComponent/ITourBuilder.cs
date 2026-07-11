using TourAgency.Entities.ComplexTypes;
using TourAgency.Entities.Entities;

namespace TourAgency.Entities.Builders;

public interface ITourBuilder
{
    ITourBuilder SetCode(string code);
    ITourBuilder SetTitle(string title);
    ITourBuilder SetDescription(string description);
    ITourBuilder SetDates(DateTime startDate, DateTime endDate);
    ITourBuilder SetPrice(decimal price);
    ITourBuilder AddDetail(int days, int sequence, City city, Hotel? hotel);
    ITourBuilder SetSystemColumns(SystemColumns systemColumns);
    Tour Build();
}
