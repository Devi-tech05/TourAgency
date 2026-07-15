using Moq;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Services.Tests
{
    public class OrderServiceTests : BaseServiceTests
    {
        public Mock<IOrderRepository> _orderRepositoryMock = null!;
    }
}
