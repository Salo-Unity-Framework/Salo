using System;
using UnityEngine;

/// <summary>
/// Shows Unity's errors, exceptions and failed asserts on the SmokeTest log
/// display, because a player build has no console. It's static and not on
/// a prefab, so it also catches errors from before BootstrapScene loads.
/// </summary>
public static class SmokeTestErrorCatcher
{
    // Note: SmokeTestLogger uses UniTask.Post when logging. UniTask sets up its player loop
    // in AfterAssembliesLoaded, so we subscribe on BeforeSceneLoad, which runs later
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void subscribe()
    {
        // Using logMessageReceivedThreaded to catch messages from non-main thread
        Application.logMessageReceivedThreaded += handleLogMessageReceived;
        Application.quitting += unsubscribe;
    }

    // Application.quitting is also raised when Play mode exits. Without this,
    // Edit mode errors would reach the log, and with domain reload off the
    // next Play would add the handler a second time
    private static void unsubscribe()
    {
        Application.logMessageReceivedThreaded -= handleLogMessageReceived;
        Application.quitting -= unsubscribe;
    }

    // Runs on whichever thread logged the message
    private static void handleLogMessageReceived(string condition, string stackTrace, LogType type)
    {
        // Logs and warnings are ignored. That includes the logger's own lines,
        // which it writes with Debug.Log, so they can't loop back here
        if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;

        var frame = getFirstFrameOutsideUnity(stackTrace);
        SmokeTestLogger.LogError(null == frame ? condition : $"{condition}\n    {frame}");
    }

    // The first frame outside Unity, which is where the error came from.
    // Debug.LogError and failed asserts add Unity's own frames above it
    private static string getFirstFrameOutsideUnity(string stackTrace)
    {
        if (string.IsNullOrEmpty(stackTrace)) return null;

        foreach (var line in stackTrace.Split('\n'))
        {
            var frame = line.Trim();
            if (frame.Length > 0 && !frame.StartsWith("UnityEngine.", StringComparison.Ordinal)) return frame;
        }

        return null;
    }
}
