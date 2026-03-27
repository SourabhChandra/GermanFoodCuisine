# Low-Level Design (LLD) — German Food Cuisine Website

> **Last updated:** March 2026 — reflects `CartItem.PrepTimeMinutes`, `CartService.EstimatedDeliveryRange`, redesigned CartDrawer with live delivery estimate, and updated component tree.

---

## 1. Component Tree

```mermaid
---
id: 7d96cd42-58c8-48a2-8aa5-5599933b9648
---
flowchart TD
    App["App.razor\nRouter"] --> ML[MainLayout]
    ML --> NM["NavMenu\ncart badge · openOffcanvas JS"]
    ML --> CD["CartDrawer\nOffcanvas · dynamic delivery estimate"]
    ML --> Pages

    Pages --> LP[LandingPage /]
    Pages --> MP[MenuPage /menu]
    Pages --> FSP[FindStorePage /find-store]
    Pages --> FBP[FeedbackPage /feedback]

    LP --> DC["DealCard × 3\ncountdown timer · badge ribbon"]
    LP --> DishCL["DishCard × N\nChef's Picks − qty + stepper"]
    LP --> LS1[LoadingSpinner]
    LP --> EM1[ErrorMessage]

    MP --> DishCM["DishCard × N\nhover zoom · category accent · prep time"]
    MP --> DDM["DishDetailModal\nfull-bleed hero · pills · − qty +"]
    MP --> LS2[LoadingSpinner]
    MP --> EM2[ErrorMessage]

    FSP --> SC["StoreCard × N\ndistance badge · Maps link"]
    FSP --> LS3[LoadingSpinner]
    FSP --> EM3[ErrorMessage]

    FBP --> LS4[LoadingSpinner]
    FBP --> EM4[ErrorMessage]

    CD --> CIC["CartItemComponent × N\nqty stepper · remove button"]
```

---

## 2. Add-to-Cart Sequence (with PrepTimeMinutes)

```mermaid
sequenceDiagram
    participant User
    participant DishCard
    participant CartService
    participant JSInterop
    participant LocalStorage

    User->>DishCard: clicks Add / + button
    DishCard->>DishCard: build new Dish { Id, Name, ImageUrl, Price, PrepTimeMinutes }
    DishCard->>CartService: AddItemAsync(dish)
    CartService->>CartService: find existing by DishId
    alt Already in cart
        CartService->>CartService: existing.Quantity++
    else New item
        CartService->>CartService: _items.Add(new CartItem { ..., PrepTimeMinutes = dish.PrepTimeMinutes })
    end
    CartService->>CartService: Recompute EstimatedDeliveryRange
    CartService->>JSInterop: eval("localStorage.setItem('cart_items', ...)")
    JSInterop->>LocalStorage: persist JSON
    CartService->>CartService: OnCartChanged.Invoke()
    CartService-->>NavMenu: re-render badge count
    CartService-->>CartDrawer: re-render item list + delivery estimate
```

---

## 3. EstimatedDeliveryRange Computation

```mermaid
flowchart TD
    A([CartService.EstimatedDeliveryRange called]) --> B{_items.Any?}
    B -->|No| C[Return 25–35 min, label=Normal]
    B -->|Yes| D["kitchenTime = Max(item.PrepTimeMinutes)\nfallback 20 if PrepTimeMinutes = 0"]
    D --> E["totalItems = Sum(item.Quantity)"]
    E --> F["volumeBuffer = ⌊totalItems / 3⌋ × 2"]
    F --> G["rawMin = kitchenTime + volumeBuffer + 15\nrawMax = kitchenTime + volumeBuffer + 20"]
    G --> H["minTime = ⌈rawMin / 5⌉ × 5\nmaxTime = ⌈rawMax / 5⌉ × 5"]
    H --> I{maxTime?}
    I -->|≤ 30| J["label = Fast ⚡"]
    I -->|≤ 45| K["label = Normal 🕐"]
    I -->|> 45| L["label = Busy 🔥"]
    J & K & L --> M([Return Min, Max, label])
```

**Example:**
- Cart: 1× Wiener Schnitzel (PrepTime=20 min, qty=1) + 2× Lentil Soup (PrepTime=30 min, qty=2)
- `kitchenTime = max(20, 30) = 30`, `totalItems = 3`, `volumeBuffer = 1×2 = 2`
- `rawMin = 30+2+15 = 47` → `minTime = ⌈47/5⌉×5 = 50`
- `rawMax = 30+2+20 = 52` → `maxTime = ⌈52/5⌉×5 = 55`
- Result: **50–55 min, Busy 🔥**

