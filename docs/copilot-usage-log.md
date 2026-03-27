# GitHub Copilot Usage Log
## German Food Cuisine Website

| | |
|---|---|
| **Purpose** | Learning log documenting how GitHub Copilot was used throughout the project — covering code generation, bug fixes, test writing, refactoring, and change requests |
| **Project** | German Food Cuisine Website (Blazor WASM + ASP.NET Core + Cosmos DB) |
| **Period** | March 1, 2026 – March 24, 2026 |

---

## 📋 Summary

| Requirement | Target | Achieved | Status |
|---|:---:|:---:|:---:|
| Meaningful Copilot prompts | ≥ 20 | **28** | ✅ |
| Copilot-assisted bug fixes | ≥ 5 | **7** | ✅ |
| Copilot-generated tests | ≥ 5 | **9** | ✅ |
| Copilot-assisted refactors | ≥ 3 | **5** | ✅ |
| Change requests on existing code | ≥ 1 | **3** | ✅ |

---

## Section 1 — Meaningful Prompts  *(28 of ≥ 20)*

> **Legend:**  ✅ Accepted — used as-is &nbsp;|&nbsp; ✏️ Modified — used with edits &nbsp;|&nbsp; ❌ Rejected — discarded

Prompts are grouped by sprint phase.

---

### Phase 1 · Project Setup & Backend Foundation  *(Mar 1 – 3, 2026)*

#### P-01 · Scaffold solution structure
| | |
|---|---|
| **Date** | 2026-03-01 |
| **Area** | Project Setup |
| **Prompt** | *"Create a .NET 8 solution with three projects: ASP.NET Core Web API, Blazor WebAssembly, and a Shared class library. Include project references between them."* |
| **Result** | Generated `dotnet new` commands and `.slnx` structure |
| **Outcome** | ✅ Used the generated commands to scaffold the solution |

#### P-02 · Cosmos DB generic repository
| | |
|---|---|
| **Date** | 2026-03-01 |
| **Area** | Database |
| **Prompt** | *"Write a generic `CosmosRepository<T>` for Azure Cosmos DB using `Microsoft.Azure.Cosmos` SDK 3.x. Support `GetByIdAsync`, `GetAllAsync`, `QueryAsync` with parameters, `UpsertAsync`, and `DeleteAsync`."* |
| **Result** | Full `CosmosRepository<T>` with `ICosmosRepository<T>` interface |
| **Outcome** | ✏️ Added SSL bypass for the emulator and constructor DI injection |

#### P-03 · Database seed data
| | |
|---|---|
| **Date** | 2026-03-02 |
| **Area** | Database |
| **Prompt** | *"Write a `DatabaseSeeder` class for Cosmos DB that seeds German food dishes, deals, stores, and feedback into a single container using upsert — safe to re-run on every startup."* |
| **Result** | `DatabaseSeeder.cs` skeleton with upsert pattern |
| **Outcome** | ✏️ Added 18 specific dishes with `prepTimeMinutes` and calorie values |

#### P-04 · Dishes controller with filtering
| | |
|---|---|
| **Date** | 2026-03-02 |
| **Area** | API |
| **Prompt** | *"Create an ASP.NET Core Web API controller for dishes with GET all (optional category filter), GET featured, and GET by ID. Inject `IDishService`."* |
| **Result** | `DishesController` with all three actions |
| **Outcome** | ✅ Used as-is — minor XML doc comments added manually |

#### P-05 · Error handling middleware
| | |
|---|---|
| **Date** | 2026-03-03 |
| **Area** | API |
| **Prompt** | *"Write an ASP.NET Core middleware that catches all unhandled exceptions and returns a consistent JSON response with `error` and `status` fields."* |
| **Result** | `ErrorHandlingMiddleware.cs` |
| **Outcome** | ✅ Accepted |

