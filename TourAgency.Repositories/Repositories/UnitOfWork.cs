using Microsoft.EntityFrameworkCore.Storage;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

internal sealed class UnitOfWork : IUnitOfWork, IDisposable, IAsyncDisposable
{
    private readonly TourAgencyDbContext _context;
    private IDbContextTransaction? _transaction;
    private bool _disposed;

    #region Repositories
    private readonly Lazy<ICityRepository> _cityRepository;
    private readonly Lazy<ICountryRepository> _countryRepository;
    private readonly Lazy<IHotelRepository> _hotelRepository;
    private readonly Lazy<IHotelServiceRepository> _hotelServiceRepository;
    private readonly Lazy<ITourRepository> _tourRepository;
    private readonly Lazy<ITourDetailsRepository> _tourDetailsRepository;
    private readonly Lazy<ITouristRepository> _touristRepository;
    private readonly Lazy<ITouristTourLogRepository> _touristTourLogRepository;
    private readonly Lazy<IOrderRepository> _orderRepository;
    private readonly Lazy<IEmployeeRepository> _employeeRepository;
    private readonly Lazy<IAdministratorRepository> _administratorRepository;
    private readonly Lazy<ITravelAgentRepository> _travelAgentRepository;
    private readonly Lazy<IUserRepository> _userRepository;
    #endregion

    public UnitOfWork(TourAgencyDbContext context)
    {
        _context = context;

        _cityRepository = new Lazy<ICityRepository>(() => new CityRepository(_context));
        _countryRepository = new Lazy<ICountryRepository>(() => new CountryRepository(_context));
        _hotelRepository = new Lazy<IHotelRepository>(() => new HotelRepository(_context));
        _hotelServiceRepository = new Lazy<IHotelServiceRepository>(() => new HotelServiceRepository(_context));
        _tourRepository = new Lazy<ITourRepository>(() => new TourRepository(_context));
        _tourDetailsRepository = new Lazy<ITourDetailsRepository>(() => new TourDetailsRepository(_context));
        _touristRepository = new Lazy<ITouristRepository>(() => new TouristRepository(_context));
        _touristTourLogRepository = new Lazy<ITouristTourLogRepository>(() => new TouristTourLogRepository(_context));
        _orderRepository = new Lazy<IOrderRepository>(() => new OrderRepository(_context));
        _employeeRepository = new Lazy<IEmployeeRepository>(() => new EmployeeRepository(_context));
        _administratorRepository = new Lazy<IAdministratorRepository>(() => new AdministratorRepository(_context));
        _travelAgentRepository = new Lazy<ITravelAgentRepository>(() => new TravelAgentRepository(_context));
        _userRepository = new Lazy<IUserRepository>(() => new UserRepository(_context));
    }

    #region Properties
    public ICityRepository CityRepository => _cityRepository.Value;
    public ICountryRepository CountryRepository => _countryRepository.Value;
    public IHotelRepository HotelRepository => _hotelRepository.Value;
    public IHotelServiceRepository HotelServiceRepository => _hotelServiceRepository.Value;
    public ITourRepository TourRepository => _tourRepository.Value;
    public ITourDetailsRepository TourDetailsRepository => _tourDetailsRepository.Value;
    public ITouristRepository TouristRepository => _touristRepository.Value;
    public ITouristTourLogRepository TouristTourLogRepository => _touristTourLogRepository.Value;
    public IOrderRepository OrderRepository => _orderRepository.Value;
    public IEmployeeRepository EmployeeRepository => _employeeRepository.Value;
    public IAdministratorRepository AdministratorRepository => _administratorRepository.Value;
    public ITravelAgentRepository TravelAgentRepository => _travelAgentRepository.Value;
    public IUserRepository UserRepository => _userRepository.Value;
    #endregion

    public int SaveChanges()
        => _context.SaveChanges();

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);

    public void BeginTransaction()
    {
        if (_transaction is not null)
            throw new InvalidOperationException("A transaction is already in progress.");

        _transaction = _context.Database.BeginTransaction();
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is not null)
            throw new InvalidOperationException("A transaction is already in progress.");

        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public void CommitTransaction()
    {
        if (_transaction is null)
            throw new InvalidOperationException("No transaction is in progress.");

        try
        {
            _transaction.Commit();
        }
        finally
        {
            DisposeTransaction();
        }
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
            throw new InvalidOperationException("No transaction is in progress.");

        try
        {
            await _transaction.CommitAsync(cancellationToken);
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }

    public void RollbackTransaction()
    {
        if (_transaction is null)
            throw new InvalidOperationException("No transaction is in progress.");

        try
        {
            _transaction.Rollback();
        }
        finally
        {
            DisposeTransaction();
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
            throw new InvalidOperationException("No transaction is in progress.");

        try
        {
            await _transaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }

    private void DisposeTransaction()
    {
        if (_transaction is null)
        {
            return;
        }

        _transaction.Dispose();
        _transaction = null;
    }

    private async ValueTask DisposeTransactionAsync()
    {
        if (_transaction is null)
        {
            return;
        }

        await _transaction.DisposeAsync();
        _transaction = null;
    }

    private async ValueTask DisposeAsyncCore()
    {
        if (_disposed)
        {
            return;
        }

        await DisposeTransactionAsync();
    }
    
    private void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        if (disposing)
        {
            DisposeTransaction();
        }

        _disposed = true;
    }

    public async ValueTask DisposeAsync()
    {
        await DisposeAsyncCore();

        Dispose(false);
        GC.SuppressFinalize(this);
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    ~UnitOfWork()
    {
        Dispose(false);
    }
}