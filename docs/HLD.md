# High-Level Design (HLD) — German Food Cuisine Website

> **Last updated:** March 2026 — reflects cinematic UI, dynamic delivery estimation, 18 dishes, Chef's Picks stepper on Landing Page.

---

## 1. Navigation Flow

```mermaid
flowchart LR
    Start([User opens browser]) --> Landing["/ — Landing Page\nHero · Deals · Chef's Picks · Why Us"]
    Landing --> Menu["/menu — Menu Page\nCategory tabs · Search · Dish cards · Modal"]
    Landing --> Store["/find-store — Find a Store\nText search · Geo / Near Me"]
    Landing --> Feedback["/feedback — Feedback\nStar-rating form · Masked review list"]
    Menu -->|Add to cart| Cart["Cart Drawer\nOffcanvas panel\n+/− steppers · Delivery estimate · Checkout"]
    Cart --> Menu
    Store --> Maps["Google Maps\n(external tab)"]
```

---

## 2. State Management Architecture

```mermaid
flowchart TD
    subgraph ClientState["Blazor WASM — In-Memory State"]
        CS["CartService\n─────────────────\nItems: IReadOnlyList&lt;CartItem&gt;\nTotalItemCount: int\nTotalPrice: decimal\nEstimatedDeliveryRange: (Min,Max,Label)\nOnCartChanged: event Action"]
        GS[GeolocationService\nnavigator.geolocation wrapper]
    end

    subgraph LocalStorage["Browser localStorage"]
        LS[("cart_items\n(JSON array of CartItem)")]
    end

    subgraph ServerState["API — Cosmos DB Persisted"]
        DS[Deals]
        DI[Dishes\n18 total · PrepTimeMinutes per dish]
        ST[Stores]
        FB[Feedback]
    end

    CS <-->|JS Interop\nsaveCart / loadCart| LS
    CS -->|OnCartChanged| NavMenu[NavMenu badge re-render]
    CS -->|OnCartChanged| CartDrawer[CartDrawer re-render\n+ dynamic delivery estimate]
    GS -->|navigator.geolocation| BrowserGeo[Browser Geolocation API]

    MenuPage -->|"GET /api/dishes[?category=]"| DI
    LandingPage -->|GET /api/deals| DS
    LandingPage -->|GET /api/dishes/featured| DI
    FindStorePage -->|"GET /api/stores[?q=]"| ST
    FindStorePage -->|GET /api/stores/nearby| ST
    FeedbackPage -->|GET + POST /api/feedback| FB
```

---

## 3. API Data Flow

```mermaid
sequenceDiagram
    participant B as Blazor Page
    participant AC as Typed API Client
    participant API as Web API Controller
    participant SVC as Service Layer
    participant REPO as CosmosRepository
    participant DB as Cosmos DB Emulator

    B->>AC: GetActiveDealsAsync()
    AC->>API: GET /api/deals
    API->>SVC: GetActiveDealsAsync()
    SVC->>REPO: QueryAsync(sql, parameters)
    REPO->>DB: Execute parameterized Cosmos SQL
    DB-->>REPO: FeedIterator results
    REPO-->>SVC: IEnumerable&lt;Deal&gt;
    SVC-->>API: IEnumerable&lt;DealDto&gt;
    API-->>AC: 200 OK + JSON array
    AC-->>B: List&lt;DealDto&gt;
    B->>B: StateHasChanged() → re-render
```

---

## 4. Cart Delivery Estimation Flow

```mermaid
sequenceDiagram
    participant U as User
    participant DC as DishCard / DishDetailModal
    participant CS as CartService
    participant CD as CartDrawer

    U->>DC: clicks Add / + button
    DC->>CS: AddItemAsync(new Dish { ..., PrepTimeMinutes })
    CS->>CS: Store PrepTimeMinutes in CartItem
    CS->>CS: Recalculate EstimatedDeliveryRange
    Note over CS: kitchenTime = Max(PrepTimeMinutes)<br/>volumeBuffer = (ΣQty / 3) × 2<br/>min = ⌈(kitchen+vol+15)/5⌉×5<br/>max = ⌈(kitchen+vol+20)/5⌉×5<br/>label = Fast / Normal / Busy
    CS->>CS: Persist cart to localStorage
    CS-->>CD: OnCartChanged event
    CD->>CD: Re-render footer with new Min–Max min + badge
```

