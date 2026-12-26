using Microsoft.Maui.Devices;
using Microsoft.Maui.Storage;

namespace MauiApp1.Configuration;

public static class ApiEndpoint
{
    private const string PreferenceKey = "api_base_url";

    public static Uri GetBaseAddress()
    {
        var configured = Preferences.Get(PreferenceKey, string.Empty);
        if (!string.IsNullOrWhiteSpace(configured) && Uri.TryCreate(configured, UriKind.Absolute, out var configuredUri))
            return EnsureTrailingSlash(configuredUri);

#if DEBUG
        var developmentUrl = DeviceInfo.Platform == DevicePlatform.Android
            ? "http://10.0.2.2:5000/"
            : "http://localhost:5000/";
        return new Uri(developmentUrl);
#else
        throw new InvalidOperationException(
            "The HatchMate API endpoint is not configured. Set the 'api_base_url' preference before starting the app.");
#endif
    }

    private static Uri EnsureTrailingSlash(Uri uri)
    {
        var value = uri.ToString();
        return new Uri(value.EndsWith('/') ? value : $"{value}/");
    }
}
