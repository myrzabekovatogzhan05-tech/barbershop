using BarberShop.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberShop.API.Data;

public static class SeedData
{
    public static void Initialize(ApplicationDbContext context)
    {
        Console.WriteLine("SeedData.Initialize started");
        
        // Always ensure services exist - restore if they were deleted
        Console.WriteLine("Seeding services...");
        SeedServices(context);
        var serviceCount = context.Services.Count();
        Console.WriteLine($"Services seeded: {serviceCount}");
        
        // Only seed users/masters if they don't exist
        var userCount = context.Users.Count();
        Console.WriteLine($"Current users in database: {userCount}");
        
        // Ensure 100 extra client users exist (for testing/demo)
        SeedExtraClientUsers(context, count: 100);
        
            if (userCount > 0)
        {
            Console.WriteLine("Users exist, checking masters...");
            var masterCount = context.Masters.Count();
            Console.WriteLine($"Current masters in database: {masterCount}");
            
            // Always ensure master services are assigned (reassign if missing)
            if (masterCount > 0)
            {
                Console.WriteLine("Updating existing masters with new data...");
                UpdateMasters(context);
                
                var mastersWithoutServices = context.Masters
                    .Where(m => !context.MasterServices.Any(ms => ms.MasterId == m.Id))
                    .ToList();
                
                Console.WriteLine($"Masters without services: {mastersWithoutServices.Count}");
                
                if (mastersWithoutServices.Any() || !context.MasterServices.Any())
                {
                    Console.WriteLine("Assigning services to masters...");
                    AssignMasterServices(context);
                }
                
                // Ensure reviews exist for all masters
                var allMasters = context.Masters.ToList();
                SeedMasterReviews(context, allMasters);
            }
            else
            {
                Console.WriteLine("WARNING: Users exist but no masters found! Creating masters...");
                // If users exist but no masters, create them
                CreateMasters(context);
                return;
            }
            return;
        }
        
        Console.WriteLine("No users found, creating initial data (admin + masters)...");

        // Create admin user
        var adminUser = new User
        {
            Email = "admin@barbershop.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            FirstName = "Әкімші",
            LastName = "Пайдаланушы",
            Phone = "+77771234567",
            Role = "admin",
            CreatedAt = DateTime.UtcNow
        };
        context.Users.Add(adminUser);
        context.SaveChanges();

        // Professional barbers
        var mastersData = new[]
        {
            new { FirstName = "Аян", LastName = "Нұрланұлы", Email = "ayan@barbershop.com", Phone = "+77771234568", 
                  Specialization = "Классикалық кесу, Сақал стильдеу", Bio = "Дәстүрлі техникаларды терең түсінетін тәжірибелі шаштараз", 
                  Description = "Классикалық ерлер шаш кесуі мен сақал күтуіне маманданған. Индустрияда 12 жылдан астам.",
                  Skills = "Классикалық кесу, Сақал стильдеу, Дәстүрлі техникалар", ExperienceYears = 12,
                  PhotoUrl = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Мади", LastName = "Ерболов", Email = "madi@barbershop.com", Phone = "+77771234569",
                  Specialization = "Заманауи кесу, Фейд", Bio = "Заманауи шаш кесу трендтерінің маманы", 
                  Description = "Стильді және заманауи келбеттер жасау. Фейд және шығармашылық кесуге маманданған.",
                  Skills = "Фейд, Заманауи кесу, Шығармашылық техникалар", ExperienceYears = 8,
                  PhotoUrl = "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Ерасыл", LastName = "Бекмұханов", Email = "erasyl@barbershop.com", Phone = "+77771234570",
                  Specialization = "Премиум қызметтер, Тік пышақпен қыру", Bio = "Еуропалық көзқараспен премиум-класс шебері", 
                  Description = "Премиум-класс қызметтер көрсету. Ыстық сүлгімен дәстүрлі тік пышақпен қыру.",
                  Skills = "Тік пышақпен қыру, Премиум қызметтер, Еуропалық техникалар", ExperienceYears = 15,
                  PhotoUrl = "https://images.unsplash.com/photo-1519085360753-af0119f7cbe7?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Сабина", LastName = "Амангелді", Email = "sabina@barbershop.com", Phone = "+77771234571",
                  Specialization = "Балалар кесуі, Стильді келбеттер", Bio = "Балалар мен жастармен жұмыс істейтін кәсіби маман", 
                  Description = "Балалар мен жастар шаш кесуіне маманданған. Әрбір клиентке оңай тәсіл табу.",
                  Skills = "Балалар кесуі, Жастар стильдері, Дәлдік", ExperienceYears = 6,
                  PhotoUrl = "https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Данияр", LastName = "Қасымов", Email = "daniyar@barbershop.com", Phone = "+77771234572",
                  Specialization = "Қысқа кесу, Машинамен кесу", Bio = "Жылдам және сапалы шаш кесу шебері", 
                  Description = "Кез келген күрделіліктегі шаш кесулерді жылдам және сапалы орындау. Қысқа кесуге маманданған.",
                  Skills = "Қысқа кесу, Машинамен кесу, Жылдам қызмет", ExperienceYears = 10,
                  PhotoUrl = "https://images.unsplash.com/photo-1539571696357-5a69c17a67c6?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Асылбек", LastName = "Төлегенов", Email = "asylbek@barbershop.com", Phone = "+77771234573",
                  Specialization = "Ұзын шаш, Шаш стильдеу", Bio = "Ұзын шаспен жұмыс істейтін маман", 
                  Description = "Ұзын шаш үшін стильді келбеттер жасау. Кез келген күрделіліктегі стильдеу және кесу.",
                  Skills = "Ұзын шаш, Стильдеу, Күрделі техникалар", ExperienceYears = 9,
                  PhotoUrl = "https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Берик", LastName = "Нұржанов", Email = "berik@barbershop.com", Phone = "+77771234574",
                  Specialization = "Спорттық кесу, Машинамен кесу", Bio = "Спорттық стиль шебері", 
                  Description = "Спорттық кесу мен машинамен кесуге маманданған. Таза және жылдам.",
                  Skills = "Спорттық кесу, Машинамен кесу, Жылдам қызмет", ExperienceYears = 7,
                  PhotoUrl = "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Ерлан", LastName = "Сатбалдиев", Email = "erlan@barbershop.com", Phone = "+77771234575",
                  Specialization = "Эксклюзивті кесу, Арт кесу", Bio = "Бірегей келбеттер жасайтын шығармашылық шебер", 
                  Description = "Эксклюзивті және арт кесулер жасау. Әрбір келбет - бұл өнер туындысы.",
                  Skills = "Эксклюзивті кесу, Арт кесу, Шығармашылық", ExperienceYears = 11,
                  PhotoUrl = "https://images.unsplash.com/photo-1531427186611-ecfd6d936c79?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Нұрлан", LastName = "Құдайбергенов", Email = "nurlan@barbershop.com", Phone = "+77771234576",
                  Specialization = "Классика + Заманауи", Bio = "Классикалық және заманауи трендтерді біріктіру", 
                  Description = "Мінсіз келбет жасау үшін классикалық және заманауи кесу техникаларының ең жақсысын біріктіру.",
                  Skills = "Классика, Заманауи техникалар, Икемділік", ExperienceYears = 13,
                  PhotoUrl = "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Айбек", LastName = "Жәнібеков", Email = "aibek@barbershop.com", Phone = "+77771234577",
                  Specialization = "Сақал және мұрт, Детализация", Bio = "Сақал күту маманы", 
                  Description = "Сақал мен мұртты кесу және стильдеу маманы. Детальдарға назар аудару - менің күшім.",
                  Skills = "Сақал, Мұрт, Детализация, Дәлдік", ExperienceYears = 8,
                  PhotoUrl = "https://images.unsplash.com/photo-1507591064344-4c6ce005b128?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Рүстем", LastName = "Әбілов", Email = "rustem@barbershop.com", Phone = "+77771234578",
                  Specialization = "Жылдам қызмет, Корпоративті стиль", Bio = "Бизнес стилі шебері", 
                  Description = "Бизнес және әдемі келбет жасауға көмектесу. Жылдам және сапалы қызмет.",
                  Skills = "Бизнес стилі, Жылдам қызмет, Дәлдік", ExperienceYears = 9,
                  PhotoUrl = "https://images.unsplash.com/photo-1539571696357-5a69c17a67c6?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Жанболат", LastName = "Қалдыбеков", Email = "zhanbolat@barbershop.com", Phone = "+77771234579",
                  Specialization = "Универсалды кесу, Тәжірибе", Bio = "Үлкен тәжірибесі бар универсалды шебер", 
                  Description = "Әртүрлі кесу техникаларында 14 жылдан астам тәжірибе. Әрбір клиентке универсалды көзқарас.",
                  Skills = "Универсалды техникалар, Тәжірибе, Бейімделу", ExperienceYears = 14,
                  PhotoUrl = "https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Алмаз", LastName = "Темірбеков", Email = "almaz@barbershop.com", Phone = "+77771234580",
                  Specialization = "Жастар кесуі, Трендтер", Bio = "Барлық ағымдағы трендтерді қадағалау", 
                  Description = "Шаштараз әлеміндегі ең соңғы жаңалықтарды үнемі қадағалау. Жастар үшін ең сәнді келбеттер жасау.",
                  Skills = "Жастар кесуі, Трендтер, Заманауилық", ExperienceYears = 5,
                  PhotoUrl = "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Дәурен", LastName = "Мұсаев", Email = "dauren@barbershop.com", Phone = "+77771234581",
                  Specialization = "Премиум кесу, VIP қызмет", Bio = "VIP қызмет шебері", 
                  Description = "Ең жоғары деңгейдегі қызметтер көрсету. Жеке көзқарас және әрбір детальға назар аудару.",
                  Skills = "VIP қызмет, Премиум техникалар, Жеке көзқарас", ExperienceYears = 16,
                  PhotoUrl = "https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?w=400&h=400&fit=crop&facepad=2" }
        };

        var masters = new List<Master>();
        foreach (var masterData in mastersData)
        {
            var masterUser = new User
            {
                Email = masterData.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("master123"),
                FirstName = masterData.FirstName,
                LastName = masterData.LastName,
                Phone = masterData.Phone,
            Role = "master",
            CreatedAt = DateTime.UtcNow
        };
            context.Users.Add(masterUser);
        context.SaveChanges();

            var master = new Master
            {
                UserId = masterUser.Id,
                Specialization = masterData.Specialization,
                Bio = masterData.Bio,
                Description = masterData.Description,
                Skills = masterData.Skills,
                PhotoUrl = masterData.PhotoUrl,
                ExperienceYears = masterData.ExperienceYears,
            IsActive = true
        };
            context.Masters.Add(master);
            masters.Add(master);
        }
        context.SaveChanges();

        // Services are seeded separately now via SeedServices method

        // Master services are assigned via AssignMasterServices method

        // Create work hours for masters (Monday-Friday, 9:00-18:00, Saturday 10:00-16:00)
        var workHours = new List<WorkHours>();
        foreach (var master in masters)
        {
            for (int day = 1; day <= 5; day++) // Monday to Friday
            {
                workHours.Add(new WorkHours
                {
                    MasterId = master.Id,
                    DayOfWeek = (DayOfWeek)day,
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(18, 0, 0),
                    IsWorking = true
                });
            }
            // Saturday
            workHours.Add(new WorkHours
            {
                MasterId = master.Id,
                DayOfWeek = DayOfWeek.Saturday,
                StartTime = new TimeSpan(10, 0, 0),
                EndTime = new TimeSpan(16, 0, 0),
                IsWorking = true
            });
        }
        context.WorkHours.AddRange(workHours);
        context.SaveChanges();

        // Assign services to masters after all data is created
        AssignMasterServices(context);

        // Create reviews for masters
        SeedMasterReviews(context, masters);
    }

