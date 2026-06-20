namespace TourAgency.Entities.Entities;

public class OrderDetail
{
    public int Id { get; set; }
    public decimal TourPrice { get; set; }

    public Order TourOrder { get; set; } = null!;
    public Tour Tour { get; set; } = null!;

    //public int TravelerCount { get; set; } // Optional
}