#### P-06 · Haversine distance formula
| | |
|---|---|
| **Date** | 2026-03-03 |
| **Area** | API |
| **Prompt** | *"Implement the Haversine formula in C# to calculate the great-circle distance in kilometres between two GPS coordinates given as latitude and longitude in degrees."* |
| **Result** | Static method returning `double`, rounded to 2 decimal places |
| **Outcome** | ✅ Integrated directly into `StoreService` |

#### P-07 · Email masking utility
| | |
|---|---|
| **Date** | 2026-03-03 |
| **Area** | API |
| **Prompt** | *"Write a C# static method that masks an email for display: first character, `***`, then `@` and full domain. Example: `anna@example.com` → `a***@example.com`."* |
| **Result** | `MaskEmail(string email)` static helper |
| **Outcome** | ✅ Accepted |

---

### Phase 2 · Client Services & Core Components  *(Mar 4 – 7, 2026)*

#### P-08 · CartItem model
| | |
|---|---|
| **Date** | 2026-03-04 |
| **Area** | Shared Models |
| **Prompt** | *"Create a `CartItem` C# class with `DishId`, `DishName`, `ImageUrl`, `UnitPrice` (decimal), `Quantity` (int, default 1), and a computed `LineTotal` property. Add XML documentation."* |
| **Result** | `CartItem.cs` |
| **Outcome** | ✏️ `PrepTimeMinutes` added later as change request CR-01 |

#### P-09 · CartService with localStorage
| | |
|---|---|
| **Date** | 2026-03-04 |
| **Area** | Client |
| **Prompt** | *"Write a Blazor WASM `CartService` storing cart items in `localStorage` via `IJSRuntime`. Include `AddItemAsync`, `RemoveItemAsync`, `UpdateQuantityAsync`, `ClearCartAsync`, `OnCartChanged` event, and `InitializeAsync` to load from storage on startup."* |
| **Result** | Full `CartService.cs` |
| **Outcome** | ✏️ `EstimatedDeliveryRange` computed property added in a later sprint |

#### P-10 · Typed HTTP clients
| | |
|---|---|
| **Date** | 2026-03-05 |
| **Area** | Client |
| **Prompt** | *"Generate four typed `HttpClient` classes for Blazor WASM: `DealApiClient`, `DishApiClient`, `StoreApiClient`, `FeedbackApiClient`. Read base URL from `IConfiguration`; async methods match the API endpoints."* |
| **Result** | Four client classes |
| **Outcome** | ✏️ Removed `HttpResponseMessage` wrapping; returned DTOs directly |

#### P-11 · DishCard component
| | |
|---|---|
| **Date** | 2026-03-05 |
| **Area** | UI |
| **Prompt** | *"Create a Blazor `DishCard.razor` showing dish image, name, German name, category badge, star rating, prep time, price, and an Add to Cart button. Use Bootstrap 5 card styling."* |
| **Result** | Initial `DishCard.razor` |
| **Outcome** | ✏️ Replaced Add button with `−qty+` stepper driven by `CartService` state |

#### P-12 · CartDrawer offcanvas layout
| | |
|---|---|
| **Date** | 2026-03-06 |
| **Area** | UI |
| **Prompt** | *"Design a Bootstrap 5 offcanvas cart drawer in Blazor with `CartItemComponent` rows, a price summary (subtotal, free delivery, estimated time), a Place Order button, and an order confirmation screen."* |
| **Result** | `CartDrawer.razor` with live cart and confirmation screens |
| **Outcome** | ✏️ Replaced hardcoded `25–35 min` with dynamic `EstimatedDeliveryRange` |

#### P-13 · Feedback star rating widget
| | |
|---|---|
| **Date** | 2026-03-07 |
| **Area** | UI |
| **Prompt** | *"Write a Blazor star rating widget. Clicking sets a `Rating` integer; hovering highlights stars up to that index. Use Bootstrap Icons `bi-star` / `bi-star-fill`."* |
| **Result** | Interactive widget markup + `@code` block |
| **Outcome** | ✅ Integrated directly into `FeedbackPage.razor` |

---

### Phase 3 · UI Polish & Additional Features  *(Mar 8 – 11, 2026)*