    private static void SeedMasterReviews(ApplicationDbContext context, List<Master> masters)
    {
        Console.WriteLine("Seeding master reviews...");
        
        // Check if reviews already exist for these masters
        var existingReviewBookingIds = context.Reviews
            .Select(r => r.BookingId)
            .ToList();
        
        var existingMasterIdsWithReviews = context.Bookings
            .Where(b => existingReviewBookingIds.Contains(b.Id))
            .Select(b => b.MasterId)
            .Distinct()
            .ToList();
        
        // Filter out masters that already have reviews
        var mastersNeedingReviews = masters.Where(m => !existingMasterIdsWithReviews.Contains(m.Id)).ToList();
        
        if (!mastersNeedingReviews.Any())
        {
            Console.WriteLine("All masters already have reviews, skipping review seeding");
            return;
        }
        
        Console.WriteLine($"Creating reviews for {mastersNeedingReviews.Count} masters...");
        
        // Kazakh review comments - расширенный список
        var reviewComments = new[]
        {
            new { Rating = 5, Comment = "Керемет қызмет! Өте кәсіби және сапалы жұмыс. Ұсынылады!" },
            new { Rating = 5, Comment = "Ең жақсы шебер! Менің шашым өте әдемі көрінеді. Рахмет!" },
            new { Rating = 5, Comment = "Тамаша! Өте мұқият және назар аударады. Қайта келемін." },
            new { Rating = 5, Comment = "Керемет нәтиже! Шебер өте тәжірибелі және кәсіби." },
            new { Rating = 5, Comment = "Менің сақалым ешқашан мұндай әдемі болмаған. Рахмет!" },
            new { Rating = 5, Comment = "Өте таза және сапалы қызмет. Ұсынылады!" },
            new { Rating = 5, Comment = "Ең жақсы шаштараз! Әрдайым осы шеберге келемін." },
            new { Rating = 5, Comment = "Керемет нәтиже! Шебер өте мұқият және кәсіби." },
            new { Rating = 5, Comment = "Тамаша жұмыс! Менің шашым өте стильді көрінеді." },
            new { Rating = 5, Comment = "Ең жақсы тәжірибе! Шебер өте кәсіби және мұқият." },
            new { Rating = 5, Comment = "Керемет қызмет! Менің сақалым ешқашан мұндай әдемі болмаған." },
            new { Rating = 5, Comment = "Өте кәсіби және сапалы қызмет. Ұсынылады!" },
            new { Rating = 5, Comment = "Тамаша нәтиже! Шебер өте тәжірибелі." },
            new { Rating = 5, Comment = "Ең жақсы қызмет! Әрдайым осы шеберге келемін." },
            new { Rating = 5, Comment = "Керемет қызмет! Менің шашым өте әдемі көрінеді." },
            new { Rating = 5, Comment = "Шебер өте кәсіби және мұқият. Менің шашым тамаша көрінеді!" },
            new { Rating = 5, Comment = "Ең жақсы қызмет! Сақал кесуі де, шаш кесуі де керемет." },
            new { Rating = 5, Comment = "Өте сапалы жұмыс. Шеберге рахмет!" },
            new { Rating = 4, Comment = "Жақсы қызмет, бірақ күтеу уақыты ұзақ болды." },
            new { Rating = 4, Comment = "Жақсы жұмыс, бірақ бағасы сәл жоғары." },
            new { Rating = 4, Comment = "Жақсы қызмет, бірақ кешікті." },
            new { Rating = 4, Comment = "Жақсы жұмыс, бірақ уақыт кестесін дәлірек сақтау керек." },
            new { Rating = 4, Comment = "Жақсы жұмыс, бірақ кеңсеге қолжетімділік жақсартуға болады." },
            new { Rating = 5, Comment = "Менің шашым ешқашан мұндай әдемі болмаған. Керемет!" },
            new { Rating = 5, Comment = "Шебер өте тәжірибелі. Менің сақалым тамаша көрінеді!" },
            new { Rating = 5, Comment = "Ең жақсы тәжірибе! Әрдайым осы шеберге келемін." },
            new { Rating = 5, Comment = "Керемет қызмет! Шебер өте кәсіби және мұқият." },
            new { Rating = 5, Comment = "Тамаша нәтиже! Менің шашым өте стильді көрінеді." },
            new { Rating = 5, Comment = "Өте сапалы жұмыс. Шеберге рахмет!" },
            new { Rating = 5, Comment = "Ең жақсы шаштараз! Ұсынылады!" }
        };

        var clientNames = new[]
        {
            "Асқар", "Дәурен", "Ерлан", "Нұрлан", "Айбек", "Рүстем", "Жанболат", "Алмаз", "Данияр", "Асылбек",
            "Берик", "Ерасыл", "Мади", "Аян", "Айдар", "Бауыржан", "Ерболат", "Жандос", "Қасым", "Мұрат"
        };

        var reviews = new List<Review>();
        var random = new Random();
        var reviewIndex = 0;

        foreach (var master in mastersNeedingReviews)
        {
            // Create 5-8 reviews per master
            var reviewCount = random.Next(5, 9);
            
            // Get services for this master
            var masterServiceIds = context.MasterServices
                .Where(ms => ms.MasterId == master.Id)
                .Select(ms => ms.ServiceId)
                .ToList();
            
            var serviceId = masterServiceIds.Any() 
                ? masterServiceIds[random.Next(masterServiceIds.Count)] 
                : context.Services.First().Id;
            
            for (int i = 0; i < reviewCount; i++)
            {
                // Create a fake booking for the review
                var daysAgo = random.Next(1, 180); // Random date in last 180 days
                var fakeBooking = new Booking
                {
                    MasterId = master.Id,
                    ServiceId = serviceId,
                    DateTime = DateTime.UtcNow.AddDays(-daysAgo),
                    ClientName = clientNames[random.Next(clientNames.Length)],
                    ClientPhone = $"+7777{random.Next(1000000, 9999999)}",
                    Status = "completed",
                    CreatedAt = DateTime.UtcNow.AddDays(-daysAgo)
                };
                
                context.Bookings.Add(fakeBooking);
                context.SaveChanges();

                // Create review with unique comment
                var reviewComment = reviewComments[reviewIndex % reviewComments.Length];
                var review = new Review
                {
                    BookingId = fakeBooking.Id,
                    Rating = reviewComment.Rating,
                    Comment = reviewComment.Comment,
                    CreatedAt = fakeBooking.CreatedAt.AddHours(random.Next(1, 48))
                };
                
                reviews.Add(review);
                reviewIndex++;
            }
        }

        if (reviews.Any())
        {
            context.Reviews.AddRange(reviews);
            context.SaveChanges();
            Console.WriteLine($"Successfully created {reviews.Count} reviews for {mastersNeedingReviews.Count} masters");
        }
        else
        {
            Console.WriteLine("No reviews to create");
        }
    }

