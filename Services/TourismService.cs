using TourismKorea.Models;

namespace TourismKorea.Services
{
    public class TourismService : ITourismService
    {
        private readonly TourismContext _context;

        public TourismService(TourismContext context)
        {
            _context = context;
        }

        public List<TourismSpot> GetAllSpots()
        {
            return _context.TourismSpots.ToList();
        }

        public TourismSpot? GetSpotById(int id)
        {
            return _context.TourismSpots.FirstOrDefault(s => s.Id == id);
        }

        public List<TourismSpot> GetSpotsByCategory(string category)
        {
            return _context.TourismSpots
                .Where(s => s.Category.ToLower() == category.ToLower())
                .ToList();
        }
    }
}