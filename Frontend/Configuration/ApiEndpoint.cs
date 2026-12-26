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
            return EnsureTrailingSlash(TranslateLoopbackForAndroid(configuredUri));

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

    private static Uri TranslateLoopbackForAndroid(Uri uri)
    {
        // localhost inside an Android emulator is the emulator itself. A
        // previous debug preference can otherwise override the correct
        // 10.0.2.2 default and make every API call fail before authentication.
        if (DeviceInfo.Platform != DevicePlatform.Android ||
            (uri.Host != "localhost" && uri.Host != "127.0.0.1"))
            return uri;

        var builder = new UriBuilder(uri) { Host = "10.0.2.2" };
        return builder.Uri;
    }
}
