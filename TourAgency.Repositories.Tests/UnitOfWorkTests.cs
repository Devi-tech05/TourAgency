using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Entities.ComplexTypes;
using TourAgency.Repositories.Database;
using TourAgency.Repositories.Repositories;
using TourAgency.Repositories.Tests.Configuration;

namespace TourAgency.Repositories.Tests
{
    public class UnitOfWorkTests
    {
        private const string NamePrefix = "UowT-";

        private SqlConnection _connection = null!;

        [SetUp]
        public void SetUp()
        {
            _connection = new SqlConnection(ConfigureManager.ConnectionString);
            _connection.Open();
        }

        [TearDown]
        public void TearDown()
        {
            using (var cleanupCommand = _connection.CreateCommand())
            {
                cleanupCommand.CommandText = "DELETE FROM Countries WHERE Name LIKE @prefix";
                cleanupCommand.Parameters.AddWithValue("@prefix", $"{NamePrefix}%");
                cleanupCommand.ExecuteNonQuery();
            }

            _connection.Dispose();
        }

        private TourAgencyDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<TourAgencyDbContext>()
                .UseSqlServer(_connection)
                .Options;

            return new TourAgencyDbContext(options);
        }

        private static Country CreateCountry() => new()
        {
            Name = $"{NamePrefix}{Guid.NewGuid():N}"[..30],
            IsoName = "US",
            Flag = new byte[] { 1, 2, 3 },
            SystemColumns = new SystemColumns { CreateDate = DateTime.UtcNow, IsDeleted = false },
            Cities = new List<City>()
        };

        private sealed class TestDbContextFactory : IDbContextFactory<TourAgencyDbContext>
        {
            private readonly DbContextOptions<TourAgencyDbContext> _options;

            public TestDbContextFactory(DbContextOptions<TourAgencyDbContext> options)
                => _options = options;

            public TourAgencyDbContext CreateDbContext() => new(_options);
        }

        #region Repository properties

        [Test]
        public void AllRepositoryProperties_ReturnNonNullInstances()
        {
            using var uow = new UnitOfWork(CreateContext());

            Assert.Multiple(() =>
            {
                Assert.That(uow.CityRepository, Is.Not.Null);
                Assert.That(uow.CountryRepository, Is.Not.Null);
                Assert.That(uow.HotelRepository, Is.Not.Null);
                Assert.That(uow.HotelServiceRepository, Is.Not.Null);
                Assert.That(uow.TourRepository, Is.Not.Null);
                Assert.That(uow.TourDetailsRepository, Is.Not.Null);
                Assert.That(uow.TouristRepository, Is.Not.Null);
                Assert.That(uow.TouristTourLogRepository, Is.Not.Null);
                Assert.That(uow.OrderRepository, Is.Not.Null);
                Assert.That(uow.EmployeeRepository, Is.Not.Null);
                Assert.That(uow.AdministratorRepository, Is.Not.Null);
                Assert.That(uow.TravelAgentRepository, Is.Not.Null);
                Assert.That(uow.UserRepository, Is.Not.Null);
            });
        }

        [Test]
        public void AllRepositoryProperties_ReturnSameInstance_OnRepeatedAccess()
        {
            using var uow = new UnitOfWork(CreateContext());

            var cityRepository = uow.CityRepository;
            var countryRepository = uow.CountryRepository;
            var hotelRepository = uow.HotelRepository;
            var hotelServiceRepository = uow.HotelServiceRepository;
            var tourRepository = uow.TourRepository;
            var tourDetailsRepository = uow.TourDetailsRepository;
            var touristRepository = uow.TouristRepository;
            var touristTourLogRepository = uow.TouristTourLogRepository;
            var orderRepository = uow.OrderRepository;
            var employeeRepository = uow.EmployeeRepository;
            var administratorRepository = uow.AdministratorRepository;
            var travelAgentRepository = uow.TravelAgentRepository;
            var userRepository = uow.UserRepository;

            Assert.Multiple(() =>
            {
                Assert.That(uow.CityRepository, Is.SameAs(cityRepository));
                Assert.That(uow.CountryRepository, Is.SameAs(countryRepository));
                Assert.That(uow.HotelRepository, Is.SameAs(hotelRepository));
                Assert.That(uow.HotelServiceRepository, Is.SameAs(hotelServiceRepository));
                Assert.That(uow.TourRepository, Is.SameAs(tourRepository));
                Assert.That(uow.TourDetailsRepository, Is.SameAs(tourDetailsRepository));
                Assert.That(uow.TouristRepository, Is.SameAs(touristRepository));
                Assert.That(uow.TouristTourLogRepository, Is.SameAs(touristTourLogRepository));
                Assert.That(uow.OrderRepository, Is.SameAs(orderRepository));
                Assert.That(uow.EmployeeRepository, Is.SameAs(employeeRepository));
                Assert.That(uow.AdministratorRepository, Is.SameAs(administratorRepository));
                Assert.That(uow.TravelAgentRepository, Is.SameAs(travelAgentRepository));
                Assert.That(uow.UserRepository, Is.SameAs(userRepository));
            });
        }

