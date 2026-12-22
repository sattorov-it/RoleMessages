# RoleMessages

Корпоративная система сообщений. .NET 10, ASP.NET Core Web API, EF Core, PostgreSQL, Clean Architecture.

## Запуск локально

1. Секреты (в Git не попадают):

```bash
cd WebApi
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=rolemessages;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet user-secrets set "Jwt:Key" "длинная-случайная-строка-минимум-32-символа"
dotnet user-secrets set "Admin:Phone" "992900000000"
dotnet user-secrets set "Admin:Password" "Admin123!"
cd ..
```

2. Первая миграция (один раз):

```bash
dotnet tool install --global dotnet-ef
dotnet restore
dotnet ef migrations add InitialCreate -p Infrastructure -s WebApi -o Data/Migrations
```

3. Запуск: `dotnet run --project WebApi`. База создаётся сама. Swagger: http://localhost:5027/swagger

## Docker

Сначала сделайте миграцию (шаг 2, секреты из шага 1 тоже нужны), затем скопируйте `.env.example` в `.env`, измените значения и выполните `docker compose up --build`. API: http://localhost:8080/swagger

Вход по номеру телефона и паролю. Email при регистрации необязателен.

## Тестовые пользователи

При запуске в режиме Development создаются (пароль у всех `Test123!`):

| Номер | Роль |
|---|---|
| 992900000001 | Director |
| 992900000002 | Manager |
| 992900000003 | Employee |
| 992900000004 | Employee |

Admin: номер из `Admin:Phone`, пароль из `Admin:Password`.

## Фронтенд (React)

Папка `rolemessages-front`. Сначала запустите бэкенд (`dotnet run --project WebApi`), затем:

```bash
cd rolemessages-front
npm install
npm run dev
```

Открыть: http://localhost:3000 (порт важен, бэкенд разрешает CORS только для него). Адрес бэкенда меняется в `.env` (пример в `.env.example`).

## Тесты

`dotnet test`

## SignalR

Hub: `/hubs/messages?access_token=...`. События: `ReceiveMessage`, `ReceiveNotification`, `MessageRead`.

## Доступ к сообщениям

- Личные и групповые: только отправитель и получатели. Admin не исключение.
- Объявления: все авторизованные.
- В общей ленте посторонний видит только «Конфиденциальное сообщение».

## Что не сделано

- Refresh token (в ТЗ необязателен).
- `UserStatusChanged` (в ТЗ «если функция присутствует»).
- Подтверждение почты и восстановление пароля: отправляется только письмо о регистрации.
