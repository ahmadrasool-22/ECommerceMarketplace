# ECommerceMarketplace

A fully functional, multi-vendor **E-Commerce Marketplace** built with **ASP.NET Core MVC (.NET 10)** and **SQL Server**.

This is a university graduation project demonstrating:

- ASP.NET Core Identity (authentication & authorization)
- Customer registration / login
- Customer / Seller / Administrator role separation
- Seller request & approval workflow
- Admin category management
- Seller product management (create, edit, soft delete, restore)
- Customer product catalog with search, filter, and sort
- Shopping cart (add, update quantity, remove)
- Checkout with shipping address & delivery notes
- Customer order tracking & order detail views
- Wishlist (add/remove products, move to cart)
- Verified product reviews (only after purchasing)
- Seller order fulfillment management (status progression)
- Admin product oversight (remove / restore)
- Admin order audit (cross-seller breakdown)
- Admin & Seller dashboards with metrics
- Full validation, security hardening, and CSRF protection

---

## Requirements

| Requirement | Version / Notes |
|---|---|
| **.NET SDK** | **10.0** (required — matches `TargetFramework: net10.0`) |
| **SQL Server** | SQL Server 2017+ or SQL Server Express |
| **SQL Server Management Studio** | Optional but recommended for restoring `.bak` |
| **Visual Studio 2022** / VS Code / JetBrains Rider | Optional — any IDE or terminal works |

> **Download .NET 10 SDK**: https://dotnet.microsoft.com/download/dotnet/10.0

---

## Database Setup

### ✅ Option A — Restore from Backup (Recommended)

A complete database backup is included at:

```
Database/ECommerceMarketplaceDb.bak
```

This backup contains the full schema, Identity roles, seeded administrator account, and any existing test data.

**Steps to restore using SQL Server Management Studio (SSMS):**

1. Open SSMS and connect to your SQL Server instance.
2. Right-click **Databases** → **Restore Database…**
3. Select **Device** → click **…** → **Add** → browse to `Database/ECommerceMarketplaceDb.bak`
4. Confirm the destination database name is `ECommerceMarketplaceDb`
5. Click **OK** to restore.

**Steps to restore using `sqlcmd`:**

```sql
-- Replace the path below with the FULL absolute path to the .bak file on your machine
RESTORE DATABASE [ECommerceMarketplaceDb]
FROM DISK = N'C:\path\to\Database\ECommerceMarketplaceDb.bak'
WITH MOVE 'ECommerceMarketplaceDb' TO 'C:\Program Files\Microsoft SQL Server\MSSQL17.SQLEXPRESS\MSSQL\DATA\ECommerceMarketplaceDb.mdf',
     MOVE 'ECommerceMarketplaceDb_log' TO 'C:\Program Files\Microsoft SQL Server\MSSQL17.SQLEXPRESS\MSSQL\DATA\ECommerceMarketplaceDb_log.ldf',
     REPLACE, RECOVERY;
```

> **Note:** Adjust the `MOVE` paths to match your SQL Server data directory.

---

### ⚙️ Option B — Create Database from EF Core Migration

If you prefer to create a fresh empty database (schema only, no existing test data):

```bash
dotnet tool install --global dotnet-ef   # Install EF Core tools if not present
dotnet ef database update
```

This runs the existing **`InitialCreate`** migration and creates all tables. The application will automatically seed:
- The three roles (`Administrator`, `Seller`, `Customer`)
- The default administrator account (see **Test Accounts** below)

> ⚠️ **Important:** Option B creates the database schema but does **NOT** restore existing test products, orders, categories, or customer data. Use Option A to restore full existing data.

---

## Connection String

Open `appsettings.json` and update the `Server=` value to match **your** SQL Server instance:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS01;Database=ECommerceMarketplaceDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

### Common SQL Server instance names

| Instance | Connection String Server value |
|---|---|
| SQL Server Express (default) | `Server=localhost\\SQLEXPRESS` |
| Alternate Express name | `Server=localhost\\SQLEXPRESS01` |
| Local dot notation | `Server=.\\SQLEXPRESS` |
| LocalDB | `Server=(localdb)\\MSSQLLocalDB` |
| Named instance | `Server=MACHINENAME\\INSTANCENAME` |
| Default instance | `Server=localhost` |

---

## Run the Project

```bash
# 1. Restore NuGet packages
dotnet restore

# 2. Build the project
dotnet build

# 3. Run the application
dotnet run
```

The application will start and print something like:

```
Now listening on: http://localhost:5189
Application started. Press Ctrl+C to shut down.
```

Open your browser at **http://localhost:5189**

### Running via Visual Studio

1. Open `ECommerceMarketplace.csproj` or the project folder in Visual Studio 2022.
2. Press **F5** (Debug) or **Ctrl+F5** (without debugger).

---

## Test Accounts

### 🔴 Administrator (Auto-seeded on first run)

> Configured in `appsettings.json` under `AdminSeed`.

| Field | Value |
|---|---|
| **Email** | `admin@example.com` |
| **Password** | `ChangeThisPassword123!` |
| **Role** | `Administrator` |

> ⚠️ **This password is for local university testing only. Do NOT use in production.**

### 🟢 Customer

Any account registered through `/Account/Register` is automatically assigned the **Customer** role.

### 🟡 Seller

A Customer can submit a Seller request via **"Become a Seller"** in the navigation. An Administrator must **Approve** the request through the Admin panel for the Seller role to be granted.

---

## Main Routes