#### P-14 · Deal countdown timer
| | |
|---|---|
| **Date** | 2026-03-08 |
| **Area** | UI |
| **Prompt** | *"Write a Blazor component that shows a live countdown to a `DateTime`, updating every second using `System.Threading.Timer`. Display days, hours, minutes, seconds. Dispose the timer in `IDisposable`."* |
| **Result** | Countdown timer pattern |
| **Outcome** | ✏️ Switched to `PeriodicTimer` for async safety |

#### P-15 · Geolocation service
| | |
|---|---|
| **Date** | 2026-03-09 |
| **Area** | Client |
| **Prompt** | *"Write a `GeolocationService` for Blazor WASM that wraps `navigator.geolocation.getCurrentPosition()` via JS interop. Return a record with `Latitude`/`Longitude`, or `null` if permission is denied."* |
| **Result** | `GeolocationService.cs` + companion JS snippet |
| **Outcome** | ✅ Accepted |

#### P-16 · Landing page cinematic hero
| | |
|---|---|
| **Date** | 2026-03-10 |
| **Area** | UI |
| **Prompt** | *"Design a cinematic split-hero section for a Blazor landing page with Bootstrap 5. Left: headline, subtitle, two CTA buttons. Right: floating dish image with a subtle animation. Dark overlay gradient."* |
| **Result** | HTML/CSS hero markup |
| **Outcome** | ✏️ Added animated entrance keyframes and a stats counter row below the hero |

#### P-17 · DishDetailModal redesign
| | |
|---|---|
| **Date** | 2026-03-10 |
| **Area** | UI |
| **Prompt** | *"Redesign a Bootstrap 5 modal for dish detail. Full-bleed hero image with dark gradient overlay; dish name over the image; prep time, calories, rating as pill badges; ingredients and allergens as pill tags; dark footer with price and Add to Cart."* |
| **Result** | Redesigned `DishDetailModal.razor` |
| **Outcome** | ✏️ Added `−qty+` stepper in the footer to reflect live cart state |

#### P-18 · Menu page category pills
| | |
|---|---|
| **Date** | 2026-03-11 |
| **Area** | UI |
| **Prompt** | *"Create Bootstrap 5 pill buttons for category filtering (All, Soups, Main Course, Sweet, Drinks). Active pill glows with an amber `box-shadow`. Include a count badge per category."* |
| **Result** | Animated pill row markup and scoped CSS |
| **Outcome** | ✅ Accepted |

---

### Phase 4 · Cart Delivery Estimation Feature  *(Mar 12 – 14, 2026)*

#### P-19 · `EstimatedDeliveryRange` computed property
| | |
|---|---|
| **Date** | 2026-03-12 |
| **Area** | Feature |
| **Prompt** | *"Write a C# computed property `EstimatedDeliveryRange` on `CartService`. Use: max `PrepTimeMinutes` across items (parallel cooking) + volume buffer (+2 min per 3 items) + 15–20 min delivery window. Round up to nearest 5. Return `(int Min, int Max, string Label)` where label is Fast / Normal / Busy."* |
| **Result** | `EstimatedDeliveryRange` property |
| **Outcome** | ✏️ Added fallback of 20 min when `PrepTimeMinutes` is 0 |

#### P-20 · Delivery estimate UI in CartDrawer
| | |
|---|---|
| **Date** | 2026-03-13 |
| **Area** | Feature |
| **Prompt** | *"Update `CartDrawer` to replace hardcoded '25–35 min' with dynamic `EstimatedDeliveryRange` values. Show range in bold, a colour-coded badge (green = Fast, orange = Normal, red = Busy), and a contextual message like 'Kitchen is quick!' or 'Large order — worth the wait!'"* |
| **Result** | Updated `CartDrawer` footer HTML |
| **Outcome** | ✅ Accepted |

