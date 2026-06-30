namespace TourAgency.Services.Interfaces.Repositories;

public interface IUnitOfWorkFactory
{
    IUnitOfWork Create();
}
