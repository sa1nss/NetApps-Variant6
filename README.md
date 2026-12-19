# .NetApps — варіант 6

Окремі послідовні версії проєкту IoTTelemetryLab на C# і .NET 8. Звіти до ЛР1–4 містяться в каталозі `Reports`.

| Робота | Тема |
| --- | --- |
| [Lab1](Lab1) | Телеметрія датчика витрати води та LINQ |
| [Lab2](Lab2) | Strategy, події та датчик освітленості |
| [Lab3](Lab3) | SQLite, EF Core, міграції та CRUD |
| [Lab4](Lab4) | Асинхронний репозиторій, DI та SQL-запити |
| [Lab5](Lab5) | ASP.NET Core Web API, middleware, DTO та HTTP-маршрути |

## Збирання та запуск

З кореня репозиторію: `dotnet build NetApps.sln`.

Для ЛР1, ЛР3 та ЛР4 перейдіть до `LabN/IoTTelemetryLab` і виконайте `dotnet run -- --demo`. Для ЛР2 використовуйте `dotnet run`. Для ЛР3–5 під час першої збірки потрібен доступ до NuGet.

### ЛР5

```powershell
cd Lab5/IoTTelemetryLab
dotnet restore
dotnet build
dotnet run --no-launch-profile
```

API доступне на `http://localhost:5080`. У другому терміналі в цій самій папці виконайте `python verify.py` або використовуйте `requests.http` у VS Code. Програма автоматично застосовує міграції SQLite. Для експерименту з порядком middleware зупиніть сервер і запустіть `dotnet run --no-launch-profile -- --PingFirst=true`.

Індивідуальні запити: `GET /api/stats/pipes/low?below=5` і `GET /api/devices/pipe-minimum?pipe=25`.
