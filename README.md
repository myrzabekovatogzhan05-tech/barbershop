# Barber Shop - Веб-сайт для барбер-шопа

Полнофункциональный веб-сайт для управления барбер-шопом с современным дизайном и полным набором функций.

## 🚀 Технологии

- **Frontend**: HTML, CSS, JavaScript (Vanilla)
- **Backend**: ASP.NET Core 8 Web API
- **База данных**: PostgreSQL
- **ORM**: Entity Framework Core
- **Авторизация**: JWT (Access + Refresh tokens)
- **Документация API**: Swagger

## 📋 Функциональность

### Гостевые страницы
- ✅ Главная страница
- ✅ Страница услуг
- ✅ Страница мастеров
- ✅ Страница записи (календарь + выбор времени)
- ✅ Контакты

### Пользовательская зона
- ✅ Регистрация/Логин
- ✅ Личный кабинет пользователя
- ✅ История записей
- ✅ Отмена записи

### Модуль мастеров
- ✅ Кабинет мастера
- ✅ Просмотр расписания
- ✅ Просмотр записей на день
- ✅ Отметка выполненных услуг

### Админ-панель
- ✅ CRUD услуг
- ✅ CRUD мастеров
- ✅ Управление расписанием
- ✅ Просмотр статистики записей

## 🛠️ Установка и запуск

### Вариант 1: Docker Compose (Рекомендуется)

1. Убедитесь, что у вас установлены Docker и Docker Compose

2. Запустите проект:
```bash
docker compose up --build
```

3. Backend API будет доступен по адресу: `http://localhost:5000`
4. Frontend файлы находятся в папке `frontend/` - откройте `index.html` в браузере

### Вариант 2: Локальный запуск

#### Backend

1. Установите .NET 8 SDK
2. Установите PostgreSQL
3. Создайте базу данных:
```sql
CREATE DATABASE barbershop;
```

4. Обновите строку подключения в `appsettings.json`

5. Запустите проект:
```bash
cd backend/BarberShop.API
dotnet restore
dotnet run
```

#### Frontend

**Важно:** Frontend должен запускаться через HTTP сервер, а не открываться напрямую через `file://` из-за CORS политики.

1. Используйте один из способов:

**Вариант A: Python**
```bash
cd frontend
python -m http.server 8000
# или на Windows
start-server.bat
```

**Вариант B: Node.js**
```bash
cd frontend
npx serve
# или
npx http-server
```

**Вариант C: PHP**
```bash
cd frontend
php -S localhost:8000
```

2. Откройте браузер и перейдите по адресу `http://localhost:8000`

## 🔐 Учетные данные по умолчанию

После первого запуска создаются тестовые пользователи:

**Администратор:**
- Email: `admin@barbershop.com`
- Пароль: `admin123`

**Мастера:**
- Email: `master1@barbershop.com`
- Пароль: `master123`

- Email: `master2@barbershop.com`
- Пароль: `master123`

## 📚 API Endpoints

### Авторизация
- `POST /api/auth/register` - Регистрация
- `POST /api/auth/login` - Вход
- `POST /api/auth/refresh` - Обновление токена

### Услуги
- `GET /api/services` - Получить все услуги
- `GET /api/services/{id}` - Получить услугу
- `POST /api/services` - Создать услугу (admin)
- `PUT /api/services/{id}` - Обновить услугу (admin)
- `DELETE /api/services/{id}` - Удалить услугу (admin)

### Мастера
- `GET /api/masters` - Получить всех мастеров
- `GET /api/masters/{id}` - Получить мастера
- `POST /api/masters` - Создать мастера (admin)
- `PUT /api/masters/{id}` - Обновить мастера (admin/master)
- `DELETE /api/masters/{id}` - Удалить мастера (admin)

### Записи
- `GET /api/bookings/masters/{masterId}/slots` - Получить доступные слоты
- `POST /api/bookings` - Создать запись
- `GET /api/bookings/my` - Мои записи
- `GET /api/bookings/masters/{masterId}` - Записи мастера
- `PUT /api/bookings/{id}/status` - Обновить статус записи (master/admin)
- `DELETE /api/bookings/{id}` - Отменить запись

### Пользователи
- `GET /api/users/me` - Текущий пользователь

### Рабочие часы
- `GET /api/workhours/masters/{masterId}` - Рабочие часы мастера
- `POST /api/workhours` - Создать рабочие часы (admin)
- `PUT /api/workhours/{id}` - Обновить рабочие часы (admin)
- `DELETE /api/workhours/{id}` - Удалить рабочие часы (admin)

## 📖 Swagger документация

После запуска backend, Swagger UI доступен по адресу:
`http://localhost:5000/swagger`

## 🎨 Дизайн

Современный минималистичный дизайн в стиле барбер-шопа:
- Темная цветовая схема (черный, графитовый)
- Золотые/бронзовые акценты
- Адаптивный дизайн для всех устройств

## 📝 Структура проекта

```
Barber Shop/
├── backend/
│   └── BarberShop.API/
│       ├── Controllers/
│       ├── Services/
│       ├── Repositories/
│       ├── Models/
│       ├── DTOs/
│       ├── Data/
│       └── Mappings/
├── frontend/
│   ├── css/
│   ├── js/
│   └── *.html
├── docker-compose.yml
└── README.md
```

## 🔧 Настройка

### Изменение портов

В `docker-compose.yml` измените порты:
```yaml
ports:
  - "5000:8080"  # Измените 5000 на нужный порт
```

### Изменение строки подключения

В `appsettings.json` или через переменные окружения:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=barbershop;Username=postgres;Password=postgres"
  }
}
```

## 📄 Лицензия

Этот проект создан в образовательных целях.

## 🤝 Поддержка

При возникновении проблем проверьте:
1. Запущены ли контейнеры Docker
2. Доступна ли база данных PostgreSQL
3. Правильно ли настроены CORS в backend
4. Открыт ли файл frontend через HTTP сервер (не file://)