    private static void UpdateMasters(ApplicationDbContext context)
    {
        Console.WriteLine("Updating masters with new data...");
        
        // Professional barbers data
        var mastersData = new[]
        {
            new { FirstName = "Аян", LastName = "Нұрланұлы", Email = "ayan@barbershop.com", Phone = "+77771234568", 
                  Specialization = "Классикалық кесу, Сақал стильдеу", Bio = "Дәстүрлі техникаларды терең түсінетін тәжірибелі шаштараз", 
                  Description = "Классикалық ерлер шаш кесуі мен сақал күтуіне маманданған. Индустрияда 12 жылдан астам.",
                  Skills = "Классикалық кесу, Сақал стильдеу, Дәстүрлі техникалар", ExperienceYears = 12,
                  PhotoUrl = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Мади", LastName = "Ерболов", Email = "madi@barbershop.com", Phone = "+77771234569",
                  Specialization = "Заманауи кесу, Фейд", Bio = "Заманауи шаш кесу трендтерінің маманы", 
                  Description = "Стильді және заманауи келбеттер жасау. Фейд және шығармашылық кесуге маманданған.",
                  Skills = "Фейд, Заманауи кесу, Шығармашылық техникалар", ExperienceYears = 8,
                  PhotoUrl = "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Ерасыл", LastName = "Бекмұханов", Email = "erasyl@barbershop.com", Phone = "+77771234570",
                  Specialization = "Премиум қызметтер, Тік пышақпен қыру", Bio = "Еуропалық көзқараспен премиум-класс шебері", 
                  Description = "Премиум-класс қызметтер көрсету. Ыстық сүлгімен дәстүрлі тік пышақпен қыру.",
                  Skills = "Тік пышақпен қыру, Премиум қызметтер, Еуропалық техникалар", ExperienceYears = 15,
                  PhotoUrl = "https://images.unsplash.com/photo-1519085360753-af0119f7cbe7?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Сабина", LastName = "Амангелді", Email = "sabina@barbershop.com", Phone = "+77771234571",
                  Specialization = "Балалар кесуі, Стильді келбеттер", Bio = "Балалар мен жастармен жұмыс істейтін кәсіби маман", 
                  Description = "Балалар мен жастар шаш кесуіне маманданған. Әрбір клиентке оңай тәсіл табу.",
                  Skills = "Балалар кесуі, Жастар стильдері, Дәлдік", ExperienceYears = 6,
                  PhotoUrl = "https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Данияр", LastName = "Қасымов", Email = "daniyar@barbershop.com", Phone = "+77771234572",
                  Specialization = "Қысқа кесу, Машинамен кесу", Bio = "Жылдам және сапалы шаш кесу шебері", 
                  Description = "Кез келген күрделіліктегі шаш кесулерді жылдам және сапалы орындау. Қысқа кесуге маманданған.",
                  Skills = "Қысқа кесу, Машинамен кесу, Жылдам қызмет", ExperienceYears = 10,
                  PhotoUrl = "https://images.unsplash.com/photo-1539571696357-5a69c17a67c6?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Асылбек", LastName = "Төлегенов", Email = "asylbek@barbershop.com", Phone = "+77771234573",
                  Specialization = "Ұзын шаш, Шаш стильдеу", Bio = "Ұзын шаспен жұмыс істейтін маман", 
                  Description = "Ұзын шаш үшін стильді келбеттер жасау. Кез келген күрделіліктегі стильдеу және кесу.",
                  Skills = "Ұзын шаш, Стильдеу, Күрделі техникалар", ExperienceYears = 9,
                  PhotoUrl = "https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Берик", LastName = "Нұржанов", Email = "berik@barbershop.com", Phone = "+77771234574",
                  Specialization = "Спорттық кесу, Машинамен кесу", Bio = "Спорттық стиль шебері", 
                  Description = "Спорттық кесу мен машинамен кесуге маманданған. Таза және жылдам.",
                  Skills = "Спорттық кесу, Машинамен кесу, Жылдам қызмет", ExperienceYears = 7,
                  PhotoUrl = "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Ерлан", LastName = "Сатбалдиев", Email = "erlan@barbershop.com", Phone = "+77771234575",
                  Specialization = "Эксклюзивті кесу, Арт кесу", Bio = "Бірегей келбеттер жасайтын шығармашылық шебер", 
                  Description = "Эксклюзивті және арт кесулер жасау. Әрбір келбет - бұл өнер туындысы.",
                  Skills = "Эксклюзивті кесу, Арт кесу, Шығармашылық", ExperienceYears = 11,
                  PhotoUrl = "https://images.unsplash.com/photo-1531427186611-ecfd6d936c79?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Нұрлан", LastName = "Құдайбергенов", Email = "nurlan@barbershop.com", Phone = "+77771234576",
                  Specialization = "Классика + Заманауи", Bio = "Классикалық және заманауи трендтерді біріктіру", 
                  Description = "Мінсіз келбет жасау үшін классикалық және заманауи кесу техникаларының ең жақсысын біріктіру.",
                  Skills = "Классика, Заманауи техникалар, Икемділік", ExperienceYears = 13,
                  PhotoUrl = "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Айбек", LastName = "Жәнібеков", Email = "aibek@barbershop.com", Phone = "+77771234577",
                  Specialization = "Сақал және мұрт, Детализация", Bio = "Сақал күту маманы", 
                  Description = "Сақал мен мұртты кесу және стильдеу маманы. Детальдарға назар аудару - менің күшім.",
                  Skills = "Сақал, Мұрт, Детализация, Дәлдік", ExperienceYears = 8,
                  PhotoUrl = "https://images.unsplash.com/photo-1507591064344-4c6ce005b128?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Рүстем", LastName = "Әбілов", Email = "rustem@barbershop.com", Phone = "+77771234578",
                  Specialization = "Жылдам қызмет, Корпоративті стиль", Bio = "Бизнес стилі шебері", 
                  Description = "Бизнес және әдемі келбет жасауға көмектесу. Жылдам және сапалы қызмет.",
                  Skills = "Бизнес стилі, Жылдам қызмет, Дәлдік", ExperienceYears = 9,
                  PhotoUrl = "https://images.unsplash.com/photo-1539571696357-5a69c17a67c6?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Жанболат", LastName = "Қалдыбеков", Email = "zhanbolat@barbershop.com", Phone = "+77771234579",
                  Specialization = "Универсалды кесу, Тәжірибе", Bio = "Үлкен тәжірибесі бар универсалды шебер", 
                  Description = "Әртүрлі кесу техникаларында 14 жылдан астам тәжірибе. Әрбір клиентке универсалды көзқарас.",
                  Skills = "Универсалды техникалар, Тәжірибе, Бейімделу", ExperienceYears = 14,
                  PhotoUrl = "https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Алмаз", LastName = "Темірбеков", Email = "almaz@barbershop.com", Phone = "+77771234580",
                  Specialization = "Жастар кесуі, Трендтер", Bio = "Барлық ағымдағы трендтерді қадағалау", 
                  Description = "Шаштараз әлеміндегі ең соңғы жаңалықтарды үнемі қадағалау. Жастар үшін ең сәнді келбеттер жасау.",
                  Skills = "Жастар кесуі, Трендтер, Заманауилық", ExperienceYears = 5,
                  PhotoUrl = "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Дәурен", LastName = "Мұсаев", Email = "dauren@barbershop.com", Phone = "+77771234581",
                  Specialization = "Премиум кесу, VIP қызмет", Bio = "VIP қызмет шебері", 
                  Description = "Ең жоғары деңгейдегі қызметтер көрсету. Жеке көзқарас және әрбір детальға назар аудару.",
                  Skills = "VIP қызмет, Премиум техникалар, Жеке көзқарас", ExperienceYears = 16,
                  PhotoUrl = "https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?w=400&h=400&fit=crop&facepad=2" }
        };

        foreach (var masterData in mastersData)
        {
            var existingUser = context.Users.FirstOrDefault(u => u.Email == masterData.Email);
            if (existingUser != null)
            {
                // Update user data
                existingUser.FirstName = masterData.FirstName;
                existingUser.LastName = masterData.LastName;
                existingUser.Phone = masterData.Phone;
                context.Users.Update(existingUser);

                // Update master data
                var existingMaster = context.Masters.FirstOrDefault(m => m.UserId == existingUser.Id);
                if (existingMaster != null)
                {
                    existingMaster.Specialization = masterData.Specialization;
                    existingMaster.Bio = masterData.Bio;
                    existingMaster.Description = masterData.Description;
                    existingMaster.Skills = masterData.Skills;
                    existingMaster.PhotoUrl = masterData.PhotoUrl;
                    existingMaster.ExperienceYears = masterData.ExperienceYears;
                    existingMaster.IsActive = true;
                    context.Masters.Update(existingMaster);
                }
            }
        }
        context.SaveChanges();
        Console.WriteLine("Masters updated successfully!");
        
        // Create reviews for masters if they don't have any
        var updatedMasters = context.Masters.ToList();
        SeedMasterReviews(context, updatedMasters);
    }

