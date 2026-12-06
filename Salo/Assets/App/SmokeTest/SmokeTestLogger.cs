using Cysharp.Threading.Tasks;
using System;
using System.Text;
using TMPro;
using UnityEngine;

/// <summary>
/// Placed on the bootstrapped SmokeTestManager prefab, this exposes static methods
/// that SmokeTest loggers will use, and logs to the SmokeTest log display. This
/// would have been a good candidate for StaticInstanceOf, but we will avoid
/// using the framework here in case the framework fails at some point.
/// </summary>
public class SmokeTestLogger : MonoBehaviour
{
    [SerializeField] private TMP_Text logTextUI;

    // Static so logging works before this component exists, e.g. from ZeroScene
    private static readonly StringBuilder stringBuilder = new();
    private static readonly object logLock = new();
    private static bool isRedrawQueued;

    // Times each line. Unlike Time.time, it can be read from a non-main thread
    private static readonly System.Diagnostics.Stopwatch stopwatch = new();

    // Raised on the main thread, at most once a frame, after something was logged
    private static event Action onLogChanged;

    private void OnEnable()
    {
        onLogChanged += redraw;
        redraw(); // Show anything logged before this component was enabled
    }

    private void OnDisable()
    {
        onLogChanged -= redraw;
    }

    public static void LogPassed(string message)
    {
        addLine("<color=#44CC44>PASSED</color>", message);
    }

    public static void LogFailed(string message)
    {
        addLine("<color=#FF5555>FAILED</color>", message);
    }

    // Using Smoke test log display to log errors too
    public static void LogError(string message)
    {
        addLine("<color=#FFAA33>ERROR</color>", message);
    }

    // For lines that aren't checks, such as the build details
    public static void LogInfo(string message)
    {
        addLine("<color=#66BBFF>INFO</color>", message);
    }

    private static void addLine(string status, string message)
    {
        bool shouldQueueRedraw;
        string line;

        // Lock because loaders may log from a non-main thread
        lock (logLock)
        {
            // Timestamped inside the lock so the times are in the same order as the lines
            line = $"[{stopwatch.Elapsed.TotalSeconds:F3}] {status} {message}";
            stringBuilder.AppendLine(line);

            // Queue redraw only if not already queued.
            // Reset to false by raiseLogChanged()
            shouldQueueRedraw = !isRedrawQueued;
            isRedrawQueued = true;
        }

        // Only the first log in a frame queues a redraw. UniTask.Post is
        // thread-safe and runs the action on the main thread
        if (shouldQueueRedraw)
        {
            UniTask.Post(raiseLogChanged, PlayerLoopTiming.PostLateUpdate);
        }

        Debug.Log($"[SmokeTest] {line}");
    }

    private static void raiseLogChanged()
    {
        lock (logLock) // Lock to avoid addLine accessing isRedrawQueued while this method runs
        {
            isRedrawQueued = false;
        }

        onLogChanged?.Invoke();
    }

    private void redraw()
    {
        lock (logLock)
        {
            logTextUI.SetText(stringBuilder);
        }
    }

    // Clear static state on each Play, even if domain reload is turned off
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void resetStatics()
    {
        stringBuilder.Clear();
        isRedrawQueued = false;
        onLogChanged = null;
        stopwatch.Restart();
    }

#if UNITY_EDITOR

    [ContextMenu("Log PASSED line")]
    private void debugLogPassedLine()
    {
        LogPassed("Debug: Test passed.");
    }

    [ContextMenu("Log FAILED line")]
    private void debugLogFailedLine()
    {
        LogFailed("Debug: Test failed. Here's a long line with information that explains why the test failed, and some more, little more. Okay that should do.");
    }

    [ContextMenu("Throw exception")]
    private void debugThrowException()
    {
        throw new InvalidOperationException("Debug: Test exception.");
    }

    [ContextMenu("Log Unity error from a worker thread")]
    private void debugLogErrorFromWorkerThread()
    {
        System.Threading.Tasks.Task.Run(() => Debug.LogError("Debug: Unity error from a worker thread."));
    }

#endif
}
