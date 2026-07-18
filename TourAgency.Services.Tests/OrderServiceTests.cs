using Moq;
using TourAgency.Entities.Entities;
using TourAgency.Entities.Entities.Employee;
using TourAgency.Entities.Enums;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Models.Requests.Orders;
using TourAgency.Services.RootServices;

namespace TourAgency.Services.Tests
{
    public class OrderServiceTests : BaseServiceTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock = null!;
        private Mock<IOrderRepository> _orderRepositoryMock = null!;
        private Mock<ITouristRepository> _touristRepositoryMock = null!;
        private Mock<ITravelAgentRepository> _travelAgentRepositoryMock = null!;
        private Mock<ITourRepository> _tourRepositoryMock = null!;

        private IOrderService _sut = null!;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _orderRepositoryMock = new Mock<IOrderRepository>();
            _touristRepositoryMock = new Mock<ITouristRepository>();
            _travelAgentRepositoryMock = new Mock<ITravelAgentRepository>();
            _tourRepositoryMock = new Mock<ITourRepository>();

            _unitOfWorkMock.Setup(u => u.OrderRepository).Returns(_orderRepositoryMock.Object);
            _unitOfWorkMock.Setup(u => u.TouristRepository).Returns(_touristRepositoryMock.Object);
            _unitOfWorkMock.Setup(u => u.TravelAgentRepository).Returns(_travelAgentRepositoryMock.Object);
            _unitOfWorkMock.Setup(u => u.TourRepository).Returns(_tourRepositoryMock.Object);
            _unitOfWorkMock.Setup(u => u.SaveChanges()).Returns(1);

