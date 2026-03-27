# 🍺 German Food Cuisine Website

A full-stack online food ordering and discovery website for a German cuisine restaurant chain, built with **ASP.NET Blazor WebAssembly**, **ASP.NET Core Web API**, and **Azure Cosmos DB Emulator**.

> **Current version:** March 2026 — cinematic UI redesign, dynamic cart delivery estimation, 18 seeded dishes, inline `−qty+` steppers on Menu and Landing pages.

---

## ✨ Features at a Glance

| Page | Highlights |
|---|---|
| **Landing Page** (`/`) | Cinematic split hero · animated stats · active deals with countdown timers · Chef's Picks with `−qty+` stepper · Why Us section |
| **Menu** (`/menu`) | Dark cinematic hero · glowing category pills with per-category counts · real-time search · dish cards with hover zoom + prep time chip · full-bleed detail modal |
| **Find a Store** (`/find-store`) | Text search (city / pincode / name) · geolocation "Near Me" + Haversine distance sort · Google Maps link |
| **Feedback** (`/feedback`) | Star-rating click widget · `EditForm` with DataAnnotations validation · masked email display |
| **Cart Drawer** | `−qty+` steppers · **dynamic estimated delivery time** (kitchen max + volume buffer + delivery window) · colour-coded Fast / Normal / Busy badge · order confirmation screen |

---

## 🏗️ Tech Stack

| Layer | Technology | Version |
|---|---|---|
| Frontend | ASP.NET Blazor WebAssembly | .NET 8.0 |
| UI Framework | Bootstrap | 5.3.3 (CDN) |
| Icons | Bootstrap Icons | 1.11.3 (CDN) |
| Backend | ASP.NET Core Web API | .NET 8.0 |
| Database | Azure Cosmos DB Emulator | Latest |
| Cosmos SDK | Microsoft.Azure.Cosmos | 3.47.0 |
| Serialisation | Newtonsoft.Json | 13.0.3 |
| API Docs | Swashbuckle / Swagger | 6.9.0 |
| API Tests | xUnit + Moq + FluentAssertions | 2.5.3 / 4.20.72 / 6.12.2 |
| Component Tests | bUnit | 1.36.0 |

---

## 📋 Prerequisites

| Tool | Min Version | Download |
|---|---|---|
| .NET SDK | **8.0** | https://dotnet.microsoft.com/download |
| Azure Cosmos DB Emulator | Latest | https://aka.ms/cosmosdb-emulator |
| Visual Studio 2022 *(optional)* | 17.8+ | https://visualstudio.microsoft.com |
| VS Code *(optional)* | Latest | https://code.visualstudio.com |
| Git | Any | https://git-scm.com |

---

## 🚀 Setup & Build

### 1. Open the project

```powershell
cd "C:\Users\souchand\OneDrive - Capgemini\Cloud Folder\New folder"
```

### 2. Start Azure Cosmos DB Emulator

Launch from the Windows Start Menu, or run:

```powershell
& "$env:ProgramFiles\Azure Cosmos DB Emulator\CosmosDB.Emulator.exe" /NoExplorer
```

Wait until the tray icon turns **green** (30–60 seconds).

- **Data Explorer:** `https://localhost:8081/_explorer/index.html`
- The API is pre-configured to bypass the emulator's self-signed certificate for local development.

> ⚠️ On first run, `DatabaseSeeder` automatically creates `GermanFoodDb` + `GermanFoodContainer` and upserts all seed data (18 dishes, 3 deals, 4 stores, 3 feedback).

### 3. Restore dependencies

```powershell
dotnet restore
```

### 4. Build the solution

```powershell
dotnet build
```

Expected output: `0 Error(s)` (2 version warnings for bUnit are harmless).

### 5. Run the API

```powershell
Set-Location src\GermanFood.Api
dotnet run --launch-profile https
```

| Endpoint | URL |
|---|---|
| API (HTTPS) | `https://localhost:7001` |
| API (HTTP) | `http://localhost:5001` |
| Swagger UI | `https://localhost:7001/swagger` |

### 6. Run the Blazor Client

Open a **second terminal**:

```powershell
Set-Location src\GermanFood.Client
dotnet run --launch-profile https
```

| Endpoint | URL |
|---|---|
| App (HTTPS) | **`https://localhost:7200`** |
| App (HTTP) | `http://localhost:5200` |

---

## 🧪 Running Tests

