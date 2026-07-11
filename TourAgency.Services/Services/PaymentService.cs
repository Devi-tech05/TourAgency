using TourAgency.Entities.Enums;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Services.DTOs.Payment;

namespace TourAgency.Services.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void CancelAndRefund(int orderId)
        {
            throw new NotImplementedException();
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

        public RefundResultDto RefundPayment(int orderId)
        {
            throw new NotImplementedException();
        }
    }
}
