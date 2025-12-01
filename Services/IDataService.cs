using TourismKorea.Models;

namespace TourismKorea.Services
{
    public interface IDataService
    {
        // Клиенты
        List<Client> GetAllClients();
        Client GetClientById(int id);
        Client GetClientByEmail(string email);
        void AddClient(Client client);
        void UpdateClient(Client client);
        void DeleteClient(int id);

        // Бронирования
        List<Booking> GetAllBookings();
        Booking GetBookingById(int id);
        void AddBooking(Booking booking);
        void UpdateBooking(Booking booking);
        void DeleteBooking(int id);

        // Статистика
        (int totalClients, int totalBookings, int vipClients, decimal totalRevenue) GetStatistics();
    }
}