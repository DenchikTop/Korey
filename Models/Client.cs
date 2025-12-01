namespace TourismKorea.Models  // ← Должно быть именно так
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public ClientStatus Status { get; set; }
        public int BookingCount { get; set; }
        public decimal TotalSpent { get; set; }

        // Дополнительные поля
        public string? Notes { get; set; }
        public string? SecondaryEmail { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
        public DateTime LastActivityDate { get; set; } = DateTime.Now;
    }

    public enum ClientStatus
    {
        New,
        Regular,
        VIP,
        Premium,
        Inactive
    }
}
