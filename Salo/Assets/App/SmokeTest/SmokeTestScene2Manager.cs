using Salo.Infrastructure;
using System.Globalization;
using TMPro;
using UnityEngine;

public class SmokeTestScene2Manager : MonoBehaviour
{
    [SerializeField] private SmokeTestRuntimeDataSO smokeTestRuntimeData;

    [SerializeField] private TMP_Text persistentTextUI;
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
        persistentTextUI.text = smokeTestRuntimeData.PersistedString;

        // Invariant culture so the month and AM/PM are in English on every device
        persistedDateTimeTextUI.text = smokeTestRuntimeData.PersistedDateTime.ToString("dd-MMM-yyyy h:mmtt", CultureInfo.InvariantCulture);
    }

    private void handleSceneReady()
    {
        // Check if scene resource unloaded in last scene
        if (null != smokeTestRuntimeData.SceneLoadedObject)
        {
            SmokeTestLogger.LogFailed("Scene loaded object still available in SmokeTestScene2");
        }
        else
        {
            SmokeTestLogger.LogPassed("Scene loaded object cleared in SmokeTestScene2");
        }
    }
}
