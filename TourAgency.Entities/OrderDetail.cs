namespace TourAgency.Entities;

public class OrderDetail
{
    public int Id { get; set; }

    public int TourOrderId { get; set; }
    public Order TourOrder { get; set; } = null!;

    public int TourId { get; set; }
    public Tour Tour { get; set; } = null!;

    //public int TravelerCount { get; set; } // Optional

    public decimal TourPrice { get; set; }
}