```powershell
# All tests (from solution root)
dotnet test

# With code coverage (XPlat)
dotnet test --collect:"XPlat Code Coverage"

# API tests only
dotnet test tests\GermanFood.Api.Tests

# Blazor component tests only
dotnet test tests\GermanFood.Client.Tests

# Verbose output
dotnet test --logger "console;verbosity=normal"
```

### Coverage Report (HTML)

Install the report generator once:

```powershell
dotnet tool install -g dotnet-reportgenerator-globaltool
```

Then generate:

```powershell
dotnet test --collect:"XPlat Code Coverage" --results-directory ./coverage
reportgenerator -reports:"coverage/**/coverage.cobertura.xml" -targetdir:"coverage/report" -reporttypes:Html
# Open coverage/report/index.html in browser
```

### Test Suite Summary

| Suite | Project | Tests | Coverage Area |
|---|---|---|---|
| API Service Tests | `GermanFood.Api.Tests` | 26 | DealService, DishService, StoreService, FeedbackService |
| API Controller Tests | `GermanFood.Api.Tests` | 24 | DealsController, DishesController, StoresController, FeedbackController |
| Blazor Component Tests | `GermanFood.Client.Tests` | 49 | DealCard, DishCard, StoreCard, CartItemComponent, LoadingSpinner, ErrorMessage |
| **Total** | | **99** | |

> Target coverage: **> 90%** across all service and controller classes.

---

## 📁 Project Structure

```
GermanFoodWebsite/
├── src/
│   ├── GermanFood.Shared/              # Shared library — referenced by API and Client
│   │   ├── Enums/
│   │   │   └── DishCategory.cs         # Soups=0, MainCourse=1, Sweet=2, Drinks=3
│   │   ├── Models/
│   │   │   ├── CartItem.cs             # DishId, DishName, Price, Qty, PrepTimeMinutes, LineTotal
│   │   │   ├── Deal.cs
│   │   │   ├── Dish.cs                 # includes PrepTimeMinutes
│   │   │   ├── Feedback.cs
│   │   │   └── Store.cs
│   │   └── DTOs/
│   │       ├── DealDto.cs
│   │       ├── DishDto.cs              # includes PrepTimeMinutes
│   │       ├── FeedbackDto.cs
│   │       ├── StoreDto.cs             # includes DistanceKm (computed)
│   │       └── CreateFeedbackRequest.cs
│   │
│   ├── GermanFood.Api/                 # ASP.NET Core Web API (port 7001)
│   │   ├── Controllers/
│   │   │   ├── DealsController.cs
│   │   │   ├── DishesController.cs
│   │   │   ├── FeedbackController.cs
│   │   │   └── StoresController.cs
│   │   ├── Services/
│   │   │   ├── Interfaces/             # IDealService, IDishService, IStoreService, IFeedbackService
│   │   │   ├── DealService.cs
│   │   │   ├── DishService.cs
│   │   │   ├── FeedbackService.cs      # email masking
│   │   │   └── StoreService.cs         # Haversine distance
│   │   ├── Repositories/
│   │   │   ├── Interfaces/ICosmosRepository.cs
│   │   │   └── CosmosRepository.cs
│   │   ├── Middleware/
│   │   │   └── ErrorHandlingMiddleware.cs  # → { error, status } JSON
│   │   ├── Data/
│   │   │   └── DatabaseSeeder.cs       # upserts 18 dishes + 3 deals + 4 stores + 3 feedback
│   │   ├── appsettings.json            # CosmosDb config, CORS origins
│   │   └── Program.cs
│   │
│   └── GermanFood.Client/              # Blazor WASM SPA (port 7200)
│       ├── Components/
│       │   ├── Cart/
│       │   │   ├── CartDrawer.razor    # dynamic delivery estimate, confirmation screen
│       │   │   └── CartItemComponent.razor
│       │   ├── Deals/
│       │   │   └── DealCard.razor      # countdown timer, badge ribbon
│       │   ├── Layout/
│       │   │   ├── MainLayout.razor
│       │   │   └── NavMenu.razor       # cart badge, JS-interop openOffcanvas
│       │   ├── Menu/
│       │   │   ├── DishCard.razor      # hover zoom, category accent, qty stepper
│       │   │   └── DishDetailModal.razor  # full-bleed hero image, pill tags
│       │   ├── Shared/
│       │   │   ├── LoadingSpinner.razor
│       │   │   └── ErrorMessage.razor
│       │   └── Stores/
│       │       └── StoreCard.razor
│       ├── Pages/
│       │   ├── LandingPage.razor       # /, cinematic redesign, Chef's Picks stepper
│       │   ├── MenuPage.razor          # /menu, dark hero, glowing pills
│       │   ├── FindStorePage.razor     # /find-store
│       │   └── FeedbackPage.razor      # /feedback
│       ├── Services/
│       │   ├── CartService.cs          # EstimatedDeliveryRange computed property
│       │   ├── GeolocationService.cs
│       │   └── ApiClients/             # DealApiClient, DishApiClient, StoreApiClient, FeedbackApiClient
│       └── wwwroot/
│           ├── index.html              # Bootstrap CDN (no SRI), openOffcanvas JS
│           └── appsettings.json        # ApiBaseUrl
│
├── tests/
│   ├── GermanFood.Api.Tests/
│   │   ├── Services/                   # DealServiceTests, DishServiceTests, StoreServiceTests, FeedbackServiceTests
│   │   └── Controllers/                # DealsControllerTests, DishesControllerTests, StoresControllerTests, FeedbackControllerTests
│   └── GermanFood.Client.Tests/
│       └── Components/                 # DealCardTests, DishCardTests, StoreCardTests, CartItemComponentTests, LoadingSpinnerTests, ErrorMessageTests
│
├── docs/
│   ├── ARCHITECTURE.md                 # C4 context, component diagram, tech stack, delivery estimation arch
│   ├── HLD.md                          # Navigation flow, state management, page features, NFRs
│   ├── LLD.md                          # Component tree, sequence diagrams, state machine, class interfaces
│   ├── DATABASE.md                     # ER diagram, partition strategy, document examples, queries
│   └── manual-test-cases.csv           # 58 test cases covering all pages + delivery estimation
│
└── README.md
```