    private static void CreateMasters(ApplicationDbContext context)
    {
        Console.WriteLine("Creating masters...");
        
        // Professional barbers
        var mastersData = new[]
        {
            new { FirstName = "Аян", LastName = "Нұрланұлы", Email = "ayan@barbershop.com", Phone = "+77771234568", 
                  Specialization = "Классикалық кесу, Сақал стильдеу", Bio = "Дәстүрлі техникаларды терең түсінетін тәжірибелі шаштараз", 
                  Description = "Классикалық ерлер шаш кесуі мен сақал күтуіне маманданған. Индустрияда 12 жылдан астам.",
                  Skills = "Классикалық кесу, Сақал стильдеу, Дәстүрлі техникалар", ExperienceYears = 12,
                  PhotoUrl = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Мади", LastName = "Ерболов", Email = "madi@barbershop.com", Phone = "+77771234569",
                  Specialization = "Заманауи кесу, Фейд", Bio = "Заманауи шаш кесу трендтерінің маманы", 
                  Description = "Стильді және заманауи келбеттер жасау. Фейд және шығармашылық кесуге маманданған.",
                  Skills = "Фейд, Заманауи кесу, Шығармашылық техникалар", ExperienceYears = 8,
                  PhotoUrl = "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Ерасыл", LastName = "Бекмұханов", Email = "erasyl@barbershop.com", Phone = "+77771234570",
                  Specialization = "Премиум қызметтер, Тік пышақпен қыру", Bio = "Еуропалық көзқараспен премиум-класс шебері", 
                  Description = "Премиум-класс қызметтер көрсету. Ыстық сүлгімен дәстүрлі тік пышақпен қыру.",
                  Skills = "Тік пышақпен қыру, Премиум қызметтер, Еуропалық техникалар", ExperienceYears = 15,
                  PhotoUrl = "https://images.unsplash.com/photo-1519085360753-af0119f7cbe7?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Сабина", LastName = "Амангелді", Email = "sabina@barbershop.com", Phone = "+77771234571",
                  Specialization = "Балалар кесуі, Стильді келбеттер", Bio = "Балалар мен жастармен жұмыс істейтін кәсіби маман", 
                  Description = "Балалар мен жастар шаш кесуіне маманданған. Әрбір клиентке оңай тәсіл табу.",
                  Skills = "Балалар кесуі, Жастар стильдері, Дәлдік", ExperienceYears = 6,
                  PhotoUrl = "https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Данияр", LastName = "Қасымов", Email = "daniyar@barbershop.com", Phone = "+77771234572",
                  Specialization = "Қысқа кесу, Машинамен кесу", Bio = "Жылдам және сапалы шаш кесу шебері", 
                  Description = "Кез келген күрделіліктегі шаш кесулерді жылдам және сапалы орындау. Қысқа кесуге маманданған.",
                  Skills = "Қысқа кесу, Машинамен кесу, Жылдам қызмет", ExperienceYears = 10,
                  PhotoUrl = "https://images.unsplash.com/photo-1539571696357-5a69c17a67c6?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Асылбек", LastName = "Төлегенов", Email = "asylbek@barbershop.com", Phone = "+77771234573",
                  Specialization = "Ұзын шаш, Шаш стильдеу", Bio = "Ұзын шаспен жұмыс істейтін маман", 
                  Description = "Ұзын шаш үшін стильді келбеттер жасау. Кез келген күрделіліктегі стильдеу және кесу.",
                  Skills = "Ұзын шаш, Стильдеу, Күрделі техникалар", ExperienceYears = 9,
                  PhotoUrl = "https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Берик", LastName = "Нұржанов", Email = "berik@barbershop.com", Phone = "+77771234574",
                  Specialization = "Спорттық кесу, Машинамен кесу", Bio = "Спорттық стиль шебері", 
                  Description = "Спорттық кесу мен машинамен кесуге маманданған. Таза және жылдам.",
                  Skills = "Спорттық кесу, Машинамен кесу, Жылдам қызмет", ExperienceYears = 7,
                  PhotoUrl = "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Ерлан", LastName = "Сатбалдиев", Email = "erlan@barbershop.com", Phone = "+77771234575",
                  Specialization = "Эксклюзивті кесу, Арт кесу", Bio = "Бірегей келбеттер жасайтын шығармашылық шебер", 
                  Description = "Эксклюзивті және арт кесулер жасау. Әрбір келбет - бұл өнер туындысы.",
                  Skills = "Эксклюзивті кесу, Арт кесу, Шығармашылық", ExperienceYears = 11,
                  PhotoUrl = "https://images.unsplash.com/photo-1531427186611-ecfd6d936c79?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Нұрлан", LastName = "Құдайбергенов", Email = "nurlan@barbershop.com", Phone = "+77771234576",
                  Specialization = "Классика + Заманауи", Bio = "Классикалық және заманауи трендтерді біріктіру", 
                  Description = "Мінсіз келбет жасау үшін классикалық және заманауи кесу техникаларының ең жақсысын біріктіру.",
                  Skills = "Классика, Заманауи техникалар, Икемділік", ExperienceYears = 13,
                  PhotoUrl = "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Айбек", LastName = "Жәнібеков", Email = "aibek@barbershop.com", Phone = "+77771234577",
                  Specialization = "Сақал және мұрт, Детализация", Bio = "Сақал күту маманы", 
                  Description = "Сақал мен мұртты кесу және стильдеу маманы. Детальдарға назар аудару - менің күшім.",
                  Skills = "Сақал, Мұрт, Детализация, Дәлдік", ExperienceYears = 8,
                  PhotoUrl = "https://images.unsplash.com/photo-1507591064344-4c6ce005b128?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Рүстем", LastName = "Әбілов", Email = "rustem@barbershop.com", Phone = "+77771234578",
                  Specialization = "Жылдам қызмет, Корпоративті стиль", Bio = "Бизнес стилі шебері", 
                  Description = "Бизнес және әдемі келбет жасауға көмектесу. Жылдам және сапалы қызмет.",
                  Skills = "Бизнес стилі, Жылдам қызмет, Дәлдік", ExperienceYears = 9,
                  PhotoUrl = "https://images.unsplash.com/photo-1539571696357-5a69c17a67c6?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Жанболат", LastName = "Қалдыбеков", Email = "zhanbolat@barbershop.com", Phone = "+77771234579",
                  Specialization = "Универсалды кесу, Тәжірибе", Bio = "Үлкен тәжірибесі бар универсалды шебер", 
                  Description = "Әртүрлі кесу техникаларында 14 жылдан астам тәжірибе. Әрбір клиентке универсалды көзқарас.",
                  Skills = "Универсалды техникалар, Тәжірибе, Бейімделу", ExperienceYears = 14,
                  PhotoUrl = "https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Алмаз", LastName = "Темірбеков", Email = "almaz@barbershop.com", Phone = "+77771234580",
                  Specialization = "Жастар кесуі, Трендтер", Bio = "Барлық ағымдағы трендтерді қадағалау", 
                  Description = "Шаштараз әлеміндегі ең соңғы жаңалықтарды үнемі қадағалау. Жастар үшін ең сәнді келбеттер жасау.",
                  Skills = "Жастар кесуі, Трендтер, Заманауилық", ExperienceYears = 5,
                  PhotoUrl = "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=400&h=400&fit=crop&facepad=2" },
            new { FirstName = "Дәурен", LastName = "Мұсаев", Email = "dauren@barbershop.com", Phone = "+77771234581",
                  Specialization = "Премиум кесу, VIP қызмет", Bio = "VIP қызмет шебері", 
                  Description = "Ең жоғары деңгейдегі қызметтер көрсету. Жеке көзқарас және әрбір детальға назар аудару.",
                  Skills = "VIP қызмет, Премиум техникалар, Жеке көзқарас", ExperienceYears = 16,
                  PhotoUrl = "https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?w=400&h=400&fit=crop&facepad=2" }
        };

        var masters = new List<Master>();
        foreach (var masterData in mastersData)
        {
            // Check if user already exists
            var existingUser = context.Users.FirstOrDefault(u => u.Email == masterData.Email);
            User masterUser;
            
            if (existingUser != null)
            {
                masterUser = existingUser;
            }
            else
            {
                masterUser = new User
                {
                    Email = masterData.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("master123"),
                    FirstName = masterData.FirstName,
                    LastName = masterData.LastName,
                    Phone = masterData.Phone,
                    Role = "master",
                    CreatedAt = DateTime.UtcNow
                };
                context.Users.Add(masterUser);
                context.SaveChanges();
            }

            // Check if master already exists
            var existingMaster = context.Masters.FirstOrDefault(m => m.UserId == masterUser.Id);
            Master master;
            
            if (existingMaster != null)
            {
                // Update existing master
                existingMaster.Specialization = masterData.Specialization;
                existingMaster.Bio = masterData.Bio;
                existingMaster.Description = masterData.Description;
                existingMaster.Skills = masterData.Skills;
                existingMaster.PhotoUrl = masterData.PhotoUrl;
                existingMaster.ExperienceYears = masterData.ExperienceYears;
                existingMaster.IsActive = true;
                context.Masters.Update(existingMaster);
                master = existingMaster;
            }
            else
            {
                master = new Master
                {
                    UserId = masterUser.Id,
                    Specialization = masterData.Specialization,
                    Bio = masterData.Bio,
                    Description = masterData.Description,
                    Skills = masterData.Skills,
                    PhotoUrl = masterData.PhotoUrl,
                    ExperienceYears = masterData.ExperienceYears,
                    IsActive = true
                };
                context.Masters.Add(master);
            }
            
            masters.Add(master);
        }
        context.SaveChanges();

        // Create work hours for masters
        var workHours = new List<WorkHours>();
        foreach (var master in masters)
        {
            var existingWorkHours = context.WorkHours.Any(wh => wh.MasterId == master.Id);
            if (!existingWorkHours)
            {
                for (int day = 1; day <= 5; day++) // Monday to Friday
                {
                    workHours.Add(new WorkHours
                    {
                        MasterId = master.Id,
                        DayOfWeek = (DayOfWeek)day,
                        StartTime = new TimeSpan(9, 0, 0),
                        EndTime = new TimeSpan(18, 0, 0),
                        IsWorking = true
                    });
                }
                // Saturday
                workHours.Add(new WorkHours
                {
                    MasterId = master.Id,
                    DayOfWeek = DayOfWeek.Saturday,
                    StartTime = new TimeSpan(10, 0, 0),
                    EndTime = new TimeSpan(16, 0, 0),
                    IsWorking = true
                });
            }
        }
        
        if (workHours.Any())
        {
            context.WorkHours.AddRange(workHours);
            context.SaveChanges();
        }
        
        Console.WriteLine($"Created {masters.Count} masters");
        
        // Assign services to masters
        AssignMasterServices(context);
        
        // Create reviews for masters
        SeedMasterReviews(context, masters);
    }

