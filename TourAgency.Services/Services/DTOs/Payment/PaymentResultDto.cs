using TourAgency.Entities.Enums;

namespace TourAgency.Services.Services.DTOs.Payment
{
    public sealed class PaymentResultDto
    {
        public bool Success { get; set; }
        public string TransactionId { get; set; } = null!;
        public PaymentStatus Status { get; set; }
        public decimal Amount { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
