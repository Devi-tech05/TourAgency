using System.Linq.Expressions;
using Moq;
using TourAgency.Entities;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Services;

namespace TourAgency.Services.Tests
{
    public class BaseServiceTests
    {
        private Mock<ICityRepository> _repositoryMock = null!;
        private Mock<IUnitOfWork> _unitOfWorkMock = null!;
        private ICityService _service = null!;

        [SetUp]
        public void SetUp()
        {
            _repositoryMock = new Mock<ICityRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _unitOfWorkMock.Setup(u => u.CityRepository).Returns(_repositoryMock.Object);
            var servicesFactory = new ServicesFactory(_unitOfWorkMock.Object);
            _service = servicesFactory.CityService;
        }

        private static City CreateCity(int id = 1) => new()
        {
            Id = id,
            Name = $"City-{id}"
        };

        #region Constructor

        [Test]
        public void Constructor_DoesNotThrow_WhenRepositoryProvided()
        {
            Assert.That(() => new ServicesFactory(_unitOfWorkMock.Object).CityService, Throws.Nothing);
        }

        #endregion

        #region GetByIdAsync

        [Test]
        public async Task GetByIdAsync_SingleKey_ReturnsEntityFromRepository()
        {
            var city = CreateCity(5);
            _repositoryMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(city);

            var result = await _service.GetByIdAsync(5);

            Assert.That(result, Is.SameAs(city));
            _repositoryMock.Verify(r => r.GetByIdAsync(5), Times.Once);
        }

        [Test]
        public async Task GetByIdAsync_CompositeKeys_PassesAllKeysToRepository()
        {
            object[]? capturedKeys = null;
            _repositoryMock
                .Setup(r => r.GetByIdAsync(It.IsAny<object[]>()))
                .Callback<object[]>(keys => capturedKeys = keys)
                .ReturnsAsync((City?)null);

            await _service.GetByIdAsync(1, "part2", 3.0);

            Assert.That(capturedKeys, Is.EqualTo(new object[] { 1, "part2", 3.0 }));
        }

        [Test]
        public async Task GetByIdAsync_EntityNotFound_ReturnsNull()
        {
            _repositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<object[]>())).ReturnsAsync((City?)null);

            var result = await _service.GetByIdAsync(999);

            Assert.That(result, Is.Null);
        }

        [Test]
        public void GetByIdAsync_RepositoryThrows_PropagatesException()
        {
            _repositoryMock
                .Setup(r => r.GetByIdAsync(It.IsAny<object[]>()))
                .ThrowsAsync(new InvalidOperationException("boom"));

            Assert.ThrowsAsync<InvalidOperationException>(async () => await _service.GetByIdAsync(1));
        }

        #endregion

        #region GetAllAsync

        [Test]
        public async Task GetAllAsync_CallsRepositoryQuaryAsync_WithPredicate()
        {
            Expression<Func<City, bool>>? capturedPredicate = null;
            var cities = new List<City> { CreateCity(1), CreateCity(2) }.AsQueryable();
            _repositoryMock
                .Setup(r => r.QuaryAsync(It.IsAny<Expression<Func<City, bool>>>()))
                .Callback<Expression<Func<City, bool>>>(p => capturedPredicate = p)
                .ReturnsAsync(cities);

            Expression<Func<City, bool>> predicate = c => c.Id == 1;
            await _service.GetAllAsync(predicate);

            Assert.That(capturedPredicate, Is.SameAs(predicate));
        }

        [Test]
        public async Task GetAllAsync_ReturnsQueryableFromRepository()
        {
            var cities = new List<City> { CreateCity(1), CreateCity(2) }.AsQueryable();
            _repositoryMock
                .Setup(r => r.QuaryAsync(It.IsAny<Expression<Func<City, bool>>>()))
                .ReturnsAsync(cities);

            var result = await _service.GetAllAsync(c => true);

            Assert.That(result, Is.SameAs(cities));
        }

        [Test]
        public void GetAllAsync_RepositoryThrows_PropagatesException()
        {
            _repositoryMock
                .Setup(r => r.QuaryAsync(It.IsAny<Expression<Func<City, bool>>>()))
                .ThrowsAsync(new InvalidOperationException("boom"));

            Assert.ThrowsAsync<InvalidOperationException>(async () => await _service.GetAllAsync(c => true));
        }

        #endregion

        #region CreateAsync

        [Test]
        public async Task CreateAsync_CallsRepositoryAddAsync()
        {
            var city = CreateCity(1);
            _repositoryMock.Setup(r => r.AddAsync(city)).Returns(Task.CompletedTask);

            await _service.CreateAsync(city);

            _repositoryMock.Verify(r => r.AddAsync(city), Times.Once);
        }

        [Test]
        public void CreateAsync_RepositoryThrows_PropagatesException()
        {
            var city = CreateCity(1);
            _repositoryMock.Setup(r => r.AddAsync(city)).ThrowsAsync(new InvalidOperationException("boom"));

            Assert.ThrowsAsync<InvalidOperationException>(async () => await _service.CreateAsync(city));
        }

        #endregion

        #region UpdateAsync

        [Test]
        public async Task UpdateAsync_CallsRepositoryUpdateAsync()
        {
            var city = CreateCity(1);
            _repositoryMock.Setup(r => r.UpdateAsync(city)).Returns(Task.CompletedTask);

            await _service.UpdateAsync(city);

            _repositoryMock.Verify(r => r.UpdateAsync(city), Times.Once);
        }

        [Test]
        public void UpdateAsync_RepositoryThrows_PropagatesException()
        {
            var city = CreateCity(1);
            _repositoryMock.Setup(r => r.UpdateAsync(city)).ThrowsAsync(new InvalidOperationException("boom"));

            Assert.ThrowsAsync<InvalidOperationException>(async () => await _service.UpdateAsync(city));
        }

        #endregion

        #region DeleteAsync

        [Test]
        public async Task DeleteAsync_CallsRepositoryDeleteAsync()
        {
            var city = CreateCity(1);
            _repositoryMock.Setup(r => r.DeleteAsync(city)).Returns(Task.CompletedTask);

            await _service.DeleteAsync(city);

            _repositoryMock.Verify(r => r.DeleteAsync(city), Times.Once);
        }

        [Test]
        public void DeleteAsync_RepositoryThrows_PropagatesException()
        {
            var city = CreateCity(1);
            _repositoryMock.Setup(r => r.DeleteAsync(city)).ThrowsAsync(new InvalidOperationException("boom"));

            Assert.ThrowsAsync<InvalidOperationException>(async () => await _service.DeleteAsync(city));
        }

        #endregion
    }
}
