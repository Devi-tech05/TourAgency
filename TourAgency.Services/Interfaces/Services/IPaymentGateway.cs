using TourAgency.Entities.Enums;
using TourAgency.Services.Services.DTOs.Payment;

namespace TourAgency.Services.Interfaces.Services
{
    public interface IPaymentGateway
    {
        PaymentResultDto Charge(decimal amount, string currency, string paymentMethodToken);
        RefundResultDto Refund(string transactionId, decimal amount);
        PaymentStatus GetTransactionStatus(string transactionId);
    }
}
