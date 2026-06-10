# LucidPlus — Rental Property Platform

## Overview

LucidPlus is a full-stack rental property management platform with three user roles:

- **Renter** — Browse & filter listings, view on an interactive map, send booking requests
- **Owner** — Create and manage property listings, upload photos, handle booking approvals
- **Admin** — Approve listings, manage users, view platform-wide metrics

---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Backend API | ASP.NET Core 8 Web API |
| Database | SQL Server / LocalDB via Entity Framework Core 8 (Code-First) |
| Authentication | JWT Bearer tokens · BCrypt password hashing |
| Frontend | Vanilla HTML5, CSS3, JavaScript (ES Modules) |
| Map | Leaflet.js |
| Architecture | N-Tier: Controller → Service → EF Core → SQL Server |

The API and frontend are served from the **same port** — no separate frontend server needed.

---

## Instructions to Run

### Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server or LocalDB — LocalDB is included with Visual Studio, or [download standalone](https://aka.ms/sqllocaldb)

### Step 1 — Install EF Core CLI

```powershell
dotnet tool install --global dotnet-ef
```

### Step 2 — Create the database

From the project root folder (`lucidplus/`):

```powershell
dotnet ef database update --project LucidPlus.API/LucidPlus.API.csproj
```

This creates the `LucidPlusDb` database and all tables. Demo data is **seeded automatically** on first startup.

### Step 3 — Run the application

```powershell
.\start.ps1
```

Or manually:

```powershell
dotnet run --project LucidPlus.API/LucidPlus.API.csproj --urls "https://localhost:7001;http://localhost:5001"
```

Open your browser to: **https://localhost:7001**

> If you get an SSL warning on first run: `dotnet dev-certs https --trust`

---

## Demo Accounts

| Role | Email | Password |
|------|-------|----------|
| Admin | admin@lucidplus.com | Admin@123 |
| Owner | owner@lucidplus.com | Owner@123 |
| Renter | renter@lucidplus.com | Renter@123 |

---

## Database Configuration

The connection string is in `LucidPlus.API/appsettings.json`. Default uses LocalDB — no changes needed if LocalDB is installed.

To use **SQL Server Express** instead, update the connection string to:

```
Server=.\SQLEXPRESS;Database=LucidPlusDb;Trusted_Connection=True;TrustServerCertificate=True
```

---

## Project Structure

```
lucidplus/
├── LucidPlus.API/              # ASP.NET Core 8 backend
│   ├── Controllers/            # Auth, Properties, Bookings, Admin endpoints
│   ├── Data/                   # DbContext + automatic data seeder
│   ├── DTOs/                   # Request & response models
│   ├── Migrations/             # EF Core database schema history
│   ├── Models/                 # Entity classes (User, Property, Booking…)
│   ├── Services/               # Business logic layer
│   ├── wwwroot/uploads/        # Uploaded property images
│   ├── appsettings.json        # Connection string & JWT config
│   └── Program.cs              # App entry point & middleware pipeline
│
├── lucidplus-frontend/         # Vanilla HTML/CSS/JS (served by the API)
│   ├── css/                    # Design tokens, components, themes
│   ├── js/api.js               # Centralised API client
│   ├── js/utils.js             # Navbar, toasts, auth guards, theme toggle
│   ├── index.html              # Landing page
│   ├── dashboard-renter.html   # Browse listings + map view
│   ├── dashboard-owner.html    # Manage listings & bookings
│   ├── dashboard-admin.html    # Admin panel
│   ├── add-property.html       # Create / edit listing
│   ├── property-detail.html    # Listing detail & booking
│   └── profile.html            # Account & password settings
│
├── start.ps1                   # One-click launch script
└── LucidPlus.sln
```

---

## Reset the Database

```powershell
dotnet ef database drop --project LucidPlus.API/LucidPlus.API.csproj --force
dotnet ef database update --project LucidPlus.API/LucidPlus.API.csproj
```

Demo data is re-seeded automatically on the next startup.
