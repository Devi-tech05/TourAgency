using TourAgency.Entities.ComplexTypes;

namespace TourAgency.Entities
{
    public class TravelAgent : Employee
    {
        public string Specialty { get; set; } = null!;

        public ICollection<Order> Orders { get; set; } = null!;
    }

    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; }

        public int TouristId { get; set; }
        public Tourist Tourist { get; set; } = null!;

        public int TravelAgentId { get; set; }
        public TravelAgent TravelAgent { get; set; } = null!;

        public ICollection<OrderDetail> Details { get; set; } = null!;
    }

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

    public enum OrderStatus
    {
        Pending = 0,
        Confirmed = 1,
        Cancelled = 2,
        Completed = 3
    }
}