---

## ⚙️ Configuration

### API — `src/GermanFood.Api/appsettings.json`

```json
{
  "CosmosDb": {
    "ConnectionString": "AccountEndpoint=https://localhost:8081/;AccountKey=C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+4QDU5DE2nQ9nDuVTqobD4b8mGGyPMbIZnqyMsEcaGQy67XIw/Jw==",
    "DatabaseName": "GermanFoodDb",
    "ContainerName": "GermanFoodContainer"
  },
  "Cors": {
    "AllowedOrigins": [ "https://localhost:7200", "http://localhost:5200" ]
  }
}
```

### Client — `src/GermanFood.Client/wwwroot/appsettings.json`

```json
{
  "ApiBaseUrl": "https://localhost:7001"
}
```

---

## 📡 API Endpoints

| Method | URL | Description |
|---|---|---|
| `GET` | `/api/deals` | All active deals (within validity window, sorted by expiry ASC) |
| `GET` | `/api/deals/{id}` | Single deal by ID |
| `GET` | `/api/dishes` | All dishes (optional `?category=0`–`3`) |
| `GET` | `/api/dishes/featured` | Featured dishes only |
| `GET` | `/api/dishes/{id}` | Single dish by ID |
| `GET` | `/api/stores` | All stores (optional `?q=city`) |
| `GET` | `/api/stores/nearby` | Stores sorted by distance (`?lat=&lon=`) |
| `GET` | `/api/stores/{id}` | Single store by ID |
| `GET` | `/api/feedback` | All published feedback (newest first, emails masked) |
| `POST` | `/api/feedback` | Submit new feedback |

Full interactive documentation: **`https://localhost:7001/swagger`**

---

## 🛒 Dynamic Delivery Estimation

The cart shows a live estimated delivery time that updates as dishes are added or quantities change:

$$\text{kitchenTime} = \max_i(\text{PrepTimeMinutes}_i)$$

$$\text{volumeBuffer} = \left\lfloor \frac{\sum_i \text{Quantity}_i}{3} \right\rfloor \times 2$$

$$\text{minTime} = \left\lceil \frac{\text{kitchenTime} + \text{volumeBuffer} + 15}{5} \right\rceil \times 5$$

$$\text{maxTime} = \left\lceil \frac{\text{kitchenTime} + \text{volumeBuffer} + 20}{5} \right\rceil \times 5$$

| Label | Condition | Colour |
|---|---|---|
| ⚡ Fast | `maxTime ≤ 30 min` | Green |
| 🕐 Normal | `maxTime ≤ 45 min` | Orange |
| 🔥 Busy | `maxTime > 45 min` | Red |

