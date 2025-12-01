using TourismKorea.Models;

namespace TourismKorea.Services
{
    public interface ITourismService
    {
        List<TourismSpot> GetAllSpots();
        TourismSpot? GetSpotById(int id);
        List<TourismSpot> GetSpotsByCategory(string category);
    }
}