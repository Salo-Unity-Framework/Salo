using Salo.Infrastructure;
using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.Diagnostics;

public class SmokeTestSceneManager : MonoBehaviour
{
    [SerializeField] private SmokeTestRuntimeDataSO smokeTestRuntimeData;
    [SerializeField] private SceneReference nextSceneReference;

    [SerializeField] private TMP_InputField persistedInputUI;
    [SerializeField] private TMP_Text persistedDateTimeTextUI;

    private void OnEnable()
    {
        SceneLoadEvents.OnSceneReady += handleSceneReady;
    }

    private void OnDisable()
    {
        SceneLoadEvents.OnSceneReady -= handleSceneReady;
    }

    private void Start()
    {
        SmokeTestLogger.LogPassed("SmokeTestScene Start called");

        // Update UI values from persisted data when the scene starts.
        // The persisted data is restored in BootstrapScene.
        if (null != smokeTestRuntimeData.PersistedString)
        {
            persistedInputUI.SetTextWithoutNotify(smokeTestRuntimeData.PersistedString);
        }

        // Invariant culture so the month and AM/PM are in English on every device
        persistedDateTimeTextUI.text = smokeTestRuntimeData.PersistedDateTime.ToString("dd-MMM-yyyy h:mmtt", CultureInfo.InvariantCulture);
    }

    private void handleSceneReady()
    {
        // Check if bootstrap resource loaded
        if (null == smokeTestRuntimeData.BootstrapLoadedObject)
        {
            SmokeTestLogger.LogFailed("Bootstrap loaded object missing in SmokeTestScene");
        }
        else
        {
            SmokeTestLogger.LogPassed($"Bootstrap loaded object available in SmokeTestScene: {smokeTestRuntimeData.BootstrapLoadedObject.name}");
        }

        // Check if scene resource loaded
        if (null == smokeTestRuntimeData.SceneLoadedObject)
        {
            SmokeTestLogger.LogFailed("Scene loaded object missing in SmokeTestScene");
        }
        else
        {
            SmokeTestLogger.LogPassed($"Scene loaded object available in SmokeTestScene: {smokeTestRuntimeData.SceneLoadedObject.name}");
        }
    }

    public void HandleLoadNextSceneClicked()
    {
        SceneLoadEvents.MajorSceneLoadRequested(nextSceneReference);
    }

    public void HandlePersistedInputValueChanged(string value)
    {
        smokeTestRuntimeData.PersistedString = value;
    }

    public void HandlePersistClicked()
    {
        smokeTestRuntimeData.Save();
    }

    public void HandleNowClicked()
    {
        smokeTestRuntimeData.PersistedDateTime = DateTime.Now;

        // Invariant culture so the month and AM/PM are in English on every device
        persistedDateTimeTextUI.text = smokeTestRuntimeData.PersistedDateTime.ToString("dd-MMM-yyyy h:mmtt", CultureInfo.InvariantCulture);
    }

    public void HandleResetClicked()
    {
        smokeTestRuntimeData.ResetData();

        persistedInputUI.SetTextWithoutNotify(smokeTestRuntimeData.PersistedString);
        persistedDateTimeTextUI.text = smokeTestRuntimeData.PersistedDateTime.ToString("dd-MMM-yyyy h:mmtt", CultureInfo.InvariantCulture);
    }

    public void HandleForceCrashClicked()
    {
#if UNITY_EDITOR
        Debug.LogWarning("Force Crash request ignored in Editor since it would crash the Editor");
#else
        Utils.ForceCrash(ForcedCrashCategory.AccessViolation);
#endif
    }
}