`PrepTimeMinutes` is captured from the Cosmos DB dish record at add-to-cart time and stored in `CartItem`. It persists in `localStorage` across page refreshes.

---

## 📸 Screenshots

| Screen | Path |
|---|---|
| Landing Page — Hero | `docs/screenshots/landing-hero.png` |
| Landing Page — Chef's Picks | `docs/screenshots/landing-chefs-picks.png` |
| Menu Page — Dark Hero + Pills | `docs/screenshots/menu-hero.png` |
| Menu Page — Dish Cards | `docs/screenshots/menu-cards.png` |
| Dish Detail Modal | `docs/screenshots/dish-modal.png` |
| Cart Drawer — Dynamic Estimate | `docs/screenshots/cart-estimate.png` |
| Cart Drawer — Order Confirmation | `docs/screenshots/cart-confirmation.png` |
| Find a Store Page | `docs/screenshots/find-store.png` |
| Feedback Page | `docs/screenshots/feedback.png` |

> To capture screenshots: run both services, open `https://localhost:7200` in a browser, and save screenshots to `docs/screenshots/`.

---

## 📄 Documentation

| Document | Description |
|---|---|
| [ARCHITECTURE.md](docs/ARCHITECTURE.md) | C4 context diagram, component map, tech stack, delivery estimation architecture, deployment topology |
| [HLD.md](docs/HLD.md) | Navigation flow, state management diagram, API data flow, page feature tables, cart delivery flow, NFRs |
| [LLD.md](docs/LLD.md) | Component tree, sequence diagrams (add-to-cart, feedback, geolocation), cart state machine, class interfaces, formulas |
| [DATABASE.md](docs/DATABASE.md) | ER diagram, partition key strategy, document examples, Cosmos SQL queries, seed data summary, `prepTimeMinutes` explanation |
| [manual-test-cases.csv](docs/manual-test-cases.csv) | 58 manual test cases covering all 4 pages, cart, API, accessibility + delivery estimation |

---

## 🧑‍💻 Assumptions

1. All monetary values are in **Euros (€)**
2. `DishCategory` enum: `0 = Soups`, `1 = MainCourse`, `2 = Sweet`, `3 = Drinks`
3. Feedback emails are masked before display — `anna@example.com` → `a***@example.com`
4. Store distance uses the **Haversine great-circle formula** ($R = 6371\,\text{km}$), rounded to 2 d.p.
5. Cart state is **client-only** — no server session. `localStorage` is the persistence layer.
6. `PrepTimeMinutes` is captured at add-to-cart time (price-freeze pattern) — changing a dish's prep time in Cosmos does not retroactively update existing cart sessions.
7. The app targets **desktop and tablet** viewports primarily; Bootstrap's responsive grid provides basic mobile adaptation.
8. All seed images are served from **Unsplash CDN** — an active internet connection is required to display food images.
9. The Cosmos DB emulator's self-signed certificate is bypassed in development via `HttpClientHandler`. This must **not** be used in production.
10. `DatabaseSeeder` runs on every API startup in Development mode using **upsert**, so restarting the API never loses data but always picks up new seed dishes.

---

## ⚠️ Known Limitations

1. **No authentication or authorisation** — all API endpoints are publicly accessible. Suitable for demo/assessment only.
2. **Cosmos DB Emulator only** — connection string points to local emulator. For production, provide an Azure Cosmos DB account connection string and remove the certificate bypass.
3. **SSL bypass for Cosmos** — `HttpClientHandler` skips certificate validation when connecting to the emulator. Must be removed before production deployment.
4. **Cart is client-only** — cart data lives in `localStorage`. Clearing browser storage or switching browsers empties the cart. No server-side cart or order management.
5. **No order processing backend** — "Place Order" clears the cart and shows a confirmation UI, but no order record is written to the database.
6. **Unsplash CDN dependency** — dish and store images are loaded from `images.unsplash.com`. If the CDN is unreachable (e.g. offline environment), placeholder images are shown.
7. **Bootstrap CDN without SRI** — Bootstrap CSS/JS is loaded without Subresource Integrity hashes (removed because stale hashes caused Bootstrap JS to be blocked by browsers). This makes the app vulnerable to CDN compromise in production; use a pinned local copy for production builds.
8. **No geolocation in some environments** — the "Near Me" button requires browser geolocation permission. HTTPS is required; the feature will silently fail on insecure origins.
9. **Single Cosmos partition per entity type** — `Deal` and `Feedback` use a single partition key (`"deal"` / `"feedback"`). This is fine for a small demo dataset but would become a hot partition at scale.
10. **Delivery estimate uses PrepTimeMinutes = 0 fallback** — dishes seeded without a `prepTimeMinutes` value default to 20 minutes in the estimation formula. All 18 current seed dishes have explicit values set.

