using KrnlAI.VisualStudio.Extensibility.Core.Services.Settings;

namespace KrnlAI.VisualStudio.Extensibility.Core.Services;

/// <summary>
/// Loads extension settings from the persistent JSON store and resolves the kernel endpoint.
/// </summary>
public static class KernelSettings
{
    /// <summary>
    /// Loads settings from <paramref name="filePath"/> or from the default persistent store.
    /// </summary>
    public static SettingsService Load(string? filePath = null)
    {
        var settings = new SettingsService(new JsonSettingsStore(filePath));
        settings.Load();
        return settings;
    }

    /// <summary>Resolves the kernel endpoint configured in <paramref name="settings"/>.</summary>
    public static string ResolveEndpoint(ISettingsService settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        return KernelEndpointResolver.Resolve(
            settings.RuntimeMode,
            settings.Endpoint,
            settings.SidecarPort);
    }
}
