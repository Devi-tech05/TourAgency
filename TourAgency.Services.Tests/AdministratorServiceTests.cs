using Moq;
using TourAgency.Entities.Entities.Employee;
using TourAgency.Entities.Enums;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Models.Requests.Employees;
using TourAgency.Services.RootServices;

namespace TourAgency.Services.Tests
{
    public class AdministratorServiceTests : BaseServiceTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock = null!;
        private Mock<IAdministratorRepository> _administratorRepositoryMock = null!;
        private Mock<ITravelAgentRepository> _travelAgentRepositoryMock = null!;

        private IAdministratorService _sut = null!;

        [SetUp]
        public void Setup()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _administratorRepositoryMock = new Mock<IAdministratorRepository>();
            _travelAgentRepositoryMock = new Mock<ITravelAgentRepository>();

            _unitOfWorkMock.Setup(u => u.AdministratorRepository).Returns(_administratorRepositoryMock.Object);
            _unitOfWorkMock.Setup(u => u.TravelAgentRepository).Returns(_travelAgentRepositoryMock.Object);
            _unitOfWorkMock.Setup(u => u.SaveChanges()).Returns(1);

            _sut = new ServicesFactory(_unitOfWorkMock.Object).AdministratorService;
        }

        private static CreateTravelAgentRequest ValidRequest() => new()
        {
            Username = "anna.keller",
            Password = "Password123!",
            FirstName = "Anna",
            LastName = "Keller",
            Gender = 'F',
            Specialty = "General",
            Email = "anna.keller@agency.com"
        };

        [Test]
        public void AddAgent_ValidRequest_ReturnsCreatedAgent()
        {
            var result = _sut.AddAgent(ValidRequest());

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void AddAgent_ValidRequest_MapsFirstAndLastName()
        {
            var request = ValidRequest() with { FirstName = "John", LastName = "Doe" };

            var result = _sut.AddAgent(request);

            Assert.Multiple(() =>
            {
                Assert.That(result.FirstName, Is.EqualTo("John"));
                Assert.That(result.LastName, Is.EqualTo("Doe"));
            });
        }

        [Test]
        public void AddAgent_ValidRequest_MapsEmailIntoContactInfo()
        {
            var request = ValidRequest() with { Email = "mapped@agency.com" };

            var result = _sut.AddAgent(request);

            Assert.That(result.Contact.Email, Is.EqualTo("mapped@agency.com"));
        }

        [Test]
        public void AddAgent_ValidRequest_SetsRoleToTravelAgent()
        {
            var result = _sut.AddAgent(ValidRequest());

            Assert.That(result.Role, Is.EqualTo(Role.TravelAgent));
        }

        [Test]
        public void AddAgent_ValidRequest_AddsAgentOnceAndPersists()
        {
            var result = _sut.AddAgent(ValidRequest());

            Assert.Multiple(() =>
            {
                _travelAgentRepositoryMock.Verify(r => r.Add(result), Times.Once);
                _unitOfWorkMock.Verify(u => u.SaveChanges(), Times.Once);
            });
        }

        [Test]
        public void DeleteAgent_ValidId_DeletesAgentAndPersists()
        {
            var agent = new TravelAgent { Id = 5 };
            _travelAgentRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns(agent);

            _sut.DeleteAgent(5);

            Assert.Multiple(() =>
            {
                _travelAgentRepositoryMock.Verify(r => r.Delete(agent), Times.Once);
                _unitOfWorkMock.Verify(u => u.SaveChanges(), Times.Once);
            });
        }

        [Test]
        public void DeleteAgent_NonPositiveId_ThrowsArgumentException([Values(0, -1)] int id)
        {
            Assert.Throws<ArgumentException>(() => _sut.DeleteAgent(id));
        }

        [Test]
        public void DeleteAgent_NonPositiveId_DoesNotQueryOrSave()
        {
            Assert.Throws<ArgumentException>(() => _sut.DeleteAgent(0));

            _travelAgentRepositoryMock.Verify(r => r.GetById(It.IsAny<object[]>()), Times.Never);
            _travelAgentRepositoryMock.Verify(r => r.Delete(It.IsAny<TravelAgent>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChanges(), Times.Never);
        }

        [Test]
        public void DeleteAgent_AgentNotFound_ThrowsInvalidOperationException()
        {
            _travelAgentRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns((TravelAgent?)null);

            var ex = Assert.Throws<InvalidOperationException>(() => _sut.DeleteAgent(404));
            Assert.That(ex!.Message, Does.Contain("404"));
        }

        [Test]
        public void DeleteAgent_AgentNotFound_DoesNotDeleteOrSave()
        {
            _travelAgentRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns((TravelAgent?)null);

            Assert.Throws<InvalidOperationException>(() => _sut.DeleteAgent(404));

            _travelAgentRepositoryMock.Verify(r => r.Delete(It.IsAny<TravelAgent>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChanges(), Times.Never);
        }

        [Test]
        public void AssignRole_ValidRequest_SetsRoleOnAgent()
        {
            var agent = new TravelAgent { Id = 3, Role = Role.TravelAgent };
            _travelAgentRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns(agent);

            _sut.AssignRole(3, Role.Administrator);

            Assert.That(agent.Role, Is.EqualTo(Role.Administrator));
        }

        [Test]
        public void AssignRole_ValidRequest_PersistsChanges()
        {
            var agent = new TravelAgent { Id = 3 };
            _travelAgentRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns(agent);

            _sut.AssignRole(3, Role.Administrator);

            _unitOfWorkMock.Verify(u => u.SaveChanges(), Times.Once);
        }

        [Test]
        public void AssignRole_NonPositiveId_ThrowsArgumentException([Values(0, -1)] int agentId)
        {
            Assert.Throws<ArgumentException>(() => _sut.AssignRole(agentId, Role.TravelAgent));
        }

        [Test]
        public void AssignRole_AgentNotFound_ThrowsInvalidOperationException()
        {
            _travelAgentRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns((TravelAgent?)null);

            var ex = Assert.Throws<InvalidOperationException>(() => _sut.AssignRole(77, Role.Administrator));
            Assert.That(ex!.Message, Does.Contain("77"));
        }

        [Test]
        public void AssignRole_AgentNotFound_DoesNotSave()
        {
            _travelAgentRepositoryMock
                .Setup(r => r.GetById(It.IsAny<object[]>()))
                .Returns((TravelAgent?)null);

            Assert.Throws<InvalidOperationException>(() => _sut.AssignRole(77, Role.Administrator));

            _unitOfWorkMock.Verify(u => u.SaveChanges(), Times.Never);
        }
    }
}