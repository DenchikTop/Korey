using System.Text.Json;
using TourismKorea.Models;

namespace TourismKorea.Services
{
    public class TourService: ITourService
    {
        private List<Tour> _tours;
        private List<Booking> _bookings;
        private List<Client> _clients;

        private readonly string _dataPath = Path.Combine(Directory.GetCurrentDirectory(), "Data");
        private readonly string _toursFile = "tours.json";
        private readonly string _bookingsFile = "bookings.json";
        private readonly string _clientsFile = "clients.json";

        public TourService()
        {
            // Создаем папку для данных
            if (!Directory.Exists(_dataPath))
                Directory.CreateDirectory(_dataPath);

            // Загружаем данные из файлов или создаем начальные
            LoadData();

            // Если нет начальных данных, создаем их
            if (!_tours.Any())
            {
                InitializeDefaultData();
                SaveData();
            }
        }

        private void LoadData()
        {
            try
            {
                // Загружаем туры
                var toursPath = Path.Combine(_dataPath, _toursFile);
                if (File.Exists(toursPath))
                {
                    var json = File.ReadAllText(toursPath);
                    _tours = JsonSerializer.Deserialize<List<Tour>>(json) ?? new List<Tour>();
                }
                else
                {
                    _tours = new List<Tour>();
                }

                // Загружаем бронирования
                var bookingsPath = Path.Combine(_dataPath, _bookingsFile);
                if (File.Exists(bookingsPath))
                {
                    var json = File.ReadAllText(bookingsPath);
                    _bookings = JsonSerializer.Deserialize<List<Booking>>(json) ?? new List<Booking>();
                }
                else
                {
                    _bookings = new List<Booking>();
                }

                // Загружаем клиентов
                var clientsPath = Path.Combine(_dataPath, _clientsFile);
                if (File.Exists(clientsPath))
                {
                    var json = File.ReadAllText(clientsPath);
                    _clients = JsonSerializer.Deserialize<List<Client>>(json) ?? new List<Client>();
                }
                else
                {
                    _clients = new List<Client>();
                }
            }
            catch
            {
                // Если ошибка загрузки, создаем пустые списки
                _tours = new List<Tour>();
                _bookings = new List<Booking>();
                _clients = new List<Client>();
            }
        }

