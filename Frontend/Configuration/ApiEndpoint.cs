using Microsoft.Maui.Storage;

namespace MauiApp1.Configuration;

public static class ApiEndpoint
{
    private const string PreferenceKey = "api_base_url";
    private const string LocalNetworkApiUrl = "http://192.168.1.3:5000/";

    public static Uri GetBaseAddress()
    {
        var configured = Preferences.Get(PreferenceKey, string.Empty);
        var value = string.IsNullOrWhiteSpace(configured)
            ? LocalNetworkApiUrl
            : configured;

        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException(
                "api_base_url must be an absolute HTTP or HTTPS URL, for example http://192.168.1.3:5000/.");
        }

        return EnsureTrailingSlash(uri);
    }

    private static Uri EnsureTrailingSlash(Uri uri)
    {
        var value = uri.ToString();
        return new Uri(value.EndsWith('/') ? value : $"{value}/");
    }
}