| Route | Description |
|---|---|
| `/` | Home page |
| `/Account/Register` | Customer registration |
| `/Account/Login` | Login |
| `/Store` | Product catalog (search, filter, sort) |
| `/Store/Details/{id}` | Product details + reviews |
| `/Cart` | Shopping cart |
| `/Wishlist` | Customer wishlist |
| `/Order` | Customer order history |
| `/Order/Checkout` | Checkout |
| `/Order/Details/{id}` | Customer order detail |
| `/Product` | Seller — product listings |
| `/Product/Create` | Seller — create product |
| `/Product/Edit/{id}` | Seller — edit product |
| `/SellerDashboard` | Seller dashboard |
| `/SellerOrder` | Seller — customer order fulfillment |
| `/SellerOrder/Details/{id}` | Seller — order detail & status update |
| `/SellerRequest/MyRequest` | Seller request status |
| `/Admin/Dashboard` | Admin dashboard |
| `/Admin/Users` | Admin — user management |
| `/Admin/SellerRequests` | Admin — seller application review |
| `/Admin/Categories` | Admin — category management |
| `/Admin/Products` | Admin — product oversight |
| `/Admin/Orders` | Admin — global order audit |

---

## Testing Checklist

Use this checklist to verify the application is working correctly:

### Customer Flows
- [ ] Register a new customer account at `/Account/Register`
- [ ] Login with the new account at `/Account/Login`
- [ ] Browse the product catalog at `/Store`
- [ ] Search for products by keyword
- [ ] Filter products by category
- [ ] Sort products by price / newest
- [ ] View product details and seller info
- [ ] Add a product to the wishlist
- [ ] Move a product from the wishlist to the cart
- [ ] Add a product to the cart and update quantity
- [ ] Checkout with shipping address details
- [ ] View placed order in `/Order`
- [ ] View order detail with item breakdown
- [ ] Submit a product review after purchasing (verified buyer only)
- [ ] Logout

### Seller Flows
- [ ] Login as a Customer → navigate to **Become a Seller**
- [ ] Submit a seller application (store name, description, reason)
- [ ] Login as Administrator → approve the seller request in `/Admin/SellerRequests`
- [ ] Login back as the approved Seller
- [ ] Access the Seller Dashboard at `/SellerDashboard`
- [ ] Create a new product at `/Product/Create`
- [ ] Edit the product via `/Product/Edit/{id}`
- [ ] View products listing at `/Product`
- [ ] Delete a product (soft delete)
- [ ] View customer orders at `/SellerOrder`
- [ ] Update order status (Pending → Confirmed → Shipped → Delivered)

### Admin Flows
- [ ] Login as Administrator (`admin@example.com`)
- [ ] View Admin Dashboard at `/Admin/Dashboard` — verify metrics
- [ ] View and manage users at `/Admin/Users` (suspend / activate)
- [ ] Review and approve/reject seller requests at `/Admin/SellerRequests`
- [ ] Create a new category at `/Admin/Categories/Create`
- [ ] Edit a category (name, description, active status)
- [ ] View product catalog oversight at `/Admin/Products`
- [ ] Remove an inappropriate product (soft delete)
- [ ] Restore a removed product
- [ ] View all marketplace orders at `/Admin/Orders`
- [ ] Inspect cross-seller order breakdown at order detail

---

## Troubleshooting

### ❌ SQL Server instance name differs
> `A network-related or instance-specific error occurred...`

**Fix:** Open `appsettings.json` and change `Server=localhost\\SQLEXPRESS01` to match your instance. Common alternatives: `localhost\\SQLEXPRESS`, `.\\SQLEXPRESS`, `(localdb)\\MSSQLLocalDB`.

---

### ❌ Database does not exist
> `Cannot open database "ECommerceMarketplaceDb" requested by the login`

**Fix:** Either restore `Database/ECommerceMarketplaceDb.bak` (Option A) or run:
```bash
dotnet ef database update
```

---

### ❌ Login or connection failure
> `Login failed for user ...`

**Fix:** Ensure `Trusted_Connection=True` in the connection string. This uses Windows Authentication. Your Windows user must have access to the SQL Server instance.

---

### ❌ HTTPS / SSL certificate error
> `Your connection is not private`

**Fix:** Trust the ASP.NET Core development certificate:
```bash
dotnet dev-certs https --trust
```

---

### ❌ Port already in use
> `Failed to bind to address http://localhost:5189: address already in use`

**Fix:** Stop any other running instances of the app. Or change the port in `Properties/launchSettings.json`.

---

### ❌ EF Core tools not installed
> `Could not execute because the specified command or file was not found: 'dotnet-ef'`

**Fix:**
```bash
dotnet tool install --global dotnet-ef
```

---

### ❌ .NET SDK version mismatch
> `The current .NET SDK does not support targeting .NET 10.0`

**Fix:** Download and install the **.NET 10 SDK** from https://dotnet.microsoft.com/download/dotnet/10.0

---

## Project Structure

```
ECommerceMarketplace/
├── Areas/Admin/          # Admin area controllers and views
├── Controllers/          # Application controllers
├── Data/                 # DbContext and database seeder
├── Database/             # ECommerceMarketplaceDb.bak (database backup)
├── Interfaces/           # Repository and service interfaces
├── Migrations/           # EF Core migrations (InitialCreate)
├── Models/               # Entity models and enums
├── Properties/           # Launch settings
├── Repositories/         # Data access layer
├── Services/             # Business logic layer
├── Validation/           # Custom model validation attributes
├── ViewModels/           # View-specific data models
├── Views/                # Razor views (CSHTML)
├── wwwroot/              # Static files (CSS, JS, Bootstrap, Bootstrap Icons)
├── appsettings.json      # Application configuration (update connection string here)
├── ECommerceMarketplace.csproj
└── Program.cs            # Application entry point and DI registration
```
