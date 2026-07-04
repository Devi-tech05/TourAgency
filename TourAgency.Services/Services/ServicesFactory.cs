using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;

namespace TourAgency.Services.Services
{
    public class ServicesFactory
    {
        private readonly IUnitOfWork _unitOfWork;

        #region Services
        private readonly Lazy<ICityService> _cityService;
        private readonly Lazy<ICountryService> _countryService;
        private readonly Lazy<IHotelService> _hotelService;
        private readonly Lazy<IHotelServiceService> _hotelServiceService;
        private readonly Lazy<ITourService> _tourService;
        private readonly Lazy<ITourDetailsService> _tourDetailsService;
        private readonly Lazy<ITouristService> _touristService;
        private readonly Lazy<IOrderService> _orderService;
        private readonly Lazy<IEmployeeService> _employeeService;
        private readonly Lazy<IAdministratorService> _administratorService;
        private readonly Lazy<ITravelAgentService> _travelAgentService;
        private readonly Lazy<IUserService> _userService;
        #endregion

        public ServicesFactory(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            _cityService = new Lazy<ICityService>(() => new CityService(_unitOfWork));
            _countryService = new Lazy<ICountryService>(() => new CountryService(_unitOfWork));
            _hotelService = new Lazy<IHotelService>(() => new HotelService(_unitOfWork));
            _hotelServiceService = new Lazy<IHotelServiceService>(() => new HotelServiceService(_unitOfWork));
            _tourService = new Lazy<ITourService>(() => new TourService(_unitOfWork));
            _tourDetailsService = new Lazy<ITourDetailsService>(() => new TourDetailsService(_unitOfWork));
            _touristService = new Lazy<ITouristService>(() => new TouristService(_unitOfWork));
            _orderService = new Lazy<IOrderService>(() => new OrderService(_unitOfWork));
            _employeeService = new Lazy<IEmployeeService>(() => new EmployeeService(_unitOfWork));
            _administratorService = new Lazy<IAdministratorService>(() => new AdministratorService(_unitOfWork));
            _travelAgentService = new Lazy<ITravelAgentService>(() => new TravelAgentService(_unitOfWork));
            _userService = new Lazy<IUserService>(() => new UserService(_unitOfWork));
        }

        #region Properties
        public ICityService CityService => _cityService.Value;
        public ICountryService CountryService => _countryService.Value;
        public IHotelService HotelService => _hotelService.Value;
        public IHotelServiceService HotelServiceService => _hotelServiceService.Value;
        public ITourService TourService => _tourService.Value;
        public ITourDetailsService TourDetailsService => _tourDetailsService.Value;
        public ITouristService TouristService => _touristService.Value;
        public IOrderService OrderService => _orderService.Value;
        public IEmployeeService EmployeeService => _employeeService.Value;
        public IAdministratorService AdministratorService => _administratorService.Value;
        public ITravelAgentService TravelAgentService => _travelAgentService.Value;
        public IUserService UserService => _userService.Value;
        #endregion
    }
}