#### P-21 · Capture estimate at checkout
| | |
|---|---|
| **Date** | 2026-03-14 |
| **Area** | Feature |
| **Prompt** | *"In `PlaceOrderAsync`, capture `EstimatedDeliveryRange` min/max into backing fields before clearing the cart, so the confirmation screen shows the correct estimate after the cart is emptied."* |
| **Result** | `_confirmedEstMin` / `_confirmedEstMax` pattern |
| **Outcome** | ✅ Accepted |

---

### Phase 5 · Documentation & Testing  *(Mar 15 – 24, 2026)*

#### P-22 · Architecture Mermaid diagram
| | |
|---|---|
| **Date** | 2026-03-15 |
| **Area** | Docs |
| **Prompt** | *"Write a Mermaid `C4Context` diagram for a Blazor WASM frontend (port 7200), ASP.NET Core Web API (port 7001), and Azure Cosmos DB Emulator (port 8081). Add an external CDN actor."* |
| **Result** | C4 context Mermaid block |
| **Outcome** | ✏️ Added delivery estimation annotation to the `CartService` node |

#### P-23 · LLD add-to-cart sequence diagram
| | |
|---|---|
| **Date** | 2026-03-17 |
| **Area** | Docs |
| **Prompt** | *"Write a Mermaid `sequenceDiagram` for the full add-to-cart flow — including `PrepTimeMinutes` capture, `EstimatedDeliveryRange` recomputation, `localStorage` persistence, and `OnCartChanged` firing to update `NavMenu` and `CartDrawer`."* |
| **Result** | Sequence diagram Mermaid code |
| **Outcome** | ✅ Accepted |

#### P-24 · Database ER diagram
| | |
|---|---|
| **Date** | 2026-03-18 |
| **Area** | Docs |
| **Prompt** | *"Write a Mermaid `erDiagram` for a Cosmos DB single-container design with Deal, Dish (include `prepTimeMinutes` and `calories`), Store, and Feedback entity types. Show all fields with types."* |
| **Result** | ER diagram |
| **Outcome** | ✏️ Corrected field names to match actual seeder (e.g. `customerName` not `name`) |

#### P-25 · Unit tests for DishService
| | |
|---|---|
| **Date** | 2026-03-19 |
| **Area** | Testing |
| **Prompt** | *"Write xUnit tests for `DishService` with a mocked `ICosmosRepository<Dish>`. Cover: `GetAllAsync`, `GetAllAsync` with category filter, `GetFeaturedAsync`, `GetByIdAsync` found and not found."* |
| **Result** | 8 tests with Moq and FluentAssertions |
| **Outcome** | ✏️ Mock dish data updated to include `PrepTimeMinutes` |

#### P-26 · bUnit tests for DishCard
| | |
|---|---|
| **Date** | 2026-03-20 |
| **Area** | Testing |
| **Prompt** | *"Write bUnit tests for `DishCard.razor`. Cover: name renders, price renders, category badge, Add button present, button disabled when unavailable, overlay shown/hidden, `OnAddToCart` callback fires with correct dish."* |
| **Result** | `DishCardTests.cs` with 8 tests |
| **Outcome** | ✏️ Updated `new Dish {}` in callback test to include `PrepTimeMinutes` |

#### P-27 · bUnit tests for CartItemComponent
| | |
|---|---|
| **Date** | 2026-03-21 |
| **Area** | Testing |
| **Prompt** | *"Write bUnit tests for `CartItemComponent.razor` (DishId, DishName, UnitPrice=12.50, Quantity=2). Cover: name, price, line total (€25.00), quantity, remove callback, increment, decrement, decrement at qty=1 triggers remove."* |
| **Result** | 8 tests in `CartItemComponentTests.cs` |
| **Outcome** | ✅ Accepted |

#### P-28 · Manual test cases CSV
| | |
|---|---|
| **Date** | 2026-03-24 |
| **Area** | Docs |
| **Prompt** | *"Generate a CSV of manual test cases with columns: TestCaseId, Page, Feature, Scenario, Preconditions, Steps, ExpectedResult, Priority. Cover Landing Page, Menu, Cart (including dynamic delivery estimate), Find a Store, Feedback, API, and accessibility."* |
| **Result** | 58 test cases |
| **Outcome** | ✏️ Added TC-049 to TC-058 specifically for the delivery estimation feature |

