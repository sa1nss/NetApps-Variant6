# .NetApps — варіант 6

Окремі послідовні версії проєкту IoTTelemetryLab на C# і .NET 8. Звіти до ЛР1–4 містяться в каталозі `Reports`.

| Робота | Тема |
| --- | --- |
| [Lab1](Lab1) | Телеметрія датчика витрати води та LINQ |
| [Lab2](Lab2) | Strategy, події та датчик освітленості |
| [Lab3](Lab3) | SQLite, EF Core, міграції та CRUD |
| [Lab4](Lab4) | Асинхронний репозиторій, DI та SQL-запити |
| [Lab5](Lab5) | ASP.NET Core Web API, middleware, DTO та HTTP-маршрути |
| [Lab6](Lab6) | JWT, ролі, валідація, логування та ProblemDetails |

## Збирання та запуск

З кореня репозиторію: `dotnet build NetApps.sln`.

Для ЛР1, ЛР3 та ЛР4 перейдіть до `LabN/IoTTelemetryLab` і виконайте `dotnet run -- --demo`. Для ЛР2 використовуйте `dotnet run`. Для ЛР3–6 під час першої збірки потрібен доступ до NuGet.

### ЛР5

```powershell
cd Lab5/IoTTelemetryLab
dotnet restore
dotnet build
dotnet run --no-launch-profile
```

API доступне на `http://localhost:5080`. У другому терміналі в цій самій папці виконайте `python verify.py` або використовуйте `requests.http` у VS Code. Програма автоматично застосовує міграції SQLite. Для експерименту з порядком middleware зупиніть сервер і запустіть `dotnet run --no-launch-profile -- --PingFirst=true`.

Індивідуальні запити: `GET /api/stats/pipes/low?below=5` і `GET /api/devices/pipe-minimum?pipe=25`.

### ЛР6

Зупиніть сервер ЛР5 перед запуском ЛР6, оскільки обидва використовують порт 5080. У PowerShell задайте випадковий локальний ключ JWT:

```powershell
cd Lab6/IoTTelemetryLab
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
$env:Jwt__Key = [Convert]::ToBase64String($bytes)
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet restore
dotnet build
dotnet run --no-launch-profile
```

В іншому терміналі в каталозі ЛР6 запустіть `python verify.py`. Скрипт перевіряє авторизацію, реєстрацію, права доступу, валідацію показань і відповіді ProblemDetails. Демонстраційні облікові записи та HTTP-запити призначені лише для локального навчального запуску. Діагностичний маршрут навмисно генерує помилку HTTP 500 для перевірки її обробки в режимі Development. Ключ JWT не зберігається в репозиторії.
