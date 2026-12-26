using Microsoft.Maui.Storage;

namespace MauiApp1.Configuration;

public static class ApiEndpoint
{
    private const string PreferenceKey = "api_base_url";

    public static Uri GetBaseAddress()
    {
        var configured = Preferences.Get(PreferenceKey, string.Empty);
        if (string.IsNullOrWhiteSpace(configured))
        {
            throw new InvalidOperationException(
                "Set the api_base_url preference to the host computer's LAN address, " +
                "for example http://192.168.1.25:5000/. Do not use localhost or 0.0.0.0 on a physical device.");
        }

        if (!Uri.TryCreate(configured, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException(
                "api_base_url must be an absolute HTTP or HTTPS URL, for example http://192.168.1.25:5000/.");
        }

        if (uri.Host is "localhost" or "127.0.0.1" or "0.0.0.0" or "::1")
        {
            throw new InvalidOperationException(
                "api_base_url cannot use localhost or 0.0.0.0 on a physical Android device. " +
                "Use the computer's LAN IP address instead.");
        }

        return EnsureTrailingSlash(uri);
    }

    private static Uri EnsureTrailingSlash(Uri uri)
    {
        var value = uri.ToString();
        return new Uri(value.EndsWith('/') ? value : $"{value}/");
    }
}
