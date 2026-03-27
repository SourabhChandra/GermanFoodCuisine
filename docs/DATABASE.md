# Database Design — German Food Cuisine Website

> **Last updated:** March 2026 — reflects 18 seeded dishes (up from 9), `prepTimeMinutes` field on Dish, corrected Deal/Dish document examples, and updated seed counts.

---

## 1. Cosmos DB Configuration

| Setting | Value |
|---|---|
| **Emulator Endpoint** | `https://localhost:8081` |
| **Emulator Key** | `C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+4QDU5DE2nQ9nDuVTqobD4b8mGGyPMbIZnqyMsEcaGQy67XIw/Jw==` |
| **Database Name** | `GermanFoodDb` |
| **Container Name** | `GermanFoodContainer` |
| **Partition Key** | `/partitionKey` |
| **Consistency Level** | Session (emulator default) |

---

## 2. Single-Container Multi-Entity Design

All entity types are stored in a **single container** (`GermanFoodContainer`). Each document includes a `type` discriminator field and a `partitionKey` for efficient queries.

```mermaid
erDiagram
    DEAL {
        string id PK
        string partitionKey "deal"
        string type "deal"
        string title
        string description
        string badge "HOT | NEW | LIMITED | null"
        string imageUrl
        string discount "e.g. 20% OFF"
        int discountPercent
        decimal originalPrice
        decimal discountedPrice
        string ctaLabel "Order Now"
        string ctaUrl "/menu"
        datetime validFrom
        datetime validUntil
        bool isActive
    }

    DISH {
        string id PK
        string partitionKey "Soups | MainCourse | Sweet | Drinks"
        string type "dish"
        string name
        string nameGerman
        int category "0=Soups 1=MainCourse 2=Sweet 3=Drinks"
        string description
        decimal price
        double rating
        int reviewCount
        bool isAvailable
        bool isFeatured
        string imageUrl
        array allergens
        array ingredients
        int prepTimeMinutes "★ used for delivery estimate"
        int calories
    }

    STORE {
        string id PK
        string partitionKey "city-name e.g. Berlin"
        string type "store"
        string name
        string address
        string city
        string pincode
        string phone
        string timings
        double latitude
        double longitude
        string imageUrl
    }

    FEEDBACK {
        string id PK
        string partitionKey "feedback"
        string type "feedback"
        string customerName
        string customerEmail "stored plain; masked on read"
        int rating "1-5"
        string category "Food Quality | Service | Ambiance | Delivery | Value"
        string comment
        datetime submittedAt
        bool isPublished
    }
```

---

## 3. Partition Key Strategy

| Entity | `partitionKey` Value | Rationale |
|---|---|---|
| `Deal` | `"deal"` | All deals queried together; single logical partition |
| `Dish` | Category name (`"Soups"`, `"MainCourse"`, `"Sweet"`, `"Drinks"`) | Enables efficient category-scoped queries; avoids cross-partition for filtered menu |
| `Store` | City name (e.g., `"Berlin"`, `"Munich"`) | City-scoped lookups; geolocation queries are intentionally cross-partition (infrequent) |
| `Feedback` | `"feedback"` | All feedback queried together; single logical partition |

---

## 4. Document Examples

### Deal Document

```json
{
  "id": "deal-001",
  "partitionKey": "deal",
  "type": "deal",
  "title": "Weekend Schnitzel Bonanza",
  "description": "Enjoy 20% off our signature Wiener Schnitzel every weekend!",
  "badge": "HOT",
  "imageUrl": "https://images.unsplash.com/photo-1599921841143-819065a55cc0",
  "discount": "20% OFF",
  "discountPercent": 20,
  "originalPrice": 18.50,
  "discountedPrice": 14.80,
  "ctaLabel": "Order Now",
  "ctaUrl": "/menu",
  "validFrom": "2025-01-01T00:00:00Z",
  "validUntil": "2026-12-31T23:59:59Z",
  "isActive": true
}
```

### Dish Document

```json
{
  "id": "dish-main-1",
  "partitionKey": "MainCourse",
  "type": "dish",
  "name": "Wiener Schnitzel",
  "nameGerman": "Wiener Schnitzel",
  "category": 1,
  "description": "Classic breaded veal escalope, fried golden-crispy and served with lemon wedge and potato salad.",
  "price": 18.50,
  "rating": 4.8,
  "reviewCount": 124,
  "isAvailable": true,
  "isFeatured": true,
  "imageUrl": "https://images.unsplash.com/photo-1599921841143-819065a55cc0",
  "allergens": ["Gluten", "Egg", "Milk"],
  "ingredients": ["Veal", "Breadcrumbs", "Egg", "Butter", "Lemon"],
  "prepTimeMinutes": 20,
  "calories": 650
}
```