---

## 5. Page-by-Page Feature Summary

### Landing Page (`/`)

| Feature | Description |
|---|---|
| Cinematic Split Hero | Full-height hero with floating dish image, animated entrance, bold headline, dual CTA buttons |
| Stats Row | Animated counters (dishes, cities, rating, deliveries) |
| Active Deals | Cards with badge ribbon (HOT/NEW/LIMITED), countdown timer, CTA — fetched from `/api/deals` |
| How It Works | 3-step process illustration |
| Chef's Picks | Featured dish cards with inline `−qty+` stepper — fetched from `/api/dishes/featured` |
| Why Choose Us | Static marketing section with icon cards |
| CTA Banner | Bottom call-to-action strip |
| Parallel Loading | Deals and featured dishes load simultaneously via `Task.WhenAll` |

### Menu Page (`/menu`)

| Feature | Description |
|---|---|
| Cinematic Dark Hero | Full-width dark hero banner with category pill navigation |
| Category Pills | Glowing animated pill buttons: All, Soups, Main Course, Sweet, Drinks |
| Live Search | Real-time text filter on dish name, combined with category |
| Per-Category Count | Result count badge next to each category pill |
| Dish Cards | Hover zoom, category colour-accent line, emoji badge, prep time chip, star rating, `−qty+` stepper |
| Dish Detail Modal | Full-bleed hero image, dark gradient overlay, prep time + calories + rating pills, ingredients + allergens pill tags, `−qty+` stepper in footer |
| Cart Integration | `CartService.AddItemAsync` / `RemoveItemAsync` / `UpdateQuantityAsync` |

### Find a Store (`/find-store`)

| Feature | Description |
|---|---|
| Text Search | Filter by city, pincode, or name via `?q=` query param |
| Geolocation "Near Me" | Browser GPS → `/api/stores/nearby?lat=&lon=` → sorted by Haversine distance |
| Store Cards | Address, phone, hours, image, Google Maps "Get Directions" link |
| Distance Badge | km display when geolocation result available |

### Feedback Page (`/feedback`)

| Feature | Description |
|---|---|
| Star Rating Widget | Click to select 1–5 stars; highlighted state |
| Feedback Form | Name, email, category dropdown, comment — `EditForm` with `DataAnnotationsValidator` |
| Client-Side Validation | DataAnnotations validated before submit |
| Submit → API | `POST /api/feedback` |
| Feedback List | Newest first; email masked as `j***@example.com` |

### Cart Drawer (Offcanvas)

| Feature | Description |
|---|---|
| Item List | `CartItemComponent` rows with thumbnail, name, unit price, line total, `−qty+` stepper, remove button |
| Dynamic Delivery Estimate | Live calculated `Min–Max min` range with colour-coded badge (⚡ Fast / 🕐 Normal / 🔥 Busy) |
| Delivery Explanation Bar | Contextual message: *"Kitchen is quick!"* / *"On its way soon"* / *"Large order — worth the wait!"* |
| Free Delivery | Always shown as FREE |
| Place Order | Clears cart, captures confirmed total + estimated time, shows confirmation screen |
| Order Confirmation | Success animation, confirmed order total, confirmed delivery estimate |

---

## 6. Non-Functional Requirements

| Requirement | Approach |
|---|---|
| Performance | Parallel API calls (`Task.WhenAll`) on landing; Bootstrap via CDN reduces JS bundle size |
| UI Responsiveness | Bootstrap 5 responsive grid; cards reflow at tablet/mobile breakpoints |
| Accessibility | `role`, `aria-label`, `aria-live` on interactive elements; keyboard-reachable focus rings |
| Security | CORS allow-list; Cosmos connection string server-side only; email masking on display |
| Cart Persistence | `localStorage` survives page refresh; `PrepTimeMinutes` preserved in serialised JSON |
| Testability | `ICosmosRepository<T>` mock interface; all services injectable; bUnit for components |
| Observability | Swagger/OpenAPI at `/swagger`; `ErrorHandlingMiddleware` → `{ error, status }` JSON |
| Offline Resilience | `ErrorMessage` component + retry button on every async data-fetch |
