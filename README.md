# Temple Crowd Management

ASP.NET Core MVC application for privacy-aware temple crowd insights and visit registration.

## Stack

- .NET 9 (SDK on this machine; retarget to `net8.0` for LTS if needed)
- ASP.NET Core MVC + Razor
- Entity Framework Core + SQL Server
- ASP.NET Core Identity (Admin, User roles)
- Bootstrap 5, Chart.js, Fetch API

## Quick start

```powershell
cd TempleCrowdManagement
dotnet restore
dotnet ef database update
dotnet run
```

Browse to `https://localhost:5xxx` (see launchSettings).

**Seed admin:** `admin@temple.local` / `Admin@12345`

**Admin panel (Admin role only):** `/Admin/Places` and `/Admin/Temples` — add cities/regions first, then temples.

## Architecture

```
Controllers/
  Api/CrowdApiController.cs   # Public headcount + chart (rate limited)
  TemplesController.cs        # Search, details, booking (authorized POST)
Services/
  CrowdAnalyticsService.cs    # Aggregation + privacy masking
  VisitBookingService.cs      # Upsert/cancel with server-side rules
  TempleService.cs
Models/                       # Temple, VisitBooking, ApplicationUser
Data/ApplicationDbContext.cs  # Composite unique index on bookings
```

## Privacy rules

- Headcount &lt; 50: message only — no exact count
- Chart: sub-threshold buckets flattened to `25` (constant mask)
- Max 50 people per user submission (enforced in service + `[Range]`)

## SQL Server connection

1. Copy the example file:
   ```powershell
   copy appsettings.Local.json.example appsettings.Local.json
   ```
2. Edit `appsettings.Local.json` and set **your** server name (this file overrides `appsettings.json` and is not committed to git).

**Windows authentication (recommended on your PC):**
```json
"DefaultConnection": "Server=localhost;Database=TempleCrowdDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

**Named instance (e.g. SQL Express):**
```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=TempleCrowdDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

**SQL login (username/password):**
```json
"DefaultConnection": "Server=YOUR_SERVER;Database=TempleCrowdDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

3. Create/update the database:
   ```powershell
   dotnet ef database update
   ```

The app creates database `TempleCrowdDb` automatically if it does not exist (when your SQL login has permission).
