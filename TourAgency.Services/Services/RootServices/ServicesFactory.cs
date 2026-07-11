using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;

namespace TourAgency.Services.Services.RootServices
{
    public class ServicesFactory
    {
        private readonly IUnitOfWork _unitOfWork;

        #region Services
        private readonly Lazy<ITourService> _tourService;
        private readonly Lazy<ITouristService> _touristService;
        private readonly Lazy<IOrderService> _orderService;
        private readonly Lazy<IAdministratorService> _administratorService;
        private readonly Lazy<ITravelAgentService> _travelAgentService;
        private readonly Lazy<IUserService> _userService;
        private readonly Lazy<IPaymentService> _paymentService;
        #endregion

        public ServicesFactory(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            _tourService = new Lazy<ITourService>(() => new TourService(_unitOfWork));
            _touristService = new Lazy<ITouristService>(() => new TouristService(_unitOfWork));
            _orderService = new Lazy<IOrderService>(() => new OrderService(_unitOfWork));
            _administratorService = new Lazy<IAdministratorService>(() => new AdministratorService(_unitOfWork));
            _travelAgentService = new Lazy<ITravelAgentService>(() => new TravelAgentService(_unitOfWork));
            _userService = new Lazy<IUserService>(() => new UserService(_unitOfWork));
            _paymentService = new Lazy<IPaymentService>(() => new PaymentService(_unitOfWork));
        }

        #region Properties
        public ITourService TourService => _tourService.Value;
        public ITouristService TouristService => _touristService.Value;
        public IOrderService OrderService => _orderService.Value;
        public IAdministratorService AdministratorService => _administratorService.Value;
        public ITravelAgentService TravelAgentService => _travelAgentService.Value;
        public IUserService UserService => _userService.Value;
        public IPaymentService PaymentService => _paymentService.Value;
        #endregion
    }
}