            _sut = new ServicesFactory(_unitOfWorkMock.Object).OrderService;
        }

        private void SetupRepositories(
            Tourist? tourist = null,
            TravelAgent? travelAgent = null,
            Tour? tour = null)
        {
            _touristRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns(tourist ?? new Tourist());
            _travelAgentRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns(travelAgent ?? new TravelAgent());
            _tourRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns(tour ?? new Tour());
        }

        private static OrderRequest ValidRequest() => new()
        {
            TouristId = 1,
            EmployeeId = 2,
            TourId = 3,
            StartDate = new DateTime(2026, 08, 01, 0, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(2026, 08, 10, 0, 0, 0, DateTimeKind.Utc),
            TotalPrice = 1500m
        };

        [Test]
        public void OrderTour_ValidRequest_ReturnsCreatedOrder()
        {
            SetupRepositories();

            var result = _sut.OrderTour(ValidRequest());

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void OrderTour_ValidRequest_SetsStatusToPending()
        {
            SetupRepositories();

            var result = _sut.OrderTour(ValidRequest());

            Assert.That(result.Status, Is.EqualTo(OrderStatus.Pending));
        }

        [Test]
        public void OrderTour_ValidRequest_MapsTotalPriceFromRequest()
        {
            SetupRepositories();
            var request = ValidRequest() with { TotalPrice = 2750.50m };

            var result = _sut.OrderTour(request);

            Assert.That(result.TotalPrice, Is.EqualTo(2750.50m));
        }

        [Test]
        public void OrderTour_ValidRequest_AssignsResolvedTourist()
        {
            var tourist = new Tourist { Id = 42 };
            SetupRepositories(tourist: tourist);

            var result = _sut.OrderTour(ValidRequest());

            Assert.That(result.Tourist, Is.SameAs(tourist));
        }

        [Test]
        public void OrderTour_ValidRequest_AssignsResolvedTravelAgent()
        {
            var agent = new TravelAgent { Id = 7 };
            SetupRepositories(travelAgent: agent);

            var result = _sut.OrderTour(ValidRequest());

            Assert.That(result.TravelAgent, Is.SameAs(agent));
        }

        [Test]
        public void OrderTour_ValidRequest_AssignsResolvedTourAndTourId()
        {
            var tour = new Tour { Id = 555 };
            SetupRepositories(tour: tour);

            var result = _sut.OrderTour(ValidRequest());

            Assert.Multiple(() =>
            {
                Assert.That(result.Tour, Is.SameAs(tour));
                Assert.That(result.TourId, Is.EqualTo(555));
            });
        }

        [Test]
        public void OrderTour_ValidRequest_SetsOrderDateToCurrentUtc()
        {
            SetupRepositories();
            var before = DateTime.UtcNow;

            var result = _sut.OrderTour(ValidRequest());

            var after = DateTime.UtcNow;
            Assert.That(result.OrderDate, Is.InRange(before, after));
        }

        [Test]
        public void OrderTour_ValidRequest_AddsOrderToRepositoryOnce()
        {
            SetupRepositories();

            _sut.OrderTour(ValidRequest());

            _orderRepositoryMock.Verify(r => r.Add(It.IsAny<Order>()), Times.Once);
        }

        [Test]
        public void OrderTour_ValidRequest_PersistsChanges()
        {
            SetupRepositories();

            _sut.OrderTour(ValidRequest());

            _unitOfWorkMock.Verify(u => u.SaveChanges(), Times.Once);
        }

        [Test]
        public void OrderTour_ValidRequest_ReturnsSameInstanceThatWasAdded()
        {
            SetupRepositories();
            Order? added = null;
            _orderRepositoryMock
                .Setup(r => r.Add(It.IsAny<Order>()))
                .Callback<Order>(o => added = o);

            var result = _sut.OrderTour(ValidRequest());

            Assert.That(result, Is.SameAs(added));
        }

        [Test]
        public void OrderTour_ValidRequest_AddsBeforeSaving()
        {
            SetupRepositories();
            var sequence = new List<string>();
            _orderRepositoryMock
                .Setup(r => r.Add(It.IsAny<Order>()))
                .Callback(() => sequence.Add("add"));
            _unitOfWorkMock
                .Setup(u => u.SaveChanges())
                .Callback(() => sequence.Add("save"))
                .Returns(1);

            _sut.OrderTour(ValidRequest());

            Assert.That(sequence, Is.EqualTo(new[] { "add", "save" }));
        }

        [Test]
        public void OrderTour_ValidRequest_LooksUpTouristByRequestedId()
        {
            SetupRepositories();
            var request = ValidRequest() with { TouristId = 99 };

            _sut.OrderTour(request);

            _touristRepositoryMock.Verify(
                r => r.GetById(It.Is<object[]>(a => (int)a[0] == 99)), Times.Once);
        }

        [Test]
        public void OrderTour_ValidRequest_LooksUpTravelAgentByEmployeeId()
        {
            SetupRepositories();
            var request = ValidRequest() with { EmployeeId = 77 };

            _sut.OrderTour(request);

            _travelAgentRepositoryMock.Verify(
                r => r.GetById(It.Is<object[]>(a => (int)a[0] == 77)), Times.Once);
        }

        [Test]
        public void OrderTour_ValidRequest_LooksUpTourByRequestedTourId()
        {
            SetupRepositories();
            var request = ValidRequest() with { TourId = 33 };

            _sut.OrderTour(request);

            _tourRepositoryMock.Verify(
                r => r.GetById(It.Is<object[]>(a => (int)a[0] == 33)), Times.Once);
        }

        [Test]
        public void OrderTour_TouristNotFound_ThrowsInvalidOperationException()
        {
            _touristRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns((Tourist?)null);

            Assert.Throws<InvalidOperationException>(() => _sut.OrderTour(ValidRequest()));
        }

        [Test]
        public void OrderTour_TouristNotFound_MessageContainsTouristId()
        {
            _touristRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns((Tourist?)null);
            var request = ValidRequest() with { TouristId = 123 };

            var ex = Assert.Throws<InvalidOperationException>(() => _sut.OrderTour(request));
            Assert.That(ex!.Message, Does.Contain("123"));
        }

        [Test]
        public void OrderTour_TouristNotFound_DoesNotAddOrSave()
        {
            _touristRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns((Tourist?)null);

            Assert.Throws<InvalidOperationException>(() => _sut.OrderTour(ValidRequest()));
            _orderRepositoryMock.Verify(r => r.Add(It.IsAny<Order>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChanges(), Times.Never);
        }

        [Test]
        public void OrderTour_TouristNotFound_DoesNotLookUpAgentOrTour()
        {
            _touristRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns((Tourist?)null);

            Assert.Throws<InvalidOperationException>(() => _sut.OrderTour(ValidRequest()));
            _travelAgentRepositoryMock.Verify(r => r.GetById(It.IsAny<object[]>()), Times.Never);
            _tourRepositoryMock.Verify(r => r.GetById(It.IsAny<object[]>()), Times.Never);
        }

        [Test]
        public void OrderTour_TravelAgentNotFound_ThrowsAndDoesNotSave()
        {
            _touristRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns(new Tourist());
            _travelAgentRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns((TravelAgent?)null);

            Assert.Throws<InvalidOperationException>(() => _sut.OrderTour(ValidRequest()));
            _orderRepositoryMock.Verify(r => r.Add(It.IsAny<Order>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChanges(), Times.Never);
        }

        [Test]
        public void OrderTour_TourNotFound_ThrowsAndDoesNotSave()
        {
            _touristRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns(new Tourist());
            _travelAgentRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns(new TravelAgent());
            _tourRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns((Tour?)null);

            Assert.Throws<InvalidOperationException>(() => _sut.OrderTour(ValidRequest()));
            _orderRepositoryMock.Verify(r => r.Add(It.IsAny<Order>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChanges(), Times.Never);
        }

        [Test]
        public void CancelOrder_PendingOrder_SetsStatusToCancelled()
        {
            var order = new Order { Id = 5, Status = OrderStatus.Pending };
            _orderRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns(order);

            _sut.CancelOrder(new DeleteOrderRequest { Id = 5 });

            Assert.That(order.Status, Is.EqualTo(OrderStatus.Cancelled));
        }

        [Test]
        public void CancelOrder_ConfirmedOrder_SetsStatusToCancelled()
        {
            var order = new Order { Id = 6, Status = OrderStatus.Confirmed };
            _orderRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns(order);

            _sut.CancelOrder(new DeleteOrderRequest { Id = 6 });

            Assert.That(order.Status, Is.EqualTo(OrderStatus.Cancelled));
        }

        [Test]
        public void CancelOrder_PendingOrder_UpdatesRepositoryAndPersists()
        {
            var order = new Order { Id = 5, Status = OrderStatus.Pending };
            _orderRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns(order);

            _sut.CancelOrder(new DeleteOrderRequest { Id = 5 });

            Assert.Multiple(() =>
            {
                _orderRepositoryMock.Verify(r => r.Update(order), Times.Once);
                _unitOfWorkMock.Verify(u => u.SaveChanges(), Times.Once);
            });
        }

        [Test]
        public void CancelOrder_OrderNotFound_ThrowsAndDoesNotUpdateOrSave()
        {
            _orderRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns((Order?)null);

            Assert.Throws<InvalidOperationException>(
                () => _sut.CancelOrder(new DeleteOrderRequest { Id = 404 }));
            _orderRepositoryMock.Verify(r => r.Update(It.IsAny<Order>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChanges(), Times.Never);
        }

        [Test] // Cancelled/Completed are terminal: guarded, unchanged, not persisted
        public void CancelOrder_TerminalStatus_ThrowsAndLeavesOrderUnchanged(
            [Values(OrderStatus.Cancelled, OrderStatus.Completed)] OrderStatus status)
        {
            var order = new Order { Id = 8, Status = status };
            _orderRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns(order);
            
            Assert.Throws<InvalidOperationException>(
                () => _sut.CancelOrder(new DeleteOrderRequest { Id = 8 }));
            Assert.That(order.Status, Is.EqualTo(status));
            _orderRepositoryMock.Verify(r => r.Update(It.IsAny<Order>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChanges(), Times.Never);
        }
    }
}