---

## 4. Feedback Submit Sequence

```mermaid
---
id: 18703632-97d5-496b-a554-a08aca57bde6
---
sequenceDiagram
    participant User
    participant FeedbackPage
    participant FeedbackApiClient
    participant FeedbackController
    participant FeedbackService
    participant CosmosRepository
    participant CosmosDB

    User->>FeedbackPage: fills form + clicks Submit
    FeedbackPage->>FeedbackPage: EditForm validates DataAnnotations
    alt Validation fails
        FeedbackPage-->>User: shows validation errors inline
    else Validation passes
        FeedbackPage->>FeedbackApiClient: SubmitAsync(CreateFeedbackRequest)
        FeedbackApiClient->>FeedbackController: POST /api/feedback (JSON)
        FeedbackController->>FeedbackService: CreateAsync(request)
        FeedbackService->>FeedbackService: Map → Feedback model\nSet Id (GUID), PartitionKey="feedback"\nSet SubmittedAt = DateTime.UtcNow
        FeedbackService->>CosmosRepository: UpsertAsync(feedback)
        CosmosRepository->>CosmosDB: container.UpsertItemAsync()
        CosmosDB-->>CosmosRepository: ItemResponse
        CosmosRepository-->>FeedbackService: saved Feedback
        FeedbackService->>FeedbackService: MaskEmail(email)
        FeedbackService-->>FeedbackController: FeedbackDto (masked email)
        FeedbackController-->>FeedbackApiClient: 201 Created + FeedbackDto
        FeedbackApiClient-->>FeedbackPage: success
        FeedbackPage->>FeedbackPage: reset form; reload list
        FeedbackPage-->>User: shows success message
    end
```

---

## 5. Store Search (Geolocation) Sequence

```mermaid
sequenceDiagram
    participant User
    participant FindStorePage
    participant GeolocationService
    participant StoreApiClient
    participant StoresController
    participant StoreService

    User->>FindStorePage: clicks "Near Me" button
    FindStorePage->>GeolocationService: GetCurrentPositionAsync()
    GeolocationService->>GeolocationService: JS Interop → navigator.geolocation.getCurrentPosition()
    alt Permission denied or unavailable
        GeolocationService-->>FindStorePage: null
        FindStorePage-->>User: shows error message
    else Coords obtained
        GeolocationService-->>FindStorePage: GeoCoordinates(lat, lon)
        FindStorePage->>StoreApiClient: GetNearbyAsync(lat, lon)
        StoreApiClient->>StoresController: GET /api/stores/nearby?lat=&lon=
        StoresController->>StoreService: GetNearbyAsync(lat, lon)
        StoreService->>StoreService: Get all stores from Cosmos
        StoreService->>StoreService: CalculateHaversineDistanceKm() for each
        StoreService->>StoreService: Sort by DistanceKm ascending
        StoreService-->>StoresController: IEnumerable&lt;StoreDto&gt; with DistanceKm
        StoresController-->>StoreApiClient: 200 OK + JSON
        StoreApiClient-->>FindStorePage: List&lt;StoreDto&gt;
        FindStorePage->>FindStorePage: StateHasChanged() → StoreCards with distance badge
    end
```

---

## 6. Cart State Machine

```mermaid
stateDiagram-v2
    [*] --> Empty : App starts\nInitializeAsync()\n(loads localStorage)

    Empty --> HasItems : AddItemAsync(dish)
    HasItems --> HasItems : AddItemAsync(existing dish) [increment qty]
    HasItems --> HasItems : AddItemAsync(new dish) [append CartItem with PrepTimeMinutes]
    HasItems --> HasItems : UpdateQuantityAsync(id, qty > 0)
    HasItems --> Empty : UpdateQuantityAsync(id, qty = 0) [last item]
    HasItems --> HasItems : RemoveItemAsync(id) [other items remain]
    HasItems --> Empty : RemoveItemAsync(id) [was last item]
    HasItems --> Empty : ClearCartAsync()

    HasItems --> Persisted : saveCart() JS Interop on every mutation
    Persisted --> HasItems : state continues

    Empty --> HasItems : loadCart() on init [localStorage had items]
```

---

## 7. Key Class Interfaces

### `ICosmosRepository<T>`

```csharp
Task<T?> GetByIdAsync(string id, string partitionKey);
Task<IEnumerable<T>> GetAllAsync(string partitionKey);
Task<IEnumerable<T>> QueryAsync(string sql, Dictionary<string, object>? parameters = null);
Task<T> UpsertAsync(T item);
Task DeleteAsync(string id, string partitionKey);
```

