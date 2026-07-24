using Moq;
using System.Linq.Expressions;
using TourAgency.Entities;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services;

namespace TourAgency.Services.Tests
{
    public class BaseServiceTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock = null!;

        [SetUp]
        public void SetUp()
        {
        }
    }
}