        #endregion

        #region SaveChanges

        [Test]
        public void SaveChanges_PersistsChanges_ReturnsAffectedRows()
        {
            var context = CreateContext();
            using var uow = new UnitOfWork(context);
            var country = CreateCountry();
            context.Countries.Add(country);

            var affected = uow.SaveChanges();

            Assert.That(affected, Is.EqualTo(1));
            Assert.That(country.Id, Is.Not.EqualTo(0));
        }

        [Test]
        public async Task SaveChangesAsync_PersistsChanges_ReturnsAffectedRows()
        {
            var context = CreateContext();
            using var uow = new UnitOfWork(context);
            var country = CreateCountry();
            context.Countries.Add(country);

            var affected = await uow.SaveChangesAsync();

            Assert.That(affected, Is.EqualTo(1));
            Assert.That(country.Id, Is.Not.EqualTo(0));
        }

        #endregion

        #region BeginTransaction

        [Test]
        public void BeginTransaction_StartsTransaction_NoException()
        {
            using var uow = new UnitOfWork(CreateContext());

            Assert.That(() => uow.BeginTransaction(), Throws.Nothing);

            uow.RollbackTransaction();
        }

        [Test]
        public void BeginTransaction_WhenAlreadyInProgress_ThrowsInvalidOperationException()
        {
            using var uow = new UnitOfWork(CreateContext());
            uow.BeginTransaction();

            Assert.Throws<InvalidOperationException>(() => uow.BeginTransaction());

            uow.RollbackTransaction();
        }

        [Test]
        public void BeginTransactionAsync_StartsTransaction_NoException()
        {
            using var uow = new UnitOfWork(CreateContext());

            Assert.That(async () => await uow.BeginTransactionAsync(), Throws.Nothing);

            uow.RollbackTransaction();
        }

        [Test]
        public async Task BeginTransactionAsync_WhenAlreadyInProgress_ThrowsInvalidOperationException()
        {
            using var uow = new UnitOfWork(CreateContext());
            await uow.BeginTransactionAsync();

            Assert.ThrowsAsync<InvalidOperationException>(async () => await uow.BeginTransactionAsync());

            await uow.RollbackTransactionAsync();
        }

        #endregion

        #region CommitTransaction

        [Test]
        public void CommitTransaction_WhenNoTransaction_ThrowsInvalidOperationException()
        {
            using var uow = new UnitOfWork(CreateContext());

            Assert.Throws<InvalidOperationException>(() => uow.CommitTransaction());
        }

        [Test]
        public void CommitTransaction_CommitsChanges_Successfully()
        {
            var context = CreateContext();
            using var uow = new UnitOfWork(context);
            uow.BeginTransaction();
            var country = CreateCountry();
            context.Countries.Add(country);
            uow.SaveChanges();

            Assert.That(() => uow.CommitTransaction(), Throws.Nothing);

            using var verifyContext = CreateContext();
            var exists = verifyContext.Countries.AsNoTracking().Any(c => c.Id == country.Id);
            Assert.That(exists, Is.True);
        }

        [Test]
        public void CommitTransactionAsync_WhenNoTransaction_ThrowsInvalidOperationException()
        {
            using var uow = new UnitOfWork(CreateContext());

            Assert.ThrowsAsync<InvalidOperationException>(async () => await uow.CommitTransactionAsync());
        }

