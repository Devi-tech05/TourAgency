using Microsoft.EntityFrameworkCore;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

internal class UnitOfWorkFactory : IUnitOfWorkFactory
{
    private readonly IDbContextFactory<TourAgencyDbContext> _contextFactory;

    public UnitOfWorkFactory(IDbContextFactory<TourAgencyDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public IUnitOfWork Create()
        => new UnitOfWork(_contextFactory.CreateDbContext());
}
