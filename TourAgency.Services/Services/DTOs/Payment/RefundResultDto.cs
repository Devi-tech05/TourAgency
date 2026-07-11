namespace TourAgency.Services.Services.DTOs.Payment;

public sealed class RefundResultDto
{
    public bool Success { get; set; }
    public string TransactionId { get; set; } = null!;
    public decimal RefundedAmount { get; set; }
    public DateTime RefundedAt { get; set; }
    public string? ErrorMessage { get; set; }
}