    private static void SeedServices(ApplicationDbContext context)
    {
        Console.WriteLine("SeedServices: Starting service seeding...");
        
        // Mapping from old English names to new Kazakh names
        var serviceNameMapping = new Dictionary<string, string>
        {
            { "Classic Haircut", "Классикалық шаш кесу" },
            { "Beard Trim", "Сақал кесу" },
            { "Haircut + Beard", "Шаш кесу + Сақал" },
            { "Fade Cut", "Фейд кесу" },
            { "Hot Towel Shave", "Ыстық сүлгімен қыру" },
            { "Buzz Cut", "Машинамен кесу" },
            { "Mustache Trim", "Мұрт кесу" },
            { "Kids Haircut", "Балалар шаш кесуі" },
            { "Art Cut", "Арт кесу" },
            { "Hair Styling", "Шаш стильдеу" }
        };
        
        // Check what services are missing and add only missing ones
        var requiredServices = new Dictionary<string, (string Description, decimal Price, int Duration, string Photo)>
        {
            { "Классикалық шаш кесу", ("Кәсіби стильдеумен дәстүрлі ерлер шаш кесуі", 3500.00m, 30, "https://images.unsplash.com/photo-1503951914875-452162b0f3f1?w=600&h=400&fit=crop") },
            { "Сақал кесу", ("Кәсіби сақал кесу және стильдеу", 2000.00m, 20, "https://images.unsplash.com/photo-1556228578-0d85b1a4d571?w=600&h=400&fit=crop") },
            { "Шаш кесу + Сақал", ("Толық пакет: шаш кесу және сақал күту", 5000.00m, 50, "https://images.unsplash.com/photo-1621605815971-fbc98d665033?w=600&h=400&fit=crop") },
            { "Фейд кесу", ("Тегіс градиентті ауысуымен заманауи шаш кесуі", 4000.00m, 40, "https://images.unsplash.com/photo-1622286342621-4bd786c2447c?w=600&h=400&fit=crop") },
            { "Ыстық сүлгімен қыру", ("Ыстық сүлгімен дәстүрлі тік пышақпен қыру", 3000.00m, 30, "https://images.unsplash.com/photo-1605497788044-5a32c7078486?w=600&h=400&fit=crop") },
            { "Машинамен кесу", ("Кез келген ұзындықтағы машинамен шаш кесуі", 1800.00m, 15, "https://images.unsplash.com/photo-1503951914875-452162b0f3f1?w=600&h=400&fit=crop") },
            { "Мұрт кесу", ("Таза мұрт кесу және стильдеу", 1200.00m, 15, "https://images.unsplash.com/photo-1556228578-0d85b1a4d571?w=600&h=400&fit=crop") },
            { "Балалар шаш кесуі", ("Балаларға арналған кәсіби шаш кесу", 2500.00m, 25, "https://images.unsplash.com/photo-1503454537195-1dcabb73ffb9?w=600&h=400&fit=crop") },
            { "Арт кесу", ("Дизайн немесе үлгісі бар эксклюзивті шаш кесуі", 6500.00m, 60, "https://images.unsplash.com/photo-1621605815971-fbc98d665033?w=600&h=400&fit=crop") },
            { "Шаш стильдеу", ("Кәсіби шаш стильдеу және күту", 2000.00m, 20, "https://images.unsplash.com/photo-1585747860715-2ba37e788b70?w=600&h=400&fit=crop") }
        };

        // First, update old English service names to Kazakh
        var allExistingServices = context.Services.ToList();
        foreach (var service in allExistingServices)
        {
            if (serviceNameMapping.ContainsKey(service.Name))
            {
                var newName = serviceNameMapping[service.Name];
                service.Name = newName;
                if (requiredServices.ContainsKey(newName))
                {
                    var serviceData = requiredServices[newName];
                    service.Description = serviceData.Description;
                    service.Price = serviceData.Price;
                    service.DurationMinutes = serviceData.Duration;
                    service.PhotoUrl = serviceData.Photo;
                }
                service.IsActive = true;
                context.Services.Update(service);
            }
        }
        context.SaveChanges();

        var existingServices = context.Services.ToDictionary(s => s.Name, s => s);
        var servicesToAdd = new List<Service>();

        foreach (var kvp in requiredServices)
        {
            if (!existingServices.ContainsKey(kvp.Key))
            {
                servicesToAdd.Add(new Service
                {
                    Name = kvp.Key,
                    Description = kvp.Value.Description,
                    Price = kvp.Value.Price,
                    DurationMinutes = kvp.Value.Duration,
                    PhotoUrl = kvp.Value.Photo,
                    IsActive = true
                });
            }
            else
            {
                // Update existing service - always update all fields
                var existing = existingServices[kvp.Key];
                existing.Name = kvp.Key;
                existing.Description = kvp.Value.Description;
                existing.Price = kvp.Value.Price;
                existing.DurationMinutes = kvp.Value.Duration;
                existing.PhotoUrl = kvp.Value.Photo;
                existing.IsActive = true;
                context.Services.Update(existing);
            }
        }

        if (servicesToAdd.Any())
        {
            Console.WriteLine($"SeedServices: Adding {servicesToAdd.Count} new services");
            context.Services.AddRange(servicesToAdd);
        }

        context.SaveChanges();
        Console.WriteLine($"SeedServices: Total services in database: {context.Services.Count()}");
    }

