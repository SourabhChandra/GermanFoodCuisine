# Architecture Overview — German Food Cuisine Website

> **Last updated:** March 2026 — reflects cinematic UI redesign, dynamic cart delivery estimation, 18 seeded dishes, and full `PrepTimeMinutes` flow.

---

## C4 Context Diagram

```mermaid
C4Context
    title System Context — German Food Cuisine Website

    Person(user, "End User", "A customer browsing German food deals, menus, stores, and leaving feedback")

    System(blazorApp, "Blazor WASM Frontend", "Single-page application served from browser on port 7200.\nContains cart, delivery estimation, UI components.")
    System(apiApp, "ASP.NET Core Web API", "RESTful backend API on port 7001.\nServes dishes, deals, stores, feedback.")
    System_Ext(cosmos, "Azure Cosmos DB Emulator", "NoSQL document store on port 8081.\nSingle container, 4 entity types.")
    System_Ext(cdn, "Bootstrap / Unsplash CDN", "UI framework assets + food imagery")

    Rel(user, blazorApp, "Browses website", "HTTPS")
    Rel(blazorApp, apiApp, "REST calls (dishes, deals, stores, feedback)", "HTTPS / JSON")
    Rel(apiApp, cosmos, "Reads & writes documents", "Cosmos SDK / TCP")
    Rel(blazorApp, cdn, "Loads Bootstrap CSS/JS + images", "HTTPS")
```

---

## System Component Diagram

```mermaid
flowchart TD
    subgraph Browser["🌐 Browser — Blazor WASM (port 7200)"]
        A[App.razor\nRouter]
        B[LandingPage\n/ ]
        C[MenuPage\n/menu]
        D[FindStorePage\n/find-store]
        E[FeedbackPage\n/feedback]

        subgraph Layout["Layout Shell"]
            NM[NavMenu\ncart badge]
            CD[CartDrawer\noffcanvas + delivery estimate]
        end

        subgraph Services["Client Services"]
            CS[CartService\nestimatedDeliveryRange]
            GS[GeolocationService]
        end

        subgraph APIClients["Typed HTTP Clients"]
            DAC[DealApiClient]
            DIC[DishApiClient]
            SAC[StoreApiClient]
            FAC[FeedbackApiClient]
        end
    end

    subgraph API["🖥️ ASP.NET Core Web API (port 7001)"]
        DC[DealsController]
        DKC[DishesController]
        SC[StoresController]
        FC[FeedbackController]
        EHM[ErrorHandlingMiddleware]

        subgraph SVC["Service Layer"]
            DS[DealService]
            DIS[DishService]
            SS[StoreService\nHaversine formula]
            FS[FeedbackService\nemail masking]
        end

        CR[CosmosRepository\nICosmosRepository&lt;T&gt;]
    end

    subgraph DB["🗄️ Azure Cosmos DB Emulator (port 8081)"]
        GFC[GermanFoodContainer\npartitionKey: /partitionKey\n18 dishes · 3 deals · 4 stores · 3 feedback]
    end

    A --> B & C & D & E
    B --> DAC & DIC
    C --> DIC
    D --> SAC & GS
    E --> FAC
    NM & CD --> CS
    CS -->|OnCartChanged event| NM
    CS -->|OnCartChanged event| CD
    DAC --> DC
    DIC --> DKC
    SAC --> SC
    FAC --> FC
    DC & DKC & SC & FC --> EHM
    DC --> DS --> CR
    DKC --> DIS --> CR
    SC --> SS --> CR
    FC --> FS --> CR
    CR -->|Azure.Cosmos SDK| GFC
```

---

## Technology Stack

| Layer | Technology | Version |
|---|---|---|
| Frontend | ASP.NET Blazor WebAssembly | .NET 8.0 |
| UI Framework | Bootstrap | 5.3.3 (CDN, no SRI) |
| Icons | Bootstrap Icons | 1.11.3 (CDN) |
| Backend | ASP.NET Core Web API | .NET 8.0 |
| Database | Azure Cosmos DB Emulator | Latest |
| Cosmos SDK | Microsoft.Azure.Cosmos | 3.47.0 |
| Serialization | Newtonsoft.Json | 13.0.3 |
| API Docs | Swashbuckle / Swagger | 6.9.0 |
| API Tests | xUnit + Moq + FluentAssertions | 2.5.3 / 4.20.72 / 6.12.2 |
| Component Tests | bUnit | 1.36.0 |

> **Note:** Bootstrap is loaded via CDN **without** `integrity` / `crossorigin` attributes. SRI hashes were removed because Bootstrap JS failed to initialise when the hash was present (browser blocked the script). This is acceptable for a local-emulator demo.

---

## Project Structure