---

## Section 2 — Copilot-Assisted Bug Fixes  *(7 of ≥ 5)*

---

### BF-01 · Bootstrap offcanvas not opening from NavMenu

| | |
|---|---|
| **Date** | 2026-03-04 |
| **Prompt** | *"The Bootstrap offcanvas `data-bs-toggle` on a Blazor-rendered button is not working. The drawer never opens. How do I trigger a Bootstrap offcanvas from Blazor code?"* |
| **Root Cause** | Blazor's DOM diffing replaces elements after Bootstrap's `MutationObserver` runs, so Bootstrap never attaches the toggle handler |
| **Fix** | Replaced `data-bs-toggle` with `@onclick` → `JS.InvokeVoidAsync("openOffcanvas", "cartDrawer")`. Added `window.openOffcanvas` with a retry loop in `index.html` |
| **Result** | ✅ Cart drawer opens reliably |

---

### BF-02 · Bootstrap JS not initialising at all

| | |
|---|---|
| **Date** | 2026-03-05 |
| **Prompt** | *"Bootstrap JS is not initialising in my Blazor WASM app loaded via CDN with an `integrity` attribute. No modals, no offcanvas."* |
| **Root Cause** | Stale SRI hash in the `<script integrity="...">` tag — browser silently blocked the script |
| **Fix** | Removed `integrity` and `crossorigin` attributes from both the Bootstrap CSS `<link>` and JS `<script>` tags |
| **Result** | ✅ All Bootstrap JS features working |

---

### BF-03 · Dish card images overflowing their containers

| | |
|---|---|
| **Date** | 2026-03-07 |
| **Prompt** | *"Dish card images overflow the card in Blazor. I added `overflow:hidden` in a `<style>` block in `MenuPage.razor` but it has no effect on the `DishCard` child component."* |
| **Root Cause** | Blazor CSS isolation scopes `<style>` blocks to the declaring component only — styles in `MenuPage.razor` cannot reach elements inside `DishCard.razor` |
| **Fix** | Moved `overflow:hidden` and `object-fit:cover` to inline `style=""` attributes directly on the `<img>` and wrapper `<div>` in `DishCard.razor` |
| **Result** | ✅ Images contained correctly on all viewports |

---

### BF-04 · Orphaned method body outside `@code {}` block

| | |
|---|---|
| **Date** | 2026-03-09 |
| **Prompt** | *"`DishDetailModal.razor` has a build error: 'unexpected token'. Two method bodies appear to be outside the `@code` block. How do I find and fix this?"* |
| **Root Cause** | A previous edit left a duplicate `AddToCart` method fragment after the closing `}` of `@code {}` |
| **Fix** | Searched for all `async Task AddToCart` occurrences; removed the dangling fragment outside `@code {}` |
| **Result** | ✅ Clean build |

---

### BF-05 · Delivery estimate too low for drinks

| | |
|---|---|
| **Date** | 2026-03-12 |
| **Prompt** | *"Delivery estimate shows `0–5 min` when only a drink is in the cart (`PrepTimeMinutes = 2`). Why is the minimum so low?"* |
| **Root Cause** | Test used a dish with `PrepTimeMinutes = 0` — no fallback existed yet, so `kitchenTime = 0` |
| **Fix** | Added fallback: `item.PrepTimeMinutes > 0 ? item.PrepTimeMinutes : 20` in the `Max()` expression |
| **Result** | ✅ Minimum estimate is sensible for all dish types |

---

### BF-06 · `PrepTimeMinutes` always 0 in CartItem