    private static void AssignMasterServices(ApplicationDbContext context)
    {
        var masters = context.Masters.ToList();
        var allServices = context.Services.ToList();
        
        if (!masters.Any() || !allServices.Any())
            return;

        // Get existing master-service pairs to avoid duplicates
        var existingPairs = context.MasterServices
            .ToDictionary(ms => (ms.MasterId, ms.ServiceId), ms => true);

        var masterServicesToAdd = new List<Models.MasterService>();

        foreach (var master in masters)
        {
            var classicCut = allServices.FirstOrDefault(s => s.Name.Contains("Классикалық"));
            var beardCut = allServices.FirstOrDefault(s => s.Name.Contains("Сақал") && !s.Name.Contains("+"));
            var comboCut = allServices.FirstOrDefault(s => s.Name.Contains("+"));
            var fadeCut = allServices.FirstOrDefault(s => s.Name.Contains("Фейд"));
            var machine = allServices.FirstOrDefault(s => s.Name.Contains("Машинамен"));
            var kidsCut = allServices.FirstOrDefault(s => s.Name.Contains("Балалар"));
            var artCut = allServices.FirstOrDefault(s => s.Name.Contains("Арт"));
            var mustache = allServices.FirstOrDefault(s => s.Name.Contains("Мұрт"));
            
                if (master.Specialization.Contains("Классика") || master.Specialization.Contains("Сақал"))
                {
                    if (classicCut != null && !existingPairs.ContainsKey((master.Id, classicCut.Id)))
                        masterServicesToAdd.Add(new Models.MasterService { MasterId = master.Id, ServiceId = classicCut.Id });
                    if (beardCut != null && !existingPairs.ContainsKey((master.Id, beardCut.Id)))
                        masterServicesToAdd.Add(new Models.MasterService { MasterId = master.Id, ServiceId = beardCut.Id });
                    if (comboCut != null && !existingPairs.ContainsKey((master.Id, comboCut.Id)))
                        masterServicesToAdd.Add(new Models.MasterService { MasterId = master.Id, ServiceId = comboCut.Id });
                }
                else if (master.Specialization.Contains("Фейд") || master.Specialization.Contains("Заманауи"))
                {
                    if (fadeCut != null && !existingPairs.ContainsKey((master.Id, fadeCut.Id)))
                        masterServicesToAdd.Add(new Models.MasterService { MasterId = master.Id, ServiceId = fadeCut.Id });
                    if (machine != null && !existingPairs.ContainsKey((master.Id, machine.Id)))
                        masterServicesToAdd.Add(new Models.MasterService { MasterId = master.Id, ServiceId = machine.Id });
                    if (classicCut != null && !existingPairs.ContainsKey((master.Id, classicCut.Id)))
                        masterServicesToAdd.Add(new Models.MasterService { MasterId = master.Id, ServiceId = classicCut.Id });
                }
                else if (master.Specialization.Contains("Балалар"))
                {
                    if (kidsCut != null && !existingPairs.ContainsKey((master.Id, kidsCut.Id)))
                        masterServicesToAdd.Add(new Models.MasterService { MasterId = master.Id, ServiceId = kidsCut.Id });
                    if (classicCut != null && !existingPairs.ContainsKey((master.Id, classicCut.Id)))
                        masterServicesToAdd.Add(new Models.MasterService { MasterId = master.Id, ServiceId = classicCut.Id });
                    if (machine != null && !existingPairs.ContainsKey((master.Id, machine.Id)))
                        masterServicesToAdd.Add(new Models.MasterService { MasterId = master.Id, ServiceId = machine.Id });
                }
                else if (master.Specialization.Contains("Арт") || master.Specialization.Contains("Эксклюзивті"))
                {
                    if (artCut != null && !existingPairs.ContainsKey((master.Id, artCut.Id)))
                        masterServicesToAdd.Add(new Models.MasterService { MasterId = master.Id, ServiceId = artCut.Id });
                    if (fadeCut != null && !existingPairs.ContainsKey((master.Id, fadeCut.Id)))
                        masterServicesToAdd.Add(new Models.MasterService { MasterId = master.Id, ServiceId = fadeCut.Id });
                    if (classicCut != null && !existingPairs.ContainsKey((master.Id, classicCut.Id)))
                        masterServicesToAdd.Add(new Models.MasterService { MasterId = master.Id, ServiceId = classicCut.Id });
                }
                else
                {
                    // Default: assign 3 common services
                    if (classicCut != null && !existingPairs.ContainsKey((master.Id, classicCut.Id)))
                        masterServicesToAdd.Add(new Models.MasterService { MasterId = master.Id, ServiceId = classicCut.Id });
                    if (beardCut != null && !existingPairs.ContainsKey((master.Id, beardCut.Id)))
                        masterServicesToAdd.Add(new Models.MasterService { MasterId = master.Id, ServiceId = beardCut.Id });
                    if (comboCut != null && !existingPairs.ContainsKey((master.Id, comboCut.Id)))
                        masterServicesToAdd.Add(new Models.MasterService { MasterId = master.Id, ServiceId = comboCut.Id });
                }
            }
            
            if (masterServicesToAdd.Any())
            {
                context.MasterServices.AddRange(masterServicesToAdd);
                context.SaveChanges();
                Console.WriteLine($"Assigned {masterServicesToAdd.Count} service assignments to masters");
            }
        }

