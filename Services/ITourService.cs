using TourismKorea.Models;
using System.Collections.Generic;

namespace TourismKorea.Services
{
    public interface ITourService
    {
        // =============== МЕТОДЫ ДЛЯ ТУРОВ ===============
        List<Tour> GetAllTours();
        Tour? GetTourById(int id);
        List<Tour> GetToursByCategory(string category);
        List<Tour> GetPopularTours();
        void AddBooking(Booking booking);

        // =============== МЕТОДЫ ДЛЯ КЛИЕНТОВ ===============
        List<Client> GetAllClients();
        Client? GetClientById(int id);
        void AddClient(Client client);
        void UpdateClient(Client client);
        void DeleteClient(int id);
        void UpdateClientStatus(int clientId, ClientStatus status);
        List<Booking> GetClientBookings(int clientId);

        // =============== ПОИСК И ФИЛЬТРАЦИЯ ===============
        List<Client> SearchClients(string searchTerm);
        List<Client> GetClientsByStatus(ClientStatus status);

        // =============== СТАТИСТИКА ===============
        (int totalClients, int totalBookings, int vipClients, decimal totalRevenue) GetStatistics();
    }
}