        private void SaveData()
        {
            try
            {
                // Сохраняем туры
                var toursPath = Path.Combine(_dataPath, _toursFile);
                var toursJson = JsonSerializer.Serialize(_tours, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(toursPath, toursJson);

                // Сохраняем бронирования
                var bookingsPath = Path.Combine(_dataPath, _bookingsFile);
                var bookingsJson = JsonSerializer.Serialize(_bookings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(bookingsPath, bookingsJson);

                // Сохраняем клиентов
                var clientsPath = Path.Combine(_dataPath, _clientsFile);
                var clientsJson = JsonSerializer.Serialize(_clients, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(clientsPath, clientsJson);
            }
            catch (Exception ex)
            {
                // Логируем ошибку
                Console.WriteLine($"Ошибка сохранения данных: {ex.Message}");
            }
        }

        private void InitializeDefaultData()
        {
            // Добавляем дефолтного клиента
            _clients = new List<Client>
            {
                new Client
                {
                    Id = 1,
                    Name = "Denis",
                    Email = "denis_kochelev_75@mail.ru",
                    Phone = "9196735574",
                    Status = ClientStatus.Regular,
                    BookingCount = 0,
                    TotalSpent = 0
                }
            };

            // Добавляем все ваши туры (ваш существующий код инициализации туров)
            _tours = new List<Tour>
            {
                // СУЩЕСТВУЮЩИЕ ТУРЫ
                new Tour
                {
                    Id = 1,
                    Title = "Букчон Ханок Деревня",
                    Description = "Прогулка по традиционным корейским домам (ханок) с возможностью примерить традиционный костюм и участие в чайной церемонии",
                    Location = "Сеул",
                    Price = 45,
                    Duration = 3,
                    DurationType = "часа",
                    ImageUrl = "/images/tours/bukchon.jpg",
                    Images = new List<string> { "/images/bukchon1.jpg", "/images/bukchon2.jpg" },
                    Category = "Туры в Сеул",
                    Rating = 4.8m,
                    IsPopular = true,
                    Highlights = new[] { "Традиционные корейские дома", "Примерка ханбок", "Чайная церемония", "Фотосессия" },
                    Included = new[] { "Профессиональный гид", "Входные билеты", "Аренда ханбок", "Чайная церемония" },
                    SuitableFor = new[] { "Первая поездка", "Семьи", "Туристы", "Культурные поездки" },
                    Recommendation = "При бронировании более чем за 48 часов до даты тура – скидка 10%"
                },
                new Tour
                {
                    Id = 2,
                    Title = "Палацы Сеула: вечное величие",
                    Description = "Детальное изучение пяти больших дворцов с профессиональным гидом, рассказывающим о истории династии Чосон",
                    Location = "Сеул",
                    Price = 85,
                    Duration = 7,
                    DurationType = "часов",
                    ImageUrl = "/images/tours/seoul-palaces.jpg",
                    Images = new List<string> { "/images/palace1.jpg", "/images/palace2.jpg" },
                    Category = "Туры в Сеул",
                    Rating = 4.9m,
                    IsPopular = true,
                    Highlights = new[] { "Дворец Кёнбоккун", "Дворец Чхангёнгун", "Смена караула", "Секретные сады" },
                    Included = new[] { "Профессиональный гид-историк", "Все входные билеты", "Обед", "Транспорт" },
                    SuitableFor = new[] { "Первая поездка", "Туристы", "Культурные поездки" }
                },
                new Tour
                {
                    Id = 3,
                    Title = "Храмы Кёнджу",
                    Description = "Путешествие по древним буддийским храмам и историческим местам бывшей столицы Силла",
                    Location = "Кёнджу",
                    Price = 120,
                    Duration = 6,
                    DurationType = "часов",
                    ImageUrl = "/images/temples/gyeongju-temples.jpg",
                    Category = "Храмы",
                    Rating = 4.6m,
                    IsPopular = false,
                    Highlights = new[] { "Храм Пульгукса", "Грот Соккурам", "Обсерватория Чхомсондэ", "Королевские гробницы" },
                    Included = new[] { "Гид", "Входные билеты", "Транспорт", "Обед" }
                },
                new Tour
                {
                    Id = 4,
                    Title = "Активный отдых на Чеджу",
                    Description = "Экстремальные приключения на вулканическом острове: хайкинг, дайвинг и полеты на параплане",
                    Location = "Чеджу",
                    Price = 200,
                    Duration = 8,
                    DurationType = "часов",
                    ImageUrl = "/images/activities/jeju-activities.jpg",
                    Category = "Активности",
                    Rating = 4.8m,
                    IsPopular = true,
                    Highlights = new[] { "Восхождение на Халласан", "Дайвинг", "Парапланеризм", "Водные виды спорта" },
                    Included = new[] { "Инструктор", "Снаряжение", "Обед", "Транспорт", "Страховка" }
                },
                new Tour
                {
                    Id = 5,
                    Title = "Приватный тур по Сеулу",
                    Description = "Эксклюзивный индивидуальный тур с персональным гидом и автомобилем премиум-класса",
                    Location = "Сеул",
                    Price = 350,
                    Duration = 8,
                    DurationType = "часов",
                    ImageUrl = "/images/private/private-seoul.jpg",
                    Category = "Приватные туры",
                    Rating = 5.0m,
                    IsPopular = false,
                    Highlights = new[] { "Индивидуальный маршрут", "Автомобиль премиум-класса", "Персональный гид", "Гибкое расписание" },
                    Included = new[] { "Персональный гид", "Премиум транспорт", "Обед в ресторане", "Все входные билеты" },
                    MaxGroupSize = 4
                },
                new Tour
                {
                    Id = 6,
                    Title = "Медовый месяц в Корее",
                    Description = "Романтичный 7-дневный пакет для молодожёнов с люксовыми отелями, спа и ужинами при свечах",
                    Location = "Сеул, Чеджу, Пусан",
                    Price = 1800,
                    Duration = 7,
                    DurationType = "дней",
                    ImageUrl = "/images/specials/honeymoon-korea.jpg",
                    Images = new List<string> { "/images/honeymoon1.jpg", "/images/honeymoon2.jpg" },
                    Category = "Спецпредложения",
                    Rating = 5.0m,
                    IsPopular = true,
                    Highlights = new[] { "Люксовые отели", "Романтические спа", "Ужины при свечах", "Частные экскурсии" },
                    Included = new[] { "Опытный гид-переводчик", "Комфортный транспорт", "Все входные билеты", "Туристическая страховка", "Круглосуточная поддержка" },
                    MaxGroupSize = 20,
                    SuitableFor = new[] { "Молодожены", "Романтические поездки" },
                    Recommendation = "При бронировании более чем за 48 часов до даты тура – скидка 10%"
                },

                // НОВЫЕ ТУРЫ - Туры в Сеул (добавляем 2)
                new Tour
                {
                    Id = 7,
                    Title = "Сеул: Императорский дворец и история",
                    Description = "Погружение в историю корейских императоров с экскурсией по главным дворцам и музеям",
                    Location = "Сеул",
                    Price = 450,
                    Duration = 3,
                    DurationType = "дня",
                    ImageUrl = "/images/tours/seoul-palace.jpg",
                    Images = new List<string> { "/images/seoul-palace1.jpg", "/images/seoul-palace2.jpg" },
                    Category = "Туры в Сеул",
                    Rating = 4.7m,
                    IsPopular = true,
                    Highlights = new[] { "Дворец Кёнбоккун", "Музей народного фольклора", "Смена караула", "Традиционный костюм ханбок" },
                    Included = new[] { "Профессиональный гид", "Входные билеты", "Обед в традиционном ресторане", "Транспорт" },
                    SuitableFor = new[] { "Первая поездка", "Туристы", "Культурные поездки", "Исторические туры" },
                    MaxGroupSize = 15
                },

                // НОВЫЕ ТУРЫ - Храмы (добавляем 2)
                new Tour
                {
                    Id = 8,
                    Title = "Храмовый комплекс Сонгванса",
                    Description = "Медитативный ретрит в древнем храме с участием в буддийских церемониях и практиках",
                    Location = "Сунчхон",
                    Price = 380,
                    Duration = 2,
                    DurationType = "дня",
                    ImageUrl = "/images/temples/songgwangsa.jpg",
                    Images = new List<string> { "/images/songgwangsa1.jpg", "/images/songgwangsa2.jpg" },
                    Category = "Храмы",
                    Rating = 4.9m,
                    IsPopular = false,
                    Highlights = new[] { "Утренняя медитация", "Буддийские церемонии", "Вегетарианская кухня", "Горные тропы" },
                    Included = new[] { "Проживание в храме", "Участие в церемониях", "Питание", "Лекции о дзен-буддизме" },
                    SuitableFor = new[] { "Духовные практики", "Медитация", "Культурное погружение" },
                    MaxGroupSize = 10,
                    Recommendation = "Рекомендуется удобная одежда для медитации"
                },
                new Tour
                {
                    Id = 9,
                    Title = "Храм Хэинса и священные писания",
                    Description = "Знакомство с сокровищем ЮНЕСКО - древнейшими буддийскими текстами Трипитака Кореана",
                    Location = "Хэинса",
                    Price = 420,
                    Duration = 1,
                    DurationType = "день",
                    ImageUrl = "/images/temples/haeinsa.jpg",
                    Images = new List<string> { "/images/haeinsa1.jpg", "/images/haeinsa2.jpg" },
                    Category = "Храмы",
                    Rating = 4.6m,
                    IsPopular = false,
                    Highlights = new[] { "Трипитака Кореана", "Храм Хэинса", "Буддийские реликвии", "Горный пейзаж" },
                    Included = new[] { "Трансфер из Сеула", "Услуги гида-буддолога", "Традиционный обед", "Входные билеты" },
                    SuitableFor = new[] { "Историки", "Религиоведение", "Культурные туры" },
                    MaxGroupSize = 8
                },

                // НОВЫЕ ТУРЫ - Активности (добавляем 2)
                new Tour
                {
                    Id = 10,
                    Title = "Треккинг в национальном парке Сораксан",
                    Description = "Активный отдых в живописных горах с восхождением на пик Тэчхонбон и посещением водопадов",
                    Location = "Сораксан",
                    Price = 290,
                    Duration = 1,
                    DurationType = "день",
                    ImageUrl = "/images/activities/soraksan-trekking.jpg",
                    Images = new List<string> { "/images/soraksan1.jpg", "/images/soraksan2.jpg" },
                    Category = "Активности",
                    Rating = 4.8m,
                    IsPopular = true,
                    Highlights = new[] { "Пик Тэчхонбон (1708м)", "Водопад Пирён", "Канатная дорога", "Горячие источники" },
                    Included = new[] { "Профессиональный горный гид", "Снаряжение", "Обед", "Транспорт", "Страховка" },
                    SuitableFor = new[] { "Активный отдых", "Треккинг", "Природа" },
                    MaxGroupSize = 12,
                    Recommendation = "Рекомендуется спортивная обувь и одежда"
                },
                new Tour
                {
                    Id = 11,
                    Title = "Велотур по набережной Ханган",
                    Description = "Спортивный день на берегу реки Ханган с велопрогулкой и пикником в парке",
                    Location = "Сеул",
                    Price = 180,
                    Duration = 1,
                    DurationType = "день",
                    ImageUrl = "/images/activities/hangang-biking.jpg",
                    Images = new List<string> { "/images/hangang1.jpg", "/images/hangang2.jpg" },
                    Category = "Активности",
                    Rating = 4.5m,
                    IsPopular = false,
                    Highlights = new[] { "Велодорожки Ханган", "Парк Ёйдо", "Плавучий остров", "Мосты Сеула" },
                    Included = new[] { "Аренда велосипеда", "Пикник", "Гид", "Фотосессия" },
                    SuitableFor = new[] { "Семьи", "Активный отдых", "Спорт" },
                    MaxGroupSize = 15
                },

                // НОВЫЕ ТУРЫ - Приватные туры (добавляем 2)
                new Tour
                {
                    Id = 12,
                    Title = "Индивидуальный гастротур по Сеулу",
                    Description = "Персональный гид по корейской кухне с дегустацией блюд и посещением скрытых ресторанов",
                    Location = "Сеул",
                    Price = 650,
                    Duration = 1,
                    DurationType = "день",
                    ImageUrl = "/images/private/food-tour.jpg",
                    Images = new List<string> { "/images/food-tour1.jpg", "/images/food-tour2.jpg" },
                    Category = "Приватные туры",
                    Rating = 5.0m,
                    IsPopular = false,
                    Highlights = new[] { "Дегустация 10+ блюд", "Скрытые рестораны", "Мастер-класс от шеф-повара", "Индивидуальный маршрут" },
                    Included = new[] { "Персональный гид", "Транспорт с водителем", "Все дегустации", "Мастер-класс" },
                    SuitableFor = new[] { "Гастрономия", "Индивидуальные туры", "Кулинария" },
                    MaxGroupSize = 4
                },

                // НОВЫЕ ТУРЫ - Спецпредложения (добавляем 2)
                new Tour
                {
                    Id = 13,
                    Title = "Раннее бронирование: Сеул + остров Чеджу",
                    Description = "Комбинированный тур с авиаперелетом и проживанием в отелях 4* со скидкой 25%",
                    Location = "Сеул, Чеджу",
                    Price = 790,
                    Duration = 6,
                    DurationType = "дней",
                    ImageUrl = "/images/specials/early-booking.jpg",
                    Images = new List<string> { "/images/early-booking1.jpg", "/images/early-booking2.jpg" },
                    Category = "Спецпредложения",
                    Rating = 4.7m,
                    IsPopular = true,
                    Highlights = new[] { "Авиаперелет Сеул-Чеджу", "Отели 4*", "Групповые экскурсии", "Скидка 25%" },
                    Included = new[] { "Авиаперелет", "Проживание", "Завтраки", "Экскурсии", "Трансферы" },
                    SuitableFor = new[] { "Бюджетные туры", "Комбинированные туры", "Семейные поездки" },
                    MaxGroupSize = 20,
                    Recommendation = "Действует при бронировании за 3 месяца до даты тура"
                }
            };

            _bookings = new List<Booking>();
        }

        // В классе TourService добавьте эти методы:
        public List<Client> GetAllClients() => _clients;
        public Client? GetClientById(int id) => _clients.FirstOrDefault(c => c.Id == id);
        public List<Tour> GetAllTours() => _tours;
        public Tour? GetTourById(int id) => _tours.FirstOrDefault(t => t.Id == id);
        public List<Tour> GetToursByCategory(string category) => _tours.Where(t => t.Category == category).ToList();
        public List<Tour> GetPopularTours() => _tours.Where(t => t.IsPopular).ToList();

        public void AddBooking(Booking booking)
        {
            booking.Id = _bookings.Count + 1;
            _bookings.Add(booking);

            var client = _clients.FirstOrDefault(c => c.Email == booking.Email);
            if (client != null)
            {
                client.BookingCount++;
                client.TotalSpent += booking.TotalPrice;
            }
            else
            {
                var newClient = new Client
                {
                    Id = _clients.Count + 1,
                    Name = booking.CustomerName,
                    Email = booking.Email,
                    Phone = booking.Phone,
                    Status = ClientStatus.New,
                    BookingCount = 1,
                    TotalSpent = booking.TotalPrice
                };
                AddClient(newClient);
            }

            SaveData(); // Сохраняем изменения!
        }

        public void AddClient(Client client)
        {
            client.Id = _clients.Count + 1;
            _clients.Add(client);
            SaveData(); // Сохраняем изменения!
        }

        public void UpdateClient(Client client)
        {
            var existingClient = _clients.FirstOrDefault(c => c.Id == client.Id);
            if (existingClient != null)
            {
                existingClient.Name = client.Name;
                existingClient.Email = client.Email;
                existingClient.Phone = client.Phone;
                existingClient.Status = client.Status;
                existingClient.Notes = client.Notes;
                existingClient.SecondaryEmail = client.SecondaryEmail;
                SaveData(); // Сохраняем изменения!
            }
        }

        public (int totalClients, int totalBookings, int vipClients, decimal totalRevenue) GetStatistics()
        {
            var totalClients = _clients.Count;
            var totalBookings = _bookings.Count;
            var vipClients = _clients.Count(c => c.Status == ClientStatus.VIP || c.Status == ClientStatus.Premium);
            var totalRevenue = _bookings.Sum(b => b.TotalPrice);

            return (totalClients, totalBookings, vipClients, totalRevenue);
        }

        // 1. Удаление клиента
        public void DeleteClient(int id)
        {
            var client = _clients.FirstOrDefault(c => c.Id == id);
            if (client != null)
            {
                _clients.Remove(client);
                SaveData();
            }
        }

        // 2. Обновление статуса клиента
        public void UpdateClientStatus(int clientId, ClientStatus status)
        {
            var client = _clients.FirstOrDefault(c => c.Id == clientId);
            if (client != null)
            {
                client.Status = status;
                SaveData();
            }
        }

        // 3. Получение бронирований клиента
        public List<Booking> GetClientBookings(int clientId)
        {
            var client = _clients.FirstOrDefault(c => c.Id == clientId);
            if (client != null)
            {
                return _bookings.Where(b => b.Email == client.Email).ToList();
            }
            return new List<Booking>();
        }

        // 4. Поиск клиентов по email или имени
        public List<Client> SearchClients(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
                return _clients;

            return _clients.Where(c =>
                c.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                c.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                c.Phone.Contains(searchTerm)
            ).ToList();
        }

        // 5. Получение клиентов по статусу
        public List<Client> GetClientsByStatus(ClientStatus status)
        {
            return _clients.Where(c => c.Status == status).ToList();
        }


    }
}