    /// <summary>
    /// Adds up to 'count' client users (client001@test.com ... client{count}@test.com).
    /// Skips emails that already exist. Password for all: client123
    /// </summary>
    private static void SeedExtraClientUsers(ApplicationDbContext context, int count = 100)
    {
        var existingEmails = context.Users.Select(u => u.Email).ToHashSet();
        var firstNames = new[] { "Айдар", "Бекзат", "Ерлан", "Жанар", "Қайрат", "Мәдина", "Нұрлан", "Әсел", "Дархан", "Гүлнар" };
        var lastNames = new[] { "Қасымов", "Нұрланов", "Ерланов", "Жанарова", "Қайратов", "Мәдинова", "Нұрланов", "Әселова", "Дарханов", "Гүлнарова" };
        var added = 0;
        for (int i = 1; i <= count; i++)
        {
            var email = $"client{i:D3}@test.com";
            if (existingEmails.Contains(email))
                continue;
            var user = new User
            {
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("client123"),
                FirstName = firstNames[(i - 1) % firstNames.Length],
                LastName = lastNames[(i - 1) % lastNames.Length],
                Phone = $"+7777{1000000 + i}",
                Role = "client",
                CreatedAt = DateTime.UtcNow
            };
            context.Users.Add(user);
            existingEmails.Add(email);
            added++;
        }
        if (added > 0)
        {
            context.SaveChanges();
            Console.WriteLine($"SeedExtraClientUsers: added {added} new client users (total client*@test.com up to {count}).");
        }
    }
}
