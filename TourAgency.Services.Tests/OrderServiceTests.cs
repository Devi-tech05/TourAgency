using Moq;
using TourAgency.Entities.Entities;
using TourAgency.Entities.Entities.Employee;
using TourAgency.Entities.Enums;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Models.Requests.Orders;

namespace TourAgency.Services.Tests
{
    public class OrderServiceTests : BaseServiceTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock = null!;
        private Mock<IOrderRepository> _orderRepositoryMock = null!;
        private Mock<ITouristRepository> _touristRepositoryMock = null!;
        private Mock<ITravelAgentRepository> _travelAgentRepositoryMock = null!;
        private Mock<ITourRepository> _tourRepositoryMock = null!;

        private OrderService _sut = null!;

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

            _sut = new OrderService(_unitOfWorkMock.Object);
        }

        private void SetupHappyPath(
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
            StartDate = new DateTime(2026, 08, 01),
            EndDate = new DateTime(2026, 08, 10),
            TotalPrice = 1500m
        };

        [Test]
        public void OrderTour_ValidRequest_ReturnsCreatedOrder()
        {
            SetupHappyPath();

            var result = _sut.OrderTour(ValidRequest());

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void OrderTour_ValidRequest_SetsStatusToPending()
        {
            SetupHappyPath();

            var result = _sut.OrderTour(ValidRequest());

            Assert.That(result.Status, Is.EqualTo(OrderStatus.Pending));
        }

        [Test]
        public void OrderTour_ValidRequest_MapsTotalPriceFromRequest()
        {
            SetupHappyPath();
            var request = ValidRequest() with { TotalPrice = 2750.50m };

            var result = _sut.OrderTour(request);

            Assert.That(result.TotalPrice, Is.EqualTo(2750.50m));
        }

        [Test]
        public void OrderTour_ValidRequest_AssignsResolvedTourist()
        {
            var tourist = new Tourist { Id = 42 };
            SetupHappyPath(tourist: tourist);

            var result = _sut.OrderTour(ValidRequest());

            Assert.That(result.Tourist, Is.SameAs(tourist));
        }

        [Test]
        public void OrderTour_ValidRequest_AssignsResolvedTravelAgent()
        {
            var agent = new TravelAgent { Id = 7 };
            SetupHappyPath(travelAgent: agent);

            var result = _sut.OrderTour(ValidRequest());

            Assert.That(result.TravelAgent, Is.SameAs(agent));
        }

        [Test]
        public void OrderTour_ValidRequest_AssignsResolvedTourAndTourId()
        {
            var tour = new Tour { Id = 555 };
            SetupHappyPath(tour: tour);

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
            SetupHappyPath();
            var before = DateTime.UtcNow;

            var result = _sut.OrderTour(ValidRequest());

            var after = DateTime.UtcNow;
            Assert.That(result.OrderDate, Is.InRange(before, after));
        }

        [Test]
        public void OrderTour_ValidRequest_AddsOrderToRepositoryOnce()
        {
            SetupHappyPath();

            _sut.OrderTour(ValidRequest());

            _orderRepositoryMock.Verify(r => r.Add(It.IsAny<Order>()), Times.Once);
        }

        [Test]
        public void OrderTour_ValidRequest_PersistsChanges()
        {
            SetupHappyPath();

            _sut.OrderTour(ValidRequest());

            _unitOfWorkMock.Verify(u => u.SaveChanges(), Times.Once);
        }

        [Test]
        public void OrderTour_ValidRequest_LooksUpTouristByRequestedId()
        {
            SetupHappyPath();
            var request = ValidRequest() with { TouristId = 99 };

            _sut.OrderTour(request);

            _touristRepositoryMock.Verify(
                r => r.GetById(It.Is<object[]>(a => (int)a[0] == 99)), Times.Once);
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
        public void OrderTour_TouristNotFound_DoesNotAddOrderOrSave()
        {
            _touristRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns((Tourist?)null);

            Assert.Throws<InvalidOperationException>(() => _sut.OrderTour(ValidRequest()));
            _orderRepositoryMock.Verify(r => r.Add(It.IsAny<Order>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChanges(), Times.Never);
        }

        [Test]
        public void OrderTour_TravelAgentNotFound_ThrowsInvalidOperationException()
        {
            _touristRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns(new Tourist());
            _travelAgentRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns((TravelAgent?)null);

            Assert.Throws<InvalidOperationException>(() => _sut.OrderTour(ValidRequest()));
        }

        [Test]
        public void OrderTour_TourNotFound_ThrowsInvalidOperationException()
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
        }

        // ---------------- CancelOrder ----------------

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
        public void CancelOrder_PendingOrder_UpdatesRepositoryOnce()
        {
            var order = new Order { Id = 5, Status = OrderStatus.Pending };
            _orderRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns(order);

            _sut.CancelOrder(new DeleteOrderRequest { Id = 5 });

            _orderRepositoryMock.Verify(r => r.Update(order), Times.Once);
        }

        [Test]
        public void CancelOrder_PendingOrder_PersistsChanges()
        {
            var order = new Order { Id = 5, Status = OrderStatus.Pending };
            _orderRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns(order);

            _sut.CancelOrder(new DeleteOrderRequest { Id = 5 });

            _unitOfWorkMock.Verify(u => u.SaveChanges(), Times.Once);
        }

        [Test]
        public void CancelOrder_OrderNotFound_ThrowsInvalidOperationException()
        {
            _orderRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns((Order?)null);

            Assert.Throws<InvalidOperationException>(
                () => _sut.CancelOrder(new DeleteOrderRequest { Id = 404 }));
        }

        [Test]
        public void CancelOrder_OrderNotFound_DoesNotUpdateOrSave()
        {
            _orderRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns((Order?)null);

            Assert.Throws<InvalidOperationException>(
                () => _sut.CancelOrder(new DeleteOrderRequest { Id = 404 }));
            _orderRepositoryMock.Verify(r => r.Update(It.IsAny<Order>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChanges(), Times.Never);
        }

        [Test]
        public void CancelOrder_AlreadyCancelled_ThrowsInvalidOperationException()
        {
            var order = new Order { Id = 7, Status = OrderStatus.Cancelled };
            _orderRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns(order);

            Assert.Throws<InvalidOperationException>(
                () => _sut.CancelOrder(new DeleteOrderRequest { Id = 7 }));
            _unitOfWorkMock.Verify(u => u.SaveChanges(), Times.Never);
        }

        [Test]
        public void CancelOrder_CompletedOrder_ThrowsInvalidOperationException()
        {
            var order = new Order { Id = 8, Status = OrderStatus.Completed };
            _orderRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns(order);

            Assert.Throws<InvalidOperationException>(
                () => _sut.CancelOrder(new DeleteOrderRequest { Id = 8 }));
            _orderRepositoryMock.Verify(r => r.Update(It.IsAny<Order>()), Times.Never);
        }
    }
}
