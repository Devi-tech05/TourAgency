namespace TourAgency.Services.Interfaces.Repositories
{
    public interface IUnitOfWork
    {
        ICityRepository CityRepository { get; }
        ICountryRepository CountryRepository { get; }
        IHotelRepository HotelRepository { get; }
        IHotelServiceRepository HotelServiceRepository { get; }
        ITourRepository TourRepository { get; }
        ITourDetailsRepository TourDetailsRepository { get; }
        ITouristRepository TouristRepository { get; }
        ITouristTourLogRepository TouristTourLogRepository { get; }
        IOrderRepository OrderRepository { get; }
        IEmployeeRepository EmployeeRepository { get; }
        IAdministratorRepository AdministratorRepository { get; }
        ITravelAgentRepository TravelAgentRepository { get; }
        IUserRepository UserRepository { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
