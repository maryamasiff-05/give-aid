# Give-AID — NGO & Charity Management Website (ASP.NET Core MVC)

Give-AID is a full-stack, role-based NGO & Charity Management platform built with **ASP.NET Core MVC**, **C#**, **Entity Framework Core (Code First)**, **ASP.NET Core Identity**, **Bootstrap 5**, and **Microsoft SQL Server (`GiveAidDB`)**.

---

## Key Features

- **Public Website:** 10-section responsive homepage (Hero, About Give-AID, 8 Causes, Upcoming Programmes, Featured NGOs, Live SQL Server Impact Statistics, Partners, Image Gallery with Lightbox, CTA, Footer), plus Help Centre, About Us (7 editable pages), Registered NGOs, Programmes, Partners, and Contact Us.
- **Role-Based Authentication:** Separate **Member Registration**, **Role-Based Login** (`/Account/Login` with Member/Administrator role tabs), and dedicated **Admin Portal Login** (`/Admin/Login`).
- **User Module (`/Account/Dashboard`):** Member profile, total donations, donation history with printable receipts, joined NGO programmes (with duplicate sign-up prevention), submitted queries & admin replies, invite friends (simulated email saved in SQL Server), and account settings.
- **Simulated Donation Flow (`/Donation/Create`):** Cause selection, preset/custom amounts, donor details, simulated Debit/Credit card validation (card numbers and CVV are never persisted to SQL Server), review & confirm step, unique `TransactionId`, and printable official receipt.
- **Admin Console (`/Admin/Dashboard`):** Protected by `[Authorize(Roles = "Admin")]`. Includes Chart.js analytics, Donation Management & filtering, Causes CRUD + image upload, NGOs CRUD + logo upload, Programmes CRUD + Upcoming/Completed toggle + participant roster, Partners CRUD + logo upload, Registered Members management, Query reply & status management, Gallery CRUD, About Us 7-page CMS, Help Centre FAQ CMS, Contact Us settings & inbox, and Donation Page settings.

---

## Local Development Credentials (Seeded Automatically)

- **Administrator Login (`/Admin/Login` or `/Account/Login` → Administrator tab):**
  - **Email:** `admin@giveaid.org`
  - **Password:** `Admin@123!`
- **Sample Member Login (`/Account/Login` → Member / Donor tab):**
  - **Email:** `sarah.khan@example.com`
  - **Password:** `User@123!`

---

## Database Setup Instructions (SQL Server & SSMS)

1. Open `appsettings.json` and confirm or update the `DefaultConnection` string for your local SQL Server instance:
   - **Visual Studio LocalDB (default):**
     `"Server=(localdb)\\mssqllocaldb;Database=GiveAidDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"`
   - **SQL Server Express / Named Instance (for SSMS):**
     `"Server=localhost\\SQLEXPRESS;Database=GiveAidDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"`
2. Apply Entity Framework Core migrations using **Package Manager Console** in Visual Studio 2022:
   ```powershell
   Update-Database
   ```
   Or using the .NET CLI:
   ```powershell
   dotnet ef database update
   ```
   *(Note: `Program.cs` also executes `context.Database.MigrateAsync()` and `DbInitializer.SeedAsync()` automatically on startup.)*
3. Open **SQL Server Management Studio (SSMS)**, connect to `(localdb)\mssqllocaldb` (or your SQL Server instance), and expand **Databases → GiveAidDB** to inspect all Identity and Give-AID tables.

---

## Running in Visual Studio 2022

1. Open `GiveAid.slnx` (or `GiveAid.csproj`) in **Visual Studio 2022**.
2. Verify `appsettings.json` points to your SQL Server instance.
3. Press **F5** (or **Ctrl+F5**) to build and launch the application in your browser.
