using GermanFood.Shared.Models;
using Microsoft.JSInterop;
using System.Text.Json;

namespace GermanFood.Client.Services;

/// <summary>
/// Manages the shopping cart state for the Blazor WASM client.
/// Persists cart items to browser localStorage via JS Interop so the cart
/// survives page refreshes within the same browser session.
/// </summary>
public class CartService
{
    private readonly IJSRuntime _jsRuntime;
    private readonly List<CartItem> _items = new();
    private const string StorageKey = "germanfood_cart";
    private bool _initialised;

    /// <summary>
    /// Event raised whenever the cart contents change (add, remove, update quantity).
    /// Subscribe to this event to re-render components that display cart state.
    /// </summary>
    public event Action? OnCartChanged;

    /// <summary>Total number of individual items (sum of quantities) in the cart.</summary>
    public int TotalItemCount => _items.Sum(i => i.Quantity);

    /// <summary>Grand total price of all items in the cart (sum of LineTotals).</summary>
    public decimal TotalPrice => _items.Sum(i => i.LineTotal);

    /// <summary>Read-only view of the current cart items.</summary>
    public IReadOnlyList<CartItem> Items => _items.AsReadOnly();

    /// <summary>
    /// Dynamically calculates the estimated delivery time range in minutes.
    /// Logic:
    ///   Kitchen time  = max PrepTimeMinutes across all distinct dishes (parallel cooking)
    ///   Volume buffer = +2 min per every 3 total items (kitchen load)
    ///   Delivery ride = 15–20 min fixed window
    /// Returns (minMinutes, maxMinutes, label).
    /// </summary>
    public (int Min, int Max, string Label) EstimatedDeliveryRange
    {
        get
        {
            if (!_items.Any()) return (25, 35, "Normal");

            // Longest single-dish prep (kitchen works in parallel)
            int kitchenTime = _items.Max(i => i.PrepTimeMinutes > 0 ? i.PrepTimeMinutes : 20);

            // Volume buffer: +2 min per 3 total items
            int totalItems = _items.Sum(i => i.Quantity);
            int volumeBuffer = (totalItems / 3) * 2;

            // Delivery ride: 15–20 min
            int minTime = kitchenTime + volumeBuffer + 15;
            int maxTime = kitchenTime + volumeBuffer + 20;

            // Round up to nearest 5 for cleanliness
            minTime = (int)(Math.Ceiling(minTime / 5.0) * 5);
            maxTime = (int)(Math.Ceiling(maxTime / 5.0) * 5);

            string label = maxTime <= 30 ? "Fast" : maxTime <= 45 ? "Normal" : "Busy";
            return (minTime, maxTime, label);
        }
    }

    /// <summary>Initializes the service with the JS runtime for localStorage interop.</summary>
    public CartService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    /// <summary>
    /// Restores any previously saved cart from localStorage.
    /// Idempotent — only runs once. Called from MainLayout.OnAfterRenderAsync.
    /// </summary>
    public async Task InitializeAsync()
    {
        if (_initialised) return;
        _initialised = true;
        try
        {
            var savedJson = await _jsRuntime.InvokeAsync<string?>(
                "eval", $"localStorage.getItem('{StorageKey}')");
            if (!string.IsNullOrEmpty(savedJson))
            {
                var saved = JsonSerializer.Deserialize<List<CartItem>>(savedJson);
                if (saved is { Count: > 0 })
                {
                    _items.Clear();
                    _items.AddRange(saved);
                    OnCartChanged?.Invoke();
                }
            }
        }
        catch
        {
            // localStorage unavailable — cart simply starts empty
        }
    }

    /// <summary>
    /// Adds a dish to the cart. If the dish is already in the cart, increments its quantity.
    /// </summary>
    public async Task AddItemAsync(Dish dish)
    {
        var existing = _items.FirstOrDefault(i => i.DishId == dish.Id);
        if (existing is not null)
            existing.Quantity++;
        else
            _items.Add(new CartItem
            {
                DishId          = dish.Id,
                DishName        = dish.Name,
                ImageUrl        = dish.ImageUrl,
                UnitPrice       = dish.Price,
                Quantity        = 1,
                PrepTimeMinutes = dish.PrepTimeMinutes,
                Category        = dish.Category
            });

        await PersistAsync();
        OnCartChanged?.Invoke();
    }

    /// <summary>Removes a dish from the cart entirely, regardless of quantity.</summary>
    public async Task RemoveItemAsync(string dishId)
    {
        var item = _items.FirstOrDefault(i => i.DishId == dishId);
        if (item is null) return;
        _items.Remove(item);
        await PersistAsync();
        OnCartChanged?.Invoke();
    }

    /// <summary>
    /// Updates the quantity of a cart item. Removes the item if quantity drops to zero.
    /// </summary>
    public async Task UpdateQuantityAsync(string dishId, int quantity)
    {
        if (quantity <= 0) { await RemoveItemAsync(dishId); return; }
        var item = _items.FirstOrDefault(i => i.DishId == dishId);
        if (item is null) return;
        item.Quantity = quantity;
        await PersistAsync();
        OnCartChanged?.Invoke();
    }

    /// <summary>Empties the cart and clears localStorage.</summary>
    public async Task ClearCartAsync()
    {
        _items.Clear();
        await PersistAsync();
        OnCartChanged?.Invoke();
    }

    /// <summary>Serialises the cart to JSON and writes it to localStorage.</summary>
    private async Task PersistAsync()
    {
        try
        {
            var json = JsonSerializer.Serialize(_items);
            await _jsRuntime.InvokeVoidAsync(
                "eval", $"localStorage.setItem('{StorageKey}', {JsonSerializer.Serialize(json)})");
        }
        catch { /* silently skip if localStorage unavailable */ }
    }
}

