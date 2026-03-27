using Microsoft.JSInterop;

namespace GermanFood.Client.Services;

/// <summary>
/// Represents geographic coordinates returned from the browser Geolocation API.
/// </summary>
/// <param name="Latitude">Latitude in decimal degrees.</param>
/// <param name="Longitude">Longitude in decimal degrees.</param>
/// <param name="Accuracy">Accuracy of the position in metres.</param>
public record GeoCoordinates(double Latitude, double Longitude, double Accuracy);

/// <summary>
/// Provides access to the browser's Geolocation API via Blazor JS Interop.
/// Used by the Find a Store page to obtain the user's current position.
/// </summary>
public class GeolocationService : IAsyncDisposable
{
    private readonly IJSRuntime _jsRuntime;
    private IJSObjectReference? _appModule;

    /// <summary>
    /// Initializes the service with the JS runtime for browser geolocation access.
    /// </summary>
    /// <param name="jsRuntime">The Blazor JS interop runtime.</param>
    public GeolocationService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    /// <summary>
    /// Requests the user's current geographic position from the browser.
    /// Prompts the user for location permission if not already granted.
    /// </summary>
    /// <returns>
    /// A <see cref="GeoCoordinates"/> record if the browser supports geolocation
    /// and the user grants permission; otherwise null.
    /// </returns>
    public async Task<GeoCoordinates?> GetCurrentPositionAsync()
    {
        _appModule ??= await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/app.js");

        try
        {
            return await _appModule.InvokeAsync<GeoCoordinates>("getCurrentPosition");
        }
        catch (JSException ex)
        {
            // User denied permission or geolocation not available
            Console.WriteLine($"Geolocation error: {ex.Message}");
            return null;
        }
    }

    /// <inheritdoc/>
    public async ValueTask DisposeAsync()
    {
        if (_appModule is not null)
            await _appModule.DisposeAsync();
    }
}
