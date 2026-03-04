# 📁 Структура проекта

```
Barber Shop/
│
├── backend/                          # Backend API (ASP.NET Core 8)
│   └── BarberShop.API/
│       ├── Controllers/              # API контроллеры
│       │   ├── AuthController.cs     # Авторизация (login, register, refresh)
│       │   ├── BookingsController.cs # Управление записями
│       │   ├── MastersController.cs  # Управление мастерами
│       │   ├── ServicesController.cs # Управление услугами
│       │   ├── UsersController.cs    # Профиль пользователя
│       │   └── WorkHoursController.cs # Рабочие часы
│       │
│       ├── Services/                 # Бизнес-логика
│       │   ├── AuthService.cs        # Сервис авторизации
│       │   ├── BookingService.cs     # Сервис записей
│       │   ├── MasterService.cs      # Сервис мастеров
│       │   └── ServiceService.cs     # Сервис услуг
│       │
│       ├── Repositories/             # Доступ к данным
│       │   ├── BookingRepository.cs
│       │   ├── MasterRepository.cs
│       │   ├── ServiceRepository.cs
│       │   ├── UserRepository.cs
│       │   └── WorkHoursRepository.cs
│       │
│       ├── Models/                   # Модели данных
│       │   ├── User.cs
│       │   ├── Master.cs
│       │   ├── Service.cs
│       │   ├── Booking.cs
│       │   ├── WorkHours.cs
│       │   ├── WorkException.cs
│       │   ├── Review.cs
│       │   └── Payment.cs
│       │
│       ├── DTOs/                     # Data Transfer Objects
│       │   ├── AuthDTO.cs
│       │   ├── UserDTO.cs
│       │   ├── ServiceDTO.cs
│       │   ├── MasterDTO.cs
│       │   ├── BookingDTO.cs
│       │   └── WorkHoursDTO.cs
│       │
│       ├── Data/                     # Контекст БД и начальные данные
│       │   ├── ApplicationDbContext.cs
│       │   └── SeedData.cs
│       │
│       ├── Mappings/                 # AutoMapper профили
│       │   └── MappingProfile.cs
│       │
│       ├── Program.cs                # Точка входа приложения
│       ├── appsettings.json          # Конфигурация
│       ├── BarberShop.API.csproj    # Файл проекта
│       └── Dockerfile               # Docker образ для backend
│
├── frontend/                         # Frontend (HTML/CSS/JavaScript)
│   ├── css/
│   │   └── style.css                # Стили приложения
│   │
│   ├── js/
│   │   ├── api.js                   # API клиент
│   │   ├── auth.js                  # Управление авторизацией
│   │   ├── index.js                 # Главная страница
│   │   ├── services.js              # Страница услуг
│   │   ├── masters.js               # Страница мастеров
│   │   ├── booking.js               # Страница записи
│   │   ├── profile.js               # Личный кабинет
│   │   └── admin.js                 # Админ панель
│   │
│   ├── index.html                   # Главная страница
│   ├── services.html                # Страница услуг
│   ├── masters.html                 # Страница мастеров
│   ├── booking.html                 # Страница записи
│   ├── contacts.html                # Контакты
│   ├── login.html                   # Вход/Регистрация
│   ├── profile.html                 # Личный кабинет
│   ├── admin.html                   # Админ панель
│   ├── start-server.bat             # Скрипт запуска (Windows)
│   └── start-server.sh              # Скрипт запуска (Linux/Mac)
│
├── docker-compose.yml               # Docker Compose конфигурация
├── Dockerfile                       # (используется в docker-compose)
├── start.bat                        # Скрипт запуска всего проекта (Windows)
├── start.sh                         # Скрипт запуска всего проекта (Linux/Mac)
├── .gitignore                       # Игнорируемые файлы Git
├── README.md                        # Основная документация
├── QUICKSTART.md                    # Быстрый старт
└── PROJECT_STRUCTURE.md             # Этот файл
```

## 🗄️ База данных

### Таблицы:
- **Users** - Пользователи (клиенты, мастера, админы)
- **Masters** - Мастера
- **Services** - Услуги
- **Bookings** - Записи
- **WorkHours** - Рабочие часы мастеров
- **WorkExceptions** - Исключения в расписании
- **Reviews** - Отзывы
- **Payments** - Платежи

### Связи:
- User 1:1 Master (для мастеров)
- Booking N:1 User (клиент)
- Booking N:1 Master
- Booking N:1 Service
- WorkHours N:1 Master
- Review 1:1 Booking
- Payment 1:1 Booking

## 🔐 Роли пользователей

1. **client** - Клиент (по умолчанию при регистрации)
2. **master** - Мастер
3. **admin** - Администратор

## 📡 API Endpoints

### Публичные:
- `GET /api/services` - Список услуг
- `GET /api/services/{id}` - Услуга по ID
- `GET /api/masters` - Список мастеров
- `GET /api/masters/{id}` - Мастер по ID
- `GET /api/bookings/masters/{masterId}/slots` - Доступные слоты
- `POST /api/auth/register` - Регистрация
- `POST /api/auth/login` - Вход

### Требуют авторизации:
- `GET /api/users/me` - Текущий пользователь
- `POST /api/bookings` - Создать запись
- `GET /api/bookings/my` - Мои записи
- `DELETE /api/bookings/{id}` - Отменить запись

### Требуют роль admin:
- `POST /api/services` - Создать услугу
- `PUT /api/services/{id}` - Обновить услугу
- `DELETE /api/services/{id}` - Удалить услугу
- `POST /api/masters` - Создать мастера
- `PUT /api/masters/{id}` - Обновить мастера
- `DELETE /api/masters/{id}` - Удалить мастера
- `POST /api/workhours` - Создать рабочие часы
- `PUT /api/workhours/{id}` - Обновить рабочие часы
- `DELETE /api/workhours/{id}` - Удалить рабочие часы

### Требуют роль master или admin:
- `GET /api/bookings/masters/{masterId}` - Записи мастера
- `PUT /api/bookings/{id}/status` - Обновить статус записи

## 🎨 Frontend страницы

1. **index.html** - Главная страница с превью услуг
2. **services.html** - Полный список услуг
3. **masters.html** - Список мастеров
4. **booking.html** - Форма записи (4 шага)
5. **contacts.html** - Контактная информация
6. **login.html** - Вход и регистрация
7. **profile.html** - Личный кабинет с историей записей
8. **admin.html** - Админ панель (CRUD услуг и мастеров)

## 🚀 Запуск

См. файл `QUICKSTART.md` для подробных инструкций.











