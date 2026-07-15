using TourAgency.Entities.Enums;

namespace TourAgency.Services.Models.Payment
{
    public sealed class PaymentResultResponse
    {
        public bool Success { get; set; }
        public string TransactionId { get; set; } = null!;
        public PaymentStatus Status { get; set; }
        public decimal Amount { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