```
GermanFoodWebsite/
├── src/
│   ├── GermanFood.Shared/          # DTOs, Models, Enums — referenced by both API and Client
│   │   ├── Enums/DishCategory.cs
│   │   ├── Models/                 # Deal, Dish, Store, Feedback, CartItem
│   │   └── DTOs/                   # DealDto, DishDto, StoreDto, FeedbackDto, CreateFeedbackRequest
│   │
│   ├── GermanFood.Api/             # ASP.NET Core Web API backend
│   │   ├── Controllers/            # DealsController, DishesController, StoresController, FeedbackController
│   │   ├── Services/               # DealService, DishService, StoreService, FeedbackService + interfaces
│   │   ├── Repositories/           # ICosmosRepository<T>, CosmosRepository<T>
│   │   ├── Middleware/             # ErrorHandlingMiddleware → consistent JSON error shape
│   │   ├── Data/                   # DatabaseSeeder → upserts 18 dishes, 3 deals, 4 stores, 3 feedback
│   │   └── Program.cs
│   │
│   └── GermanFood.Client/          # Blazor WebAssembly SPA
│       ├── Components/
│       │   ├── Cart/               # CartDrawer (offcanvas + dynamic delivery estimate), CartItemComponent
│       │   ├── Deals/              # DealCard (countdown timer, badge ribbon)
│       │   ├── Layout/             # MainLayout, NavMenu (cart badge, JS-interop offcanvas open)
│       │   ├── Menu/               # DishCard (hover zoom, qty stepper), DishDetailModal (full-bleed hero)
│       │   ├── Shared/             # LoadingSpinner, ErrorMessage
│       │   └── Stores/             # StoreCard
│       ├── Pages/                  # LandingPage, MenuPage, FindStorePage, FeedbackPage
│       ├── Services/               # CartService (delivery estimate), GeolocationService, ApiClients/
│       └── wwwroot/                # index.html (Bootstrap CDN, openOffcanvas JS), appsettings.json
│
├── tests/
│   ├── GermanFood.Api.Tests/       # xUnit — 50 tests (26 service + 24 controller)
│   └── GermanFood.Client.Tests/    # bUnit — 49 component tests
│
├── docs/
│   ├── ARCHITECTURE.md
│   ├── HLD.md
│   ├── LLD.md
│   ├── DATABASE.md
│   └── manual-test-cases.csv
│
└── README.md
```

---

## Key Design Decisions

| Decision | Choice | Rationale |
|---|---|---|
| Single Cosmos container | `GermanFoodContainer` | Simplifies emulator setup; `type` field discriminates entity kinds |
| Partition key | `/partitionKey` | Per-entity values enable efficient single-partition queries |
| Cart state | Client-side `localStorage` only | Eliminates server sessions; cart survives page refresh |
| Delivery time estimation | Computed in `CartService` | Kitchen max-time + volume buffer + delivery window; no API round-trip needed |
| CORS policy | Explicit origin allow-list | Prevents unintended cross-origin access |
| Typed HTTP clients | `IHttpClientFactory` typed clients | DI-managed base URL, disposal, and mock-ability |
| Middleware error shape | `ErrorHandlingMiddleware` | All unhandled exceptions map to `{ error, status }` JSON — uniform for client |
| Bootstrap JS interop | `window.openOffcanvas(id)` with retry loop | Blazor's DOM diffing deregisters Bootstrap's MutationObserver; explicit JS call is reliable |

---

## Delivery-Time Estimation Architecture

The cart's estimated delivery time is computed **entirely client-side** inside `CartService`, requiring zero extra API calls:

```
Input:  CartItem[].PrepTimeMinutes  (captured from Dish.PrepTimeMinutes at add-time)
        CartItem[].Quantity

Formula:
  kitchenTime  = Max(PrepTimeMinutes across all items)        // parallel kitchen cooking
  totalItems   = Sum(Quantity)
  volumeBuffer = ⌊totalItems / 3⌋ × 2                        // +2 min per 3 items
  minTime      = ⌈(kitchenTime + volumeBuffer + 15) / 5⌉ × 5 // rounded up to nearest 5
  maxTime      = ⌈(kitchenTime + volumeBuffer + 20) / 5⌉ × 5

  label = "Fast"   if maxTime ≤ 30 min
        = "Normal" if maxTime ≤ 45 min
        = "Busy"   if maxTime > 45 min

Output: (Min: int, Max: int, Label: string)
```

The `PrepTimeMinutes` value travels: `Dish (Cosmos)` → `DishDto` → `new Dish {}` in DishCard / DishDetailModal / LandingPage → `CartItem.PrepTimeMinutes` (stored at add-time) → `CartService.EstimatedDeliveryRange`.

---

## Deployment Topology (Local Development)

```
Browser
  └── https://localhost:7200   ← dotnet run (GermanFood.Client)
        │
        └── https://localhost:7001   ← dotnet run (GermanFood.Api)
              │
              └── https://localhost:8081   ← Azure Cosmos DB Emulator
```

For **production deployment**, replace:
- Cosmos connection string → Azure Cosmos DB account endpoint + key (or Managed Identity)
- Remove `HttpClientHandler` SSL bypass in `CosmosRepository`
- Add CDN / Azure Static Web Apps for the Blazor WASM output
- Configure CORS `AllowedOrigins` to production domain
