using Microsoft.AspNetCore.Mvc;
using TourismKorea.Models;
using TourismKorea.Services;
using System.Diagnostics;
using System.Text;

namespace TourismKorea.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITourService _tourService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ITourService tourService, ILogger<HomeController> logger)
        {
            _tourService = tourService;
            _logger = logger;
        }

        // ГЛАВНАЯ СТРАНИЦА - БАЗА КЛИЕНТОВ (как было изначально)
        public IActionResult Index(string searchTerm = "")
        {
            List<Client> clients;

            if (!string.IsNullOrEmpty(searchTerm))
            {
                clients = _tourService.SearchClients(searchTerm);
                ViewBag.SearchTerm = searchTerm;
            }
            else
            {
                clients = _tourService.GetAllClients();
            }

            var stats = _tourService.GetStatistics();
            ViewBag.Statistics = stats;

            return View(clients);
        }

        // Детали клиента
        public IActionResult ClientDetails(int id)
        {
            var client = _tourService.GetClientById(id);
            if (client == null)
                return NotFound();

            var bookings = _tourService.GetClientBookings(id);
            ViewBag.Bookings = bookings;

            return View(client);
        }

        // Добавление нового клиента (GET)
        [HttpGet]
        public IActionResult AddClient()
        {
            return View(new Client());
        }

        // Добавление нового клиента (POST)
        [HttpPost]
        public IActionResult AddClient(Client client)
        {
            if (ModelState.IsValid)
            {
                _tourService.AddClient(client);
                TempData["SuccessMessage"] = $"Клиент {client.Name} успешно добавлен!";
                return RedirectToAction("Index");
            }

            return View(client);
        }

        // Обновление статуса клиента
        [HttpPost]
        public IActionResult UpdateStatus(int id, ClientStatus status)
        {
            _tourService.UpdateClientStatus(id, status);
            TempData["SuccessMessage"] = "Статус клиента обновлен!";
            return RedirectToAction("Index");
        }

        // Удаление клиента
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteClient(int id)
        {
            _tourService.DeleteClient(id);
            TempData["SuccessMessage"] = "Клиент удален!";
            return RedirectToAction("Index");
        }

        // Обновление заметок клиента
        [HttpPost]
        public IActionResult UpdateNotes(int id, string notes)
        {
            var client = _tourService.GetClientById(id);
            if (client != null)
            {
                client.Notes = notes;
                client.LastActivityDate = DateTime.Now;
                _tourService.UpdateClient(client);
                TempData["SuccessMessage"] = "Заметки сохранены!";
            }
            return RedirectToAction("ClientDetails", new { id });
        }

        // Фильтр по статусу
        public IActionResult FilterByStatus(ClientStatus status)
        {
            var clients = _tourService.GetClientsByStatus(status);
            var stats = _tourService.GetStatistics();

            ViewBag.Statistics = stats;
            ViewBag.SelectedStatus = status;

            return View("Index", clients);
        }

        // Статистика и аналитика
        public IActionResult Analytics()
        {
            var stats = _tourService.GetStatistics();
            var clients = _tourService.GetAllClients();

            var analytics = new
            {
                TotalClients = stats.totalClients,
                TotalBookings = stats.totalBookings,
                TotalRevenue = stats.totalRevenue,
                AverageRevenuePerClient = stats.totalClients > 0 ? stats.totalRevenue / stats.totalClients : 0,
                VIPClients = stats.vipClients,
                VIPPercentage = stats.totalClients > 0 ? (stats.vipClients * 100.0m / stats.totalClients) : 0,
                TopClients = clients.OrderByDescending(c => c.TotalSpent).Take(5).ToList(),
                InactiveClients = clients.Count(c =>
                    c.Status == ClientStatus.Inactive ||
                    (DateTime.Now - c.LastActivityDate).Days > 90)
            };

            return View(analytics);
        }

        // Методы для туров (если нужны)
        public IActionResult Tours()
        {
            var popularTours = _tourService.GetPopularTours();
            var allTours = _tourService.GetAllTours();

            // Убедитесь, что сервис возвращает данные
            if (popularTours == null)
                popularTours = new List<Tour>();

            if (allTours == null)
                allTours = new List<Tour>();

            ViewBag.PopularTours = popularTours;
            ViewBag.AllTours = allTours;

            // Передаем модель в представление
            return View(allTours); // или return View(popularTours);
        }

        public IActionResult TourDetails(int id)
        {
            var tour = _tourService.GetTourById(id);
            if (tour == null)
                return NotFound();

            return View(tour);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