        [Test]
        public async Task CommitTransactionAsync_CommitsChanges_Successfully()
        {
            var context = CreateContext();
            using var uow = new UnitOfWork(context);
            await uow.BeginTransactionAsync();
            var country = CreateCountry();
            context.Countries.Add(country);
            await uow.SaveChangesAsync();

            await uow.CommitTransactionAsync();

            using var verifyContext = CreateContext();
            var exists = await verifyContext.Countries.AsNoTracking().AnyAsync(c => c.Id == country.Id);
            Assert.That(exists, Is.True);
        }

        [Test]
        public void CommitTransaction_AllowsNewTransaction_AfterPreviousCommit()
        {
            using var uow = new UnitOfWork(CreateContext());
            uow.BeginTransaction();
            uow.CommitTransaction();

            Assert.That(() => uow.BeginTransaction(), Throws.Nothing);
            uow.CommitTransaction();
        }

        #endregion

        #region RollbackTransaction

        [Test]
        public void RollbackTransaction_WhenNoTransaction_ThrowsInvalidOperationException()
        {
            using var uow = new UnitOfWork(CreateContext());

            Assert.Throws<InvalidOperationException>(() => uow.RollbackTransaction());
        }

        [Test]
        public void RollbackTransaction_DiscardsChanges_Successfully()
        {
            var context = CreateContext();
            using var uow = new UnitOfWork(context);
            uow.BeginTransaction();
            var country = CreateCountry();
            context.Countries.Add(country);
            uow.SaveChanges();
            var insertedId = country.Id;

            uow.RollbackTransaction();

            using var verifyContext = CreateContext();
            var exists = verifyContext.Countries.AsNoTracking().Any(c => c.Id == insertedId);
            Assert.That(exists, Is.False);
        }

        [Test]
        public void RollbackTransactionAsync_WhenNoTransaction_ThrowsInvalidOperationException()
        {
            using var uow = new UnitOfWork(CreateContext());

            Assert.ThrowsAsync<InvalidOperationException>(async () => await uow.RollbackTransactionAsync());
        }

        [Test]
        public async Task RollbackTransactionAsync_DiscardsChanges_Successfully()
        {
            var context = CreateContext();
            using var uow = new UnitOfWork(context);
            await uow.BeginTransactionAsync();
            var country = CreateCountry();
            context.Countries.Add(country);
            await uow.SaveChangesAsync();
            var insertedId = country.Id;

            await uow.RollbackTransactionAsync();

            using var verifyContext = CreateContext();
            var exists = await verifyContext.Countries.AsNoTracking().AnyAsync(c => c.Id == insertedId);
            Assert.That(exists, Is.False);
        }

        #endregion

        #region Dispose

        [Test]
        public void Dispose_CanBeCalledMultipleTimes_WithoutThrowing()
        {
            var uow = new UnitOfWork(CreateContext());

            Assert.That(() =>
            {
                uow.Dispose();
                uow.Dispose();
            }, Throws.Nothing);
        }

        [Test]
        public void DisposeAsync_CanBeCalledMultipleTimes_WithoutThrowing()
        {
            var uow = new UnitOfWork(CreateContext());

            Assert.That(async () =>
            {
                await uow.DisposeAsync();
                await uow.DisposeAsync();
            }, Throws.Nothing);
        }

        [Test]
        public void Dispose_DisposesActiveTransaction_WithoutThrowing()
        {
            var uow = new UnitOfWork(CreateContext());
            uow.BeginTransaction();

            Assert.That(() => uow.Dispose(), Throws.Nothing);
        }

        #endregion

        #region UnitOfWorkFactory

        [Test]
        public void UnitOfWorkFactory_Create_ReturnsWorkingUnitOfWork()
        {
            var options = new DbContextOptionsBuilder<TourAgencyDbContext>()
                .UseSqlServer(_connection)
                .Options;
            var factory = new UnitOfWorkFactory(new TestDbContextFactory(options));

            using var uow = (UnitOfWork)factory.Create();

            Assert.That(uow, Is.Not.Null);
            Assert.That(uow.CityRepository, Is.Not.Null);
        }

        #endregion
    }
}