---

## 🍺 Features

| Page | Features |
|---|---|
| **Landing Page** (`/`) | Hero banner, active deals with countdown timers, featured dishes, "Why Choose Us" section |
| **Menu** (`/menu`) | Category tabs, live search, dish cards with star ratings, dish detail modal, shopping cart |
| **Find a Store** (`/find-store`) | Text search (city/pincode/name), geolocation "Near Me" button, Google Maps directions |
| **Feedback** (`/feedback`) | Star-rating form, submit feedback, masked email display in feedback list |

---

## 🏗️ Tech Stack

- **.NET 8.0**
- **ASP.NET Blazor WebAssembly** (standalone, port 7200)
- **ASP.NET Core Web API** (port 7001)
- **Azure Cosmos DB Emulator** (port 8081)
- **Bootstrap 5.3.3** + **Bootstrap Icons 1.11.3** (CDN)
- **Microsoft.Azure.Cosmos 3.47.0**
- **xUnit + Moq + FluentAssertions** (API tests)
- **bUnit 1.36.0** (Blazor component tests)

---

## 📋 Prerequisites

| Tool | Min Version | Download |
|---|---|---|
| .NET SDK | 8.0 | https://dotnet.microsoft.com/download |
| Azure Cosmos DB Emulator | Latest | https://aka.ms/cosmosdb-emulator |
| (Optional) Visual Studio | 2022 17.8+ | https://visualstudio.microsoft.com |
| (Optional) VS Code | Latest | https://code.visualstudio.com |

---

## 🚀 Quick Start

### 1. Clone / open the repository

```powershell
cd "C:\path\to\New folder"
```

### 2. Start Azure Cosmos DB Emulator

Launch the emulator from the Start Menu or run:

```powershell
& "${env:ProgramFiles}\Azure Cosmos DB Emulator\CosmosDB.Emulator.exe" /NoExplorer
```

Wait until the emulator tray icon turns green (typically 30–60 seconds).
The Emulator Data Explorer will be available at `https://localhost:8081/_explorer/index.html`.

> **Certificate note:** The emulator uses a self-signed certificate. The API project is pre-configured to bypass certificate validation for local development.

### 3. Run the API

```powershell
Set-Location src\GermanFood.Api
dotnet run
```

The API starts at `https://localhost:7001`.
Swagger UI: `https://localhost:7001/swagger`

On first start, `DatabaseSeeder` automatically creates the `GermanFoodDb` database, `GermanFoodContainer`, and inserts seed data.

### 4. Run the Blazor Client

Open a second terminal:

```powershell
Set-Location src\GermanFood.Client
dotnet run
```

The app opens at `https://localhost:7200`.

---

## 🧪 Running Tests

```powershell
# From solution root
dotnet test

# With code coverage
dotnet test --collect:"XPlat Code Coverage"

# Run only API tests
dotnet test tests\GermanFood.Api.Tests

# Run only client component tests
dotnet test tests\GermanFood.Client.Tests
```

**Current test count: 99 tests — 0 failures**

| Suite | Tests | Coverage Area |
|---|---|---|
| API Service Tests | 26 | DealService, DishService, StoreService, FeedbackService |
| API Controller Tests | 24 | DealsController, DishesController, StoresController, FeedbackController |
| Blazor Component Tests | 49 | DealCard, DishCard, StoreCard, CartItemComponent, LoadingSpinner, ErrorMessage |

---

## 📁 Project Structure

