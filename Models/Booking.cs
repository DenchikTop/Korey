namespace TourismKorea.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int TourId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public DateTime TourDate { get; set; }
        public int NumberOfPeople { get; set; }
        public string SpecialRequests { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public decimal TotalPrice { get; set; }
    }
}