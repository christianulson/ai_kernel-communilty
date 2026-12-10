using System.Runtime.CompilerServices;

namespace KrnlAI.Desktop.Tests;

internal static class TestEnvironment
{
    /// <summary>
    /// Keeps the desktop test host headless: camera enumeration loads OpenCV's native
    /// backend, whose worker threads can outlive the CLR and crash the test process on exit.
    /// </summary>
    [ModuleInitializer]
    internal static void Initialize()
        => Environment.SetEnvironmentVariable("KRNL_DESKTOP_DISABLE_DEVICE_PROBING", "1");
}