```
GermanFoodWebsite/
├── src/
│   ├── GermanFood.Shared/
│   │   ├── Enums/DishCategory.cs
│   │   ├── Models/           (Deal, Dish, Store, Feedback, CartItem)
│   │   └── DTOs/             (DealDto, DishDto, StoreDto, FeedbackDto, CreateFeedbackRequest)
│   │
│   ├── GermanFood.Api/
│   │   ├── Controllers/      (Deals, Dishes, Stores, Feedback)
│   │   ├── Services/         (implementations + interfaces)
│   │   ├── Repositories/     (ICosmosRepository, CosmosRepository)
│   │   ├── Middleware/        (ErrorHandlingMiddleware)
│   │   ├── Data/              (DatabaseSeeder)
│   │   └── Program.cs
│   │
│   └── GermanFood.Client/
│       ├── Components/
│       │   ├── Cart/          (CartDrawer, CartItemComponent)
│       │   ├── Deals/         (DealCard)
│       │   ├── Layout/        (MainLayout, NavMenu)
│       │   ├── Menu/          (DishCard, DishDetailModal)
│       │   ├── Shared/        (LoadingSpinner, ErrorMessage)
│       │   └── Stores/        (StoreCard)
│       ├── Pages/             (LandingPage, MenuPage, FindStorePage, FeedbackPage)
│       ├── Services/          (CartService, GeolocationService, ApiClients/)
│       └── wwwroot/           (index.html, appsettings.json, js/)
│
├── tests/
│   ├── GermanFood.Api.Tests/
│   │   ├── Services/
│   │   └── Controllers/
│   └── GermanFood.Client.Tests/
│       └── Components/
│
└── docs/
    ├── ARCHITECTURE.md
    ├── HLD.md
    ├── LLD.md
    └── DATABASE.md
```

---

## ⚙️ Configuration

### API — `src/GermanFood.Api/appsettings.json`

```json
{
  "CosmosDb": {
    "ConnectionString": "AccountEndpoint=https://localhost:8081/;AccountKey=...",
    "DatabaseName": "GermanFoodDb",
    "ContainerName": "GermanFoodContainer"
  },
  "Cors": {
    "AllowedOrigins": [ "https://localhost:7200", "http://localhost:5200" ]
  }
}
```

### Client — `src/GermanFood.Client/wwwroot/appsettings.json`

```json
{
  "ApiBaseUrl": "https://localhost:7001"
}
```

---

## 📝 API Endpoints

| Method | URL | Description |
|---|---|---|
| `GET` | `/api/deals` | Get all active deals |
| `GET` | `/api/deals/{id}` | Get single deal by ID |
| `GET` | `/api/dishes` | Get all dishes (optional `?category=0-3`) |
| `GET` | `/api/dishes/featured` | Get featured dishes |
| `GET` | `/api/dishes/{id}` | Get single dish by ID |
| `GET` | `/api/stores` | Search stores (optional `?q=city`) |
| `GET` | `/api/stores/nearby` | Get nearby stores (`?lat=&lon=`) |
| `GET` | `/api/stores/{id}` | Get single store by ID |
| `GET` | `/api/feedback` | Get all feedback |
| `POST` | `/api/feedback` | Submit new feedback |

Full interactive documentation: **`https://localhost:7001/swagger`**

---

## 🐛 Known Limitations

1. **No authentication** — all API endpoints are public. Suitable for demo purposes only.
2. **Cosmos DB Emulator only** — the app is configured for the local emulator. For production, replace the connection string with an Azure Cosmos DB account endpoint.
3. **Cosmos certificate bypass** — `HttpClientHandler` bypasses SSL validation for Cosmos emulator in development. This must be removed for production builds.
4. **Cart is client-only** — cart data is not persisted server-side; it lives in `localStorage`. Clearing browser data clears the cart.
5. **Images use Unsplash CDN** — requires an internet connection to display food images. Placeholders are shown if the CDN is unreachable.

---

## 📄 Documentation

| Document | Description |
|---|---|
| [ARCHITECTURE.md](docs/ARCHITECTURE.md) | C4 context diagram, component diagram, tech stack |
| [HLD.md](docs/HLD.md) | Navigation flow, state management, page feature tables |
| [LLD.md](docs/LLD.md) | Component tree, sequence diagrams, cart state machine, Haversine formula |
| [DATABASE.md](docs/DATABASE.md) | ER diagram, partition key strategy, document examples, key queries |

---

## 🧑‍💻 Development Team Assumptions

- All monetary values are in **Euros (€)**
- Dish `category` enum: `0 = Soups`, `1 = MainCourse`, `2 = Sweet`, `3 = Drinks`
- Feedback email addresses are masked before display (e.g. `j***@example.com`)
- Store distance is calculated using the **Haversine formula** (great-circle distance)
- The app is designed for **desktop and tablet** viewports; mobile support via Bootstrap's responsive grid