| | |
|---|---|
| **Date** | 2026-03-13 |
| **Prompt** | *"`CartItem.PrepTimeMinutes` is always 0 even though the dish has `PrepTimeMinutes=30` in Cosmos DB. Why isn't it reaching the `CartItem`?"* |
| **Root Cause** | Three places in the UI constructed `new Dish { ... }` before calling `AddItemAsync`, but none included `PrepTimeMinutes = ...` in the object initialiser |
| **Fix** | Added `PrepTimeMinutes = Dish.PrepTimeMinutes` to `new Dish {}` in `DishCard.razor`, `DishDetailModal.razor`, and `LandingPage.razor` |
| **Result** | ✅ Delivery estimate now reflects actual dish prep times |

---

### BF-07 · Order confirmation showing hardcoded `25–35 minutes`

| | |
|---|---|
| **Date** | 2026-03-16 |
| **Prompt** | *"The cart footer shows a dynamic estimate, but the order confirmation screen still shows the hardcoded '25–35 minutes'. How do I capture the estimate before the cart is cleared?"* |
| **Root Cause** | `PlaceOrderAsync` cleared the cart before reading the estimate; `EstimatedDeliveryRange` then returned the empty-cart default |
| **Fix** | Added `_confirmedEstMin` / `_confirmedEstMax` fields; captured `EstimatedDeliveryRange` values *before* `ClearCartAsync()` |
| **Result** | ✅ Confirmation screen displays the actual calculated estimate |

---

## Section 3 — Copilot-Generated Tests  *(9 of ≥ 5)*

| # | Date | Test File | Tests | Prompt Summary | Outcome |
|---|---|---|:---:|---|---|
| T-01 | 2026-03-17 | `DishesControllerTests.cs` | 8 | xUnit tests for `DishesController` — GetAll (no filter, category filter, empty), GetFeatured, GetById (found/not found) | ✏️ Added `Times.Once()` service verification |
| T-02 | 2026-03-18 | `DishServiceTests.cs` | 8 | xUnit tests for `DishService` with mocked `ICosmosRepository<Dish>` — GetAllAsync, category filter, featured, GetById | ✏️ Mock dishes updated to include `PrepTimeMinutes` |
| T-03 | 2026-03-19 | `DealsControllerTests.cs` | 6 | xUnit tests for `DealsController` — GetAll with/without deals, GetById found/not found | ✅ Accepted |
| T-04 | 2026-03-19 | `FeedbackControllerTests.cs` | 5 | xUnit tests for `FeedbackController` — GetAll 200, POST valid 201, POST null 400 | ✏️ Assertion changed to validate model state |
| T-05 | 2026-03-20 | `DishCardTests.cs` | 8 | bUnit tests for `DishCard.razor` — name, price, badge, Add button, disabled, overlay, callback | ✏️ `new Dish {}` updated to include `PrepTimeMinutes` in callback test |
| T-06 | 2026-03-20 | `CartItemComponentTests.cs` | 8 | bUnit tests for `CartItemComponent.razor` — name, price, line total (€25.00), qty, remove, increment, decrement | ✅ Accepted |
| T-07 | 2026-03-21 | `StoreServiceTests.cs` | 5 | xUnit tests for `StoreService` — SearchAsync null, SearchAsync city, GetNearbyAsync sorted, Haversine ≈ 340 km | ✏️ Haversine tolerance set to `±1.0` |
| T-08 | 2026-03-22 | `FeedbackServiceTests.cs` | 5 | xUnit tests for `FeedbackService` — masked emails, `SubmittedAt` ≈ UtcNow, CreateAsync returns masked DTO, `MaskEmail` edge case | ✅ Accepted |
| T-09 | 2026-03-22 | `LoadingSpinnerTests.cs` + `ErrorMessageTests.cs` | 4 | bUnit tests — Message renders, retry button fires callback, no retry when not set | ✅ Accepted |

---

## Section 4 — Copilot-Assisted Refactors  *(5 of ≥ 3)*

---

### R-01 · Extract `FeedIterator` loop into a helper

