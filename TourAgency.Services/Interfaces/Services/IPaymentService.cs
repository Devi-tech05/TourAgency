using TourAgency.Entities.Enums;
using TourAgency.Services.Services.DTOs.Payment;

namespace TourAgency.Services.Interfaces.Services
{
    public interface IPaymentService
    {
        PaymentStatus GetPaymentStatus(int orderId);
        bool IsPaid(int orderId);
        void MarkAsPaid(int orderId);
        void CancelAndRefund(int orderId);
        RefundResultDto RefundPayment(int orderId);
    }
}
