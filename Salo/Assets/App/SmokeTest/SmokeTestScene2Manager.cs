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

        // Check that the scene resource left memory. Its bundle unloads with all its assets
        // destroyed, so the reference turns null. Builds only: the Editor's default
        // Play Mode Script loads from the AssetDatabase, so nothing unloads.
#if UNITY_EDITOR
        SmokeTestLogger.LogInfo("Scene loaded object leaving memory: checked only in builds");
#else
        if (BootstrapSmokeTest.SceneLoadedObject is null)
        {
            // 'is null' skips Unity's == overload, so it's only true if never assigned
            SmokeTestLogger.LogFailed("Scene loaded object never loaded, so leaving memory can't be checked");
        }
        else if (null != BootstrapSmokeTest.SceneLoadedObject)
        {
            SmokeTestLogger.LogFailed("Scene loaded object still in memory in SmokeTestScene2");
        }
        else
        {
            SmokeTestLogger.LogPassed("Scene loaded object left memory in SmokeTestScene2");
        }
#endif
    }
}
