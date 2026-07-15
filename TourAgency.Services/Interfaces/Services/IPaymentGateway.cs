using TourAgency.Entities.Enums;
using TourAgency.Services.Models.Payment;

namespace TourAgency.Services.Interfaces.Services
{
    public interface IPaymentGateway
    {
        PaymentResultResponse Charge(decimal amount, string currency, string paymentMethodToken);
        RefundResultResponse Refund(string transactionId, decimal amount);
        PaymentStatus GetTransactionStatus(string transactionId);
    }
}
