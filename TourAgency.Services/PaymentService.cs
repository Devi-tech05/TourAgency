using TourAgency.Entities.Enums;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Models.Payment;

namespace TourAgency.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public PaymentStatus GetPaymentStatus(int orderId)
        {
            throw new NotImplementedException();
        }

        public bool IsPaid(int orderId)
        {
            throw new NotImplementedException();
        }

        public void MarkAsPaid(int orderId)
        {
            throw new NotImplementedException();
        }
    }
}