### Store Document

```json
{
  "id": "store-001",
  "partitionKey": "Berlin",
  "type": "store",
  "name": "Zum Goldenen Bären",
  "address": "Unter den Linden 12",
  "city": "Berlin",
  "pincode": "10117",
  "phone": "+49 30 1234 5678",
  "timings": "Mon–Fri: 11:00–23:00 | Sat–Sun: 10:00–24:00",
  "latitude": 52.517,
  "longitude": 13.389,
  "imageUrl": "https://images.unsplash.com/photo-1555396273-367ea4eb4db5"
}
```

### Feedback Document

```json
{
  "id": "fb-001",
  "partitionKey": "feedback",
  "type": "feedback",
  "customerName": "Anna Schmidt",
  "customerEmail": "anna.schmidt@example.com",
  "rating": 5,
  "category": "Food Quality",
  "comment": "Absolutely love the Sauerbraten! Best German food in town.",
  "submittedAt": "2025-03-01T14:22:00Z",
  "isPublished": true
}
```

---

## 5. Key Queries

### Get active deals (sorted by expiry ascending)

```sql
SELECT * FROM c
WHERE c.type = 'deal'
  AND c.isActive = true
  AND c.validFrom <= GetCurrentDateTime()
  AND c.validUntil >= GetCurrentDateTime()
ORDER BY c.validUntil ASC
```

### Get all dishes (optional category filter)

```sql
-- All dishes (cross-partition)
SELECT * FROM c WHERE c.type = 'dish'

-- By category (single-partition — efficient)
SELECT * FROM c
WHERE c.type = 'dish'
  AND c.category = @category
```

### Get featured dishes

```sql
SELECT * FROM c
WHERE c.type = 'dish'
  AND c.isFeatured = true
```

### Get all feedback (newest first)

```sql
SELECT * FROM c
WHERE c.type = 'feedback'
ORDER BY c.submittedAt DESC
```

### Get all stores (for Haversine sort in StoreService)

```sql
SELECT * FROM c WHERE c.type = 'store'
```

---

## 6. Seed Data Summary

The `DatabaseSeeder` runs on every API startup (Development mode) and **upserts** all seed documents — existing data is overwritten to the latest values, new dishes are picked up automatically.

| Type | Count | Details |
|---|---|---|
| **Deals** | 3 | Weekend Schnitzel Bonanza (20% OFF), Bavarian Combo Deal (15% OFF), Dessert Festival (25% OFF) |
| **Dishes — Soups** | 4 | Lentil Soup, Goulash Soup, Potato Soup, Liver Dumpling Soup |
| **Dishes — Main Course** | 6 | Wiener Schnitzel, Sauerbraten, Bratwurst Platter, Currywurst, Käsespätzle, Rouladen |
| **Dishes — Sweet** | 4 | Black Forest Cake, Apple Strudel, Bee Sting Cake, Kaiserschmarrn |
| **Dishes — Drinks** | 4 | Weissbier, Radler, Apple Schorle, Glühwein |
| **Stores** | 4 | Berlin (Mitte), Munich (Marienplatz), Hamburg (Speicherstadt), Frankfurt (Sachsenhausen) |
| **Feedback** | 3 | Sample customer reviews with masked emails |
| **Total dishes** | **18** | |

---

## 7. `prepTimeMinutes` Field — Delivery Estimation

The `prepTimeMinutes` field on each Dish document is the primary input to the client-side delivery time estimator in `CartService.EstimatedDeliveryRange`.

| Dish category | Typical range |
|---|---|
| Soups | 10–15 min |
| Main Course | 15–30 min |
| Sweet | 10–20 min |
| Drinks | 2–5 min |

The field is:
1. Stored in Cosmos DB as `prepTimeMinutes` (camelCase via `[JsonProperty]`)
2. Exposed on both `Dish` (server model) and `DishDto` (API response)
3. Passed through to `CartItem.PrepTimeMinutes` at add-time
4. Read by `CartService.EstimatedDeliveryRange` to compute the delivery window