| | |
|---|---|
| **Date** | 2026-03-06 |
| **File** | `CosmosRepository.cs` |
| **Prompt** | *"I have the same `FeedIterator` while loop in three methods. Refactor into a private async helper `ReadAllAsync(FeedIterator<T>)` returning `IEnumerable<T>`."* |
| **Before** | Three identical `while (iterator.HasMoreResults) { ... }` blocks |
| **After** | Single `private async Task<IEnumerable<T>> ReadAllAsync(FeedIterator<T> iterator)` called by all three |
| **Result** | ✅ DRY — single change point for iteration logic |

---

### R-02 · Replace `eval()` JS interop with named functions

| | |
|---|---|
| **Date** | 2026-03-08 |
| **File** | `CartService.cs`, `wwwroot/index.html` |
| **Prompt** | *"My `CartService` uses raw `eval()` strings for `localStorage`. Refactor to `InvokeVoidAsync` with named helper functions in `index.html`."* |
| **Before** | `await _js.InvokeAsync<string>("eval", $"localStorage.setItem('cart_items', '{json}')")` |
| **After** | `await _js.InvokeVoidAsync("saveCart", json)` with `window.saveCart` in `index.html` |
| **Result** | ✅ Cleaner and removes string-injection risk of `eval()` |

---

### R-03 · Standardise controller null-check pattern

| | |
|---|---|
| **Date** | 2026-03-10 |
| **Files** | `DishesController.cs` · `DealsController.cs` · `StoresController.cs` · `FeedbackController.cs` |
| **Prompt** | *"My four controllers have inconsistent `NotFound` patterns. Refactor so every `GetById` uses the same `return result is null ? NotFound() : Ok(result)` shape."* |
| **Before** | Mixed `if (x == null) return NotFound()` and inline ternary styles |
| **After** | Uniform `return result is null ? NotFound() : Ok(result)` across all four controllers |
| **Result** | ✅ Consistent, readable, easy to scan |

---

### R-04 · Extract async API-loading helper

| | |
|---|---|
| **Date** | 2026-03-14 |
| **Files** | `LandingPage.razor`, `MenuPage.razor` |
| **Prompt** | *"I have the same `try/catch/finally` loading pattern (isLoading, call, catch to errorMessage, finally StateHasChanged) four times in my Blazor page. How do I extract it?"* |
| **Before** | 4× copy-pasted `try { isLoading = true; ... } catch { errorMessage = ...; } finally { isLoading = false; StateHasChanged(); }` |
| **After** | `private async Task LoadAsync(Func<Task> action)` helper called with a lambda |
| **Result** | ✏️ Kept as a local helper per page (avoids coupling to a shared base class) |

---

### R-05 · Replace nested ternary with switch expression

| | |
|---|---|
| **Date** | 2026-03-23 |
| **File** | `CartService.cs` |
| **Prompt** | *"The label logic in `EstimatedDeliveryRange` uses a nested ternary. Refactor to a switch expression."* |
| **Before** | `string label = maxTime <= 30 ? "Fast" : maxTime <= 45 ? "Normal" : "Busy";` |
| **After** | `string label = maxTime switch { <= 30 => "Fast", <= 45 => "Normal", _ => "Busy" };` |
| **Result** | ✅ Idiomatic C# — more readable and pattern-matched |

---

## Section 5 — Change Requests on Existing Code  *(3 of ≥ 1)*

---

### CR-01 · Dynamic cart delivery estimation

| | |
|---|---|
| **Date** | 2026-03-12 |
| **Files** | `CartItem.cs` · `CartService.cs` · `DishCard.razor` · `DishDetailModal.razor` · `LandingPage.razor` · `CartDrawer.razor` |
| **Request** | Cart showed a hardcoded `"25–35 min"`. Replace with a live calculation based on actual dish prep times and cart volume. |
| **Prompt** | *"Work on the estimate time in the cart when items/dishes are added — have some logical calculation to show the perfect estimate time."* |
| **Changes Made** | 1. Added `PrepTimeMinutes` to `CartItem` &nbsp;·&nbsp; 2. Populated it in all three `new Dish {}` locations &nbsp;·&nbsp; 3. Added `EstimatedDeliveryRange` to `CartService` &nbsp;·&nbsp; 4. Replaced hardcoded time in `CartDrawer` footer with dynamic range + colour-coded badge &nbsp;·&nbsp; 5. Captured estimate at `PlaceOrderAsync` before cart is cleared |
| **Result** | ✅ Delivery estimate is fully dynamic and persists via `localStorage` |

