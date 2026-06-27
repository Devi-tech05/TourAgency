using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

public sealed class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(TourAgencyDbContext context) : base(context) { }
}
