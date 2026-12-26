using Microsoft.Maui.Storage;

namespace MauiApp1.Configuration;

public static class ApiEndpoint
{
    private const string PreferenceKey = "api_base_url";

    public static Uri GetBaseAddress()
    {
        var configured = Preferences.Get(PreferenceKey, string.Empty);
        var value = string.IsNullOrWhiteSpace(configured)
            ? "http://localhost:5000/"
            : configured;

        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException(
                "api_base_url must be an absolute HTTP or HTTPS URL, for example http://localhost:5000/.");
        }

        return EnsureTrailingSlash(uri);
    }

    private static Uri EnsureTrailingSlash(Uri uri)
    {
        var value = uri.ToString();
        return new Uri(value.EndsWith('/') ? value : $"{value}/");
    }
}