---

### CR-02 · Replace Add button with `−qty+` stepper

| | |
|---|---|
| **Date** | 2026-03-09 |
| **Files** | `DishCard.razor` · `DishDetailModal.razor` · `LandingPage.razor` |
| **Request** | Once a dish is in the cart, replace the Add button with an inline decrement/quantity/increment stepper — matching standard food-delivery app UX. |
| **Prompt** | *"Update `DishCard` so that once a dish is added, the Add button is replaced by a `−qty+` stepper showing the current quantity."* |
| **Changes Made** | `@if (qty == 0)` renders the pill Add button; `@else` renders the `−qty+` stepper. Pattern applied identically in `DishCard`, `DishDetailModal` footer, and `LandingPage` Chef's Picks |
| **Result** | ✅ Consistent stepper UX across all three surfaces |

---

### CR-03 · Expand dish catalogue from 9 to 18 dishes

| | |
|---|---|
| **Date** | 2026-03-11 |
| **Files** | `DatabaseSeeder.cs` |
| **Request** | Seed only had 9 dishes. Expand to ≥ 4 per category with realistic `prepTimeMinutes`, calorie counts, ingredient and allergen lists. |
| **Prompt** | *"Add more dishes — at least 4 per category. Each must have `prepTimeMinutes`, calories, ingredients, and allergens."* |
| **Changes Made** | Added 9 new dishes across all 4 categories. Changed the early-return guard so deals/stores/feedback skip re-seeding, but dishes are always upserted to pick up additions automatically |
| **Result** | ✅ 18 dishes seeded; delivery estimate benefits from variety in prep times |

---

## 📝 Reflection Notes

### What worked well with Copilot

| Strength | Example |
|---|---|
| **Boilerplate generation** | Cosmos DB repository, typed HTTP clients, controllers, and middleware generated correctly on the first prompt with minimal edits needed |
| **Formula implementation** | Haversine and delivery estimation formulas implemented correctly from a plain-English mathematical description |
| **Test scaffolding** | Correctly inferred Moq setup, FluentAssertions style, and bUnit patterns from a single descriptive prompt |
| **UI component structure** | Bootstrap 5 layouts (offcanvas, pills, modals) produced accurate markup when UI intent was described in plain English |

---

### Where Copilot needed correction

| Limitation | What Was Needed |
|---|---|
| **Blazor-specific patterns** | Suggested `data-bs-toggle` / HTML `onclick` — redirected to JS interop (`window.openOffcanvas`) |
| **Blazor CSS scoping** | Suggested a `<style>` block in the parent page — incorrect due to CSS isolation; fixed with inline styles |
| **Cosmos emulator quirks** | Generated production-style SDK setup without SSL bypass — certificate bypass added manually |
| **Cross-cutting field propagation** | When `PrepTimeMinutes` was added to `CartItem`, all three `new Dish {}` call sites needed explicit individual prompts |

---

### Key Learning Outcomes

> 1. **Copilot accelerates boilerplate and algorithms**, but the developer must understand framework-specific constraints (Blazor lifecycle, CSS isolation, JS interop).
>
> 2. **Prompt specificity matters** — vague prompts produce generic output; prompts with field names, method signatures, and expected behaviour produce usable code on the first attempt.
>
> 3. **Use Copilot as a pair programmer** — review all output critically against the actual domain model rather than accepting blindly.
>
> 4. **Generated tests need data review** — the scaffold structure is correct, but test data must be updated to match the real schema (e.g. including `PrepTimeMinutes` in dish objects used in assertions).