### `CartService` (Client — full public surface)

```csharp
// Lifecycle
Task InitializeAsync();                                    // load from localStorage

// Mutations
Task AddItemAsync(Dish dish);                              // captures PrepTimeMinutes
Task RemoveItemAsync(string dishId);
Task UpdateQuantityAsync(string dishId, int quantity);
Task ClearCartAsync();

// Read
IReadOnlyList<CartItem> Items { get; }
int TotalItemCount { get; }                                // Sum(Quantity)
decimal TotalPrice { get; }                                // Sum(LineTotal)
(int Min, int Max, string Label) EstimatedDeliveryRange { get; } // dynamic delivery estimate

// Event
event Action? OnCartChanged;
```

### `CartItem` (Shared model)

```csharp
public string DishId          { get; set; }   // reference to Dish.Id
public string DishName        { get; set; }   // captured at add-time
public string ImageUrl        { get; set; }   // captured at add-time
public decimal UnitPrice      { get; set; }   // price-frozen at add-time (€)
public int Quantity           { get; set; }   // ≥ 1
public int PrepTimeMinutes    { get; set; }   // captured at add-time — drives delivery estimate
public decimal LineTotal      { get; }        // computed: UnitPrice × Quantity
```

### `IStoreService`

```csharp
Task<IEnumerable<StoreDto>> SearchAsync(string? query);
Task<IEnumerable<StoreDto>> GetNearbyAsync(double latitude, double longitude);
Task<StoreDto?> GetByIdAsync(string id);
double CalculateHaversineDistanceKm(double lat1, double lon1, double lat2, double lon2);
```

### `IFeedbackService`

```csharp
Task<IEnumerable<FeedbackDto>> GetAllAsync();
Task<FeedbackDto> CreateAsync(CreateFeedbackRequest request);
string MaskEmail(string email);               // "anna@ex.com" → "a***@ex.com"
```

---

## 8. Haversine Formula

The `StoreService.CalculateHaversineDistanceKm` method computes the great-circle distance between two GPS coordinates:

$$d = 2R \cdot \arcsin\!\left(\sqrt{\sin^2\!\left(\frac{\Delta\phi}{2}\right) + \cos\phi_1\cos\phi_2\sin^2\!\left(\frac{\Delta\lambda}{2}\right)}\right)$$

where $R = 6371\,\text{km}$ (Earth's mean radius), $\phi$ = latitude in radians, $\lambda$ = longitude in radians. Result is rounded to 2 decimal places.

---

## 9. Delivery Estimation Formula

The `CartService.EstimatedDeliveryRange` property computes entirely client-side:

$$\text{kitchenTime} = \max_{i}(\text{PrepTimeMinutes}_i),\quad \text{fallback } 20\text{ min if } 0$$

$$\text{volumeBuffer} = \left\lfloor \frac{\sum_i \text{Quantity}_i}{3} \right\rfloor \times 2$$

$$\text{minTime} = \left\lceil \frac{\text{kitchenTime} + \text{volumeBuffer} + 15}{5} \right\rceil \times 5$$

$$\text{maxTime} = \left\lceil \frac{\text{kitchenTime} + \text{volumeBuffer} + 20}{5} \right\rceil \times 5$$

| Label | Condition | UI colour |
|---|---|---|
| ⚡ Fast | `maxTime ≤ 30` | Green |
| 🕐 Normal | `maxTime ≤ 45` | Orange |
| 🔥 Busy | `maxTime > 45` | Red |

---

## 10. Bootstrap JS Interop Pattern

Standard Bootstrap `data-bs-toggle` attributes are unreliable on Blazor-rendered elements because Blazor's DOM diffing can replace nodes after Bootstrap's `MutationObserver` has run. The project uses explicit JS interop instead:

```javascript
// index.html — registered with retry to survive Blazor re-renders
window.openOffcanvas = function (id) {
    var attempt = 0;
    var tryOpen = function () {
        var el = document.getElementById(id);
        if (el) {
            var bsOffcanvas = bootstrap.Offcanvas.getOrCreateInstance(el);
            bsOffcanvas.show();
        } else if (attempt++ < 10) {
            setTimeout(tryOpen, 100);
        }
    };
    tryOpen();
};
```

```csharp
// NavMenu.razor — calls JS instead of relying on data-bs-toggle
private async Task OpenCart()
    => await JS.InvokeVoidAsync("openOffcanvas", "cartDrawer");
```
