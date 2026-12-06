using System;

/// <summary>
/// Command-line switches that make a build take a failure path that a
/// normal run never reaches, such as Salo.exe -throwInBootstrap.
/// Without any switch, a run is just the usual smoke test.
/// </summary>
public static class SmokeTestSwitches
{
    // BootstrapSmokeTestLoader throws, so the bootstrap fails
    public static readonly bool ThrowInBootstrap = hasArg("-throwInBootstrap");

    // SmokeTestAppBootstrap corrupts the saved data before it loads
    public static readonly bool CorruptSave = hasArg("-corruptSave");

    // SmokeTestScene requests a scene that isn't in the catalog
    public static readonly bool LoadMissingScene = hasArg("-loadMissingScene");

    private static bool hasArg(string arg)
    {
        return Array.IndexOf(Environment.GetCommandLineArgs(), arg) >= 0;
    }
}
