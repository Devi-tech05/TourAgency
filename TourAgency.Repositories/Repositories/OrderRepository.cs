using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

internal sealed class OrderRepository : BaseRepository<Order>, IOrderRepository
{
    public OrderRepository(TourAgencyDbContext context) : base(context) { }
}
